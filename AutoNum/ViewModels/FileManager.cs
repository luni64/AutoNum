using AutoNumber.Infrastructure;
using AutoNumber.Model;
using CommunityToolkit.Mvvm.Messaging;
using MahApps.Metro.Controls.Dialogs;
using MahApps.Metro.IconPacks;
using System.Drawing;
using DrawingImageFormat = System.Drawing.Imaging.ImageFormat;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Collections.Generic;

namespace AutoNumber.ViewModels
{
    public class FileManager(MainVM mainVM) : BaseViewModel
    {
        public bool ExportCsvMetadata => _mainVM.SettingsManager.ExportCsvMetadata;

        public bool ExportJsonMetadata => _mainVM.SettingsManager.ExportJsonMetadata;

        public RelayCommand OpenImageCommand => _openImageCommand ??= new(ExecuteOpenImage);
        async void ExecuteOpenImage(object? o)
        {
            if (GetFilename(out string filename))
            {
                await OpenFileAsync(filename);
            }
        }

        private static readonly string[] SupportedExtensions = [".bmp", ".png", ".tif", ".tiff", ".jpg", ".jpeg", ".gif", ".pdf"];

        /// <summary>Whether <see cref="OpenPathsAsync"/> accepts these files, e.g. while they are dragged over the window.</summary>
        public static bool CanOpen(IReadOnlyList<string> paths) => paths.Count == 1 && IsSupportedFile(paths[0]);

        public static bool IsSupportedFile(string path) =>
            SupportedExtensions.Contains(Path.GetExtension(path), StringComparer.OrdinalIgnoreCase) && File.Exists(path);

        /// <summary>
        /// Opens what was dropped on the window or passed on the command line (dropped on the
        /// program icon). A single file only, several files and folders go to the batch window.
        /// </summary>
        public async Task OpenPathsAsync(IReadOnlyList<string> paths)
        {
            if (CanOpen(paths))
            {
                await OpenFileAsync(paths[0]);
                return;
            }

            AppLog.Warn($"Open: not accepted: {string.Join(", ", paths.Select(path => $"'{path}'"))}");
            var message = !File.Exists(paths[0])
                ? $"Die Datei wurde nicht gefunden:\n{paths[0]}"
                : $"Das Dateiformat wird nicht unterstützt:\n{Path.GetFileName(paths[0])}";
            await _mainVM.DialogCoordinator.ShowMessageAsync(_mainVM, "Öffnen nicht möglich", message);
        }

        /// <summary>The one way to open a file, whether chosen in the dialog, dropped or passed at startup.</summary>
        private async Task OpenFileAsync(string filename)
        {
            // The confirmation and the search for a missing original are asynchronous
            if (_isOpening) return;
            _isOpening = true;

            try
            {
                if (!await ConfirmReplaceImageAsync())
                {
                    return;
                }

                await LoadAsync(filename, _mainVM.SettingsManager.FaceDetectionEnabled, mayAsk: true);
            }
            catch (Exception ex)
            {
                AppLog.Error("Open failed", ex);
                try
                {
                    await _mainVM.DialogCoordinator!.ShowMessageAsync(_mainVM, "Fehler", $"Fehler beim Öffnen des Bildes: {ex.Message}");
                }
                catch (Exception dlgEx)
                {
                    AppLog.Error("Open: could not show the error dialog", dlgEx);
                }
            }
            finally
            {
                _isOpening = false;
            }
        }

        /// <summary>
        /// Loads a file without looking at what is open now, and lets exceptions through. Returns
        /// true for a new photo, false for a file saved by AutoNumber, which is restored as it was.
        /// </summary>
        /// <param name="mayAsk">False for batch processing: a missing original is an error then.</param>
        internal async Task<bool> LoadAsync(string filename, bool detectFaces, bool mayAsk)
        {
            AppLog.Info($"Open '{filename}'");
            var pvm = _mainVM.PictureVM;

            if (string.Equals(Path.GetExtension(filename), ".pdf", StringComparison.OrdinalIgnoreCase))
            {
                OpenFromPdfFile(filename, pvm);
                return false;
            }

            var fileBytes = File.ReadAllBytes(filename);
            var bitmap = BitmapExtensions.LoadBitmapFromBytes(fileBytes);
            bitmap.ApplyExifOrientation();
            var metadata = ReadJpegMetadata(fileBytes, bitmap);

            if (metadata is null)  // not written by AutoNumber => use as original image
            {
                StartWithNewPhoto(filename, bitmap, detectFaces);
                return true;
            }

            if (metadata is AutoNumMetaData_V2 v2)
            {
                // V2: self-contained — restore clean base image from embedded patches
                var patches = AppSegmentIO.ReadPatches(fileBytes);

                if (patches is not null && patches.Count > 0)
                {
                    AppLog.Info($"Open: restoring base image from {patches.Count} embedded patch(es), {v2.Persons.Count} person(s)");
                    var restored = bitmap.RestoreFromPatches(v2, patches);
                    bitmap.Dispose();

                    pvm.OriginalPropertyItems = restored.PropertyItems;
                    pvm.Bitmap = restored;
                    pvm.OriginalImageFilename = string.IsNullOrWhiteSpace(v2.OriginalImage) ? filename : v2.OriginalImage;
                    pvm.CurrentImageFilename = filename;
                    pvm.InitFromMetadata(v2);

                    RefreshPreviewAfterMetadataLoad();
                }
                else
                {
                    // V2 without patches — fall back to V1 original-file flow
                    await OpenFromOriginalFile(bitmap, metadata, pvm, filename, mayAsk);
                }
            }
            else
            {
                // V1: needs the original file on disk
                await OpenFromOriginalFile(bitmap, metadata, pvm, filename, mayAsk);
            }

            return false;
        }

