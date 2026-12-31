using AutoNumber.Infrastructure;
using System.Drawing;
using System.IO;
using System.Text.Json;

namespace AutoNumber.Model;

public class AppSettings
{
    public int SchemaVersion { get; set; }
    public bool DefaultNamesEnabled { get; set; } = true;
    public bool DefaultTitleEnabled { get; set; } = true;
    public bool DefaultImageInfoEnabled { get; set; } = true;
    public bool DefaultImageIdEnabled { get; set; } = true;
    public bool FaceDetectionEnabled { get; set; } = true;

    /// <summary>Only read by the migration to schema 13, replaced by <see cref="DefaultNumberingMode"/>.</summary>
    public bool RowDetectionEnabled { get; set; } = true;

    public double DefaultLabelDiameterScale { get; set; } = 0.75;
    public double DefaultNamesFontScale { get; set; } = SizingModel.DefaultScale;
    public double DefaultTitleFontScale { get; set; } = SizingModel.DefaultScale;
    public double DefaultImageInfoFontScale { get; set; } = SizingModel.DefaultScale;
    public double DefaultImageIdFontScale { get; set; } = SizingModel.DefaultScale;

    public int DefaultLabelFontForeground { get; set; } = Color.Black.ToArgb();
    public int DefaultLabelBackgroundColor { get; set; } = Color.White.ToArgb();
    public int DefaultLabelEdgeColor { get; set; } = Color.Black.ToArgb();
    public int DefaultNamesFontForeground { get; set; } = Color.Black.ToArgb();
    public int DefaultNamesFontBackground { get; set; } = Color.White.ToArgb();
    public int DefaultTitleFontForeground { get; set; } = Color.Black.ToArgb();
    public int DefaultTitleFontBackground { get; set; } = Color.White.ToArgb();
    public int DefaultImageInfoFontForeground { get; set; } = Color.Black.ToArgb();
    public int DefaultImageInfoFontBackground { get; set; } = Color.White.ToArgb();
    public int DefaultImageIdFontForeground { get; set; } = Color.Black.ToArgb();
    public int DefaultImageIdFontBackground { get; set; } = Color.White.ToArgb();

    public FaceLabelAnchor DefaultFaceLabelAnchor { get; set; } = FaceLabelAnchor.BottomCenter;
    public NumberingMode DefaultNumberingMode { get; set; } = NumberingMode.ByRow;
    public bool DefaultNumberBottomUp { get; set; } = false;

    public bool ExportCsvMetadata { get; set; } = true;
    public bool ExportJsonMetadata { get; set; } = true;
    public string SaveFileSuffix { get; set; } = "_num";

    public bool UseCustomOutputFolder { get; set; } = false;
    public string OutputFolder { get; set; } = string.Empty;

    public SaveFormat DefaultSaveFormat { get; set; } = SaveFormat.Jpg;

    /// <summary>Whether <see cref="AppLog"/> writes a log file at all.</summary>
    public bool LoggingEnabled { get; set; } = true;

    /// <summary>Custom log file path; empty means <see cref="AppLog.DefaultLogPath"/>.</summary>
    public string LogFilePath { get; set; } = string.Empty;

    /// <summary>Default names-table placement for newly opened images.</summary>
    public NamesPlacement DefaultNamesPlacement { get; set; } = NamesPlacement.Below;

    /// <summary>Default width of a names table beside the photo, as a fraction of the photo width.</summary>
    public double DefaultNamesSideWidthScale { get; set; } = NamesSideWidth.Default;

    /// <summary>Default number of names-table columns (1-4).</summary>
    public int DefaultNamesColumnCount { get; set; } = 1;

    /// <summary>Whether the names table shows a divider line before each row by default.</summary>
    public bool DefaultNamesRowDividersEnabled { get; set; } = true;

    /// <summary>Default text of the divider lines; the last "n" stands for the row number.</summary>
    public string DefaultNamesRowDividerTemplate { get; set; } = StandardRowDividerTemplate;

    public const string StandardRowDividerTemplate = "Reihe n:";

    /// <summary>Default layout of the names list: table or running text.</summary>
    public NamesLayoutMode DefaultNamesLayout { get; set; } = NamesLayoutMode.Table;

    /// <summary>Default alignment of a running-text names list.</summary>
    public NamesFlowAlignment DefaultNamesFlowAlignment { get; set; } = NamesFlowAlignment.Left;

    /// <summary>Default text of a person's number in the running text; the last "n" stands for the number.</summary>
    public string DefaultNamesNumberTemplate { get; set; } = StandardNumberTemplate;

    /// <summary>Whether each row of a running-text names list starts on a new line by default.</summary>
    public bool DefaultNamesFlowRowParagraphs { get; set; }

    /// <summary>Whether numbers without a name appear in the names list by default.</summary>
    public bool DefaultNamesShowUnnamed { get; set; } = true;

    /// <summary>Default text of the line listing the left-out numbers without a name; empty = no such line.</summary>
    public string DefaultNamesUnnamedSummaryText { get; set; } = string.Empty;

    /// <summary>How much of the persons' details the names list shows by default.</summary>
    public PersonDetailLevel DefaultNamesDetailLevel { get; set; } = PersonDetailLevel.LifeDates;

    public const string StandardNumberTemplate = "(n)";

