using System.Text.Json.Serialization;

namespace AutoNumber.Model;

/// <summary>
/// How the labels of an image are numbered. Serialised by name so settings.json and the
/// embedded metadata stay readable.
/// </summary>
[JsonConverter(typeof(JsonStringEnumConverter))]
public enum NumberingMode
{
    /// <summary>Row by row, left to right within a row; re-sorted when labels are added or removed.</summary>
    ByRow,

    /// <summary>Left to right across the whole image, rows are ignored; re-sorted likewise.</summary>
    LeftToRight,

    /// <summary>Existing numbers never change; a new label gets the lowest free number.</summary>
    Manual,
}
