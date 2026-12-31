using ModelContextProtocol;
using ModelContextProtocol.Protocol;
using ModelContextProtocol.Server;
using System.ComponentModel;
using System.IO;
using System.Text.Json;

namespace AutoNumber.Cli;

/// <summary>
/// The tools an AI assistant sees. All read-only except set_names, set_person_details, set_title_description and restore_backup, which only work when the user
/// switched writing on (<see cref="PictureFolders.WriteAllowed"/>).
/// </summary>
[McpServerToolType]
public static class McpTools
{
    /// <summary>
    /// Sent once when a client connects. Not every client hands this to its model, so what an
    /// assistant must know to use a tool correctly is repeated in the tool descriptions.
    /// </summary>
    public const string BaseInstructions =
        "AutoNumber is a Windows app that numbers the people in group photos and stores their names in the saved "
        + "JPG or PDF. This server reads those files; the app need not be running. To number a photo, renumber, move "
        + "numbers or change how the picture is laid out, the user has to use the AutoNumber app "
        + "(https://autonumber.niggl-schlagbauer.de/). If no folder is given, ask for one. Start with "
        + "list_numbered_images, then use show_numbered_image to show where someone stands.\n"
        + "Reading the data: an empty name means the person is not identified yet. Names are free text; they may "
        + "contain notes, birth names or references to other numbers of the same picture, and the same person can be "
        + "spelled differently from photo to photo. A person can carry details that identify it in the sources: "
        + "birthDate, birthPlace, deathDate, deathPlace, note (free text, e.g. \"Sohn des Joseph Müller *1799\") and "
        + "reference (the person's ID in the user's family tree program, never printed). Dates are free text as the "
        + "user typed them (\"2.3.1854\", \"um 1854\", \"vor 1860\"); a field that is not filled in is left out. "
        + "Two persons with the same name but different details are different people. 'row' is the row of the group as the picture's names list prints "
        + "it; 'rowOrder' says whether row 1 is the back row (topToBottom), the front row (bottomToTop) or a group "
        + "the user defined by hand (groups). Row 0 with rowOrder 'none' means the picture is not divided into rows; "
        + "it says nothing about where the person stands.\n"
        + "Several files can be versions of the same photo (a JPG and a PDF, or copies): the same photoId proves it; "
        + "in older files without photoId the same sourcePhoto, title or list of names points to that. Do not count them as separate photos, and note that their numbers can differ.";

    /// <summary>The instructions plus the picture folders set up for this run.</summary>
    public static string ServerInstructions => BaseInstructions + "\n" + (PictureFolders.WriteAllowed
        ? "Names can be changed with set_names, a person's details (and name) with set_person_details, title and description with "
            + "set_title_description (undo: restore_backup); nothing else can be changed. "
            + "Always call them first without apply, show the user the old and new texts, and apply only after they agreed. "
            + "Never change anything on your own initiative, and do not 'correct' spellings unasked: these are the user's family records. "
            + "Enter only details that come from the user or from a source the user gave you (their family tree, a document), "
            + "never a guess; if a date is uncertain, write it as uncertain (\"um 1854\")."
        : "The server is read-only: names, details, title and description can only be changed in the app, unless the user switches on "
            + "\"Änderungen erlauben\" in the extension's settings.")
        + folderInstructions;

    private static string folderInstructions => PictureFolders.Roots.Count == 0
        ? string.Empty
        : "\nPicture folders set up by the user: " + string.Join("; ", PictureFolders.Roots)
            + ". Folders and files can be named relative to them (e.g. \"Beck\"); without a folder all of them are meant. "
            + "list_picture_folders shows their subfolders. Nothing outside these folders can be read. "
            + "To find a person by name use find_person.";

    private const string readOnlyNote =
        " This tool only reads; the AutoNumber app need not be running.";

