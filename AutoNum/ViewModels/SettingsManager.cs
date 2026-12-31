using AutoNumber.Infrastructure;
using AutoNumber.Model;
using System.Drawing;

namespace AutoNumber.ViewModels;

/// <summary>
/// App-wide defaults, persisted to %AppData%/AutoNum/settings.json.
///
/// Persistence is intent-driven, never automatic: property setters only mutate in-memory
/// state, and <see cref="Save"/> is called explicitly — by the settings dialog's OK button
/// and by the format dialogs' "Als Standard übernehmen". The settings dialog edits the live
/// instance (so its "Anwenden" buttons see the edited values) inside a
/// <see cref="BeginEdit"/>/<see cref="CommitEdit"/>/<see cref="CancelEdit"/> transaction;
/// Cancel restores the snapshot taken at BeginEdit.
/// </summary>
public class SettingsManager : BaseViewModel
{
    private readonly AppSettings _settings;

    /// <summary>Per-element formatting defaults (see <see cref="ElementDefaults"/>).</summary>
    public ElementDefaults Labels { get; } = new();
    public ElementDefaults Title { get; } = new();
    public ElementDefaults ImageInfo { get; } = new();
    public ElementDefaults ImageId { get; } = new();
    public ElementDefaults Names { get; } = new();

    public SettingsManager()
    {
        _settings = AppSettingsStore.Load();

        Labels.Scale = _settings.DefaultLabelDiameterScale;
        Labels.FontColor = Color.FromArgb(_settings.DefaultLabelFontForeground);
        Labels.BackgroundColor = Color.FromArgb(_settings.DefaultLabelBackgroundColor);
        Labels.EdgeColor = Color.FromArgb(_settings.DefaultLabelEdgeColor);

        Title.Scale = _settings.DefaultTitleFontScale;
        Title.FontColor = Color.FromArgb(_settings.DefaultTitleFontForeground);
        Title.BackgroundColor = Color.FromArgb(_settings.DefaultTitleFontBackground);
        Title.Enabled = _settings.DefaultTitleEnabled;
        Title.Alignment = _settings.DefaultTitleAlignment;

        ImageInfo.Scale = _settings.DefaultImageInfoFontScale;
        ImageInfo.FontColor = Color.FromArgb(_settings.DefaultImageInfoFontForeground);
        ImageInfo.BackgroundColor = Color.FromArgb(_settings.DefaultImageInfoFontBackground);
        ImageInfo.Enabled = _settings.DefaultImageInfoEnabled;
        ImageInfo.Alignment = _settings.DefaultImageInfoAlignment;

        ImageId.Scale = _settings.DefaultImageIdFontScale;
        ImageId.FontColor = Color.FromArgb(_settings.DefaultImageIdFontForeground);
        ImageId.BackgroundColor = Color.FromArgb(_settings.DefaultImageIdFontBackground);
        ImageId.Enabled = _settings.DefaultImageIdEnabled;

        Names.Scale = _settings.DefaultNamesFontScale;
        Names.FontColor = Color.FromArgb(_settings.DefaultNamesFontForeground);
        Names.BackgroundColor = Color.FromArgb(_settings.DefaultNamesFontBackground);
        Names.Enabled = _settings.DefaultNamesEnabled;

        _faceDetectionEnabled = _settings.FaceDetectionEnabled;
        _numberingMode = _settings.DefaultNumberingMode;
        _faceLabelAnchor = _settings.DefaultFaceLabelAnchor;
        _numberBottomUp = _settings.DefaultNumberBottomUp;
        _saveFileSuffix = _settings.SaveFileSuffix ?? "_num";
        _useCustomOutputFolder = _settings.UseCustomOutputFolder;
        _outputFolder = _settings.OutputFolder ?? string.Empty;
        _exportCsvMetadata = _settings.ExportCsvMetadata;
        _exportJsonMetadata = _settings.ExportJsonMetadata;
        _defaultSaveFormat = _settings.DefaultSaveFormat;
        _loggingEnabled = _settings.LoggingEnabled;
        _logFilePath = _settings.LogFilePath ?? string.Empty;
        _namesPlacement = _settings.DefaultNamesPlacement;
        _namesSideWidthScale = NamesSideWidth.Clamp(_settings.DefaultNamesSideWidthScale);
        _namesColumnCount = Math.Clamp(_settings.DefaultNamesColumnCount, 1, 4);
        _namesRowDividersEnabled = _settings.DefaultNamesRowDividersEnabled;
        _namesRowDividerTemplate = _settings.DefaultNamesRowDividerTemplate ?? string.Empty;
        _namesLayout = _settings.DefaultNamesLayout;
        _namesFlowAlignment = _settings.DefaultNamesFlowAlignment;
        _namesNumberTemplate = _settings.DefaultNamesNumberTemplate ?? AppSettings.StandardNumberTemplate;
        _namesFlowRowParagraphs = _settings.DefaultNamesFlowRowParagraphs;
        _namesShowUnnamed = _settings.DefaultNamesShowUnnamed;
        _namesUnnamedSummaryText = _settings.DefaultNamesUnnamedSummaryText ?? string.Empty;
        _namesDetailLevel = _settings.DefaultNamesDetailLevel;
        _maxImageMegapixels = AppSettings.ClampMaxImageMegapixels(_settings.MaxImageMegapixels);

        // The log file can only be opened once the settings are known — this is that moment.
        LoggingError = AppLog.Configure(_loggingEnabled, _logFilePath);
    }

