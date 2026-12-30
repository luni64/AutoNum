using AutoNumber.ViewModels;
using System.ComponentModel;
using System.Drawing;


namespace AutoNumber.Model
{
    public static class Analyzer
    {
        private static SizeF measureString(string text, Font font, GraphicsUnit unit = GraphicsUnit.Display)
        {
            using var bmp = new Bitmap(1, 1);
            using var g = Graphics.FromImage(bmp);
            g.PageUnit = unit;
            return g.MeasureString(text, font);
        }

        public static float GetCircumscribingDiameter(string s, Font font)
        {
            SizeF size = measureString(s, font);
            return (float)Math.Sqrt(size.Width * size.Width + size.Height * size.Height);
        }

        public static double GetTextBlockHeight(string text, FontFamily fontFamily, double fontSize)
        {
            if (string.IsNullOrWhiteSpace(text) || !double.IsFinite(fontSize) || fontSize <= 0)
            {
                return 0;
            }

            using var font = new Font(fontFamily, (float)fontSize);
            SizeF thisSize = measureString(text, font, GraphicsUnit.Point);
            return thisSize.Height;
        }

        /// <summary>
        /// Lays the names table out and writes each person's row bounds (photo coordinates) into
        /// its <c>Name</c> label. <paramref name="startX"/>/<paramref name="startY"/> are the
        /// table's top-left corner: (0, photo height + ID line) below the photo, or (photo width, 0)
        /// beside it. <paramref name="groupOf"/> assigns each person to a group (row); those with
        /// group 0 follow at the end, ordered by number and without a divider.
        /// </summary>
        public static NamePlacementResult PlacePersonNames(
            ICollectionView persons,
            double startX,
            double width,
            double startY,
            int columnCount,
            Func<Person, int> groupOf,
            bool includeRowDividers,
            Func<int, string> rowDividerTextFactory)
        {
            var items = persons.OfType<Person>().ToList();
            if (items.Count == 0)
            {
                return new NamePlacementResult(0, []);
            }

            var orderedItems = items
                .OrderBy(person => groupOf(person) <= 0 ? int.MaxValue : groupOf(person))
                .ThenBy(person => person.Label.Number)
                .ToList();

            var fontSize = double.IsFinite(TextLabel.Style.FontSize) && TextLabel.Style.FontSize > 0
                ? TextLabel.Style.FontSize
                : 1.0;

            using Font font = new Font(TextLabel.Style.FontFamily, (float)fontSize, FontStyle.Regular, GraphicsUnit.Pixel);

            // The number column follows the font: a fixed width clipped numbers of two or more
            // digits once the names font grew large (high-resolution photos, raised font scale).
            var widestNumberTextWidth = items
                .Select(person => person.Label.Number.ToString().Length)
                .Distinct()
                .Max(digits => MeasureTextWidth(new string('8', digits), font));

            var options = NameTableLayoutOptions.Default(width, startY, fontSize, widestNumberTextWidth, Math.Clamp(columnCount, 1, 4));
            var columnWidth = Math.Max(1, options.TotalWidth / Math.Max(1, options.ColumnCount));
            var numberColumnWidth = Math.Min(columnWidth, options.NumberColumnWidth);
            var contentWidth = Math.Max(1, columnWidth - numberColumnWidth - 2 * options.CellPaddingX);

            var entries = new List<NameTableLayoutEntry>();
            var entryPersons = new List<Person?>();
            var dividerRowsByEntry = new List<int>();

            // Row groups are ordered by their lowest label number, not by row index, so the list
            // always reads 1..n. Identical to ordering by row index for top-down numbering, and
            // correct for bottom-up numbering without the renderer having to know the direction.
            var assignedRowGroups = orderedItems
                .Where(person => groupOf(person) > 0)
                .GroupBy(groupOf)
                .OrderBy(group => group.Min(person => person.Label.Number))
                .ToList();

            foreach (var rowGroup in assignedRowGroups)
            {
                if (includeRowDividers)
                {
                    var dividerText = rowDividerTextFactory(rowGroup.Key);
                    var dividerHeight = MeasureWrappedTextHeight(dividerText, font, (float)Math.Max(1, options.TotalWidth - 2 * options.CellPaddingX));

                    entries.Add(new NameTableLayoutEntry(dividerText, dividerHeight));
                    entryPersons.Add(null);
                    dividerRowsByEntry.Add(rowGroup.Key);

                    for (var filler = 1; filler < options.ColumnCount; filler++)
                    {
                        entries.Add(new NameTableLayoutEntry(string.Empty, 0));
                        entryPersons.Add(null);
                        dividerRowsByEntry.Add(0);
                    }
                }

                foreach (var person in rowGroup.OrderBy(person => person.Label.Number))
                {
                    var nameText = person.Name.Text ?? string.Empty;
                    var nameHeight = MeasureWrappedTextHeight(nameText, font, (float)contentWidth);
                    entries.Add(new NameTableLayoutEntry(nameText, nameHeight));
                    entryPersons.Add(person);
                    dividerRowsByEntry.Add(0);
                }

                var remainder = entries.Count % options.ColumnCount;
                if (remainder > 0)
                {
                    for (var filler = remainder; filler < options.ColumnCount; filler++)
                    {
                        entries.Add(new NameTableLayoutEntry(string.Empty, 0));
                        entryPersons.Add(null);
                        dividerRowsByEntry.Add(0);
                    }
                }
            }

            foreach (var person in orderedItems.Where(person => groupOf(person) <= 0))
            {
                var nameText = person.Name.Text ?? string.Empty;
                var nameHeight = MeasureWrappedTextHeight(nameText, font, (float)contentWidth);
                entries.Add(new NameTableLayoutEntry(nameText, nameHeight));
                entryPersons.Add(person);
                dividerRowsByEntry.Add(0);
            }

            var layout = NameTableLayoutEngine.BuildLayout(entries, options);
            var dividerItems = new List<NameListDividerRenderItem>();

            for (var index = 0; index < layout.Cells.Count; index++)
            {
                var cell = layout.Cells[index];
                var person = entryPersons[index];

                if (person is not null)
                {
                    person.Name.X = startX + cell.X;
                    person.Name.Y = cell.Y;
                    person.Name.W = cell.Width;
                    person.Name.H = cell.Height;
                    person.Name.NumberColumnWidth = cell.NumberColumnWidth;
                    person.Name.Visible = true;
                    continue;
                }

                var row = dividerRowsByEntry[index];
                if (row > 0)
                {
                    dividerItems.Add(new NameListDividerRenderItem(
                        Row: row,
                        Text: rowDividerTextFactory(row),
                        X: startX,
                        Y: cell.Y,
                        Width: options.TotalWidth,
                        Height: cell.Height));
                }
            }

            return new NamePlacementResult(layout.TotalHeight, dividerItems);
        }

        private static double MeasureTextWidth(string text, Font font)
        {
            using var bmp = new Bitmap(1, 1);
            using var g = Graphics.FromImage(bmp);
            g.PageUnit = GraphicsUnit.Pixel;
            return g.MeasureString(text, font).Width;
        }

        private static double MeasureWrappedTextHeight(string text, Font font, float maxWidth)
        {
            using var bmp = new Bitmap(1, 1);
            using var g = Graphics.FromImage(bmp);
            g.PageUnit = GraphicsUnit.Pixel;

            var value = string.IsNullOrWhiteSpace(text) ? "______________" : text;
            var measured = g.MeasureString(value, font, new SizeF(maxWidth, float.MaxValue));
            return Math.Max(1, measured.Height);
        }
    }
}
