using AutoNumber.Infrastructure;
using AutoNumber.Model;
using AutoNumber.ViewModels;
using CommunityToolkit.Mvvm.Messaging;
using System.Diagnostics;
using System.IO;
using System.Windows.Threading;

namespace AutoNumber.Cli;

/// <summary>One name to set.</summary>
public sealed record NameEntry(int Number, string Name);

/// <summary>One name as it is and as it would be or was set.</summary>
public sealed record NameChange(int Number, string OldName, string NewName);

/// <summary>What <see cref="HeadlessEditor.SetNames"/> did or would do.</summary>
public sealed record NameChangeResult(string File, bool Applied, IReadOnlyList<NameChange> Changes, IReadOnlyList<int> Unchanged)
{
    /// <summary>Copy of the file as it was before the change.</summary>
    public string? Backup { get; init; }
    public string? Note { get; init; }
}

/// <summary>
/// Changes a saved file the way the app does: opens it with the app's own view models (no window),
/// changes the data and saves it with the app's export, so picture, names list and embedded data
/// stay consistent. The same route the batch processing uses (<see cref="BatchProcessor"/>).
/// One change at a time, on one thread with a dispatcher of its own.
/// </summary>
internal static class HeadlessEditor
{
    /// <summary>Backups go here, next to the picture. <see cref="Catalog"/> does not list this folder.</summary>
    public const string BackupFolderName = "AutoNumber-Sicherung";

    private static readonly SemaphoreSlim oneAtATime = new(1, 1);
    private static Dispatcher? worker;

    /// <param name="apply">False: only report what would change. True: write the file.</param>
    public static async Task<NameChangeResult> SetNames(string file, IReadOnlyList<NameEntry> names, bool apply)
    {
        var image = Catalog.Read(file);
        file = image.Path;
        var current = image.ToInfo().Persons.ToDictionary(p => p.Number, p => p.Name);

        var wanted = new Dictionary<int, string>();
        foreach (var entry in names)
        {
            wanted[entry.Number] = cleanName(entry.Name);
        }

        var unknown = wanted.Keys.Where(number => !current.ContainsKey(number)).Order().ToList();
        if (unknown.Count > 0)
        {
            throw new ArgumentException($"Not in the picture: number {string.Join(", ", unknown)}. The picture has the numbers {describeNumbers(current.Keys)}. Nothing was changed.");
        }

        var changes = wanted.Where(w => current[w.Key] != w.Value).OrderBy(w => w.Key)
            .Select(w => new NameChange(w.Key, current[w.Key], w.Value)).ToList();
        var unchanged = wanted.Keys.Except(changes.Select(c => c.Number)).Order().ToList();

        if (!apply || changes.Count == 0)
        {
            return new NameChangeResult(file, false, changes, unchanged)
            {
                Note = changes.Count == 0
                    ? "Nothing to change: the names are already as given."
                    : "Preview only, nothing was written. Show these changes to the user and call again with apply=true once they agree.",
            };
        }

        if (openInApp(file) is string window)
        {
            throw new IOException($"The file is open in AutoNumber (\"{window}\"). Ask the user to close it there first; otherwise their next save would overwrite this change.");
        }

        await oneAtATime.WaitAsync();
        try
        {
            int titleHeightInPicture = locateTitleHeight(image);
            string backup = makeBackup(file);
            try
            {
                worker ??= await startWorker();
                await await worker.InvokeAsync(() => applyNames(file, changes, titleHeightInPicture));
                verify(file, wanted);
            }
            catch
            {
                // Put the file back as it was; the backup stays as well
                File.Copy(backup, file, overwrite: true);
                throw;
            }

            return new NameChangeResult(file, true, changes, unchanged)
            {
                Backup = backup,
                Note = "Written. The picture's names list was redrawn. The file as it was before is kept as backup.",
            };
        }
        finally
        {
            oneAtATime.Release();
        }
    }

    /// <summary>Height of the title band as it is in a saved JPG whose data does not state it; 0 otherwise.</summary>
    private static int locateTitleHeight(NumberedImage image)
    {
        if (image.IsPdf || image.Metadata is AutoNumMetaData_V2 { TitleHeight: > 0 })
        {
            return 0;
        }

        using var picture = new System.Drawing.Bitmap(new MemoryStream(image.PictureBytes));
        var (photo, certainty) = image.PhotoRegion(picture);
        return certainty is PhotoLocator.Certainty.Matched or PhotoLocator.Certainty.Estimated ? photo.Top : 0;
    }