        private void StartWithNewPhoto(string filename, Bitmap bitmap, bool detectFaces)
        {
            var pvm = _mainVM.PictureVM;
            pvm.OriginalImageFilename = filename;
            pvm.CurrentImageFilename = filename;
            pvm.OriginalPropertyItems = bitmap.PropertyItems;
            bitmap = bitmap.ReduceIfOversized(_mainVM.SettingsManager.MaxImagePixels);
            pvm.Bitmap = bitmap;
            pvm.Init();

            if (detectFaces)
            {
                var faces = FaceDetector.Detect(bitmap);
                AppLog.Info($"Open: plain photo {bitmap.Width}x{bitmap.Height} px, {faces.Count} face(s) detected");
                WeakReferenceMessenger.Default.Send(new NewImageOpenedMessage(faces));
            }
            else
            {
                AppLog.Info($"Open: plain photo {bitmap.Width}x{bitmap.Height} px, face detection disabled");
                // No faces to report, but LabelManager still needs this to (re)compute
                // BaseLabelDiameter for the new image via the fallback formula — otherwise
                // it would keep whatever diameter was left over from a previous photo.
                WeakReferenceMessenger.Default.Send(new NewImageOpenedMessage([]));
            }

            _mainVM.SettingsManager.ApplyFreshImageDefaults(_mainVM.LabelManager, _mainVM.NameManager, _mainVM.TitleManager, _mainVM.ImageInfoManager, _mainVM.ImageIdManager);
            System.Windows.Input.CommandManager.InvalidateRequerySuggested();
        }

        private async Task<bool> ConfirmReplaceImageAsync()
        {
            if (!_mainVM.PictureVM.Persons.Any(p => !string.IsNullOrEmpty(p.Name.Text) || p.HasDetails))
            {
                return true;
            }

            var settings = new MetroDialogSettings
            {
                AffirmativeButtonText = "Öffnen",
                NegativeButtonText = "Abbrechen",
                DefaultButtonFocus = MessageDialogResult.Negative
            };

            var result = await _mainVM.DialogCoordinator.ShowMessageAsync(_mainVM,
                "Anderes Bild öffnen?",
                "Im aktuellen Bild sind Namen eingetragen. Änderungen, die Sie noch nicht gespeichert haben, gehen beim Öffnen verloren. Fortfahren?",
                MessageDialogStyle.AffirmativeAndNegative, settings);

            return result == MessageDialogResult.Affirmative;
        }

        /// <summary>
        /// Reads the AutoNum metadata of a JPEG: from the APP4 segment (AutoNum 2.5+), falling
        /// back to the EXIF UserComment for files written by older versions.
        /// </summary>
        private static AutoNumMetaData_V1? ReadJpegMetadata(byte[] fileBytes, Bitmap bitmap)
        {
            if (AppSegmentIO.ReadMetadataJson(fileBytes) is string json)
            {
                if (AutoNumMetaData_V1.FromJson(json, out var metadata))
                {
                    AppLog.Info($"Open: AutoNum metadata {metadata!.Version} in APP4 segment");
                    return metadata;
                }

                AppLog.Warn("Open: APP4 metadata segment present but not parseable, treating the file as a plain photo");
                return null;
            }

            var legacy = bitmap.GetLegacyMetadata();
            if (legacy is not null)
            {
                AppLog.Info($"Open: AutoNum metadata {legacy.Version} in legacy EXIF UserComment");
            }
            return legacy;
        }

        private const string SaveAsFilter = "JPEG Files (*.jpg;*.jpeg)|*.jpg;*.jpeg|PDF Files (*.pdf)|*.pdf";
        private const string NameTemplateFilter = "Word-Dokument (*.docx)|*.docx|Text (*.txt)|*.txt";
        private const string ExportMetadataFilter = "CSV Files (*.csv)|*.csv|JSON Files (*.json)|*.json";

        public RelayCommand SaveCommand => _saveCommand ??= new(ExecuteSave, CanExecuteSave);
        public RelayCommand SaveAsCommand => _saveAsCommand ??= new(ExecuteSaveAs);

        private bool CanExecuteSave(object? o) =>
            !string.IsNullOrWhiteSpace(_mainVM.PictureVM.CurrentImageFilename)
            && !IsProtectedOriginalPath(_mainVM.PictureVM.CurrentImageFilename, _mainVM.PictureVM.OriginalImageFilename);

        private void ExecuteSave(object? o) => WriteJpgOrPdf(_mainVM.PictureVM.CurrentImageFilename);

