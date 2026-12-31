using AutoNumber.ViewModels;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;
using System.IO;

namespace AutoNumber.Model
{
    /// <summary>
    /// Result of <see cref="ExtensionMethods.ToNumberedBitmap"/>: the rendered composite bitmap,
    /// the serialised AutoNum metadata JSON, and the pixel patches captured before labels were drawn.
    /// </summary>
    internal record NumberedBitmapResult(Bitmap Bitmap, string MetadataJson, List<PatchData> Patches) : IDisposable
    {
        public void Dispose() => Bitmap.Dispose();
    }

    public static class ExtensionMethods
    {      
        private static float toGdiFontSize(this double sz, Graphics gFinal)
        {
            return 0.711f * (float)sz * 96 / gFinal.DpiX;
        }

        private static float toGdiGlyphSize(this double sz, Graphics g)
        {
            return (float)sz * 96 / g.DpiX;
        }

        /// <summary>
        /// Draws all number-label circles supersampled for smooth edges at small sizes. Each
        /// label is rendered into one small shared supersampled tile and scaled down into place —
        /// NOT into a supersampled copy of the whole image, which would need 9x the photo's
        /// pixel count (a 20 MP scan would briefly allocate ~700 MB).
        /// </summary>
        private static void DrawLabels(List<MarkerLabel> labels, Bitmap bmp, int offset)
        {
            if (labels.Count == 0)
            {
                return;
            }

            const int supersampleFactor = 3;
            var diameter = MarkerLabel.Style.Diameter;
            var penWidth = Math.Max(2f, diameter / 25f);

            // The edge pen straddles the circle outline, so the tile needs penWidth/2 of margin
            // around the circle (plus 1px for anti-aliasing bleed).
            var margin = penWidth / 2f + 1f;
            var tileSize = diameter + 2 * margin;
            var tilePixels = (int)Math.Ceiling(tileSize * supersampleFactor);

            using var tile = new Bitmap(tilePixels, tilePixels, PixelFormat.Format32bppArgb);
            using var gTile = Graphics.FromImage(tile);
            applyHighQualityRenderMode(gTile);

            using var gFinal = Graphics.FromImage(bmp);
            applyHighQualityRenderMode(gFinal);

            float fontSize = MarkerLabel.Style.FontSize.toGdiGlyphSize(gTile) * supersampleFactor;
            using Brush fillBrush = new SolidBrush(MarkerLabel.Style.BackgroundColor);
            using Brush textBrush = new SolidBrush(MarkerLabel.Style.FontColor);
            using Pen edgePen = new Pen(MarkerLabel.Style.EdgeColor, penWidth * supersampleFactor);

            var circleInTile = new RectangleF(
                margin * supersampleFactor,
                margin * supersampleFactor,
                diameter * supersampleFactor,
                diameter * supersampleFactor);

            foreach (var label in labels)
            {
                gTile.Clear(Color.Transparent);
                gTile.FillEllipse(fillBrush, circleInTile);
                gTile.DrawEllipse(edgePen, circleInTile.X, circleInTile.Y, circleInTile.Width, circleInTile.Height);
                drawCenteredGlyph(gTile, label.Number.ToString(), MarkerLabel.Style.FontFamily, fontSize, textBrush, circleInTile);

                var destination = new RectangleF(
                    (float)label.X - margin,
                    (float)label.Y + offset - margin,
                    tileSize,
                    tileSize);
                gFinal.DrawImage(tile, destination, new RectangleF(0, 0, tile.Width, tile.Height), GraphicsUnit.Pixel);
            }
        }
        private static void applyHighQualityRenderMode(Graphics graphics)
        {
            graphics.CompositingQuality = CompositingQuality.HighQuality;
            graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
            graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;
            graphics.SmoothingMode = SmoothingMode.AntiAlias;
            graphics.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
        }

        private static void drawCenteredGlyph(Graphics graphics, string text, FontFamily fontFamily, float fontSize, Brush brush, RectangleF bounds)
        {
            using var path = new GraphicsPath();
            path.AddString(text, fontFamily, (int)FontStyle.Regular, fontSize, PointF.Empty, StringFormat.GenericDefault);

            var glyphBounds = path.GetBounds();
            var dx = bounds.X + (bounds.Width / 2f) - (glyphBounds.X + glyphBounds.Width / 2f);
            var dy = bounds.Y + (bounds.Height / 2f) - (glyphBounds.Y + glyphBounds.Height / 2f);

            using var matrix = new Matrix();
            matrix.Translate(dx, dy);
            path.Transform(matrix);
            graphics.FillPath(brush, path);
        }

        /// <summary>Horizontal padding of title and description, as in the preview (PictureDisplay.xaml).</summary>
        private const float TopTextPaddingX = 8f;

