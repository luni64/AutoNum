using Emgu.CV;
using Emgu.CV.CvEnum;
using System.Drawing;

namespace AutoNumber.ViewModels
{
    public static class FaceDetector
    {
        private const string ModelPath = "Classifiers/face_detection_yunet_2023mar.onnx";
        private const float ScoreThreshold = 0.7f;
        private const float NmsThreshold = 0.3f;
        private const int TopK = 5000;

        // YuNet only finds faces up to a few hundred pixels wide, so one pass at full size
        // misses the faces of a close-up portrait entirely. Further passes on copies shrunk by
        // PyramidStep each time pick those up. A coarse pass only contributes faces that are
        // large at its own scale (i.e. beyond what the finer pass before it handles reliably)
        // and that the finer passes have not found already, so for ordinary group photos the
        // result of the first pass stands.
        private const int PyramidStep = 3;
        private const int MinPyramidLongSide = 200;
        private const float MinCoarseFaceWidth = 64f;

        static public List<Rectangle> Detect(Bitmap bitmap)
        {
            using var full = ToBgrMat(bitmap);

            // All rectangles are collected in full-image coordinates.
            var found = DetectLevel(full);

            int longSide = Math.Max(full.Width, full.Height);
            for (int divisor = PyramidStep; longSide / divisor >= MinPyramidLongSide; divisor *= PyramidStep)
            {
                using var coarse = new Mat();
                CvInvoke.Resize(full, coarse, new Size(Math.Max(1, full.Width / divisor), Math.Max(1, full.Height / divisor)), 0, 0, Inter.Area);
                float scaleX = (float)full.Width / coarse.Width;
                float scaleY = (float)full.Height / coarse.Height;

                foreach (var face in DetectLevel(coarse))
                {
                    if (face.Width < MinCoarseFaceWidth)
                    {
                        continue;
                    }

                    var scaled = new RectangleF(face.X * scaleX, face.Y * scaleY, face.Width * scaleX, face.Height * scaleY);
                    if (!found.Any(f => IsSameFace(f, scaled)))
                    {
                        found.Add(scaled);
                    }
                }
            }

            return found.ConvertAll(Rectangle.Round);
        }

        /// <summary>
        /// FaceDetectorYN.Detect requires a 3-channel BGR Mat. Bitmap.ToMat() mirrors the
        /// source pixel format instead of normalizing it, so e.g. an 8bpp-indexed grayscale
        /// JPEG comes through as a 4-channel (BGRA) Mat and throws "Number of input channels
        /// should be multiple of 3" — convert whatever channel count shows up to BGR first.
        /// </summary>
        private static Mat ToBgrMat(Bitmap bitmap)
        {
            using var rawMat = bitmap.ToMat();
            if (rawMat.NumberOfChannels == 3)
            {
                return rawMat.Clone();
            }

            var conversion = rawMat.NumberOfChannels switch
            {
                1 => ColorConversion.Gray2Bgr,
                4 => ColorConversion.Bgra2Bgr,
                _ => ColorConversion.Bgra2Bgr,
            };

            var bgrMat = new Mat();
            CvInvoke.CvtColor(rawMat, bgrMat, conversion);
            return bgrMat;
        }

        /// <summary>Runs YuNet on one image (3-channel BGR) and returns the face rectangles in its pixels.</summary>
        private static List<RectangleF> DetectLevel(Mat mat)
        {
            // The network is built for a fixed input size, so each level gets its own instance
            // (the model is tiny; creating it is negligible next to the detection itself).
            using var detector = new FaceDetectorYN(ModelPath, string.Empty, mat.Size, ScoreThreshold, NmsThreshold, TopK);
            using var faces = new Mat();
            detector.Detect(mat, faces);

            var result = new List<RectangleF>();
            if (faces.Rows == 0)
            {
                return result;
            }

            var data = (float[,])faces.GetData();
            for (int i = 0; i < faces.Rows; i++)
            {
                result.Add(new RectangleF(data[i, 0], data[i, 1], data[i, 2], data[i, 3]));
            }

            return result;
        }

        /// <summary>Two detections are the same face when they cover most of the smaller one.</summary>
        private static bool IsSameFace(RectangleF a, RectangleF b)
        {
            var overlap = RectangleF.Intersect(a, b);
            if (overlap.IsEmpty)
            {
                return false;
            }

            float smaller = Math.Min(a.Width * a.Height, b.Width * b.Height);
            return smaller > 0 && overlap.Width * overlap.Height > 0.5f * smaller;
        }
    }
}
