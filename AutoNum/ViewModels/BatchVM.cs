using AutoNumber.Infrastructure;
using AutoNumber.Model;
using System.Diagnostics;
using System.IO;
using System.Windows.Input;

namespace AutoNumber.ViewModels;

/// <summary>The batch window: which photos, where to and how, then progress and results.</summary>
public class BatchVM : BaseViewModel
{
    public string Title => $"{MainVM.AppTitle}  —  Mehrere Bilder nummerieren";

    public BulkObservableCollection<BatchItemVM> Items { get; } = [];

    public BatchVM(IDialogService dialogService, IReadOnlyList<string> paths)
    {
        _dialogService = dialogService;
        _format = _settings.DefaultSaveFormat;

        ChooseFolderCommand = new RelayCommand(_ => ChooseFolder(), _ => !IsRunning);
        ChoosePicturesCommand = new RelayCommand(_ => ChoosePictures(), _ => !IsRunning);
        ChooseTargetCommand = new RelayCommand(_ => ChooseTarget(), _ => !IsRunning);
        StartCommand = new RelayCommand(async _ => await RunAsync(), _ => !IsRunning && !_isSearching && Items.Count > 0);
        CancelCommand = new RelayCommand(_ => Cancel(), _ => IsRunning && !_cancellation!.IsCancellationRequested);
        OpenTargetCommand = new RelayCommand(_ => Try(() => Process.Start(new ProcessStartInfo(TargetFolder) { UseShellExecute = true })?.Dispose()), _ => HasResults);
        OpenItemCommand = new RelayCommand(item => OpenItem(item as BatchItemVM));

        SetPaths(paths);
    }

    #region What to number ----------------------------------------------------

    public string SourceText
    {
        get => _sourceText;
        private set => SetProperty(ref _sourceText, value);
    }

    public string CountText
    {
        get => _countText;
        private set => SetProperty(ref _countText, value);
    }

    /// <summary>Whether subfolders are an option at all, i.e. whether a folder was chosen.</summary>
    public bool HasFolders
    {
        get => _hasFolders;
        private set => SetProperty(ref _hasFolders, value);
    }

    public bool IncludeSubfolders
    {
        get => _includeSubfolders;
        set
        {
            SetProperty(ref _includeSubfolders, value);
            _ = SearchAsync();
        }
    }

    /// <summary>Replaces the chosen photos, e.g. by what was dropped on the window. Ignored during a run.</summary>
    public void SetPaths(IReadOnlyList<string> paths)
    {
        if (IsRunning)
        {
            return;
        }

        _paths = paths;
        HasFolders = paths.Any(Directory.Exists);
        SourceText = paths.Count == 0 ? string.Empty : BatchInput.BaseFolder(paths);
        if (!_targetChosen)
        {
            TargetFolder = DefaultTarget();
        }
        _ = SearchAsync();
    }

    private async Task SearchAsync()
    {
        _search?.Cancel();
        Items.Clear();
        HasResults = false;
        Progress = 0;
        StatusText = string.Empty;
        CountText = _paths.Count == 0 ? "Bitte wählen Sie einen Ordner oder mehrere Bilder." : "Bilder werden gesucht…";
        if (_paths.Count == 0)
        {
            return;
        }

        var search = _search = new CancellationTokenSource();
        _isSearching = true;
        try
        {
            var (paths, subfolders) = (_paths, IncludeSubfolders);
            // A folder the user chose may contain photos as well, so only the default one is left out
            var excluded = _targetChosen || PathEquals(TargetFolder, SourceText) ? null : TargetFolder;
            var input = await Task.Run(() => BatchInput.Collect(paths, subfolders, excluded, search.Token), search.Token);
            if (search != _search)
            {
                return;
            }

            Items.AddRange(input.Files.Select(file => new BatchItemVM(file)).ToList());
            CountText = (input.Files.Count == 1 ? "1 Bild" : $"{input.Files.Count} Bilder")
                + input.OtherFileCount switch
                {
                    0 => string.Empty,
                    1 => ", 1 andere Datei wird übersprungen",
                    var count => $", {count} andere Dateien werden übersprungen"
                };
        }
        catch (OperationCanceledException)
        {
            // A newer search is running
        }
        catch (Exception ex)
        {
            AppLog.Error("Batch: searching the photos failed", ex);
            if (search == _search)
            {
                CountText = $"Die Bilder konnten nicht gelesen werden: {ex.Message}";
            }
        }
        finally
        {
            if (search == _search)
            {
                _isSearching = false;
                CommandManager.InvalidateRequerySuggested();
            }
        }
    }