    #region Scalar settings ------------------------------------------------

    /// <summary>Whether faces are detected automatically when a photo is opened or rotated.</summary>
    public bool FaceDetectionEnabled
    {
        get => _faceDetectionEnabled;
        set => SetProperty(ref _faceDetectionEnabled, value);
    }

    /// <summary>
    /// Default numbering mode for newly opened images. Seeds <see cref="LabelManager.NumberingMode"/>;
    /// per-image values restored from metadata are never overridden by it.
    /// </summary>
    public NumberingMode NumberingMode
    {
        get => _numberingMode;
        set => SetProperty(ref _numberingMode, value);
    }

    /// <summary>
    /// Where a freshly detected face's label is centered, relative to the detected
    /// face rectangle. Applies only to new detections, never moves existing labels.
    /// </summary>
    public FaceLabelAnchor FaceLabelAnchor
    {
        get => _faceLabelAnchor;
        set => SetProperty(ref _faceLabelAnchor, value);
    }

    /// <summary>
    /// Default numbering direction for newly opened images: <c>false</c> numbers the top row
    /// first, <c>true</c> the bottom row. Seeds <see cref="LabelManager.NumberBottomUp"/>;
    /// per-image values restored from metadata are never overridden by it.
    /// </summary>
    public bool NumberBottomUp
    {
        get => _numberBottomUp;
        set => SetProperty(ref _numberBottomUp, value);
    }

    public string SaveFileSuffix
    {
        get => _saveFileSuffix;
        set => SetProperty(ref _saveFileSuffix, value ?? string.Empty);
    }

    public bool UseCustomOutputFolder
    {
        get => _useCustomOutputFolder;
        set => SetProperty(ref _useCustomOutputFolder, value);
    }

    public string OutputFolder
    {
        get => _outputFolder;
        set => SetProperty(ref _outputFolder, value ?? string.Empty);
    }

    public bool ExportCsvMetadata
    {
        get => _exportCsvMetadata;
        set => SetProperty(ref _exportCsvMetadata, value);
    }

    public bool ExportJsonMetadata
    {
        get => _exportJsonMetadata;
        set => SetProperty(ref _exportJsonMetadata, value);
    }

    /// <summary>
    /// Which format is preselected in the "Speichern unter..." dialog. The actual
    /// format used when saving is always decided by the extension the user picks.
    /// </summary>
    public SaveFormat DefaultSaveFormat
    {
        get => _defaultSaveFormat;
        set => SetProperty(ref _defaultSaveFormat, value);
    }

