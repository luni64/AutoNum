using System.Windows.Input;
using AutoNumber.Infrastructure;
using AutoNumber.Model;
using CommunityToolkit.Mvvm.Messaging;
using MahApps.Metro.Controls.Dialogs;
using System.Drawing;
using System.Threading.Tasks;

namespace AutoNumber.ViewModels
{
    public class LabelManager : BaseViewModel
    {
        #region Commands ---------------------------------------------------------

        public void Numerate()
        {
            if (_imageVM.Persons.Count == 0) return;

            var nr = 1;
            foreach (var person in SortPersons(NumberingMode))
            {
                person.Label.Number = nr;
                nr++;
            }

            RefreshAfterNumberChange();
        }

        /// <summary>
        /// The persons in the order <paramref name="mode"/> numbers them. Manual numbering has no
        /// order of its own: freshly detected faces start out by row.
        /// </summary>
        private List<Person> SortPersons(NumberingMode mode)
        {
            // Rows are walked top-down or bottom-up depending on NumberBottomUp; within a row
            // numbering always runs left to right. The sentinel flips with the direction so
            // labels without a row (Row <= 0) stay last in both cases.
            var orderedByRow = mode == NumberingMode.LeftToRight
                ? _imageVM.Persons.OrderBy(_ => 0)
                : NumberBottomUp
                ? _imageVM.Persons.OrderByDescending(person => person.Row <= 0 ? int.MinValue : person.Row)
                : _imageVM.Persons.OrderBy(person => person.Row <= 0 ? int.MaxValue : person.Row);

            return orderedByRow
                .ThenBy(person => person.Label.X)
                .ToList();
        }

        /// <summary>
        /// Whether switching to another mode would lose something that can't be recreated by
        /// switching back: numbers matching neither automatic order, or dividers set by hand.
        /// </summary>
        private bool HasManualChanges()
        {
            if (NumberingMode != NumberingMode.Manual || _imageVM.Persons.Count == 0) return false;

            bool Matches(NumberingMode mode) => SortPersons(mode).Select((person, i) => person.Label.Number == i + 1).All(same => same);
            if (!Matches(NumberingMode.ByRow) && !Matches(NumberingMode.LeftToRight)) return true;

            var dividers = _mainVM?.NameManager.DividerNumbers ?? [];
            return dividers.Count > 0 && !dividers.SequenceEqual(GetRowEnds());
        }

        /// <summary>
        /// Whether deleting all labels would lose manual work: changed numbers, or labels that were
        /// all set by hand because the automatic face detection is off.
        /// </summary>
        private bool HasManualLabels() =>
            HasManualChanges()
            || (NumberingMode == NumberingMode.Manual && _imageVM.Persons.Count > 0 && _mainVM?.SettingsManager.FaceDetectionEnabled == false);

        /// <summary>The last number of each row except the final one, when numbered by row.</summary>
        private List<int> GetRowEnds()
        {
            var persons = SortPersons(NumberingMode.ByRow);
            return Enumerable.Range(1, Math.Max(0, persons.Count - 1))
                .Where(i => persons[i - 1].Row != persons[i].Row)
                .ToList();
        }

        /// <summary>Manual numbering divides the names list by number: start with the rows as they are.</summary>
        private void SetDividerNumbers(IEnumerable<int> numbers)
        {
            if (_mainVM is not null)
            {
                _mainVM.NameManager.DividerNumbersText = string.Join(", ", numbers);
            }
        }

        /// <summary>
        /// Call after labels or rows changed: re-sorts the numbers, except with manual numbering,
        /// where the existing ones stay as they are.
        /// </summary>
        public void UpdateNumbering()
        {
            if (NumberingMode == NumberingMode.Manual)
            {
                RefreshAfterNumberChange();
            }
            else
            {
                Numerate();
            }
        }

        private void RefreshAfterNumberChange()
        {
            RecalculateBaseLabelFontSize();
            ApplyScale();

            try
            {
                WeakReferenceMessenger.Default.Send(new LabelsChangedMessage());
            }
            catch (Exception ex) { AppLog.Error("Numerate: LabelsChanged refresh failed", ex); }
        }

