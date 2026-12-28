using AutoNumber.Infrastructure;
using AutoNumber.Model;
using CommunityToolkit.Mvvm.Messaging;
using System.IO;
using System.IO.Compression;
using System.Runtime.InteropServices;
using System.Windows.Threading;

namespace AutoNumber.ViewModels;

public enum BatchStatus { Waiting, Running, Numbered, NoFaces, AlreadyNumbered, Skipped, Failed }

/// <summary>Whether name templates are written for each image, once for the whole run, or both.</summary>
public enum BatchTemplateScope { PerImage, Combined, Both }

/// <param name="OutputFile">The numbered image, unless it only exists inside the ZIP file.</param>
public sealed record BatchResult(BatchStatus Status, int PersonCount = 0, string? OutputFile = null, string? Error = null);

/// <param name="SourceName">Begins the names of the files for the whole run: the ZIP file and the common templates.</param>
public sealed record BatchOptions(string TargetFolder, SaveFormat Format, bool WordTemplates, bool TextTemplates, BatchTemplateScope TemplateScope,
    bool CombineInZip, bool KeepSingleFiles, string SourceName)
{
    public bool SavesSingleFiles => !CombineInZip || KeepSingleFiles;
    public bool HasTemplates => WordTemplates || TextTemplates;

    internal IReadOnlyList<string> TemplateExtensions =>
        [.. WordTemplates ? [NameTemplate.WordExtension] : Array.Empty<string>(), .. TextTemplates ? [NameTemplate.TextExtension] : Array.Empty<string>()];
}

/// <summary>Reported before (<see cref="Result"/> is null) and after each photo.</summary>
public sealed record BatchProgress(int Index, BatchResult? Result);

public sealed record BatchOutcome(IReadOnlyList<BatchResult> Results, bool Cancelled, bool HasOutput, string? ZipFile, string? ZipError, string? TemplateError);

/// <summary>
/// Numbers many photos without asking anything, using the same open and save code as the editor.
/// The work runs on one background thread with a dispatcher of its own, so that the window stays
/// responsive. Only for a process without an editor window, see <see cref="BatchLauncher"/>.
/// </summary>
public sealed class BatchProcessor
{
    private Dispatcher? _worker;

    public async Task<BatchOutcome> RunAsync(IReadOnlyList<BatchFile> files, BatchOptions options, IProgress<BatchProgress> progress, CancellationToken token)
    {
        _worker ??= await StartWorkerAsync();
        return await await _worker.InvokeAsync(() => ProcessAsync(files, options, progress, token));
    }

    private static Task<Dispatcher> StartWorkerAsync()
    {
        var started = new TaskCompletionSource<Dispatcher>(TaskCreationOptions.RunContinuationsAsynchronously);
        var thread = new Thread(() =>
        {
            started.SetResult(Dispatcher.CurrentDispatcher);
            Dispatcher.Run();
        })
        { IsBackground = true, Name = "Batch" };
        thread.SetApartmentState(ApartmentState.STA);
        thread.Start();
        return started.Task;
    }

