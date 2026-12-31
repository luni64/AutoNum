# Next Release

## Features

- #9 Names list as running text: in the names-list format dialog, "Darstellung" switches between table and "Fließtext" ("(1) Anna Huber, (2) Josef Maier, …"), which needs far less room. Options: alignment (left, centred, justified), "Nummerntext" (how the number is written, `n` = number, default `(n)`), and "Jede Reihe in neuer Zeile" (default off: the row text runs on inline). Works below and beside the photo, is saved with the image, and all four options can be set as default (format dialog "Als Standard übernehmen", Settings → Formatierung). Preview and JPG; the PDF keeps the table.
- Numbers without a name: new option "Nummern ohne Namen anzeigen" in the names-list format dialog (default on, as before). Off: such numbers are left out of the list (table, running text and PDF), and a row without any name loses its row text too. On: the table keeps the empty name cell; the running text shows a short line to write on ("(7) _____") instead of the bare number. Saved with the image; can be set as default.
- Summary line for numbers without a name: with "Nummern ohne Namen anzeigen" off, the new field "sonst Sammelzeile" (names-list format dialog and Settings → Namensliste, empty by default) takes a text such as "Nicht identifiziert:"; the list then ends with a block for the left-out numbers: in the running text a line naming them ("Nicht identifiziert: 1, 7, 9"), in the table and the PDF the text as a heading above one empty row per number. The field is disabled while the numbers are shown. Saved with the image.
- Settings: position and structure of the names list moved from the crowded "Formatierung" tab to a tab of their own, "Namensliste". "Formatierung" now only holds sizes, colours and the alignment of title and description. No setting changed its meaning.
- Names table in the saved JPG: row texts ("Reihe 2:") are now bold, as in the preview and the running text.
- #15 Lock for the number labels: new toggle (padlock) in the Nummerierung button group. The icon shows the state (open / closed padlock). While it is on, dragging on a number pans the picture instead of moving the number, and right-click neither adds nor deletes a number. Not saved.
- Alignment for title and description: the format dialog of each (gear icon) has a new "Ausrichtung" choice (left, centred, right). Default as before: title centred, description left. Saved with the image; can be set as default ("Als Standard übernehmen", Settings → Formatierung). Preview and JPG.
- Details of a person (step 1 of 4, entry and saving only): each row of the names table has a small button at its right edge that opens "Angaben zur Person": born and died (date as free text, place), "Zusatz" (free text, e.g. "Sohn des Joseph Müller *1799") and "Kennung" (ID of the person in the family tree program, never printed). The button is coloured when a person has details and shows them as tooltip; the dialog applies what is typed at once. The details are saved with the image (JPG and PDF) and survive a name change made through the AI interface. They are not printed yet; planned next: print levels (name only / with "(*1839–1901)" / everything) per picture and PDF, template and export option, server.

## Experimental (branch `feature/ai-interface`, not decided for 2.7)

- Hidden photo ID: every saved JPG/PDF now carries a GUID that identifies the photo (created at the first save, kept afterwards), so all versions of one photo can be recognised as such. Not visible in the app; unrelated to the image ID the user types. Older files get one at their next save.
- Saving no longer depends on the window: the height of the band with title and description is calculated by the app's core (`TopTextLayout`) instead of being read from the preview. No visible change; it is what allows saving without a window.
- `autonum.exe` (`AutoNumberCli/`): MCP server / command-line tool for AI assistants, see its README. Reads the saved files (lists, name search, pictures with marked numbers); changing names, title and description is possible when switched on ("Änderungen erlauben"), with preview, backup and undo.

## Manual

- The example pictures now use public-domain photos from Wikimedia Commons instead of private ones (banner, main window, row mode, list beside the photo, PDF example, Word template), with fictitious names. New last chapter "Bildnachweis" / "Image Credits" lists the sources. New section 6.5 "Alte und beschädigte Fotos" shows the detection on two badly damaged glass plates. Screenshots of the toolbar, the names-list dialog and Settings → Formatierung retaken for 2.7.

## Bug Fixes

- The description was left-aligned in the preview but centred in the saved JPG. The JPG now shows it left-aligned as well.
- Ctrl+drag (move all numbers together) could push numbers across a row boundary, which renumbered them. The row boundaries now move along with the numbers.
- Settings → Formatierung: the label of "Jede Reihe in neuer Zeile" was cut off at the default window width.
- Saved JPG with title and description: the band above the photo was divided between the two as if neither wrapped, so a description of several lines was cut off at the photo's edge (its last lines missing) while the title had empty room. Each text now gets the height its lines need, as in the preview.
- Names table: a row with an empty name became twice as high in narrow columns (3 or 4 columns). Empty names are now one line high.
- Files saved by AutoNumber 2.2 or older opened with far too large texts (names list, title, description, image ID; up to several times the saved size), because their font sizes were applied to a base size calculated from the image instead of the one they were saved with. They now open with the font sizes they were saved with. Files from 2.3 on are not affected.
