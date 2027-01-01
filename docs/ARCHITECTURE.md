# AutoNum — Architecture Overview

## Purpose
AutoNum is a WPF desktop application (.NET 8, C# 12) that opens photos, detects faces via OpenCV (OpenCvSharp4), places numbered labels, and exports a numbered image with optional stacked text blocks (title, image information, image ID) and name list. It uses MahApps.Metro for the shell and dialogs.

## Project Structure

```
AutoNum/
├── Classifiers/                 # face_detection_yunet_2023mar.onnx (copied to output, PreserveNewest)
├── Infrastructure/             # Cross-cutting services/converters/messages
│   ├── Messages.cs             # WeakReferenceMessenger message types
│   ├── DialogService.cs        # Open/Save/error dialogs
│   ├── AppLog.cs               # Application log file (%AppData%/AutoNum/autonum.log) over System.Diagnostics.Trace
│   ├── IDialogService.cs
│   ├── SilentDialogService.cs  # For batch processing: throws instead of asking
│   ├── BatchLauncher.cs        # Starts the batch window in a process of its own; decides the window at startup
│   └── Converters.cs           # WPF  converters (bitmap/color/visibility/etc.)
├── Model/                      # Persistence and image-processing helpers
│   ├── NameTemplate.cs, WordNameTemplate.cs # Form for others to fill in the names (text, Word)
│   ├── Analyzer.cs             # Text layout and measurement logic
│   ├── AutoNumMetaData.cs      # Metadata schema + JSON (V1-V5 router)
│   ├── AutoNumMetaData_V2.cs   # V2 metadata additions
│   ├── AutoNumMetaData_V3.cs   # V3 sizing anchors + relative scales
│   ├── AutoNumMetaData_V4.cs   # V4 persisted row-definition boundaries
│   ├── AutoNumMetaData_V5.cs   # V5 marker: label CenterX/CenterY are the true center (not top-left)
│   ├── FaceLabelAnchor.cs      # 3x3 anchor enum + fractional mapping for face-relative label placement
│   ├── AppSettings.cs          # App-wide settings model + %AppData% JSON store
│   ├── BitmapExtensions.cs     # EXIF copy/orientation, legacy UserComment read + patch restore, reduce-on-open size limit
│   ├── ExtensionMethods.cs     # Render/export pipeline
│   ├── AppSegmentIO.cs         # JPEG APP4 segment read/write (metadata JSON + patches)
│   ├── SizingModel.cs          # Shared label/name/title baseline + scale math
│   ├── PatchData.cs            # Patch payload model
│   ├── PdfPayloadContract.cs   # PDF-embedded payload schema (manifest + entries)
│   ├── PdfPayloadStore.cs      # PDF payload zip create/read + embed/extract
│   ├── NamesTableLayout.cs     # Shared names-table contracts/options and sizing constants
│   ├── NameTableLayoutEngine.cs# Shared names-table layout computation (wrap-aware row geometry)
│   ├── NameFlowLayoutEngine.cs # Running-text names list: line breaking, alignment, shared GDI+ text settings
│   ├── RowClusterer.cs         # Row detection: chain clustering + slanted boundary fitting
│   ├── PdfReportRenderer.cs    # QuestPDF layout of the printable PDF report
│   ├── SidecarExportData.cs    # Export DTOs shared by CSV/JSON sidecars and the PDF report

│   └── FontFamilyResolver.cs   # Safe metadata font-family restore with fallback logging
├── ViewModels/                 # MVVM view models (INotifyPropertyChanged)
│   ├── MainVM.cs               # Composition root for managers/view models
│   ├── ImageVM.cs              # Loaded bitmap, persons, zoom/pan, file paths
│   ├── FileManager.cs          # Open/save orchestration + overwrite protection
│   ├── LabelManager.cs         # Number labels styling and numbering
│   ├── NameManager.cs          # Name list behavior and layout
│   ├── TitleManager.cs         # Title behavior and styling
│   ├── ImageInfoManager.cs     # Secondary image-information banner behavior and styling
│   ├── ImageIdManager.cs       # Image ID behavior and styling
│   ├── TextElementManagerBase.cs # Shared base of Title/ImageInfo/ImageId managers (scale/colors/metadata restore)
│   ├── RowBoundaryMath.cs      # Shared row-resolve + midline-boundary geometry (single source)
│   ├── SettingsManager.cs      # App-wide defaults (persisted settings, OK/Cancel transaction)
│   ├── ElementDefaults.cs      # Per-element formatting defaults bound by the settings dialog
│   ├── BatchVM.cs, BatchItemVM.cs # Batch window: options, progress, results
│   ├── BatchInput.cs           # Files/folders → list of photos
│   ├── BatchProcessor.cs       # Numbers and saves the photos on a worker thread, creates the ZIP
│   ├── FaceDetector.cs         # Static OpenCV detector configuration/execution
│   ├── Person.cs, MarkerVM.cs, MarkerLabel.cs, TextLabel.cs
│   └── LabelStyle.cs, TextStyle.cs
├── Views/
│   ├── MainWindow.xaml/.cs
│   ├── BatchWindow.xaml/.cs    # "Mehrere Bilder nummerieren"
│   ├── PictureDisplay.xaml/.cs
│   ├── FontManager.xaml/.cs
│   ├── FaceAnchorPicker.xaml/.cs
│   ├── Marker.xaml/.cs
│   ├── ZoomBorder.cs
│   ├── SettingsWindow.xaml/.cs # Modal tabbed settings dialog (Datei → Einstellungen... in the main menu)
│   ├── TextFormatDialog.xaml/.cs # Per-element formatting dialog (labels/title/description/ID/names)
│   └── Panels/                 # Resource dictionaries for the right-column panels
│       ├── NamesView.xaml
│       ├── ImageInfoView.xaml
│       ├── ImageIdView.xaml
│       └── TitleView.xaml
└── docs/release/
    ├── NEXT_RELEASE.md
    ├── CHANGELOG.md
    └── RELEASE_PROCESS.md
```

## Key Design Patterns

### MVVM + Messenger
- Views bind to ViewModels only; no View references inside ViewModels.
- Cross-VM events use `CommunityToolkit.Mvvm.WeakReferenceMessenger`:
  - `NewImageOpenedMessage` (fresh image loaded)
  - `MetadataLoadedMessage` (saved AutoNum image restored)
  - `LabelsChangedMessage` (renumber/layout refresh)

### Composition Root in `MainVM`
`MainVM` constructs and exposes `ImageVM`, `FileManager`, `LabelManager`, `NameManager`, `TitleManager`, `ImageInfoManager`, `ImageIdManager`, and `SettingsManager`.

### Shared Style Objects
`MarkerLabel.Style` (`LabelStyle`) and `TextLabel.Style` (`TextStyle`) hold shared visual settings and notify through weak subscriptions.

### JPEG Metadata Storage (APP4, not EXIF)
- Since 2.5 the `AutoNumMetaData` JSON of a saved JPEG lives in its own custom **APP4** segment (magic `ANumJSON`, UTF-8), written by `AppSegmentIO.InjectSegments` next to the pixel-patch segments (magic `AutoNum\0`). Both kinds share the same header/chaining format and are told apart by the 8-byte magic, so payloads of any size are fine.
- **Segment layout** (inserted right after SOI, metadata first, then patches; must stay readable for all existing files):
  ```
  FF E4                      APP4 marker
  uint16 BE                  segment length (includes these 2 bytes, not the marker)
  8 bytes                    magic: "ANumJSON" or "AutoNum\0"
  uint16 LE                  segment index (0-based)
  uint16 LE                  total number of segments
  ...                        payload chunk; the chunks of all segments joined give the payload
  ```
  Payload of `ANumJSON`: the JSON as UTF-8. Payload of `AutoNum\0`: `uint16` patch count, then per patch `float32` X, Y, Width, Height, `uint32` PNG length and the PNG bytes (all little-endian).
- **Patches** are the image regions under the labels, captured from the export canvas before the labels are drawn. Title and footer need none: the photo is cropped back using the image size stored in the metadata.
- **Why not EXIF `UserComment` (the pre-2.5 carrier):** GDI+ writes the whole EXIF block — including the camera's embedded thumbnail (often 50+ KB) and MakerNote — into a single APP1 segment capped at 64 KB. Copying the original EXIF plus a UTF-16 JSON of a few KB overflowed that cap on such photos and the encoder threw `ExternalException` ("A generic error occurred in GDI+"). Besides, digiKam treats `UserComment` as its own caption field and overwrites it on metadata write-back; Exiv2-based tools copy unknown APPn segments unchanged, so the APP4 data survives.
- The exported JPEG therefore keeps the **complete original EXIF** (`CopyMetadataFrom` only skips Orientation, which is already applied to the pixels, and `UserComment`, so stale pre-2.5 JSON is never propagated) plus a `Software` tag (`ApplySoftwareTag`). No `UserComment` mirror is written — AutoNum ≤ 2.4 treats a 2.5 file as a plain photo, which was an accepted trade-off for simplicity.
- Reading (`FileManager.ReadJpegMetadata`): APP4 JSON first, then `BitmapExtensions.GetLegacyMetadata` (EXIF `UserComment`) as the fallback for files written by older versions. The file is read into memory once and the same bytes feed the bitmap decoder, the metadata reader and the patch reader.
- `WriteJpg` catches `ExternalException` from the GDI+ encoder and shows an error dialog instead of crashing, as a safety net for any remaining EXIF-size edge case (e.g. an original whose APP1 is already at the 64 KB limit).

### Logging (`Infrastructure/AppLog.cs`)
- **One log file**, by default `%AppData%/AutoNum/autonum.log` (`AppLog.DefaultLogPath`, next to `settings.json`), append-only, rotated to `<name>.1` when it exceeds ~1 MB at open time. Users attach it to bug reports; the unhandled-exception dialog names the path, and **Hilfe → Protokolldatei öffnen** (`MainWindow.OpenLog_Click`) opens the current file (`AppLog.LogPath`) with the shell.
- **Settings** (`AppSettings.LoggingEnabled`, default true; `AppSettings.LogFilePath`, empty = default path; schema 10) are edited in the settings dialog's **Protokoll** tab (toggle + path text box with the default as watermark + Browse). `SettingsManager` applies them via `AppLog.Configure(enabled, path)` in its constructor and after every `Save()`; Configure is idempotent and switches/closes the file at runtime, logging the hand-over in the old file. If the file can't be opened it returns a German message, exposed as `SettingsManager.LoggingError`, which `SettingsWindow.Ok_Click` shows as a warning — logging then stays off until the setting is fixed.
- **Start-up order**: `AppLog.Initialize()` is the first call in `App.startup` and only writes the session header into an in-memory buffer; nothing touches the disk until the settings are known and `Configure` flushes the buffer into the file (so a disabled log leaves no file behind, and the settings-load lines still end up in the file). `AppLog.EnsureConfigured()` falls back to the default log for an unhandled exception thrown before the settings were loaded.
- **Thin wrapper over `System.Diagnostics.Trace`**: `AppLog.Info/Warn/Error(message, ex?)` map to `Trace.TraceInformation/Warning/Error`, so output also reaches the debugger's output window through the default listener. The private `FileTraceListener` writes one line per message: `yyyy-MM-dd HH:mm:ss.fff [LEVEL] message`, with `Exception.ToString()` appended on the following lines. Call sites use `AppLog`, never `Trace` directly.
- **What to log** (the policy, so the file stays readable for a user's problem):
  - `Info` — session header (version, OS, .NET, culture), settings loaded/migrated/saved, and every file open/save milestone with the data that decided the code path: path, metadata version and *source* (APP4 segment, legacy EXIF UserComment, PDF payload), restore mode (embedded patches vs. original file, incl. whether that file exists), counts (persons, faces detected, labels), pixel size, bytes written; redetect/rotate results.
  - `Warn` — degraded behaviour the user may not notice: font fallback, settings reset to defaults, APP4/patch segment present but undecodable, EXIF tag dropped on save, output folder fallback, save write failure before the retry dialog.
  - `Error` — failures that abort an action or surface as a dialog, always with the exception: open/save failures, metadata-restore failures in the managers, unhandled exceptions.
  - **Not** step-by-step chatter (computed sizes, "completed" markers, per-patch loops) — the 2.5 cleanup removed ~40 such `Trace.WriteLine`s; use the debugger for that.
- **Unhandled exceptions**: `App.xaml.cs` wires `DispatcherUnhandledException` (UI thread, including `async void` command handlers — marked `Handled` so the app stays alive and the user can still save), `AppDomain.UnhandledException` (non-UI threads — the process still terminates afterwards, but the user learns why) and `TaskScheduler.UnobservedTaskException` (logged only, then observed). Each logs via `AppLog.Error` and shows a `MessageBox` naming the log file. This is the last line of defence, not a substitute for proper error handling in commands.

### Scale-Factor Sizing Model
- Label diameter baseline is computed once from detected face size (or, without any faces, from the image diagonal: `SizingModel.LabelDiameterNoFacesFactor`).
- Label font 100% baseline is fitted to that baseline diameter.
- Text fonts (names list, title, description, image ID) have a 100% baseline of their own, `BaseTextFontSize`, derived from the image size (`SizingModel.ComputeBaseTextFontSize`) and stored in the metadata since 2.3. Files saved before that have scales relative to the label font; on load `LabelManager` therefore takes the stored label font size as the text baseline for them (V3: `BaseLabelFontSize`, V1/V2: `LabelsFont.Size`), which gives back the saved font sizes.
- **Scale factors** (0.25–4.0) are applied to these baselines to derive displayed sizes:
  - `ResolveSize(baseSize, scale) = baseSize * scale`
  - Unscaled (neutral) state is always `scale = 1.0`
- UI sliders represent scale values via exponential mapping:
  - `scale = 0.25 * 16^(slider_position)` (slider position is 0–1)
  - Slider position 0.5 corresponds to `scale = 1.0` (unscaled)
  - Slider position 0.0 corresponds to `scale = 0.25` (25% of base)
  - Slider position 1.0 corresponds to `scale = 4.0` (400% of base)
- V3 metadata stores both exact anchors and relative scales so reopen is deterministic while V1/V2 files migrate through legacy size ratios.
- V5 metadata is a pure version marker: label `CenterX`/`CenterY` are the circle's true center (pre-V5 files stored the top-left corner instead). `ImageVM.InitFromMetadata` migrates pre-V5 positions by offsetting by half the saved label diameter so previously-saved images/PDFs render unchanged after reopening.

### Face-Relative Label Anchor
- `FaceLabelAnchor` (`Model/FaceLabelAnchor.cs`) is a 3x3-grid enum (Top/Middle/Bottom × Left/Center/Right) controlling where a freshly detected face's label is centered within the detected face rectangle.
- Applies only to newly created labels (open, redetect, rotate); existing labels are never moved retroactively when the setting changes. Never persisted in metadata — once a label exists its coordinates are indistinguishable from a manually placed one.
- Configured via the reusable `Views/FaceAnchorPicker.xaml` control (a 3x3 grid of dot-style `RadioButton`s, same DependencyProperty pattern as `FontManager`), used in two places with different scope:
  - **Settings window → Erkennung tab**: binds directly to `SettingsManager.FaceLabelAnchor`, the persisted app-wide default (`AppSettings.DefaultFaceLabelAnchor`) applied to every freshly opened image. No redetect action here — same as every other default value, changing it never touches an already-open image.
  - **Label formatting dialog** (`TextFormatDialog` opened for `LabelManager`): binds to `LabelManager.FaceLabelAnchor`, a per-session value scoped to the current image, plus a "Neu Erkennen" button bound to the existing `LabelManager.RedetectFacesCommand` (which already confirms before deleting names). Picking an anchor here only takes effect once "Neu Erkennen" is clicked, and never changes the app-wide default on its own.
  - The only paths that cross from "this image" to "the default" are explicit: the format dialog's **"Als Standard übernehmen"** button, or editing the Erkennung tab directly. `SettingsManager.ApplyCurrentImageFormattingDefaults` (Formatierung tab's "Auf das aktuelle Bild anwenden") deliberately does *not* touch `LabelManager.FaceLabelAnchor` — pushing the default into a live image's working anchor was considered and explicitly rejected as unrequested scope creep.
  - `LabelManager.FaceLabelAnchor` is reseeded from `SettingsManager.FaceLabelAnchor` whenever a new image is opened (both the `NewImageOpenedMessage` and `MetadataLoadedMessage` handlers), so each editing session starts from the current default rather than carrying over a previous image's experiment.
- `LabelManager.SetLabels` resolves the anchor to a fractional position via `FaceLabelAnchor.ToFraction()` and `ResolveAnchorPosition`, which pushes every anchor outward by `AnchorOutwardMargin` (currently 0.2, i.e. 20% of face width/height beyond the tight detected-face box on whichever edge the anchor points toward) — equivalent to inflating the face rect by that fraction on each side before placing the anchor at its exact 0..1 point. Replaces an earlier `BottomCenter`-only overshoot special case; `Center` is unaffected by the margin either way.

### Numbering Direction
- `LabelManager.NumberingMode` (`Model/NumberingMode.cs`) decides how an image is numbered: `ByRow` (row by row, left-to-right by `Label.X`), `LeftToRight` (by `Label.X` only) or `Manual` (existing numbers never change).
- `LabelManager.Numerate()` is the only method that sorts, assigning 1..n. Edits (add/remove a label, drag one (`FinishMove`, which also re-resolves the rows: a label always belongs to the row it sits in, whether or not row mode shows the boundaries), row-edit commit, direction change) go through `UpdateNumbering()`, which calls `Numerate()` except in `Manual`, where it only refreshes sizes and layout. `SetLabels` (open, redetect, rotate) always calls `Numerate()`: freshly detected faces start out numbered, by row in `Manual`.
- In `Manual`, `AddPersonAt` hands out the lowest free number, so a deleted number leaves a gap that the next new label fills. Leaving `Manual` renumbers; the setter asks first (`ConfirmLeavingManualNumbering`) if something would be lost for good. `HasManualChanges()` derives that from the data instead of a dirty flag, so it also works for reopened files: the numbers match neither automatic order, or the dividers differ from the row ends. Row mode is unavailable, and `RedetectFacesCommand` is disabled as long as there are labels; without any it stays enabled, so that photos opened with face detection off can still be detected.
- `NameManager.GroupOf(person)` is the one place that decides the groups of the names list; the preview/JPG layout (`Analyzer.PlacePersonNames`) and the exports (`SidecarPerson.Row`, from which the PDF builds its groups) both use it. `ByRow`: the row. `Manual`: by number, divided after each of `NameManager.DividerNumbers` (user text "7, 16", per image, metadata field `NamesDividerNumbers`); prefilled with the row ends when coming from `ByRow` or detecting faces, empty = one list. `LeftToRight`: no groups. Without groups there are no dividers and the exports write row 1.
- Row mode needs `IsNumberedByRow`. In the other modes `Person.Row` and the boundaries are kept, so switching back to `ByRow` restores them.
- `LabelManager.NumberBottomUp` flips the row walk: `false` (default) starts at the top row, `true` at the bottom row. Within a row the order is always left-to-right. The "unassigned" sentinel for `Row <= 0` flips with the direction (`int.MaxValue` ↔ `int.MinValue`) so row-less labels stay last either way.
- Scope of mode and direction mirrors the other per-image settings, **not** `FaceLabelAnchor`: both are persisted per image (optional `NumberingMode`/`NumberBottomUp` fields on `AutoNumMetaData_V1`, null in older files → by row, top-down, which is how they were numbered) and seeded from `SettingsManager` on both open paths. The load paths call `SeedNumberingMode`/`SeedNumberBottomUp` rather than the property setters, because the setters renumber immediately and restored numbers must come from the file, not be recomputed.
- UI: the app-wide defaults (`SettingsManager.NumberingMode`/`NumberBottomUp`) are in the settings dialog's **Erkennung** tab. For the current image, the mode is the dropdown in the main window's Nummerierung group and the direction a checkbox in the label `TextFormatDialog` (enabled only in `ByRow`), which also pushes the direction to the default via "Als Standard übernehmen".
- The names-table renderers stay **direction-agnostic**: `Analyzer.PlacePersonNames` and `PdfReportRenderer` order their row groups by `Min(Number)` inside the group instead of by row index. That is identical to ordering by row index for top-down numbering and automatically correct for bottom-up, so neither renderer (nor `SidecarExportData`, which already sorts by number) needs to know the direction. The names list therefore always reads 1..n.
- Row divider text is the one **display-only** mirror: `NameManager.ResolveDisplayRowNumber` prints `maxRow - row + 1` when numbering bottom-up, so the front row that holds number 1 is also labelled "Reihe 1". Stored `Person.Row` values, `RowBoundary` geometry and row-edit mode keep counting from the top — deliberately, since flipping the stored indices would ripple into row detection, boundaries, metadata and sidecars for no functional gain.

### Row Detection (`Model/RowClusterer.cs`)
- Runs whenever faces are detected (fresh image, redetect, rotate), whatever the numbering mode, because the mode can be changed later; called from `LabelManager.AssignDetectedRows`, which stores the result (per-person `Row` plus `RowBoundaries`/`RowCount`) in `ImageVM.CurrentMetadata`.
- Clusters the **label anchor points** (not the raw face rectangles) so the emitted boundaries provably separate exactly what the rest of the app tests against boundaries (row-edit mode, drag-across-boundary, metadata reload). The detected face rectangles contribute only their heights, as the size scale for all tolerances — the algorithm is scale-invariant and needs no up-front row-count guess.
- Pipeline (all constants are multiples of the median face height, see the tuning constants at the top of the class): 1) chain growth — union-find linking of horizontally neighbouring labels at similar height, as in OCR text-line segmentation (tilt-tolerant, local); 2) merge of broken chains via mutual line-fit prediction, capped to a max horizontal gap so far-apart stragglers can't fuse; 3) straggler/singleton attachment at looser tolerances; 4) merge of adjacent rows that no straight boundary could separate (>25% of the smaller row misclassified) — the straight-boundary row model is the authority on what counts as separate rows; 5) merge of adjacent rows closer than ~1 face height (stratification noise, e.g. children of different heights in one row).
- Boundaries: all boundaries share a single **global slope** (size-weighted average of the row line fits, clamped) since row tilt comes from camera/terrain and is common to the whole photo — parallel boundaries can never cross inside the image. Each boundary's intercept is the best 1D separation of the two adjacent rows (max margin when separable, min errors otherwise), emitted as slanted `RowBoundary(LeftY, RightY)`.
- Final row numbers are then **re-resolved from the boundaries** (same `GetYAtX` rule as `ImageVM`/row-edit mode), so "every label starts on its detected side" is an invariant by construction; boundaries whose row ends up empty are dropped.