    private static async Task applyNames(string file, IReadOnlyList<NameChange> changes, int titleHeightInPicture)
    {
        // As in the batch processing: view models of an earlier run must not react any more
        WeakReferenceMessenger.Default.Reset();
        global::QuestPDF.Settings.License = global::QuestPDF.Infrastructure.LicenseType.Community;
        var mainVM = new MainVM(new SilentDialogService());
        try
        {
            bool isNew = await mainVM.FileManager.LoadAsync(file, detectFaces: false, mayAsk: false);
            if (isNew)
            {
                throw new InvalidDataException("The file carries no AutoNumber data.");
            }

            restoreTitleHeight(mainVM, titleHeightInPicture);

            foreach (var change in changes)
            {
                var person = mainVM.PictureVM.Persons.FirstOrDefault(p => p.Label.Number == change.Number)
                    ?? throw new InvalidDataException($"Number {change.Number} was not found after opening the file.");
                person.Name.Text = change.NewName;
            }

            mainVM.FileManager.WriteJpgOrPdf(file);
        }
        finally
        {
            mainVM.PictureVM.Bitmap = null;
        }
    }

    /// <summary>
    /// The height of the band with title and description above the photo is measured by the
    /// window's layout, which does not exist here. A file saved by 2.2 or later states it, and it
    /// stays valid as long as neither these texts nor the picture's width change. For older files
    /// the band is measured in the saved picture; failing that, the height of the text is taken.
    /// </summary>
    private static void restoreTitleHeight(MainVM mainVM, int titleHeightInPicture)
    {
        var tm = mainVM.TitleManager;
        var iim = mainVM.ImageInfoManager;
        bool hasTitle = tm.IsEnabled && !string.IsNullOrEmpty(tm.Title);
        bool hasInfo = iim.IsEnabled && !string.IsNullOrEmpty(iim.ImageInfo);
        if (!hasTitle && !hasInfo)
        {
            return;
        }

        int stored = mainVM.PictureVM.CurrentMetadata?.TitleHeight ?? 0;
        mainVM.PictureVM.TitleRegionHeight = stored > 0 ? stored
            : titleHeightInPicture > 0 ? titleHeightInPicture
            : Math.Ceiling((hasTitle ? Analyzer.GetTextBlockHeight(tm.Title, tm.FontFamily, tm.FontSize) : 0)
                + (hasInfo ? Analyzer.GetTextBlockHeight(iim.ImageInfo, iim.FontFamily, iim.FontSize) : 0));
    }

    private static void verify(string file, IReadOnlyDictionary<int, string> wanted)
    {
        var saved = (NumberedImage.TryRead(file) ?? throw new InvalidDataException("The saved file could not be read back."))
            .ToInfo().Persons.ToDictionary(p => p.Number, p => p.Name);
        var wrong = wanted.Where(w => !saved.TryGetValue(w.Key, out var name) || name != w.Value).Select(w => w.Key).ToList();
        if (wrong.Count > 0)
        {
            throw new InvalidDataException($"After saving, the names of number {string.Join(", ", wrong)} were not as given.");
        }
    }

    private static string makeBackup(string file)
    {
        var folder = Path.Combine(Path.GetDirectoryName(file)!, BackupFolderName);
        Directory.CreateDirectory(folder);
        var backup = Path.Combine(folder, $"{Path.GetFileNameWithoutExtension(file)} {DateTime.Now:yyyy-MM-dd HH.mm.ss}{Path.GetExtension(file)}");
        File.Copy(file, backup, overwrite: false);
        return backup;
    }

    /// <summary>The title of an AutoNumber window that shows this file, if any. The app names the file in its title.</summary>
    private static string? openInApp(string file)
    {
        var name = Path.GetFileName(file);
        foreach (var process in Process.GetProcessesByName("AutoNumber"))
        {
            try
            {
                if (process.MainWindowTitle.EndsWith(name, StringComparison.OrdinalIgnoreCase))
                {
                    return process.MainWindowTitle;
                }
            }
            catch (InvalidOperationException)
            {
                // Ended meanwhile
            }
            finally
            {
                process.Dispose();
            }
        }

        return null;
    }

    private static string cleanName(string? name) =>
        string.Join(' ', (name ?? string.Empty).Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));

    private static string describeNumbers(IEnumerable<int> numbers)
    {
        var sorted = numbers.Order().ToList();
        return sorted.Count == 0 ? "none" : sorted.Count == sorted[^1] - sorted[0] + 1 ? $"{sorted[0]} to {sorted[^1]}" : string.Join(", ", sorted);
    }

    private static Task<Dispatcher> startWorker()
    {
        var started = new TaskCompletionSource<Dispatcher>(TaskCreationOptions.RunContinuationsAsynchronously);
        var thread = new Thread(() =>
        {
            started.SetResult(Dispatcher.CurrentDispatcher);
            Dispatcher.Run();
        })
        { IsBackground = true, Name = "Editor" };
        thread.SetApartmentState(ApartmentState.STA);
        thread.Start();
        return started.Task;
    }
}
