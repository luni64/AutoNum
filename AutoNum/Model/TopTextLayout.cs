using System.Globalization;
using System.Windows;
using System.Windows.Media;

namespace AutoNumber.Model;

/// <summary>
/// Height of the band with title and description above the photo. The band's size used to come
/// from the window (the laid-out panel in PictureDisplay.xaml), so saving without a window had no
/// valid value. This calculates it with the same text engine and the same box model as that
/// panel: per enabled text a border (1 px left, right and top) around a wrapping text block with
/// padding 8,4,8,4. Keep the constants in step with the XAML.
/// </summary>
public static class TopTextLayout
{
    private const double borderSide = 1;
    private const double borderTop = 1;
    private const double paddingX = 8;
    private const double paddingY = 4;

    // The panel's texts carry no language, which in WPF means en-US
    private static readonly CultureInfo textCulture = CultureInfo.GetCultureInfo("en-US");

    /// <param name="width">Width of the band: the photo plus a names list beside it.</param>
    public static double Height(
        bool titleEnabled, string? title, string titleFontFamily, double titleFontSize,
        bool infoEnabled, string? info, string infoFontFamily, double infoFontSize,
        double width) =>
        TitleHeight(titleEnabled, title, titleFontFamily, titleFontSize, width)
        + blockHeight(infoEnabled, info, infoFontFamily, infoFontSize, width);

    /// <summary>The title's part of the band; the description takes the rest.</summary>
    public static double TitleHeight(bool titleEnabled, string? title, string titleFontFamily, double titleFontSize, double width) =>
        blockHeight(titleEnabled, title, titleFontFamily, titleFontSize, width);

    private static double blockHeight(bool enabled, string? text, string fontFamily, double fontSize, double width)
    {
        if (!enabled || !double.IsFinite(fontSize) || fontSize <= 0)
        {
            return 0;
        }

        var typeface = new Typeface(new FontFamily(fontFamily), FontStyles.Normal, FontWeights.Normal, FontStretches.Normal);
        // An empty text block is still one line high
        var formatted = new FormattedText(string.IsNullOrEmpty(text) ? " " : text, textCulture, FlowDirection.LeftToRight, typeface, fontSize, Brushes.Black, 1.0)
        {
            MaxTextWidth = Math.Max(1, width - 2 * borderSide - 2 * paddingX),
        };

        return formatted.Height + 2 * paddingY + borderTop;
    }
}
