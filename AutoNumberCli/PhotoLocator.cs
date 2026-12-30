using AutoNumber.Model;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Runtime.InteropServices;

namespace AutoNumber.Cli;

/// <summary>
/// Finds the photo inside a saved JPG whose data does not say where it is. Files from AutoNumber
/// before 2.2 (V1) store neither the photo's size nor the height of the title above it; the app
/// itself reopens them from the original photo. Layout of such a file: title band, photo over the
/// full width, names list.
/// </summary>
internal static class PhotoLocator
{
    private const int columns = 24;
    private const int rows = 64;
    private const double acceptedDifference = 14;   // mean grey difference, 0..255

    /// <summary>Whether the top of the photo was measured or is only assumed.</summary>
    public enum Certainty { FromData, Matched, Estimated, Assumed }

    public static (Rectangle Photo, Certainty Certainty) Locate(Bitmap picture, AutoNumMetaData_V1 metadata)
    {
        var whole = new Rectangle(0, 0, picture.Width, picture.Height);
        bool hasTopText = !string.IsNullOrWhiteSpace(metadata.Title) || !string.IsNullOrWhiteSpace(metadata.ImageInfo);

        var grey = toGrey(picture);
        if (matchOriginal(grey, picture.Size, metadata.OriginalImage) is { } matched)
        {
            return (matched, Certainty.Matched);
        }

        if (!hasTopText)
        {
            // No title: the photo starts at the top; where it ends is unknown
            return (whole, Certainty.Assumed);
        }

        int top = titleBandHeight(picture, Color.FromArgb(metadata.TitleFont.Background));
        return (Rectangle.FromLTRB(0, top, picture.Width, picture.Height), Certainty.Estimated);
    }

    /// <summary>Slides the original photo down the saved picture and takes the place where it fits.</summary>
    private static Rectangle? matchOriginal(byte[] grey, Size picture, string originalPath)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(originalPath) || !File.Exists(originalPath))
            {
                return null;
            }

            using var original = BitmapExtensions.LoadBitmapFromFile(originalPath);
            original.ApplyExifOrientation();
            if (original.Width != picture.Width || original.Height > picture.Height || original.Height < rows)
            {
                return null;
            }

            var originalGrey = toGrey(original);
            int width = original.Width;
            int height = original.Height;
            var xs = Enumerable.Range(0, columns).Select(i => (int)((i + 0.5) * width / columns)).ToArray();
            var ys = Enumerable.Range(0, rows).Select(i => (int)((i + 0.5) * height / rows)).ToArray();

            long best = long.MaxValue;
            int bestTop = 0;
            for (int top = 0; top <= picture.Height - height; top++)
            {
                long sum = 0;
                foreach (int y in ys)
                {
                    int originalRow = y * width;
                    int pictureRow = (y + top) * width;
                    foreach (int x in xs)
                    {
                        sum += Math.Abs(originalGrey[originalRow + x] - grey[pictureRow + x]);
                    }

                    if (sum >= best)
                    {
                        break;
                    }
                }

                if (sum < best)
                {
                    best = sum;
                    bestTop = top;
                }
            }

            return best / (double)(columns * rows) <= acceptedDifference
                ? new Rectangle(0, bestTop, width, height)
                : null;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ArgumentException or ExternalException or OutOfMemoryException)
        {
            return null;
        }
    }

    /// <summary>
    /// Height of the band in the title's background colour at the top. Rows of the band between and
    /// around the text lines are almost purely that colour; the last such row in the upper half is
    /// taken as the band's end. A photo with a border or sky in exactly that colour can fool this.
    /// </summary>
    private static int titleBandHeight(Bitmap picture, Color background)
    {
        if (background.A == 0)
        {
            background = Color.White;
        }

        int step = Math.Max(1, picture.Width / 200);
        int limit = picture.Height / 2;
        int bandEnd = 0;
        for (int y = 0; y < limit; y++)
        {
            int close = 0;
            int total = 0;
            for (int x = 0; x < picture.Width; x += step)
            {
                var pixel = picture.GetPixel(x, y);
                total++;
                if (Math.Abs(pixel.R - background.R) + Math.Abs(pixel.G - background.G) + Math.Abs(pixel.B - background.B) < 40)
                {
                    close++;
                }
            }

            if (close >= total * 0.97)
            {
                bandEnd = y + 1;
            }
        }

        return bandEnd;
    }

    private static byte[] toGrey(Bitmap bitmap)
    {
        int width = bitmap.Width;
        int height = bitmap.Height;
        var grey = new byte[width * height];
        using var copy = new Bitmap(width, height, PixelFormat.Format24bppRgb);
        using (var g = Graphics.FromImage(copy))
        {
            g.DrawImage(bitmap, 0, 0, width, height);
        }

        var data = copy.LockBits(new Rectangle(0, 0, width, height), ImageLockMode.ReadOnly, PixelFormat.Format24bppRgb);
        try
        {
            var line = new byte[data.Stride];
            for (int y = 0; y < height; y++)
            {
                Marshal.Copy(data.Scan0 + y * data.Stride, line, 0, data.Stride);
                int offset = y * width;
                for (int x = 0; x < width; x++)
                {
                    grey[offset + x] = (byte)((line[3 * x] * 29 + line[3 * x + 1] * 150 + line[3 * x + 2] * 77) >> 8);
                }
            }
        }
        finally
        {
            copy.UnlockBits(data);
        }

        return grey;
    }
}
