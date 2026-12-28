using System.IO;

namespace AutoNumber.ViewModels;

/// <summary>One photo to number (or a file already saved by AutoNumber), and where its result goes below the target folder ("" = directly into it).</summary>
public sealed record BatchFile(string Path, string RelativeFolder);

/// <summary>What the user handed to the batch window: files and/or folders, resolved to photos.</summary>
public sealed record BatchInput(IReadOnlyList<BatchFile> Files, int OtherFileCount)
{
    /// <summary>
    /// Whether these paths are something for the batch window, i.e. a folder or several files with
    /// at least one photo. A single file belongs into the editor.
    /// </summary>
    public static bool CanProcess(IReadOnlyList<string> paths) =>
        paths.Any(Directory.Exists) || (paths.Count > 1 && paths.Any(FileManager.IsSupportedFile));

    /// <summary>The folder the paths come from: the chosen folder itself, otherwise the one containing the files.</summary>
    public static string BaseFolder(IReadOnlyList<string> paths) =>
        paths.Count == 1 && Directory.Exists(paths[0])
            ? paths[0]
            : Path.GetDirectoryName(Path.TrimEndingDirectorySeparator(paths[0])) ?? paths[0];

    /// <summary>
    /// Collects the photos. Can take long on network drives, so don't call it on the UI thread.
    /// </summary>
    /// <param name="excludedFolder">Not searched, so that the results of an earlier run don't turn up as photos.</param>
    public static BatchInput Collect(IReadOnlyList<string> paths, bool includeSubfolders, string? excludedFolder, CancellationToken token)
    {
        var files = new List<BatchFile>();
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        int others = 0;
        var options = new EnumerationOptions
        {
            RecurseSubdirectories = includeSubfolders,
            MaxRecursionDepth = 30, // folder links can form endless loops
            IgnoreInaccessible = true,
            AttributesToSkip = FileAttributes.Hidden | FileAttributes.System
        };

        foreach (var path in paths)
        {
            if (!Directory.Exists(path))
            {
                Add(path, string.Empty);
                continue;
            }

            // Of several folders each keeps its name, a single one is the target folder's counterpart
            var prefix = paths.Count == 1 ? string.Empty : Path.GetFileName(Path.TrimEndingDirectorySeparator(path));
            var found = Directory.EnumerateFiles(path, "*", options)
                .Where(file => excludedFolder is null || !IsBelow(file, excludedFolder));

            foreach (var file in Cancellable(found).OrderBy(file => file, StringComparer.CurrentCultureIgnoreCase))
            {
                var folder = Path.GetRelativePath(path, Path.GetDirectoryName(file)!);
                Add(file, Path.Combine(prefix, folder == "." ? string.Empty : folder));
            }
        }

        return new BatchInput(files, others);

        void Add(string file, string relativeFolder)
        {
            if (!seen.Add(file)) return;

            if (FileManager.IsSupportedFile(file)) files.Add(new BatchFile(file, relativeFolder));
            else others++;
        }

        IEnumerable<string> Cancellable(IEnumerable<string> source)
        {
            foreach (var file in source)
            {
                token.ThrowIfCancellationRequested();
                yield return file;
            }
        }
    }

    private static bool IsBelow(string file, string folder) =>
        file.StartsWith(Path.TrimEndingDirectorySeparator(folder) + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase);
}
