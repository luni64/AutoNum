using System.Text.RegularExpressions;
using AutoNumber.Infrastructure;
using AutoNumber.Model;
using CommunityToolkit.Mvvm.Messaging;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Data;
using System.Collections.Generic;

namespace AutoNumber.ViewModels
{
    public class NameManager : BaseViewModel
    {
        public ICollectionView PersonsView { get; }

        bool _isEnabled = false;
        public bool IsEnabled
        {
            get => _isEnabled;
            set
            {
                SetProperty(ref _isEnabled, value);
                ShowNames();
            }
        }

        /// <summary>
        /// Defers ShowNames() until the outermost scope disposes, so a handler that sets several
        /// layout-relevant properties as one logical operation (e.g. restoring saved metadata)
        /// recomputes once instead of once per property. Reentrant.
        /// </summary>
        private IDisposable BeginUpdate() => new UpdateScope(this);

        private int _updateDepth;
        private bool _showNamesPending;

        private sealed class UpdateScope : IDisposable
        {
            private readonly NameManager _owner;
            private bool _disposed;

            public UpdateScope(NameManager owner)
            {
                _owner = owner;
                _owner._updateDepth++;
            }

            public void Dispose()
            {
                if (_disposed)
                {
                    return;
                }
                _disposed = true;

                if (--_owner._updateDepth == 0 && _owner._showNamesPending)
                {
                    _owner._showNamesPending = false;
                    _owner.ShowNames();
                }
            }
        }

        public void ShowNames()
        {
            if (_updateDepth > 0)
            {
                _showNamesPending = true;
                return;
            }

            if (_imageVM.Persons.Count == 0)
            {
                _imageVM.NamesRegion = NamesRegion.None;
                RowDividers = [];
                FlowItems = [];
                return;
            }

            if (IsEnabled)
            {
                var imageIdOffset = _imageIdManager.ShowImageIdLine ? _imageIdManager.LineHeight : 0;
                var beside = Placement == NamesPlacement.Right;

                // Below: full photo width, under the photo and the image-ID line.
                // Beside: a column to the right, top-aligned with the photo, at least as tall as photo + ID line.
                var startX = beside ? _imageVM.ImageWidth : 0;
                var startY = beside ? 0 : _imageVM.ImageHeight + imageIdOffset;
                var width = beside ? Math.Max(1, Math.Round(_imageVM.ImageWidth * SideWidthScale)) : _imageVM.ImageWidth;

                double contentHeight;
                if (LayoutMode == NamesLayoutMode.Flow)
                {
                    var flow = Analyzer.PlacePersonNamesFlow(
                        PersonsView,
                        startX,
                        width,
                        startY,
                        GroupOf,
                        ShowRowDividers && HasGroups,
                        FlowRowsAsParagraphs && HasGroups,
                        FormatRowDividerText,
                        FormatNumberText,
                        FlowAlignment,
                        ShowUnnamedNumbers,
                        UnnamedSummaryLabel,
                        DetailLevel);

                    contentHeight = flow.TotalHeight;
                    RowDividers = [];
                    FlowItems = flow.Items;
                }
                else
                {
                    var placement = Analyzer.PlacePersonNames(
                        PersonsView,
                        startX,
                        width,
                        startY,
                        NameTableColumnCount,
                        GroupOf,
                        ShowRowDividers,
                        FormatRowDividerText,
                        ShowUnnamedNumbers,
                        UnnamedSummaryLabel,
                        DetailLevel);

                    contentHeight = placement.TotalHeight;
                    RowDividers = placement.Dividers;
                    FlowItems = [];
                }

                var height = beside
                    ? Math.Max(contentHeight, _imageVM.ImageHeight + imageIdOffset)
                    : contentHeight;
                _imageVM.NamesRegion = new NamesRegion(startX, startY, width, height, beside);
            }
            else
            {
                foreach (Person person in PersonsView)
                {
                    person.Name.Visible = false;
                }

                _imageVM.NamesRegion = NamesRegion.None;
                RowDividers = [];
                FlowItems = [];
            }
        }

        private Color _fontColor = Color.Black;
        public Color FontColor
        {
            get => _fontColor;
            set
            {
                SetProperty(ref _fontColor, value);
                TextLabel.Style.FontColor = value;
            }
        }

        private Color _backgroundColor = Color.White;
        public Color BackgroundColor
        {
            get => _backgroundColor;
            set => SetProperty(ref _backgroundColor, value);
        }