    /// <summary>A long page (photo plus a long names list) leaves little of the picture for the photo.</summary>
    private static string? smallPhotoHint(RenderedPicture picture, RenderOptions options)
    {
        if (options.PhotoOnly || options.Crop || picture.Photo.Width <= 0)
        {
            return null;
        }

        // Compared with what photoOnly would give at the same size
        double alone = Math.Min(1.0, (double)options.MaxSide / Math.Max(picture.Photo.Width, picture.Photo.Height));
        return picture.Scale < alone * 0.6
            ? $"Title and names list take up much of this picture, so the photo is only about {(int)(picture.Photo.Width * picture.Scale)} pixels wide here. To look at faces use photoOnly=true or crop."
            : null;
    }

    [McpServerTool(Name = "restore_backup", ReadOnly = false, Destructive = false, Idempotent = false, OpenWorld = false, Title = "Undo a change to a numbered image")]
    [Description("Undoes a change this server made to a file: lists the earlier states kept in 'AutoNumber-Sicherung' (newest "
        + "first, with the time they were replaced and how many persons are named in them) and, with apply=true, puts one "
        + "back in place of the file. Without 'backup' that is the newest one, i.e. the state before the last change. The "
        + "current state is kept as a backup first, so this can be undone too. Call it without apply first and tell the "
        + "user what would come back. Only works if the user switched on changing names in the server's settings.")]
    public static async Task<string> RestoreBackup(
        [Description("The JPG or PDF to bring back to an earlier state: full path or relative to the picture folders.")] string file,
        [Description("Optional: which backup to restore, as listed ('backup'). Default: the newest.")] string? backup = null,
        [Description("False (default): only list the backups. True: restore.")] bool apply = false)
    {
        try
        {
            if (apply && !PictureFolders.WriteAllowed)
            {
                throw new UnauthorizedAccessException("Changing files is switched off. The user can switch on \"Änderungen erlauben\" in the settings of the AutoNumber extension.");
            }

            var result = await HeadlessEditor.RestoreBackup(PictureFolders.ResolveFile(file), backup, apply);
            return JsonSerializer.Serialize(result, Catalog.Json);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or InvalidDataException or ArgumentException or InvalidOperationException)
        {
            throw new McpException(ex.Message);
        }
    }

    [McpServerTool(Name = "set_names", ReadOnly = false, Destructive = false, Idempotent = true, OpenWorld = false, Title = "Set names in a numbered image")]
    [Description("Sets or removes the names of numbers in one image saved by AutoNumber and saves the file as the app would: "
        + "the names list in the picture is redrawn and the embedded data updated. Numbers, positions, title and formatting "
        + "stay (title and description: set_title_description; details of a person, also together with the name: set_person_details). Like a save in the app it brings the file to the current format: a file without 'photoId' gets one, and "
        + "the picture of a file from an older version is laid out by today's rules, so its size can change. Without 'apply' it only returns the changes (old and new name per number) and writes nothing: "
        + "always do that first, show the user the changes, and call again with apply=true only after they agreed. "
        + "Give only the numbers to change; an empty name removes the name. The file as it was before is kept as a backup in "
        + "the subfolder 'AutoNumber-Sicherung' and can be brought back with restore_backup. Give 'oldName' per number "
        + "(the name from the preview) when applying: the server then refuses if the file changed in between. A JPG is compressed anew on every save, so collect the names of one "
        + "picture into one call. Fails if a number is not in the picture, if the file is open in the AutoNumber app, or "
        + "if the user has not switched on changing names in the server's settings. Versions of the same photo (JPG and "
        + "PDF) are separate files: changing one does not change the other, and their numbers can differ.")]
    public static async Task<string> SetNames(
        [Description("The JPG or PDF to change: the full path as returned by list_numbered_images or find_person, "
            + "or a path relative to the picture folders set up for the server.")] string file,
        [Description("The names to set, e.g. [{\"number\": 7, \"name\": \"Anna Huber\", \"oldName\": \"\"}, {\"number\": 12, \"name\": \"\", \"oldName\": \"Josef Maier\"}]. "
            + "'oldName' is optional: the name as it is now; if the file says something else, nothing is written.")] NameEntry[] names,
        [Description("False (default): preview only, nothing is written. True: write the file.")] bool apply = false)
    {
        try
        {
            if (apply && !PictureFolders.WriteAllowed)
            {
                throw new UnauthorizedAccessException("Changing names is switched off. The user can switch on \"Änderungen erlauben\" "
                    + "in the settings of the AutoNumber extension (or start the server with --write). Until then names can only be changed in the app.");
            }

            var result = await HeadlessEditor.SetNames(PictureFolders.ResolveFile(file), names ?? [], apply);
            return JsonSerializer.Serialize(result, Catalog.Json);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or InvalidDataException or ArgumentException or InvalidOperationException or NotSupportedException)
        {
            throw new McpException(ex.Message);
        }
    }

