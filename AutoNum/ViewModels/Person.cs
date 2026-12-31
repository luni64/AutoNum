using System.Drawing;

namespace AutoNumber.ViewModels
{
    public class Person : BaseViewModel
    {
        public MarkerLabel Label { get; set; }
        public TextLabel Name { get; set; }

        public int Row
        {
            get => _row;
            set
            {
                if (!EqualityComparer<int>.Default.Equals(_row, value))
                {
                    SetProperty(ref _row, value);
                    OnPropertyChanged(nameof(FullName));
                }
            }
        }

        public Person(int nr, string name, PointF labelPosition)
        {
            Label = new MarkerLabel(this)
            {
                Number = nr,
                CenterX = labelPosition.X,
                CenterY = labelPosition.Y,
                Visible = true,
                IsLocked = false,
            };
            Name = new TextLabel(this)
            {
                Text = name,
                Visible = false,
                IsLocked = true,
            };
        }
        public bool RowPreviewActive
        {
            get => _rowPreviewActive;
            set => SetProperty(ref _rowPreviewActive, value);
        }

        public Color RowPreviewColor
        {
            get => _rowPreviewColor;
            set => SetProperty(ref _rowPreviewColor, value);
        }

        public bool IsSelected
        {
            get => _isSelected;
            set => SetProperty(ref _isSelected, value);
        }

        // Details: what is known about the person besides the name (see Model.PersonDetails)
        public string BirthDate { get => _birthDate; set => SetDetail(ref _birthDate, value); }
        public string BirthPlace { get => _birthPlace; set => SetDetail(ref _birthPlace, value); }
        public string DeathDate { get => _deathDate; set => SetDetail(ref _deathDate, value); }
        public string DeathPlace { get => _deathPlace; set => SetDetail(ref _deathPlace, value); }
        public string Note { get => _note; set => SetDetail(ref _note, value); }
        /// <summary>Identifier of the person in the user's family tree program; never printed.</summary>
        public string Reference { get => _reference; set => SetDetail(ref _reference, value); }

        public bool HasDetails => new[] { BirthDate, BirthPlace, DeathDate, DeathPlace, Note, Reference }.Any(text => !string.IsNullOrWhiteSpace(text));

        /// <summary>The details in one text, for the tooltip in the names table; empty without details.</summary>
        public string DetailsSummary
        {
            get
            {
                var lines = new[]
                {
                    Model.PersonDetails.FullText(BirthDate, BirthPlace, DeathDate, DeathPlace, Note),
                    string.IsNullOrWhiteSpace(Reference) ? string.Empty : $"Kennung: {Reference.Trim()}",
                };
                return string.Join(Environment.NewLine, lines.Where(line => line.Length > 0));
            }
        }

        private void SetDetail(ref string field, string? value, [System.Runtime.CompilerServices.CallerMemberName] string name = "")
        {
            value ??= string.Empty;
            if (field == value) return;

            field = value;
            OnPropertyChanged(name);
            OnPropertyChanged(nameof(HasDetails));
            OnPropertyChanged(nameof(DetailsSummary));
        }

        private string _birthDate = string.Empty;
        private string _birthPlace = string.Empty;
        private string _deathDate = string.Empty;
        private string _deathPlace = string.Empty;
        private string _note = string.Empty;
        private string _reference = string.Empty;

        public string FullName => Row > 0 ? $"R{Row}: {Label.Number}) {Name.Text}" : $"{Label.Number}) {Name.Text}";

        public PointF GetRowAnchorPoint() => new((float)Label.CenterX, (float)Label.CenterY);

        public override string ToString() => FullName;

        private int _row;
        private bool _rowPreviewActive;
        private Color _rowPreviewColor = Color.White;
        private bool _isSelected;
    }
}
