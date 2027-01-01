using AutoNumber.Infrastructure;
using AutoNumber.Model;
using AutoNumber.ViewModels;
using CommunityToolkit.Mvvm.Messaging;
using System.Diagnostics;
using System.IO;
using System.Windows.Threading;

namespace AutoNumber.Cli;

/// <summary>
/// One name to set. <paramref name="OldName"/>, if given, is the name the caller saw before; the
/// change is refused when the file says something else meanwhile.
/// </summary>
public sealed record NameEntry(int Number, string Name, string? OldName = null);

/// <summary>One kept earlier state of a file.</summary>
public sealed record BackupInfo(string Backup, string SavedAt, int NamedCount);

/// <summary>What <see cref="HeadlessEditor.RestoreBackup"/> found or did.</summary>
public sealed record RestoreResult(string File, bool Applied, IReadOnlyList<BackupInfo> Backups)
{
    public string? Restored { get; init; }
    /// <summary>Copy of the file as it was before restoring.</summary>
    public string? Backup { get; init; }
    public string? Note { get; init; }
    /// <summary>Something the user has to do before applying.</summary>
    public string? Warning { get; init; }
}

/// <summary>One name as it is and as it would be or was set.</summary>
public sealed record NameChange(int Number, string OldName, string NewName);

/// <summary>What <see cref="HeadlessEditor.SetNames"/> did or would do.</summary>
public sealed record NameChangeResult(string File, bool Applied, IReadOnlyList<NameChange> Changes, IReadOnlyList<int> Unchanged)
{
    /// <summary>Copy of the file as it was before the change.</summary>
    public string? Backup { get; init; }
    public string? Note { get; init; }
    /// <summary>Something the user has to do before applying.</summary>
    public string? Warning { get; init; }
}

/// <summary>
/// The details to set for one number. A field left out stays as it is, an empty text removes it.
/// <paramref name="Name"/> is here so that name and details of a person can go into one save.
/// <paramref name="Old"/>, if given, holds the values the caller saw before (only the fields given
/// are compared); the change is refused when the file says something else meanwhile.
/// </summary>
public sealed record DetailEntry(int Number, string? Name = null, string? BirthDate = null, string? BirthPlace = null,
    string? DeathDate = null, string? DeathPlace = null, string? Note = null, string? Reference = null, DetailValues? Old = null);

/// <summary>Values of a person as the caller saw them.</summary>
public sealed record DetailValues(string? Name = null, string? BirthDate = null, string? BirthPlace = null,
    string? DeathDate = null, string? DeathPlace = null, string? Note = null, string? Reference = null);

/// <summary>One field of a person as it is and as it would be or was set.</summary>
public sealed record DetailChange(int Number, string Field, string OldText, string NewText);

/// <summary>What the picture's names list says about a person after the change.</summary>
public sealed record PrintedEntry(int Number, string Printed);

/// <summary>What <see cref="HeadlessEditor.SetDetails"/> did or would do.</summary>
public sealed record DetailChangeResult(string File, bool Applied, IReadOnlyList<DetailChange> Changes, IReadOnlyList<int> Unchanged)
{
    /// <summary>The entries of the changed persons as the picture's names list prints them afterwards.</summary>
    public IReadOnlyList<PrintedEntry>? NamesList { get; init; }
    /// <summary>Copy of the file as it was before the change.</summary>
    public string? Backup { get; init; }
    public string? Note { get; init; }
    /// <summary>Something the user has to do before applying.</summary>
    public string? Warning { get; init; }
}

/// <summary>One text (title or description) as it is and as it would be or was set.</summary>
public sealed record TextChange(string Field, string OldText, string NewText);

/// <summary>What <see cref="HeadlessEditor.SetTexts"/> did or would do.</summary>
public sealed record TextChangeResult(string File, bool Applied, IReadOnlyList<TextChange> Changes)
{
    /// <summary>Copy of the file as it was before the change.</summary>
    public string? Backup { get; init; }
    public string? Note { get; init; }
    /// <summary>Something the user has to do before applying.</summary>
    public string? Warning { get; init; }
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