    private void ChooseFolder()
    {
        if (_dialogService.ShowFolderDialog("Ordner mit Bildern auswählen", SourceText) is string folder)
        {
            SetPaths([folder]);
        }
    }

    private void ChoosePictures()
    {
        var files = _dialogService.ShowOpenFilesDialog(new FileDialogInfo
        {
            Filter = FileManager.SupportedFilesFilter,
            InitialDirectory = Directory.Exists(SourceText) ? SourceText : null
        });
        if (files.Length > 0)
        {
            SetPaths(files);
        }
    }

    #endregion

    #region Where to and how --------------------------------------------------

    public string TargetFolder
    {
        get => _targetFolder;
        private set => SetProperty(ref _targetFolder, value);
    }

    public SaveFormat Format
    {
        get => _format;
        set => SetProperty(ref _format, value);
    }

    /// <summary>Whether to create name templates in this format, see <see cref="NameTemplate"/>.</summary>
    public bool WordTemplates
    {
        get => _wordTemplates;
        set
        {
            SetProperty(ref _wordTemplates, value);
            OnPropertyChanged(nameof(HasTemplates));
        }
    }

    public bool TextTemplates
    {
        get => _textTemplates;
        set
        {
            SetProperty(ref _textTemplates, value);
            OnPropertyChanged(nameof(HasTemplates));
        }
    }

    /// <summary>Whether <see cref="TemplateScope"/> matters.</summary>
    public bool HasTemplates => WordTemplates || TextTemplates;

    public BatchTemplateScope TemplateScope
    {
        get => _templateScope;
        set => SetProperty(ref _templateScope, value);
    }

    public bool CombineInZip
    {
        get => _combineInZip;
        set => SetProperty(ref _combineInZip, value);
    }

    /// <summary>Only matters with <see cref="CombineInZip"/>.</summary>
    public bool KeepSingleFiles
    {
        get => _keepSingleFiles;
        set => SetProperty(ref _keepSingleFiles, value);
    }

    /// <summary>The output folder from the settings, otherwise a subfolder of the photos' folder.</summary>
    private string DefaultTarget()
    {
        if (SourceText.Length == 0)
        {
            return string.Empty;
        }

        var configured = _settings.UseCustomOutputFolder ? _settings.OutputFolder : string.Empty;
        try
        {
            if (Path.IsPathFullyQualified(configured) && Directory.Exists(configured))
            {
                return Path.GetFullPath(configured);
            }
            if (!string.IsNullOrWhiteSpace(configured) && !Path.IsPathFullyQualified(configured))
            {
                return FileManager.ResolveSubfolder(SourceText, configured);
            }
        }
        catch (ArgumentException ex)
        {
            AppLog.Warn($"Batch: output folder '{configured}' from the settings is not usable", ex);
        }
        return Path.Combine(SourceText, "Nummeriert");
    }

    private void ChooseTarget()
    {
        var initial = Directory.Exists(TargetFolder) ? TargetFolder : SourceText;
        if (_dialogService.ShowFolderDialog("Zielordner auswählen", initial) is string folder)
        {
            _targetChosen = true;
            TargetFolder = folder;
            _ = SearchAsync();
        }
    }

    #endregion

    #region The run -----------------------------------------------------------

    public bool IsRunning
    {
        get => _isRunning;
        private set
        {
            SetProperty(ref _isRunning, value);
            OnPropertyChanged(nameof(CanEdit));
            CommandManager.InvalidateRequerySuggested();
        }
    }

    public bool CanEdit => !IsRunning;

