using AutoNumber.ViewModels;
using AutoNumber.Infrastructure;
using System.Drawing;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace AutoNumber.Model
{
    public class AutoNumFont
    {
        [JsonPropertyName("foreground")]
        public int Foreground { get; set; } = Color.Black.ToArgb();
        [JsonPropertyName("background")]
        public int Background { get; set; } = Color.White.ToArgb();
        public string Family { get; set; } = string.Empty;
        public double Size { get; set; }

        public AutoNumFont(Color fg, Color bg, string family, double size)
        {
            Foreground = fg.ToArgb();
            Background = bg.ToArgb();
            Family = family;
            Size = size;
        }
        public AutoNumFont() { }

    }

    public class Name
    {
        public string Text { get; set; } = string.Empty;
        public double PosX { get; set; }
        public double PosY { get; set; }
        public Name(TextLabel name)
        {
            Text = name.Text ?? "";
            PosX = name.X;
            PosY = name.Y;
        }
        public Name() { }
    }

    public class Label
    {
        public int Number { get; set; }
        public float CenterX { get; set; }
        public float CenterY { get; set; }

        public Label(MarkerLabel label)
        {
            Number = label.Number;
            CenterX = (float)label.CenterX;
            CenterY = (float)label.CenterY;
        }
        public Label() { }
    }

    public class AutoNumPerson
    {
        public int Row { get; set; }
        public Label Label { get; set; } = null!;
        public Name Name { get; set; } = null!;
        /// <summary>Birth, death, note and reference; left out of the file for a person without any (and in files written before 3.0).</summary>
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public PersonDetails? Details { get; set; }

        public AutoNumPerson(Person person)
        {
            Row = person.Row;
            Label = new(person.Label);
            Name = new(person.Name);
            Details = PersonDetails.From(person);
        }

        public AutoNumPerson() { }
    }

    public class AutoNumMetaData_V1
    {
        public DateTime Created { get; set; }
        public string Creator { get; set; } = "AutoNumber";
        public string Version { get; set; } = "V1";
        public string OriginalImage { get; set; } = string.Empty;
        public string AutoNumImage { get; set; } = string.Empty;
        public AutoNumFont LabelsFont { get; set; } = new AutoNumFont();
        public double LabelsSize { get; set; } = double.NaN;
        public AutoNumFont NamesFont { get; set; } = new AutoNumFont();
        public bool? NamesEnabled { get; set; }
        public int? NamesColumnCount { get; set; }
        public bool? NamesRowDividersEnabled { get; set; }
        public string NamesRowDividerTemplate { get; set; } = "Reihe n:";
        /// <summary>
        /// Where the names table sits: below the photo (the only layout before 2.5) or beside it.
        /// Optional — older files leave it null and are read back as Below, which is how they
        /// were rendered.
        /// </summary>
        public NamesPlacement? NamesPlacement { get; set; }
        /// <summary>Width of a names table beside the photo, as a fraction of the photo width.</summary>
        public double? NamesSideWidthScale { get; set; }
        /// <summary>
        /// Numbering direction the stored label numbers were produced with: <c>true</c> = bottom
        /// row first. Optional — files written before the setting existed leave it null and are
        /// read back as top-down, which is how they were numbered.
        /// </summary>
        public bool? NumberBottomUp { get; set; }

        /// <summary>How the image is numbered; null in files written before this field existed (by row).</summary>
        public NumberingMode? NumberingMode { get; set; }

        /// <summary>Manual numbering: the names list is divided after these numbers ("7, 16").</summary>
        public string? NamesDividerNumbers { get; set; }

        /// <summary>Table or running text; null in files written before 2.7 (table).</summary>
        public NamesLayoutMode? NamesLayout { get; set; }
        /// <summary>Running text: alignment of the lines.</summary>
        public NamesFlowAlignment? NamesFlowAlignment { get; set; }
        /// <summary>Running text: how the number is written in front of a name, "n" = the number.</summary>
        public string? NamesNumberTemplate { get; set; }
        /// <summary>Running text: each row starts on a new line.</summary>
        public bool? NamesFlowRowParagraphs { get; set; }
        /// <summary>Whether numbers without a name appear in the names list; null in files written before 2.7 (shown).</summary>
        public bool? NamesShowUnnamed { get; set; }
        /// <summary>Text of the line that lists the left-out numbers without a name ("Nicht identifiziert: 1, 7"); empty or null = no such line.</summary>
        public string? NamesUnnamedSummaryText { get; set; }
        /// <summary>How much of the persons' details the names list shows (picture and PDF); null in files written before 3.0.</summary>
        public PersonDetailLevel? NamesDetailLevel { get; set; }
        /// <summary>Alignment of the title; null in files written before 2.7 (centred).</summary>
        public TextBlockAlignment? TitleAlignment { get; set; }
        /// <summary>Alignment of the description; null in files written before 2.7 (left).</summary>
        public TextBlockAlignment? ImageInfoAlignment { get; set; }
        public string ImageId { get; set; } = string.Empty;
        /// <summary>
        /// Hidden identity of the photo, unlike <see cref="ImageId"/> not typed by the user: created
        /// at the first save of a freshly opened photo and kept through every later save and export,
        /// so all saved versions of one photo (JPG, PDF, copies) carry the same value. Null in files
        /// written before 2.7; such a file gets one at its next save.
        /// </summary>
        public string? PhotoId { get; set; }
        public AutoNumFont ImageIdFont { get; set; } = new AutoNumFont();
        public bool? ImageIdEnabled { get; set; }
        public AutoNumFont TitleFont { get; set; } = new AutoNumFont();
        public bool? TitleEnabled { get; set; }
        public string Title { get; set; } = string.Empty;
        public AutoNumFont ImageInfoFont { get; set; } = new AutoNumFont();
        public bool? ImageInfoEnabled { get; set; }
        public string ImageInfo { get; set; } = string.Empty;
        public List<AutoNumPerson> Persons { get; set; } = [];

        public AutoNumMetaData_V1(ImageVM model, LabelManager lm, NameManager nm, TitleManager tm, ImageInfoManager iim, ImageIdManager idm)
        {
            Created = DateTime.Now;
            OriginalImage = model.OriginalImageFilename;
            AutoNumImage = string.Empty;
            Title = tm.Title;
            ImageInfo = iim.ImageInfo;

            LabelsFont = new AutoNumFont(MarkerLabel.Style.FontColor, lm.BackgroundColor, MarkerLabel.Style.FontFamily.Name, MarkerLabel.Style.FontSize);
            LabelsSize = MarkerLabel.Style.Diameter;
            NamesFont = new AutoNumFont(nm.FontColor, nm.BackgroundColor, nm.FontFamily.Name, TextLabel.Style.FontSize);
            NamesEnabled = nm.IsEnabled;
            NamesColumnCount = nm.NameTableColumnCount;
            NamesRowDividersEnabled = nm.ShowRowDividers;
            NamesRowDividerTemplate = nm.RowDividerTextTemplate;
            NamesPlacement = nm.Placement;
            NamesSideWidthScale = nm.SideWidthScale;
            NumberBottomUp = lm.NumberBottomUp;
            NumberingMode = lm.NumberingMode;
            NamesDividerNumbers = string.Join(", ", nm.DividerNumbers);
            NamesLayout = nm.LayoutMode;
            NamesFlowAlignment = nm.FlowAlignment;
            NamesNumberTemplate = nm.NumberTextTemplate;
            NamesFlowRowParagraphs = nm.FlowRowsAsParagraphs;
            NamesShowUnnamed = nm.ShowUnnamedNumbers;
            NamesUnnamedSummaryText = nm.UnnamedSummaryText;
            NamesDetailLevel = nm.DetailLevel;
            TitleAlignment = tm.Alignment;
            ImageInfoAlignment = iim.Alignment;
            ImageId = idm.ImageId;
            ImageIdFont = new AutoNumFont(idm.FontColor, idm.BackgroundColor, idm.FontFamily.Name, idm.FontSize);
            ImageIdEnabled = idm.IsEnabled;
            TitleFont = new AutoNumFont(tm.FontColor, tm.BackgroundColor, tm.FontFamily.Name, tm.FontSize);
            TitleEnabled = tm.IsEnabled;
            ImageInfoFont = new AutoNumFont(iim.FontColor, iim.BackgroundColor, iim.FontFamily.Name, iim.FontSize);
            ImageInfoEnabled = iim.IsEnabled;

            foreach (var person in model.Persons)
            {
                Persons.Add(new AutoNumPerson(person));
            }
        }
        public AutoNumMetaData_V1() { }


        public string ToJson() => JsonSerializer.Serialize(this, this.GetType(), new JsonSerializerOptions { WriteIndented = true });

        public static bool FromJson(string json, out AutoNumMetaData_V1? MetaData)
        {
            MetaData = null;

            try
            {
                if (!json.GetVersion(out string version))
                    return false;

                MetaData = version switch
                {
                    "V5" => JsonSerializer.Deserialize<AutoNumMetaData_V5>(json),
                    "V4" => JsonSerializer.Deserialize<AutoNumMetaData_V4>(json),
                    "V3" => JsonSerializer.Deserialize<AutoNumMetaData_V3>(json),
                    "V2" => JsonSerializer.Deserialize<AutoNumMetaData_V2>(json),
                    "V1" => JsonSerializer.Deserialize<AutoNumMetaData_V1>(json),
                    _ => null,
                };

                return MetaData is not null;
            }
            catch (Exception ex)
            {
                AppLog.Warn("AutoNum metadata JSON could not be parsed", ex);
                return false;
            }
        }
    }

    public class VersionTest
    {
        public string Creator { get; set; } = string.Empty;
        public string Version { get; set; } = string.Empty;
    }

    public static class Ext
    {
        public static bool GetVersion(this string json, out string version)
        {
            try
            {
                var r = JsonSerializer.Deserialize<VersionTest>(json);
                version = (r != null && r.Creator == "AutoNumber" && !string.IsNullOrEmpty(r.Version)) ? r.Version : "";
            }
            catch (JsonException)
            {
                // Not JSON at all — e.g. a camera's plain-text UserComment. Not worth a log entry.
                version = string.Empty;
            }

            return version != string.Empty;
        }
    }
}