    [McpServerTool(Name = "set_person_details", ReadOnly = false, Destructive = false, Idempotent = true, OpenWorld = false, Title = "Set details of persons in a numbered image")]
    [Description("Sets the details of persons in one image saved by AutoNumber, so that later generations can find them in "
        + "the sources: birthDate, birthPlace, deathDate, deathPlace, note (free text, e.g. \"Sohn des Joseph Müller *1799\") "
        + "and reference (the person's ID in the user's family tree program; never printed). Dates are free text; write "
        + "them the way the user's records do (\"2.3.1854\", \"1854\", \"um 1854\", \"vor 1860\"). Per number give only the "
        + "fields to change: a field left out stays as it is, an empty text removes it. 'name' can be given as well, so "
        + "that a person's name and details go into one save. Works like set_names: the file is saved as the app would "
        + "(names list redrawn, embedded data updated); without 'apply' it only returns the changes, so always do that "
        + "first, show the user old and new values, and apply only after they agreed; the earlier state is kept in "
        + "'AutoNumber-Sicherung' (undo: restore_backup). 'namesList' in the result shows how the changed persons are "
        + "printed in the picture: how much of the details the names list prints (only the name, the years as in "
        + "\"Hans Müller (*1854–1920)\", or all details) is the picture's own setting, which this server does not change; "
        + "the result says so when details are saved but not printed. Give 'old' per number (the values from the preview) "
        + "when applying: the server then refuses if the file changed in between. A JPG is compressed anew on every "
        + "save, so collect all changes of one picture into one call. Enter only what the user or their sources say, never "
        + "a guess. Fails if a number is not in the picture, if the file is open in the AutoNumber app, or if the user "
        + "has not switched on changes in the server's settings.")]
    public static async Task<string> SetPersonDetails(
        [Description("The JPG or PDF to change: the full path as returned by list_numbered_images or find_person, "
            + "or a path relative to the picture folders set up for the server.")] string file,
        [Description("The details to set, e.g. [{\"number\": 7, \"birthDate\": \"2.3.1854\", \"birthPlace\": \"Ingolstadt\", "
            + "\"deathDate\": \"um 1920\", \"note\": \"Sohn des Joseph Müller *1799\", \"reference\": \"I1234\", "
            + "\"old\": {\"birthDate\": \"\"}}]. Fields: name, birthDate, birthPlace, deathDate, deathPlace, note, reference. "
            + "'old' is optional: the values as they are now (any of the same fields); if the file says something else, nothing is written.")] DetailEntry[] details,
        [Description("False (default): preview only, nothing is written. True: write the file.")] bool apply = false)
    {
        try
        {
            if (apply && !PictureFolders.WriteAllowed)
            {
                throw new UnauthorizedAccessException("Changing files is switched off. The user can switch on \"Änderungen erlauben\" "
                    + "in the settings of the AutoNumber extension (or start the server with --write). Until then details can only be entered in the app.");
            }

            var result = await HeadlessEditor.SetDetails(PictureFolders.ResolveFile(file), details ?? [], apply);
            return JsonSerializer.Serialize(result, Catalog.Json);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or InvalidDataException or ArgumentException or InvalidOperationException or NotSupportedException)
        {
            throw new McpException(ex.Message);
        }
    }