    private static async Task<BatchOutcome> ProcessAsync(IReadOnlyList<BatchFile> files, BatchOptions options, IProgress<BatchProgress> progress, CancellationToken token)
    {
        AppLog.Info($"Batch: {files.Count} file(s) to '{options.TargetFolder}', {options.Format}, templates [{string.Join(' ', options.TemplateExtensions)}] {options.TemplateScope}, ZIP {options.CombineInZip}, single files {options.SavesSingleFiles}");

        // A new one for every run, so that changed settings apply. The one of the previous run may
        // not be collected yet and must not react to messages any more.
        WeakReferenceMessenger.Default.Reset();
        var mainVM = new MainVM(new SilentDialogService());

        // There are no names yet, so these would only contain numbers. The change is not saved.
        mainVM.SettingsManager.ExportCsvMetadata = false;
        mainVM.SettingsManager.ExportJsonMetadata = false;

        var output = new Output(options.SavesSingleFiles
            ? options.TargetFolder
            : Path.Combine(Path.GetTempPath(), $"AutoNumber-{Guid.NewGuid():N}"));
        var results = new List<BatchResult>();
        var templates = new List<NameTemplateImage>();
        string? zipFile = null, zipError = null, templateError = null;

        try
        {
            for (int i = 0; i < files.Count && !token.IsCancellationRequested; i++)
            {
                progress.Report(new BatchProgress(i, null));
                var result = await ProcessFileAsync(mainVM, files[i], output, options, templates);
                results.Add(result);
                progress.Report(new BatchProgress(i, result));

                // Lets WPF clean up its references to the persons of this photo
                await Dispatcher.Yield(DispatcherPriority.ApplicationIdle);
            }

            // Also after cancelling, for the images that stay in the target folder
            if (options.TemplateScope != BatchTemplateScope.PerImage && templates.Count > 0 && (options.SavesSingleFiles || !token.IsCancellationRequested))
            {
                try
                {
                    WriteTemplates(output, string.Empty, options.SourceName, templates, options);
                }
                catch (Exception ex)
                {
                    AppLog.Error("Batch: the common name template could not be written", ex);
                    templateError = ex.Message;
                }
            }

            if (options.CombineInZip && output.Files.Count > 0 && !token.IsCancellationRequested)
            {
                try
                {
                    zipFile = CreateZip(output, options, token);
                }
                catch (Exception ex) when (ex is not OperationCanceledException)
                {
                    AppLog.Error("Batch: the ZIP file could not be created", ex);
                    zipError = ex.Message;
                }
                catch (OperationCanceledException)
                {
                    // Reported as cancelled below
                }
            }
        }
        finally
        {
            mainVM.PictureVM.Bitmap = null;
            if (!options.SavesSingleFiles)
            {
                DeleteTemporaryFolder(output.Folder);
            }
        }

        // Cancelling after the last step has no effect any more
        bool cancelled = token.IsCancellationRequested && (results.Count < files.Count || (options.CombineInZip && output.Files.Count > 0 && zipFile is null));
        bool hasOutput = zipFile is not null || (options.SavesSingleFiles && output.Files.Exists(file => file.IsOurs));
        AppLog.Info($"Batch: {(cancelled ? "cancelled" : "finished")}, {results.Count(r => r.Status == BatchStatus.Numbered)} of {files.Count} numbered, ZIP '{zipFile}'");
        return new BatchOutcome(results, cancelled, hasOutput, zipFile, zipError, templateError);
    }

    private static async Task<BatchResult> ProcessFileAsync(MainVM mainVM, BatchFile file, Output output, BatchOptions options, List<NameTemplateImage> templates)
    {
        int filesBefore = output.Files.Count;
        try
        {
            bool isNew;
            try
            {
                isNew = await mainVM.FileManager.LoadAsync(file.Path, detectFaces: true, mayAsk: false);
            }
            catch (NotAnAutoNumberPdfException)
            {
                return new BatchResult(BatchStatus.Skipped);
            }
            catch (Exception ex) when (ex is ArgumentException or ExternalException)
            {
                // GDI+ only says "Parameter is not valid"
                throw new InvalidDataException("Die Datei ist beschädigt oder enthält kein lesbares Bild.", ex);
            }

            int persons = mainVM.PictureVM.Persons.Count;
            var name = Path.GetFileNameWithoutExtension(file.Path);
            OutputFile image;
            if (isNew)
            {
                if (persons == 0)
                {
                    return new BatchResult(BatchStatus.NoFaces);
                }

                var extension = options.Format == SaveFormat.Pdf ? ".pdf" : ".jpg";
                image = output.Add(file.RelativeFolder, name + mainVM.SettingsManager.SaveFileSuffix, extension);
                mainVM.FileManager.WriteJpgOrPdf(image.Path);
            }
            else
            {
                // Stays where it is, but belongs into the ZIP file as well
                image = output.AddExisting(file);
            }

            if (options.HasTemplates && persons > 0)
            {
                var template = mainVM.FileManager.BuildNameTemplate(image.Name);
                if (options.TemplateScope != BatchTemplateScope.Combined)
                {
                    WriteTemplates(output, file.RelativeFolder, Path.GetFileNameWithoutExtension(image.Name), [template], options);
                }
                if (options.TemplateScope != BatchTemplateScope.PerImage)
                {
                    templates.Add(template);
                }
            }

            return isNew
                ? new BatchResult(BatchStatus.Numbered, persons, options.SavesSingleFiles ? image.Path : null)
                : new BatchResult(BatchStatus.AlreadyNumbered, persons);
        }
        catch (Exception ex)
        {
            AppLog.Error($"Batch: '{file.Path}' failed", ex);
            output.RemoveFrom(filesBefore);
            return new BatchResult(BatchStatus.Failed, Error: ex.Message);
        }
    }

