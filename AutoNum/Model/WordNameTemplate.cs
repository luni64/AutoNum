using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using System.IO;
using System.Xml;
using System.Xml.Linq;
using A = DocumentFormat.OpenXml.Drawing;
using Pic = DocumentFormat.OpenXml.Drawing.Pictures;
using Wp = DocumentFormat.OpenXml.Drawing.Wordprocessing;

namespace AutoNumber.Model;

/// <summary>
/// The Word version of the name template: per image a heading, a short instruction, the photo with
/// its numbers and a table Nr. | Name | Bemerkung, each image starting on a new page.
/// <para>
/// For reading the names back in later (#32), an invisible custom XML part records the format
/// version and for each image its file, size and the position of each number; the caption of each
/// table (only visible in the table's properties) says which image it belongs to.
/// </para>
/// </summary>
internal static class WordNameTemplate
{
    private static readonly XNamespace DataNamespace = "urn:autonumber:name-template";
    private const string DataVersion = "1";

    private const string TitleStyle = "ImageTitle", FileStyle = "ImageFile", CellStyle = "TableCell";

    // Lengths in twips (1/1440 inch)
    private const int PageWidth = 11906, PageHeight = 16838, Margin = 1021; // A4, 1.8 cm
    private const int ContentWidth = PageWidth - 2 * Margin;
    private const int NumberColumn = 800, NameColumn = 4800, RemarkColumn = ContentWidth - NumberColumn - NameColumn;
    private const long EmuPerTwip = 635;
    private const long MaxPhotoWidth = ContentWidth * EmuPerTwip, MaxPhotoHeight = 7000 * EmuPerTwip;

    // Estimated heights in twips, to see whether the names fit below the photo
    private const int LineHeight = 270, RowHeight = 375, PersonRowHeight = 445, FitReserve = 250;
    private const double MinPhotoShrink = 0.7;

    private const string Instruction = "Bitte tragen Sie die Namen zu den Nummern im Bild ein. Unbekannte Personen lassen Sie einfach frei. "
        + "Unter „Bemerkung“ ist Platz für alles Weitere, zum Beispiel Geburts- und Sterbedaten, Verwandtschaft oder Geburtsname.";

    public static byte[] Create(IReadOnlyList<NameTemplateImage> images)
    {
        using var stream = new MemoryStream();
        using (var document = WordprocessingDocument.Create(stream, WordprocessingDocumentType.Document))
        {
            document.PackageProperties.Title = images.Count == 1 ? Clean(images[0].FileName) : "Namensvorlage";
            document.PackageProperties.Creator = "AutoNumber";
            document.PackageProperties.Created = DateTime.Now;

            var main = document.AddMainDocumentPart();
            main.AddNewPart<StyleDefinitionsPart>().Styles = CreateStyles();
            // Without it, Word opens the document in the compatibility mode for Word 2007
            main.AddNewPart<DocumentSettingsPart>().Settings = new Settings(new Compatibility(new CompatibilitySetting
            {
                Name = CompatSettingNameValues.CompatibilityMode, Uri = "http://schemas.microsoft.com/office/word", Val = "15"
            }));
            var body = new Body();
            main.Document = new Document(body);

            for (int i = 0; i < images.Count; i++)
            {
                AddImage(main, body, images[i], i + 1);
            }

            // Word requires a paragraph after a table at the end. It is tiny and hidden, because after a
            // table that just fills the page it would otherwise add an empty one.
            body.Append(new Paragraph(new ParagraphProperties(
                new SpacingBetweenLines { After = "0", Line = "20", LineRule = LineSpacingRuleValues.Exact },
                new ParagraphMarkRunProperties(new Vanish()))));

            body.Append(new SectionProperties(
                new FooterReference { Type = HeaderFooterValues.Default, Id = main.GetIdOfPart(AddFooter(main)) },
                new PageSize { Width = PageWidth, Height = PageHeight },
                new PageMargin { Top = Margin, Bottom = Margin, Left = Margin, Right = Margin, Header = 500, Footer = 500, Gutter = 0 }));

            var data = main.AddCustomXmlPart(CustomXmlPartType.CustomXml);
            using var dataStream = data.GetStream(FileMode.Create);
            CreateData(images).Save(dataStream);
        }
        return stream.ToArray();
    }