        RelayCommand? _deleteAllLabelsCommand;
        public RelayCommand DeleteAllLabelsCommand => _deleteAllLabelsCommand ??= new RelayCommand(DeleteAllLabelsAsync);
        public async void DeleteAllLabelsAsync(object? _ = null)
        {
            if (_imageVM.Persons.Count == 0) return;

            if (!await ConfirmDeleteAllAsync())
            {
                return;
            }

            // Clear all persons (labels and names) and reset row state to one row
            _imageVM.Persons.Clear();
            _imageVM.ResetRowState();
            SetDividerNumbers([]);

            try
            {
                WeakReferenceMessenger.Default.Send(new LabelsChangedMessage());
            }
            catch (Exception ex) { AppLog.Error("DeleteAllLabels: LabelsChanged refresh failed", ex); }
        }

        RelayCommand? _redetectFacesCommand;
        public RelayCommand RedetectFacesCommand => _redetectFacesCommand ??= new RelayCommand(RedetectFacesAsync, _ => CanRedetectFaces);

        /// <summary>
        /// With manual numbering, redetecting would replace the numbers it is meant to protect. It
        /// stays available while there are none, e.g. if the photo was opened without face detection.
        /// </summary>
        private bool CanRedetectFaces => NumberingMode != NumberingMode.Manual || _imageVM.Persons.Count == 0;

        public async void RedetectFacesAsync(object? _ = null)
        {
            if (_imageVM.Bitmap is null) return;

            // Check if there are any names in the list
            bool hasNames = _imageVM.Persons.Any(p => !string.IsNullOrEmpty(p.Name.Text) || p.HasDetails);

            if (hasNames && _dialogCoordinator != null && _mainVM != null)
            {
                var settings = new MahApps.Metro.Controls.Dialogs.MetroDialogSettings
                {
                    AffirmativeButtonText = "Neu erkennen",
                    NegativeButtonText = "Abbrechen",
                    DefaultButtonFocus = MahApps.Metro.Controls.Dialogs.MessageDialogResult.Negative
                };

                var result = await _dialogCoordinator.ShowMessageAsync(
                    _mainVM,
                    "Gesichter neu erkennen?",
                    "Es wurden Namen eingetragen. Wenn Sie Gesichter neu erkennen, werden alle bisherigen Labels und Namen gelöscht. Fortfahren?",
                    MahApps.Metro.Controls.Dialogs.MessageDialogStyle.AffirmativeAndNegative,
                    settings);

                if (result != MahApps.Metro.Controls.Dialogs.MessageDialogResult.Affirmative)
                    return;
            }

            // Clear all persons
            _imageVM.Persons.Clear();

            // Re-run face detection
            var faces = FaceDetector.Detect(_imageVM.Bitmap);
            AppLog.Info($"Redetect: {faces.Count} face(s) detected");

            // Set labels with newly detected faces (scale is preserved as it's not modified by SetLabels)
            SetLabels(faces);

            try
            {
                WeakReferenceMessenger.Default.Send(new LabelsChangedMessage());
            }
            catch (Exception ex) { AppLog.Error("RedetectFaces: LabelsChanged refresh failed", ex); }
        }

        RelayCommand? _rotateImageCommand;
        public RelayCommand RotateImageCommand => _rotateImageCommand ??= new RelayCommand(RotateImageAsync);
        public async void RotateImageAsync(object? _ = null)
        {
            if (_imageVM.Bitmap is null)
            {
                return;
            }

            if (!await ConfirmDeleteAllAsync())
            {
                return;
            }

            _imageVM.Persons.Clear();

            var rotatedBitmap = (Bitmap)_imageVM.Bitmap.Clone();
            rotatedBitmap.RotateFlip(RotateFlipType.Rotate90FlipNone);
            _imageVM.Bitmap = rotatedBitmap;
            _imageVM.Init();

            // Like opening a photo, rotating only detects faces if the automatic detection is on
            var detectFaces = _mainVM?.SettingsManager.FaceDetectionEnabled ?? true;
            var faces = detectFaces ? FaceDetector.Detect(_imageVM.Bitmap) : [];
            AppLog.Info($"Rotate: image rotated 90°, {(detectFaces ? $"{faces.Count} face(s) detected" : "face detection disabled")}");
            SetLabels(faces);

            try
            {
                WeakReferenceMessenger.Default.Send(new LabelsChangedMessage());
            }
            catch (Exception ex)
            {
                AppLog.Error("RotateImage: LabelsChanged refresh failed", ex);
            }
        }

