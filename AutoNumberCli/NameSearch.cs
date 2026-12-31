using System.Globalization;
using System.Text;

namespace AutoNumber.Cli;

/// <summary>One person found by name.</summary>
public sealed record PersonHit(string File, string Title, string? SourcePhoto, int Number, int Row, string Name)
{
    /// <summary>The person's details in one line ("*2.3.1854 Ingolstadt, †1920"), to tell namesakes apart; left out if there are none.</summary>
    public string? Details { get; init; }
    /// <summary>The person's ID in the user's family tree program; left out if there is none.</summary>
    public string? Reference { get; init; }
    /// <summary>The detail fields in which words of the search were found; left out when the name alone matches.</summary>
    public IReadOnlyList<string>? MatchedIn { get; init; }
}

/// <summary>Result of a search by name over one or more folders.</summary>
public sealed record SearchResult(string Query, int HitCount, int ImagesSearched, IReadOnlyList<PersonHit> Hits)
{
    public string? Hint { get; init; }
}

/// <summary>
/// Forgiving comparison of names (and details) as people type them: case, umlauts (ä = ae), ß, accents,
/// punctuation and the order of the words do not matter. Every word asked for has to occur in the
/// name; nothing is guessed beyond that.
/// </summary>
internal static class NameSearch
{
    public static bool Matches(string name, string query)
    {
        var words = Normalize(query).Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (words.Length == 0)
        {
            return false;
        }

        var normalized = Normalize(name);
        return words.All(word => normalized.Contains(word, StringComparison.Ordinal));
    }

    /// <summary>
    /// Searches the name and the details of a person: every word asked for has to occur in one of
    /// the texts. Returns null without a match, otherwise the fields besides the name that were
    /// needed for it (empty when the name alone contains every word).
    /// </summary>
    public static IReadOnlyList<string>? MatchedFields(string name, IEnumerable<(string Field, string? Text)> details, string query)
    {
        var words = Normalize(query).Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (words.Length == 0)
        {
            return null;
        }

        var normalizedName = Normalize(name);
        var missing = words.Where(word => !normalizedName.Contains(word, StringComparison.Ordinal)).ToList();
        if (missing.Count == 0)
        {
            return [];
        }

        var texts = details.Where(d => !string.IsNullOrWhiteSpace(d.Text)).Select(d => (d.Field, Text: Normalize(d.Text!))).ToList();
        return missing.All(word => texts.Any(t => t.Text.Contains(word, StringComparison.Ordinal)))
            ? texts.Where(t => missing.Any(word => t.Text.Contains(word, StringComparison.Ordinal))).Select(t => t.Field).ToList()
            : null;
    }

    public static string Normalize(string text)
    {
        var builder = new StringBuilder(text.Length + 8);
        foreach (char c in text.ToLowerInvariant())
        {
            switch (c)
            {
                case 'ä': builder.Append("ae"); break;
                case 'ö': builder.Append("oe"); break;
                case 'ü': builder.Append("ue"); break;
                case 'ß': builder.Append("ss"); break;
                default:
                    foreach (char part in c.ToString().Normalize(NormalizationForm.FormD))
                    {
                        if (char.IsLetterOrDigit(part))
                        {
                            builder.Append(part);
                        }
                        else if (CharUnicodeInfo.GetUnicodeCategory(part) != UnicodeCategory.NonSpacingMark)
                        {
                            builder.Append(' ');
                        }
                    }

                    break;
            }
        }

        return builder.ToString();
    }
}
