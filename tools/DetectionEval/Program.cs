using AutoNumber.Model;
using AutoNumber.ViewModels;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.Globalization;
using System.IO;
using System.Text.Json;

namespace DetectionEval;

/// <summary>
/// Measures the face detection against annotated photos and tries other detector settings.
/// See README.md.
/// </summary>
internal static class Program
{
    private static readonly JsonSerializerOptions Json = new() { WriteIndented = true, PropertyNamingPolicy = JsonNamingPolicy.CamelCase };

    // The app reduces photos above its size limit before detecting; the tool must see the same pixels
    private const long MaxPixels = AppSettings.DefaultMaxImageMegapixels * 1_000_000L;

    [STAThread]
    private static int Main(string[] args)
    {
        CultureInfo.DefaultThreadCurrentCulture = CultureInfo.InvariantCulture;
        CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

        try
        {
            switch (args.FirstOrDefault())
            {
                case "candidates" when args.Length >= 3:
                    Candidates(Path.GetFullPath(args[1]), Path.GetFullPath(args[2]), Option(args, "--score", 0.3f));
                    return 0;
                case "eval" when args.Length >= 3:
                    Eval(Path.GetFullPath(args[1]), Path.GetFullPath(args[2]), args.Contains("--grid"), Option(args, "--only", string.Empty));
                    return 0;
                case "import" when args.Length >= 3:
                    Import(Path.GetFullPath(args[1]), Path.GetFullPath(args[2]));
                    return 0;
                default:
                    Console.WriteLine("""
                        DetectionEval candidates <images> <out> [--score 0.3]   candidates of all passes, for annotating
                        DetectionEval eval <images> <groundtruth> [--grid [--all]] [--only <text>]
                        DetectionEval import <saved _num.jpg> <groundtruth>    ground truth from the numbers of a file saved by AutoNumber
                        """);
                    return 1;
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine(ex);
            return 2;
        }
    }

    private static T Option<T>(string[] args, string name, T fallback)
    {
        var index = Array.IndexOf(args, name);
        return index >= 0 && index + 1 < args.Length
            ? (T)Convert.ChangeType(args[index + 1], typeof(T), CultureInfo.InvariantCulture)
            : fallback;
    }

    private static IEnumerable<string> Images(string folder) =>
        Directory.EnumerateFiles(folder, "*.jpg", SearchOption.AllDirectories)
            .Where(file => !Path.GetFileNameWithoutExtension(file).EndsWith("_num", StringComparison.OrdinalIgnoreCase))
            .OrderBy(Path.GetFileName, StringComparer.OrdinalIgnoreCase);

    /// <summary>The photo as the app would work with it.</summary>
    private static Bitmap Load(string file) =>
        BitmapExtensions.LoadBitmapFromFile(file).ReduceIfOversized(MaxPixels);

    // ---- candidates ---------------------------------------------------------------------

    private sealed record CandidateFile(string Image, int Width, int Height, List<Candidate> Candidates);
    private sealed record Candidate(int Index, float X, float Y, float W, float H, float Score, int Divisor);

    private static void Candidates(string imageFolder, string outFolder, float score)
    {
        Directory.CreateDirectory(outFolder);
        var options = FaceDetectorOptions.Default with { ScoreThreshold = score };

        foreach (var file in Images(imageFolder))
        {
            var name = Path.GetFileNameWithoutExtension(file);
            using var bitmap = Load(file);
            var faces = FaceDetector.DetectCandidates(bitmap, options);

            var candidates = faces
                .Select((face, index) => new Candidate(index, face.Bounds.X, face.Bounds.Y, face.Bounds.Width, face.Bounds.Height, face.Score, face.Divisor))
                .ToList();
            File.WriteAllText(Path.Combine(outFolder, name + ".candidates.json"),
                JsonSerializer.Serialize(new CandidateFile(Path.GetFileName(file), bitmap.Width, bitmap.Height, candidates), Json));

            // The reduced photo, so that annotation works on the pixels the detector saw
            bitmap.Save(Path.Combine(outFolder, name + ".jpg"), ImageFormat.Jpeg);
            Console.WriteLine($"{name}: {bitmap.Width}x{bitmap.Height}, {candidates.Count} candidates, {candidates.Count(c => c.Score >= 0.7f && c.Divisor == 1)} at the app's threshold (first pass)");
        }
    }

    // ---- ground truth -------------------------------------------------------------------

    /// <summary>
    /// The faces of one photo, in pixels of the reduced photo. Kind "center": face centres
    /// with the face size; "label": positions of AutoNumber's numbers, which sit somewhere on
    /// or next to the face, so they are matched more loosely.
    /// </summary>
    private sealed record GroundTruth(string Image, int Width, int Height, string Kind, List<GtFace> Faces, string? Note = null);

    /// <summary>Optional: a face one can argue about (destroyed, turned away, blurred); it counts neither as missed nor as a false detection.</summary>
    private sealed record GtFace(float X, float Y, float Size = 0, bool Optional = false);

    private static GroundTruth? ReadGroundTruth(string gtFolder, string imageFile)
    {
        var path = Path.Combine(gtFolder, Path.GetFileNameWithoutExtension(imageFile) + ".json");
        return File.Exists(path) ? JsonSerializer.Deserialize<GroundTruth>(File.ReadAllText(path), Json) : null;
    }

    private static void Import(string savedFile, string gtFolder)
    {
        var json = AppSegmentIO.ReadMetadataJson(File.ReadAllBytes(savedFile))
            ?? throw new InvalidOperationException("No AutoNumber metadata in " + savedFile);
        using var doc = JsonDocument.Parse(json);
        var root = doc.RootElement;

        var faces = root.GetProperty("Persons").EnumerateArray()
            .Select(person => person.GetProperty("Label"))
            .Select(label => new GtFace(label.GetProperty("CenterX").GetSingle(), label.GetProperty("CenterY").GetSingle()))
            .ToList();

        var name = Path.GetFileNameWithoutExtension(savedFile);
        if (name.EndsWith("_num", StringComparison.OrdinalIgnoreCase))
        {
            name = name[..^4];
        }

        int width = 0, height = 0;
        if (root.TryGetProperty("ImageWidth", out var w) && root.TryGetProperty("ImageHeight", out var h))
        {
            width = w.GetInt32();
            height = h.GetInt32();
        }

        Directory.CreateDirectory(gtFolder);
        var target = Path.Combine(gtFolder, name + ".json");
        File.WriteAllText(target, JsonSerializer.Serialize(new GroundTruth(name + ".jpg", width, height, "label", faces), Json));
        Console.WriteLine($"{target}: {faces.Count} faces");
    }

    // ---- eval ---------------------------------------------------------------------------

    private sealed record Counts(int Hit, int Missed, int False)
    {
        public double Recall => Hit + Missed == 0 ? 1 : (double)Hit / (Hit + Missed);
        public double Precision => Hit + False == 0 ? 1 : (double)Hit / (Hit + False);
        public double F1 => Precision + Recall == 0 ? 0 : 2 * Precision * Recall / (Precision + Recall);
        public static Counts operator +(Counts a, Counts b) => new(a.Hit + b.Hit, a.Missed + b.Missed, a.False + b.False);
    }

    /// <summary>
    /// Pairs faces and detections one to one. A detection can stand for a face whose point
    /// lies in its rectangle, widened by a share of its size (more for label positions).
    /// </summary>
    private static Counts Match(GroundTruth gt, IReadOnlyList<ScoredFace> detections)
    {
        var margin = gt.Kind == "label" ? 0.75f : 0.15f;
        var pairs = new List<(float Distance, int Face, int Detection)>();

        for (var d = 0; d < detections.Count; d++)
        {
            var box = detections[d].Bounds;
            var wide = RectangleF.Inflate(box, box.Width * margin, box.Height * margin);
            for (var f = 0; f < gt.Faces.Count; f++)
            {
                var face = gt.Faces[f];
                if (wide.Contains(face.X, face.Y))
                {
                    var dx = (face.X - (box.X + box.Width / 2)) / box.Width;
                    var dy = (face.Y - (box.Y + box.Height / 2)) / box.Height;
                    pairs.Add((dx * dx + dy * dy, f, d));
                }
            }
        }

        var usedFaces = new HashSet<int>();
        var usedDetections = new HashSet<int>();
        var falseDetections = detections.Count;
        var required = gt.Faces.Count(face => !face.Optional);
        var hit = 0;
        foreach (var (_, face, detection) in pairs.OrderBy(pair => pair.Distance))
        {
            if (!usedFaces.Contains(face) && !usedDetections.Contains(detection))
            {
                usedFaces.Add(face);
                usedDetections.Add(detection);
                falseDetections--;
                if (!gt.Faces[face].Optional)
                {
                    hit++;
                }
            }
        }

        return new Counts(hit, required - hit, falseDetections);
    }

    private static void Eval(string imageFolder, string gtFolder, bool grid, string only)
    {
        var args = Environment.GetCommandLineArgs();
        var photos = Images(imageFolder)
            .Where(file => only.Length == 0 || Path.GetFileName(file).Contains(only, StringComparison.OrdinalIgnoreCase))
            .Select(file => (File: file, Gt: ReadGroundTruth(gtFolder, file)))
            .Where(photo => photo.Gt is not null)
            .Select(photo => (photo.File, Gt: photo.Gt!))
            .ToList();

        if (photos.Count == 0)
        {
            Console.WriteLine("No photos with ground truth.");
            return;
        }

        float[] scores = grid ? [0.3f, 0.4f, 0.5f, 0.6f, 0.7f, 0.8f, 0.9f] : [FaceDetectorOptions.Default.ScoreThreshold];
        float[] nmsValues = grid ? [0.2f, 0.3f, 0.45f] : [FaceDetectorOptions.Default.NmsThreshold];
        int[] steps = grid ? [2, 3] : [FaceDetectorOptions.Default.PyramidStep];
        float[] coarseWidths = grid ? [32f, 48f, 64f, 96f] : [FaceDetectorOptions.Default.MinCoarseFaceWidth];

        var results = new Dictionary<FaceDetectorOptions, Counts[]>();
        var watch = Stopwatch.StartNew();

        for (var p = 0; p < photos.Count; p++)
        {
            using var bitmap = Load(photos[p].File);
            foreach (var nms in nmsValues)
            foreach (var step in steps)
            {
                // The slow part runs once per photo, overlap threshold and pyramid step;
                // score and coarse width only decide what Merge keeps
                var detect = FaceDetectorOptions.Default with { ScoreThreshold = scores.Min(), NmsThreshold = nms, PyramidStep = step };
                var candidates = FaceDetector.DetectCandidates(bitmap, detect);

                foreach (var score in scores)
                foreach (var coarseWidth in coarseWidths)
                {
                    var options = detect with { ScoreThreshold = score, MinCoarseFaceWidth = coarseWidth };
                    if (!results.TryGetValue(options, out var perPhoto))
                    {
                        results[options] = perPhoto = new Counts[photos.Count];
                    }

                    perPhoto[p] = Match(photos[p].Gt, FaceDetector.Merge(candidates, options));
                }
            }

            Console.Error.WriteLine($"  {Path.GetFileName(photos[p].File)} done ({watch.Elapsed.TotalSeconds:0} s)");
        }

        var current = FaceDetectorOptions.Default;
        var ranked = results
            .Select(result => (Options: result.Key, PerPhoto: result.Value, Total: result.Value.Aggregate((a, b) => a + b)))
            .OrderByDescending(result => result.Total.F1)
            .ThenBy(result => result.Total.Missed + result.Total.False)
            .ToList();

        Console.WriteLine($"{photos.Count} photos, {photos.Sum(photo => photo.Gt.Faces.Count(face => !face.Optional))} faces");
        Console.WriteLine();
        Console.WriteLine("score  nms  step coarse |  hit missed false | recall  prec    F1");
        foreach (var (options, _, total) in ranked.Take(!grid ? 1 : args.Contains("--all") ? ranked.Count : 15).Concat(ranked.Where(result => result.Options == current && grid)))
        {
            Console.WriteLine($"{options.ScoreThreshold,5:0.00} {options.NmsThreshold,5:0.00} {options.PyramidStep,4} {options.MinCoarseFaceWidth,6:0} | {total.Hit,4} {total.Missed,6} {total.False,5} | {total.Recall,6:0.000} {total.Precision,5:0.000} {total.F1,5:0.000}{(options == current ? "   <- app" : string.Empty)}");
        }

        void PerPhoto(string title, FaceDetectorOptions options)
        {
            Console.WriteLine();
            Console.WriteLine($"{title}: score {options.ScoreThreshold:0.00}, nms {options.NmsThreshold:0.00}, step {options.PyramidStep}, coarse {options.MinCoarseFaceWidth:0}");
            var perPhoto = results[options];
            for (var p = 0; p < photos.Count; p++)
            {
                Console.WriteLine($"  {Path.GetFileNameWithoutExtension(photos[p].File),-34} faces {photos[p].Gt.Faces.Count(face => !face.Optional),4}  hit {perPhoto[p].Hit,4}  missed {perPhoto[p].Missed,3}  false {perPhoto[p].False,3}");
            }
        }

        PerPhoto("App settings", current);
        if (grid && ranked[0].Options != current)
        {
            PerPhoto("Best", ranked[0].Options);
        }
    }
}