        /// <summary>
        /// Adds a manually placed person with its label centered at the given image position
        /// (right-click on an empty spot). The row is resolved from the active row session or
        /// the stored boundaries. The label gets the lowest free number, which only lasts with
        /// manual numbering (see <see cref="UpdateNumbering"/>).
        /// </summary>
        public void AddPersonAt(PointF center)
        {
            var usedNumbers = _imageVM.Persons.Select(p => p.Label.Number).ToHashSet();
            var nextNumber = 1;
            while (usedNumbers.Contains(nextNumber))
            {
                nextNumber++;
            }

            var person = new Person(nextNumber, "", center);
            person.Row = _mainVM?.RowDefinitionManager.ResolveRow(person) ?? 1;

            if (_imageVM.RowDefinitionSession is not null)
            {
                person.RowPreviewActive = true;
                person.RowPreviewColor = RowDefinitionSession.GetPreviewColor(person.Row);
            }

            _imageVM.Persons.Add(person);
            UpdateNumbering();
        }

        /// <summary>
        /// Removes a single person (right-click on its label). With manual numbering its number
        /// stays free, otherwise the remaining labels are renumbered.
        /// </summary>
        public void RemovePerson(Person person)
        {
            _imageVM.Persons.Remove(person);
            UpdateNumbering();
        }

        /// <summary>
        /// Moves the row boundaries along with the labels while Ctrl+drag moves all of them, so
        /// every label stays in its row and nothing is renumbered. A slanted boundary keeps its
        /// slope: moving it sideways changes its height at the image edges accordingly.
        /// </summary>
        public void ShiftRowBoundaries(double deltaX, double deltaY)
        {
            // Row mode edits the session's boundaries; they are written back when it is left
            var boundaries = _imageVM.RowDefinitionSession?.Boundaries
                ?? (IEnumerable<RowBoundary>?)_imageVM.CurrentMetadata?.RowBoundaries;
            if (boundaries is null)
            {
                return;
            }

            var width = _imageVM.ImageWidth;
            foreach (var boundary in boundaries)
            {
                var slope = width > 0 ? (boundary.RightY - boundary.LeftY) / width : 0;
                var shift = deltaY - slope * deltaX;
                boundary.LeftY += shift;
                boundary.RightY += shift;
            }
        }

        /// <summary>
        /// Call when labels have been dragged. A label always belongs to the row it sits in, whether
        /// or not row mode shows the boundaries. Checks all labels, since Ctrl+drag moves them all
        /// (the boundaries move with them, see <see cref="ShiftRowBoundaries"/>).
        /// </summary>
        public void FinishMove()
        {
            if (_mainVM is not null)
            {
                foreach (var person in _imageVM.Persons)
                {
                    person.Row = _mainVM.RowDefinitionManager.ResolveRow(person);
                }
            }

            UpdateNumbering();
        }

        /// <summary>Asks before all labels are deleted, if names or numbers set by hand would be lost.</summary>
        private async Task<bool> ConfirmDeleteAllAsync()
        {
            var hasNames = _imageVM.Persons.Any(p => !string.IsNullOrEmpty(p.Name.Text) || p.HasDetails);
            if ((!hasNames && !HasManualLabels()) || _dialogCoordinator is null || _mainVM is null)
            {
                return true;
            }

            var settings = new MetroDialogSettings
            {
                AffirmativeButtonText = "Löschen",
                NegativeButtonText = "Abbrechen",
                DefaultButtonFocus = MessageDialogResult.Negative
            };

            var result = await _dialogCoordinator.ShowMessageAsync(
                _mainVM,
                "Labels löschen?",
                hasNames
                    ? "Es wurden Namen eingetragen. Wenn Sie alle Labels löschen, werden auch die zugehörigen Namen gelöscht. Fortfahren?"
                    : "Sie haben Nummern von Hand gesetzt. Dabei werden alle Nummern gelöscht, das lässt sich nicht rückgängig machen. Fortfahren?",
                MessageDialogStyle.AffirmativeAndNegative,
                settings);

            return result == MessageDialogResult.Affirmative;
        }

        #endregion
        #region Properties --------------------------------------------------