    /// <summary>Default alignment of the title.</summary>
    public TextBlockAlignment DefaultTitleAlignment { get; set; } = TextBlockAlignment.Center;

    /// <summary>Default alignment of the description.</summary>
    public TextBlockAlignment DefaultImageInfoAlignment { get; set; } = TextBlockAlignment.Left;

    /// <summary>
    /// Largest photo the app works with, in megapixels. A bigger one is reduced to this size
    /// when it is opened (<see cref="BitmapExtensions.ReduceIfOversized"/>), and display, face
    /// detection and the saved JPG/PDF all use the reduced copy. Archive scans of several
    /// hundred megapixels otherwise run into memory and library limits (the face detector
    /// crashes natively above ~200 MP, WPF fails with UCEERR_RENDERTHREADFAILURE) without
    /// making the numbered copy any more useful. 24 MP is about A3 at 300 dpi.
    /// </summary>
    public int MaxImageMegapixels { get; set; } = DefaultMaxImageMegapixels;

    public const int DefaultMaxImageMegapixels = 24;
    public const int MinMaxImageMegapixels = 1;
    public const int MaxMaxImageMegapixels = 500;   // GDI+ fails beyond 2 GB of pixel data

    public static int ClampMaxImageMegapixels(int value) => Math.Clamp(value, MinMaxImageMegapixels, MaxMaxImageMegapixels);
}

public static class AppSettingsStore
{
    private static readonly JsonSerializerOptions _jsonOptions = new()
    {
        WriteIndented = true
    };

    public static string SettingsDirectory => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
        "AutoNum");

    public static string SettingsPath => Path.Combine(SettingsDirectory, "settings.json");

    public static AppSettings Load()
    {
        try
        {
            if (!File.Exists(SettingsPath))
            {
                AppLog.Info($"Settings: no '{SettingsPath}' yet, using defaults");
                return CreateDefault();
            }

            var json = File.ReadAllText(SettingsPath);
            var settings = JsonSerializer.Deserialize<AppSettings>(json) ?? CreateDefault();
            var originalSchemaVersion = settings.SchemaVersion;
            Migrate(settings);
            if (settings.SchemaVersion != originalSchemaVersion)
            {
                AppLog.Info($"Settings: migrated schema {originalSchemaVersion} -> {settings.SchemaVersion}");
                Save(settings);
            }
            AppLog.Info($"Settings: loaded '{SettingsPath}'");
            return settings;
        }
        catch (Exception ex)
        {
            AppLog.Warn($"Settings: '{SettingsPath}' could not be loaded, using defaults", ex);
            return CreateDefault();
        }
    }

    public static void Save(AppSettings settings)
    {
        try
        {
            settings.SchemaVersion = 13;
            Directory.CreateDirectory(SettingsDirectory);
            var json = JsonSerializer.Serialize(settings, _jsonOptions);
            File.WriteAllText(SettingsPath, json);
            AppLog.Info("Settings: saved");
        }
        catch (Exception ex)
        {
            AppLog.Error($"Settings: '{SettingsPath}' could not be saved", ex);
        }
    }

    private static AppSettings CreateDefault() => new()
    {
        SchemaVersion = 13,
        FaceDetectionEnabled = true,
        RowDetectionEnabled = true,
        DefaultFaceLabelAnchor = FaceLabelAnchor.BottomCenter,
        DefaultNumberBottomUp = false,
        DefaultSaveFormat = SaveFormat.Jpg
    };

    private static void Migrate(AppSettings settings)
    {
        if (settings.SchemaVersion < 6)
        {
            settings.FaceDetectionEnabled = true;
            settings.RowDetectionEnabled = true;
            settings.SchemaVersion = 6;
        }

        if (settings.SchemaVersion < 7)
        {
            settings.DefaultFaceLabelAnchor = FaceLabelAnchor.BottomCenter;
            settings.SchemaVersion = 7;
        }

        if (settings.SchemaVersion < 8)
        {
            settings.DefaultSaveFormat = SaveFormat.Jpg;
            settings.SchemaVersion = 8;
        }

        if (settings.SchemaVersion < 9)
        {
            // Existing installations keep numbering top-down, as they always did.
            settings.DefaultNumberBottomUp = false;
            settings.SchemaVersion = 9;
        }

        if (settings.SchemaVersion < 10)
        {
            settings.LoggingEnabled = true;
            settings.LogFilePath = string.Empty;
            settings.SchemaVersion = 10;
        }

        if (settings.SchemaVersion < 11)
        {
            settings.DefaultNamesPlacement = NamesPlacement.Below;
            settings.DefaultNamesSideWidthScale = NamesSideWidth.Default;
            settings.SchemaVersion = 11;
        }

        if (settings.SchemaVersion < 12)
        {
            settings.MaxImageMegapixels = AppSettings.DefaultMaxImageMegapixels;
            settings.SchemaVersion = 12;
        }

        if (settings.SchemaVersion < 13)
        {
            // Who had switched face detection off places the numbers by hand
            settings.DefaultNumberingMode = settings switch
            {
                { FaceDetectionEnabled: false } => NumberingMode.Manual,
                { RowDetectionEnabled: false } => NumberingMode.LeftToRight,
                _ => NumberingMode.ByRow
            };
            settings.SchemaVersion = 13;
        }
    }
}