        private static void drawTopTextBlock(Graphics graphics, string text, FontFamily fontFamily, float fontSize, Color backgroundColor, Color foregroundColor, RectangleF bounds, TextBlockAlignment alignment)
        {
            using Brush bg = new SolidBrush(backgroundColor);
            using Brush fg = new SolidBrush(foregroundColor);
            using var font = new Font(fontFamily, fontSize);
            using var format = new StringFormat
            {
                LineAlignment = StringAlignment.Center,
                Alignment = alignment switch
                {
                    TextBlockAlignment.Center => StringAlignment.Center,
                    TextBlockAlignment.Right => StringAlignment.Far,
                    _ => StringAlignment.Near
                }
            };

            graphics.FillRectangle(bg, bounds);

            var textBounds = new RectangleF(bounds.X + TopTextPaddingX, bounds.Y, Math.Max(1, bounds.Width - 2 * TopTextPaddingX), bounds.Height);
            graphics.DrawString(text, font, fg, textBounds, format);
        }

        /// <summary>
        /// Draws a running-text names list. The pieces were measured and positioned by
        /// Analyzer.PlacePersonNamesFlow with the settings of <see cref="NameFlowStyle"/>, which
        /// must therefore be used here as well.
        /// </summary>
        private static void DrawNameFlow(IReadOnlyList<NameFlowRenderItem> items, Bitmap bmp, FontFamily fontFamily, float fontSize, int offset)
        {
            using var g = Graphics.FromImage(bmp);
            applyHighQualityRenderMode(g);
            g.TextRenderingHint = NameFlowStyle.TextRenderingHint;

            using var font = new Font(fontFamily, fontSize, FontStyle.Regular, GraphicsUnit.Pixel);
            using var boldFont = new Font(fontFamily, fontSize, NameFlowStyle.RowTextStyle(fontFamily), GraphicsUnit.Pixel);
            using Brush textBrush = new SolidBrush(TextLabel.Style.FontColor);
            using var format = NameFlowStyle.CreateStringFormat();

            foreach (var item in items)
            {
                g.DrawString(item.Text, item.Bold ? boldFont : font, textBrush, new PointF((float)item.X, offset + (float)item.Y), format);
            }
        }

        private static void DrawNames(List<TextLabel> names, IReadOnlyList<NameListDividerRenderItem> rowDividers, Bitmap bmp, Font font, int offset)
        {
            using var g = Graphics.FromImage(bmp);
            applyHighQualityRenderMode(g);

            using Brush textBrush = new SolidBrush(TextLabel.Style.FontColor);
            using Pen borderPen = new Pen(Color.FromArgb(180, 120, 120, 120), NamesTableLayout.BitmapBorderWidth);

            using var numberFormat = new StringFormat
            {
                Alignment = StringAlignment.Center,
                LineAlignment = StringAlignment.Center,
                // A number is never broken over two lines, where its second half would be clipped
                FormatFlags = StringFormatFlags.NoWrap | StringFormatFlags.NoClip
            };

            using var nameFormat = new StringFormat
            {
                Alignment = StringAlignment.Near,
                LineAlignment = StringAlignment.Center,
                Trimming = StringTrimming.Word
            };

            foreach (var divider in rowDividers)
            {
                var dividerRect = new RectangleF(
                    (float)divider.X,
                    offset + (float)divider.Y,
                    (float)divider.Width,
                    (float)divider.Height);

                g.DrawLine(borderPen, dividerRect.Left, dividerRect.Bottom, dividerRect.Right, dividerRect.Bottom);

                var paddedDividerRect = new RectangleF(
                    dividerRect.X + NamesTableLayout.BitmapCellPaddingX,
                    dividerRect.Y,
                    Math.Max(1, dividerRect.Width - 2 * NamesTableLayout.BitmapCellPaddingX),
                    dividerRect.Height);
                g.DrawString(divider.Text, font, textBrush, paddedDividerRect, nameFormat);
            }

            foreach (var name in names)
            {
                var rowRect = new RectangleF((float)name.X, offset + (float)name.Y, (float)name.W, (float)name.H);
                var numberColumnWidth = (float)Math.Min(rowRect.Width, name.NumberColumnWidth);
                var numberRect = new RectangleF(rowRect.X, rowRect.Y, numberColumnWidth, rowRect.Height);
                var nameRect = new RectangleF(rowRect.X + numberColumnWidth, rowRect.Y, rowRect.Width - numberColumnWidth, rowRect.Height);

                g.DrawRectangle(borderPen, rowRect.X, rowRect.Y, rowRect.Width, rowRect.Height);
                g.DrawLine(borderPen, numberRect.Right, rowRect.Top, numberRect.Right, rowRect.Bottom);

                g.DrawString(name.Person.Label.Number.ToString(), font, textBrush, numberRect, numberFormat);

                var paddedNameRect = new RectangleF(
                    nameRect.X + NamesTableLayout.BitmapCellPaddingX,
                    nameRect.Y,
                    Math.Max(1, nameRect.Width - 2 * NamesTableLayout.BitmapCellPaddingX),
                    nameRect.Height);
                g.DrawString(name.Person.Name.Text ?? string.Empty, font, textBrush, paddedNameRect, nameFormat);
            }
        }