        /// <summary>
        /// Font scale factor (0.25–4.0). Model property that drives actual font size.
        /// This is what the UI should bind to, with slider-position conversion happening in XAML.
        /// </summary>
        double _fontScale = 1.0;
        public double FontScale
        {
            get => _fontScale;
            set
            {
                var clamped = Math.Clamp(value, 0.25, 4.0);
                if (_fontScale != clamped)
                {
                    _fontScale = clamped;
                    ApplyScale();
                    ShowNames();
                    OnPropertyChanged();
                }
            }
        }

        public int NameTableColumnCount
        {
            get => _nameTableColumnCount;
            set
            {
                var clamped = Math.Clamp(value, 1, 4);
                if (_nameTableColumnCount != clamped)
                {
                    _nameTableColumnCount = clamped;
                    ShowNames();
                    OnPropertyChanged();
                }
            }
        }

        /// <summary>Table or running text. Per image, seeded from the settings default.</summary>
        public NamesLayoutMode LayoutMode
        {
            get => _layoutMode;
            set
            {
                if (_layoutMode != value)
                {
                    _layoutMode = value;
                    ShowNames();
                    OnPropertyChanged();
                }
            }
        }

        /// <summary>Alignment of the lines of the running text.</summary>
        public NamesFlowAlignment FlowAlignment
        {
            get => _flowAlignment;
            set
            {
                if (_flowAlignment != value)
                {
                    _flowAlignment = value;
                    ShowNames();
                    OnPropertyChanged();
                }
            }
        }

        /// <summary>
        /// Running text: how a person's number is written in front of the name. The last "n"
        /// stands for the number, as in <see cref="RowDividerTextTemplate"/> ("(n)" gives "(1)").
        /// </summary>
        public string NumberTextTemplate
        {
            get => _numberTextTemplate;
            set
            {
                // Kept as typed, like the row text
                var text = value ?? string.Empty;
                if (!string.Equals(_numberTextTemplate, text, StringComparison.Ordinal))
                {
                    _numberTextTemplate = text;
                    ShowNames();
                    OnPropertyChanged();
                }
            }
        }

        /// <summary>Running text: each row starts on a new line instead of running on in the text.</summary>
        public bool FlowRowsAsParagraphs
        {
            get => _flowRowsAsParagraphs;
            set
            {
                if (_flowRowsAsParagraphs != value)
                {
                    _flowRowsAsParagraphs = value;
                    ShowNames();
                    OnPropertyChanged();
                }
            }
        }

        /// <summary>
        /// Whether numbers without a name appear in the list: as an empty table row, or in the
        /// running text with a short line to write on. Off leaves them out.
        /// </summary>
        public bool ShowUnnamedNumbers
        {
            get => _showUnnamedNumbers;
            set
            {
                if (_showUnnamedNumbers != value)
                {
                    _showUnnamedNumbers = value;
                    ShowNames();
                    OnPropertyChanged();
                }
            }
        }

        /// <summary>
        /// Text of a closing line that lists the numbers left out because they have no name
        /// ("Nicht identifiziert: 1, 7, 9"), for photos sent out to ask for names. Kept as typed;
        /// empty = no such line. Only has an effect while <see cref="ShowUnnamedNumbers"/> is off.
        /// </summary>
        public string UnnamedSummaryText
        {
            get => _unnamedSummaryText;
            set
            {
                var text = value ?? string.Empty;
                if (!string.Equals(_unnamedSummaryText, text, StringComparison.Ordinal))
                {
                    _unnamedSummaryText = text;
                    ShowNames();
                    OnPropertyChanged();
                }
            }
        }

        /// <summary>How much of the persons' details the names list shows (preview, JPG and PDF).</summary>
        public PersonDetailLevel DetailLevel
        {
            get => _detailLevel;
            set
            {
                if (_detailLevel != value)
                {
                    _detailLevel = value;
                    ShowNames();
                    OnPropertyChanged();
                }
            }
        }

        public const PersonDetailLevel StandardDetailLevel = PersonDetailLevel.LifeDates;

        private PersonDetailLevel _detailLevel = StandardDetailLevel;

        /// <summary>The summary line's text if the line is in use, otherwise null.</summary>
        public string? UnnamedSummaryLabel =>
            !ShowUnnamedNumbers && !string.IsNullOrWhiteSpace(UnnamedSummaryText) ? UnnamedSummaryText.ReplaceLineEndings(" ").Trim() : null;