### Detection Settings
- `FaceDetectionEnabled` covers the *automatic* detection only (open, rotate); a manual "Gesichter neu erkennen" always works. There is no separate row detection switch: settings schema 13 replaced `RowDetectionEnabled` with `DefaultNumberingMode` (face detection off → `Manual`, only row detection off → `LeftToRight`, otherwise `ByRow`). The old property remains in `AppSettings` for that migration only.

### Names Table Placement (below or beside the photo)
- `NamesPlacement` (`Model/NamesPlacement.cs`): `Below` (full photo width under the photo and the image-ID line — the only layout before 2.5) or `Right` (a column beside the photo, top-aligned with it). `NamesSideWidth` holds the range/default of the column width as a fraction of the photo width (0.15–1.0, default ½). Only "right" exists on purpose: the photo stays at x = 0, so label coordinates, pixel patches and the `RestoreFromPatches` crop rectangle are untouched; a list on the left would shift all of them and need a new reconstruction field.
- **One geometry, three consumers.** `NameManager.ShowNames` computes the table origin/width (`(0, photoHeight + idLine)` × photo width below; `(photoWidth, 0)` × `photoWidth · scale` beside), runs `Analyzer.PlacePersonNames(startX, width, startY, …)` — which writes row bounds in photo coordinates into the `TextLabel`s — and publishes the result as `ImageVM.NamesRegion` (`NamesRegion(X, Y, Width, Height, Beside)`; beside the photo the height is at least photo + ID line). `ImageVM.CompositeWidth` = photo width + column width. From there: the WPF preview binds the names background border to `NamesRegion.*` and the title panel / row-divider host to `CompositeWidth` (row controls are `Marker`s on the canvas whose `Canvas.Left/Top` bind to the `TextLabel` X/Y, so they follow automatically); `ToNumberedBitmap` sizes the bitmap `CompositeWidth × (title + max(photo + ID, names))` beside vs. `photo width × (title + photo + ID + names)` below, paints the names background over the column (and under the photo if the table is taller), and `DrawNames` draws the rows at their stored X/Y plus the title offset. The title/description band spans the full composite width in both renderers (its height is calculated for that width by `TopTextLayout`, see "AI Interface" below; the preview panel has the same width, so wrapping matches). The image-ID line stays photo-wide. The row-edit strip is placed at `CompositeWidth`, i.e. right of the column.
- **PDF** is unaffected: `PdfReportRenderer` is its own page layout (image, then table), not the composite.
- **Scope**: per image (`NameManager.Placement`/`SideWidthScale`, persisted as optional `NamesPlacement`/`NamesSideWidthScale` on `AutoNumMetaData_V1`; null in older files → Below, which is how they were rendered) and seeded from `SettingsManager.NamesPlacement`/`NamesSideWidthScale` (`AppSettings.DefaultNamesPlacement`/`DefaultNamesSideWidthScale`, schema 11) through `ApplyCurrentImageFormattingDefaults`. UI: radio buttons + width slider in the names `TextFormatDialog` (current image; "Als Standard übernehmen" pushes both) and in the settings dialog's **Formatierung** tab (default).
- Column count, row dividers and divider text have the same scope and the same two UI places (`SettingsManager.NamesColumnCount`/`NamesRowDividersEnabled`/`NamesRowDividerTemplate`, schema 13).