        private static void drawImageId(Graphics g, ImageIdManager idm, int titleOffset, int imageWidth, int imageHeight)
        {
            if (string.IsNullOrWhiteSpace(idm.ImageId) || !idm.IsEnabled)
            {
                return;
            }

            var fontSize = idm.FontSize.toGdiFontSize(g);
            using var font = new Font(idm.FontFamily, fontSize);
            using Brush bg = new SolidBrush(idm.BackgroundColor);
            using Brush fg = new SolidBrush(idm.FontColor);

            var bounds = new RectangleF(0, titleOffset + imageHeight, imageWidth, (float)idm.LineHeight);
            g.FillRectangle(bg, bounds);

            var textSize = g.MeasureString(idm.ImageId, font);
            const float textPadding = 8f;
            var textX = bounds.Right - textSize.Width - textPadding;
            var textY = bounds.Top + Math.Max(0, (bounds.Height - textSize.Height) / 2f);
            g.DrawString(idm.ImageId, font, fg, new PointF(textX, textY));
        }

        /// <summary>
        /// Captures a rectangular pixel region from the bitmap and encodes it as PNG.
        /// Adds a 1px margin to cover GDI+ anti-aliasing bleed at ellipse edges.
        /// </summary>
        private static PatchData capturePatch(Bitmap bmp, RectangleF region)
        {
            // Expand to integer pixel grid: floor(origin) → ceil(origin + size), plus 1px AA margin
            const int margin = 1;
            int left = Math.Max(0, (int)Math.Floor(region.X) - margin);
            int top = Math.Max(0, (int)Math.Floor(region.Y) - margin);
            int right = Math.Min(bmp.Width, (int)Math.Ceiling(region.X + region.Width) + margin);
            int bottom = Math.Min(bmp.Height, (int)Math.Ceiling(region.Y + region.Height) + margin);

            var rect = new Rectangle(left, top, right - left, bottom - top);
            using var patch = bmp.Clone(rect, bmp.PixelFormat);
            using var ms = new MemoryStream();
            patch.Save(ms, ImageFormat.Png);
            return new PatchData(rect.X, rect.Y, rect.Width, rect.Height, ms.ToArray());
        }

        internal static Bitmap? ToPhotoWithLabelsBitmap(this ImageVM model)
        {
            if (model?.Bitmap is null)
            {
                return null;
            }

            var labels = model.Persons.Select(p => p.Label).ToList();
            var bitmap = new Bitmap(model.Bitmap);
            DrawLabels(labels, bitmap, 0);
            return bitmap;
        }