        /// <summary>
        /// Label scale factor (0.25–4.0). Model property that drives label diameter and font size.
        /// </summary>
        public double LabelScale
        {
            get => _labelScale;
            set
            {
                var clamped = Math.Clamp(value, 0.25, 4.0);
                SetProperty(ref _labelScale, clamped);
                ApplyScale();
            }
        }
        public Color FontColor
        {
            get => _fontColor;
            set
            {
                SetProperty(ref _fontColor, value);
                MarkerLabel.Style.FontColor = _fontColor;
            }
        }
        public Color BackgroundColor
        {
            get => _backgroundColor;
            set
            {
                SetProperty(ref _backgroundColor, value);
                MarkerLabel.Style.BackgroundColor = value;
            }
        }
        public Color EdgeColor
        {
            get => _edgeColor;
            set
            {
                SetProperty(ref _edgeColor, value);
                MarkerLabel.Style.EdgeColor = value;
            }
        }

        /// <summary>
        /// Locks the label positions: a drag that starts on a label then pans the picture instead
        /// of moving the label, and right-click neither adds nor removes one (ZoomBorder). Session
        /// state of the main window's toggle, neither stored in the image nor in the settings.
        /// </summary>
        public bool LabelsLocked
        {
            get => _labelsLocked;
            set
            {
                if (_labelsLocked == value) return;

                SetProperty(ref _labelsLocked, value);
                ApplyLabelLock();
            }
        }

        private void ApplyLabelLock()
        {
            foreach (var person in _imageVM.Persons)
            {
                person.Label.IsLocked = _labelsLocked;
            }
        }

        /// <summary>
        /// Anchor used the next time this image's faces are (re)detected. Scoped to the current
        /// image/session only — never persisted in metadata (once a label exists its coordinates are
        /// indistinguishable from a manually placed one) and never written back to the app-wide
        /// default on its own. Seeded from <see cref="SettingsManager.FaceLabelAnchor"/> whenever a
        /// new image is opened; only <see cref="SettingsManager.ApplyCurrentImageFormattingDefaults"/>
        /// ("Auf das aktuelle Bild anwenden") or the format dialog's "Als Standard übernehmen" button
        /// cross that boundary explicitly.
        /// </summary>
        public FaceLabelAnchor FaceLabelAnchor
        {
            get => _faceLabelAnchor;
            set => SetProperty(ref _faceLabelAnchor, value);
        }

        /// <summary>
        /// Numbering direction across rows: <c>false</c> (default) numbers the top row first,
        /// <c>true</c> starts at the bottom row. Within a row numbering always runs left to right.
        /// Scoped to the current image, persisted per image in the metadata and seeded from
        /// <see cref="SettingsManager.NumberBottomUp"/> whenever an image is opened.
        /// Setting it renumbers immediately; the load paths use <see cref="SeedNumberBottomUp"/>
        /// instead, since there the numbers come from the file and must not be recomputed.
        /// </summary>
        public bool NumberBottomUp
        {
            get => _numberBottomUp;
            set
            {
                if (_numberBottomUp == value) return;

                _numberBottomUp = value;
                OnPropertyChanged();
                UpdateNumbering();
            }
        }

        /// <summary>
        /// How this image is numbered. Same scope as <see cref="NumberBottomUp"/>: persisted per
        /// image, seeded from <see cref="SettingsManager.NumberingMode"/>. Changing it renumbers
        /// immediately; leaving manual numbering asks first if manual changes would be lost
        /// (<see cref="HasManualChanges"/>).
        /// </summary>
        public NumberingMode NumberingMode
        {
            get => _numberingMode;
            set
            {
                if (_numberingMode == value) return;

                if (HasManualChanges())
                {
                    ConfirmLeavingManualNumbering(value);
                    return;
                }

                ChangeNumberingMode(value);
            }
        }

        /// <summary>Whether the rows determine the order of the numbers. Row mode is only available then.</summary>
        public bool IsNumberedByRow => NumberingMode == NumberingMode.ByRow;

