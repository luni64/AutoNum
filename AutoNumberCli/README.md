# autonum: AutoNumber for AI assistants (experimental)

`autonum.exe` lets AI assistants and scripts read images saved by AutoNumber (numbered JPG or
editable PDF) and, if the user allows it, change names, details of persons, title and description. It is a command-line tool and, started as `autonum mcp`, an MCP
server for chat apps such as Claude Desktop.

Status: experimental, version 0.9. Not part of the installer; it is attached to the GitHub release
as `AutoNumber-MCP-<version>.mcpb` and described for users in chapter 12 of the manual. It has its
own version number (`AutoNumberCli.csproj` and `mcpb\manifest.json`, kept equal). Writing is off
unless the user switches it on.

Tests: `dotnet test AutoNumberCli.Tests`.

There is no index or database. Every call reads the files again; the saved images are the only
source.

## What it can do

| Tool (MCP) | Command line | Does |
|---|---|---|
| `list_numbered_images` | `autonum list <folder> [--recursive] [--name <text>] [--compact] [--positions]` | Lists the numbered images of a folder: file, title, description, image ID and the persons (number, row, name) |
| `show_numbered_image` | `autonum show <file> --out <picture.jpg> [--highlight 3,12] [--crop] [--margin 7] [--photo-only] [--max-size 1600]` | Returns one image as a picture, optionally with numbers marked by a red ring and cut down to them |

Things to ask an assistant once the server is connected:

- "Read all numbered images in `D:\Fotos\Familie` and make an Excel list of names and numbers."
- "On which pictures in `D:\Fotos\Familie` is Hans Müller? Show them and mark him."
- "Which numbers in that folder still have no name?"

The assistant does the thinking (matching spellings, building the spreadsheet); the tools only
read and draw.

## Build

```
dotnet publish AutoNumberCli\AutoNumberCli.csproj -c Release -o artifacts\autonum
```

