using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System.IO;
using System.Text;
using System.Text.Json;

namespace AutoNumber.Cli;

/// <summary>
/// autonum: reads and, if allowed, changes images saved by AutoNumber, as a command-line tool and as an MCP server
/// for AI assistants ("autonum mcp"). Experimental.
/// </summary>
internal static class Program
{
    private const string usage = """
        autonum - read and change images saved by AutoNumber (experimental)

          autonum list <folder> [--recursive] [--name <text>] [--compact] [--positions]
              Lists the numbered images of a folder as JSON: title, description, image ID, numbers and names.
              --name       only images with a person whose name contains <text>
              --compact    only persons with a name; the other numbers as a plain list
              --positions  add the position of each number in the photo

          autonum show <file> --out <picture.jpg> [--highlight 3,12] [--crop] [--margin 7] [--photo-only] [--max-size 1600]
              Writes a view of one numbered image, optionally with numbers marked by a red ring.
              --crop        cut down to the highlighted numbers, --margin = room around them in number diameters
              --photo-only  without the title and the names list of a saved JPG
              An existing file is not overwritten.

          autonum find <folder> <name> [--no-recursive]
              Finds persons by name (and details) in the numbered images of a folder; umlauts, case and word order do not matter.

          autonum set-names <file> "7=Anna Huber" "12=" [--apply]
              Sets names in a saved file (empty = remove the name). Without --apply it only shows what
              would change. The file is redrawn as the app would save it; the previous state is kept in
              the subfolder AutoNumber-Sicherung.

          autonum set-details <file> "7.birthDate=2.3.1854" "7.birthPlace=Ingolstadt" "7.note=" [--apply]
              Sets details of persons (empty = remove). Fields: birthDate, birthPlace, deathDate, deathPlace,
              note, reference, name. Same preview and backup as set-names.

          autonum set-text <file> [--title "<text>"] [--description "<text>"] [--apply]
              Sets title and/or description of a saved file (empty = remove). Same preview and backup as set-names.

          autonum restore <file> [--backup <name>] [--apply]
              Lists the kept earlier states of a file; with --apply puts the newest (or the named one) back.

          autonum mcp [--write] [<picture folder> ...]
              Runs as an MCP server on stdin/stdout for AI assistants. With picture folders the assistant
              can name folders relative to them and the server reads nothing outside.
              --write  allows the assistant to change names, details, title and description; without it the server only reads.
        """;

    private static async Task<int> Main(string[] args)
    {
        try
        {
            switch (args.FirstOrDefault()?.ToLowerInvariant())
            {
                case "mcp":
                    await runMcpServer(args[1..]);
                    return 0;

                case "list" when args.Length >= 2:
                    Console.OutputEncoding = Encoding.UTF8;
                    var listing = Catalog.List(args[1], hasFlag(args, "--recursive"), option(args, "--name"), hasFlag(args, "--compact"), hasFlag(args, "--positions"));
                    Console.WriteLine(JsonSerializer.Serialize(listing, Catalog.Json));
                    return 0;

                case "find" when args.Length >= 3:
                    Console.OutputEncoding = Encoding.UTF8;
                    var found = Catalog.Find([Path.GetFullPath(args[1])], !hasFlag(args, "--no-recursive"), args[2]);
                    Console.WriteLine(JsonSerializer.Serialize(found, Catalog.Json));
                    return 0;

                case "set-names" when args.Length >= 3:
                    // autonum set-names <file> "7=Anna Huber" "12=" [--apply]
                    Console.OutputEncoding = Encoding.UTF8;
                    var entries = args[2..].Where(a => a.Contains('=')).Select(a => a.Split('=', 2))
                        .Select(parts => new NameEntry(int.Parse(parts[0].Trim()), parts[1])).ToList();
                    // set-names always leaves the previous state in AutoNumber-Sicherung; "autonum restore <file> [--apply]" brings it back
                    var change = await HeadlessEditor.SetNames(Path.GetFullPath(args[1]), entries, hasFlag(args, "--apply"));
                    Console.WriteLine(JsonSerializer.Serialize(change, Catalog.Json));
                    return 0;

                case "set-details" when args.Length >= 3:
                    // autonum set-details <file> "7.birthDate=2.3.1854" "7.note=" [--apply]
                    Console.OutputEncoding = Encoding.UTF8;
                    var details = await HeadlessEditor.SetDetails(Path.GetFullPath(args[1]), parseDetails(args[2..]), hasFlag(args, "--apply"));
                    Console.WriteLine(JsonSerializer.Serialize(details, Catalog.Json));
                    return 0;

                case "set-text" when args.Length >= 3:
                    // autonum set-text <file> [--title "..."] [--description "..."] [--apply]
                    Console.OutputEncoding = Encoding.UTF8;
                    var texts = await HeadlessEditor.SetTexts(Path.GetFullPath(args[1]), option(args, "--title"), option(args, "--description"), null, null, hasFlag(args, "--apply"));
                    Console.WriteLine(JsonSerializer.Serialize(texts, Catalog.Json));
                    return 0;

                case "restore" when args.Length >= 2:
                    Console.OutputEncoding = Encoding.UTF8;
                    var restored = await HeadlessEditor.RestoreBackup(Path.GetFullPath(args[1]), option(args, "--backup"), hasFlag(args, "--apply"));
                    Console.WriteLine(JsonSerializer.Serialize(restored, Catalog.Json));
                    return 0;

                case "diag" when args.Length >= 2:
                    // Technical fields of the saved data, for finding out why a file is read wrongly. No names.
                    Console.OutputEncoding = Encoding.UTF8;
                    foreach (var path in Directory.EnumerateFiles(Path.GetFullPath(args[1]), "*", new EnumerationOptions { RecurseSubdirectories = true, IgnoreInaccessible = true }).Where(NumberedImage.IsCandidate))
                    {
                        if (NumberedImage.TryRead(path) is { } image)
                        {
                            Console.WriteLine(image.Diagnostics());
                        }
                    }

                    return 0;

                case "show" when args.Length >= 2:
                    Console.OutputEncoding = Encoding.UTF8;
                    return await show(args);

                default:
                    Console.WriteLine(usage);
                    return args.Length == 0 ? 0 : 2;
            }
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or InvalidDataException or ArgumentException or FormatException)
        {
            Console.Error.WriteLine("Error: " + ex.Message);
            return 1;
        }
    }

