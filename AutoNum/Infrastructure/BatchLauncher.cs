using System.Diagnostics;
using System.IO;

namespace AutoNumber.Infrastructure;

/// <summary>
/// Starts the batch window. It always runs in its own process, because the label and text styles
/// are shared by everything within a process: the batch would restyle the image open in the editor.
/// </summary>
public static class BatchLauncher
{
    private const string BatchSwitch = "--batch";

    /// <summary>
    /// Starts a second AutoNumber with the batch window. The paths go through a temporary file,
    /// as a few hundred of them would exceed the maximum length of a command line.
    /// </summary>
    public static void Start(IReadOnlyList<string> paths)
    {
        var info = new ProcessStartInfo(Environment.ProcessPath!) { ArgumentList = { BatchSwitch } };
        if (paths.Count > 0)
        {
            var listFile = Path.Combine(Path.GetTempPath(), $"AutoNumber-{Guid.NewGuid():N}.txt");
            File.WriteAllLines(listFile, paths);
            info.ArgumentList.Add(listFile);
        }

        Process.Start(info)?.Dispose();
    }

    /// <summary>Opens a file in a new editor window.</summary>
    public static void OpenInEditor(string filename) =>
        Process.Start(new ProcessStartInfo(Environment.ProcessPath!) { ArgumentList = { filename } })?.Dispose();

    /// <summary>
    /// Whether the startup arguments ask for the batch window: started by <see cref="Start"/>, or
    /// several files or a folder via "Senden an" or dropped on the program icon.
    /// </summary>
    public static bool IsBatchStart(string[] args, out string[] paths)
    {
        if (args.Length > 0 && args[0] == BatchSwitch)
        {
            paths = args.Length > 1 ? TakeListFile(args[1]) : [];
            return true;
        }

        // Resolved now, as the current directory may change
        paths = [.. args.Select(Path.GetFullPath)];
        return paths.Length > 1 || paths.Any(Directory.Exists);
    }

    private static string[] TakeListFile(string listFile)
    {
        var paths = File.ReadAllLines(listFile);
        File.Delete(listFile);
        return paths;
    }
}