        // A preview can be out of date by the time the user agrees
        var stale = names.Where(e => e.OldName is not null && current[e.Number] != cleanName(e.OldName))
            .Select(e => $"{e.Number} (now \"{current[e.Number]}\", expected \"{cleanName(e.OldName)}\")").ToList();
        if (stale.Count > 0)
        {
            throw new InvalidOperationException($"The file has changed since the preview: number {string.Join(", ", stale)}. Nothing was changed. Show the user the current names and ask again.");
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
                    : "Preview only, nothing was written. Show these changes to the user and call again with apply=true once they agree."
                        + (image.NamesListShown ? string.Empty : NoListNote),
                Warning = changes.Count > 0 ? openWarning(file) : null,
            };
        }

        string backup = await write(file,
            mainVM =>
            {
                foreach (var change in changes)
                {
                    var person = mainVM.PictureVM.Persons.FirstOrDefault(p => p.Label.Number == change.Number)
                        ?? throw new InvalidDataException($"Number {change.Number} was not found after opening the file.");
                    person.Name.Text = change.NewName;
                }
            },
            () => verify(file, wanted));

        return new NameChangeResult(file, true, changes, unchanged)
        {
            Backup = backup,
            Note = (image.NamesListShown
                    ? "Written. The picture's names list was redrawn."
                    : "Written: the names are saved in the file." + NoListNote)
                + " The file as it was before is kept as backup; restore_backup brings it back.",
        };
    }

    /// <summary>
    /// Sets title and/or description (null = leave as it is, empty = remove the text). Same route
    /// and same safeguards as <see cref="SetNames"/>. Whether the picture shows the text is the
    /// file's own setting and stays as it is.
    /// </summary>
    public static async Task<TextChangeResult> SetTexts(string file, string? title, string? description, string? oldTitle, string? oldDescription, bool apply)
    {
        var image = Catalog.Read(file);
        file = image.Path;
        var md = image.Metadata;
        string currentTitle = md.Title ?? string.Empty;
        string currentDescription = cleanText(md.ImageInfo);

        if (title is null && description is null)
        {
            throw new ArgumentException("Give a title, a description or both. Nothing was changed.");
        }

        // A preview can be out of date by the time the user agrees
        var stale = new List<string>();
        if (oldTitle is not null && cleanName(oldTitle) != cleanName(currentTitle))
        {
            stale.Add($"the title is now \"{currentTitle}\"");
        }

        if (oldDescription is not null && cleanText(oldDescription) != currentDescription)
        {
            stale.Add($"the description is now \"{currentDescription}\"");
        }

        if (stale.Count > 0)
        {
            throw new InvalidOperationException($"The file has changed since the preview: {string.Join("; ", stale)}. Nothing was changed. Show the user the current texts and ask again.");
        }

        var changes = new List<TextChange>();
        if (title is not null && cleanName(title) != currentTitle)
        {
            changes.Add(new TextChange("title", currentTitle, cleanName(title)));
        }

        if (description is not null && cleanText(description) != currentDescription)
        {
            changes.Add(new TextChange("description", currentDescription, cleanText(description)));
        }

        // As TitleManager / ImageInfoManager decide on opening
        var hidden = changes.Where(c => c.NewText.Length > 0 && !(c.Field == "title"
                ? md.TitleEnabled ?? !string.IsNullOrEmpty(md.Title)
                : md.ImageInfoEnabled ?? !string.IsNullOrEmpty(md.ImageInfo)))
            .Select(c => c.Field).ToList();
        string hiddenNote = hidden.Count == 0 ? string.Empty
            : $" This picture is set not to show its {string.Join(" and ", hidden)}, so the new text is saved but not visible in the picture; "
                + "the user can switch it on in AutoNumber (this server does not change settings).";

        if (!apply || changes.Count == 0)
        {
            return new TextChangeResult(file, false, changes)
            {
                Note = changes.Count == 0
                    ? "Nothing to change: the texts are already as given."
                    : "Preview only, nothing was written. Show these changes to the user and call again with apply=true once they agree." + hiddenNote,
                Warning = changes.Count > 0 ? openWarning(file) : null,
            };
        }

        string backup = await write(file,
            mainVM =>
            {
                foreach (var change in changes)
                {
                    if (change.Field == "title")
                    {
                        mainVM.TitleManager.Title = change.NewText;
                    }
                    else
                    {
                        mainVM.ImageInfoManager.ImageInfo = change.NewText;
                    }
                }
            },
            () =>
            {
                var saved = (NumberedImage.TryRead(file) ?? throw new InvalidDataException("The saved file could not be read back.")).Metadata;
                foreach (var change in changes)
                {
                    string now = change.Field == "title" ? saved.Title ?? string.Empty : cleanText(saved.ImageInfo);
                    if (now != change.NewText)
                    {
                        throw new InvalidDataException($"After saving, the {change.Field} was not as given.");
                    }
                }
            });

        return new TextChangeResult(file, true, changes)
        {
            Backup = backup,
            Note = "Written. The picture was redrawn with the new text; its height changes with the number of lines." + hiddenNote
                + " The file as it was before is kept as backup; restore_backup brings it back.",
        };
    }

    public const string FieldName = "name";

    private static (string Field, string? Text)[] fields(string? name, string? birthDate, string? birthPlace, string? deathDate, string? deathPlace, string? note, string? reference) =>
    [
        (FieldName, name), ("birthDate", birthDate), ("birthPlace", birthPlace), ("deathDate", deathDate),
        ("deathPlace", deathPlace), ("note", note), ("reference", reference),
    ];

    /// <summary>Name and details of every number as the file has them, by field.</summary>
    private static Dictionary<int, Dictionary<string, string>> currentDetails(NumberedImage image) =>
        image.ToInfo().Persons.ToDictionary(p => p.Number, p => fields(p.Name, p.BirthDate, p.BirthPlace, p.DeathDate, p.DeathPlace, p.Note, p.Reference)
            .ToDictionary(f => f.Field, f => cleanName(f.Text)));

    /// <summary>
    /// Sets details (and, if given, names) of persons. Same route and same safeguards as
    /// <see cref="SetNames"/>. What the names list prints of the details is the file's own setting
    /// and stays as it is.
    /// </summary>
    public static async Task<DetailChangeResult> SetDetails(string file, IReadOnlyList<DetailEntry> entries, bool apply)
    {
        var image = Catalog.Read(file);
        file = image.Path;
        var current = currentDetails(image);

        var unknown = entries.Select(e => e.Number).Where(number => !current.ContainsKey(number)).Distinct().Order().ToList();
        if (unknown.Count > 0)
        {
            throw new ArgumentException($"Not in the picture: number {string.Join(", ", unknown)}. The picture has the numbers {describeNumbers(current.Keys)}. Nothing was changed.");
        }

        var wanted = new Dictionary<(int Number, string Field), string>();
        var stale = new List<string>();
        foreach (var e in entries)
        {
            foreach (var (field, text) in fields(e.Name, e.BirthDate, e.BirthPlace, e.DeathDate, e.DeathPlace, e.Note, e.Reference))
            {
                if (text is not null)
                {
                    wanted[(e.Number, field)] = cleanName(text);
                }
            }

            // A preview can be out of date by the time the user agrees
            if (e.Old is { } old)
            {
                stale.AddRange(fields(old.Name, old.BirthDate, old.BirthPlace, old.DeathDate, old.DeathPlace, old.Note, old.Reference)
                    .Where(f => f.Text is not null && current[e.Number][f.Field] != cleanName(f.Text))
                    .Select(f => $"{e.Number} {f.Field} (now \"{current[e.Number][f.Field]}\", expected \"{cleanName(f.Text)}\")"));
            }
        }

        if (wanted.Count == 0)
        {
            throw new ArgumentException("Give at least one field to set (birthDate, birthPlace, deathDate, deathPlace, note, reference or name). Nothing was changed.");
        }

        if (stale.Count > 0)
        {
            throw new InvalidOperationException($"The file has changed since the preview: number {string.Join(", ", stale)}. Nothing was changed. Show the user the current values and ask again.");
        }

        var changes = wanted.Where(w => current[w.Key.Number][w.Key.Field] != w.Value)
            .Select(w => new DetailChange(w.Key.Number, w.Key.Field, current[w.Key.Number][w.Key.Field], w.Value))
            .OrderBy(c => c.Number).ToList();
        var unchanged = entries.Select(e => e.Number).Distinct().Except(changes.Select(c => c.Number)).Order().ToList();

        // The entries as the names list prints them afterwards
        var level = image.DetailLevel;
        var namesList = changes.Select(c => c.Number).Distinct().Select(number =>
        {
            var after = new Dictionary<string, string>(current[number]);
            foreach (var c in changes.Where(c => c.Number == number))
            {
                after[c.Field] = c.NewText;
            }

            string suffix = level switch
            {
                PersonDetailLevel.LifeDates => PersonDetails.LifeDates(after["birthDate"], after["deathDate"]),
                PersonDetailLevel.All when PersonDetails.FullText(after["birthDate"], after["birthPlace"], after["deathDate"], after["deathPlace"], after["note"]) is { Length: > 0 } all => $"({all})",
                _ => string.Empty,
            };
            return new PrintedEntry(number, $"{after[FieldName]} {suffix}".Replace('\u00A0', ' ').Trim());
        }).ToList();

        string levelNote = !image.NamesListShown ? NoListNote : level switch
        {
            PersonDetailLevel.NameOnly => " This picture's names list is set to print names only (\"Details: Nur Name\"), so the details are saved in the file but not visible in the picture; "
                + "the user can change that in AutoNumber (this server does not change settings).",
            PersonDetailLevel.LifeDates => " This picture's names list is set to print only the years of birth and death after the name (\"Details: Lebensdaten\"); places and note are saved in the file "
                + "but not printed. The user can choose \"Alle Details\" in AutoNumber (this server does not change settings).",
            _ => string.Empty,
        };

        if (!apply || changes.Count == 0)
        {
            return new DetailChangeResult(file, false, changes, unchanged)
            {
                NamesList = changes.Count == 0 ? null : namesList,
                Note = changes.Count == 0
                    ? "Nothing to change: the values are already as given."
                    : "Preview only, nothing was written. Show these changes to the user and call again with apply=true once they agree." + levelNote,
                Warning = changes.Count > 0 ? openWarning(file) : null,
            };
        }

        string backup = await write(file,
            mainVM =>
            {
                foreach (var change in changes)
                {
                    var person = mainVM.PictureVM.Persons.FirstOrDefault(p => p.Label.Number == change.Number)
                        ?? throw new InvalidDataException($"Number {change.Number} was not found after opening the file.");
                    switch (change.Field)
                    {
                        case FieldName: person.Name.Text = change.NewText; break;
                        case "birthDate": person.BirthDate = change.NewText; break;
                        case "birthPlace": person.BirthPlace = change.NewText; break;
                        case "deathDate": person.DeathDate = change.NewText; break;
                        case "deathPlace": person.DeathPlace = change.NewText; break;
                        case "note": person.Note = change.NewText; break;
                        case "reference": person.Reference = change.NewText; break;
                    }
                }
            },
            () =>
            {
                var saved = currentDetails(NumberedImage.TryRead(file) ?? throw new InvalidDataException("The saved file could not be read back."));
                var wrong = wanted.Where(w => !saved.TryGetValue(w.Key.Number, out var person) || person[w.Key.Field] != w.Value)
                    .Select(w => $"{w.Key.Number} {w.Key.Field}").ToList();
                if (wrong.Count > 0)
                {
                    throw new InvalidDataException($"After saving, these values were not as given: {string.Join(", ", wrong)}.");
                }
            });

        return new DetailChangeResult(file, true, changes, unchanged)
        {
            NamesList = namesList,
            Backup = backup,
            Note = "Written." + (image.NamesListShown ? " The picture's names list was redrawn." : string.Empty) + levelNote
                + " The file as it was before is kept as backup; restore_backup brings it back.",
        };
    }

    /// <summary>
    /// Backs the file up, opens it with the app's code, applies <paramref name="change"/>, saves
    /// it as the app would and runs <paramref name="check"/>; on any failure the file is put back.
    /// Returns the backup's path.
    /// </summary>
    internal static async Task<string> write(string file, Action<MainVM> change, Action check)
    {
        if (openInApp(file) is string window)
        {
            throw new IOException($"The file is open in AutoNumber (\"{window}\"). Ask the user to close it there first; otherwise their next save would overwrite this change.");
        }

        await oneAtATime.WaitAsync();
        try
        {
            string backup = makeBackup(file);
            try
            {
                worker ??= await startWorker();
                await await worker.InvokeAsync(async () =>
                {
                    var mainVM = await open(file);
                    try
                    {
                        change(mainVM);
                        mainVM.FileManager.WriteJpgOrPdf(file);
                    }
                    finally
                    {
                        mainVM.PictureVM.Bitmap = null;
                    }
                });
                check();
            }
            catch
            {
                // Put the file back as it was; the backup stays as well
                File.Copy(backup, file, overwrite: true);
                throw;
            }

            return backup;
        }
        finally
        {
            oneAtATime.Release();
        }
    }

    /// <summary>
    /// Opens the file with the app's code and draws it as the app would save it, then hands the
    /// picture to <paramref name="use"/> (on the worker thread; the picture is gone afterwards).
    /// </summary>
    public static async Task<T> Show<T>(string file, Func<AppPicture, T> use)
    {
        await oneAtATime.WaitAsync();
        try
        {
            worker ??= await startWorker();
            return await await worker.InvokeAsync(async () =>
            {
                var mainVM = await open(file);
                try
                {
                    using var drawn = mainVM.PictureVM.ToNumberedBitmap(mainVM.LabelManager, mainVM.NameManager, mainVM.TitleManager, mainVM.ImageInfoManager, mainVM.ImageIdManager)
                        ?? throw new InvalidDataException("The picture could not be drawn.");
                    var photo = mainVM.PictureVM.Bitmap!;
                    int photoTop = (mainVM.PictureVM.CurrentMetadata as AutoNumMetaData_V2)?.TitleHeight ?? 0;
                    var centres = mainVM.PictureVM.Persons.ToDictionary(
                        p => p.Label.Number,
                        p => new System.Drawing.PointF((float)p.Label.CenterX, (float)p.Label.CenterY + photoTop));
                    return use(new AppPicture(drawn.Bitmap, new System.Drawing.Rectangle(0, photoTop, photo.Width, photo.Height), centres, MarkerLabel.Style.Diameter));
                }
                finally
                {
                    mainVM.PictureVM.Bitmap = null;
                }
            });
        }
        finally
        {
            oneAtATime.Release();
        }
    }

    /// <summary>The file opened in view models of its own, as the batch processing does it.</summary>
    private static async Task<MainVM> open(string file)
    {
        // View models of an earlier run must not react any more
        WeakReferenceMessenger.Default.Reset();
        global::QuestPDF.Settings.License = global::QuestPDF.Infrastructure.LicenseType.Community;
        var mainVM = new MainVM(new SilentDialogService());
        bool isNew;
        try
        {
            isNew = await mainVM.FileManager.LoadAsync(file, detectFaces: false, mayAsk: false);
        }
        catch (FileNotFoundException ex)
        {
            // A file from before AutoNumber 2.2 does not contain the photo; the app needs the original as well
            throw new FileNotFoundException("This file was saved by an old AutoNumber version and can only be opened together with its original photo, "
                + $"which is missing ({ex.Message}). The user can open the file in the AutoNumber app, point it to the original and save it again.");
        }

        if (isNew)
        {
            mainVM.PictureVM.Bitmap = null;
            throw new InvalidDataException("The file carries no AutoNumber data.");
        }

        return mainVM;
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

    /// <summary>
    /// Lists the kept earlier states of a file, newest first, and with <paramref name="apply"/> puts
    /// one back (the newest unless <paramref name="backup"/> names another). The current state is
    /// kept as a backup first, so restoring can be undone as well.
    /// </summary>
    public static async Task<RestoreResult> RestoreBackup(string file, string? backup, bool apply)
    {
        file = Path.GetFullPath(file);
        var folder = Path.Combine(Path.GetDirectoryName(file)!, BackupFolderName);
        var prefix = Path.GetFileNameWithoutExtension(file) + " ";
        var extension = Path.GetExtension(file);
        var found = Directory.Exists(folder)
            ? Directory.EnumerateFiles(folder, "*" + extension)
                .Where(path => Path.GetFileName(path).StartsWith(prefix, StringComparison.OrdinalIgnoreCase)
                    && Path.GetFileNameWithoutExtension(path).Length == prefix.Length + backupStamp.Length)
                .OrderByDescending(path => Path.GetFileName(path), StringComparer.OrdinalIgnoreCase)
                .ToList()
            : [];
        var backups = found.Select(path => new BackupInfo(
            path,
            Path.GetFileNameWithoutExtension(path)[prefix.Length..],
            NumberedImage.TryRead(path)?.ToInfo().NamedCount ?? 0)).ToList();

        if (backups.Count == 0)
        {
            return new RestoreResult(file, false, backups) { Note = "No backup of this file exists. Backups are only made when this server changes a file." };
        }

        if (!apply)
        {
            return new RestoreResult(file, false, backups)
            {
                Note = "Nothing was restored. Tell the user which earlier state would come back (savedAt is when it was replaced) and call again with apply=true once they agree.",
                Warning = File.Exists(file) ? openWarning(file) : null,
            };
        }

        var chosen = string.IsNullOrWhiteSpace(backup)
            ? found[0]
            : found.FirstOrDefault(path => string.Equals(path, Path.GetFullPath(backup.Trim().Trim('"')), StringComparison.OrdinalIgnoreCase)
                    || string.Equals(Path.GetFileName(path), Path.GetFileName(backup.Trim().Trim('"')), StringComparison.OrdinalIgnoreCase))
                ?? throw new FileNotFoundException($"\"{backup}\" is not a backup of this file. Use one of the listed backups.");

        if (File.Exists(file) && openInApp(file) is string window)
        {
            throw new IOException($"The file is open in AutoNumber (\"{window}\"). Ask the user to close it there first.");
        }

        await oneAtATime.WaitAsync();
        try
        {
            string? kept = File.Exists(file) ? makeBackup(file) : null;
            File.Copy(chosen, file, overwrite: true);
            return new RestoreResult(file, true, backups)
            {
                Restored = chosen,
                Backup = kept,
                Note = "Restored. The state from before restoring is kept as a backup too.",
            };
        }
        finally
        {
            oneAtATime.Release();
        }
    }

    private const string backupStamp = "yyyy-MM-dd HH.mm.ss";

    private static string makeBackup(string file)
    {
        var folder = Path.Combine(Path.GetDirectoryName(file)!, BackupFolderName);
        Directory.CreateDirectory(folder);
        // Two backups within the same second: wait for the next one, never overwrite
        while (true)
        {
            var backup = Path.Combine(folder, $"{Path.GetFileNameWithoutExtension(file)} {DateTime.Now.ToString(backupStamp)}{Path.GetExtension(file)}");
            if (!File.Exists(backup))
            {
                File.Copy(file, backup, overwrite: false);
                return backup;
            }

            Thread.Sleep(250);
        }
    }

    private const string NoListNote = " This picture is set to show no names list, so the names are not visible in the picture; "
        + "the user can switch the list on in AutoNumber (this server does not change settings).";

    internal static string? openWarning(string file) => openInApp(file) is string window
        ? $"The file is open in AutoNumber (\"{window}\"). Tell the user now: it has to be closed there before the change can be applied."
        : null;

    /// <summary>The titles of the AutoNumber windows that are open. A test puts its own list here.</summary>
    internal static Func<IReadOnlyList<string>> AppWindowTitles { get; set; } = runningAppTitles;

    /// <summary>The title of an AutoNumber window that shows this file, if any. The app ends its title with the file name.</summary>
    internal static string? openInApp(string file)
    {
        var name = Path.GetFileName(file);
        return AppWindowTitles().FirstOrDefault(title => title.EndsWith(name, StringComparison.OrdinalIgnoreCase)
            && (title.Length == name.Length || char.IsWhiteSpace(title[title.Length - name.Length - 1])));
    }

    private static IReadOnlyList<string> runningAppTitles()
    {
        var titles = new List<string>();
        foreach (var process in Process.GetProcessesByName("AutoNumber"))
        {
            try
            {
                titles.Add(process.MainWindowTitle);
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

        return titles;
    }

    /// <summary>A text of several lines: trimmed, with the line ends the app's text box writes.</summary>
    private static string cleanText(string? text) =>
        string.Join("\r\n", (text ?? string.Empty).ReplaceLineEndings("\n").Split('\n').Select(line => line.TrimEnd())).Trim();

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