        private void ExecuteSaveAs(object? o)
        {
            var fullFilename = GetCurrentSaveFilename();
            var defaultFormat = _mainVM.SettingsManager.DefaultSaveFormat;
            var suggestedExtension = defaultFormat == SaveFormat.Pdf ? ".pdf" : ".jpg";
            var filterIndex = defaultFormat == SaveFormat.Pdf ? 2 : 1;
            var saveFileInfo = CreateSaveFileInfo(fullFilename, suggestedExtension, SaveAsFilter, filterIndex);

            if (_mainVM.DialogService.ShowSaveFileDialog(saveFileInfo) is string filename && !string.IsNullOrEmpty(filename))
            {
                if (IsProtectedOriginalPath(filename, _mainVM.PictureVM.OriginalImageFilename))
                {
                    _mainVM.DialogService.ShowError("Das Originalbild darf nicht überschrieben werden");
                    return;
                }

                WriteJpgOrPdf(filename);
            }
        }

        /// <summary>
        /// Saves a copy to pass on: with the names, but without the persons' details, neither
        /// printed nor in the metadata. The image that is open keeps its details and its file.
        /// </summary>
        public RelayCommand SaveCopyWithoutDetailsCommand => _saveCopyWithoutDetailsCommand ??=
            new(ExecuteSaveCopyWithoutDetails, _ => _mainVM.PictureVM.Persons.Any(person => person.HasDetails));

        private RelayCommand? _saveCopyWithoutDetailsCommand;

        /// <summary>Appended to the suggested file name of a copy without details.</summary>
        private const string CopyWithoutDetailsSuffix = "_ohne_Details";

        private void ExecuteSaveCopyWithoutDetails(object? o)
        {
            var current = GetCurrentSaveFilename();
            var isPdf = string.Equals(Path.GetExtension(current), ".pdf", StringComparison.OrdinalIgnoreCase)
                || _mainVM.SettingsManager.DefaultSaveFormat == SaveFormat.Pdf;
            var info = CreateSaveFileInfo(current, string.Empty, SaveAsFilter, isPdf ? 2 : 1);
            info.Filename += CopyWithoutDetailsSuffix + (isPdf ? ".pdf" : ".jpg");

            if (_mainVM.DialogService.ShowSaveFileDialog(info) is not string filename || string.IsNullOrEmpty(filename))
            {
                return;
            }

            if (IsProtectedOriginalPath(filename, _mainVM.PictureVM.OriginalImageFilename))
            {
                _mainVM.DialogService.ShowError("Das Originalbild darf nicht überschrieben werden");
                return;
            }

            if (string.Equals(Path.GetFullPath(filename), Path.GetFullPath(_mainVM.PictureVM.CurrentImageFilename ?? "."), StringComparison.OrdinalIgnoreCase))
            {
                _mainVM.DialogService.ShowError("Die Kopie ohne Details braucht einen eigenen Dateinamen. In der geöffneten Datei würden sonst die Details zu den Personen verloren gehen.");
                return;
            }

            WriteCopyWithoutDetails(filename);
        }

        /// <summary>Writes <paramref name="filename"/> without the persons' details and leaves the open image as it was.</summary>
        internal void WriteCopyWithoutDetails(string filename)
        {
            var pvm = _mainVM.PictureVM;
            var names = _mainVM.NameManager;
            var openFile = pvm.CurrentImageFilename;
            var level = names.DetailLevel;

            try
            {
                names.DetailLevel = PersonDetailLevel.NameOnly;
                pvm.OmitPersonDetails = true;
                WriteJpgOrPdf(filename);
            }
            finally
            {
                pvm.OmitPersonDetails = false;
                names.DetailLevel = level;
                // The copy is not what is open: Save keeps writing the file with the details
                pvm.CurrentImageFilename = openFile;
                System.Windows.Input.CommandManager.InvalidateRequerySuggested();
            }
        }

        /// <summary>Saves the current image; problems are reported through the <see cref="IDialogService"/>.</summary>
        internal void WriteJpgOrPdf(string filename)
        {
            var extension = Path.GetExtension(filename);
            if (string.Equals(extension, ".pdf", StringComparison.OrdinalIgnoreCase))
            {
                WritePdfWithSidecars(filename);
            }
            else if (string.Equals(extension, ".jpg", StringComparison.OrdinalIgnoreCase)
                || string.Equals(extension, ".jpeg", StringComparison.OrdinalIgnoreCase))
            {
                WriteJpg(filename);
            }
            else
            {
                _mainVM.DialogService.ShowError($"Nicht unterstütztes Dateiformat '{extension}'. Bitte '.jpg' oder '.pdf' verwenden.");
                return;
            }

            System.Windows.Input.CommandManager.InvalidateRequerySuggested();
        }