        internal static NumberedBitmapResult? ToNumberedBitmap(this ImageVM model, LabelManager lm, NameManager nm, TitleManager tm, ImageInfoManager iim, ImageIdManager idm)
        {
            if (model?.Bitmap is null) return null;

            nm.ShowNames();

            var names = model.Persons.Select(p => p.Name).ToList();
            var labels = model.Persons.Select(p => p.Label).ToList();

            bool hasNames = nm.IsEnabled && names.Count > 0;
            bool hasImageId = idm.IsEnabled && !string.IsNullOrWhiteSpace(idm.ImageId);
            bool hasTitle = tm.IsEnabled && !string.IsNullOrEmpty(tm.Title);
            bool hasImageInfo = iim.IsEnabled && !string.IsNullOrEmpty(iim.ImageInfo);
            bool hasTopText = hasTitle || hasImageInfo;
            bool hasFooter = hasNames || hasImageId;

            var oldWidth = model.Bitmap.Width;
            var oldHeight = model.Bitmap.Height;
            var namesRegion = hasNames ? model.NamesRegion : NamesRegion.None;
            bool namesBeside = hasNames && namesRegion.Beside;
            int titleHeight = hasTopText ? model.TitleBandPixelHeight(nm, tm, iim) : 0;
            int imageIdHeight = hasImageId ? (int)Math.Ceiling(idm.LineHeight) : 0;
            int namesHeight = hasNames ? (int)Math.Ceiling(namesRegion.Height) : 0;
            int namesWidth = namesBeside ? (int)Math.Ceiling(namesRegion.Width) : 0;

            // Composite: [title | photo (+ names column beside) | image ID | names below]. The title
            // spans the full width; a names column is top-aligned with the photo and the canvas
            // grows downward if the table is taller than photo + ID line.
            int newWidth = oldWidth + namesWidth;
            int contentHeight = namesBeside
                ? Math.Max(oldHeight + imageIdHeight, namesHeight)
                : oldHeight + imageIdHeight + namesHeight;
            int newHeight = titleHeight + contentHeight;
            var bmpFinal = new Bitmap(newWidth, newHeight);
            using var g = Graphics.FromImage(bmpFinal);

            g.DrawImage(model.Bitmap, new Rectangle(0, titleHeight, oldWidth, oldHeight), new Rectangle(0, 0, oldWidth, oldHeight), GraphicsUnit.Pixel);

            if (hasTopText)
            {
                var titleBlockHeight = hasTitle ? Analyzer.GetTextBlockHeight(tm.Title, tm.FontFamily, tm.FontSize) : 0;
                var infoBlockHeight = hasImageInfo ? Analyzer.GetTextBlockHeight(iim.ImageInfo, iim.FontFamily, iim.FontSize) : 0;
                var totalMeasuredHeight = Math.Max(1, titleBlockHeight + infoBlockHeight);
                float currentTop = 0;

                if (hasTitle)
                {
                    var blockHeight = hasImageInfo
                        ? (float)Math.Round(titleHeight * (titleBlockHeight / totalMeasuredHeight))
                        : titleHeight;
                    var titleBounds = new RectangleF(0, currentTop, bmpFinal.Width, blockHeight);
                    drawTopTextBlock(g, tm.Title, tm.FontFamily, tm.FontSize.toGdiFontSize(g), tm.BackgroundColor, tm.FontColor, titleBounds, tm.Alignment);
                    currentTop += blockHeight;
                }

                if (hasImageInfo)
                {
                    var remainingHeight = Math.Max(0, titleHeight - currentTop);
                    var infoBounds = new RectangleF(0, currentTop, bmpFinal.Width, remainingHeight);
                    drawTopTextBlock(g, iim.ImageInfo, iim.FontFamily, iim.FontSize.toGdiFontSize(g), iim.BackgroundColor, iim.FontColor, infoBounds, iim.Alignment);
                }
            }
            if (hasFooter)
            {
                if (hasImageId)
                {
                    drawImageId(g, idm, titleHeight, oldWidth, oldHeight);
                }

                if (hasNames)
                {
                    using Brush bg = new SolidBrush(nm.BackgroundColor);
                    if (namesBeside)
                    {
                        g.FillRectangle(bg, new Rectangle(oldWidth, titleHeight, namesWidth, contentHeight));

                        // Table taller than the photo: paint the strip under photo + ID line as well
                        var belowPhoto = contentHeight - oldHeight - imageIdHeight;
                        if (belowPhoto > 0)
                        {
                            g.FillRectangle(bg, new Rectangle(0, titleHeight + oldHeight + imageIdHeight, oldWidth, belowPhoto));
                        }
                    }
                    else
                    {
                        g.FillRectangle(bg, new Rectangle(0, titleHeight + oldHeight + imageIdHeight, oldWidth, namesHeight));
                    }

                    var fontSize = (float)Math.Max(1d, TextLabel.Style.FontSize);
                    if (nm.LayoutMode == NamesLayoutMode.Flow)
                    {
                        DrawNameFlow(nm.FlowItems, bmpFinal, nm.FontFamily, fontSize, titleHeight);
                    }
                    else
                    {
                        using var font = new Font(nm.FontFamily, fontSize, FontStyle.Regular, GraphicsUnit.Pixel);
                        DrawNames(names.Where(name => name.Visible).ToList(), nm.RowDividers, bmpFinal, font, titleHeight);
                    }
                }
            }

            // Capture patches BEFORE drawing labels (Approach B — pre-JPEG pixels)
            g.Flush(); // ensure all drawing above is committed
            var patches = new List<PatchData>(labels.Count);
            const float patchScaleFactor = 1.2f;
            var labelDiameter = MarkerLabel.Style.Diameter;
            var patchDiameter = labelDiameter * patchScaleFactor;
            var patchPadding = (patchDiameter - labelDiameter) / 2f;

            foreach (var label in labels)
            {
                var region = new RectangleF(
                    (float)label.X - patchPadding,
                    (float)label.Y + titleHeight - patchPadding,
                    patchDiameter,
                    patchDiameter);
                patches.Add(capturePatch(bmpFinal, region));
            }

            DrawLabels(labels, bmpFinal, titleHeight);

            bmpFinal.CopyMetadataFrom(model.OriginalPropertyItems);
            bmpFinal.ApplySoftwareTag();

            // The metadata JSON travels in its own APP4 segment (see AppSegmentIO), not in EXIF
            model.UpdateMetadataBeforeSave(lm, nm, tm, iim, idm);
            var metadataJson = model.CurrentMetadata!.ToJson();

            return new NumberedBitmapResult(bmpFinal, metadataJson, patches);
        }
    }
}