    private static void WriteTemplates(Output output, string relativeFolder, string name, IReadOnlyList<NameTemplateImage> images, BatchOptions options)
    {
        int filesBefore = output.Files.Count;
        try
        {
            foreach (var extension in options.TemplateExtensions)
            {
                NameTemplate.Write(output.Add(relativeFolder, name + FileManager.NameTemplateSuffix, extension).Path, images);
            }
        }
        catch
        {
            output.RemoveFrom(filesBefore);
            throw;
        }
    }

    /// <param name="Name">Relative to the output folder with "/", also the name inside the ZIP file.</param>
    /// <param name="IsOurs">Written by this run; otherwise a file of the user that is only added to the ZIP file.</param>
    private sealed record OutputFile(string Path, string Name, bool IsOurs);

    /// <summary>The files of a run and the folder they are written to. Overwrites nothing.</summary>
    private sealed class Output(string folder)
    {
        public string Folder { get; } = folder;
        public List<OutputFile> Files { get; } = [];

        /// <summary>Reserves a name for a file to be written: "name.jpg", "name (2).jpg", ...</summary>
        public OutputFile Add(string relativeFolder, string name, string extension)
        {
            Directory.CreateDirectory(Path.Combine(Folder, relativeFolder));
            var relative = UnusedName(Path.Combine(relativeFolder, name), extension, candidate => IsTaken(candidate) || Path.Exists(Path.Combine(Folder, candidate)));
            return AddFile(Path.Combine(Folder, relative), relative, isOurs: true);
        }

        public OutputFile AddExisting(BatchFile file) =>
            AddFile(file.Path, UnusedName(Path.Combine(file.RelativeFolder, Path.GetFileNameWithoutExtension(file.Path)), Path.GetExtension(file.Path), IsTaken), isOurs: false);

        /// <summary>Forgets the files from this index on and deletes those written by this run.</summary>
        public void RemoveFrom(int index)
        {
            foreach (var file in Files.Skip(index).Where(file => file.IsOurs))
            {
                try
                {
                    File.Delete(file.Path);
                }
                catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
                {
                    AppLog.Warn($"Batch: incomplete file '{file.Path}' could not be deleted", ex);
                }
            }
            Files.RemoveRange(index, Files.Count - index);
        }

        private OutputFile AddFile(string path, string relative, bool isOurs)
        {
            var file = new OutputFile(path, relative.Replace('\\', '/'), isOurs);
            Files.Add(file);
            return file;
        }

        private bool IsTaken(string relative) =>
            Files.Exists(file => string.Equals(file.Name, relative.Replace('\\', '/'), StringComparison.OrdinalIgnoreCase));
    }

    private static string UnusedName(string name, string extension, Func<string, bool> isTaken)
    {
        var candidate = name + extension;
        for (int i = 2; isTaken(candidate); i++)
        {
            candidate = $"{name} ({i}){extension}";
        }
        return candidate;
    }

    private static string CreateZip(Output output, BatchOptions options, CancellationToken token)
    {
        var zipFile = UnusedName(Path.Combine(options.TargetFolder, $"{options.SourceName}_nummeriert"), ".zip", Path.Exists);
        var zip = ZipFile.Open(zipFile, ZipArchiveMode.Create);
        try
        {
            foreach (var file in output.Files)
            {
                token.ThrowIfCancellationRequested();
                // The images are compressed already, more effort gains nothing
                zip.CreateEntryFromFile(file.Path, file.Name, CompressionLevel.Fastest);
            }
            zip.Dispose(); // writes the directory, so this can fail as well
        }
        catch
        {
            try { zip.Dispose(); } catch (IOException) { /* the first exception counts */ }
            File.Delete(zipFile);
            throw;
        }
        return zipFile;
    }

    private static void DeleteTemporaryFolder(string folder)
    {
        try
        {
            if (Directory.Exists(folder))
            {
                Directory.Delete(folder, recursive: true);
            }
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            AppLog.Warn($"Batch: temporary folder '{folder}' could not be deleted", ex);
        }
    }
}
