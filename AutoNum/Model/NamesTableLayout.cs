namespace AutoNumber.Model;

internal static class NamesTableLayout
{
    public const float PdfBorderWidth = 0.5f;
    public const float CellPadding = 4f;

    public const float BitmapBorderWidth = 1f;
    public const float BitmapCellPaddingX = 8f;
    public const float BitmapCellPaddingY = 4f;
    public const float BitmapMinRowHeight = 20f;

    public const float NumberColumnRatio = 0.22f;
    public const float MinNumberColumnWidth = 60f;
    public const float MaxNumberColumnWidth = 140f;

    /// <summary>Largest share of a table column the number column may take, so the name keeps room.</summary>
    public const float MaxNumberColumnShare = 0.5f;

    /// <summary>Width from the table width alone; fits the PDF, whose font size is fixed.</summary>
    public static float ResolveNumberColumnWidth(double totalWidth)
    {
        var scaled = totalWidth * NumberColumnRatio;
        return (float)Math.Clamp(scaled, MinNumberColumnWidth, MaxNumberColumnWidth);
    }

    /// <summary>
    /// Width for preview and JPG, where the font size scales with the photo: the ratio-based
    /// width, widened as far as the widest number needs (<paramref name="widestNumberTextWidth"/>,
    /// measured in the names font) and limited to <see cref="MaxNumberColumnShare"/> of the column.
    /// </summary>
    public static float ResolveNumberColumnWidth(double totalWidth, double widestNumberTextWidth)
    {
        var needed = widestNumberTextWidth + 2 * BitmapCellPaddingX;
        var width = Math.Max(ResolveNumberColumnWidth(totalWidth), needed);
        return (float)Math.Min(width, Math.Max(1, totalWidth * MaxNumberColumnShare));
    }
}

internal sealed record NameTableLayoutOptions(
    int ColumnCount,
    double TotalWidth,
    double StartY,
    double FontSize,
    double NumberColumnWidth,
    float MinRowHeight,
    float CellPaddingX,
    float CellPaddingY)
{
    /// <param name="widestNumberTextWidth">Width of the widest number in the names font, in pixels.</param>
    public static NameTableLayoutOptions Default(double totalWidth, double startY, double fontSize, double widestNumberTextWidth, int columnCount = 1)
    {
        var columns = Math.Clamp(columnCount, 1, 4);
        var width = Math.Max(1, totalWidth);
        return new(
            ColumnCount: columns,
            TotalWidth: width,
            StartY: startY,
            FontSize: fontSize,
            NumberColumnWidth: NamesTableLayout.ResolveNumberColumnWidth(width / columns, widestNumberTextWidth),
            MinRowHeight: NamesTableLayout.BitmapMinRowHeight,
            CellPaddingX: NamesTableLayout.BitmapCellPaddingX,
            CellPaddingY: NamesTableLayout.BitmapCellPaddingY);
    }
}

internal sealed record NameTableCellLayout(
    double X,
    double Y,
    double Width,
    double Height,
    double NumberColumnWidth,
    double NameColumnWidth);

internal sealed record NameTableLayoutResult(
    IReadOnlyList<NameTableCellLayout> Cells,
    double TotalHeight,
    int RowCount,
    int ColumnCount);

public sealed record NameListDividerRenderItem(
    int Row,
    string Text,
    double X,
    double Y,
    double Width,
    double Height);

public sealed record NamePlacementResult(
    double TotalHeight,
    IReadOnlyList<NameListDividerRenderItem> Dividers);