        private async void ConfirmLeavingManualNumbering(NumberingMode mode)
        {
            if (_dialogCoordinator is not null && _mainVM is not null)
            {
                var settings = new MetroDialogSettings
                {
                    AffirmativeButtonText = "Neu nummerieren",
                    NegativeButtonText = "Abbrechen",
                    DefaultButtonFocus = MessageDialogResult.Negative
                };

                var result = await _dialogCoordinator.ShowMessageAsync(
                    _mainVM,
                    "Manuelle Nummerierung verwerfen?",
                    "Sie haben Nummern oder Trennungen von Hand festgelegt. Beim Wechsel werden alle Nummern neu sortiert, das lässt sich nicht rückgängig machen. Die Namen bleiben den Personen zugeordnet.",
                    MessageDialogStyle.AffirmativeAndNegative,
                    settings);

                if (result != MessageDialogResult.Affirmative)
                {
                    OnPropertyChanged(nameof(NumberingMode)); // puts the selection back
                    return;
                }
            }

            ChangeNumberingMode(mode);
        }

        private void ChangeNumberingMode(NumberingMode mode)
        {
            if (mode != NumberingMode.ByRow && _mainVM is not null)
            {
                _mainVM.RowDefinitionManager.IsRowDefinitionMode = false;
            }

            if (mode == NumberingMode.Manual)
            {
                SetDividerNumbers(IsNumberedByRow ? GetRowEnds() : []);
            }

            SeedNumberingMode(mode);
            UpdateNumbering();
        }

        /// <summary>Sets <see cref="NumberingMode"/> without renumbering, see <see cref="SeedNumberBottomUp"/>.</summary>
        public void SeedNumberingMode(NumberingMode mode)
        {
            if (_numberingMode == mode) return;

            _numberingMode = mode;
            OnPropertyChanged(nameof(NumberingMode));
            OnPropertyChanged(nameof(IsNumberedByRow));
            CommandManager.InvalidateRequerySuggested(); // RedetectFacesCommand
        }

        /// <summary>
        /// Sets <see cref="NumberBottomUp"/> without triggering a renumber — used on the open paths,
        /// where the labels either don't exist yet or carry the numbers restored from metadata.
        /// </summary>
        public void SeedNumberBottomUp(bool value)
        {
            if (_numberBottomUp == value) return;

            _numberBottomUp = value;
            OnPropertyChanged(nameof(NumberBottomUp));
        }

        #endregion
        public void SetLabels(List<Rectangle> faces)
        {
            BaseLabelDiameter = SizingModel.ComputeBaseLabelDiameter(faces, _imageVM.Bitmap?.Width ?? 0, _imageVM.Bitmap?.Height ?? 0);

            var newPersons = faces.Select(face => new Person(0, "", ResolveAnchorPosition(face, FaceLabelAnchor))).ToList();
            _imageVM.Persons.AddRange(newPersons);

            // Always, even if the numbering ignores them: the mode can be changed later
            AssignDetectedRows(faces, newPersons);
            SetDividerNumbers(NumberingMode == NumberingMode.Manual ? GetRowEnds() : []);

            RecalculateBaseLabelFontSize();
            RecalculateBaseTextFontSize();
            Numerate();
        }

        /// <summary>
        /// How far, relative to face width/height, an anchor point sits beyond the detected face
        /// rectangle's tight edge — e.g. BottomCenter lands this fraction below the detected chin
        /// rather than exactly on it. Equivalent to inflating the face rect by this fraction on
        /// each side before placing the anchor at its exact 0..1 fraction point; Center (0.5, 0.5)
        /// is unaffected either way.
        /// </summary>
        private const double AnchorOutwardMargin = 0.2;

        /// <summary>
        /// Resolves the label's initial center point within a detected face rectangle for the
        /// given anchor, pushed outward by <see cref="AnchorOutwardMargin"/> so labels don't sit
        /// exactly on the tight detection box (e.g. right on the chin or eyebrows).
        /// </summary>
        private static PointF ResolveAnchorPosition(Rectangle face, FaceLabelAnchor anchor)
        {
            var (fracX, fracY) = anchor.ToFraction();
            var marginedFracX = fracX * (1 + 2 * AnchorOutwardMargin) - AnchorOutwardMargin;
            var marginedFracY = fracY * (1 + 2 * AnchorOutwardMargin) - AnchorOutwardMargin;

            return new PointF(
                (float)(face.X + marginedFracX * face.Width),
                (float)(face.Y + marginedFracY * face.Height));
        }