        /// <summary>Where the names table sits relative to the photo. Per image, seeded from the settings default.</summary>
        public NamesPlacement Placement
        {
            get => _placement;
            set
            {
                if (_placement != value)
                {
                    _placement = value;
                    ShowNames();
                    OnPropertyChanged();
                }
            }
        }

        /// <summary>Width of a table beside the photo as a fraction of the photo width (see <see cref="NamesSideWidth"/>).</summary>
        public double SideWidthScale
        {
            get => _sideWidthScale;
            set
            {
                var clamped = NamesSideWidth.Clamp(value);
                if (_sideWidthScale != clamped)
                {
                    _sideWidthScale = clamped;
                    ShowNames();
                    OnPropertyChanged();
                }
            }
        }

        public FontFamily FontFamily
        {
            get => _fontFamily;
            set
            {
                if (_fontFamily == value)
                {
                    return;
                }

                SetProperty(ref _fontFamily, value);
                TextLabel.Style.FontFamily = value;
            }
        }

        public bool ShowRowDividers
        {
            get => _showRowDividers;
            set
            {
                if (_showRowDividers != value)
                {
                    SetProperty(ref _showRowDividers, value);
                    ShowNames();
                }
            }
        }

        public string RowDividerTextTemplate
        {
            get => _rowDividerTextTemplate;
            set
            {
                // Kept as typed: the text box writes every keystroke here and shows what it reads back
                var text = value ?? string.Empty;
                if (!string.Equals(_rowDividerTextTemplate, text, StringComparison.Ordinal))
                {
                    SetProperty(ref _rowDividerTextTemplate, text);
                    ShowNames();
                }
            }
        }

        /// <summary>
        /// Manual numbering divides the list after these numbers instead of by row, as entered by
        /// the user ("7, 16"). Per image; anything between the numbers counts as a separator.
        /// </summary>
        public string DividerNumbersText
        {
            get => _dividerNumbersText;
            set
            {
                if (_dividerNumbersText == value) return;

                _dividerNumbersText = value ?? string.Empty;
                DividerNumbers = Regex.Matches(_dividerNumbersText, "[0-9]+")
                    .Select(match => int.TryParse(match.Value, out var number) ? number : 0)
                    .Where(number => number > 0)
                    .Distinct()
                    .Order()
                    .ToList();
                OnPropertyChanged();
                ShowNames();
            }
        }

        public IReadOnlyList<int> DividerNumbers { get; private set; } = [];

        /// <summary>Whether the list is divided into groups at all; without, it is a single list.</summary>
        public bool HasGroups => _labelManager.IsNumberedByRow
            || (UsesDividerNumbers && DividerNumbers.Count > 0);

        public bool UsesDividerNumbers => _labelManager.NumberingMode == NumberingMode.Manual;

        /// <summary>The person's group in the names list and the exports, 0 for none.</summary>
        public int GroupOf(Person person) =>
            !HasGroups ? 0
            : _labelManager.IsNumberedByRow ? person.Row
            : 1 + DividerNumbers.Count(number => number < person.Label.Number);

        public IReadOnlyList<NameListDividerRenderItem> RowDividers
        {
            get => _rowDividers;
            private set => SetProperty(ref _rowDividers, value);
        }

        /// <summary>The positioned pieces of the running text; empty while the table is shown.</summary>
        public IReadOnlyList<NameFlowRenderItem> FlowItems
        {
            get => _flowItems;
            private set => SetProperty(ref _flowItems, value);
        }

        public void Refresh()
        {
            if (PersonsView is IEditableCollectionView ecv)
            {
                if (!ecv.IsEditingItem && !ecv.IsAddingNew)
                {
                    PersonsView.Refresh();
                }
            }
        }

        /// <summary>
        /// Refresh() can itself trigger a ShowNames() (via PersonsView's Reset notification), so
        /// calling Refresh() followed by ShowNames() separately recomputes twice. Batches them into one.
        /// </summary>
        public void RefreshAndShowNames()
        {
            using var _ = BeginUpdate();
            Refresh();
            ShowNames();
        }

