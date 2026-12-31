using AutoNumber.ViewModels;

namespace AutoNumber.Model;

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
}