    [McpServerTool(Name = "set_title_description", ReadOnly = false, Destructive = false, Idempotent = true, OpenWorld = false, Title = "Set title and description of a numbered image")]
    [Description("Sets the title and/or the description of one image saved by AutoNumber and saves the file as the app would: "
        + "the band above the photo is redrawn, so the picture's height changes with the number of lines; numbers, "
        + "names and formatting stay. Leave out what should stay as it is; an empty text removes it. The description "
        + "may have several lines, the title is one line. Works like set_names: without 'apply' it only returns the "
        + "changes, so always do that first, show the user old and new text, and apply only after they agreed; give "
        + "'oldTitle' / 'oldDescription' (the texts from the preview) when applying, and the server refuses if the file "
        + "changed in between. The file as it was before is kept in 'AutoNumber-Sicherung' (undo: restore_backup). "
        + "Whether the picture shows title and description is the picture's own setting and is not changed. Fails if the "
        + "file is open in the AutoNumber app or if the user has not switched on changes in the server's settings.")]
    public static async Task<string> SetTitleDescription(
        [Description("The JPG or PDF to change: the full path as returned by list_numbered_images or find_person, "
            + "or a path relative to the picture folders set up for the server.")] string file,
        [Description("The new title. Leave out to keep the title; empty removes it.")] string? title = null,
        [Description("The new description. Leave out to keep the description; empty removes it.")] string? description = null,
        [Description("Optional: the title as it is now; if the file says something else, nothing is written.")] string? oldTitle = null,
        [Description("Optional: the description as it is now; if the file says something else, nothing is written.")] string? oldDescription = null,
        [Description("False (default): preview only, nothing is written. True: write the file.")] bool apply = false)
    {
        try
        {
            if (apply && !PictureFolders.WriteAllowed)
            {
                throw new UnauthorizedAccessException("Changing files is switched off. The user can switch on \"Änderungen erlauben\" "
                    + "in the settings of the AutoNumber extension (or start the server with --write). Until then title and description can only be changed in the app.");
            }

            var result = await HeadlessEditor.SetTexts(PictureFolders.ResolveFile(file), title, description, oldTitle, oldDescription, apply);
            return JsonSerializer.Serialize(result, Catalog.Json);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or InvalidDataException or ArgumentException or InvalidOperationException or NotSupportedException)
        {
            throw new McpException(ex.Message);
        }
    }

    [McpServerTool(Name = "list_numbered_images", ReadOnly = true, Title = "List numbered images")]
    [Description("Reads all group photos in a folder that were numbered and saved with AutoNumber (JPG or PDF) "
        + "and returns, per image, the file path, title, description, image ID and the list of persons "
        + "(number in the picture, row, name). An empty name means the person is not identified yet. Names are free "
        + "text and may contain notes or references to other numbers. A person can also carry details, each only when "
        + "filled in: birthDate, birthPlace, deathDate, deathPlace (dates are free text such as \"um 1854\"), note and "
        + "reference (the person's ID in the user's family tree program). 'row' is the row as the picture's names list "
        + "prints it, with 'rowOrder' telling whether row 1 is the back row (topToBottom), the front row (bottomToTop) "
        + "or a hand-made group (groups); row 0 means the picture is not divided into rows. "
        + "Use it to answer questions such as 'who is on which photo', to build name lists or spreadsheets, "
        + "or to find the photos a person appears on. Files without AutoNumber data are skipped and only counted. "
        + "Several files can be versions of the same photo: files with the same 'photoId' are the same photo for "
        + "certain. Older files have no photoId; there 'sourcePhoto' (file name of the photo the numbering "
        + "started from), 'photoWidth'/'photoHeight' and 'modified' help to tell; 'imageId' is typed by the user and "
        + "may be a placeholder. 'rowCount' is the highest row; a row in between can be empty. "
        + "'namesListShown': false means the picture is set to draw no names list: the names are stored in the file "
        + "but cannot be seen in the picture." + readOnlyNote)]
    public static string ListNumberedImages(
        [Description("The folder: a full path, or a name relative to the picture folders set up for the server (e.g. \"Beck\"). "
            + "Empty = the picture folders themselves.")] string? folder = null,
        [Description("Also read subfolders. Default false.")] bool recursive = false,
        [Description("Optional: only return images on which a person's name contains this text (case is ignored). "
            + "Leave empty to get all images; names are often spelled differently, so prefer filtering yourself.")] string? nameContains = null,
        [Description("Shorter output: 'persons' holds only the persons with a name, the numbers without a name come as "
            + "the list 'unnamed'. Use it for folders with many unidentified persons. Default false.")] bool compact = false,
        [Description("Add 'x' and 'y' to each person: the centre of the number in pixels of the photo (origin top left, "
            + "without title and names list). Useful to compare the numbering of two versions of a photo. Default false.")] bool includePositions = false)
    {
        var listings = run(() => PictureFolders.ResolveFolders(folder)
            .Select(path => Catalog.List(path, recursive, nameContains, compact, includePositions))
            .ToList());
        return listings.Count == 1
            ? JsonSerializer.Serialize(listings[0], Catalog.Json)
            : JsonSerializer.Serialize(new { folders = listings }, Catalog.Json);
    }