    /// <summary>
    /// Default placement of the names table for newly opened images (below or beside the photo).
    /// Seeds <see cref="NameManager.Placement"/>; per-image values restored from metadata win.
    /// </summary>
    public NamesPlacement NamesPlacement
    {
        get => _namesPlacement;
        set => SetProperty(ref _namesPlacement, value);
    }

    /// <summary>Default width of a names table beside the photo, as a fraction of the photo width.</summary>
    public double NamesSideWidthScale
    {
        get => _namesSideWidthScale;
        set => SetProperty(ref _namesSideWidthScale, NamesSideWidth.Clamp(value));
    }

    /// <summary>Default number of names-table columns (1-4) for newly opened images.</summary>
    public int NamesColumnCount
    {
        get => _namesColumnCount;
        set => SetProperty(ref _namesColumnCount, Math.Clamp(value, 1, 4));
    }

    /// <summary>Whether newly opened images show a divider line before each row of the names table.</summary>
    public bool NamesRowDividersEnabled
    {
        get => _namesRowDividersEnabled;
        set => SetProperty(ref _namesRowDividersEnabled, value);
    }

    /// <summary>Default divider text; see <see cref="NameManager.RowDividerTextTemplate"/>.</summary>
    public string NamesRowDividerTemplate
    {
        get => _namesRowDividerTemplate;
        set => SetProperty(ref _namesRowDividerTemplate, value ?? string.Empty);
    }

    /// <summary>Default layout of the names list (table or running text) for newly opened images.</summary>
    public NamesLayoutMode NamesLayout
    {
        get => _namesLayout;
        set => SetProperty(ref _namesLayout, value);
    }

    /// <summary>Default alignment of a running-text names list.</summary>
    public NamesFlowAlignment NamesFlowAlignment
    {
        get => _namesFlowAlignment;
        set => SetProperty(ref _namesFlowAlignment, value);
    }

    /// <summary>Default number text of the running text; see <see cref="NameManager.NumberTextTemplate"/>.</summary>
    public string NamesNumberTemplate
    {
        get => _namesNumberTemplate;
        set => SetProperty(ref _namesNumberTemplate, value ?? string.Empty);
    }

    /// <summary>Whether each row of a running-text names list starts on a new line by default.</summary>
    public bool NamesFlowRowParagraphs
    {
        get => _namesFlowRowParagraphs;
        set => SetProperty(ref _namesFlowRowParagraphs, value);
    }

    /// <summary>Whether numbers without a name appear in the names list by default.</summary>
    public bool NamesShowUnnamed
    {
        get => _namesShowUnnamed;
        set => SetProperty(ref _namesShowUnnamed, value);
    }

    /// <summary>Default summary line for left-out numbers; see <see cref="NameManager.UnnamedSummaryText"/>.</summary>
    public string NamesUnnamedSummaryText
    {
        get => _namesUnnamedSummaryText;
        set => SetProperty(ref _namesUnnamedSummaryText, value ?? string.Empty);
    }

    /// <summary>Default for how much of the persons' details the names list shows.</summary>
    public PersonDetailLevel NamesDetailLevel
    {
        get => _namesDetailLevel;
        set => SetProperty(ref _namesDetailLevel, value);
    }

    /// <summary>
    /// Size limit for freshly opened photos in megapixels; larger ones are reduced to it on
    /// open (see <see cref="AppSettings.MaxImageMegapixels"/>).
    /// </summary>
    public int MaxImageMegapixels
    {
        get => _maxImageMegapixels;
        set => SetProperty(ref _maxImageMegapixels, AppSettings.ClampMaxImageMegapixels(value));
    }

    public long MaxImagePixels => MaxImageMegapixels * 1_000_000L;

    /// <summary>Whether the application log file is written (see <see cref="AppLog"/>).</summary>
    public bool LoggingEnabled
    {
        get => _loggingEnabled;
        set => SetProperty(ref _loggingEnabled, value);
    }

