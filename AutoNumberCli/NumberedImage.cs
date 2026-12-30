using AutoNumber.Model;
using System.Drawing;
using System.IO;

namespace AutoNumber.Cli;

/// <summary>
/// One numbered person as the tools report it. <paramref name="Row"/> is the row as the names list
/// of the image prints it ("Reihe 2"), 0 when the image is not divided into rows.
/// </summary>
public sealed record PersonInfo(int Number, int Row, string Name)
{
    /// <summary>Centre of the number in pixels of the photo (without title and names list); only on request.</summary>
    public int? X { get; init; }
    public int? Y { get; init; }
}

/// <summary>What a file saved by AutoNumber says about its picture.</summary>
public sealed record ImageInfo(
    string File,
    string Format,
    string Title,
    string Description,
    string ImageId,
    int PersonCount,
    int NamedCount,
    int RowCount,
    string RowOrder,
    IReadOnlyList<PersonInfo> Persons)
{
    /// <summary>When the file was last written (local time).</summary>
    public string? Modified { get; init; }

    /// <summary>
    /// Hidden ID of the photo, the same in every saved version of it. Absent in files saved before
    /// AutoNumber 2.7.
    /// </summary>
    public string? PhotoId { get; init; }

    /// <summary>File name of the photo the numbering started from; the same for versions of one photo.</summary>
    public string? SourcePhoto { get; init; }

    /// <summary>Size of the photo itself in pixels, without title and names list.</summary>
    public int? PhotoWidth { get; init; }
    public int? PhotoHeight { get; init; }

    /// <summary>Compact listing only: the numbers without a name, which are then left out of <see cref="Persons"/>.</summary>
    public IReadOnlyList<int>? Unnamed { get; init; }
}

/// <summary>
/// A file saved by AutoNumber (numbered JPG or editable PDF), read without the app's view models:
/// the embedded metadata plus what is needed to find the numbers in the picture.
/// </summary>
internal sealed class NumberedImage
{
    private static readonly string[] jpegExtensions = [".jpg", ".jpeg"];

    public required string Path { get; init; }
    public required bool IsPdf { get; init; }
    public required AutoNumMetaData_V1 Metadata { get; init; }

    /// <summary>The picture bytes: the saved JPG itself, or the clean photo inside a PDF.</summary>
    public required byte[] PictureBytes { get; init; }

    public static bool IsCandidate(string path)
    {
        var extension = System.IO.Path.GetExtension(path);
        return extension.Equals(".pdf", StringComparison.OrdinalIgnoreCase)
            || jpegExtensions.Contains(extension, StringComparer.OrdinalIgnoreCase);
    }

    /// <summary>Reads the file; null when it carries no AutoNumber data.</summary>
    public static NumberedImage? TryRead(string path)
    {
        if (!IsCandidate(path))
        {
            return null;
        }

        return System.IO.Path.GetExtension(path).Equals(".pdf", StringComparison.OrdinalIgnoreCase)
            ? tryReadPdf(path)
            : tryReadJpeg(path);
    }

    private static NumberedImage? tryReadJpeg(string path)
    {
        var bytes = File.ReadAllBytes(path);
        AutoNumMetaData_V1? metadata = null;

        if (AppSegmentIO.ReadMetadataJson(bytes) is string json)
        {
            AutoNumMetaData_V1.FromJson(json, out metadata);
        }
        else
        {
            // Files from AutoNumber 2.4 and older keep the data in the EXIF UserComment
            try
            {
                using var bitmap = BitmapExtensions.LoadBitmapFromBytes(bytes);
                metadata = bitmap.GetLegacyMetadata();
            }
            catch (ArgumentException)
            {
                // Not a picture GDI+ can read
            }
        }

        return metadata is null ? null : new NumberedImage { Path = path, IsPdf = false, Metadata = metadata, PictureBytes = bytes };
    }

    private static NumberedImage? tryReadPdf(string path)
    {
        if (!PdfPayloadStore.TryExtractPayloadFromPdfAttachment(path, out var zip) || zip is null
            || !PdfPayloadStore.TryReadPayloadZip(zip, out var payload) || payload is null)
        {
            return null;
        }

        return new NumberedImage { Path = path, IsPdf = true, Metadata = payload.Metadata, PictureBytes = payload.BaseImageBytes };
    }

    public const string RowsTopToBottom = "topToBottom";
    public const string RowsBottomToTop = "bottomToTop";
    public const string RowsAreGroups = "groups";
    public const string RowsNone = "none";

