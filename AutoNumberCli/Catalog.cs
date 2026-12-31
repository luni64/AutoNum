using System.IO;
using System.Text.Encodings.Web;
using System.Text.Json;

namespace AutoNumber.Cli;

/// <summary>Result of reading a folder: the numbered images found and what was passed over.</summary>
public sealed record FolderListing(string Folder, int ImageCount, int FilesWithoutData, IReadOnlyList<string> Unreadable, IReadOnlyList<ImageInfo> Images)
{
    /// <summary>What to try next when nothing was found; absent otherwise.</summary>
    public string? Hint { get; init; }
}

/// <summary>
/// Reads the numbered images of a folder afresh on every call. There is no index or database on
/// purpose: the saved files are the only source.
/// </summary>
internal static class Catalog
{
    public static readonly JsonSerializerOptions Json = new()
    {
        WriteIndented = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull,
        // Names with umlauts stay readable
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
    };

    /// <param name="folder">Folder to read.</param>
    /// <param name="recursive">Include subfolders.</param>
    /// <param name="nameContains">Only images with a person whose name contains this text (case ignored); null for all.</param>
    /// <param name="compact">Per image only the named persons, the other numbers as a plain list.</param>
    /// <param name="positions">Add the position of each number in the photo.</param>
    public static FolderListing List(string folder, bool recursive, string? nameContains, bool compact = false, bool positions = false)
    {
        folder = Path.GetFullPath(folder);
        if (!Directory.Exists(folder))
        {
            throw new DirectoryNotFoundException($"Folder not found: {folder}");
        }

        var options = new EnumerationOptions { RecurseSubdirectories = recursive, IgnoreInaccessible = true };
        var images = new List<ImageInfo>();
        var unreadable = new List<string>();
        int withoutData = 0;
        int numbered = 0;

        foreach (var file in Directory.EnumerateFiles(folder, "*", options).Where(NumberedImage.IsCandidate).Where(isNoBackup).Order(StringComparer.OrdinalIgnoreCase))
        {
            try
            {
                if (NumberedImage.TryRead(file) is not { } image)
                {
                    withoutData++;
                    continue;
                }

                numbered++;
                var info = image.ToInfo(positions, compact);
                if (string.IsNullOrWhiteSpace(nameContains)
                    || info.Persons.Any(p => p.Name.Contains(nameContains.Trim(), StringComparison.CurrentCultureIgnoreCase)))
                {
                    images.Add(info);
                }
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or InvalidDataException)
            {
                unreadable.Add($"{file}: {ex.Message}");
            }
        }

        return new FolderListing(folder, images.Count, withoutData, unreadable, images)
        {
            Hint = images.Count > 0 ? null : emptyHint(recursive, nameContains, numbered),
        };
    }

    private static string emptyHint(bool recursive, string? nameContains, int numbered)
    {
        if (numbered > 0)
        {
            return $"The folder has {numbered} numbered image(s), but no name contains \"{nameContains?.Trim()}\". "
                + "Names are free text and may be spelled differently: list the folder without nameContains and search the names yourself.";
        }

        return "No files saved by AutoNumber here. "
            + (recursive ? "Try another folder." : "Try recursive=true to include subfolders, or another folder.")
            + " Only JPG and PDF files saved with the AutoNumber app carry numbers and names; plain photos have to be numbered in the app first.";
    }

    /// <summary>Persons whose name matches <paramref name="name"/> (see <see cref="NameSearch"/>) in the given folders.</summary>
    public static SearchResult Find(IReadOnlyList<string> folders, bool recursive, string name)
    {
        var hits = new List<PersonHit>();
        int searched = 0;
        foreach (var folder in folders.Where(Directory.Exists))
        {
            var listing = List(folder, recursive, nameContains: null);
            searched += listing.ImageCount;
            hits.AddRange(
                from image in listing.Images
                from person in image.Persons
                let matched = NameSearch.MatchedFields(person.Name,
                    [("birthDate", person.BirthDate), ("birthPlace", person.BirthPlace), ("deathDate", person.DeathDate),
                     ("deathPlace", person.DeathPlace), ("note", person.Note), ("reference", person.Reference)], name)
                where matched is not null
                select new PersonHit(image.File, image.Title, image.SourcePhoto, person.Number, person.Row, person.Name)
                {
                    Details = AutoNumber.Model.PersonDetails.FullText(person.BirthDate, person.BirthPlace, person.DeathDate, person.DeathPlace, person.Note) is { Length: > 0 } details ? details : null,
                    Reference = person.Reference,
                    MatchedIn = matched.Count > 0 ? matched : null,
                });
        }

        return new SearchResult(name.Trim(), hits.Count, searched, hits)
        {
            Hint = hits.Count > 0 ? null
                : searched == 0 ? "No files saved by AutoNumber in the folders searched."
                : $"No name (with details) in {searched} numbered image(s) contains all words of \"{name.Trim()}\". Try fewer words (only the surname), "
                    + "another spelling or the birth name; or list the images and read the names yourself.",
        };
    }

    /// <summary>Backups made before a change are not pictures of their own.</summary>
    private static bool isNoBackup(string file) =>
        !string.Equals(Path.GetFileName(Path.GetDirectoryName(file)), HeadlessEditor.BackupFolderName, StringComparison.OrdinalIgnoreCase);

    public static NumberedImage Read(string file)
    {
        file = Path.GetFullPath(file);
        if (!File.Exists(file))
        {
            throw new FileNotFoundException($"File not found: {file}");
        }

        return NumberedImage.TryRead(file)
            ?? throw new InvalidDataException($"No AutoNumber data in {file}. Only JPG and PDF files saved by AutoNumber can be read.");
    }
}