        public NameManager(ImageVM imageVM, LabelManager labelManager, ImageIdManager imageIdManager)
        {
            _imageVM = imageVM;
            _labelManager = labelManager;
            _imageIdManager = imageIdManager;

            PersonsView = CollectionViewSource.GetDefaultView(imageVM.Persons);
            PersonsView.SortDescriptions.Add(new SortDescription("Label.Number", ListSortDirection.Ascending));
            PersonsView.CollectionChanged += PersonsView_CollectionChanged;

            FontScale = 1.0; // Initialize to default scale

            WeakReferenceMessenger.Default.Register<LabelsChangedMessage>(this, (r, msg) =>
            {
                using var _ = BeginUpdate();
                Refresh();
                ApplyScale();
                ShowNames();
            });

            WeakReferenceMessenger.Default.Register<MetadataLoadedMessage>(this, (r, msg) =>
            {
                using var _ = BeginUpdate();
                try
                {
                    var md = msg.Metadata;

                    BackgroundColor = Color.FromArgb(md.NamesFont.Background);
                    FontColor = Color.FromArgb(md.NamesFont.Foreground);
                    FontFamily = FontFamilyResolver.Resolve(md.NamesFont.Family, FontFamily);

                    var scale = md is AutoNumMetaData_V3 v3
                        ? v3.NameScale
                        : ResolveLegacyScale(md.NamesFont.Size, md.LabelsFont.Size);

                    FontScale = scale;
                    NameTableColumnCount = Math.Clamp(md.NamesColumnCount ?? 1, 1, 4);
                    Placement = md.NamesPlacement ?? NamesPlacement.Below;
                    SideWidthScale = md.NamesSideWidthScale ?? NamesSideWidth.Default;
                    ShowRowDividers = md.NamesRowDividersEnabled ?? true;
                    RowDividerTextTemplate = string.IsNullOrWhiteSpace(md.NamesRowDividerTemplate)
                        ? DefaultRowDividerTextTemplate
                        : md.NamesRowDividerTemplate;
                    DividerNumbersText = md.NamesDividerNumbers ?? string.Empty;
                    LayoutMode = md.NamesLayout ?? NamesLayoutMode.Table;
                    FlowAlignment = md.NamesFlowAlignment ?? NamesFlowAlignment.Left;
                    NumberTextTemplate = md.NamesNumberTemplate ?? AppSettings.StandardNumberTemplate;
                    FlowRowsAsParagraphs = md.NamesFlowRowParagraphs ?? false;
                    ShowUnnamedNumbers = md.NamesShowUnnamed ?? true;
                    UnnamedSummaryText = md.NamesUnnamedSummaryText ?? string.Empty;
                    DetailLevel = md.NamesDetailLevel ?? StandardDetailLevel;
                    IsEnabled = _imageVM.Persons.Count > 0 && (md.NamesEnabled ?? true);
                    ShowNames();
                }
                catch (Exception ex)
                {
                    AppLog.Error("Restore: NameManager could not apply the metadata", ex);
                    throw;
                }
            });

            _imageIdManager.PropertyChanged += ImageIdManager_PropertyChanged;
        }

        private void PersonsView_CollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
        {
            switch (e.Action)  // attach handlers for property changes
            {
                case NotifyCollectionChangedAction.Add:
                    foreach (Person person in e.NewItems!)
                    {
                        person.PropertyChanged += Person_PropertyChanged;
                    }
                    break;
                case NotifyCollectionChangedAction.Remove:
                    foreach (Person person in e.OldItems!)
                    {
                        person.PropertyChanged -= Person_PropertyChanged;
                    }
                    break;
                case NotifyCollectionChangedAction.Reset:
                    // Reset carries no OldItems/NewItems (e.g. Clear(), or BulkObservableCollection.AddRange),
                    // so re-sync subscriptions against whatever is currently in the collection.
                    foreach (Person person in _imageVM.Persons)
                    {
                        person.PropertyChanged -= Person_PropertyChanged;
                        person.PropertyChanged += Person_PropertyChanged;
                    }
                    break;

            }
            ShowNames();
        }

        private void Person_PropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            // Only re-sort/re-layout the names table for properties that actually affect it:
            // row membership and FullName (raised for number and name-text changes). Purely
            // visual per-marker state — IsSelected (raised on every hover move) and the
            // RowPreview* pair (set on ALL persons on every boundary-drag delta) — used to
            // trigger a full relayout each time, making hover and row dragging O(n²).
            // Empty/null PropertyName is the batched "assume everything changed" convention.
            if (string.IsNullOrEmpty(e.PropertyName)
                || e.PropertyName is nameof(Person.Row) or nameof(Person.FullName))
            {
                Refresh();
                ShowNames();
            }
            else if (e.PropertyName is nameof(Person.DetailsSummary) && DetailLevel != PersonDetailLevel.NameOnly)
            {
                // Details do not change the order of the list, only what a row shows
                ShowNames();
            }
        }