    /// <summary>Custom log file path; empty means <see cref="DefaultLogPath"/>.</summary>
    public string LogFilePath
    {
        get => _logFilePath;
        set => SetProperty(ref _logFilePath, value ?? string.Empty);
    }

    public string DefaultLogPath => AppLog.DefaultLogPath;

    /// <summary>
    /// Set by <see cref="Save"/> (and the constructor): null if the logging settings could be
    /// applied, otherwise a user-facing message saying why the log file could not be opened.
    /// </summary>
    public string? LoggingError { get; private set; }

    /// <summary>
    /// Whether Explorer's "Senden an" menu has an AutoNumber entry. Not part of the settings file:
    /// read from Windows by <see cref="BeginEdit"/>, applied by <see cref="CommitEdit"/>.
    /// </summary>
    public bool SendToEnabled
    {
        get => _sendToEnabled;
        set => SetProperty(ref _sendToEnabled, value);
    }

    /// <summary>Set by <see cref="CommitEdit"/>: why the "Senden an" entry could not be changed, or null.</summary>
    public string? SendToError { get; private set; }

    #endregion

    #region Edit transaction (settings dialog) -----------------------------

    /// <summary>Captures the current state so <see cref="CancelEdit"/> can restore it.</summary>
    public void BeginEdit()
    {
        SendToEnabled = SendToShortcut.Exists;
        _editSnapshot = CaptureSnapshot();
    }

    /// <summary>Keeps the edited values and persists them.</summary>
    public void CommitEdit()
    {
        _editSnapshot = null;
        Save();
        SendToError = SendToShortcut.Apply(SendToEnabled);
    }

    /// <summary>Restores the state captured by <see cref="BeginEdit"/>; nothing is written.</summary>
    public void CancelEdit()
    {
        if (_editSnapshot is not { } snapshot)
        {
            return;
        }

        _editSnapshot = null;
        Labels.Restore(snapshot.Labels);
        Title.Restore(snapshot.Title);
        ImageInfo.Restore(snapshot.ImageInfo);
        ImageId.Restore(snapshot.ImageId);
        Names.Restore(snapshot.Names);
        FaceDetectionEnabled = snapshot.FaceDetectionEnabled;
        NumberingMode = snapshot.NumberingMode;
        FaceLabelAnchor = snapshot.FaceLabelAnchor;
        NumberBottomUp = snapshot.NumberBottomUp;
        SaveFileSuffix = snapshot.SaveFileSuffix;
        UseCustomOutputFolder = snapshot.UseCustomOutputFolder;
        OutputFolder = snapshot.OutputFolder;
        ExportCsvMetadata = snapshot.ExportCsvMetadata;
        ExportJsonMetadata = snapshot.ExportJsonMetadata;
        DefaultSaveFormat = snapshot.DefaultSaveFormat;
        LoggingEnabled = snapshot.LoggingEnabled;
        LogFilePath = snapshot.LogFilePath;
        NamesPlacement = snapshot.NamesPlacement;
        NamesSideWidthScale = snapshot.NamesSideWidthScale;
        NamesColumnCount = snapshot.NamesColumnCount;
        NamesRowDividersEnabled = snapshot.NamesRowDividersEnabled;
        NamesRowDividerTemplate = snapshot.NamesRowDividerTemplate;
        NamesLayout = snapshot.NamesLayout;
        NamesFlowAlignment = snapshot.NamesFlowAlignment;
        NamesNumberTemplate = snapshot.NamesNumberTemplate;
        NamesFlowRowParagraphs = snapshot.NamesFlowRowParagraphs;
        NamesShowUnnamed = snapshot.NamesShowUnnamed;
        NamesUnnamedSummaryText = snapshot.NamesUnnamedSummaryText;
        NamesDetailLevel = snapshot.NamesDetailLevel;
        MaxImageMegapixels = snapshot.MaxImageMegapixels;
    }

