using AutoNumber.Infrastructure;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Reflection;
using System.Text;
using Cv = OpenCvSharp;

namespace AutoNumber.Model
{
    internal static class BitmapExtensions
    {
        /// <summary>
        /// Loads a bitmap from file without holding a GDI+ file lock.
        /// The file is read entirely into a MemoryStream so the file handle is released immediately.
        /// </summary>
        public static Bitmap LoadBitmapFromFile(string filename) => LoadBitmapFromBytes(File.ReadAllBytes(filename));

        /// <summary>
        /// Decodes a bitmap from an in-memory file image. GDI+ keeps the stream alive internally.
        /// </summary>
        public static Bitmap LoadBitmapFromBytes(byte[] bytes) => new(new MemoryStream(bytes));

        /// <summary>
        /// Returns the bitmap itself if it has at most <paramref name="maxPixels"/> pixels (the
        /// size limit from the settings, see <see cref="AppSettings.MaxImageMegapixels"/>);
        /// otherwise a copy reduced to that size with the same aspect ratio, see
        /// <see cref="ReduceTo"/>.
        /// </summary>
        public static Bitmap ReduceIfOversized(this Bitmap bitmap, long maxPixels)
        {
            long pixels = (long)bitmap.Width * bitmap.Height;
            if (pixels <= maxPixels)
            {
                return bitmap;
            }

            double factor = Math.Sqrt((double)maxPixels / pixels);
            var size = new Size(Math.Max(1, (int)(bitmap.Width * factor)), Math.Max(1, (int)(bitmap.Height * factor)));
            AppLog.Info($"Open: {bitmap.Width}x{bitmap.Height} px ({pixels / 1e6:0.#} MP) is above the size limit, reducing to {size.Width}x{size.Height} px");
            return bitmap.ReduceTo(size);
        }

        /// <summary>
        /// Returns a 24bpp copy of the bitmap scaled to <paramref name="size"/> and disposes the
        /// source. Read the source's property items before calling this.
        /// </summary>
        public static Bitmap ReduceTo(this Bitmap bitmap, Size size)
        {
            var reduced = new Bitmap(size.Width, size.Height, PixelFormat.Format24bppRgb);
            try
            {
                // Area-average straight from one locked pixel buffer into the other. Asking for
                // 24bpp makes GDI+ normalize every source format (indexed, gray, 48bpp, ...).
                var sourceData = bitmap.LockBits(new Rectangle(0, 0, bitmap.Width, bitmap.Height), ImageLockMode.ReadOnly, PixelFormat.Format24bppRgb);
                try
                {
                    var targetData = reduced.LockBits(new Rectangle(0, 0, reduced.Width, reduced.Height), ImageLockMode.WriteOnly, PixelFormat.Format24bppRgb);
                    try
                    {
                        using var source = Cv.Mat.FromPixelData(bitmap.Height, bitmap.Width, Cv.MatType.CV_8UC3, sourceData.Scan0, sourceData.Stride);
                        using var target = Cv.Mat.FromPixelData(reduced.Height, reduced.Width, Cv.MatType.CV_8UC3, targetData.Scan0, targetData.Stride);
                        Cv.Cv2.Resize(source, target, target.Size(), 0, 0, Cv.InterpolationFlags.Area);
                    }
                    finally
                    {
                        reduced.UnlockBits(targetData);
                    }
                }
                finally
                {
                    bitmap.UnlockBits(sourceData);
                }

                // Same physical size as the scan, at correspondingly fewer dots per inch
                reduced.SetResolution(
                    bitmap.HorizontalResolution * reduced.Width / bitmap.Width,
                    bitmap.VerticalResolution * reduced.Height / bitmap.Height);
            }
            catch
            {
                reduced.Dispose();
                throw;
            }

            bitmap.Dispose();
            return reduced;
        }

        /// <summary>
        /// Reads AutoNum metadata from the EXIF UserComment tag — the storage used by AutoNum
        /// versions up to 2.4. Newer files carry the JSON in an APP4 segment (see
        /// <see cref="AppSegmentIO.ReadMetadataJson"/>); this is only the fallback for old files.
        /// </summary>
        public static AutoNumMetaData_V1? GetLegacyMetadata(this Bitmap bitmap)
        {
            const int ExifUserCommentId = 0x9286;
            var userComment = bitmap.PropertyItems.FirstOrDefault(pi => pi.Id == ExifUserCommentId);
            if (userComment?.Value is not { Length: > 0 })
            {
                return null;
            }

            var json = Encoding.Unicode.GetString(userComment.Value).TrimEnd('\0');
            return AutoNumMetaData_V1.FromJson(json, out var metaData) ? metaData : null;
        }