    /// <summary>"7.birthDate=2.3.1854" "7.note=" ... as one entry per number.</summary>
    private static List<DetailEntry> parseDetails(IEnumerable<string> args)
    {
        var entries = new Dictionary<int, DetailEntry>();
        foreach (var parts in args.Where(a => a.Contains('=')).Select(a => a.Split('=', 2)))
        {
            var key = parts[0].Split('.', 2);
            if (key.Length != 2 || !int.TryParse(key[0].Trim(), out int number))
            {
                throw new ArgumentException($"\"{parts[0]}\": write <number>.<field>=<text>, e.g. 7.birthDate=1854.");
            }

            var entry = entries.GetValueOrDefault(number) ?? new DetailEntry(number);
            string text = parts[1];
            entries[number] = key[1].Trim().ToLowerInvariant() switch
            {
                "name" => entry with { Name = text },
                "birthdate" => entry with { BirthDate = text },
                "birthplace" => entry with { BirthPlace = text },
                "deathdate" => entry with { DeathDate = text },
                "deathplace" => entry with { DeathPlace = text },
                "note" => entry with { Note = text },
                "reference" => entry with { Reference = text },
                _ => throw new ArgumentException($"Unknown field \"{key[1]}\". Fields: birthDate, birthPlace, deathDate, deathPlace, note, reference, name."),
            };
        }

        return [.. entries.Values];
    }

    private static async Task<int> show(string[] args)
    {
        var output = option(args, "--out") ?? throw new ArgumentException("show needs --out <picture.jpg>");
        output = Path.GetFullPath(output);
        if (File.Exists(output))
        {
            throw new IOException($"{output} exists already; choose another name.");
        }

        var highlight = (option(args, "--highlight") ?? string.Empty)
            .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Select(int.Parse)
            .ToArray();
        int maxSide = option(args, "--max-size") is string size ? Math.Clamp(int.Parse(size), 400, 12000) : PictureRenderer.DefaultMaxSide;

        var options = new RenderOptions
        {
            Highlight = highlight,
            Crop = hasFlag(args, "--crop"),
            PhotoOnly = hasFlag(args, "--photo-only"),
            MaxSide = maxSide,
            CropMargin = option(args, "--margin") is string margin ? double.Parse(margin, System.Globalization.CultureInfo.InvariantCulture) : PictureRenderer.DefaultCropMargin,
        };
        var picture = await HeadlessEditor.Show(Catalog.Read(args[1]).Path, source => PictureRenderer.Render(source, options));
        File.WriteAllBytes(output, picture.JpegBytes);

        Console.WriteLine($"{output}  {picture.Width}x{picture.Height}");
        if (picture.NotFound.Count > 0)
        {
            Console.WriteLine("Not in the image: " + string.Join(", ", picture.NotFound));
        }

        return 0;
    }

    private static async Task runMcpServer(string[] args)
    {
        // Everything after "mcp" is a picture folder; a chat app passes one argument per folder
        PictureFolders.Configure(args);
        var builder = Host.CreateApplicationBuilder([]);
        // stdout carries the protocol; everything else has to go to stderr
        builder.Logging.ClearProviders();
        builder.Logging.AddConsole(o => o.LogToStandardErrorThreshold = LogLevel.Trace);
        builder.Logging.SetMinimumLevel(LogLevel.Warning);

        builder.Services
            .AddMcpServer(o =>
            {
                o.ServerInfo = new() { Name = "AutoNumber", Version = typeof(Program).Assembly.GetName().Version?.ToString(3) ?? "0" };
                o.ServerInstructions = McpTools.ServerInstructions;
            })
            .WithStdioServerTransport()
            .WithToolsFromAssembly()
            .WithPromptsFromAssembly();

        await builder.Build().RunAsync();
    }

    private static bool hasFlag(string[] args, string name) => args.Contains(name, StringComparer.OrdinalIgnoreCase);

    private static string? option(string[] args, string name)
    {
        int index = Array.FindIndex(args, a => a.Equals(name, StringComparison.OrdinalIgnoreCase));
        return index >= 0 && index + 1 < args.Length ? args[index + 1] : null;
    }
}