    private SettingsSnapshot CaptureSnapshot() => new(
        Labels.Capture(), Title.Capture(), ImageInfo.Capture(), ImageId.Capture(), Names.Capture(),
        FaceDetectionEnabled, NumberingMode, FaceLabelAnchor, NumberBottomUp,
        SaveFileSuffix, UseCustomOutputFolder, OutputFolder,
        ExportCsvMetadata, ExportJsonMetadata, DefaultSaveFormat,
        LoggingEnabled, LogFilePath,
        NamesPlacement, NamesSideWidthScale,
        NamesColumnCount, NamesRowDividersEnabled, NamesRowDividerTemplate,
        NamesLayout, NamesFlowAlignment, NamesNumberTemplate, NamesFlowRowParagraphs, NamesShowUnnamed, NamesUnnamedSummaryText,
        NamesDetailLevel, MaxImageMegapixels);

    private sealed record SettingsSnapshot(
        ElementDefaults.Snapshot Labels,
        ElementDefaults.Snapshot Title,
        ElementDefaults.Snapshot ImageInfo,
        ElementDefaults.Snapshot ImageId,
        ElementDefaults.Snapshot Names,
        bool FaceDetectionEnabled,
        NumberingMode NumberingMode,
        FaceLabelAnchor FaceLabelAnchor,
        bool NumberBottomUp,
        string SaveFileSuffix,
        bool UseCustomOutputFolder,
        string OutputFolder,
        bool ExportCsvMetadata,
        bool ExportJsonMetadata,
        SaveFormat DefaultSaveFormat,
        bool LoggingEnabled,
        string LogFilePath,
        NamesPlacement NamesPlacement,
        double NamesSideWidthScale,
        int NamesColumnCount,
        bool NamesRowDividersEnabled,
        string NamesRowDividerTemplate,
        NamesLayoutMode NamesLayout,
        NamesFlowAlignment NamesFlowAlignment,
        string NamesNumberTemplate,
        bool NamesFlowRowParagraphs,
        bool NamesShowUnnamed,
        string NamesUnnamedSummaryText,
        PersonDetailLevel NamesDetailLevel,
        int MaxImageMegapixels);

    #endregion