        /// <summary>
        /// Sets the EXIF Software tag that identifies the application that produced the image.
        /// </summary>
        public static Bitmap ApplySoftwareTag(this Bitmap bitmap)
        {
            var version = Assembly.GetExecutingAssembly().GetName().Version;
            var versionString = version is not null ? $"{version.Major}.{version.Minor}.{version.Build}" : "1.0";
            byte[] swBytes = Encoding.ASCII.GetBytes($"AutoNum {versionString}\0");

            PropertyItem swItem = CreatePropertyItem();
            swItem.Id = 0x0131; // Software
            swItem.Type = 2;    // ASCII
            swItem.Value = swBytes;
            swItem.Len = swBytes.Length;

            bitmap.SetPropertyItem(swItem);
            return bitmap;
        }

        /// <summary>
        /// Copies property items from a cached array to the destination bitmap, so the exported
        /// JPEG keeps the original camera EXIF (thumbnail and MakerNote included).
        /// Skips Orientation (already applied to the pixels) and UserComment (legacy AutoNum
        /// metadata carrier — stale JSON from a pre-2.5 file must not be propagated).
        /// </summary>
        public static void CopyMetadataFrom(this Bitmap destination, PropertyItem[]? source)
        {
            if (source is null) return;

            const int ExifOrientationId = 0x0112;
            const int ExifUserCommentId = 0x9286;

            foreach (var prop in source)
            {
                if (prop.Id is ExifOrientationId or ExifUserCommentId)
                    continue;

                try
                {
                    destination.SetPropertyItem(prop);
                }
                catch (Exception ex)
                {
                    AppLog.Warn($"Save: EXIF tag 0x{prop.Id:X4} could not be copied and is dropped: {ex.Message}");
                }
            }
        }

        /// <summary>
        /// Reconstructs the clean base image from a numbered composite bitmap.
        /// Crops the title/footer regions using the stored dimensions and pastes
        /// cached pixel patches back over the label positions.
        /// </summary>
        public static Bitmap RestoreFromPatches(this Bitmap composite, AutoNumMetaData_V2 md, List<PatchData> patches)
        {
            ArgumentNullException.ThrowIfNull(composite);

            // Composite layout: [title bar (TitleHeight) | original image | footer]
            // Step 1: Paste patches onto composite at their saved coordinates (composite space)
            using (var g = Graphics.FromImage(composite))
            {
                foreach (var patch in patches)
                {
                    using var pngStream = new MemoryStream(patch.PngBytes);
                    using var patchBmp = new Bitmap(pngStream);
                    g.DrawImage(patchBmp, patch.X, patch.Y, patch.Width, patch.Height);
                }
            }

            // Step 2: Crop to original image region (skip title at top, footer at bottom)
            // Files from 2.2 to 2.5.1 can store a title height that is one pixel too large, so that the
            // crop would end below the composite if nothing follows the photo.
            int photoTop = Math.Min(md.TitleHeight, composite.Height - md.OriginalImageHeight);
            var cropRect = new Rectangle(0, photoTop, md.OriginalImageWidth, md.OriginalImageHeight);
            return composite.Clone(cropRect, composite.PixelFormat);
        }
        /// <summary>
        /// Reads the EXIF orientation tag and applies the corresponding rotation/flip
        /// so the pixel data matches the intended display orientation.
        /// </summary>
        public static void ApplyExifOrientation(this Bitmap bitmap)
        {
            const int ExifOrientationId = 0x0112;

            if (!bitmap.PropertyIdList.Contains(ExifOrientationId))
                return;

            var prop = bitmap.GetPropertyItem(ExifOrientationId);
            if (prop?.Value is null || prop.Value.Length < 2)
                return;

            int orientation = BitConverter.ToUInt16(prop.Value, 0);

            var flip = orientation switch
            {
                2 => RotateFlipType.RotateNoneFlipX,
                3 => RotateFlipType.Rotate180FlipNone,
                4 => RotateFlipType.RotateNoneFlipY,
                5 => RotateFlipType.Rotate90FlipX,
                6 => RotateFlipType.Rotate90FlipNone,
                7 => RotateFlipType.Rotate270FlipX,
                8 => RotateFlipType.Rotate270FlipNone,
                _ => RotateFlipType.RotateNoneFlipNone,
            };

            if (flip is RotateFlipType.RotateNoneFlipNone)
                return;

            bitmap.RotateFlip(flip);

            // Reset orientation tag to Normal so it won't be double-applied later
            prop.Value = BitConverter.GetBytes((ushort)1);
            bitmap.SetPropertyItem(prop);
        }

        static PropertyItem CreatePropertyItem() // PropertyItem has no constructor => work around
        {
            Type type = typeof(PropertyItem);
            PropertyItem item = (PropertyItem)Activator.CreateInstance(type, true)!; // can not be null here
            return item;
        }
    }
}