    /// <summary>Whether a run has written something, so that there is a target folder to open.</summary>
    public bool HasResults
    {
        get => _hasResults;
        private set => SetProperty(ref _hasResults, value);
    }

    /// <summary>0 to 1</summary>
    public double Progress
    {
        get => _progress;
        private set => SetProperty(ref _progress, value);
    }

    public string StatusText
    {
        get => _statusText;
        private set => SetProperty(ref _statusText, value);
    }

    /// <summary>The photo being processed; the window scrolls to it.</summary>
    public BatchItemVM? CurrentItem
    {
        get => _currentItem;
        private set => SetProperty(ref _currentItem, value);
    }

    /// <summary>Stops after the current photo.</summary>
    public void Cancel()
    {
        _cancellation?.Cancel();
        StatusText = "Wird abgebrochen…";
    }

    private async Task RunAsync()
    {
        var target = TargetFolder;
        bool createdTarget = !Directory.Exists(target);
        if (!TryPrepareTarget(target))
        {
            return;
        }

        var items = Items.ToList();
        items.ForEach(item => item.Result = new BatchResult(BatchStatus.Waiting));
        HasResults = false;
        Progress = 0;
        _cancellation = new CancellationTokenSource();
        IsRunning = true;

        try
        {
            var options = new BatchOptions(target, Format, WordTemplates, TextTemplates, TemplateScope, CombineInZip, KeepSingleFiles, SourceName());
            var progress = new Progress<BatchProgress>(step => ShowProgress(step, items));
            var outcome = await _processor.RunAsync(items.ConvertAll(item => item.File), options, progress, _cancellation.Token);

            HasResults = outcome.HasOutput;
            StatusText = Summarize(outcome, options);
        }
        catch (Exception ex)
        {
            AppLog.Error("Batch: the run failed", ex);
            StatusText = $"Fehler: {ex.Message}";
        }
        finally
        {
            foreach (var item in items.Where(item => item.Status == BatchStatus.Running))
            {
                item.Result = new BatchResult(BatchStatus.Waiting);
            }
            IsRunning = false;
            CurrentItem = null;
            if (createdTarget && !HasResults)
            {
                RemoveIfEmpty(target);
            }
        }
    }

    private void ShowProgress(BatchProgress step, List<BatchItemVM> items)
    {
        var item = items[step.Index];
        item.Result = step.Result ?? new BatchResult(BatchStatus.Running);
        CurrentItem = item;
        if (step.Result is not null)
        {
            Progress = (step.Index + 1.0) / items.Count;
        }

        if (!_cancellation!.IsCancellationRequested)
        {
            StatusText = step.Result is not null && step.Index == items.Count - 1
                ? "Wird abgeschlossen…"
                : $"Bild {step.Index + 1} von {items.Count}";
        }
    }

    /// <summary>Creates the folder and checks that it is writable, instead of failing at every single photo.</summary>
    private bool TryPrepareTarget(string target)
    {
        try
        {
            Directory.CreateDirectory(target);
            using var probe = new FileStream(Path.Combine(target, $"AutoNumber-{Guid.NewGuid():N}.tmp"),
                FileMode.CreateNew, FileAccess.Write, FileShare.None, 1, FileOptions.DeleteOnClose);
            return true;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ArgumentException or NotSupportedException)
        {
            AppLog.Warn($"Batch: target folder '{target}' is not usable", ex);
            _dialogService.ShowError($"In den Zielordner kann nicht gespeichert werden:\n\n{target}\n\n{ex.Message}\n\nBitte wählen Sie einen anderen Ordner.");
            return false;
        }
    }

    private static void RemoveIfEmpty(string folder)
    {
        try
        {
            if (Directory.Exists(folder) && !Directory.EnumerateFileSystemEntries(folder).Any())
            {
                Directory.Delete(folder);
            }
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            AppLog.Warn($"Batch: empty folder '{folder}' could not be removed", ex);
        }
    }