    [McpServerTool(Name = "find_person", ReadOnly = true, Title = "Find a person by name")]
    [Description("Searches the names and the persons' details (places, dates, note, reference) in all numbered images of a folder and its subfolders and returns only the hits: "
        + "file, title, number, row and the full name text, plus the person's details in one line ('details', e.g. "
        + "\"*2.3.1854 Ingolstadt, †1920\") and 'reference' (ID in the user's family tree program) where the file has them. Case, umlauts (ä = ae), ß, accents and the order of the words "
        + "do not matter; every word given has to occur in the name or the details ('matchedIn' names the detail fields a hit needed; without it the name alone matched). Much shorter than listing everything. "
        + "Different people can carry the same name (mother and daughter), and the same person can be named differently "
        + "from photo to photo: a hit is a name match, not proof of identity; details or the same reference help to tell. Then use show_numbered_image with "
        + "'highlight' to show where the person stands." + readOnlyNote)]
    public static string FindPerson(
        [Description("Name or part of it, e.g. \"Hans Müller\" or just \"Müller\"; also words from the details, e.g. a place or the reference.")] string name,
        [Description("Folder to search: a full path or a name relative to the picture folders set up for the server. "
            + "Empty = all picture folders.")] string? folder = null,
        [Description("Also search subfolders. Default true.")] bool recursive = true)
    {
        var result = run(() => Catalog.Find(PictureFolders.ResolveFolders(folder), recursive, name));
        return JsonSerializer.Serialize(result, Catalog.Json);
    }

    [McpServerTool(Name = "list_picture_folders", ReadOnly = true, Title = "List picture folders")]
    [Description("Returns the picture folders the user set up for this server and their subfolders that contain JPG or PDF "
        + "files, with the number of such files. Use the 'folder' value (relative name) or 'path' in the other tools. "
        + "Use it when the user names no folder or you do not know the folder names." + readOnlyNote)]
    public static string ListPictureFolders()
    {
        var folders = run(PictureFolders.ListFolders);
        return JsonSerializer.Serialize(new
        {
            pictureFolders = PictureFolders.Roots,
            folders,
            hint = PictureFolders.Roots.Count == 0
                ? "No picture folders are set up for the server; ask the user for the full path of a folder."
                : null,
        }, Catalog.Json);
    }

