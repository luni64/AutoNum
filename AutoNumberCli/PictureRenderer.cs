using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;
using System.IO;

namespace AutoNumber.Cli;

/// <summary>What <see cref="PictureRenderer"/> produced.</summary>
internal sealed record RenderedPicture(byte[] JpegBytes, int Width, int Height, IReadOnlyList<int> Highlighted, IReadOnlyList<int> NotFound)
{
    /// <summary>Size of the picture in the file (for a PDF: of the photo inside).</summary>
    public required Size Original { get; init; }

    /// <summary>The part of the original that is shown.</summary>
    public required Rectangle Region { get; init; }

    /// <summary>Returned pixels per original pixel; 1 = full resolution.</summary>
    public required double Scale { get; init; }

    /// <summary>Where the photo sits in the original, and how that is known.</summary>
    public required Rectangle Photo { get; init; }
    public required PhotoLocator.Certainty PhotoCertainty { get; init; }

    /// <summary>The picture was made smaller or more compressed than asked for to stay under the size limit.</summary>
    public required bool ReducedToFit { get; init; }
}

/// <summary>What to show and how.</summary>
internal sealed record RenderOptions
{
    public IReadOnlyCollection<int> Highlight { get; init; } = [];
    public bool Crop { get; init; }
    public bool PhotoOnly { get; init; }
    public int MaxSide { get; init; } = PictureRenderer.DefaultMaxSide;

    /// <summary>Room around the highlighted numbers of a crop, in label diameters.</summary>
    public double CropMargin { get; init; } = PictureRenderer.DefaultCropMargin;

    /// <summary>Upper limit for the JPEG in bytes; 0 for none.</summary>
    public int MaxBytes { get; init; }
}

/// <summary>
/// Produces a view of a numbered picture for a chat: the saved picture, optionally with some
/// numbers marked by a ring and cropped to them, scaled down to a size a chat can show.
/// </summary>
internal static class PictureRenderer
{
    public const int DefaultMaxSide = 1600;
    public const double DefaultCropMargin = 7;

    /// <summary>
    /// Chat apps refuse tool results above about 1 MB, and the picture travels base64-encoded
    /// (a third larger), so the JPEG has to stay well below that.
    /// </summary>
    public const int ChatMaxBytes = 600_000;

    // A crop smaller than this is enlarged, so faces in it are easier to recognise
    private const int cropMinSide = 900;
    private const double cropMaxEnlargement = 3.0;
    private static readonly Color ringColor = Color.FromArgb(255, 230, 30, 30);

    public static RenderedPicture Render(NumberedImage image, IReadOnlyCollection<int> highlight, bool crop, int maxSide) =>
        Render(image, new RenderOptions { Highlight = highlight, Crop = crop, MaxSide = maxSide });

    public static RenderedPicture Render(NumberedImage image, RenderOptions options)
    {
        var highlight = options.Highlight;
        int maxSide = options.MaxSide;
        using var source = new Bitmap(new MemoryStream(image.PictureBytes));
        // A fresh 24-bit copy: indexed and CMYK JPEGs cannot be drawn on
        using var canvas = new Bitmap(source.Width, source.Height, PixelFormat.Format24bppRgb);
        var (photo, certainty) = image.PhotoRegion(source);
        float labelDiameter = image.LabelDiameter(canvas.Size);
        var labelCentres = image.LabelCentres(photo);
        using (var g = Graphics.FromImage(canvas))
        {
            g.DrawImage(source, 0, 0, source.Width, source.Height);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.AntiAlias;

            float diameter = labelDiameter;
            var centres = labelCentres;

            if (image.IsPdf)
            {
                // The PDF holds the clean photo; the numbers are drawn here
                drawLabels(g, image, centres, diameter);
            }

            foreach (var number in highlight.Where(centres.ContainsKey))
            {
                drawRing(g, centres[number], diameter);
            }
        }

        var found = highlight.Where(labelCentres.ContainsKey).Distinct().ToList();
        var notFound = highlight.Except(found).Distinct().ToList();

        var frame = options.PhotoOnly ? photo : new Rectangle(Point.Empty, canvas.Size);
        var region = frame;
        bool cropped = options.Crop && found.Count > 0;
        if (cropped)
        {
            region = cropRegion(labelCentres, labelDiameter, frame, found, Math.Clamp(options.CropMargin, 1, 40));
        }

        int longSide = Math.Max(region.Width, region.Height);
        double scale = Math.Min(1.0, maxSide / (double)longSide);
        if (cropped && longSide < cropMinSide)
        {
            scale = Math.Min(Math.Min(cropMaxEnlargement, cropMinSide / (double)longSide), maxSide / (double)longSide);
        }

        // Too large for the chat: first compress more, then make it smaller
        long quality = 88;
        bool reduced = false;
        while (true)
        {
            int width = Math.Max(1, (int)Math.Round(region.Width * scale));
            int height = Math.Max(1, (int)Math.Round(region.Height * scale));
            var bytes = encode(canvas, region, width, height, quality);

            if (options.MaxBytes <= 0 || bytes.Length <= options.MaxBytes || Math.Max(width, height) <= 400)
            {
                return new RenderedPicture(bytes, width, height, found, notFound)
                {
                    Original = canvas.Size,
                    Region = region,
                    Photo = photo,
                    PhotoCertainty = certainty,
                    Scale = scale,
                    ReducedToFit = reduced,
                };
            }

            reduced = true;
            if (quality > 72)
            {
                quality -= 8;
            }
            else
            {
                // Size falls roughly with the area
                scale *= Math.Clamp(Math.Sqrt(options.MaxBytes / (double)bytes.Length) * 0.95, 0.5, 0.92);
            }
        }
    }