    /// <summary>The source folder's name, for naming the files that belong to the whole run.</summary>
    private string SourceName()
    {
        var folder = Path.GetFileName(Path.TrimEndingDirectorySeparator(SourceText));
        return string.IsNullOrEmpty(folder) ? "Bilder" : folder;
    }

    private static string Summarize(BatchOutcome outcome, BatchOptions options)
    {
        int Count(BatchStatus status) => outcome.Results.Count(result => result.Status == status);

        var parts = new List<string> { $"{Count(BatchStatus.Numbered)} nummeriert" };
        if (Count(BatchStatus.NoFaces) is > 0 and var noFaces) parts.Add($"{noFaces} ohne Gesichter");
        if (Count(BatchStatus.AlreadyNumbered) is > 0 and var already) parts.Add($"{already} bereits nummeriert");
        if (Count(BatchStatus.Failed) is > 0 and var failed) parts.Add($"{failed} Fehler");
        if (Count(BatchStatus.Skipped) is > 0 and var skipped) parts.Add($"{skipped} übersprungen");
        var summary = $"{(outcome.Cancelled ? "Abgebrochen" : "Fertig")}: {string.Join(", ", parts)}.";

        if (outcome.TemplateError is not null)
        {
            summary += $"\nDie gemeinsame Namensvorlage konnte nicht gespeichert werden: {outcome.TemplateError}";
        }

        if (outcome.ZipFile is not null)
        {
            summary += $"\nZIP-Datei: {Path.GetFileName(outcome.ZipFile)} ({FormatSize(new FileInfo(outcome.ZipFile).Length)})";
        }
        else if (outcome.ZipError is not null)
        {
            summary += $"\nDie ZIP-Datei konnte nicht erstellt werden: {outcome.ZipError}";
        }
        else if (outcome.Cancelled && options.CombineInZip)
        {
            summary += options.SavesSingleFiles ? "\nEs wurde keine ZIP-Datei erstellt." : "\nEs wurde nichts gespeichert.";
        }
        return summary;
    }

    private static string FormatSize(long bytes) =>
        bytes >= 100_000 ? $"{bytes / 1_000_000.0:N1} MB" : $"{Math.Max(1, bytes / 1000):N0} KB";

    #endregion

    /// <summary>Opens the result in the editor; the photo itself if there is no (single) result.</summary>
    private void OpenItem(BatchItemVM? item)
    {
        if (item is not null)
        {
            Try(() => BatchLauncher.OpenInEditor(item.Result.OutputFile is string output && File.Exists(output) ? output : item.File.Path));
        }
    }

    private void Try(Action action)
    {
        try
        {
            action();
        }
        catch (Exception ex)
        {
            AppLog.Error("Batch: could not open", ex);
            _dialogService.ShowError($"Das Öffnen ist fehlgeschlagen: {ex.Message}");
        }
    }

    private static bool PathEquals(string a, string b) =>
        string.Equals(Path.TrimEndingDirectorySeparator(a), Path.TrimEndingDirectorySeparator(b), StringComparison.OrdinalIgnoreCase);

    public ICommand ChooseFolderCommand { get; }
    public ICommand ChoosePicturesCommand { get; }
    public ICommand ChooseTargetCommand { get; }
    public ICommand StartCommand { get; }
    public ICommand CancelCommand { get; }
    public ICommand OpenTargetCommand { get; }
    public ICommand OpenItemCommand { get; }

    private readonly IDialogService _dialogService;
    private readonly SettingsManager _settings = new();
    private readonly BatchProcessor _processor = new();
    private IReadOnlyList<string> _paths = [];
    private CancellationTokenSource? _search, _cancellation;
    private bool _isSearching, _targetChosen;
    private string _sourceText = string.Empty, _countText = string.Empty, _targetFolder = string.Empty, _statusText = string.Empty;
    private bool _hasFolders, _includeSubfolders, _textTemplates, _combineInZip, _keepSingleFiles, _isRunning, _hasResults;
    private SaveFormat _format;
    private bool _wordTemplates = true;
    private BatchTemplateScope _templateScope;
    private double _progress;
    private BatchItemVM? _currentItem;
}