    private static void AddImage(MainDocumentPart main, Body body, NameTemplateImage image, int index)
    {
        bool hasTitle = !string.IsNullOrWhiteSpace(image.Title);
        var heading = Text(hasTitle ? image.Title : image.FileName, TitleStyle);
        if (index > 1)
        {
            heading.ParagraphProperties!.PageBreakBefore = new PageBreakBefore();
        }
        body.Append(heading);

        if (hasTitle) body.Append(Text(image.FileName, FileStyle));
        if (!string.IsNullOrWhiteSpace(image.ImageId)) body.Append(Text($"Bild-ID: {image.ImageId}", FileStyle));
        if (!string.IsNullOrWhiteSpace(image.Description)) body.Append(Text(image.Description));
        body.Append(CreatePhoto(main, image, index));
        body.Append(Text(Instruction));
        body.Append(CreateTable(image, index));
    }

    /// <summary>
    /// Photo size in EMU. If only the last few names would end up on a second page, the photo is made
    /// a little smaller so that everything fits on one. With many names it keeps its full size.
    /// </summary>
    private static (long Width, long Height) GetPhotoSize(NameTemplateImage image)
    {
        double scale = Math.Min((double)MaxPhotoWidth / image.PhotoWidth, (double)MaxPhotoHeight / image.PhotoHeight);
        double available = (PageHeight - 2 * Margin - FitReserve - EstimateHeightWithoutPhoto(image)) * EmuPerTwip;
        double shrink = available / (image.PhotoHeight * scale);
        if (shrink is >= MinPhotoShrink and < 1) scale *= shrink;
        return ((long)(image.PhotoWidth * scale), (long)(image.PhotoHeight * scale));
    }

    private static int EstimateHeightWithoutPhoto(NameTemplateImage image)
    {
        const int charsPerLine = 80, charsPerTitleLine = 50, charsPerName = 36;
        bool hasTitle = !string.IsNullOrWhiteSpace(image.Title);

        int height = Lines(hasTitle ? image.Title : image.FileName, charsPerTitleLine) * 390 + 60;
        if (hasTitle) height += Lines(image.FileName, charsPerLine) * 220 + 60;
        if (!string.IsNullOrWhiteSpace(image.ImageId)) height += Lines(image.ImageId, charsPerLine) * 220 + 60;
        if (!string.IsNullOrWhiteSpace(image.Description)) height += Lines(image.Description, charsPerLine) * LineHeight + 120;
        height += 120; // below the photo
        height += Lines(Instruction, charsPerLine) * LineHeight + 120;

        height += RowHeight; // table header
        foreach (var group in image.Groups)
        {
            if (group.Heading is not null) height += RowHeight + (Lines(group.Heading, charsPerLine) - 1) * LineHeight;
            height += group.Persons.Sum(person => PersonRowHeight + (Lines(person.Name, charsPerName) - 1) * LineHeight);
        }
        return height;

        static int Lines(string text, int charsPerLine) =>
            text.Trim().ReplaceLineEndings("\n").Split('\n').Sum(line => Math.Max(1, (line.Length + charsPerLine - 1) / charsPerLine));
    }

    private static Paragraph Text(string text, string? style = null)
    {
        var run = new Run();
        var lines = Clean(text.Trim()).ReplaceLineEndings("\n").Split('\n');
        for (int i = 0; i < lines.Length; i++)
        {
            if (i > 0) run.Append(new Break());
            run.Append(new Text(lines[i]) { Space = SpaceProcessingModeValues.Preserve });
        }

        var properties = new ParagraphProperties();
        if (style is not null) properties.ParagraphStyleId = new ParagraphStyleId { Val = style };
        return new Paragraph(properties, run);
    }

    /// <summary>Removes control characters, which can't be stored in XML.</summary>
    private static string Clean(string text) =>
        string.Concat(text.EnumerateRunes().Select(rune => rune.ToString()).Where(s => s.Length > 1 || XmlConvert.IsXmlChar(s[0])));

