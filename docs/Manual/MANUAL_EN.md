![Numbered group photo](Pictures/banner.png)

# AutoNumber – User Manual

*[Deutsche Version](index.md)*

*Note: AutoNumber's user interface is German-only, so the screenshots below show German menu and button labels. This manual explains what each one does.*

## 1. Introduction

AutoNumber helps you

- automatically detect faces in photos and mark them with numbers,
- place numbers manually directly on the image,
- maintain a matching name list,
- save the result as a **JPG** or an **editable PDF**,
- and evaluate and complete your numbered images with an AI assistant (see [Chapter 12](#12-ai-assistant)).

This lets you quickly prepare family photos, class pictures, or group shots for your genealogy work.

---

## 2. Interface Overview

At the top of the window is the menu bar with the **File** and **Help** menus. Below it, the interface is divided into two areas:

1. **Left: Image preview**
   - Shows the photo with numbers and additional text.
   - Below it are the action groups **Image** (rotate, zoom) and **Numbering** (numbering type, row mode, lock numbers, delete all, redetect faces, formatting).

2. **Right: Text and list area**
   - Title
   - Description/image information
   - Image ID
   - Name list (No. / Name)

Every block on the right has an eye icon to show/hide it and a gear icon to format it.

The **File** menu holds all actions for opening, saving, and exporting (see [Chapter 4](#4-opening-an-image) and [Chapter 9](#9-saving--export)) as well as access to **Settings** (see [Chapter 10](#10-settings)). The **Help** menu links to this manual and opens the log file (see [10.7](#107-log)).

![Main window – overview](Pictures/02_oberflaeche_gesamt.png)

*The example photos in this manual are historical photographs from Wikimedia Commons. The names shown in them are fictitious (see [Chapter 17](#17-image-credits)).*

---

## 3. Quick Start

1. Choose **File → Open...** and select an image.
2. Use **Rotate** (button below the preview) to orient the image correctly, if needed.
3. Faces are detected and numbered automatically.
4. Fill in the **name list** on the right, matching names to numbers.
5. Optionally add a title, description, and image ID.
6. Save the result via **File → Save As...** as **JPG** or **PDF**.

The most important steps are also shown in [short videos on YouTube](https://www.youtube.com/playlist?list=PLUnAHePqKPKk).

[![Video](Pictures/video.svg)](https://www.youtube.com/watch?v=fcaSpdGS7Xc) Video on YouTube: [From the photo to the finished name list](https://www.youtube.com/watch?v=fcaSpdGS7Xc), 37 seconds, German captions, no sound.

---

## 4. Opening an Image

- Choose **File → Open...** or drag the image from Windows Explorer **into the program window**.
- You can also drag an image **onto the program icon** on the desktop. AutoNumber then starts with that image. If the program is already running, a second window opens.
- In Windows Explorer you can also right-click the image:
    - **Open with → AutoNumber** is available if you installed AutoNumber with the installer. Your default programs stay as they are.
    - **Send to → AutoNumber** is switched on in Settings (see [10.8](#108-explorer)).
- Several images or a whole folder are numbered in one go in a window of their own (see [9.6](#96-numbering-several-images)). For unsupported formats, the mouse pointer shows "not allowed" while dragging.
- If names have already been entered in the current image, AutoNumber asks before replacing it with another one.
- Supported formats: JPG, PDF, PNG, TIFF, BMP, GIF.
- Face detection starts automatically after opening (if enabled in Settings).
- Very large photos and scans are brought down to the size set in Settings when they are opened (default: 24 megapixels, see [10.5](#105-image-size)). Your original file is never changed.
- JPG or PDF files previously saved with AutoNumber can also be opened here – layout, visibility, and font sizes are restored (see [Chapter 9](#9-saving--export)).

![File menu with Open](Pictures/04_bild_oeffnen.png)

[![Video](Pictures/video.svg)](https://www.youtube.com/watch?v=OuN6Br5BskE) Video on YouTube: [Opening images faster](https://www.youtube.com/watch?v=OuN6Br5BskE), 35 seconds, German captions, no sound.

---

## 5. Toolbar

Below the image preview there are two tool groups: **Image** (zoom and rotate) and **Numbering** (numbering type, row mode, lock numbers, delete all, redetect faces, formatting). This chapter covers the **Image** group; the numbering tools are explained in detail in [Chapter 6](#6-faces--numbering).

![Tools below the image preview](Pictures/05_werkzeugleiste.png)

### 5.1 Navigating the Image Preview

- **Mouse wheel:** zoom in/out
- **Left mouse button (drag):** pan the image
- **Fit image:** fits the whole image into the visible area
- **Zoom to image:** zooms to 100% of the image resolution

Tip: If the view gets "out of place," clicking **Fit image** usually fixes it.

### 5.2 Rotating the Image

- Use the **Rotate** button in the "Image" group below the preview.
- Each click rotates the image **90° clockwise**.

Important:
- If names are already entered in the name list, a confirmation prompt appears first.
- After rotating, the image is re-evaluated (face detection runs again, if enabled).

---

## 6. Faces & Numbering

The **Numbering** tool group contains the choice of numbering type (see [6.2](#62-adding-moving-and-deleting-numbers)) and four tools: row mode, delete all, redetect faces, and formatting. They are explained in detail below.

### 6.1 Automatic Detection

If automatic face detection is enabled (see [Chapter 10](#10-settings)), AutoNumber detects faces automatically and places number labels when you open a new image. It also detects the rows and by default numbers the people row by row.

- **Redetect faces:** Runs automatic detection again on the current image. Note that redetecting removes all existing number labels and names – names must be reassigned afterward.
- **Delete all:** Removes all currently placed number labels and their associated names. Useful if automatic detection produced an unsuitable result and you'd rather start over manually.

**Important note:** If names have already been entered, a confirmation prompt appears for both **Delete all** and **Redetect faces**, so that assignments aren't lost by accident.

### 6.2 Adding, Moving, and Deleting Numbers

You can edit number labels directly in the image preview with the mouse:

- **Right-click on an empty spot:** creates a new number.
- **Right-click on an existing number:** deletes that number. What happens to the remaining numbers depends on the numbering type.
- **Choose the numbering type:** The **Nummerierung** dropdown below the image sets what happens to the numbers when you add, delete or move labels:
    - **By row ("Reihenweise"):** row by row, each from left to right. AutoNumber re-sorts when you add, delete or move a label. If you drag a label across a row boundary, it belongs to the new row – even if row mode is off and the boundaries are not visible. Best while you are setting up the image.
    - **Left to right ("Von links nach rechts"):** across the whole image, without rows. This also re-sorts when you add, delete or move a label. Row mode is not available, and the name list has no row dividers.
    - **Manual numbering ("Manuelle Nummerierung"):** existing numbers don't change. A new person gets the next free number; if you delete a person, their number stays free until you add the next one. Choose this once you have passed on the numbered image. Row mode is not available, and "Redetect faces" only while the image has no numbers yet. The name list is divided by number instead of by row (see [Chapter 7](#7-name-list)).

    The choice applies to the current image and is saved with it. Leaving manual numbering reassigns the numbers; if numbers or dividers you set by hand would be lost, AutoNumber asks first. Names stay with their people. The default for new images is in Settings (see [10.4](#104-detection)).

    ![Numbering dropdown](Pictures/06e_nummerierung.png)

- **Left-click and drag a label:** moves only that one label.
- **Hold Ctrl and drag a label:** moves all other labels by the same offset. The row boundaries move along, so the numbers stay as they are. This is handy for quickly realigning the whole numbering after a zoom or rotation, without moving each label individually.
- **Lock the numbers** (padlock icon below the image preview): while the lock is on, the numbers cannot be moved. Dragging on a number then moves the image, as it does anywhere else. This keeps you from picking up a number by accident while moving the image. Adding and deleting with the right mouse button is switched off as well. The icon shows the state: open padlock = numbers free, closed padlock = numbers locked. The lock stays on until you switch it off or close the program.
- **Hover over a number:** shows the assigned name as a tooltip – a quick way to check the assignment without looking at the name list.

This lets you build a clean numbering even on difficult photos (blurry, angled, partially obscured) quickly.

[![Video](Pictures/video.svg)](https://www.youtube.com/watch?v=Op_MwiMH_OE) Video on YouTube: [Adding, moving, and formatting numbers](https://www.youtube.com/watch?v=Op_MwiMH_OE), 47 seconds, German captions, no sound.

[![Video](Pictures/video.svg)](https://www.youtube.com/watch?v=64ivAXk8Yzs) Video on YouTube: [Three ways of numbering](https://www.youtube.com/watch?v=64ivAXk8Yzs), 42 seconds, German captions, no sound.

### 6.3 Row Mode

**Row mode** (icon with row lines) replaces manually sorting numbers by row: you add or remove row boundaries, and AutoNumber numbers people automatically row by row (first row left to right, then the next, and so on).

**Row order:** By default, counting starts with the **top** row. On many old group photos – school classes, clubs, wedding parties – the names have been handed down starting from the front row instead. You can therefore reverse the direction so counting starts with the **bottom** row. Within a row, counting always runs left to right either way. Set the direction as the default for newly opened images in Settings (see [10.4](#104-detection)), or for the currently open image only in the number formatting dialog (see [6.4](#64-formatting)).

Here's how it works:

- **Turn on row mode** (toggle button). A narrow strip with colored sections appears along the right edge of the image – each color represents a row. Matching colored lines are also drawn directly in the image to mark the row boundaries, and the number labels are colored according to their row. This lets you see at a glance which person belongs to which row. If you don't see the strip, zoom out a bit.

- A row can be removed via the trash-can icons next to the strip. To insert a new row, move the mouse over the strip: a horizontal preview line appears at the cursor position. Clicking there inserts the new row boundary. After deleting or inserting a row, the labels are automatically renumbered left to right.

- The boundary lines between rows can be adjusted directly in the image with the mouse:
   - **Dragging the line:** moves the whole row boundary in parallel.
   - **Dragging an endpoint:** tilts the boundary (useful for groups photographed slightly at an angle).

  As soon as you release the mouse button, any labels that ended up on the other side of the boundary's new position are automatically reassigned to the corresponding row and renumbered.

- Conversely, you can also drag a single label across a row boundary: it is immediately assigned to the new row, and the numbering updates accordingly.

Row mode preserves the assignment of name labels to people. You don't need to re-enter the names.

If you don't want to split the image into rows at all, choose the numbering type **left to right** (see [6.2](#62-adding-moving-and-deleting-numbers)). Row mode is only available with the numbering type **by row**.

![Row mode with row boundaries](Pictures/06c_reihenmodus.png)

**Typical workflow for a poor detection result:**
1. "Delete all"
2. Place/move numbers manually (right-click)
3. Use row mode if needed to correct the counting order by row
4. Enter names in the list

[![Video](Pictures/video.svg)](https://www.youtube.com/watch?v=iWV1IP_z9Tg) Video on YouTube: [Detecting and adjusting rows](https://www.youtube.com/watch?v=iWV1IP_z9Tg), 38 seconds, German captions, no sound.

### 6.4 Formatting

Opens the display settings for the numbers (size, font, border and background color) – analogous to the formatting dialogs for title, description, image ID, and name list (see [Chapter 8](#8-title-description-image-id)).

This dialog also includes a 3×3 **label position on the face** grid, letting you choose where the number label is centered within the detected face. Unlike the same grid in Settings (see [Chapter 10.3](#103-detection)), your choice here only affects the **currently open image** and doesn't change the default used for future images. The **"Redetect"** button right next to it reruns face detection with the chosen position; if names have already been entered, the same confirmation prompt from [6.1](#61-automatic-detection) appears first. Use **"Use as default"** to save the current selection — along with size and colors — as the new default for future images.

![Number label formatting dialog](Pictures/06d_nummern_formatieren.png)

Below it you'll find the **"Start with the bottom row"** checkbox (see [6.3](#63-row-mode)). It applies to the **currently open image** only and, unlike the label position, takes effect immediately: the numbers are reassigned right away and the name list follows along – no "Redetect" needed, and the names you've entered are preserved. The chosen direction is **stored in the image** when you save: reopen it later and it keeps its numbering, even if the default has changed in the meantime.

### 6.5 Old and Damaged Photos

Face detection also copes with photographs that are more than a hundred years old and badly worn. The two examples below are glass plate negatives from around 1910, each showing about 140 people. The numbers come from automatic detection and were not edited afterwards.

**Large part of the plate destroyed:** a large part of the picture is missing. AutoNumber numbered 136 faces.

![Wedding party, large part of the plate destroyed, with numbers](Pictures/06f_beschaedigt_gross.jpg)

![Detail of the picture above](Pictures/06f_beschaedigt_gross_detail.jpg)

*Detail of the picture above.*

**Stains and holes:** the damage runs right through the group. AutoNumber numbered 141 faces.

![Wedding party with stains and holes, with numbers](Pictures/06g_beschaedigt_flecken.jpg)

![Detail of the picture above](Pictures/06g_beschaedigt_flecken_detail.jpg)

*Detail of the picture above.*

Faces that are hidden, turned away or destroyed by the damage are not found. Add these people with the right mouse button (see [6.2](#62-adding-moving-and-deleting-numbers)).

---

## 7. Name List

In the **Name list** area on the right:

- The *No.* column shows the image number (not editable).
- Enter the person's name in the *Name* column.
- The list is included in the preview and export.

Use the eye icon to show/hide the name list, and the gear icon to open formatting (font/colors/size). There you also set the **number of columns** (1–4) that the name list is split into in the image preview and export (JPG/PDF). The input table in the text/list area itself is unaffected and still shows only the two columns *No.* and *Name*.

![Name list formatting dialog](Pictures/07c_namensliste_formatieren.png)

**Table or running text:** Under **Darstellung** ("layout") you choose how the names appear in the image. *Tabelle* ("table") shows one line per person. *Fließtext* ("running text") writes all names one after another, for example "(1) Anna Huber, (2) Josef Maier, …", and needs far less room. Running text has three more settings:

- **Ausrichtung** ("alignment"): left-aligned, centred or justified. Justified lines all reach the right edge, except the last one.
- **Nummerntext** ("number text"): how the number is written in front of the name. The "n" stands for the number: "(n)" gives "(1)", "n:" gives "1:".
- **Jede Reihe in neuer Zeile** ("each row on a new line"): normally the text runs on across all rows, with the row text (e.g. "Reihe 2:") inside the text. With this setting each row starts on a new line.

**Numbers without a name:** **Nummern ohne Namen anzeigen** ("show numbers without a name") decides whether numbers that have no name yet appear in the list. Switched on, the table keeps the name cell empty, and the running text shows a short line to write on (e.g. "(7) _____"). Switched off, these numbers are left out of the list, in the PDF as well; a row without any name then disappears together with its row text. For that case the field **sonst Sammelzeile** ("otherwise summary line") next to it takes a text such as "Nicht identifiziert:" ("not identified:"). The list then ends with a block of its own for these numbers, which is handy when you send a photo around to ask for the missing names: in the running text it is a line naming the numbers ("Nicht identifiziert: 1, 7, 9"); in the table and in the PDF the text is the heading above one empty row per number. Left empty, there is no such block. The field is only active while **Nummern ohne Namen anzeigen** is switched off.

A name only breaks between its words; the number always stays with the first word of the name. Running text appears in the image preview and in the saved JPG, also to the right of the image. The PDF still shows the names as a table.

![Class photo with the name list as running text](Pictures/07e_namensliste_fliesstext.jpg)

*Name list as justified running text: 41 names in six lines.*

**Row dividers:** With the numbering type *by row*, a divider line precedes each row; in running text, the row text does. With *manual numbering*, the list is divided by number: in the formatting dialog, enter the last number of each group under **Trennen nach Nr.** ("divide after no."). For example, "7, 16" gives the groups 1–7, 8–16 and 17 onwards. An empty field means no division. When you switch from *by row* to manual numbering, the field starts with the existing rows. Change the divider text under **Reihentext** ("row text"), e.g. to "Gruppe n:".

![Name list formatting dialog with manual numbering](Pictures/07d_namensliste_manuell.png)

**Name list position:** By default the name list sits below the image. Alternatively it can go **to the right of the image** — handy for portrait photos or when the result should be wide rather than tall. Set the position and the width of the side list (15–100 % of the image width) for the current image in the name list's formatting dialog; "Use as default" or the *Formatting* tab in Settings (see [10.1](#101-formatting)) makes the choice the default for newly opened images. The title and description then span image and list, the image ID stays below the image. If the list is taller than the image, the result grows accordingly.

![Name list to the right of the image](Pictures/07b_namensliste_seitlich.jpg)

[![Video](Pictures/video.svg)](https://www.youtube.com/watch?v=JWMS7Up6q1w) Video on YouTube: [Formatting the name list](https://www.youtube.com/watch?v=JWMS7Up6q1w), 45 seconds, German captions, no sound.

### 7.1 Person Details

A name alone often does not help later generations: there are many people called "Hans Müller" in the church records. You can therefore enter details for each person that make it possible to find them in the sources.

At the right edge of each row of the name list there is a small button. It opens the dialog **"Details zu Nr. …"** (details of no. …) for exactly this person:

- **Born** ("Geboren") and **Died** ("Gestorben"): date and place each. The date is free text, for example "2.3.1854", "1854", "um 1854" (about 1854) or "vor 1860" (before 1860).
- **Note** ("Zusatz"): free text, for example "son of Joseph Müller *1799", an occupation or the name of a farm.
- **Reference** ("Kennung"): the number or ID of the person in your family tree program. It is saved with the image but never printed.

All fields are optional. What you type applies at once, so the dialog only has a **Close** ("Schliessen") button.

<img src="Pictures/07g_details_dialog.png" alt="Dialog with the details of person 3" width="520">

In the name list the details appear in small print below the name. The button is coloured as soon as a person has details.

![Main window with details in the name list](Pictures/07f_details_namensliste.png)

**What the image shows:** In the name list's formatting dialog (gear icon), choose under **Details** how much follows the name:

| Choice | Example |
|---|---|
| **Name only** ("Nur Name") | Anna Bakke |
| **Life dates** ("Lebensdaten") | Anna Bakke (1887–1961) |
| **All details** ("Alle Details") | Anna Bakke (*2.3.1887 Sogndal, †1961 Bergen, Schwester von Lars Bakke (7)) |

- **Life dates** shows only the years. If only one date is known, it carries a star or a cross: "(*1889)" or "(†1961)". A word in front of the year is kept: "(*um 1892)".
- The details always stand in the same line and font as the name, in the table, the running text and the PDF.
- The choice applies to preview, JPG and PDF alike and is saved with the image. If you want a compact JPG and a detailed PDF, change the choice between the two saves.
- The default is **Life dates**. Change the default for new images in Settings (see [10.2](#102-name-list)).
- Persons without details look the same with every choice.

![Saved image with life dates after the names](Pictures/07h_details_bild.jpg)

*Saved JPG with the choice "Lebensdaten".*

The details are saved with the image (JPG and PDF) and are available again when you reopen it. They also appear in the name template (see [9.7](#97-name-template-for-others)) and in the CSV/JSON export (see [Chapter 11](#11-csvjson-metadata-export)). To pass on an image without the details, save a copy without details (see [9.8](#98-saving-a-copy-without-details)). Details can also be entered by an AI assistant, for example from your family tree (see [Chapter 12](#12-ai-assistant)).

---

## 8. Title, Description, Image ID

There are dedicated fields on the right for:

- **Title**
- **Description** (image information)
- **Image ID** (e.g., an archive reference)

Each block can be individually shown/hidden via the eye icon and formatted via the gear icon. For title and description you can also choose the **alignment** there ("Ausrichtung"): left-aligned, centred or right-aligned. If you hide all elements including the name list, you get a plain numbered image, suitable e.g. for presentations or printing.

![Title, description, image ID](Pictures/08_ueberschrift_info_id.png)

---

## 9. Saving & Export

The **File** menu offers two save commands that behave like in most other applications:

### 9.1 Save

- Writes the current edits back to the already-saved/opened file in place, with no dialog.
- On a freshly opened original photo, **Save** is disabled (greyed out) — this prevents the original from being overwritten by accident. Once the image has been saved once via **Save As...**, or an already-saved file has been reopened, **Save** becomes available.
- The file format (JPG or PDF) follows the current file and doesn't change when saving.

### 9.2 Save As...

- Opens the standard Windows Save dialog. You choose the location and file name freely; the format follows the extension you pick (`.jpg` or `.pdf`).
- Which format is preselected in the dialog is set in Settings (see [10.6](#106-export), "Default format").
- The original image file is never modified or overwritten — AutoNumber refuses to save under the original name.
- Both formats (JPG and PDF) additionally contain invisibly embedded editing data, so the saved file can later be reopened and edited again in AutoNumber (see [9.5](#95-reopening-for-editing)).

![Example of a saved PDF file](Pictures/09b_pdf_beispiel.png)

### 9.3 Custom Output Folder

In Settings (tab **Export**) you can set a custom output folder that's suggested as the location in the **Save As...** dialog — you can always pick a different location in the dialog, the output folder is only a suggestion.

- **Absolute path** (e.g. `C:\Photos\Numbered`): must already exist; best set via the "Browse..." button.
- **Relative path** (e.g. `Numbered` or `Numbered\2024`): used as a subfolder right next to the respective original photo, created automatically if needed — handy if you process photos from several different folders and want the numbered versions collected locally in a subfolder each, rather than all in one fixed folder.

### 9.4 File Name When Saving

In Settings (tab **Export**) you can additionally set a suffix that AutoNumber automatically appends to the file name (default: `_num`), keeping the original and the edited version clearly separated. An existing original is never overwritten.

### 9.5 Reopening for Editing

- Already-edited files (JPG, PDF) can be reloaded and edited further at any time via **File → Open...**.
- Layout, element visibility, font sizes, and name assignments are restored.
- Since it's no longer the original photo, **Save** is available immediately afterward.

[![Video](Pictures/video.svg)](https://www.youtube.com/watch?v=sYOpCIm5LBI) Video on YouTube: [Saving and editing again later](https://www.youtube.com/watch?v=sYOpCIm5LBI), 33 seconds, German captions, no sound.

### 9.6 Numbering Several Images

You can number many photos in one go, for example a whole digitized album. The names are added later by opening the results one by one.

To open the window:

- **File → Number several images...** ("Mehrere Bilder nummerieren...")
- drag several images or a folder into the program window or onto the program icon
- select several images or a folder in Windows Explorer and choose **Send to → AutoNumber** (see [10.8](#108-explorer))

An image that is already open is not affected, and you can keep working on it in the meantime.

1. Use **Folder...** ("Ordner...") or **Images...** ("Bilder...") to choose what to number. With **include subfolders** ("mit Unterordnern"), the images in them are numbered too; the folder structure is kept in the target folder.
2. Check the **target folder** ("Zielordner"). The suggestion is the output folder from Settings (see [9.3](#93-custom-output-folder)), otherwise the subfolder `Nummeriert`.
3. Choose JPG or PDF as the format.
4. Choose whether AutoNumber creates a **name template** ("Namensvorlage") for filling in the names, as a Word document or text (see [9.7](#97-name-template-for-others)): **per image** ("je Bild"), **a common one for all images** ("eine gemeinsame für alle Bilder") or **both** ("beides").
5. For sharing, you can **combine all generated images in a ZIP file** ("Alle erzeugten Bilder in einer ZIP-Datei zusammenfassen"). The target folder then only contains the ZIP file, which also includes the name templates. With **also save the images individually** ("Bilder zusätzlich einzeln speichern") you get both.
6. Click **Start** ("Starten").

The list shows the result for each image. Double-click a line to open the image in AutoNumber, for example to correct numbers.

![Window for numbering several images after a run](Pictures/09c_mehrere_bilder.png)

- Font, colors, type of numbering and the other defaults come from Settings (see [Chapter 10](#10-settings)). Faces are always searched for, even if automatic detection is switched off there.
- Nothing is overwritten. If a file already exists, the new one gets a number, e.g. `Photo_num (2).jpg`.
- Images already saved with AutoNumber (JPG and PDF) are not numbered again. They do get a name template with the existing names filled in, and are added to the ZIP file unchanged.
- Images without detected faces appear in the list but are not saved. After an error, the next image is processed.
- No CSV or JSON files are created here. They are created as usual when you save an image with its names (see [Chapter 11](#11-csvjson-metadata-export)).
- **Cancel** ("Abbrechen") only finishes the current image. Images saved individually up to then are kept, no ZIP file is created.

[![Video](Pictures/video.svg)](https://www.youtube.com/watch?v=FFLpG0M2FVI) Video on YouTube: [Numbering many images at once](https://www.youtube.com/watch?v=FFLpG0M2FVI), 51 seconds, German captions, no sound.

### 9.7 Name Template for Others

Relatives or friends often know who is in a photo. With a name template they can fill in the names without having AutoNumber. Names you already know are filled in.

- For the open image: **File → Export name template...** ("Namensvorlage exportieren...")
- For many images at once: in the window for numbering several images (see [9.6](#96-numbering-several-images))

There are two formats:

- **Word (.docx):** contains the photo with its numbers, in a size suitable for e-mail, and a table with **No.**, **Name** and **Remark**. It can be filled in on the computer or printed. The headings and instructions are in German.
- **Text (.txt):** one line per person, for example `4 = Maria Huber`, suitable for pasting into e-mails and messengers. Send the numbered image along with it.

Title, description, image ID and row dividers are included if present. The names appear in the template as they do in the image's name list, i.e. with the details chosen there under **Details** (see [7.1](#71-person-details)); the reference is never included. You enter the returned names in AutoNumber yourself.

![Name template as a Word document](Pictures/09d_namensvorlage_word.png)

*The name template as a Word document.*

[![Video](Pictures/video.svg)](https://www.youtube.com/watch?v=tyo82w1ym4A) Video on YouTube: [Name template: others enter the names](https://www.youtube.com/watch?v=tyo82w1ym4A), 31 seconds, German captions, no sound.

### 9.8 Saving a Copy Without Details

The details of the persons (see [7.1](#71-person-details)) are not only visible in the image but also stored invisibly in the saved file. To pass on an image that contains only the names, choose **File → "Kopie ohne Details speichern..."** (save a copy without details).

<img src="Pictures/09e_kopie_ohne_details.png" alt="File menu with the entry for saving a copy without details" width="302">

- The copy (JPG or PDF) contains the names but no details: neither printed nor in the embedded data.
- The suggested file name is the name of your file with `_ohne_Details` added.
- The open image keeps its details, and **Save** keeps writing to your own file.
- The menu entry is only active when at least one person has details.

---

## 10. Settings

Open **Settings** via **File → Settings...**. The dialog is organized into seven tabs. Values set here are defaults for new images and never override the values of an already-edited (saved) image.

For most users the built-in defaults work fine – checking Settings is mainly worthwhile if you're processing a series of similar photos and want to set your own default sizes/colors once.

### 10.1 Formatting

AutoNumber automatically computes a base font size from the image's resolution and dimensions when it's loaded. The sliders in this tab each set a factor relative to that base (100% = base size).

For each of the following blocks you can set font size, font color, and background color; for numbers, also the border color:

- Numbers (incl. border color)
- Title
- Description
- Image ID
- Name list

For title and description you also set the **alignment** (left-aligned, centred, right-aligned) here, as the default for new images.

Position and layout of the name list have a tab of their own (see [10.2](#102-name-list)).

The **"Apply to current image"** button immediately applies all default values set here to the currently open image.

![Settings – Formatting tab](Pictures/10a_einstellungen_formatierung.png)

### 10.2 Name List

Here you set where the name list of new images sits and how it is laid out (see [Chapter 7](#7-name-list)):

- **Position:** below the image or to its right, with the width of the side list
- **Layout:** table or running text, with alignment, number text and line break per row; the **number of columns** of the table
- **Numbers without a name:** whether they are shown, and otherwise the text of the **summary line** ("Sammelzeile")
- **Person details** ("Details zur Person"): what follows the name: only the name, the life dates or all details (see [7.1](#71-person-details))
- **Row dividers** and **row text**

Font size and colours of the name list are set on the *Formatting* tab. The **"Apply to current image"** button works as it does there.

![Settings – Name list tab](Pictures/10h_einstellungen_namensliste.png)

### 10.3 Visibility

Sets which elements are visible by default on newly opened images:

- Show title
- Show description
- Show image ID
- Show name list

These settings only affect new images; visibility can be adjusted per image at any time via the eye icons in the text/list area. The **"Apply"** button immediately applies the chosen defaults to the currently open image.

![Settings – Visibility tab](Pictures/10b_einstellungen_sichtbarkeit.png)

### 10.4 Detection

This tab controls automatic face detection for newly opened images:

- **Detect faces automatically on opening:** turns automatic detection on opening on/off. "Redetect faces" still works when automatic detection is off.
- **Numbering ("Nummerierung"):** sets the numbering type for newly opened images: **by row**, **left to right** or **manual numbering** (see [6.2](#62-adding-moving-and-deleting-numbers)). For the current image, choose it in the main window.
- **Start with the bottom row:** sets the **default** counting direction for newly opened images (see [6.3](#63-row-mode)). When off, numbering starts at the top row as before; when on, at the bottom row. Within a row, counting always runs left to right. Like the label position, this change doesn't affect an image that's already open – use the number formatting dialog for that (see [6.4](#64-formatting)).

**Label position on the face:** A 3×3 grid sets the **default** for where the number label is centered within the detected face on freshly opened images (e.g., top-left, center, bottom-right) – the default is "bottom center" (slightly below the chin). As with every other value on this page, your selection is saved as the default immediately; there's no "Redetect" button here, since the change doesn't affect an image that's already open. To adjust the position for the **currently open image** and redetect faces with it, use the number labels' formatting dialog instead (see [Chapter 6.4](#64-formatting)).

Face detection runs entirely locally on your computer: no images or data are ever sent over the internet, and no internet connection is required. AutoNumber uses a proven method from the OpenCV image-processing library that's specialized for face detection. It reliably detects faces even in old or scanned photos – with turned heads, small or blurry faces, and uneven lighting. The detection threshold is fixed at a value that works well for the vast majority of photos, and is therefore not adjustable in Settings.

For technically interested users: a detailed explanation of the method is available in the official [OpenCV documentation on YuNet](https://docs.opencv.org/4.x/df/d20/classcv_1_1FaceDetectorYN.html).

![Settings – Detection tab](Pictures/10c_einstellungen_erkennung.png)

### 10.5 Image Size

This tab ("Bildgröße") sets how large the photo in the numbered picture (JPG or PDF) may become.

- **Maximum size:** a value in megapixels (1–500, default: **24**). 24 megapixels is about an A3 sheet at 300 dpi — plenty for identifying people, even in large group photos.

If a photo or scan is larger than this value, AutoNumber brings it down to this size **when it is opened** and works only with the reduced image from then on: the preview, face detection and the saved JPG/PDF all have this size. This keeps the generated files manageable even for high-resolution archive scans (for e-mail or a forum, say) and keeps the program responsive. **Your original file is never changed.** Photos smaller than the value are left as they are.

If you want to number photos from a high-resolution camera (e.g. 45 or 60 megapixels) at full size, set a correspondingly higher value.

**Caution:** Very high values can make AutoNumber very slow, make face detection unreliable, or — depending on the available memory — crash the program with an error message or without any message at all. Expect crashes from about 200 megapixels. The saved files grow accordingly, too.

The setting applies to newly opened photos. JPG or PDF files already saved with AutoNumber always open at their saved size, whatever value is set here.

![Settings – Image Size tab](Pictures/10f_einstellungen_bildgroesse.png)

### 10.6 Export

- **Default format for "Save As":** JPG or PDF — sets which format is preselected in the Save As dialog (see [9.2](#92-save-as)).
- **Suffix for saved files:** automatically appended to the file name when saving (default: `_num`), e.g. also `revision_01` or empty for no suffix.
- **Use custom output folder:** suggests a configured folder instead of the photo's own folder in the Save As dialog (absolute or relative — see [9.3](#93-custom-output-folder)).
- **CSV (Excel) data** / **JSON data:** enables the additional metadata export when saving (see [Chapter 11](#11-csvjson-metadata-export)).

![Settings – Export tab](Pictures/10d_einstellungen_export.png)

### 10.7 Log

AutoNumber records its main steps — files opened and saved, AutoNum data found, faces detected, warnings and errors — in a log file. It contains no image content or names, only file names and technical details. If something doesn't work as expected, this file helps with troubleshooting: please attach it to your bug report. **Help → Open log file** opens the current file in your default text editor.

![Help menu with Open log file](Pictures/12_hilfe_menu.png)

- **Write log:** turns the log file on or off (default: on).
- **Log file location:** leave empty for the default location `%AppData%\AutoNum\autonum.log`, or pick another file via **Browse...**. Once the file grows beyond about 1 MB, it is set aside as `autonum.log.1` at the next start and a new one is begun.

![Settings – Log tab](Pictures/10e_einstellungen_protokoll.png)

### 10.8 Explorer

- **Show AutoNumber in the "Send to" menu:** adds AutoNumber to the **Send to** menu of Windows Explorer (default: off). Then right-click an image and choose **Send to → AutoNumber**. With several images or a folder, the window for numbering several images opens (see [9.6](#96-numbering-several-images)). On Windows 11, **Send to** is under **Show more options**.

The setting applies to the current Windows user and also works with the ZIP version. Before you delete the ZIP version, switch the entry off again. Windows shows it for all file types, but AutoNumber only opens the supported formats (see [Chapter 4](#4-opening-an-image)).

![Settings – Explorer tab](Pictures/10g_einstellungen_explorer.png)

---

## 11. CSV/JSON Metadata Export

There are two ways to get metadata as a separate `.csv` or `.json` file:

- **Automatically when saving:** Enable "CSV (Excel) data" and/or "JSON data" in Settings (tab **Export**). From then on, every **Save** and **Save As...** additionally generates a same-named `.csv` and/or `.json` file alongside the image/PDF file.
- **On demand, independent of saving:** Choose **File → Export Metadata...**. A Save dialog opens where you choose the location and file name; whether a CSV or JSON file is created follows the extension you pick. This path is independent of the toggles in Settings — handy if, say, you only updated the name list and don't want to re-save the image just for that.

This metadata includes:
- Title
- Description
- Image ID
- Name list (No. / Name)
- Person details, if entered (see [7.1](#71-person-details)): birth and death with date and place, note and reference. The CSV file gets six more columns for them.

**Use case (further processing):**
The metadata can be further processed in **Excel**, **databases**, or other applications.

Example:
- You search a database or Excel table for a name.
- The result gives you the **image ID** of the photo that person appears in.
- Using the associated **number** in the image, you can uniquely identify the person in the photo.

![CSV metadata in Excel](Pictures/11a_csv_export.png)

*The exported CSV file, opened in Excel.*

![JSON metadata](Pictures/11b_json_export.png)

*The exported JSON file, opened in a text/code editor.*

Note:
- For plain viewing, printing, or simple sharing, you can also save without metadata export.
- For analysis, archiving, and structured search, exporting **with** metadata is recommended.

---

## 12. AI Assistant

With the AutoNumber extension an AI assistant (a chat program such as Claude Desktop or another one that supports the MCP standard) can read your numbered images and, if you allow it, add to them. You write in plain language what you want, for example:

> Which pictures show Anna Bakke? Show them to me with her number marked.

> My cousin sent me the names for this photo. Please enter them.

The assistant works with the files you saved with AutoNumber (JPG and PDF). AutoNumber itself does not have to be open.

*This feature is new and still being tried out. The example names in this chapter are invented. The extension's settings and the texts in the images are German, as in the app.*

[![Video](Pictures/video.svg)](https://www.youtube.com/watch?v=LfLcLpZbel0) Video on YouTube: [Labelling pictures with the AI assistant](https://www.youtube.com/watch?v=LfLcLpZbel0), 4 minutes, German, no sound. It shows the screen recording of a real session: entering names from an e-mail, matching them with the family tree, finding a person on several pictures.

### 12.1 What the Assistant Can Do

| Task | Example |
|---|---|
| **List images** | All numbered images of a folder with title, description, numbers, rows, names and details |
| **Find persons** | Find a person by name, place, date or reference in all images; umlauts, upper and lower case and the order of the words do not matter |
| **Show images** | Show an image in the chat, with numbers marked in red or cut down to one person if you like |
| **Enter names** | Enter, change or remove the names of numbers |
| **Enter details** | Enter birth and death (date and place), note and reference of a person (see [section 7.1](#71-person-details)) |
| **Change title and description** | Set the title and the description of an image |
| **Undo a change** | Bring back the state before a change |

The assistant does everything else itself: matching spellings, building tables, reading an e-mail, searching your family tree. The extension gives it the data from the images and saves changes the way AutoNumber would: the name list in the image is redrawn, and the file opens in AutoNumber as usual afterwards.

**What the assistant cannot do:**

- number photos, move or delete numbers
- change fonts, colours, the position of the name list or other settings
- read files outside the picture folders you chose

Use AutoNumber for these, as before.

### 12.2 Setting Up

The extension is a so-called **MCP server**: a small program on your PC through which a chat program reaches your images. MCP is an open standard that many chat programs support, so the extension is not tied to one provider; so far it has been tried with Claude Desktop.

You need:

- a Windows PC on which AutoNumber runs,
- a chat program that is **installed on the PC** and can start **local** MCP servers. An assistant that only runs in the browser cannot reach the files on your PC,
- the file `AutoNumber-MCP-0.9.0.mcpb` (or a newer version) from the [releases page](https://github.com/luni64/AutoNum/releases/latest).

How an extension is added differs from program to program and changes often. So the best way is to ask your assistant itself, for example:

> I want to set up the local MCP server from the file AutoNumber-MCP-0.9.0.mcpb in this program. How do I do that, step by step?

The programs use different words for it: extension, connector, plugin, tool or MCP server. Some open the file with a double-click, in others you enter the program `autonum.exe` it contains by hand; the details are in the [README file on GitHub](https://github.com/luni64/AutoNum/blob/main/AutoNumberCli/README.md).

You decide two things when setting up:

- **Picture folders** ("Bilderordner"): the folders that hold your numbered images. Subfolders are included; the extension reads nothing outside them.
- **Allow changes** ("Änderungen erlauben"): leave this switched off at first. The assistant can then only read.

You can change both later in the extension's settings.

### 12.3 Privacy

- The extension runs on your PC and reads only in the picture folders you chose.
- What the assistant reads or shows (names, details, titles, images) becomes part of the chat and is therefore **sent to the provider of the AI assistant**. Choose the picture folders accordingly.
- AutoNumber itself still sends no data to the internet.

### 12.4 Changes: Look First, Then Agree

As long as **"Änderungen erlauben"** is switched off, the assistant cannot change anything. Switched on:

1. **Preview:** The assistant first shows you what would change, with the old and the new text. Nothing is written at this point.
2. **Agreement:** It writes the file only after you agree.
3. **Backup:** Before every change the file is copied to the subfolder `AutoNumber-Sicherung` next to the image, with date and time in its name.
4. **Undo:** You can ask the assistant at any time to take a change back.

Also:

- The assistant does not change an image that is open in AutoNumber. Close it there first.
- A JPG is compressed anew every time it is saved. Give the assistant all changes to one image at once where possible.
- The JPG and the PDF of the same photo are two files. A change to one does not change the other.
- How much of the details the image shows (only the name, the life dates or everything) stays as you set it in AutoNumber. The assistant tells you when details are saved but not visible in the image.

### 12.5 Examples

The following requests are only examples, meant to show what is possible. No particular wording is needed: tell the assistant in your own words what you want. Folder and file names are examples too. "My pictures" means the picture folders you set up; you can also name a subfolder, such as "in the folder Bakke".

#### 12.5.1 Getting an Overview

> Which numbered images are in my picture folders? Give me a list with title, number of persons and how many of them have a name.

> Which images still lack names? Start with those where the fewest are missing.

> Create an Excel table of all persons in my pictures with the columns image, file, number, row, name, year of birth and year of death.

> Are there photos that exist twice, for example as JPG and as PDF? Do the names differ between the two versions?

#### 12.5.2 Finding Persons

> Which pictures show Anna Bakke? Show me each one with her number marked.

> Show me Ole Haugen in the picture "Familie im Garten" as a close-up.

> Who is in the second row of the picture "Familie im Garten"?

> Who in my pictures was born in Sogndal?

> Which pictures show Anna Bakke and Lars Bakke together?

> Are there persons who are spelled differently on different pictures, for example once with and once without the birth name?

> There are two persons called Ole Haugen in my pictures. How can I tell them apart?

#### 12.5.3 Entering Names

> In the picture "Familie im Garten", enter "Kari Moen, née Lien" for number 4.

> Number 7 is not Lars but Lasse Bakke. Please correct it.

> I am no longer sure about number 12. Take the name out again.

The assistant takes names from an e-mail or a filled-in name template (see [section 9.7](#97-name-template-for-others)) when you paste the text into the chat or attach the file:

> My cousin wrote to me about the picture "Familie im Garten":
>
> "Hello, I had a look at the photo. Number 4 is Aunt Kari, 9 should be Sigrid Dahl, and the man with the beard, 18, is Grandfather Ole. Number 20 is probably Knut as a little boy, but I am not sure."
>
> Please enter the names. Mark uncertain ones with a question mark.

Matching two versions whose numbers do not agree works as well:

> I renumbered the photo "Schulklasse"; the file is Schulklasse_neu_num.jpg. The names are still in the old file Schulklasse_num.jpg, but with different numbers. Transfer the names to the new file by the positions of the persons, and show me the matching first.

#### 12.5.4 Adding Details

> For number 3 in the picture "Familie im Garten" enter: born 2.3.1887 in Sogndal, died 1961 in Bergen, sister of Lars Bakke.

> I am attaching an extract from my family tree (GEDCOM file). Add birth and death dates and the reference from the family tree to the persons in the picture "Familie im Garten". Ask me when more than one person fits, and enter nothing that is not in the family tree.

> Which persons in my pictures still have no birth date?

> Check the life dates in the picture "Familie im Garten": do the ages of the persons fit a photo taken around 1910?

> The death date of number 7 is uncertain. Change it to "vor 1930".

#### 12.5.5 Title and Description

> Suggest a title and a short description for the picture "Familie im Garten": occasion, place, approximate year and who is shown. Enter them only when I agree.

> Add to the description of the picture that the photo comes from the estate of Ingrid Haugen.

#### 12.5.6 Passing On and Asking

> What is still open in the picture "Familie im Garten"? Put together the questions I should ask my aunt on my next visit.

> Make a list of all pictures that show Ole Haugen, with title and number, to paste into my family chronicle.

#### 12.5.7 Undoing

> Undo the last change to the picture "Familie im Garten".

> Which earlier states exist of the picture "Familie im Garten"?

#### 12.5.8 Ready-Made Requests

The extension comes with three ready-made requests (in German) that you only have to send. Where to find them depends on the chat program, usually in a menu at the input field:

- **"Namensliste als Tabelle":** all persons of a folder as an Excel table
- **"Wer ist noch unbekannt?":** the numbers without a name, per image
- **"Person auf den Bildern suchen":** find a person and show them in the pictures

### 12.6 How a Change Goes

An example with the e-mail from 5.3. The assistant's wording differs from case to case.

**You:** My cousin wrote to me about the picture "Familie im Garten": "Number 4 is Aunt Kari, 9 should be Sigrid Dahl, and the man with the beard, 18, is Grandfather Ole." Please enter the names.

**Assistant:** I found the picture: Familie_im_Garten_num.jpg, 24 persons. I would enter the following:

| No. | now | new |
|---|---|---|
| 4 | (empty) | Kari Moen |
| 9 | (empty) | Sigrid Dahl |
| 18 | (empty) | Ole Haugen |

For numbers 4 and 18 the e-mail gives only the first name. The picture already has "Johan Moen" and "Olav Haugen", so I assumed the surnames Moen and Haugen. Is that right, and shall I enter the names?

**You:** Yes, that is right. Please enter them.

**Assistant:** Done. The name list in the picture has been redrawn. The earlier state is in the folder AutoNumber-Sicherung; tell me if I should take the change back.

### 12.7 Tips

- **Say where the information comes from.** The assistant should enter only what you give it or what your records say, and guess nothing. If in doubt, ask it explicitly to check back with you when something is unclear.
- **Read the preview.** It shows every old and new text. This is the moment when a mistake is easiest to correct.
- **Mark uncertain information.** Dates are free text: "um 1854" (about 1854), "vor 1860" (before 1860) or a question mark after a name stay exactly as entered.
- **Same names:** mother and daughter or father and son often carry the same name. A search hit is a match of the name, not proof that it is the same person. Details and the reference from the family tree program help to tell them apart.
- **One image after the other.** With many changes this keeps the preview manageable.

### 12.8 If Something Does Not Work

**The assistant finds no images.**
Check the picture folders in the extension's settings. Only JPG and PDF files saved with AutoNumber are found; a photo without numbers has to be numbered in AutoNumber first.

**The assistant reports that changes are switched off.**
Switch on **"Änderungen erlauben"** in the extension's settings.

**The assistant reports that the file is open in AutoNumber.**
Close the image in AutoNumber and ask the assistant to try again.

**The names or details entered do not appear in the image.**
The name list is hidden for this image, or "Nur Name" or "Lebensdaten" is chosen under **Details**. The information is saved; change the display in AutoNumber (see [Chapter 7](#7-name-list)).

**A very old image cannot be changed or shown.**
Files from very early AutoNumber versions do not contain the original photo. Open such a file once in AutoNumber and save it again.

**A change was wrong.**
Ask the assistant to undo it. The earlier states are also ordinary files in the subfolder `AutoNumber-Sicherung`.

---

## 13. Tips for Genealogy Research

- Finish working on the photo before entering names: first the **orientation** (rotate), then set up **row mode** if needed and fine-tune the number label positions. Row mode and label positions can still be changed later, but it's more efficient to do this before assigning names.
- Use the **image ID** for references (archive, album page, source).
- Use short, clear name forms and enter birth and death dates as details (see [7.1](#71-person-details)). The name list stays readable, and the person can still be identified later.
- Save intermediate steps as an editable file (PDF) if you're still uncertain about some people.
- Hover the mouse over a number to see the assigned name as a tooltip – a quick way to check assignments, especially on photos with many people.

---

## 14. Frequently Asked Questions (FAQ)

**Faces weren't detected – what now?**
- Check the orientation and image quality.
- Use "Redetect faces."
- If the result is still unsuitable: "Delete all" and place numbers manually.

**The numbering order doesn't match the rows in the photo?**
- Use row mode (see [6.3](#63-row-mode)) to set row boundaries directly in the image.
- If counting should start with the front row instead of the top one, enable "Start with the bottom row" – for the current image in the number formatting dialog (see [6.4](#64-formatting)), or as the default for new images in Settings (see [10.4](#104-detection)).

**The name list looks too small/large?**
- Open the name list's formatting dialog (gear icon) and adjust the size.

**Why does a warning appear before opening/rotating/deleting/redetecting?**
- To prevent names already entered and numbers set by hand (with **manual numbering**) from being lost accidentally.

---

## 15. Installation

AutoNumber is available for download on the [GitHub releases page](https://github.com/luni64/AutoNum/releases). Each version offers two download options:

1. **ZIP archive (portable):** Download the ZIP file and extract it to any folder on your PC. Then start AutoNumber by double-clicking `AutoNum.exe` – no installation required.
2. **Installer:** Download the setup file (`.exe`) and run it. The installer sets up AutoNumber like a regular Windows application, including a Start menu entry.

Both options contain the same program version – which one you choose is purely a matter of preference. The ZIP archive is handy, for example, for running from a USB stick without leaving traces on the PC; the installer is more convenient for permanent use on a PC.

---

## 16. Appendix

### 16.1 Keyboard and Mouse Quick Reference

| Action | Control |
|---|---|
| Pan image | Drag with left mouse button |
| Zoom | Mouse wheel |
| New number label | Right-click on empty image area |
| Delete number label | Right-click on existing label |
| Move all labels together | Ctrl + drag label |
| Move row boundary | Drag the line |
| Tilt row boundary | Drag an endpoint |
| Save | Ctrl+S |

### 16.2 Version Note

This manual describes AutoNumber V2.6. It will be extended with more screenshots and examples as needed.

---

## 17. Image Credits

The example photos in this manual are historical photographs from Wikimedia Commons. They are in the public domain because the photographer died more than 70 years ago, or because the photograph was taken anonymously more than 100 years ago; for the banner picture, the archive that holds it knows of no copyright restrictions. For the manual they were edited with AutoNumber: numbers, names and texts were added, and some pictures are cropped.

**All names in the examples are fictitious.** They do not refer to the people shown.

| Picture | Used in | Credit |
|---|---|---|
| School class, Hebenshausen, Germany, 1910 | [Chapter 2](#2-interface-overview), [7](#7-name-list), [9.2](#92-save-as), [9.7](#97-name-template-for-others) | Photo: unknown photographer, Hebenshausen 1910 / heimatgeschichte-hebenshausen.de, public domain, via [Wikimedia Commons](https://commons.wikimedia.org/?curid=153733056) |
| Family in a garden, Norway, c. 1900–1922 | [Chapter 6.3](#63-row-mode), [7](#7-name-list) | Photo: Knut A. Aaning (1880–1922) / Fylkesarkivet i Sogn og Fjordane, public domain, via Wikimedia Commons ([file](https://commons.wikimedia.org/?curid=25675203)) |
| Student group, Wake Forest College, North Carolina, c. 1910s | Banner | Photo: J. C. Knowles Collection, PhC.182, State Archives of North Carolina, no known copyright restrictions, via [Wikimedia Commons](https://commons.wikimedia.org/?curid=54991396) |
| Wedding party, large part of the plate destroyed, Norway, c. 1900–1922 | [Chapter 6.5](#65-old-and-damaged-photos) | Photo: Knut A. Aaning (1880–1922) / Fylkesarkivet i Sogn og Fjordane, public domain, via Wikimedia Commons ([file](https://commons.wikimedia.org/?curid=30457032)) |
| Wedding party, plate with stains and holes, Norway, c. 1900–1922 | [Chapter 6.5](#65-old-and-damaged-photos) | Photo: Knut A. Aaning (1880–1922) / Fylkesarkivet i Sogn og Fjordane, public domain, via Wikimedia Commons ([file](https://commons.wikimedia.org/?curid=30457030)) |