`artifacts\` is not tracked by git. The folder then holds `autonum.exe` with everything it needs
(.NET 8 Desktop Runtime required, as for the app).

## Install as a Claude Desktop extension (recommended)

```
pwsh AutoNumberCli\build-mcpb.ps1
```

builds `artifacts\AutoNumber-MCP-<version>.mcpb` (about 35 MB): the server and `mcpb\manifest.json` in one file.
Double-click it, or drag it into Claude Desktop (Settings → Extensions). The install dialog asks for
the picture folders. No JSON editing. If the server is also entered in `claude_desktop_config.json`
(next section), remove it there, otherwise it shows up twice.

## Picture folders

`autonum mcp <folder> [<folder> ...]` sets the picture folders (the extension passes the ones chosen
in its settings). With them

- a folder or file can be named relative to them: "Beck" instead of the full path,
- no folder at all means all of them,
- the server refuses to read anything outside,
- `list_picture_folders` shows the subfolders that hold JPG or PDF files.

Without picture folders every full path is accepted.

## More tools and prompts

- `find_person` (`autonum find <folder> <name>`) searches the names of all images below a folder and
  returns only the hits. Case, umlauts (ä = ae), ß, accents and word order do not matter; every word
  given has to occur in the name or in the person's details (`matchedIn` then names the fields). A hit is a name match, not proof that it is the same person.
- Prompts for the chat app's menu: `namensliste` (table of all names), `unbekannte` (who is still
  missing), `person_suchen` (find a person and show the pictures).

## Changing names, details, title and description

Names (`set_names`), details of a person (`set_person_details`), title and description
(`set_title_description`) are all the server can change. Off by default: switch on "Änderungen erlauben" in the
extension's settings, or start the server with `autonum mcp --write <folder> ...`.

- `set_names(file, names, apply)` / `autonum set-names <file> "7=Anna Huber" "12=" [--apply]`. An
  empty name removes the name. Without `apply` it only lists old and new names; the assistant is
  told to show that to the user first.
- The file is opened and saved with the app's own code, without a window (`HeadlessEditor`, the
  route the batch processing uses), so the names list in the picture is redrawn and picture and
  data stay consistent. Numbers, positions, title and formatting stay as they are.
- Before writing, the file is copied to the subfolder `AutoNumber-Sicherung` (name plus date and
  time). If saving or the check afterwards fails, the file is put back. Listings skip that folder.
- `set_title_description(file, title, description, apply)` / `autonum set-text <file> [--title
  "..."] [--description "..."] [--apply]` works the same way: what is left out stays, an empty text
  removes it, `oldTitle` / `oldDescription` guard against a stale preview. Whether the picture
  shows title and description is the picture's own setting and is not changed.
- `set_person_details(file, details, apply)` / `autonum set-details <file> "7.birthDate=2.3.1854"
  "7.birthPlace=Ingolstadt" "7.note=" [--apply]` sets the details of persons: `birthDate`,
  `birthPlace`, `deathDate`, `deathPlace`, `note`, `reference` (dates are free text), and `name` so
  that name and details of a person go into one save. A field left out stays, an empty text removes
  it; `old` per number guards against a stale preview. The result's `namesList` shows how the
  changed persons are printed. How much of the details the names list prints (only the name, the
  years, everything) is the picture's own setting and is not changed; the result says so when
  details are saved but not printed.
- Reading: `list_numbered_images` gives the details per person (only the fields filled in),
  `find_person` gives them in one line (`details`) plus `reference`, to tell namesakes apart.
- `oldName` per number (optional) is the name the preview showed; if the file says something else
  by the time of writing, nothing is written.
- `restore_backup(file, backup, apply)` / `autonum restore <file> [--apply]` lists the earlier
  states and puts one back (the newest by default). The state before restoring is kept as well.
- Refused: a number that is not in the picture (nothing is changed then), a file that is open in
  the AutoNumber app, a file outside the picture folders.
- As when saving in the app: a JPG is compressed anew, a file from an older version is brought to
  the current format (and gets a photo ID), and CSV/JSON files next to it are rewritten if that is
  switched on in the app's settings. A file from before 2.2 needs its original photo, as in the app.

## Connect to Claude Desktop by hand

Settings → Developer → Edit Config opens `claude_desktop_config.json`. Add the server and restart
Claude Desktop:

```json
{
  "mcpServers": {
    "autonumber": {
      "command": "C:\\Users\\lutz\\source\\AutoNum\\artifacts\\autonum\\autonum.exe",
      "args": ["mcp"]
    }
  }
}
```

Any other MCP client that starts a local server over stdin/stdout works the same way: command
`autonum.exe`, argument `mcp`.

Claude Desktop keeps `autonum.exe` running, so quit it (tray icon → Quit) before publishing again;
otherwise the files are locked.

## What the list says

- `row` is the row as the picture's names list prints it. `rowOrder` tells how to read it:
  `topToBottom` (row 1 is the back row), `bottomToTop` (row 1 is the front row), `groups` (manual
  numbering, the user divided the list by hand) or `none`.
- `row: 0` with `rowOrder: none` means the picture is not divided into rows: it is numbered left to
  right, numbered manually without dividers, or was saved by AutoNumber 2.1 or older.
- `rowCount` is the highest row; a row in between can be empty.
- An empty `name` means not identified yet. Names are free text.
- `compact` leaves the persons without a name out and gives their numbers as the list `unnamed`.
- `includePositions` adds `x`/`y` to each person: the centre of the number in pixels of the photo.
- `sourcePhoto` (file name of the photo the numbering started from), `photoWidth`/`photoHeight` and
  `modified` help to recognise versions of the same photo. `imageId` is whatever the user typed.
- When nothing is found, `hint` says what to try (subfolders, another folder, listing without the
  name filter).

The server also sends instructions for the assistant when it connects (`McpTools.ServerInstructions`).
Not every client passes them on, so the essentials are repeated in the tool descriptions.

## Notes and limits

- Files without AutoNumber data are skipped; `list` reports how many.
- `show` scales the picture down (default 1600 px on the longest side). As an MCP tool it also keeps
  the picture below 600 kB, because chat apps refuse tool results above about 1 MB; it first
  compresses more, then shrinks, and says so (`reducedToFitSizeLimit`). The text part of the result
  gives the original size, the part shown and the scale.
- `show` lets the app's own code open and draw the file (`HeadlessEditor.Show`), so the picture is
  what the app would show and save today. For a file from an older version this can differ from
  the picture on disk (the names list is laid out by today's rules). A file from before 2.2 needs
  its original photo, as in the app; without it `show` reports that.
- `autonum diag <folder>` prints technical fields of each file (format version, sizes), no names.
- `photoOnly` cuts the title and the names list of a saved JPG away. A small crop is enlarged (up to
  3×) so faces are easier to see.
- **Privacy:** `list` sends only texts (file paths, titles, names) to the assistant. `show` sends the
  picture itself to the AI provider.
- The server reads whatever folder the assistant names; it has no folder restriction yet.
- Not done yet: numbering a new photo, changing names or titles, opening the app on a file.

## Code

- `NumberedImage.cs`: reads a saved file through the app's own readers (`AppSegmentIO`,
  `PdfPayloadStore`, legacy EXIF) and works out where the numbers sit in the picture.
- `Catalog.cs`: folder listing.
- `PictureRenderer.cs`: ring, crop, scaling (GDI+).
- `McpTools.cs`: the MCP tools and their descriptions, which are what the assistant reads.
- `Program.cs`: command line and server start. In server mode stdout carries the protocol; logging
  goes to stderr.

The MCP package is pinned to 2.3.1: later versions depend on packages that need .NET 10.
