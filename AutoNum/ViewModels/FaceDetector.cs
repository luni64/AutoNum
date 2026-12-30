using System.Drawing;
using System.Drawing.Imaging;
using Cv = OpenCvSharp;

namespace AutoNumber.ViewModels
{
    /// <summary>
    /// The tunable values of the face detection. <see cref="Default"/> is what the app uses;
    /// tools/DetectionEval tries others against the annotated test photos.
    /// </summary>
    public sealed record FaceDetectorOptions
    {
        /// <summary>YuNet: lowest confidence that counts as a face.</summary>
        public float ScoreThreshold { get; init; } = 0.7f;

        /// <summary>YuNet: overlap (IoU) above which the weaker of two detections is dropped.</summary>
        public float NmsThreshold { get; init; } = 0.3f;

        /// <summary>Each further pass runs on a copy shrunk by this factor.</summary>
        public int PyramidStep { get; init; } = 3;

        /// <summary>No pass on copies whose long side is below this.</summary>
        public int MinPyramidLongSide { get; init; } = 200;

        /// <summary>A coarse pass only contributes faces at least this wide at its own scale.</summary>
        public float MinCoarseFaceWidth { get; init; } = 64f;

        public static FaceDetectorOptions Default { get; } = new();
    }

    /// <summary>A detection in full-image pixels, with YuNet's confidence and the shrink factor of the pass that found it (1 = full size).</summary>
    public readonly record struct ScoredFace(RectangleF Bounds, float Score, int Divisor);

    public static class FaceDetector
    {
        private const string ModelPath = "Classifiers/face_detection_yunet_2023mar.onnx";
        private const int TopK = 5000;

        // YuNet only finds faces up to a few hundred pixels wide, so one pass at full size
        // misses the faces of a close-up portrait entirely. Further passes on copies shrunk by
        // PyramidStep each time pick those up. A coarse pass only contributes faces that are
        // large at its own scale (i.e. beyond what the finer pass before it handles reliably)
        // and that the finer passes have not found already, so for ordinary group photos the
        // result of the first pass stands.

        static public List<Rectangle> Detect(Bitmap bitmap) => Detect(bitmap, FaceDetectorOptions.Default);

        static public List<Rectangle> Detect(Bitmap bitmap, FaceDetectorOptions options) =>
            Merge(DetectCandidates(bitmap, options), options).ConvertAll(face => Rectangle.Round(face.Bounds));

        /// <summary>
        /// Everything the passes report at the options' score threshold, finest pass first,
        /// before <see cref="Merge"/> decides which of them count.
        /// </summary>
        static public List<ScoredFace> DetectCandidates(Bitmap bitmap, FaceDetectorOptions options)
        {
            using var full = ToBgrMat(bitmap);

            // All rectangles are collected in full-image coordinates.
            var found = DetectLevel(full, options).ConvertAll(face => new ScoredFace(face.Bounds, face.Score, 1));

            int step = Math.Max(2, options.PyramidStep);
            int longSide = Math.Max(full.Width, full.Height);
            for (int divisor = step; longSide / divisor >= options.MinPyramidLongSide; divisor *= step)
            {
                using var coarse = new Cv.Mat();
                Cv.Cv2.Resize(full, coarse, new Cv.Size(Math.Max(1, full.Width / divisor), Math.Max(1, full.Height / divisor)), 0, 0, Cv.InterpolationFlags.Area);
                float scaleX = (float)full.Width / coarse.Width;
                float scaleY = (float)full.Height / coarse.Height;

                foreach (var (face, score) in DetectLevel(coarse, options))
                {
                    found.Add(new ScoredFace(new RectangleF(face.X * scaleX, face.Y * scaleY, face.Width * scaleX, face.Height * scaleY), score, divisor));
                }
            }

            return found;
        }

        /// <summary>
        /// Picks the faces out of the candidates of all passes: those of the full-size pass, plus
        /// from each coarser pass the ones that are large at its scale and not found already.
        /// Candidates below the options' score threshold are ignored, so one low-threshold
        /// <see cref="DetectCandidates"/> run can be merged at several thresholds.
        /// </summary>
        static public List<ScoredFace> Merge(IEnumerable<ScoredFace> candidates, FaceDetectorOptions options)
        {
            var found = new List<ScoredFace>();
            foreach (var face in candidates.Where(face => face.Score >= options.ScoreThreshold).OrderBy(face => face.Divisor))
            {
                if (face.Divisor == 1)
                {
                    found.Add(face);
                    continue;
                }

                // Divisor is the nominal shrink factor; the width at the coarse scale within rounding
                if (face.Bounds.Width / face.Divisor < options.MinCoarseFaceWidth)
                {
                    continue;
                }

                if (!found.Any(f => IsSameFace(f.Bounds, face.Bounds)))
                {
                    found.Add(face);
                }
            }

            return found;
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
        private static List<(RectangleF Bounds, float Score)> DetectLevel(Cv.Mat mat, FaceDetectorOptions options)
        {
            // The network is built for a fixed input size, so each level gets its own instance
            // (the model is tiny; creating it is negligible next to the detection itself).
            // Started from Explorer, the current directory can be any folder. An absolute model path
            // is no way out: OpenCV fails on characters outside the system's code page.
            Environment.CurrentDirectory = AppContext.BaseDirectory;
            using var detector = Cv.FaceDetectorYN.Create(ModelPath, string.Empty, mat.Size(), options.ScoreThreshold, options.NmsThreshold, TopK);
            using var faces = new Cv.Mat();
            detector.Detect(mat, faces);

            // One row per face: x, y, width, height, five landmarks (ten columns), score
            var result = new List<(RectangleF, float)>();
            int rows = faces.Rows;
            for (int i = 0; i < rows; i++)
            {
                result.Add((
                    new RectangleF(faces.At<float>(i, 0), faces.At<float>(i, 1), faces.At<float>(i, 2), faces.At<float>(i, 3)),
                    faces.At<float>(i, 14)));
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