    private static byte[] encode(Bitmap canvas, Rectangle region, int width, int height, long quality)
    {
        using var output = new Bitmap(width, height, PixelFormat.Format24bppRgb);
        using (var g = Graphics.FromImage(output))
        {
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;
            g.DrawImage(canvas, new Rectangle(0, 0, width, height), region, GraphicsUnit.Pixel);
        }

        return encodeJpeg(output, quality);
    }

    private static void drawRing(Graphics g, PointF centre, float diameter)
    {
        float radius = diameter * 1.05f;
        float width = Math.Max(4f, diameter * 0.22f);
        var bounds = new RectangleF(centre.X - radius, centre.Y - radius, 2 * radius, 2 * radius);

        // White halo first so the ring stays visible on dark and on red backgrounds
        using var halo = new Pen(Color.White, width * 1.7f);
        using var ring = new Pen(ringColor, width);
        g.DrawEllipse(halo, bounds);
        g.DrawEllipse(ring, bounds);
    }

    private static void drawLabels(Graphics g, NumberedImage image, IReadOnlyDictionary<int, PointF> centres, float diameter)
    {
        var fill = Color.FromArgb(image.Metadata.LabelsFont.Background);
        var ink = Color.FromArgb(image.Metadata.LabelsFont.Foreground);
        if (fill.A == 0) fill = Color.White;
        if (ink.A == 0) ink = Color.Black;

        using var fillBrush = new SolidBrush(fill);
        using var inkBrush = new SolidBrush(ink);
        using var edge = new Pen(ink, Math.Max(2f, diameter / 25f));
        using var format = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };

        foreach (var (number, centre) in centres)
        {
            var bounds = new RectangleF(centre.X - diameter / 2, centre.Y - diameter / 2, diameter, diameter);
            g.FillEllipse(fillBrush, bounds);
            g.DrawEllipse(edge, bounds);

            var text = number.ToString();
            float fontSize = diameter * (text.Length >= 3 ? 0.40f : 0.52f);
            using var font = new Font("Segoe UI", fontSize, FontStyle.Regular, GraphicsUnit.Pixel);
            g.DrawString(text, font, inkBrush, bounds, format);
        }
    }

    /// <summary>
    /// The highlighted numbers with room around them, so the people are recognisable. A number
    /// usually sits on the chest or above the head, so the room is the same on all sides.
    /// </summary>
    private static Rectangle cropRegion(IReadOnlyDictionary<int, PointF> centres, float diameter, Rectangle frame, IReadOnlyList<int> numbers, double marginInDiameters)
    {
        float margin = (float)(diameter * marginInDiameters);

        float left = numbers.Min(n => centres[n].X) - margin;
        float right = numbers.Max(n => centres[n].X) + margin;
        float top = numbers.Min(n => centres[n].Y) - margin;
        float bottom = numbers.Max(n => centres[n].Y) + margin;

        var wanted = Rectangle.FromLTRB((int)left, (int)top, (int)right, (int)bottom);
        var region = Rectangle.Intersect(frame, wanted);
        return region.Width > 0 && region.Height > 0 ? region : frame;
    }

    private static byte[] encodeJpeg(Bitmap bitmap, long quality)
    {
        var codec = ImageCodecInfo.GetImageEncoders().First(c => c.FormatID == ImageFormat.Jpeg.Guid);
        using var parameters = new EncoderParameters(1);
        parameters.Param[0] = new EncoderParameter(Encoder.Quality, quality);
        using var stream = new MemoryStream();
        bitmap.Save(stream, codec, parameters);
        return stream.ToArray();
    }
}