    [McpServerTool(Name = "show_numbered_image", ReadOnly = true, Title = "Show a numbered image")]
    [Description("Returns one image saved by AutoNumber as a picture, with its numbers visible. "
        + "Give 'highlight' to mark one or more numbers with a red ring, e.g. to show where a certain person stands; "
        + "with 'crop' the picture is cut down to the highlighted persons and their surroundings. "
        + "The picture contains the title and the names list; 'photoOnly' leaves them out. The picture is scaled down for display and, if needed, reduced further to fit the size "
        + "limit of a chat; the text part of the result gives the original size, the part shown and the scale. "
        + "The picture is drawn by AutoNumber's own code, as the app would show and save the file today. A file from a very "
        + "old version can only be shown if its original photo still exists, as in the app. "
        + "The file on disk is not changed." + readOnlyNote)]
    public static async Task<IEnumerable<ContentBlock>> ShowNumberedImage(
        [Description("A JPG or PDF saved by AutoNumber: the full path as returned by list_numbered_images or find_person, "
            + "or a path relative to the picture folders set up for the server.")] string file,
        [Description("Numbers to mark with a red ring, e.g. [7] or [3, 12]. Empty for none.")] int[]? highlight = null,
        [Description("Cut the picture down to the highlighted numbers. Default false (whole picture).")] bool crop = false,
        [Description("Longest side of the returned picture in pixels, 400 to 3000. Default 1600. A picture that would be "
            + "too large for the chat comes back smaller; for more detail use crop instead of a larger size.")] int maxSize = PictureRenderer.DefaultMaxSide,
        [Description("Show only the photo, without the title and the names list of a saved JPG. Default false.")] bool photoOnly = false,
        [Description("Room around the highlighted numbers of a crop, in number diameters, 1 to 40. Default 7; "
            + "smaller for a close-up of one person, larger for more surroundings. The face is close to the number, usually just above it, sometimes below.")] double cropMargin = PictureRenderer.DefaultCropMargin)
    {
        var options = new RenderOptions
        {
            Highlight = highlight ?? [],
            Crop = crop,
            PhotoOnly = photoOnly,
            MaxSide = Math.Clamp(maxSize, 400, 3000),
            CropMargin = cropMargin,
            MaxBytes = PictureRenderer.ChatMaxBytes,
        };
        NumberedImage image;
        RenderedPicture picture;
        try
        {
            image = Catalog.Read(PictureFolders.ResolveFile(file));
            picture = await HeadlessEditor.Show(image.Path, source => PictureRenderer.Render(source, options));
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or InvalidDataException or ArgumentException or InvalidOperationException or NotSupportedException)
        {
            throw new McpException(ex.Message);
        }

        var info = image.ToInfo();

        var note = new
        {
            file = info.File,
            info.Title,
            width = picture.Width,
            height = picture.Height,
            originalWidth = picture.Original.Width,
            originalHeight = picture.Original.Height,
            shownPart = new { x = picture.Region.X, y = picture.Region.Y, width = picture.Region.Width, height = picture.Region.Height },
            photoPart = new { x = picture.Photo.X, y = picture.Photo.Y, width = picture.Photo.Width, height = picture.Photo.Height },
            scale = Math.Round(picture.Scale, 3),
            scaled = Math.Abs(picture.Scale - 1) > 0.001,
            reducedToFitSizeLimit = picture.ReducedToFit,
            kilobytes = picture.JpegBytes.Length / 1024,
            highlighted = picture.Highlighted.Select(n => new { number = n, name = info.Persons.FirstOrDefault(p => p.Number == n)?.Name ?? string.Empty }),
            numbersNotInImage = picture.NotFound,
            hint = smallPhotoHint(picture, options),
        };

        return
        [
            new TextContentBlock { Text = JsonSerializer.Serialize(note, Catalog.Json) },
            ImageContentBlock.FromBytes(picture.JpegBytes, "image/jpeg"),
        ];
    }

    /// <summary>
    /// Passes the reason of an expected failure (folder missing, not an AutoNumber file) on to the
    /// assistant; without this it only learns that the tool failed.
    /// </summary>
    private static T run<T>(Func<T> action)
    {
        try
        {
            return action();
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or InvalidDataException or ArgumentException)
        {
            throw new McpException(ex.Message);
        }
    }
}