    private static Paragraph CreatePhoto(MainDocumentPart main, NameTemplateImage image, int index)
    {
        var part = main.AddImagePart(ImagePartType.Jpeg);
        using (var photo = new MemoryStream(image.Photo))
        {
            part.FeedData(photo);
        }

        var (width, height) = GetPhotoSize(image);
        uint id = (uint)index;
        var name = Clean(image.FileName);

        var picture = new Pic.Picture(
            new Pic.NonVisualPictureProperties(
                new Pic.NonVisualDrawingProperties { Id = id, Name = name },
                new Pic.NonVisualPictureDrawingProperties()),
            new Pic.BlipFill(
                new A.Blip { Embed = main.GetIdOfPart(part) },
                new A.Stretch(new A.FillRectangle())),
            new Pic.ShapeProperties(
                new A.Transform2D(new A.Offset { X = 0, Y = 0 }, new A.Extents { Cx = width, Cy = height }),
                new A.PresetGeometry(new A.AdjustValueList()) { Preset = A.ShapeTypeValues.Rectangle }));

        var inline = new Wp.Inline(
            new Wp.Extent { Cx = width, Cy = height },
            new Wp.DocProperties { Id = id, Name = name, Description = $"Foto mit Nummern: {name}" },
            new Wp.NonVisualGraphicFrameDrawingProperties(new A.GraphicFrameLocks { NoChangeAspect = true }),
            new A.Graphic(new A.GraphicData(picture) { Uri = "http://schemas.openxmlformats.org/drawingml/2006/picture" }))
        { DistanceFromTop = 0, DistanceFromBottom = 0, DistanceFromLeft = 0, DistanceFromRight = 0 };

        return new Paragraph(
            new ParagraphProperties(new Justification { Val = JustificationValues.Center }),
            new Run(new Drawing(inline)));
    }

    private static Table CreateTable(NameTemplateImage image, int index)
    {
        var table = new Table(
            new TableProperties(
                new TableWidth { Width = ContentWidth.ToString(), Type = TableWidthUnitValues.Dxa },
                CreateBorders(),
                new TableLayout { Type = TableLayoutValues.Fixed },
                new TableCellMarginDefault(
                    new TopMargin { Width = "50", Type = TableWidthUnitValues.Dxa },
                    new TableCellLeftMargin { Width = 100, Type = TableWidthValues.Dxa },
                    new BottomMargin { Width = "50", Type = TableWidthUnitValues.Dxa },
                    new TableCellRightMargin { Width = 100, Type = TableWidthValues.Dxa }),
                new TableCaption { Val = $"AutoNumber {index}" }),
            new TableGrid(
                new GridColumn { Width = NumberColumn.ToString() },
                new GridColumn { Width = NameColumn.ToString() },
                new GridColumn { Width = RemarkColumn.ToString() }));

        // The header row is repeated on every page
        table.Append(new TableRow(
            new TableRowProperties(new CantSplit(), new TableHeader()),
            Cell("Nr.", NumberColumn, bold: true, shaded: true),
            Cell("Name", NameColumn, bold: true, shaded: true),
            Cell("Bemerkung", RemarkColumn, bold: true, shaded: true)));

        foreach (var group in image.Groups)
        {
            if (group.Heading is not null)
            {
                var divider = Cell(group.Heading, ContentWidth, bold: true, span: 3);
                KeepWithNext(divider);
                table.Append(new TableRow(new TableRowProperties(new CantSplit()), divider));
            }

            foreach (var person in group.Persons)
            {
                // High enough to fill in by hand
                table.Append(new TableRow(
                    new TableRowProperties(new CantSplit(), new TableRowHeight { Val = 340, HeightType = HeightRuleValues.AtLeast }),
                    Cell(person.Number.ToString(), NumberColumn),
                    Cell(person.Name, NameColumn),
                    Cell(string.Empty, RemarkColumn)));
            }
        }

        // If there is a page break after all, the last names stay together instead of one being left alone
        foreach (var cell in table.Elements<TableRow>().Skip(1).TakeLast(3).SkipLast(1).SelectMany(row => row.Elements<TableCell>()))
        {
            KeepWithNext(cell);
        }
        return table;
    }

    private static void KeepWithNext(TableCell cell) =>
        cell.GetFirstChild<Paragraph>()!.ParagraphProperties!.KeepNext = new KeepNext();