        /// <summary>
        /// Clusters the freshly created labels into rows (RowClusterer) and stores the resulting
        /// slanted boundaries in the current metadata. Clustering runs on the label anchor points
        /// (not the raw faces) so the boundaries provably separate what the rest of the app tests
        /// against them; the face rectangles only contribute their heights as the size scale for
        /// the clustering tolerances.
        /// </summary>
        public void AssignDetectedRows(IReadOnlyList<Rectangle> faces, IReadOnlyList<Person> persons)
        {
            if (persons.Count == 0)
            {
                return;
            }

            var points = new List<RowClusterer.FacePoint>(persons.Count);
            for (var i = 0; i < persons.Count; i++)
            {
                var anchor = persons[i].GetRowAnchorPoint();
                var faceHeight = i < faces.Count ? faces[i].Height : 0;
                points.Add(new RowClusterer.FacePoint(anchor.X, anchor.Y, faceHeight));
            }

            var result = RowClusterer.AssignRows(points, _imageVM.Bitmap?.Width ?? 0, _imageVM.Bitmap?.Height ?? 0);

            for (var i = 0; i < persons.Count; i++)
            {
                persons[i].Row = result.Rows[i];
            }

            if (_imageVM.CurrentMetadata is not null)
            {
                _imageVM.CurrentMetadata.RowBoundaries = result.Boundaries;
                _imageVM.CurrentMetadata.RowCount = result.RowCount;
            }
        }

        public LabelManager(ImageVM imageVM)
        {
            _imageVM = imageVM;

            // New labels start unlocked (Person constructor); bring them in line with the toggle
            _imageVM.Persons.CollectionChanged += (_, _) =>
            {
                if (_labelsLocked)
                {
                    ApplyLabelLock();
                }
            };

            BackgroundColor = Color.White;
            FontColor = Color.Black;
            EdgeColor = Color.Black;

            WeakReferenceMessenger.Default.Register<NewImageOpenedMessage>(this, (r, msg) =>
            {
                MarkerLabel.Style.BackgroundColor = BackgroundColor;
                MarkerLabel.Style.EdgeColor = EdgeColor;
                MarkerLabel.Style.FontColor = FontColor;

                // A newly opened image always starts from the current app-wide default,
                // never from whatever anchor was left over from editing a previous image.
                FaceLabelAnchor = _mainVM?.SettingsManager.FaceLabelAnchor ?? FaceLabelAnchor.BottomCenter;

                // Seeded before SetLabels, whose Numerate() call must already see them.
                SeedNumberingMode(_mainVM?.SettingsManager.NumberingMode ?? NumberingMode.ByRow);
                SeedNumberBottomUp(_mainVM?.SettingsManager.NumberBottomUp ?? false);
                SetLabels(msg.Faces);
            });

            WeakReferenceMessenger.Default.Register<LabelsChangedMessage>(this, (r, msg) =>
            {
                ApplyScale();
            });

            WeakReferenceMessenger.Default.Register<MetadataLoadedMessage>(this, (r, msg) =>
            {
                try
                {
                    var md = msg.Metadata;

                    // Same reasoning as the fresh-image path: start this session from the current
                    // app-wide default rather than carrying over a previous image's anchor choice.
                    FaceLabelAnchor = _mainVM?.SettingsManager.FaceLabelAnchor ?? FaceLabelAnchor.BottomCenter;

                    // Unlike the anchor, the numbering direction *is* per-image state: the stored
                    // numbers were produced with it, so restore it (legacy files without the field
                    // fall back to the top-down behaviour they were saved with).
                    SeedNumberBottomUp(md.NumberBottomUp ?? false);
                    SeedNumberingMode(md.NumberingMode ?? NumberingMode.ByRow);

                    BackgroundColor = Color.FromArgb(md.LabelsFont.Background);
                    FontColor = Color.FromArgb(md.LabelsFont.Foreground);
                    MarkerLabel.Style.FontFamily = FontFamilyResolver.Resolve(md.LabelsFont.Family, MarkerLabel.Style.FontFamily);

                    var v3 = md as AutoNumMetaData_V3;

                    if (v3 is not null && double.IsFinite(v3.BaseLabelDiameter) && v3.BaseLabelDiameter > 0)
                    {
                        BaseLabelDiameter = v3.BaseLabelDiameter;
                        BaseLabelFontSize = double.IsFinite(v3.BaseLabelFontSize) && v3.BaseLabelFontSize > 0
                            ? v3.BaseLabelFontSize
                            : md.LabelsFont.Size;
                        LabelScale = v3.LabelScale;
                    }
                    else
                    {
                        BaseLabelDiameter = double.IsFinite(md.LabelsSize) && md.LabelsSize > 0
                            ? md.LabelsSize
                            : Math.Max(1, md.LabelsFont.Size * 0.95);
                        BaseLabelFontSize = double.IsFinite(md.LabelsFont.Size) && md.LabelsFont.Size > 0
                            ? SizingModel.LegacyStoredFontSizeToVisibleSize(md.LabelsFont.Size)
                            : SizingModel.ComputeFittedLabelFontSize(BaseLabelDiameter, _imageVM.Persons);
                        LabelScale = 1.0;
                    }

                    if (v3 is not null && double.IsFinite(v3.BaseTextFontSize) && v3.BaseTextFontSize > 0)
                    {
                        BaseTextFontSize = v3.BaseTextFontSize;
                    }
                    else
                    {
                        // Saved before the texts got a base of their own (BaseTextFontSize, 2.3).
                        // The scales of names, title, description and image ID in such a file are
                        // relative to the label font: V3 stores them against BaseLabelFontSize
                        // (see the AutoNumMetaData_V3 constructor), for V1/V2 they are derived as
                        // stored text font size / stored label font size. Taking that same label
                        // font size as the base gives back the font sizes the file was saved
                        // with. A base recomputed from the image size made these texts up to
                        // several times too large.
                        var scaleBase = v3 is not null && double.IsFinite(v3.BaseLabelFontSize) && v3.BaseLabelFontSize > 0
                            ? v3.BaseLabelFontSize
                            : md.LabelsFont.Size;
                        if (double.IsFinite(scaleBase) && scaleBase > 0)
                        {
                            BaseTextFontSize = scaleBase;
                        }
                        else
                        {
                            RecalculateBaseTextFontSize();
                        }
                    }

                    WeakReferenceMessenger.Default.Send(new LabelsChangedMessage());
                }
                catch (Exception ex)
                {
                    AppLog.Error("Restore: LabelManager could not apply the metadata", ex);
                    throw;
                }
            });
        }

