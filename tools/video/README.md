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