    /// <param name="positions">Add the position of each number in the photo.</param>
    /// <param name="compact">List only persons with a name and give the other numbers as a plain list.</param>
    public ImageInfo ToInfo(bool positions = false, bool compact = false)
    {
        var labelled = Metadata.Persons.Where(p => p.Label is not null).ToList();
        var (rowOf, rowOrder) = rows(labelled);
        // Before V5 the stored position was the label's top-left corner
        double storedSize = Metadata.LabelsSize;
        double cornerOffset = Metadata is AutoNumMetaData_V5 || !double.IsFinite(storedSize) || storedSize <= 0 ? 0 : storedSize / 2;

        var persons = labelled
            .OrderBy(p => p.Label.Number)
            .Select(p => new PersonInfo(p.Label.Number, rowOf(p), (p.Name?.Text ?? string.Empty).Trim())
            {
                X = positions ? (int)Math.Round(p.Label.CenterX + cornerOffset) : null,
                Y = positions ? (int)Math.Round(p.Label.CenterY + cornerOffset) : null,
            })
            .ToList();
        var v2 = Metadata as AutoNumMetaData_V2;
        bool hasPhotoSize = v2 is { OriginalImageWidth: > 0, OriginalImageHeight: > 0 };

        return new ImageInfo(
            Path,
            IsPdf ? "pdf" : "jpg",
            Metadata.Title ?? string.Empty,
            Metadata.ImageInfo ?? string.Empty,
            Metadata.ImageId ?? string.Empty,
            persons.Count,
            persons.Count(p => p.Name.Length > 0),
            // The highest row, not the number of rows in use: a row can be empty
            persons.Select(p => p.Row).DefaultIfEmpty(0).Max(),
            rowOrder,
            compact ? persons.Where(p => p.Name.Length > 0).ToList() : persons)
        {
            Modified = File.GetLastWriteTime(Path).ToString("yyyy-MM-dd HH:mm"),
            PhotoId = string.IsNullOrWhiteSpace(Metadata.PhotoId) ? null : Metadata.PhotoId,
            SourcePhoto = string.IsNullOrWhiteSpace(Metadata.OriginalImage) ? null : System.IO.Path.GetFileName(Metadata.OriginalImage),
            PhotoWidth = hasPhotoSize ? v2!.OriginalImageWidth : null,
            PhotoHeight = hasPhotoSize ? v2!.OriginalImageHeight : null,
            Unnamed = compact ? persons.Where(p => p.Name.Length == 0).Select(p => p.Number).ToList() : null,
        };
    }

    /// <summary>
    /// Where the photo sits inside <see cref="PictureBytes"/>: the whole picture for a PDF, the part
    /// between title and names list for a saved JPG (as the app cuts it out on reopening).
    /// </summary>
    public Rectangle PhotoRegion(Size picture)
    {
        var whole = new Rectangle(Point.Empty, picture);
        if (IsPdf || Metadata is not AutoNumMetaData_V2 { OriginalImageWidth: > 0, OriginalImageHeight: > 0 } v2)
        {
            return whole;
        }

        int top = Math.Max(0, Math.Min(v2.TitleHeight, picture.Height - v2.OriginalImageHeight));
        return Rectangle.Intersect(whole, new Rectangle(0, top, v2.OriginalImageWidth, v2.OriginalImageHeight));
    }

    /// <summary>
    /// The row of a person as the app's names list shows it; keep in step with
    /// NameManager.GroupOf and NameManager.ResolveDisplayRowNumber. The stored row counts from the
    /// top and is only meaningful while the image is numbered by row: numbered left to right there
    /// are no rows, numbered manually the list is divided after the stored divider numbers. Files
    /// saved before rows existed (AutoNumber 2.1 and older) carry 0 for everybody.
    /// </summary>
    private (Func<AutoNumPerson, int> RowOf, string Order) rows(IReadOnlyList<AutoNumPerson> persons)
    {
        switch (Metadata.NumberingMode ?? NumberingMode.ByRow)
        {
            case NumberingMode.LeftToRight:
                return (_ => 0, RowsNone);

            case NumberingMode.Manual:
                var dividers = (Metadata.NamesDividerNumbers ?? string.Empty)
                    .Split([',', ';', ' '], StringSplitOptions.RemoveEmptyEntries)
                    .Select(text => int.TryParse(text, out int number) ? number : 0)
                    .Where(number => number > 0)
                    .ToList();
                return dividers.Count == 0
                    ? (_ => 0, RowsNone)
                    : (p => 1 + dividers.Count(number => number < p.Label.Number), RowsAreGroups);

            default:
                int maxRow = persons.Select(p => p.Row).DefaultIfEmpty(0).Max();
                if (maxRow <= 0)
                {
                    return (_ => 0, RowsNone);
                }

                return Metadata.NumberBottomUp == true
                    ? (p => p.Row > 0 ? maxRow - p.Row + 1 : 0, RowsBottomToTop)
                    : (p => Math.Max(0, p.Row), RowsTopToBottom);
        }
    }

    /// <summary>Diameter of the number labels in picture pixels.</summary>
    public float LabelDiameter(Size picture)
    {
        var size = Metadata.LabelsSize;
        return double.IsFinite(size) && size > 0 ? (float)size : Math.Max(picture.Width, picture.Height) / 60f;
    }

    /// <summary>
    /// Centre of each number label in the coordinates of <see cref="PictureBytes"/>. In a saved JPG
    /// the photo sits below the title band; in a PDF the picture is the photo itself.
    /// </summary>
    public IReadOnlyDictionary<int, PointF> LabelCentres(Size picture)
    {
        float diameter = LabelDiameter(picture);
        // Before V5 the stored position was the label's top-left corner
        float cornerOffset = Metadata is AutoNumMetaData_V5 ? 0f : diameter / 2f;
        float photoTop = 0f;
        if (!IsPdf && Metadata is AutoNumMetaData_V2 v2 && v2.OriginalImageHeight > 0)
        {
            photoTop = Math.Max(0, Math.Min(v2.TitleHeight, picture.Height - v2.OriginalImageHeight));
        }

        var centres = new Dictionary<int, PointF>();
        foreach (var person in Metadata.Persons.Where(p => p.Label is not null))
        {
            centres[person.Label.Number] = new PointF(person.Label.CenterX + cornerOffset, person.Label.CenterY + cornerOffset + photoTop);
        }

        return centres;
    }
}