        private void WriteJpg(string filename)
        {
            using var result = _mainVM.PictureVM.ToNumberedBitmap(_mainVM.LabelManager, _mainVM.NameManager, _mainVM.TitleManager, _mainVM.ImageInfoManager, _mainVM.ImageIdManager);
            if (result is null)
            {
                _mainVM.DialogService.ShowError("Speichern nicht möglich — es ist kein Bild geladen.");
                return;
            }

            // Encode bitmap to JPEG in memory, then inject the APP4 metadata + patch segments
            byte[] jpegBytes;
            try
            {
                using var jpegStream = new MemoryStream();
                result.Bitmap.Save(jpegStream, DrawingImageFormat.Jpeg);
                jpegBytes = jpegStream.ToArray();
            }
            catch (ExternalException ex)
            {
                // GDI+ reports e.g. an EXIF block that no longer fits into its 64 KB APP1 segment this way
                AppLog.Error($"Save: JPEG encoding failed for '{filename}'", ex);
                _mainVM.DialogService.ShowError($"Das Bild konnte nicht als JPEG gespeichert werden: {ex.Message}");
                return;
            }

            var finalBytes = AppSegmentIO.InjectSegments(jpegBytes, result.MetadataJson, result.Patches);

            if (!TryWriteWithRetry(filename, () => File.WriteAllBytes(filename, finalBytes), "JPEG"))
            {
                return;
            }

            AppLog.Info($"Save: JPEG '{filename}' ({result.Bitmap.Width}x{result.Bitmap.Height} px, {result.Patches.Count} label(s), {finalBytes.Length:N0} bytes)");
            _mainVM.PictureVM.CurrentImageFilename = filename;

            var exportData = BuildExportData();
            exportData.GeneratedAt = DateTimeOffset.Now.ToString("O");
            WriteMetadataSidecars(filename, exportData, result);
        }

        private void WritePdfWithSidecars(string filename)
        {
            using var result = _mainVM.PictureVM.ToNumberedBitmap(_mainVM.LabelManager, _mainVM.NameManager, _mainVM.TitleManager, _mainVM.ImageInfoManager, _mainVM.ImageIdManager);
            if (result is null)
            {
                _mainVM.DialogService.ShowError("Speichern nicht möglich — es ist kein Bild geladen.");
                return;
            }

            var exportData = BuildExportData();
            exportData.GeneratedAt = DateTimeOffset.Now.ToString("O");
            if (!WritePdf(filename, exportData))
            {
                return;
            }

            AppLog.Info($"Save: PDF '{filename}' ({result.Patches.Count} label(s))");
            _mainVM.PictureVM.CurrentImageFilename = filename;
            WriteMetadataSidecars(filename, exportData, result);
        }

        /// <summary>
        /// Opens a Save-As-style dialog for a CSV or JSON metadata sidecar, decoupled from the
        /// ExportCsvMetadata/ExportJsonMetadata auto-export-on-save toggles. Returns the written
        /// path, or null if the user cancelled or the write failed.
        /// </summary>
        public string? ExportMetadataNow()
        {
            var fullFilename = GetCurrentSaveFilename();
            if (string.IsNullOrWhiteSpace(fullFilename))
            {
                return null;
            }

            var saveFileInfo = CreateSaveFileInfo(fullFilename, ".csv", ExportMetadataFilter, 1);

            if (_mainVM.DialogService.ShowSaveFileDialog(saveFileInfo) is not string filename || string.IsNullOrEmpty(filename))
            {
                return null;
            }

            var exportData = BuildExportData();
            exportData.GeneratedAt = DateTimeOffset.Now.ToString("O");

            var extension = Path.GetExtension(filename);
            var ok = string.Equals(extension, ".json", StringComparison.OrdinalIgnoreCase)
                ? TryWriteWithRetry(filename, () => WriteJson(filename, exportData), "JSON")
                : TryWriteWithRetry(filename, () => WriteCsv(filename, exportData), "CSV");

            return ok ? filename : null;
        }

        /// <summary>Exports a form for others to fill in the names, see <see cref="NameTemplate"/>.</summary>
        public RelayCommand ExportNameTemplateCommand => _exportNameTemplateCommand ??= new(ExecuteExportNameTemplate, _ => _mainVM.PictureVM.Persons.Count > 0);

        private void ExecuteExportNameTemplate(object? o)
        {
            var current = GetCurrentSaveFilename();
            var info = CreateSaveFileInfo(current, string.Empty, NameTemplateFilter, 1);
            info.Filename += NameTemplateSuffix + NameTemplate.WordExtension;
            if (_mainVM.DialogService.ShowSaveFileDialog(info) is not string filename || string.IsNullOrEmpty(filename))
            {
                return;
            }

            var extension = Path.GetExtension(filename);
            if (!string.Equals(extension, NameTemplate.WordExtension, StringComparison.OrdinalIgnoreCase)
                && !string.Equals(extension, NameTemplate.TextExtension, StringComparison.OrdinalIgnoreCase))
            {
                _mainVM.DialogService.ShowError($"Nicht unterstütztes Dateiformat '{extension}'. Bitte '.docx' oder '.txt' verwenden.");
                return;
            }

            var image = BuildNameTemplate(Path.GetFileName(current));
            if (TryWriteWithRetry(filename, () => NameTemplate.Write(filename, [image]), "Namensvorlage"))
            {
                AppLog.Info($"Save: name template '{filename}'");
            }
        }

