using System.Globalization;
using System.Text;

namespace AutoNumber.Cli;

/// <summary>One person found by name.</summary>
public sealed record PersonHit(string File, string Title, string? SourcePhoto, int Number, int Row, string Name);

/// <summary>Result of a search by name over one or more folders.</summary>
public sealed record SearchResult(string Query, int HitCount, int ImagesSearched, IReadOnlyList<PersonHit> Hits)
{
    public string? Hint { get; init; }
}

/// <summary>
/// Forgiving comparison of names as people type them: case, umlauts (ä = ae), ß, accents,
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