    private static TableBorders CreateBorders()
    {
        static T Border<T>() where T : BorderType, new() => new() { Val = BorderValues.Single, Size = 4, Color = "A6A6A6" };
        return new TableBorders(Border<TopBorder>(), Border<LeftBorder>(), Border<BottomBorder>(), Border<RightBorder>(),
            Border<InsideHorizontalBorder>(), Border<InsideVerticalBorder>());
    }

    private static TableCell Cell(string text, int width, bool bold = false, bool shaded = false, int span = 1)
    {
        var properties = new TableCellProperties(new TableCellWidth { Width = width.ToString(), Type = TableWidthUnitValues.Dxa });
        if (span > 1) properties.Append(new GridSpan { Val = span });
        if (shaded) properties.Append(new Shading { Val = ShadingPatternValues.Clear, Color = "auto", Fill = "E7EEF7" });
        properties.Append(new TableCellVerticalAlignment { Val = TableVerticalAlignmentValues.Center });

        var paragraph = Text(text, CellStyle);
        if (bold) paragraph.GetFirstChild<Run>()!.PrependChild(new RunProperties(new Bold()));
        return new TableCell(properties, paragraph);
    }

    private static FooterPart AddFooter(MainDocumentPart main)
    {
        var part = main.AddNewPart<FooterPart>();
        part.Footer = new Footer(new Paragraph(
            new ParagraphProperties(new ParagraphStyleId { Val = FileStyle }, new Justification { Val = JustificationValues.Right }),
            new Run(new Text("Seite ") { Space = SpaceProcessingModeValues.Preserve }),
            new SimpleField(new Run(new Text("1"))) { Instruction = " PAGE " }));
        return part;
    }

    private static Styles CreateStyles()
    {
        // Names would be underlined as spelling mistakes, hence NoProof in the table
        return new Styles(
            new DocDefaults(
                new RunPropertiesDefault(new RunPropertiesBaseStyle(
                    new RunFonts { Ascii = "Calibri", HighAnsi = "Calibri", ComplexScript = "Calibri" },
                    new FontSize { Val = "22" },
                    new Languages { Val = "de-DE" })),
                new ParagraphPropertiesDefault(new ParagraphPropertiesBaseStyle(
                    new SpacingBetweenLines { After = "120" }))),
            new Style(new StyleName { Val = "Normal" }) { Type = StyleValues.Paragraph, StyleId = "Normal", Default = true },
            Custom(TitleStyle, "Bildtitel", "60", new StyleRunProperties(new Bold(), new FontSize { Val = "32" }), new KeepNext(), new OutlineLevel { Val = 0 }),
            Custom(FileStyle, "Bilddatei", "60", new StyleRunProperties(new NoProof(), new Color { Val = "666666" }, new FontSize { Val = "18" })),
            Custom(CellStyle, "Tabellenzelle", "0", new StyleRunProperties(new NoProof())));

        static Style Custom(string id, string name, string spaceAfter, StyleRunProperties run, KeepNext? keepNext = null, OutlineLevel? outline = null)
        {
            var paragraph = new StyleParagraphProperties();
            if (keepNext is not null) paragraph.Append(keepNext);
            paragraph.Append(new SpacingBetweenLines { After = spaceAfter });
            if (outline is not null) paragraph.Append(outline);
            return new Style(new StyleName { Val = name }, new BasedOn { Val = "Normal" }, paragraph, run)
            { Type = StyleValues.Paragraph, StyleId = id, CustomStyle = true };
        }
    }

    private static XDocument CreateData(IReadOnlyList<NameTemplateImage> images) => new(
        new XElement(DataNamespace + "nameTemplate",
            new XAttribute("version", DataVersion),
            images.Select((image, i) => new XElement(DataNamespace + "image",
                new XAttribute("index", i + 1),
                new XAttribute("file", Clean(image.FileName)),
                new XAttribute("imageId", Clean(image.ImageId)),
                new XAttribute("width", image.Width),
                new XAttribute("height", image.Height),
                image.Groups.SelectMany(group => group.Persons).Select(person => new XElement(DataNamespace + "person",
                    new XAttribute("number", person.Number),
                    new XAttribute("x", Math.Round(person.X, 1)),
                    new XAttribute("y", Math.Round(person.Y, 1))))))));
}