        /// <summary>The current image as one page of a name template, with the names entered so far.</summary>
        internal NameTemplateImage BuildNameTemplate(string shownFilename)
        {
            var pvm = _mainVM.PictureVM;
            var names = _mainVM.NameManager;
            bool divided = names.HasGroups && names.ShowRowDividers;

            // By lowest number, like the names list. Persons without a row come last.
            var groups = pvm.Persons
                .GroupBy(person => divided ? names.GroupOf(person) : 0)
                .OrderBy(group => divided && group.Key <= 0)
                .ThenBy(group => group.Min(person => person.Label.Number))
                .Select(group => new NameTemplateGroup(
                    group.Key > 0 ? names.FormatRowDividerText(group.Key) : null,
                    [.. group.OrderBy(person => person.Label.Number)
                        .Select(person => new NameTemplatePerson(person.Label.Number, PersonDetails.NameLine(person, names.DetailLevel), person.Label.CenterX, person.Label.CenterY))]))
                .ToList();

            var photo = pvm.ToPhotoWithLabelsBitmap() ?? throw new InvalidOperationException("Es ist kein Bild geladen.");
            double scale = (double)NameTemplatePhotoSize / Math.Max(photo.Width, photo.Height);
            if (scale < 1)
            {
                photo = photo.ReduceTo(new Size(Math.Max(1, (int)(photo.Width * scale)), Math.Max(1, (int)(photo.Height * scale))));
            }

            using (photo)
            using (var stream = new MemoryStream())
            {
                photo.Save(stream, DrawingImageFormat.Jpeg);
                return new NameTemplateImage(shownFilename, _mainVM.TitleManager.Title ?? string.Empty,
                    _mainVM.ImageInfoManager.ImageInfo ?? string.Empty, _mainVM.ImageIdManager.ImageId ?? string.Empty,
                    pvm.ImageWidth, pvm.ImageHeight,
                    stream.ToArray(), photo.Width, photo.Height, groups);
            }
        }

        private SidecarExportData BuildExportData()
        {
            // Empty details are left out, and all of them in a copy made to pass on
            bool omitDetails = _mainVM.PictureVM.OmitPersonDetails;
            string? Detail(string text) => omitDetails || string.IsNullOrWhiteSpace(text) ? null : text.Trim();

            var persons = _mainVM.PictureVM.Persons
                .OrderBy(p => p.Label.Number)
                .Select(p => new SidecarPerson
                {
                    Row = _mainVM.NameManager.HasGroups ? _mainVM.NameManager.GroupOf(p) : 1,
                    Number = p.Label.Number,
                    Name = string.IsNullOrWhiteSpace(p.Name.Text) ? string.Empty : p.Name.Text,
                    PrintedName = PersonDetails.NameLine(p, _mainVM.NameManager.DetailLevel),
                    BirthDate = Detail(p.BirthDate),
                    BirthPlace = Detail(p.BirthPlace),
                    DeathDate = Detail(p.DeathDate),
                    DeathPlace = Detail(p.DeathPlace),
                    Note = Detail(p.Note),
                    Reference = Detail(p.Reference)
                })
                .ToList();

            return new SidecarExportData
            {
                Title = _mainVM.TitleManager.Title ?? string.Empty,
                Description = _mainVM.ImageInfoManager.ImageInfo ?? string.Empty,
                Id = _mainVM.ImageIdManager.ImageId ?? string.Empty,
                Persons = persons
            };
        }

        private void WriteMetadataSidecars(string imageFilename, SidecarExportData exportData, NumberedBitmapResult numberedBitmapResult)
        {
            if (ExportCsvMetadata)
            {
                var csvPath = Path.ChangeExtension(imageFilename, ".csv");
                if (!TryWriteWithRetry(csvPath, () => WriteCsv(csvPath, exportData), "CSV"))
                {
                    return;
                }
            }

            if (ExportJsonMetadata)
            {
                var jsonPath = Path.ChangeExtension(imageFilename, ".json");
                if (!TryWriteWithRetry(jsonPath, () => WriteJson(jsonPath, exportData), "JSON"))
                {
                    return;
                }
            }
        }

        private static void WriteCsv(string filename, SidecarExportData exportData)
        {
            var builder = new StringBuilder();
            builder.AppendLine($"GeneratedAt;{EscapeCsv(exportData.GeneratedAt)}");
            builder.AppendLine($"Title;{EscapeCsv(exportData.Title)}");
            builder.AppendLine($"Description;{EscapeCsv(exportData.Description)}");
            builder.AppendLine($"ID;{EscapeCsv(exportData.Id)}");
            builder.AppendLine();
            // The details columns are only there if a person has details, so files without stay as they were
            var withDetails = exportData.Persons.Any(person => person.HasDetails);
            builder.AppendLine(withDetails
                ? "Row;Number;Name;BirthDate;BirthPlace;DeathDate;DeathPlace;Note;Reference"
                : "Row;Number;Name");

            foreach (var person in exportData.Persons)
            {
                builder.Append($"{person.Row};{person.Number};{EscapeCsv(person.Name)}");
                if (withDetails)
                {
                    builder.Append($";{EscapeCsv(person.BirthDate ?? string.Empty)};{EscapeCsv(person.BirthPlace ?? string.Empty)};{EscapeCsv(person.DeathDate ?? string.Empty)};{EscapeCsv(person.DeathPlace ?? string.Empty)};{EscapeCsv(person.Note ?? string.Empty)};{EscapeCsv(person.Reference ?? string.Empty)}");
                }
                builder.AppendLine();
            }

            File.WriteAllText(filename, builder.ToString(), new UTF8Encoding(true));
        }

        private static void WriteJson(string filename, SidecarExportData exportData)
        {
            var options = new JsonSerializerOptions
            {
                WriteIndented = true,
                Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
            };

            var json = JsonSerializer.Serialize(exportData, options);
            File.WriteAllText(filename, json, new UTF8Encoding(true));
        }