        private void ImageIdManager_PropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            // Empty/null PropertyName is the "several properties changed at once, assume everything
            // did" convention raised by SuspendNotifications() after a batched update.
            if (string.IsNullOrEmpty(e.PropertyName)
                || e.PropertyName is nameof(ImageIdManager.LineHeight)
                or nameof(ImageIdManager.ShowImageIdLine)
                or nameof(ImageIdManager.IsEnabled)
                or nameof(ImageIdManager.ImageId))
            {
                ShowNames();
            }
        }

        private void ApplyScale()
        {
            var baseTextFontSize = _labelManager.BaseTextFontSize;
            if (baseTextFontSize <= 0)
            {
                return;
            }

            TextLabel.Style.FontSize = SizingModel.ResolveSize(baseTextFontSize, FontScale);
        }

        private static double ResolveLegacyScale(double actualNameFontSize, double legacyLabelFontSize)
        {
            return SizingModel.SafeScale(actualNameFontSize, legacyLabelFontSize);
        }

        public string FormatRowDividerText(int row)
        {
            var template = string.IsNullOrWhiteSpace(RowDividerTextTemplate)
                ? DefaultRowDividerTextTemplate
                : RowDividerTextTemplate.Trim();

            return ApplyNumberToken(template, ResolveDisplayRowNumber(row)) ?? template;
        }

        /// <summary>A person's number as written in the running text, e.g. "(7)". Without an "n" in the template the number follows it.</summary>
        public string FormatNumberText(int number)
        {
            var template = NumberTextTemplate.Trim();
            return ApplyNumberToken(template, number) ?? template + number;
        }

        /// <summary>Replaces "{n}", or else the last "n", by <paramref name="number"/>; null if the template has neither.</summary>
        private static string? ApplyNumberToken(string template, int number)
        {
            if (template.Contains("{n}", StringComparison.OrdinalIgnoreCase))
            {
                return template.Replace("{n}", number.ToString(), StringComparison.OrdinalIgnoreCase);
            }

            var tokenIndex = template.LastIndexOf('n');
            return tokenIndex >= 0
                ? template[..tokenIndex] + number + template[(tokenIndex + 1)..]
                : null;
        }

        /// <summary>
        /// Row number printed in a divider. With bottom-up numbering the front (bottom) row holds
        /// number 1, so labelling it "Reihe 3" would contradict the list — the stored index is
        /// mirrored for display only. Person.Row and the row-edit mode keep counting from the top,
        /// so the underlying data and the boundary editor are untouched.
        /// </summary>
        private int ResolveDisplayRowNumber(int row)
        {
            if (!_labelManager.IsNumberedByRow || !_labelManager.NumberBottomUp || row <= 0)
            {
                return row;
            }

            var maxRow = _imageVM.Persons
                .Where(person => person.Row > 0)
                .Select(person => person.Row)
                .DefaultIfEmpty(0)
                .Max();

            return maxRow > 0 ? maxRow - row + 1 : row;
        }

        private const string DefaultRowDividerTextTemplate = AppSettings.StandardRowDividerTemplate;

        private readonly ImageVM _imageVM;
        private readonly LabelManager _labelManager;
        private readonly ImageIdManager _imageIdManager;
        private FontFamily _fontFamily = new("Calibri");
        private int _nameTableColumnCount = 1;
        private NamesPlacement _placement = NamesPlacement.Below;
        private double _sideWidthScale = NamesSideWidth.Default;
        private bool _showRowDividers = true;
        private string _dividerNumbersText = string.Empty;
        private string _rowDividerTextTemplate = DefaultRowDividerTextTemplate;
        private IReadOnlyList<NameListDividerRenderItem> _rowDividers = [];
        private IReadOnlyList<NameFlowRenderItem> _flowItems = [];
        private NamesLayoutMode _layoutMode = NamesLayoutMode.Table;
        private NamesFlowAlignment _flowAlignment = NamesFlowAlignment.Left;
        private string _numberTextTemplate = AppSettings.StandardNumberTemplate;
        private bool _flowRowsAsParagraphs;
        private bool _showUnnamedNumbers = true;
        private string _unnamedSummaryText = string.Empty;
    }
}

