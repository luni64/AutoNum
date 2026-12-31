using System.IO;

namespace AutoNumber.Cli;

/// <summary>One folder below a configured picture folder.</summary>
public sealed record FolderEntry(string Folder, string Path, int PictureFiles);

/// <summary>
/// The picture folders the user set up for the server ("autonum mcp &lt;folder&gt; ..."). With them
/// an assistant can name a folder relative to them ("Beck") and the server reads nothing outside.
/// Without any, every absolute path is accepted, as on the command line.
/// </summary>
internal static class PictureFolders
{
    private const int maxListed = 400;

    public static IReadOnlyList<string> Roots { get; private set; } = [];

    /// <summary>Whether the user allowed the server to change files ("--write" or "--write=true").</summary>
    public static bool WriteAllowed { get; private set; }

    /// <param name="arguments">The arguments after "mcp": picture folders and options.</param>
    public static void Configure(IReadOnlyList<string> arguments)
    {
        WriteAllowed = arguments.Any(a => a.Equals("--write", StringComparison.OrdinalIgnoreCase) || a.Equals("--write=true", StringComparison.OrdinalIgnoreCase));
        configureRoots(arguments.Where(a => !a.StartsWith("--", StringComparison.Ordinal)));
    }

    private static void configureRoots(IEnumerable<string> folders) =>
        Roots = folders
            .Where(folder => !string.IsNullOrWhiteSpace(folder))
            .Select(folder => Path.TrimEndingDirectorySeparator(Path.GetFullPath(folder.Trim())))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();

    /// <summary>The folders a request means: the named one, or all configured ones when none is named.</summary>
    public static IReadOnlyList<string> ResolveFolders(string? folder)
    {
        if (string.IsNullOrWhiteSpace(folder))
        {
            return Roots.Count > 0
                ? Roots
                : throw new ArgumentException("No folder given and no picture folders are set up for the server. Ask the user for the full path of the folder.");
        }

        return [resolve(folder, Directory.Exists, "Folder")];
    }

    public static string ResolveFile(string file) => resolve(file, File.Exists, "File");

    private static string resolve(string path, Func<string, bool> exists, string what)
    {
        path = path.Trim().Trim('"');
        if (Roots.Count == 0)
        {
            return Path.GetFullPath(path);
        }

        if (!Path.IsPathFullyQualified(path))
        {
            var candidates = Roots.Select(root => Path.GetFullPath(Path.Combine(root, path))).Where(isInsideRoots).ToList();
            return candidates.FirstOrDefault(exists)
                ?? throw new FileNotFoundException($"{what} not found: \"{path}\" is not below {describeRoots()}. Use list_picture_folders to see the folders.");
        }

        var full = Path.GetFullPath(path);
        return isInsideRoots(full)
            ? full
            : throw new UnauthorizedAccessException($"{full} is outside the picture folders set up for this server ({describeRoots()}). The user can add folders in the server's settings.");
    }

    private static bool isInsideRoots(string fullPath) =>
        Roots.Any(root => fullPath.Equals(root, StringComparison.OrdinalIgnoreCase)
            || fullPath.StartsWith(root + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase));

    private static string describeRoots() => string.Join(", ", Roots);

    /// <summary>The configured folders and their subfolders that hold JPG or PDF files, with the file count.</summary>
    public static IReadOnlyList<FolderEntry> ListFolders()
    {
        var entries = new List<FolderEntry>();
        var options = new EnumerationOptions { RecurseSubdirectories = true, IgnoreInaccessible = true };

        foreach (var root in Roots.Where(Directory.Exists))
        {
            entries.Add(new FolderEntry(".", root, countPictures(root)));
            foreach (var directory in Directory.EnumerateDirectories(root, "*", options).Order(StringComparer.OrdinalIgnoreCase))
            {
                int count = countPictures(directory);
                if (count > 0 && entries.Count < maxListed)
                {
                    entries.Add(new FolderEntry(Path.GetRelativePath(root, directory), directory, count));
                }
            }
        }

        return entries;
    }

    private static int countPictures(string directory)
    {
        try
        {
            return Directory.EnumerateFiles(directory).Count(NumberedImage.IsCandidate);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            return 0;
        }
    }
}
