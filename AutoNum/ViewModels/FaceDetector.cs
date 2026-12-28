using System.Drawing;
using System.Drawing.Imaging;
using Cv = OpenCvSharp;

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
                using var coarse = new Cv.Mat();
                Cv.Cv2.Resize(full, coarse, new Cv.Size(Math.Max(1, full.Width / divisor), Math.Max(1, full.Height / divisor)), 0, 0, Cv.InterpolationFlags.Area);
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
        /// Copies the bitmap into the 3-channel BGR Mat that FaceDetectorYN.Detect requires.
        /// Asking LockBits for 24bpp makes GDI+ normalize every source format (indexed, gray,
        /// 32bpp, ...), and GDI+'s 24bpp layout is BGR already.
        /// </summary>
        private static Cv.Mat ToBgrMat(Bitmap bitmap)
        {
            var data = bitmap.LockBits(new Rectangle(0, 0, bitmap.Width, bitmap.Height), ImageLockMode.ReadOnly, PixelFormat.Format24bppRgb);
            try
            {
                using var view = Cv.Mat.FromPixelData(data.Height, data.Width, Cv.MatType.CV_8UC3, data.Scan0, data.Stride);
                return view.Clone();
            }
            finally
            {
                bitmap.UnlockBits(data);
            }
        }

        /// <summary>Runs YuNet on one image (3-channel BGR) and returns the face rectangles in its pixels.</summary>
        private static List<RectangleF> DetectLevel(Cv.Mat mat)
        {
            // The network is built for a fixed input size, so each level gets its own instance
            // (the model is tiny; creating it is negligible next to the detection itself).
            // Started from Explorer, the current directory can be any folder. An absolute model path
            // is no way out: OpenCV fails on characters outside the system's code page.
            Environment.CurrentDirectory = AppContext.BaseDirectory;
            using var detector = Cv.FaceDetectorYN.Create(ModelPath, string.Empty, mat.Size(), ScoreThreshold, NmsThreshold, TopK);
            using var faces = new Cv.Mat();
            detector.Detect(mat, faces);

            // One row per face; the first four columns are x, y, width, height
            var result = new List<RectangleF>();
            int rows = faces.Rows;
            for (int i = 0; i < rows; i++)
            {
                result.Add(new RectangleF(faces.At<float>(i, 0), faces.At<float>(i, 1), faces.At<float>(i, 2), faces.At<float>(i, 3)));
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
