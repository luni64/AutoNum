using System.Text.Json.Serialization;

namespace AutoNumber.Model;

/// <summary>
/// Person/title/description data exported alongside a save — as CSV/JSON sidecar files and as
/// the content of the printable PDF report (see <see cref="PdfReportRenderer"/>).
/// </summary>
public sealed class SidecarExportData
{
    [JsonPropertyName("generatedAt")]
    public string GeneratedAt { get; set; } = string.Empty;

    [JsonPropertyName("title")]
    public string Title { get; set; } = string.Empty;

    [JsonPropertyName("description")]
    public string Description { get; set; } = string.Empty;

    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("persons")]
    public List<SidecarPerson> Persons { get; set; } = [];
}

public sealed class SidecarPerson
{
    [JsonPropertyName("row")]
    public int Row { get; set; }

    [JsonPropertyName("number")]
    public int Number { get; set; }

    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    // The person's details (see PersonDetails); each is left out of the JSON while it is empty

    [JsonPropertyName("birthDate")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? BirthDate { get; set; }

    [JsonPropertyName("birthPlace")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? BirthPlace { get; set; }

    [JsonPropertyName("deathDate")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? DeathDate { get; set; }

    [JsonPropertyName("deathPlace")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? DeathPlace { get; set; }

    [JsonPropertyName("note")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Note { get; set; }

    [JsonPropertyName("reference")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Reference { get; set; }

    [JsonIgnore]
    public bool HasDetails => new[] { BirthDate, BirthPlace, DeathDate, DeathPlace, Note, Reference }.Any(text => text is not null);

    /// <summary>PDF only: the name as the names list shows it, with the details the picture's level asks for.</summary>
    [JsonIgnore]
    public string PrintedName { get; set; } = string.Empty;
}