    /// <summary>
    /// Persists the current state to settings.json. The flat AppSettings JSON schema is kept
    /// unchanged so existing settings files stay valid.
    /// </summary>
    public void Save()
    {
        _settings.DefaultLabelDiameterScale = Labels.Scale;
        _settings.DefaultLabelFontForeground = Labels.FontColor.ToArgb();
        _settings.DefaultLabelBackgroundColor = Labels.BackgroundColor.ToArgb();
        _settings.DefaultLabelEdgeColor = Labels.EdgeColor.ToArgb();

        _settings.DefaultTitleFontScale = Title.Scale;
        _settings.DefaultTitleFontForeground = Title.FontColor.ToArgb();
        _settings.DefaultTitleFontBackground = Title.BackgroundColor.ToArgb();
        _settings.DefaultTitleEnabled = Title.Enabled;
        _settings.DefaultTitleAlignment = Title.Alignment;

        _settings.DefaultImageInfoFontScale = ImageInfo.Scale;
        _settings.DefaultImageInfoFontForeground = ImageInfo.FontColor.ToArgb();
        _settings.DefaultImageInfoFontBackground = ImageInfo.BackgroundColor.ToArgb();
        _settings.DefaultImageInfoEnabled = ImageInfo.Enabled;
        _settings.DefaultImageInfoAlignment = ImageInfo.Alignment;

        _settings.DefaultImageIdFontScale = ImageId.Scale;
        _settings.DefaultImageIdFontForeground = ImageId.FontColor.ToArgb();
        _settings.DefaultImageIdFontBackground = ImageId.BackgroundColor.ToArgb();
        _settings.DefaultImageIdEnabled = ImageId.Enabled;

        _settings.DefaultNamesFontScale = Names.Scale;
        _settings.DefaultNamesFontForeground = Names.FontColor.ToArgb();
        _settings.DefaultNamesFontBackground = Names.BackgroundColor.ToArgb();
        _settings.DefaultNamesEnabled = Names.Enabled;

        _settings.FaceDetectionEnabled = FaceDetectionEnabled;
        _settings.DefaultNumberingMode = NumberingMode;
        _settings.DefaultFaceLabelAnchor = FaceLabelAnchor;
        _settings.DefaultNumberBottomUp = NumberBottomUp;
        _settings.SaveFileSuffix = SaveFileSuffix;
        _settings.UseCustomOutputFolder = UseCustomOutputFolder;
        _settings.OutputFolder = OutputFolder;
        _settings.ExportCsvMetadata = ExportCsvMetadata;
        _settings.ExportJsonMetadata = ExportJsonMetadata;
        _settings.DefaultSaveFormat = DefaultSaveFormat;
        _settings.LoggingEnabled = LoggingEnabled;
        _settings.LogFilePath = LogFilePath;
        _settings.DefaultNamesPlacement = NamesPlacement;
        _settings.DefaultNamesSideWidthScale = NamesSideWidthScale;
        _settings.DefaultNamesColumnCount = NamesColumnCount;
        _settings.DefaultNamesRowDividersEnabled = NamesRowDividersEnabled;
        _settings.DefaultNamesRowDividerTemplate = NamesRowDividerTemplate;
        _settings.DefaultNamesLayout = NamesLayout;
        _settings.DefaultNamesFlowAlignment = NamesFlowAlignment;
        _settings.DefaultNamesNumberTemplate = NamesNumberTemplate;
        _settings.DefaultNamesFlowRowParagraphs = NamesFlowRowParagraphs;
        _settings.DefaultNamesShowUnnamed = NamesShowUnnamed;
        _settings.DefaultNamesUnnamedSummaryText = NamesUnnamedSummaryText;
        _settings.DefaultNamesDetailLevel = NamesDetailLevel;
        _settings.MaxImageMegapixels = MaxImageMegapixels;

        AppSettingsStore.Save(_settings);
        LoggingError = AppLog.Configure(LoggingEnabled, LogFilePath);
    }

    /// <summary>
    /// Update the full default formatting for one element ("Als Standard übernehmen" in the
    /// formatting dialogs). Callers persist explicitly via <see cref="Save"/>.
    /// </summary>
    public void UpdateDefaultFormatting(string managerType, double scale, Color fontColor, Color backgroundColor, Color? edgeColor = null)
    {
        if (ElementFor(managerType) is not ElementDefaults element)
        {
            return;
        }

        element.Scale = scale;
        element.FontColor = fontColor;
        element.BackgroundColor = backgroundColor;
        if (edgeColor is Color edge)
        {
            element.EdgeColor = edge;
        }
    }

    private ElementDefaults? ElementFor(string managerType) => managerType switch
    {
        nameof(LabelManager) => Labels,
        nameof(TitleManager) => Title,
        nameof(ImageInfoManager) => ImageInfo,
        nameof(ImageIdManager) => ImageId,
        nameof(NameManager) => Names,
        _ => null
    };

    public void ApplyFreshImageDefaults(LabelManager labelManager, NameManager nameManager, TitleManager titleManager, ImageInfoManager imageInfoManager, ImageIdManager imageIdManager)
    {
        ApplyCurrentImageFormattingDefaults(labelManager, nameManager, titleManager, imageInfoManager, imageIdManager);
        ApplyCurrentImageVisibilityDefaults(nameManager, titleManager, imageInfoManager, imageIdManager);

        titleManager.Title = string.Empty;
        imageInfoManager.ImageInfo = string.Empty;
        imageIdManager.ImageId = string.Empty;
    }

