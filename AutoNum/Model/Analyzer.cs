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
        /// group 0 follow at the end, ordered by number and without a divider. Without
        /// <paramref name="includeUnnamed"/>, persons without a name get no row.
        /// </summary>
        public static NamePlacementResult PlacePersonNames(
            ICollectionView persons,
            double startX,
            double width,
            double startY,
            int columnCount,
            Func<Person, int> groupOf,
            bool includeRowDividers,
            Func<int, string> rowDividerTextFactory,
            bool includeUnnamed = true,
            string? unnamedSummaryLabel = null,
            PersonDetailLevel detailLevel = PersonDetailLevel.NameOnly)
        {
            var items = new List<Person>();
            var leftOut = new List<Person>();
            foreach (var person in persons.OfType<Person>())
            {
                // Rows are switched on again below, once they have a place
                person.Name.Visible = false;
                if (includeUnnamed || HasName(person))
                {
                    items.Add(person);
                }
                else
                {
                    leftOut.Add(person);
                }
            }

            // Closing block: the summary text as its heading, then an empty row per left-out number
            var summaryText = string.IsNullOrWhiteSpace(unnamedSummaryLabel) || leftOut.Count == 0 ? null : unnamedSummaryLabel.Trim();
            if (summaryText is null)
            {
                leftOut.Clear();
            }

            if (items.Count == 0 && summaryText is null)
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
            // Row texts and the summary line are drawn in bold
            using Font dividerFont = new Font(TextLabel.Style.FontFamily, (float)fontSize, NameFlowStyle.RowTextStyle(TextLabel.Style.FontFamily), GraphicsUnit.Pixel);

            // The number column follows the font: a fixed width clipped numbers of two or more
            // digits once the names font grew large (high-resolution photos, raised font scale).
            var widestNumberTextWidth = items.Concat(leftOut)
                .Select(person => person.Label.Number.ToString().Length)
                .Distinct()
                .DefaultIfEmpty(1)
                .Max(digits => MeasureTextWidth(new string('8', digits), font));

            var options = NameTableLayoutOptions.Default(width, startY, fontSize, widestNumberTextWidth, Math.Clamp(columnCount, 1, 4));
            var columnWidth = Math.Max(1, options.TotalWidth / Math.Max(1, options.ColumnCount));
            var numberColumnWidth = Math.Min(columnWidth, options.NumberColumnWidth);
            var contentWidth = Math.Max(1, columnWidth - numberColumnWidth - 2 * options.CellPaddingX);

            var entries = new List<NameTableLayoutEntry>();
            var entryPersons = new List<Person?>();
            var dividerRowsByEntry = new List<int>();

            // A person's cell: the name, followed in the same font by the details the level asks for
            void AddPerson(Person person)
            {
                var nameLine = PersonDetails.NameLine(person, detailLevel);
                person.Name.DisplayText = nameLine;

                entries.Add(new NameTableLayoutEntry(nameLine, MeasureWrappedTextHeight(nameLine, font, (float)contentWidth)));
                entryPersons.Add(person);
                dividerRowsByEntry.Add(0);
            }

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
                    var dividerHeight = MeasureWrappedTextHeight(dividerText, dividerFont, (float)Math.Max(1, options.TotalWidth - 2 * options.CellPaddingX));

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
                    AddPerson(person);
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
                AddPerson(person);
            }

            if (summaryText is not null)
            {
                // On a table row of its own, like a row divider
                while (entries.Count % options.ColumnCount > 0)
                {
                    entries.Add(new NameTableLayoutEntry(string.Empty, 0));
                    entryPersons.Add(null);
                    dividerRowsByEntry.Add(0);
                }

                var summaryHeight = MeasureWrappedTextHeight(summaryText, dividerFont, (float)Math.Max(1, options.TotalWidth - 2 * options.CellPaddingX));
                entries.Add(new NameTableLayoutEntry(summaryText, summaryHeight));
                entryPersons.Add(null);
                dividerRowsByEntry.Add(summaryRow);

                for (var filler = 1; filler < options.ColumnCount; filler++)
                {
                    entries.Add(new NameTableLayoutEntry(string.Empty, 0));
                    entryPersons.Add(null);
                    dividerRowsByEntry.Add(0);
                }

                foreach (var person in leftOut.OrderBy(person => person.Label.Number))
                {
                    AddPerson(person);
                }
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
                if (row > 0 || row == summaryRow)
                {
                    dividerItems.Add(new NameListDividerRenderItem(
                        Row: row,
                        Text: row == summaryRow ? summaryText! : rowDividerTextFactory(row),
                        X: startX,
                        Y: cell.Y,
                        Width: options.TotalWidth,
                        Height: cell.Height));
                }
            }

            return new NamePlacementResult(layout.TotalHeight, dividerItems);
        }

        /// <summary>
        /// Lays the names out as running text ("(1) Anna Huber, (2) Josef Maier, …") and hides the
        /// table rows. Same coordinates and grouping as <see cref="PlacePersonNames"/>; the result
        /// holds the positioned pieces of text for the preview and the JPG export.
        /// </summary>
        /// <param name="showRowTexts">Each group starts with its row text.</param>
        /// <param name="rowsAsParagraphs">Each group starts on a new line instead of running on.</param>
        /// <param name="includeUnnamed">Persons without a name appear with a blank to fill in ("(7) ____") instead of being left out.</param>
        public static NameFlowResult PlacePersonNamesFlow(
            ICollectionView persons,
            double startX,
            double width,
            double startY,
            Func<Person, int> groupOf,
            bool showRowTexts,
            bool rowsAsParagraphs,
            Func<int, string> rowTextFactory,
            Func<int, string> numberTextFactory,
            NamesFlowAlignment alignment,
            bool includeUnnamed = true,
            string? unnamedSummaryLabel = null,
            PersonDetailLevel detailLevel = PersonDetailLevel.NameOnly)
        {
            var items = new List<Person>();
            var leftOut = new List<int>();
            foreach (var person in persons.OfType<Person>())
            {
                person.Name.Visible = false;
                if (includeUnnamed || HasName(person))
                {
                    items.Add(person);
                }
                else
                {
                    leftOut.Add(person.Label.Number);
                }
            }

            bool hasSummary = UnnamedSummary(unnamedSummaryLabel, leftOut) is not null;
            if (items.Count == 0 && !hasSummary)
            {
                return NameFlowResult.Empty;
            }

            var fontSize = double.IsFinite(TextLabel.Style.FontSize) && TextLabel.Style.FontSize > 0
                ? TextLabel.Style.FontSize
                : 1.0;
            var family = TextLabel.Style.FontFamily;

            using var font = new Font(family, (float)fontSize, FontStyle.Regular, GraphicsUnit.Pixel);
            using var boldFont = new Font(family, (float)fontSize, NameFlowStyle.RowTextStyle(family), GraphicsUnit.Pixel);
            using var bmp = new Bitmap(1, 1);
            using var g = Graphics.FromImage(bmp);
            g.PageUnit = GraphicsUnit.Pixel;
            g.TextRenderingHint = NameFlowStyle.TextRenderingHint;
            using var format = NameFlowStyle.CreateStringFormat();

            double Measure(string text, Font f) => g.MeasureString(text, f, PointF.Empty, format).Width;

            var spaceWidth = Measure(" ", font);
            var entryGap = spaceWidth * NameFlowStyle.EntryGapInSpaces;
            var groupGap = spaceWidth * NameFlowStyle.GroupGapInSpaces;
            var paddingX = NameFlowStyle.PaddingX(fontSize);

            // Same order as the table: groups by their lowest number, persons without a group last
            var groups = items
                .GroupBy(person => Math.Max(0, groupOf(person)))
                .OrderBy(group => group.Key <= 0)
                .ThenBy(group => group.Min(person => person.Label.Number))
                .Select(group => (group.Key, Persons: group.OrderBy(person => person.Label.Number).ToList()))
                .ToList();

            // Whether the reader can see where a group starts: by its row text, a new line, or
            // (for the persons without a row, which have no text) at least a wider gap.
            bool IsSetOff(int groupIndex) => groupIndex > 0 && (showRowTexts || rowsAsParagraphs);

            var runs = new List<NameFlowRun>();
            for (var groupIndex = 0; groupIndex < groups.Count; groupIndex++)
            {
                var (key, groupPersons) = groups[groupIndex];
                var startsParagraph = rowsAsParagraphs && groupIndex > 0;
                var hasRowText = showRowTexts && key > 0;
                var firstGap = IsSetOff(groupIndex) ? groupGap : entryGap;

                if (hasRowText)
                {
                    var rowText = rowTextFactory(key).ReplaceLineEndings(" ").Trim();
                    runs.Add(new NameFlowRun(rowText, true, Measure(rowText, boldFont), firstGap, startsParagraph, KeepWithNext: true));
                    firstGap = spaceWidth;
                    startsParagraph = false;
                }

                for (var index = 0; index < groupPersons.Count; index++)
                {
                    var person = groupPersons[index];
                    var isLastOfGroup = index == groupPersons.Count - 1;
                    var isLastOfAll = isLastOfGroup && groupIndex == groups.Count - 1;
                    var commaFollows = !isLastOfAll && !(isLastOfGroup && IsSetOff(groupIndex + 1));

                    // The number stays with the first word of the name; after that the name may
                    // break between its words like ordinary text.
                    var words = (person.Name.Text ?? string.Empty)
                        .ReplaceLineEndings(" ")
                        .Split(' ', StringSplitOptions.RemoveEmptyEntries);
                    if (words.Length == 0)
                    {
                        words = [NameFlowStyle.UnnamedPlaceholder];
                    }
                    var pieces = new List<string> { $"{numberTextFactory(person.Label.Number)} {words.FirstOrDefault()}".Trim() };
                    pieces.AddRange(words.Skip(1));
                    // The details follow the name in brackets and break between their words as well
                    pieces.AddRange(PersonDetails.NameSuffix(person, detailLevel).Split(' ', StringSplitOptions.RemoveEmptyEntries));
                    if (commaFollows)
                    {
                        pieces[^1] += ",";
                    }

                    for (var pieceIndex = 0; pieceIndex < pieces.Count; pieceIndex++)
                    {
                        runs.Add(new NameFlowRun(
                            pieces[pieceIndex],
                            false,
                            Measure(pieces[pieceIndex], font),
                            pieceIndex > 0 ? spaceWidth : index == 0 ? firstGap : entryGap,
                            pieceIndex == 0 && index == 0 && startsParagraph));
                    }
                }
            }

            if (hasSummary)
            {
                // A paragraph of its own: the text set off like a row text, then the numbers
                var label = unnamedSummaryLabel!.Trim();
                runs.Add(new NameFlowRun(label, true, Measure(label, boldFont), groupGap, StartsParagraph: runs.Count > 0, KeepWithNext: true));
                var numbers = leftOut.Order().ToList();
                for (var index = 0; index < numbers.Count; index++)
                {
                    var text = numbers[index] + (index < numbers.Count - 1 ? "," : string.Empty);
                    runs.Add(new NameFlowRun(text, false, Measure(text, font), spaceWidth));
                }
            }

            var lineHeight = Math.Max(font.GetHeight(g), boldFont.GetHeight(g));
            return NameFlowLayoutEngine.BuildLayout(runs, new NameFlowLayoutOptions(
                StartX: startX,
                StartY: startY,
                TotalWidth: width,
                LineHeight: lineHeight,
                PaddingX: paddingX,
                PaddingY: NameFlowStyle.PaddingY(fontSize),
                ParagraphSpacing: lineHeight * NameFlowStyle.ParagraphSpacingInLines,
                Alignment: alignment));
        }

        /// <summary>Marks the summary line among the table's divider rows.</summary>
        private const int summaryRow = -1;

        /// <summary>
        /// The line that names the numbers left out of the list because they have no name
        /// ("Nicht identifiziert: 1, 7, 9"), or null without a text or without such numbers.
        /// The running text uses it; the table and the PDF show a block with a row per number instead.
        /// </summary>
        public static string? UnnamedSummary(string? label, IEnumerable<int> leftOutNumbers)
        {
            if (string.IsNullOrWhiteSpace(label))
            {
                return null;
            }

            var numbers = leftOutNumbers.Order().ToList();
            return numbers.Count == 0 ? null : $"{label.Trim()} {string.Join(", ", numbers)}";
        }

        private static bool HasName(Person person) => !string.IsNullOrWhiteSpace(person.Name.Text);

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

            // An empty name is one line high (a long placeholder wrapped in narrow columns and doubled the row)
            var value = string.IsNullOrWhiteSpace(text) ? "Ag" : text;
            var measured = g.MeasureString(value, font, new SizeF(maxWidth, float.MaxValue));
            return Math.Max(1, measured.Height);
        }
    }
}
