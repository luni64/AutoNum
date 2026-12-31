# Next Release

## Features

- #9 Names list as running text: in the names-list format dialog, "Darstellung" switches between table and "Fließtext" ("(1) Anna Huber, (2) Josef Maier, …"), which needs far less room. Options: alignment (left, centred, justified), "Nummerntext" (how the number is written, `n` = number, default `(n)`), and "Jede Reihe in neuer Zeile" (default off: the row text runs on inline). Works below and beside the photo, is saved with the image, and all four options can be set as default (format dialog "Als Standard übernehmen", Settings → Formatierung). Preview and JPG; the PDF keeps the table.
- Numbers without a name: new option "Nummern ohne Namen anzeigen" in the names-list format dialog (default on, as before). Off: such numbers are left out of the list (table, running text and PDF), and a row without any name loses its row text too. On: the table keeps the empty name cell; the running text shows a short line to write on ("(7) _____") instead of the bare number. Saved with the image; can be set as default.
- #15 Lock for the number labels: new toggle (padlock) in the Nummerierung button group. The icon shows the state (open / closed padlock). While it is on, dragging on a number pans the picture instead of moving the number, and right-click neither adds nor deletes a number. Not saved.
- Alignment for title and description: the format dialog of each (gear icon) has a new "Ausrichtung" choice (left, centred, right). Default as before: title centred, description left. Saved with the image; can be set as default ("Als Standard übernehmen", Settings → Formatierung). Preview and JPG.

## Experimental (branch `feature/ai-interface`, not decided for 2.7)

- Hidden photo ID: every saved JPG/PDF now carries a GUID that identifies the photo (created at the first save, kept afterwards), so all versions of one photo can be recognised as such. Not visible in the app; unrelated to the image ID the user types. Older files get one at their next save.
- Saving no longer depends on the window: the height of the band with title and description is calculated by the app's core (`TopTextLayout`) instead of being read from the preview. No visible change; it is what allows saving without a window.
- `autonum.exe` (`AutoNumberCli/`): MCP server / command-line tool for AI assistants, see its README. Reads the saved files (lists, name search, pictures with marked numbers); changing names is possible when switched on, with preview and backup.

## Manual

- The example pictures now use public-domain photos from Wikimedia Commons instead of private ones (banner, main window, row mode, list beside the photo, PDF example, Word template), with fictitious names. New last chapter "Bildnachweis" / "Image Credits" lists the sources. New section 6.5 "Alte und beschädigte Fotos" shows the detection on two badly damaged glass plates. Screenshots of the toolbar, the names-list dialog and Settings → Formatierung retaken for 2.7.

## Bug Fixes

- The description was left-aligned in the preview but centred in the saved JPG. The JPG now shows it left-aligned as well.
- Ctrl+drag (move all numbers together) could push numbers across a row boundary, which renumbered them. The row boundaries now move along with the numbers.
- Settings → Formatierung: the label of "Jede Reihe in neuer Zeile" was cut off at the default window width.
- Files saved by AutoNumber 2.2 or older opened with far too large texts (names list, title, description, image ID; up to several times the saved size), because their font sizes were applied to a base size calculated from the image instead of the one they were saved with. They now open with the font sizes they were saved with. Files from 2.3 on are not affected.
