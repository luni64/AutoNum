using AutoNumber.ViewModels;
using System.Text.RegularExpressions;

namespace AutoNumber.Model;

/// <summary>How much of a person's details is printed in a names list.</summary>
public enum PersonDetailLevel
{
    /// <summary>Only the name.</summary>
    NameOnly,
    /// <summary>The name followed by the years: "Hans Müller (1839–1901)".</summary>
    LifeDates,
    /// <summary>The name followed by everything that may be printed: "Hans Müller (*2.3.1854 Ingolstadt, †um 1920 München, Sohn des …)".</summary>
    All
}

/// <summary>
/// What is known about a person besides the name, so that the person can be found in the sources
/// later. Dates are plain text, because genealogical dates are often not exact ("um 1854",
/// "vor 1860", only a year).
/// </summary>
public class PersonDetails
{
    public string BirthDate { get; set; } = string.Empty;
    public string BirthPlace { get; set; } = string.Empty;
    public string DeathDate { get; set; } = string.Empty;
    public string DeathPlace { get; set; } = string.Empty;
    /// <summary>Free text, e.g. "Sohn des Joseph Müller *1799".</summary>
    public string Note { get; set; } = string.Empty;
    /// <summary>Identifier of the person in the user's family tree program; never printed.</summary>
    public string Reference { get; set; } = string.Empty;

    public PersonDetails() { }

    public PersonDetails(Person person)
    {
        BirthDate = person.BirthDate;
        BirthPlace = person.BirthPlace;
        DeathDate = person.DeathDate;
        DeathPlace = person.DeathPlace;
        Note = person.Note;
        Reference = person.Reference;
    }

    /// <summary>The details of a person, or null if there are none, so that they take no room in the metadata.</summary>
    public static PersonDetails? From(Person person) => person.HasDetails ? new PersonDetails(person) : null;

    /// <summary>
    /// All details that may be printed, in one line: "*2.3.1854 Ingolstadt, †um 1920 München,
    /// Sohn des Joseph Müller *1799". Only the parts that are filled in; empty if there are none.
    /// </summary>
    public static string FullText(string? birthDate, string? birthPlace, string? deathDate, string? deathPlace, string? note)
    {
        var parts = new List<string>(3);
        var birth = join(birthDate, birthPlace);
        var death = join(deathDate, deathPlace);

        if (birth.Length > 0) parts.Add("*" + birth);
        if (death.Length > 0) parts.Add("†" + death);
        if (!string.IsNullOrWhiteSpace(note)) parts.Add(note.Trim());

        return string.Join(", ", parts);

        static string join(string? date, string? place) =>
            string.Join(" ", new[] { date, place }.Where(part => !string.IsNullOrWhiteSpace(part)).Select(part => part!.Trim()));
    }

    /// <summary>
    /// The years in short: "(*1839)", "(1839–1901)" or "(†1901)", depending on what is known;
    /// empty without any date. Star and cross only mark a date that stands alone; with both
    /// dates the dash says it. A word in front of the year is kept, so that an uncertain date
    /// does not turn into an exact one: "(*um 1854)".
    /// </summary>
    public static string LifeDates(string? birthDate, string? deathDate)
    {
        var birth = ShortDate(birthDate);
        var death = ShortDate(deathDate);

        var text = (birth.Length > 0, death.Length > 0) switch
        {
            (true, true) => $"({birth}–{death})",
            (true, false) => $"(*{birth})",
            (false, true) => $"(†{death})",
            _ => string.Empty
        };

        // Kept together: a line never breaks inside the brackets ("(*um" / "1854)")
        return text.Replace(' ', '\u00A0');
    }

    /// <summary>
    /// The year of a date typed as free text, with the words in front of it ("um", "vor", "ca.")
    /// but without day and month: "2.3.1854" and "März 1854" give "1854", "um 1854" stays.
    /// A text without a year is returned as it is.
    /// </summary>
    internal static string ShortDate(string? date)
    {
        var text = (date ?? string.Empty).ReplaceLineEndings(" ").Trim();
        var year = YearPattern.Match(text);
        if (!year.Success)
        {
            return text;
        }

        var firstDigit = text.IndexOfAny("0123456789".ToCharArray());
        var words = text[..firstDigit]
            .Split(' ', StringSplitOptions.RemoveEmptyEntries)
            .Where(word => word.Any(char.IsLetter) && !MonthPattern.IsMatch(word));
        var prefix = string.Join(" ", words);

        return prefix.Length > 0 ? $"{prefix} {year.Value}" : year.Value;
    }

    private static readonly Regex YearPattern = new(@"(?<!\d)\d{4}(?!\d)", RegexOptions.Compiled);
    private static readonly Regex MonthPattern = new(
        @"^(jan|feb|mär|maer|mar|apr|mai|may|jun|jul|aug|sep|okt|oct|nov|dez|dec)\w*\.?$",
        RegexOptions.Compiled | RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

    /// <summary>
    /// What follows the name at the given level, always in brackets and in the same font:
    /// the years, or all details; empty if there is nothing to show.
    /// </summary>
    public static string NameSuffix(Person person, PersonDetailLevel level)
    {
        switch (level)
        {
            case PersonDetailLevel.LifeDates:
                return LifeDates(person.BirthDate, person.DeathDate);
            case PersonDetailLevel.All:
                var all = FullText(person.BirthDate, person.BirthPlace, person.DeathDate, person.DeathPlace, person.Note);
                return all.Length > 0 ? $"({all})" : string.Empty;
            default:
                return string.Empty;
        }
    }

    /// <summary>The name with what follows it at the given level, as one text.</summary>
    public static string NameLine(Person person, PersonDetailLevel level)
    {
        var name = (person.Name.Text ?? string.Empty).Trim();
        var suffix = NameSuffix(person, level);
        return suffix.Length == 0 ? name : name.Length == 0 ? suffix : $"{name} {suffix}";
    }
}
