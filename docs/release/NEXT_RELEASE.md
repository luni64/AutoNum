# Next Release

## Features

- #25 — New choice "Nummerierung" next to the row mode button, saved with the image; the default for new photos is in the settings (Erkennung):
  - **Reihenweise**: as before, row by row, re-sorted after every change
  - **Von links nach rechts**: across the whole picture, no rows and no row dividers
  - **Manuelle Nummerierung**: existing numbers never change, a new person gets the lowest free number. For photos whose numbers have already been passed on. Row mode is not available, "Gesichter neu erkennen" only while there are no numbers. The names list is divided by number instead of by row ("Trennen nach Nr." in its format dialog, prefilled from the rows). Leaving this mode, "Alle löschen" and "Bild drehen" ask first if manual changes would be lost
  - Replaces the setting "Reihenerkennung verwenden". Existing settings are carried over: row detection off → Von links nach rechts, face detection off → Manuelle Nummerierung
- Face detection library changed from Emgu.CV (GPLv3) to OpenCvSharp4 (Apache-2.0); detection results are unchanged. Installer and ZIP get smaller and now contain all third-party licence texts.

- #19 — Number many photos in one go (Datei → Mehrere Bilder nummerieren..., or several pictures/a folder via drag & drop or "Senden an"): own window with target folder, optional subfolders, JPG or PDF, progress, cancel and a result per picture. Name templates (#31) per picture, one common for all pictures, or both; pictures already saved by AutoNumber get one with their names filled in. All results can be combined in a ZIP file, alone or in addition to the single images. Nothing is overwritten, a new file gets a number such as "Foto_num (2).jpg"
- #31 — Name template for others to fill in the names without AutoNumber (Datei → Namensvorlage exportieren..., and for many pictures in the batch window): Word document with the numbered photo and a table Nr./Name/Bemerkung, or plain text. Known names are filled in
- #27 — Pictures, saved AutoNumber files and PDFs can be dragged onto the window or onto the program icon. The installer adds AutoNumber to "Öffnen mit", and an entry in "Senden an" can be switched on in the settings (new tab Explorer, off by default). If names have been entered, AutoNumber asks before replacing the picture, now also with Datei → Öffnen

## Bug Fixes

- JPG files with a title or description could not be opened again ("Out of memory" in the log) if nothing was printed below the photo (names list beside the photo or hidden, no image ID). Affected files saved with 2.2 to 2.5.1 can be opened now. With other layouts the restored photo could be shifted by one pixel; newly saved files are exact
- Reihentext of the names list: a space typed at the end was removed immediately, and an emptied box jumped back to "Reihe n:"
- Dragging a label past its neighbour or into another row now renumbers right away even if row mode is off (except with Manuelle Nummerierung). Until now the row was only corrected when the file was reopened, which could mix up the names list
- Face detection failed on 32-bit RGB images and found no faces in 16-bit and 48-bit colour images
- #22 — "Gesichter neu erkennen" finds rows even if the automatic face detection is off
- Rotating an image no longer runs face detection if it is switched off in the settings
- #23 — Reihentrenner, Reihentext and number of columns of the names list are saved by "Als Standard übernehmen" and can be set in the settings dialog (Formatierung). They now start from the default for every new photo instead of carrying over from the previous one
- #24 — Labels placed without face detection are smaller, about the size they get with detection

## TODO