        public double BaseLabelDiameter { get; private set; } = 50;
        public double BaseLabelFontSize { get; private set; } = 12;

        /// <summary>
        /// 100% baseline for Namensliste/Title/Description/Image-ID (not the label numbers
        /// themselves, see BaseLabelFontSize). See SizingModel.ComputeBaseTextFontSize.
        /// </summary>
        public double BaseTextFontSize { get; private set; } = 12;

        private void RecalculateBaseLabelFontSize()
        {
            BaseLabelFontSize = SizingModel.ComputeFittedLabelFontSize(BaseLabelDiameter, _imageVM.Persons);
        }

        private void RecalculateBaseTextFontSize()
        {
            BaseTextFontSize = SizingModel.ComputeBaseTextFontSize(_imageVM.Bitmap?.Width ?? 0, _imageVM.Bitmap?.Height ?? 0);
        }

        private void ApplyScale()
        {
            if (BaseLabelDiameter <= 0)
            {
                return;
            }

            var actualDiameter = SizingModel.ResolveSize(BaseLabelDiameter, LabelScale);
            var actualFontSize = SizingModel.ResolveSize(BaseLabelFontSize, LabelScale);

            MarkerLabel.Style.Diameter = (float)actualDiameter;
            MarkerLabel.Style.FontSize = actualFontSize;
            _imageVM.LabelDiameter = actualDiameter;
        }

        private readonly ImageVM _imageVM;
        private Color _edgeColor, _fontColor, _backgroundColor;
        private double _labelScale = 1.0; // Default scale
        private FaceLabelAnchor _faceLabelAnchor = FaceLabelAnchor.BottomCenter;
        private bool _numberBottomUp;
        private bool _labelsLocked;
        private NumberingMode _numberingMode = NumberingMode.ByRow;

        // Set by MainVM after creation
        internal IDialogCoordinator? _dialogCoordinator { get; set; }
        internal MainVM? _mainVM { get; set; }
    }
}
