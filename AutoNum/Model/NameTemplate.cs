using System.IO;
using System.Text;

namespace AutoNumber.Model;

/// <summary>
/// One image of a name template: a form that people without AutoNumber fill in with the names,
/// as a Word document (<see cref="WordNameTemplate"/>) or plain text.
/// </summary>
/// <param name="FileName">The numbered image this belongs to, as shown to the reader.</param>
/// <param name="Width">Size of the image that the persons' positions refer to.</param>
/// <param name="Photo">The photo with its numbers as JPEG, reduced for sending by e-mail.</param>
internal sealed record NameTemplateImage(
    string FileName, string Title, string Description, string ImageId,
    int Width, int Height, byte[] Photo, int PhotoWidth, int PhotoHeight,
    IReadOnlyList<NameTemplateGroup> Groups);

/// <summary>Persons below one row divider; no heading if there are none.</summary>
internal sealed record NameTemplateGroup(string? Heading, IReadOnlyList<NameTemplatePerson> Persons);

/// <summary>X and Y are the center of the number in the image.</summary>
internal sealed record NameTemplatePerson(int Number, string Name, double X, double Y);

internal static class NameTemplate
{
    public const string WordExtension = ".docx";
    public const string TextExtension = ".txt";

    /// <summary>Writes the template in the format of the file name's extension.</summary>
    public static void Write(string filename, IReadOnlyList<NameTemplateImage> images)
    {
        // Complete in memory first, so that an error doesn't leave half a file
        var bytes = string.Equals(Path.GetExtension(filename), TextExtension, StringComparison.OrdinalIgnoreCase)
            ? CreateText(images)
            : WordNameTemplate.Create(images);
        File.WriteAllBytes(filename, bytes);
    }

    private static byte[] CreateText(IReadOnlyList<NameTemplateImage> images)
    {
        var text = new StringBuilder();
        text.AppendLine("Bitte tragen Sie die Namen hinter dem Gleichheitszeichen ein, zum Beispiel: 4 = Maria Huber");
        text.AppendLine("Unbekannte Personen lassen Sie einfach frei.");

        foreach (var image in images)
        {
            text.AppendLine().AppendLine();
            text.AppendLine($"=== {image.FileName} ===");
            if (!string.IsNullOrWhiteSpace(image.Title)) text.AppendLine(image.Title.Trim());
            if (!string.IsNullOrWhiteSpace(image.Description)) text.AppendLine(image.Description.Trim());
            if (!string.IsNullOrWhiteSpace(image.ImageId)) text.AppendLine($"Bild-ID: {image.ImageId.Trim()}");

            foreach (var group in image.Groups)
            {
                text.AppendLine();
                if (group.Heading is not null) text.AppendLine(group.Heading);
                foreach (var person in group.Persons)
                {
                    text.AppendLine($"{person.Number} = {person.Name.ReplaceLineEndings(" ")}");
                }
            }
        }

        var encoding = new UTF8Encoding(true);
        return [.. encoding.GetPreamble(), .. encoding.GetBytes(text.ToString().ReplaceLineEndings("\r\n"))];
    }
}
