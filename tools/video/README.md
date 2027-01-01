# Demo videos

Short clips of the main and the new features: AutoNumber is driven by a script while ffmpeg records the screen; German captions, title and end card are added afterwards. No sound.

```powershell
.\prepare.ps1                              # copy of the app with its own settings -> out\app (again after code changes)
.\record.ps1 2-nummerierung                # -> out\2-nummerierung.mp4 (1920x1080)
.\record.ps1 2-nummerierung -Rebuild       # only cut again, e.g. after changes in cards.ps1 or build.py
```

- `-App <folder>` records another build of the app than `out\app`.
- `clips\` has one script per clip with title, credit, mouse steps and captions. Coordinates refer to the recorded area (1280x720 at screen position 320,100). Captions are part of the recording log, so changing them needs a new recording.
- Needs ffmpeg (`winget install Gyan.FFmpeg.Essentials`), Python, Word (clips 1 and 3), 100 % display scaling, a German Windows and a free drive letter F:. Close AutoNumber first and keep your hands off mouse and keyboard while it records.
- File dialogs are cut out because they show private folders. The real settings and the real "Senden an" menu are not touched.
- `out\` is not in git and can be deleted at any time.

## Photos

| File | Source |
|---|---|
| Fasching_1953.jpg | AI-generated |
| Schulklasse_1910.jpg | [Wikimedia Commons](https://commons.wikimedia.org/wiki/File:%C3%96rby_gamla_skola_skolklass_1910.jpg), Stadsmuseet i Stockholm, unknown photographer, public domain |
| Musikkapelle_1908.jpg | [Wikimedia Commons](https://commons.wikimedia.org/wiki/File:Oxford_Citizens%27_Band_1908_(3199641037).jpg), Frank R. Snyder, Miami University Libraries, public domain. Only the file name is visible in the clips |
| Kollegium_1914.jpg | Wikimedia Commons, Internet Archive Book Images, "no known copyright restrictions". Only the file name is visible in the clips |

## Chat with the AI assistant

`ki\` records a real session in Claude Desktop with the AutoNumber extension and cuts it into a 1920x1080 video with three sections: an explanation on top, the chat on the left and on the right the picture as it lies in the folder at that moment. Hands off mouse and keyboard while a take runs.

1. Put the pictures into a demo folder that holds nothing private, point the extension's picture folder to it, switch other extensions off and open a new incognito chat. The home screen of Claude Desktop shows the titles of private chats, so start recording only after that.
2. `chat.ps1 size`, then in the background `chat.ps1 rec -Take ..\out\ki\take1 -Watch <demo folder>`. It also copies every new state of the pictures to `<take>\pics`.
3. Per line: `chat.ps1 say <textfile> s1 -Take <take>` types the text and waits for the answer (`-At x,y` for the box of an empty chat, `-Attach <file>` attaches a file with the + button first). Look at `<take>\s1-1.png`, then `chat.ps1 scroll s1 -Take <take>` if the answer is longer than the window.
4. A picture the assistant shows: `chat.ps1 big <shot.png>`, find the thumbnail in the shot, `chat.ps1 grab <x> <y> <grab.png>`, `chat.ps1 size`, crop the picture into `<take>\pics\look1.png`, then `chat.ps1 show look1.png 5 -Take <take>`.
5. `chat.ps1 stop -Take <take>`, then `python cut.py <take> <ffmpeg.exe> ..\out\<name>.mp4`.

`cut.py` reads the texts of the explanation section from `ki\captions.txt` (`name | heading | text`, one line per step, plus `titel` and `ende`), so they can change without a new take. Its intro cards (folder, e-mail, family tree) belong to the first video and are the part to adapt for another one. The raw recording contains the file dialog with private folder names; `cut.py` finds it in the frames and leaves it out. Story, texts and material of a single video stay local (`.gitignore`).