### File Menu Commands
- `MainWindow.xaml` hosts a top `Menu` (Datei: Öffnen/Speichern/Speichern unter/Kopie ohne Details speichern/Namensvorlage exportieren/Metadaten exportieren/Einstellungen; Hilfe: Handbuch) instead of the old left-panel buttons — there is no left column in the main grid anymore, and no title-bar gear button (Einstellungen now lives in the Datei menu, `MainWindow.xaml.cs`'s `OpenSettings_Click`).
- `FileManager.ResolveOutputFolder(sourcePath)` decides the Save-As/Export-metadata dialog's initial directory from `SettingsManager.UseCustomOutputFolder`/`OutputFolder`: an absolute (`Path.IsPathFullyQualified`) folder must already exist (set via the Browse button); a relative folder (e.g. `AutoNum`, or `/AutoNum` — leading separators are trimmed) is created on demand as a subfolder next to the source image. Everything is normalized through `Path.GetFullPath` before being handed to `SaveFileDialog.InitialDirectory`, since the underlying shell API throws on a mixed-separator path (e.g. `C:\Photos\AutoNum/test`) even though `Directory.CreateDirectory` tolerates it.
- `DialogService.ShowDialog` passes `SaveFileInfo`/`OpenFileInfo.FilterIndex` through to the native dialog's `FilterIndex`, used to preselect the JPG/PDF filter in Save As per `SettingsManager.DefaultSaveFormat`.

### Opening Files
- `FileManager.OpenFileAsync(filename)` is the single way in: the Open dialog, files dropped on the main window (`MainWindow.Window_PreviewDrop`) and startup arguments (`App.startup`, i.e. a file dropped on the program icon) all end there. It asks before replacing an image in which names have been entered. There is no tracking of unsaved changes, so it also asks if they were saved.
- `FileManager.CanOpen(paths)` decides what is accepted: one existing file with a supported extension. Several files and folders go to the batch window (`BatchInput.CanProcess`, see Batch Processing). The window uses it for the cursor during the drag, `OpenPathsAsync` explains a rejected startup argument in a dialog.
- The window handles the *preview* drag events, because text boxes would otherwise reject files. Drops are ignored while a dialog is open, and the file is opened after the drop handler has returned, as Explorer is blocked until then.
- **"Senden an"** (`Infrastructure/SendToShortcut`): a shortcut in the user's SendTo folder, off by default, switched in the settings dialog's **Explorer** tab. The shortcut itself is the setting, nothing is stored in `settings.json`: `SettingsManager.BeginEdit` reads it, `CommitEdit` creates or deletes it. The app manages it instead of the installer because it belongs to the Windows user, and so that it works for the ZIP version; at startup it is repaired if its target no longer exists. The uninstaller deletes it for the user who uninstalls.
- **"Öffnen mit"** is registered by the installer only (`[Registry]` in `setup.iss`: ProgID `AutoNumber.File`, listed under `OpenWithProgids` of each supported extension). Keep the list in step with `FileManager.SupportedExtensions`. Default programs are not touched.
- Every start with a file opens a new window. The windows share the settings file (the last save wins) and the log file (`AppLog` appends at the current end, so lines of both windows are kept).
- The tunable values of the detection are `FaceDetectorOptions` (`Default` = what the app uses). `FaceDetector.DetectCandidates` returns everything the passes report, `Merge` picks the faces. `tools/DetectionEval` (developer tool, outside the solution) measures them against annotated photos and tries other values; see its README.
- Started from Explorer, the current directory can be any folder. `FaceDetector` therefore switches it to the program folder before loading the model; OpenCV can't open an absolute path with characters outside the system's code page.

### Batch Processing
- **Own process**: `MarkerLabel.Style`/`TextLabel.Style` and the default messenger are shared by a whole process, so a second `MainVM` would restyle the image open in the editor. One `AutoNumber.exe` therefore chooses its window at startup (`BatchLauncher.IsBatchStart`): several files, a folder or `--batch` → `BatchWindow`, anything else → `MainWindow`. The editor (menu, drop) starts a second process with `--batch <list file>`; the paths go through a temporary file because of the length limit of command lines. The two processes don't communicate.
- **`BatchProcessor`** runs a `MainVM` without a window on one STA thread with its own dispatcher (the persons' weak event handlers are only cleaned up when a dispatcher gets idle). Each run uses a new `MainVM`, after `WeakReferenceMessenger.Default.Reset()` has silenced the previous one.
- **Same code as the editor**: `FileManager.LoadAsync` (`mayAsk: false`) and `WriteJpgOrPdf`. Dialogs are replaced by `SilentDialogService`, which throws; the message ends up in the result list. New code on this path must not open dialogs other than through `IDialogService`.
- **Files**: nothing is overwritten. `Output.Add` reserves a name (" (2)", " (3)", ... appended) that is free both on disk and among the names used in the ZIP file. If a photo fails, everything written for it is deleted. The default target folder is left out when searching subfolders; a target folder the user chose is searched, as it may contain photos.
- **Name templates**: per image and/or one common file (`BatchTemplateScope`), see Name Templates below. CSV/JSON sidecars are switched off on the run's own `SettingsManager` (never saved), as there are no names yet.
- **Files already saved by AutoNumber** are restored like in the editor, but not saved again: they get a template with their names and are added to the ZIP file unchanged. If the original of a V1 file is missing, that is an error in the list.
- **ZIP only**: the images are written to a temporary folder first. After cancelling, no ZIP file is created.

### Name Templates
- A form for people without AutoNumber: `FileManager.BuildNameTemplate` collects the current image as a `NameTemplateImage` (photo with labels from `ToPhotoWithLabelsBitmap`, reduced to 1400 px; groups as in the names list), `NameTemplate.Write` writes one or more of them as `.txt` or, through `WordNameTemplate` (Open XML SDK, Word not needed), as `.docx`. In the Word file the photo is made up to 30 % smaller if the names then fit on the same page (heights are estimated, since only Word knows the real layout); the last three rows of a table always stay together.
- For reading names back in later (#32), the Word file contains a custom XML part (`urn:autonumber:name-template`, with a `version`): per image the file name, image ID, size and the position of each number. The caption of each table (`AutoNumber <index>`) links it to its image. Templates already sent out must stay readable, so raise the version when changing this.

### Person Details
- Besides the name a person can carry details that identify it in the sources: birth and death (date and place), a free note ("Zusatz") and a reference ("Kennung", the person's ID in the user's family tree program, never printed). Dates are **plain text** on purpose ("um 1854", "vor 1860", only a year). There are no fields for relations; those go into the note, so the app does not turn into a family tree program.
- `Person` (view model) holds the six strings plus `HasDetails` / `DetailsSummary`; `Model/PersonDetails` is the stored form. `AutoNumPerson.Details` is optional and left out of the JSON for a person without details, so files without details look exactly as before and older files load unchanged. No new metadata version: AutoNum ≤ 2.7 ignores the field and drops it when it saves the file.
- Entry: a button column in the names table (`NamesView.xaml`, cell not focusable, so Tab/Enter still run down the name column) raises `MainWindow.OpenPersonDetailsCommand`, which opens `PersonDetailsDialog` for that one person. The fields bind to the `Person` itself and apply at once (no OK/Cancel, like the formatting dialogs); the person's marker is highlighted while the dialog is open.
- `PersonDetails.FullText` builds the one-line text ("*2.3.1854 Ingolstadt, †um 1920 München, Sohn des …") used by the tooltip, the second line in the app's names table and the "all details" print level.
- **Print levels** (`PersonDetailLevel`): `NameOnly`, `LifeDates` ("Hans Müller (1839–1901)", built by `PersonDetails.LifeDates`: only the year, a word in front of it such as "um"/"vor" is kept, no line break at a space inside the brackets) and `All` ("Hans Müller (*2.3.1854 Ingolstadt, †um 1920 München, Sohn des …)", from `FullText`). The details always follow the name **in the same line and font**, in brackets; there is deliberately no second line or smaller font in the output (this is not a layout program). One setting, `NameManager.DetailLevel`, applies to preview, JPG and PDF alike: who wants a compact JPG and a detailed PDF switches the level between the two saves. It is per image (`NamesDetailLevel` in the metadata, null = `LifeDates`) with a default in the settings. A person without details looks the same at every level.
- Rendering: `PersonDetails.NameLine` gives the text of a person's entry. `Analyzer.PlacePersonNames` measures it and writes it into the person's `TextLabel.DisplayText`, which the WPF template (`Marker.xaml`) and the GDI+ `DrawNames` both draw; `PlacePersonNamesFlow` appends `PersonDetails.NameSuffix` as further words; the PDF gets it as `SidecarPerson.PrintedName` (not serialized).
- In the app's names table the details appear as a small second line under the row inside the name cell (`Infrastructure/NameWithDetailsColumn`, a `DataGridTextColumn` that only replaces the display element, so editing stays that of a text column); that is an aid for editing only.
- **AI interface**: listings report the details per person as flat fields (`birthDate` … `reference`, left out while empty; the same names as the JSON export), `find_person` as one line (`PersonDetails.FullText`) plus `reference`. `set_person_details` (`HeadlessEditor.SetDetails`) sets them per number and field (left out = keep, empty = remove) with the same preview, stale check (`old`), backup and verification as `set_names`. It does not touch `NamesDetailLevel` (the server changes no settings); the result shows how the changed persons are printed at the picture's level and says so when details are saved but not printed.
- `NameManager` re-lays the list out when a detail changes (`Person.DetailsSummary`), without re-sorting.
- **Name template**: `FileManager.BuildNameTemplate` puts `PersonDetails.NameLine` at the names list's level into the name cell, so the template shows what the list shows ("Nur Name" gives a template with names only). The reference is never in it, and the template's hidden XML part is unchanged.
- **CSV/JSON export**: `SidecarPerson` carries the six fields (JSON: `birthDate` … `reference`, each left out while empty; CSV: six more columns, only if a person has details, so exports of files without details are unchanged).
- **Copy without details** (Datei → "Kopie ohne Details speichern…", `FileManager.WriteCopyWithoutDetails`): writes a JPG or PDF for passing on with the level forced to `NameOnly` and `ImageVM.OmitPersonDetails` set, which keeps the details out of the metadata and the sidecars. Afterwards level, flag and `CurrentImageFilename` are restored, so the open image keeps its details and "Speichern" keeps writing the original file; the dialog refuses the open file's own name. This is deliberately a separate command and not a setting: the saved file is the only place the details are kept, and a setting would silently delete them.

## Data Flow

### Open fresh image (no AutoNum metadata)
1. `FileManager.OpenFileAsync` (see Opening Files above) loads the bitmap and applies EXIF orientation. A photo above the size limit (`SettingsManager.MaxImageMegapixels`, default 24 MP ≈ A3 at 300 dpi, user-adjustable 1–500 on the settings dialog's **Bildgröße** tab) is replaced by a reduced copy (`BitmapExtensions.ReduceIfOversized`); from here on the app only knows the reduced image — display, detection and the saved JPG/PDF all use it, the original file is never touched. Reason: archive scans of several hundred megapixels hit memory and library limits (YuNet runs at input size and OpenCV DNN dies with an uncatchable native access violation above ~200 MP; WPF fails with `UCEERR_RENDERTHREADFAILURE`) without making the numbered copy more useful. The original's EXIF items are kept.
2. `ImageVM` is initialized.
3. If `SettingsManager.FaceDetectionEnabled` is true, fresh-image face detection runs via `FaceDetector` and `NewImageOpenedMessage` triggers `LabelManager.SetLabels(...)`.
4. `LabelManager.SetLabels(...)` initializes persons, computes baseline label diameter, assigns rows (see Row Detection above — this also stores the detected slanted row boundaries in `CurrentMetadata`) and numbers the labels.
5. `SettingsManager.ApplyFreshImageDefaults(...)` ensures all managers start unscaled:
   - All managers (`LabelManager`, `NameManager`, `TitleManager`, `ImageInfoManager`, `ImageIdManager`) have `FontScale = 1.0`
   - Applies saved default toggles for names, title, and image-info visibility
   - Slider positions are all at 0.5 (unscaled baseline)
   - Fresh-image detection defaults are enabled unless the user changes them in the settings dialog

### Open saved AutoNum image
1. Metadata is loaded from either:
   - JPEG (`_num.jpg`): the AutoNum APP4 segment (`AppSegmentIO.ReadMetadataJson`, AutoNum ≥ 2.5), falling back to the EXIF UserComment (`BitmapExtensions.GetLegacyMetadata`) for files written by older versions — see JPEG Metadata Storage above, or
   - embedded PDF payload zip (`_num.pdf`) via `PdfPayloadStore`.
2. For JPEG V2/V3, the clean base image is reconstructed from embedded patches (`AppSegmentIO`/`RestoreFromPatches`). For editable PDF payloads, the clean base image is read directly from the embedded payload image. Saved files are opened at their own size (no size limit applied: their coordinates and patches refer to it). Only when a V2+ file without patches falls back to the original file and that original is larger than the size recorded in the metadata, it is scaled to exactly the recorded size (`BitmapExtensions.ReduceTo`), independent of the current size-limit setting.
3. `ImageVM.InitFromMetadata(...)` rebuilds persons and publishes `MetadataLoadedMessage`.
4. Managers restore styling/toggles/scales/font families from metadata:
   - V3 restores exact sizing anchors/scales
   - V1/V2 migrate legacy absolute sizes via stored ratios for visually equivalent results
   - Label, names, title, image-info, and image-ID font families are restored with safe fallback (`FontFamilyResolver`) when unavailable on the current system.
   - Names-table column count is restored per image (`NamesColumnCount`, clamped 1..4; missing legacy value falls back to 1).
5. After label baseline restore, `LabelManager` emits `LabelsChangedMessage` so dependent managers (`NameManager`, `ImageIdManager`) reapply scale against the restored base and avoid transient under-scaled preview.

### Rotate image (90° clockwise)
1. User triggers rotate from the left **Bild** action group in `MainWindow`.
2. `LabelManager.RotateImageCommand` asks first if names or numbers set by hand would be lost (`ConfirmDeleteAllAsync`, shared with "Alle löschen").
3. On confirmation, existing persons (labels/names) are cleared, bitmap pixels are rotated (`RotateFlipType.Rotate90FlipNone`), and `ImageVM.Init()` refreshes image dimensions/fit state.
4. Face detection is re-run on the rotated bitmap if `SettingsManager.FaceDetectionEnabled` is true, then `SetLabels(...)` recreates labels in the rotated coordinate space.
5. `LabelsChangedMessage` refreshes dependent layout/scale consumers so preview and export stay consistent.

### Save / Save As / Export Metadata (Datei menu)
All three are `FileManager` commands/methods bound directly from `MainWindow.xaml`'s `Menu` (no left-panel buttons; see Key Design Patterns → File Menu Commands below):
1. **Speichern** (`SaveCommand`) writes back to `ImageVM.CurrentImageFilename` in place, no dialog. `CanExecute` is `!IsProtectedOriginalPath(CurrentImageFilename, OriginalImageFilename)` — disabled until the current file is no longer the protected original (i.e. until the first Save As), re-evaluated via `CommandManager.InvalidateRequerySuggested()` after every open/save.
2. **Speichern unter...** (`SaveAsCommand`) shows a single Save dialog with a combined JPEG+PDF filter (`SettingsManager.DefaultSaveFormat` only controls which filter is preselected); the actual format written is decided from the extension of the path the user picks/types.
3. Both dispatch to `FileManager.WriteJpgOrPdf(filename)`, which routes to `WriteJpg`/`WritePdfWithSidecars` by extension, updates `CurrentImageFilename`, and writes CSV/JSON sidecars per `ExportCsvMetadata`/`ExportJsonMetadata` (auto-export-alongside-save toggles).
4. **Metadaten exportieren...** (`FileManager.ExportMetadataNow()`) is a separate on-demand action: its own Save dialog (CSV/JSON filter, format by extension), fully decoupled from the `ExportCsvMetadata`/`ExportJsonMetadata` toggles above — those only govern what rides along with Save/Save As, never whether this menu item works.
5. Rendering: `ToNumberedBitmap(...)` composites optional stacked title, image-information, image-ID, and names blocks (order: Title, Information, Image, ID, Names; with `NamesPlacement.Right` the names table is a column beside the photo instead — see Names Table Placement above). JPEG path copies the original EXIF unchanged, encodes via GDI+ (encoder failures are caught and shown as an error dialog), then injects the metadata JSON and the pixel patches as APP4 segments (`AppSegmentIO.InjectSegments`); PDF path embeds a versioned AutoNum payload zip (`metadata + base image`) as a standard PDF attachment for round-trip editing from `_num.pdf`.
6. Prevent overwrite only for the protected original file path (`IsProtectedOriginalPath`), checked after the Save As dialog returns.

## Slider & Scale Control Architecture

### Reusable FontManager Control
- `FontManager.xaml/.cs` is a reusable UI control containing a slider and color pickers.
- Exposes `SelectedScale` (double) as a dependency property (range 0.25–4.0, default 1.0).
- Slider in XAML is bound two-way to `SelectedScale` through `SliderToScaleConverter`:
  - Forward (VIEW → MODEL): slider position (0–1) → scale (0.25–4.0) via UI-layer slider mapping (`SliderScaleMapping`)
  - Reverse (MODEL → VIEW): scale (0.25–4.0) → slider position (0–1) via UI-layer slider mapping (`SliderScaleMapping`)
- Used in two contexts:
  1. **Text-format dialogs** (`TextFormatDialog.xaml.cs`): dynamically binds `SelectedScale` to whichever manager is open (LabelManager, TitleManager, ImageInfoManager, ImageIdManager, NameManager)
  2. **Settings window** (`SettingsWindow.xaml.cs`): binds to app-wide default scales

### Scale Propagation
Each manager that uses scale (LabelManager, NameManager, TitleManager, ImageInfoManager, ImageIdManager) follows the same pattern:
1. Holds a `FontScale` property (0.25–4.0).
2. Stores a `BaseFontSize` or `BaseLabelDiameter` computed from the image or fitted text.
3. Calls `ApplyScale()` when scale changes, which recomputes visible sizes:
   - `visibleFontSize = ResolveSize(baseFontSize, scale)` = `baseFontSize * scale`
   - Updates the corresponding UI style (e.g., `MarkerLabel.Style.FontSize`)
4. `LabelManager` also acts as the row/label orchestration point for fresh-image detection and manual re-detection, while `RowDefinitionManager` owns row preview/edit mode and row-count transitions.

### Fresh-Image & Settings Initialization
- When a fresh image opens, `LabelManager.SetLabels()` sets `LabelScale = 1.0` (always unscaled).
- `SettingsManager.ApplyFreshImageDefaults()` applies saved default scale factors to other managers:
  - `LabelManager.LabelScale = 1.0` (labels always unscaled)
  - `NameManager.FontScale = DefaultNamesFontScale`
  - `TitleManager.FontScale = DefaultTitleFontScale`
  - `ImageInfoManager.FontScale = DefaultImageInfoFontScale`
  - `ImageIdManager.FontScale = DefaultImageIdFontScale`
- Users can adjust these defaults in two ways:
  - **Per-element capture**: Open a formatting dialog (from the right-column UI), adjust the scale with the slider, click "Als Standard übernehmen" (Use as default) to save that element's current scale
  - **Batch apply**: Open Settings → Schriften tab, adjust default sliders, click "Anwenden" (Apply) to restore all saved defaults to the current image
- Scale values are displayed as percentages (e.g., "100%", "150%", "75%") next to sliders in both the Settings dialog and formatting dialogs
- Defaults are persisted in `%AppData%/AutoNum/settings.json`
- Visibility toggles for names, title, and image-info are set from saved defaults.
- When a saved AutoNum image is loaded, metadata restores per-image scale overrides and visibility settings instead.

## Settings Architecture
- App-wide defaults are persisted in `%AppData%/AutoNum/settings.json`.
- `SettingsManager` exposes bindable settings in `SettingsWindow` (modal dialog opened via Datei → Einstellungen... in the main menu, `MainWindow.xaml.cs`'s `OpenSettings_Click`). Per-element formatting defaults (scale/colors/visibility) live in five `ElementDefaults` sub-viewmodels (`Labels`/`Title`/`ImageInfo`/`ImageId`/`Names`); scalar settings (detection, export, output folder) are plain properties. The flat `AppSettings` JSON schema is unchanged — `SettingsManager` maps records ↔ flat fields on load/save.
- **Persistence is intent-driven, never automatic.** Property setters only mutate memory; `Save()` runs at exactly two user actions: the settings dialog's **OK** and the format dialogs' **"Als Standard übernehmen"**. The settings dialog is transactional (`BeginEdit`/`CommitEdit`/`CancelEdit`): it edits the live `SettingsManager` (so "Auf das aktuelle Bild anwenden" sees the edited values), OK commits + saves once, Abbrechen/✕/Esc restore the snapshot and write nothing. Note the one asymmetry: "Anwenden" changes applied to the *image* during the dialog are not rolled back by Abbrechen — only the defaults are.
- Tabs (plus **Protokoll**, see Logging above, and **Explorer**, see Opening Files above):
  - **Formatierung**: scale factor sliders for numbers, title, description (image info), image-ID, and names fonts (0.25–4.0 range via exponential mapping), plus colors; "Auf das aktuelle Bild anwenden" restores all saved defaults to the current image; per-element "Use as default" buttons in formatting dialogs save individual element scales.
  - **Namensliste**: defaults for position (below / beside, side width) and structure of the names list (table or running text and its options, columns, numbers without a name and the summary line, row dividers and row text). Same "Auf das aktuelle Bild anwenden" button as on Formatierung.
  - **Sichtbarkeit**: default show/hide toggles for title, description, image-ID, and names list on newly opened images; "Anwenden" applies them to the current image.
  - **Erkennung** (Detection): Automatic face detection enable/disable, the default numbering mode and direction (see Numbering Direction above), the face-relative label anchor (3x3 grid, see Face-Relative Label Anchor above), and a manual "Neu Erkennen" action that re-runs face detection. The detector (YuNet, see External Dependencies) has no user-configurable tuning parameters.
  - **Bildgröße**: `MaxImageMegapixels` (numeric, 1–500, default 24) — fresh photos above it are reduced on open (see Open fresh image); carries a warning that very high values can be slow or crash depending on memory. Not a per-image value: saved AutoNum files always open at their own size.
  - **Export**: save-file suffix (`SaveFileSuffix`), custom output folder (`UseCustomOutputFolder`/`OutputFolder`, absolute or relative — see File Menu Commands above), CSV/JSON auto-export-alongside-save toggles (`ExportCsvMetadata`/`ExportJsonMetadata`), and `DefaultSaveFormat` (JPG/PDF radio buttons controlling which filter is preselected in the Speichern-unter dialog).
- Scope:
  - affects **new fresh-image sessions** and detector/save defaults
  - detection defaults are enabled by default for new and migrated settings
  - does **not** override per-image values restored from metadata

## Rendering Notes
- **Live preview renderer (WPF/XAML):** marker templates in `Marker.xaml` render label circles and names-table rows. Holding **Ctrl** while dragging a label (`Marker.xaml.cs`) moves all other labels by the same delta, for quick bulk repositioning; the row boundaries move along (`LabelManager.ShiftRowBoundaries`), so no label changes its row and nothing is renumbered. `LabelManager.LabelsLocked` (toggle in the main window, session state only) sets `MarkerVM.IsLocked` on all number labels: a locked marker has no drag handlers, so a drag on it reaches the `ZoomBorder` and pans. While locked, the `ZoomBorder` right-click handler (add / delete a label) returns early as well; the toggle shows an open or a closed padlock.
- **Name-list hover highlight:** `Person.IsSelected` drives a thick magenta stroke on the corresponding label (`Marker.xaml`'s `RowPreviewEdgeConverter`/`SelectedStrokeThicknessConverter`, sized as a fraction of `Diameter` so it scales with label size). Set by `Infrastructure/PersonHoverHighlight.cs`, an attached behavior (`is:PersonHoverHighlight.Enable`) on the Namensliste `DataGrid` (`NamesView.xaml`) that hit-tests under the cursor on every `PreviewMouseMove` and diffs against the previously-hovered `Person` — deliberately not per-row `MouseEnter`/`MouseLeave`, which can desync (leaving a stale highlight) when the mouse moves fast across recycled row containers.
- **JPG export renderer (GDI+):** `ExtensionMethods` draws the final bitmap; each label circle is rendered into a small supersampled tile and scaled down into place for smooth edges (deliberately NOT a supersampled copy of the whole image, which would need 9x the photo's pixel count).
- **PDF export renderer (QuestPDF):** `Model/PdfReportRenderer` lays out the printable report (title/description/image/names table); `FileManager.WritePdf(...)` orchestrates it and embeds the editable payload as a non-visible PDF attachment (`PdfPayloadStore`). The numbered image is embedded as **PNG** (not JPEG): JPEG embedding causes QuestPDF to write `/ColorTransform 0` alongside an `ICCBased` colorspace, which confuses Acrobat DC's tile cache and makes the image vanish at 100% zoom on scroll.
- Save operations use retry/cancel prompting when a target file is locked by another application, allowing the user to close the conflicting program and try again.
- Names-table row geometry is computed once via `NameTableLayoutEngine` and projected to `TextLabel` row bounds (`X/Y/W/H`) so preview and JPG share the same wrap-aware layout foundation.
- To minimize drift between renderers, column-width and padding rules are centralized in `NamesTableLayout`; preview and JPG read the row bounds and the number-column width from the `TextLabel` (`NumberColumnWidth`, set by `Analyzer.PlacePersonNames`), and PDF uses the ratio-based width resolver.
- The number column of preview/JPG follows the names font: the ratio-based width (22 % of the table column, 60–140 px) is widened to fit the widest number measured in the names font plus cell padding, and limited to half the table column. The PDF keeps the ratio-based width because its font size is fixed.
- Names-table measurement/rendering paths use pixel-based GDI font units to avoid WPF/GDI point-vs-pixel mismatch.
- **Running-text names list** (`NamesLayoutMode.Flow`, since 2.7; `Table` is the layout described above): `Analyzer.PlacePersonNamesFlow` turns the persons into unbreakable runs (a row text; a number with the first word of its name; each further word), measures them with GDI+ and hands them to `NameFlowLayoutEngine`, which breaks lines and applies the alignment (`NamesFlowAlignment`: left, centred, justified — the last line of a paragraph is never justified). The result is a list of positioned `NameFlowRenderItem`s in `NameManager.FlowItems`; the preview (`ItemsControl` in `PictureDisplay.xaml`) and the JPG export (`DrawNameFlow`) both draw those items at those positions, so line breaks are identical by construction. The table's `TextLabel` rows are hidden meanwhile. Measuring and JPG drawing must share the settings in `NameFlowStyle` (typographic `StringFormat`, unhinted anti-aliasing); WPF measures text slightly differently, so only the preview's right edge can be a pixel or two off in justified text.
- Running-text options are per image (`NameManager.LayoutMode`/`FlowAlignment`/`NumberTextTemplate`/`FlowRowsAsParagraphs`, persisted as optional `NamesLayout`/`NamesFlowAlignment`/`NamesNumberTemplate`/`NamesFlowRowParagraphs` on `AutoNumMetaData_V1`; null in older files → table) and seeded from the matching `DefaultNames…` settings. Row texts appear inline by default, or each row starts a new line. The PDF report always shows the table.
- Numbers without a name: `NameManager.ShowUnnamedNumbers` (optional `NamesShowUnnamed` in the metadata, null → shown; default `DefaultNamesShowUnnamed`). Off filters those persons out in `Analyzer.PlacePersonNames`/`PlacePersonNamesFlow` and in `PdfReportRenderer`; both placement methods first hide every `Person.Name` row and switch on only the placed ones, and the JPG table draws only visible rows. On, the running text writes `NameFlowStyle.UnnamedPlaceholder` in place of the name. Off, an optional closing line names the left-out numbers ("Nicht identifiziert: 1, 7, 9"): `NameManager.UnnamedSummaryText` (`NamesUnnamedSummaryText` in the metadata, default `DefaultNamesUnnamedSummaryText`, empty = no line); The running text gets a paragraph of its own ("text 1, 7, 9", `Analyzer.UnnamedSummary`); the table and the PDF get a closing block instead: the text as a heading (in the table a divider item with row -1) followed by one empty row per left-out number.
- Title and description alignment: `TextElementManagerBase.Alignment` (`TextBlockAlignment` Left/Center/Right; default title centred, description left), set in the block's format dialog, persisted as optional `TitleAlignment`/`ImageInfoAlignment` on `AutoNumMetaData_V1` (null in older files → the defaults) and seeded from `DefaultTitleAlignment`/`DefaultImageInfoAlignment`. Both blocks have 8 px horizontal padding, in the preview and in the JPG alike. The PDF report has its own layout and ignores the alignment.

## Accepted Design Quirks

Reviewed and deliberately kept:

- **Static shared styles** (`MarkerLabel.Style`, `TextLabel.Style`): all labels/name cells share one mutable static style object with weak-event notification. Fine for a strictly single-document app; would have to become per-document state if AutoNum ever opens multiple images at once.
- **Hand-rolled marker management in `PictureDisplay`**: markers are created in code-behind with programmatic bindings instead of an `ItemsControl` + `DataTemplate`s. A declarative rewrite would shrink the code but is the riskiest refactor in the codebase; postponed until there's a functional reason to touch it.
- **Model code uses ViewModel types** (`Person`, `MarkerLabel`, `TextLabel`, `RowBoundary` in `Analyzer`, `ExtensionMethods` and the metadata classes). Cheapest improvement if it ever gets in the way: move `RowBoundary` and the data parts of the label types into `Model`.
- **`ZoomBorder`** keeps the generic naming of the well-known pan/zoom snippet it is based on ("child" etc.); it is self-contained view plumbing.

## External Dependencies
- **OpenCvSharp4** (Apache-2.0, with the `runtime.win.slim` native package) — replaced Emgu.CV after 2.5.1, whose GPLv3 licence cannot be combined with QuestPDF's; face detection via `FaceDetectorYN` (YuNet ONNX model, `Classifiers/face_detection_yunet_2023mar.onnx`); fixed score/NMS thresholds, not user-configurable. Because YuNet only finds faces up to a few hundred pixels wide, `FaceDetector.Detect` adds passes on copies shrunk by 3 each time; a coarse pass only contributes faces that are large at its own scale and not already found, so close-up portraits work while ordinary group photos keep the result of the first pass. Also used for the area-averaging resize in `BitmapExtensions.ReduceIfOversized`
- **MahApps.Metro** — WPF shell + dialogs
- **CommunityToolkit.Mvvm** — messenger only
- **QuestPDF** — PDF rendering and standards-compliant PDF attachment embedding
- **DocumentFormat.OpenXml** — writes the Word name template
- **PdfPig** — extraction of embedded PDF payload attachments on import
- **System.Drawing.Common** — referenced explicitly to pin the GDI+ wrapper version the app was tested with
- License texts live in `licenses/` (overview: `THIRD_PARTY_LICENCES.md`) and are copied to the build output, so ZIP and installer both ship them. Update them together with the packages.

## Conventions
- C# 12 / .NET 8
- MVVM, no business logic in code-behind
- `is null` / `is not null`, `nameof(...)`, PascalCase public API
- Ongoing release notes in `docs/release/NEXT_RELEASE.md`

## AI Interface (experimental)

- `AutoNumberCli/` builds `autonum.exe`: a command-line tool and, as `autonum mcp`, an MCP server (stdin/stdout) for AI assistants. It has its own version number (0.9), is not part of the installer and is attached to the GitHub release as `AutoNumber-MCP-<version>.mcpb`; `AutoNumberCli.Tests` holds its tests (`dotnet test AutoNumberCli.Tests`). Reading: `list` (numbered images of a folder with titles and persons) and `show` (a picture with numbers marked by a ring). See `AutoNumberCli/README.md`.
- It references the app project and reads saved files through the app's own readers (`AppSegmentIO`, `PdfPayloadStore`, `GetLegacyMetadata`), which is why `AutoNumber.csproj` lists `autonum` under `InternalsVisibleTo`. It uses no view models and no WPF window.
- No index or database: every call reads the files again.
- `PhotoId` (in `AutoNumMetaData_V1`, optional) is a hidden GUID that identifies the photo: `ImageVM.UpdateMetadataBeforeSave` creates it at the first save, reopened files bring it along, so every saved version of one photo (JPG, PDF, copies) carries the same value. It is what lets the tool say that two files are the same picture. The user-typed `ImageId` is unrelated. Files written before 2.7 have none and get one at their next save.
- Further tools: `find_person` (name search, `NameSearch`), `list_picture_folders` and picture folders passed as `autonum mcp <folder> ...` (`PictureFolders`: relative folder names, nothing outside is read), three prompts (`McpPrompts`). `AutoNumberCli/build-mcpb.ps1` packs the server with `mcpb/manifest.json` into a Claude Desktop extension.
- Listings read the metadata directly (fast, no rendering). The `x`/`y` they report are photo coordinates; files before V5 store the label's top-left corner, which `NumberedImage` converts as `ImageVM.InitFromMetadata` does.
- Headless use of the app's core: `HeadlessEditor` runs the same route as `BatchProcessor`: a `MainVM` with `SilentDialogService` on an STA thread with its own dispatcher, `FileManager.LoadAsync(..., mayAsk: false)`, then either `ToNumberedBitmap` (tool `show_numbered_image`: the picture as the app draws it, with a ring added) or a change followed by `FileManager.WriteJpgOrPdf` (tools `set_names` for the persons' names, `set_person_details` for the six detail fields of `Person` plus optionally the name, and `set_title_description` for `TitleManager.Title` / `ImageInfoManager.ImageInfo`; all go through `HeadlessEditor.write`, off unless the server is started with `--write`; the state before each change is copied to the subfolder `AutoNumber-Sicherung`, and `restore_backup` puts such a copy back). The tool does no layout of its own; a file the app cannot open without asking cannot be shown either.
- The core needs no window: the height of the title/description band, formerly taken from the laid-out panel in `PictureDisplay.xaml`, is calculated by `TopTextLayout` (same WPF text engine and box model as that panel; keep its constants in step with the XAML) and used by the JPG export and the metadata through `ImageVM.TitleBandPixelHeight`. `ImageVM.TitleRegionHeight`, still set by the view, is only the preview's own measurement. Checked against the `TitleHeight` stored in files saved through the window: identical.