    public void ApplyCurrentImageFormattingDefaults(LabelManager labelManager, NameManager nameManager, TitleManager titleManager, ImageInfoManager imageInfoManager, ImageIdManager imageIdManager)
    {
        labelManager.LabelScale = Labels.Scale;
        labelManager.FontColor = Labels.FontColor;
        labelManager.BackgroundColor = Labels.BackgroundColor;
        labelManager.EdgeColor = Labels.EdgeColor;

        nameManager.FontScale = Names.Scale;
        nameManager.FontColor = Names.FontColor;
        nameManager.BackgroundColor = Names.BackgroundColor;
        nameManager.Placement = NamesPlacement;
        nameManager.SideWidthScale = NamesSideWidthScale;
        nameManager.NameTableColumnCount = NamesColumnCount;
        nameManager.ShowRowDividers = NamesRowDividersEnabled;
        nameManager.RowDividerTextTemplate = NamesRowDividerTemplate;
        nameManager.LayoutMode = NamesLayout;
        nameManager.FlowAlignment = NamesFlowAlignment;
        nameManager.NumberTextTemplate = NamesNumberTemplate;
        nameManager.FlowRowsAsParagraphs = NamesFlowRowParagraphs;
        nameManager.ShowUnnamedNumbers = NamesShowUnnamed;
        nameManager.UnnamedSummaryText = NamesUnnamedSummaryText;
        nameManager.DetailLevel = NamesDetailLevel;

        titleManager.FontScale = Title.Scale;
        titleManager.FontColor = Title.FontColor;
        titleManager.BackgroundColor = Title.BackgroundColor;
        titleManager.Alignment = Title.Alignment;

        imageInfoManager.FontScale = ImageInfo.Scale;
        imageInfoManager.FontColor = ImageInfo.FontColor;
        imageInfoManager.BackgroundColor = ImageInfo.BackgroundColor;
        imageInfoManager.Alignment = ImageInfo.Alignment;

        imageIdManager.FontScale = ImageId.Scale;
        imageIdManager.FontColor = ImageId.FontColor;
        imageIdManager.BackgroundColor = ImageId.BackgroundColor;
    }

    public void ApplyCurrentImageVisibilityDefaults(NameManager nameManager, TitleManager titleManager, ImageInfoManager imageInfoManager, ImageIdManager imageIdManager)
    {
        nameManager.IsEnabled = Names.Enabled;
        titleManager.IsEnabled = Title.Enabled;
        imageInfoManager.IsEnabled = ImageInfo.Enabled;
        imageIdManager.IsEnabled = ImageId.Enabled;
    }

    private SettingsSnapshot? _editSnapshot;
    private bool _sendToEnabled;
    private bool _faceDetectionEnabled = true;
    private NumberingMode _numberingMode = NumberingMode.ByRow;
    private FaceLabelAnchor _faceLabelAnchor;
    private bool _numberBottomUp;
    private string _saveFileSuffix = "_num";
    private bool _useCustomOutputFolder;
    private string _outputFolder = string.Empty;
    private bool _exportCsvMetadata;
    private bool _exportJsonMetadata;
    private SaveFormat _defaultSaveFormat;
    private bool _loggingEnabled = true;
    private string _logFilePath = string.Empty;
    private NamesPlacement _namesPlacement = NamesPlacement.Below;
    private double _namesSideWidthScale = NamesSideWidth.Default;
    private int _namesColumnCount = 1;
    private bool _namesRowDividersEnabled = true;
    private string _namesRowDividerTemplate = AppSettings.StandardRowDividerTemplate;
    private NamesLayoutMode _namesLayout = NamesLayoutMode.Table;
    private NamesFlowAlignment _namesFlowAlignment = NamesFlowAlignment.Left;
    private string _namesNumberTemplate = AppSettings.StandardNumberTemplate;
    private bool _namesFlowRowParagraphs;
    private bool _namesShowUnnamed = true;
    private string _namesUnnamedSummaryText = string.Empty;
    private PersonDetailLevel _namesDetailLevel = PersonDetailLevel.LifeDates;
    private int _maxImageMegapixels = AppSettings.DefaultMaxImageMegapixels;
}
