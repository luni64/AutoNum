namespace AutoNumber.Model;

/// <summary>
/// One unbreakable piece of a running-text names list: a row text ("Reihe 1:"), a number with
/// the first word of its name ("(1) Anna") or a further word of a name ("Huber,").
/// </summary>
/// <param name="Width">Width of <paramref name="Text"/> in the names font, in pixels.</param>
/// <param name="GapBefore">Space to the preceding run on the same line.</param>
/// <param name="StartsParagraph">The run starts a new line, whatever room is left.</param>
/// <param name="KeepWithNext">The run must not end a line (a row text stays with its first name).</param>
internal sealed record NameFlowRun(string Text, bool Bold, double Width, double GapBefore, bool StartsParagraph = false, bool KeepWithNext = false);

/// <summary>A positioned piece of text of a running-text names list, in photo coordinates.</summary>
public sealed record NameFlowRenderItem(string Text, bool Bold, double X, double Y);

public sealed record NameFlowResult(double TotalHeight, IReadOnlyList<NameFlowRenderItem> Items)
{
    public static readonly NameFlowResult Empty = new(0, []);
}

/// <summary>
/// Spacing and GDI+ text settings of the running-text names list. Measuring
/// (<c>Analyzer.PlacePersonNamesFlow</c>) and drawing the JPG must use the same ones, or the
/// drawn text would not match the positions computed for it.
/// </summary>
internal static class NameFlowStyle
{
    /// <summary>Stands for the name of a person who has none yet: a short line to write on.</summary>
    public const string UnnamedPlaceholder = "_____";

    public const double EntryGapInSpaces = 1.5;
    public const double GroupGapInSpaces = 4;
    public const double ParagraphSpacingInLines = 0.3;

    public const System.Drawing.Text.TextRenderingHint TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAlias;

    public static double PaddingX(double fontSize) => Math.Max(NamesTableLayout.BitmapCellPaddingX, fontSize * 0.5);
    public static double PaddingY(double fontSize) => Math.Max(NamesTableLayout.BitmapCellPaddingY, fontSize * 0.3);

    /// <summary>Row texts are bold; a font family without a bold style keeps them regular.</summary>
    public static System.Drawing.FontStyle RowTextStyle(System.Drawing.FontFamily family) =>
        family.IsStyleAvailable(System.Drawing.FontStyle.Bold) ? System.Drawing.FontStyle.Bold : System.Drawing.FontStyle.Regular;

    /// <summary>Typographic format: exact advance widths, without the padding GDI+ adds by default.</summary>
    public static System.Drawing.StringFormat CreateStringFormat()
    {
        var format = (System.Drawing.StringFormat)System.Drawing.StringFormat.GenericTypographic.Clone();
        format.FormatFlags |= System.Drawing.StringFormatFlags.MeasureTrailingSpaces
            | System.Drawing.StringFormatFlags.NoWrap
            | System.Drawing.StringFormatFlags.NoClip;
        return format;
    }
}

internal sealed record NameFlowLayoutOptions(
    double StartX,
    double StartY,
    double TotalWidth,
    double LineHeight,
    double PaddingX,
    double PaddingY,
    double ParagraphSpacing,
    NamesFlowAlignment Alignment);

/// <summary>
/// Breaks the runs of a running-text names list into lines and positions them. Pure geometry:
/// the caller measures the runs (see <c>Analyzer.PlacePersonNamesFlow</c>), and the preview and
/// the JPG export both draw the result at the computed positions, so they cannot drift apart.
/// </summary>
internal static class NameFlowLayoutEngine
{
    public static NameFlowResult BuildLayout(IReadOnlyList<NameFlowRun> runs, NameFlowLayoutOptions options)
    {
        if (runs.Count == 0)
        {
            return NameFlowResult.Empty;
        }

        var available = Math.Max(1, options.TotalWidth - 2 * options.PaddingX);
        var lines = BreakIntoLines(runs, available);

        var items = new List<NameFlowRenderItem>(runs.Count);
        var y = options.StartY + options.PaddingY;

        for (var lineIndex = 0; lineIndex < lines.Count; lineIndex++)
        {
            var line = lines[lineIndex];
            if (lineIndex > 0 && line.Runs[0].StartsParagraph)
            {
                y += options.ParagraphSpacing;
            }

            var extra = Math.Max(0, available - line.Width);

            // Only gaps after a run that may end a line are stretched, so a row text keeps its
            // normal distance to the name it introduces.
            var stretchableGaps = line.Runs.Take(line.Runs.Count - 1).Count(run => !run.KeepWithNext);
            var justify = options.Alignment == NamesFlowAlignment.Justify && !line.EndsParagraph && stretchableGaps > 0;
            var stretch = justify ? extra / stretchableGaps : 0;

            var x = options.StartX + options.PaddingX
                + (options.Alignment == NamesFlowAlignment.Center ? extra / 2 : 0);

            for (var index = 0; index < line.Runs.Count; index++)
            {
                var run = line.Runs[index];
                if (index > 0)
                {
                    x += run.GapBefore + (line.Runs[index - 1].KeepWithNext ? 0 : stretch);
                }

                items.Add(new NameFlowRenderItem(run.Text, run.Bold, x, y));
                x += run.Width;
            }

            y += options.LineHeight;
        }

        return new NameFlowResult(y + options.PaddingY - options.StartY, items);
    }

    private sealed record Line(List<NameFlowRun> Runs, double Width, bool EndsParagraph);

    private static List<Line> BreakIntoLines(IReadOnlyList<NameFlowRun> runs, double available)
    {
        var lines = new List<Line>();
        var current = new List<NameFlowRun>();
        double width = 0;

        void Close(bool endsParagraph)
        {
            if (current.Count > 0)
            {
                lines.Add(new Line(current, width, endsParagraph));
                current = [];
                width = 0;
            }
        }

        for (var index = 0; index < runs.Count; index++)
        {
            var run = runs[index];

            if (run.StartsParagraph)
            {
                Close(endsParagraph: true);
            }

            if (current.Count > 0)
            {
                // A run that must not end the line only fits together with its successor
                var needed = run.GapBefore + run.Width;
                if (run.KeepWithNext && index + 1 < runs.Count)
                {
                    needed += runs[index + 1].GapBefore + runs[index + 1].Width;
                }

                if (width + needed > available)
                {
                    Close(endsParagraph: false);
                }
            }

            width += current.Count > 0 ? run.GapBefore + run.Width : run.Width;
            current.Add(run);
        }

        Close(endsParagraph: true);
        return lines;
    }
}