        private bool TryWriteWithRetry(string filename, Action writeAction, string operationName)
        {
            while (true)
            {
                try
                {
                    writeAction();
                    return true;
                }
                catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
                {
                    AppLog.Warn($"Save: writing {operationName} '{filename}' failed: {ex.Message}");
                    if (!_mainVM.DialogService.ShowSaveRetryDialog(operationName, filename, ex.Message))
                    {
                        AppLog.Info($"Save: {operationName} '{filename}' given up by the user");
                        return false;
                    }
                }
            }
        }

        private static string EscapeCsv(string value)
        {
            var text = value ?? string.Empty;
            var mustQuote = text.Contains(';') || text.Contains('"') || text.Contains('\n') || text.Contains('\r');
            if (!mustQuote)
            {
                return text;
            }

            return $"\"{text.Replace("\"", "\"\"")}\"";
        }

        private bool WritePdf(string filename, SidecarExportData exportData)
        {
            byte[]? photoBytes = null;
            using (var photoWithLabels = _mainVM.PictureVM.ToPhotoWithLabelsBitmap())
            {
                if (photoWithLabels is not null)
                {
                    using var imageStream = new MemoryStream();
                    photoWithLabels.Save(imageStream, DrawingImageFormat.Png);
                    photoBytes = imageStream.ToArray();
                }
            }

            var pdfBytes = PdfReportRenderer.Render(
                exportData,
                photoBytes,
                _mainVM.NameManager.NameTableColumnCount,
                _mainVM.NameManager.ShowRowDividers && _mainVM.NameManager.HasGroups,
                _mainVM.NameManager.FormatRowDividerText,
                _mainVM.NameManager.ShowUnnamedNumbers,
                _mainVM.NameManager.UnnamedSummaryLabel);

            // Update existing metadata with latest runtime values, then use it
            _mainVM.PictureVM.UpdateMetadataBeforeSave(_mainVM.LabelManager, _mainVM.NameManager, _mainVM.TitleManager, _mainVM.ImageInfoManager, _mainVM.ImageIdManager);
            var metadata = _mainVM.PictureVM.CurrentMetadata!;

            if (_mainVM.PictureVM.Bitmap is null)
            {
                throw new InvalidOperationException("Die Basisgrafik für den PDF-Export ist nicht verfügbar.");
            }

            using var baseImageStream = new MemoryStream();
            _mainVM.PictureVM.Bitmap.Save(baseImageStream, DrawingImageFormat.Jpeg);

            var payloadZip = PdfPayloadStore.CreatePayloadZip(new PdfPayloadData
            {
                Metadata = metadata,
                BaseImageBytes = baseImageStream.ToArray()
            });

            if (!PdfPayloadStore.TryReadPayloadZip(payloadZip, out var payloadCheck)
                || payloadCheck is null
                || payloadCheck.Metadata is null
                || payloadCheck.BaseImageBytes.Length == 0)
            {
                throw new InvalidDataException("Die PDF-Nutzdaten konnten nicht verifiziert werden.");
            }

            return TryWriteWithRetry(filename, () => PdfPayloadStore.SavePdfWithPayloadAttachment(pdfBytes, payloadZip, filename), "PDF");
        }

        private void OpenFromPdfFile(string pdfFilename, ImageVM pvm)
        {
            if (!PdfPayloadStore.TryExtractPayloadFromPdfAttachment(pdfFilename, out var payloadZipBytes) || payloadZipBytes is null)
            {
                throw new NotAnAutoNumberPdfException("Die PDF enthält keine editierbaren AutoNum-Daten.");
            }

            if (!PdfPayloadStore.TryReadPayloadZip(payloadZipBytes, out var payload) || payload is null)
            {
                throw new InvalidDataException("Die eingebetteten AutoNum-Daten in der PDF sind ungültig.");
            }

            AppLog.Info($"Open: AutoNum metadata {payload.Metadata.Version} in PDF payload, {payload.Metadata.Persons.Count} person(s), base image {payload.BaseImageBytes.Length:N0} bytes");

            using var baseStream = new MemoryStream(payload.BaseImageBytes);
            using var baseSource = new Bitmap(baseStream);
            var restoredBitmap = new Bitmap(baseSource);

            pvm.OriginalPropertyItems = restoredBitmap.PropertyItems;
            pvm.Bitmap = restoredBitmap;
            pvm.OriginalImageFilename = string.IsNullOrWhiteSpace(payload.Metadata.OriginalImage)
                ? pdfFilename
                : payload.Metadata.OriginalImage;
            pvm.CurrentImageFilename = pdfFilename;
            pvm.InitFromMetadata(payload.Metadata);
            RefreshPreviewAfterMetadataLoad();
        }

        private async Task OpenFromOriginalFile(Bitmap numberedBitmap, AutoNumMetaData_V1 metadata, ImageVM pvm, string currentFilename, bool mayAsk)
        {
            AppLog.Info($"Open: no embedded patches, {metadata.Persons.Count} person(s), needs original file '{metadata.OriginalImage}' (exists: {File.Exists(metadata.OriginalImage)})");

            if (!File.Exists(metadata.OriginalImage))
            {
                if (!mayAsk)
                {
                    throw new FileNotFoundException($"Das Originalbild wurde nicht gefunden: {metadata.OriginalImage}");
                }

                string imagePath = await AskForOriginalFilename(metadata.OriginalImage);
                if (string.IsNullOrEmpty(imagePath))
                {
                    AppLog.Info("Open: user did not provide the original file");
                    throw new FileNotFoundException();
                }
                AppLog.Info($"Open: user pointed to original file '{imagePath}'");
                metadata.OriginalImage = imagePath;
            }

            numberedBitmap.Dispose();
            var originalBitmap = BitmapExtensions.LoadBitmapFromFile(metadata.OriginalImage);
            originalBitmap.ApplyExifOrientation();
            pvm.OriginalPropertyItems = originalBitmap.PropertyItems;
            if (metadata is AutoNumMetaData_V2 v2
                && (long)v2.OriginalImageWidth * v2.OriginalImageHeight < (long)originalBitmap.Width * originalBitmap.Height)
            {
                // The numbered file was made from the reduced copy of an oversized original
                // (its coordinates refer to that copy), so bring the original to that size —
                // whatever the size limit is set to now. The copy may have been rotated since.
                bool sameOrientation = (originalBitmap.Width >= originalBitmap.Height) == (v2.OriginalImageWidth >= v2.OriginalImageHeight);
                originalBitmap = originalBitmap.ReduceTo(sameOrientation
                    ? new Size(v2.OriginalImageWidth, v2.OriginalImageHeight)
                    : new Size(v2.OriginalImageHeight, v2.OriginalImageWidth));
            }
            pvm.Bitmap = originalBitmap;
            pvm.OriginalImageFilename = metadata.OriginalImage;
            pvm.CurrentImageFilename = currentFilename;
            pvm.InitFromMetadata(metadata);
            RefreshPreviewAfterMetadataLoad();
        }

        private async Task<string> AskForOriginalFilename(string orignalFilename)
        {
            var settings = new MetroDialogSettings()
            {
                AffirmativeButtonText = "Ja",
                NegativeButtonText = "Nein",
                ColorScheme = MetroDialogColorScheme.Theme,
                DefaultButtonFocus = MessageDialogResult.Affirmative,
                Icon = new PackIconMaterial
                {
                    Kind = PackIconMaterialKind.FileQuestionOutline,
                    Width = 64,
                    Height = 64
                }
            };

            var result = await _mainVM.DialogCoordinator.ShowMessageAsync(_mainVM,
                "Original Bild nicht gefunden!",
                $"Sie haben versucht, ein von AutoNumber erstelltes Bild zu öffnen. Um dieses weiter bearbeiten zu können, " +
                $"wird das Originalbild benötigt. AutoNumber konnte dieses Bild nicht finden. " +
                $"Möchten Sie das Originalbild selbst suchen?", MessageDialogStyle.AffirmativeAndNegative, settings);

            if (result == MessageDialogResult.Affirmative)
            {
                return GetFilename(out string filename) ? filename : string.Empty;
            }
            return string.Empty;
        }

        /// <summary>Open dialog filter for all files AutoNumber can open.</summary>
        public static string SupportedFilesFilter
        {
            get
            {
                var pattern = string.Join(";", SupportedExtensions.Select(extension => $"*{extension}"));
                return $"AutoNum Dateien ({pattern})|{pattern}";
            }
        }

        private bool GetFilename(out string filename)
        {
            var info = new FileDialogInfo
            {
                Filter = $"{SupportedFilesFilter}|JPEG Files (*.jpg;*.jpeg)|*.jpg;*.jpeg|PNG Files (*.png)|*.png|TIFF Files (*.tif;*.tiff)|*.tif;*.tiff|GIF Files (*.gif)|*.gif|PDF Files (*.pdf)|*.pdf|All Files (*.*)|*.*",
                FilterIndex = 1, // Sets AutoNum-compatible files as the default filter
                InitialDirectory = GetLastOpenFolder(),
            };

            filename = _mainVM.DialogService.ShowOpenFileDialog(info) ?? string.Empty;
            return !string.IsNullOrEmpty(filename);
        }

        /// <summary>
        /// Folder of the currently loaded photo's original file, so the next Open dialog
        /// defaults back there — not wherever a subsequent Speichern-unter/custom output
        /// folder last redirected to, which would otherwise force browsing back manually
        /// when numbering a whole batch of photos from one source folder.
        /// </summary>
        private string? GetLastOpenFolder()
        {
            var originalFilename = _mainVM.PictureVM.OriginalImageFilename;
            if (string.IsNullOrWhiteSpace(originalFilename))
            {
                return null;
            }

            var folder = Path.GetDirectoryName(originalFilename);
            return !string.IsNullOrEmpty(folder) && Directory.Exists(folder) ? folder : null;
        }

        private void RefreshPreviewAfterMetadataLoad()
        {
            _mainVM.NameManager.RefreshAndShowNames();
            System.Windows.Input.CommandManager.InvalidateRequerySuggested();
        }

        private FileDialogInfo CreateSaveFileInfo(string fullFilename, string extension, string filter, int filterIndex)
        {
            var sourcePath = Path.GetDirectoryName(fullFilename)!;
            var file = Path.GetFileNameWithoutExtension(fullFilename);
            var isEditingProtectedOriginal = IsProtectedOriginalPath(fullFilename, _mainVM.PictureVM.OriginalImageFilename);

            var outputFile = isEditingProtectedOriginal && !string.IsNullOrWhiteSpace(_mainVM.SettingsManager.SaveFileSuffix)
                ? file + _mainVM.SettingsManager.SaveFileSuffix + extension
                : file + extension;

            // The configured output folder redirects only the FIRST save of a fresh image, i.e.
            // while the current file is still the protected original — which is also the only
            // time sourcePath is the originals folder that a relative output folder (e.g.
            // "autonum") is meant to be relative to. Once a numbered file exists, Save As just
            // suggests that file's own folder; re-resolving would append the relative folder
            // again on every Save As ("...\autonum\autonum\...").
            var initialDirectory = isEditingProtectedOriginal ? ResolveOutputFolder(sourcePath) : sourcePath;

            return new FileDialogInfo
            {
                Filename = outputFile,
                InitialDirectory = initialDirectory,
                Filter = filter,
                FilterIndex = filterIndex,
            };
        }

        private string GetCurrentSaveFilename()
        {
            return !string.IsNullOrWhiteSpace(_mainVM.PictureVM.CurrentImageFilename)
                ? _mainVM.PictureVM.CurrentImageFilename
                : _mainVM.PictureVM.OriginalImageFilename;
        }

        private string ResolveOutputFolder(string sourcePath)
        {
            var configuredFolder = _mainVM.SettingsManager.OutputFolder;
            if (!_mainVM.SettingsManager.UseCustomOutputFolder || string.IsNullOrWhiteSpace(configuredFolder))
            {
                return sourcePath;
            }

            if (Path.IsPathFullyQualified(configuredFolder))
            {
                // Absolute paths are set via the Browse button and must already exist.
                if (Directory.Exists(configuredFolder))
                {
                    return Path.GetFullPath(configuredFolder);
                }

                _mainVM.DialogService.ShowWarning(
                    $"Der eingestellte Ausgabeordner\n\n{configuredFolder}\n\nexistiert nicht. " +
                    "Es wird stattdessen der Ordner des Bildes vorgeschlagen.\n\n" +
                    "Der Ausgabeordner kann unter Datei → Einstellungen → Export angepasst werden.");
                return sourcePath;
            }

            // Relative paths (e.g. "AutoNum" or "AutoNum/test") are a subfolder next to the
            // source image, created on demand. Path.IsPathFullyQualified (not IsPathRooted) is
            // required here: a driveless path like "/AutoNum" is "rooted" but not fully
            // qualified, so it also falls into this relative branch rather than being misread
            // as absolute. Normalizing to '\' and running through GetFullPath matters because
            // SaveFileDialog.InitialDirectory (via the shell's IFileDialog) throws
            // ArgumentException on a mixed-separator path like "C:\Photos\AutoNum/test", even
            // though Directory.CreateDirectory tolerates it fine.
            try
            {
                var resolvedFolder = ResolveSubfolder(sourcePath, configuredFolder);
                Directory.CreateDirectory(resolvedFolder);
                return resolvedFolder;
            }
            catch (Exception ex)
            {
                AppLog.Warn($"Output folder '{configuredFolder}' under '{sourcePath}' could not be created, falling back to the image folder", ex);
                _mainVM.DialogService.ShowWarning(
                    $"Der Unterordner \"{configuredFolder}\" konnte nicht angelegt werden ({ex.Message}). " +
                    "Es wird stattdessen der Ordner des Bildes vorgeschlagen.");
                return sourcePath;
            }
        }

        /// <summary>The configured relative output folder below the folder of the photos.</summary>
        internal static string ResolveSubfolder(string sourcePath, string relativeFolder) =>
            Path.GetFullPath(Path.Combine(sourcePath, relativeFolder.TrimStart('\\', '/').Replace('/', '\\')));

        private static bool IsProtectedOriginalPath(string selectedPath, string protectedOriginalPath)
        {
            if (string.IsNullOrWhiteSpace(selectedPath) || string.IsNullOrWhiteSpace(protectedOriginalPath))
            {
                return false;
            }

            var selectedFullPath = Path.GetFullPath(selectedPath);
            var protectedFullPath = Path.GetFullPath(protectedOriginalPath);
            return string.Equals(selectedFullPath, protectedFullPath, StringComparison.OrdinalIgnoreCase);
        }

        private readonly MainVM _mainVM = mainVM;
        private bool _isOpening;
        private RelayCommand? _openImageCommand;
        private RelayCommand? _saveCommand;
        private RelayCommand? _saveAsCommand;
        private RelayCommand? _exportNameTemplateCommand;

        /// <summary>Added to the image's name: "Foto_num_Namen.docx".</summary>
        internal const string NameTemplateSuffix = "_Namen";

        /// <summary>Long side in pixels: about 200 dpi across an A4 page, small enough for e-mail.</summary>
        private const int NameTemplatePhotoSize = 1400;
    }

    /// <summary>A PDF without AutoNumber's data; batch processing passes over it.</summary>
    public class NotAnAutoNumberPdfException(string message) : Exception(message);
}
