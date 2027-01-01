# AutoNumber and AI Assistants

*[Deutsche Version](KI-ASSISTENT.md) · [Back to the manual](MANUAL_EN.md)*

With the AutoNumber extension an AI assistant (a chat program such as Claude Desktop) can read your numbered images and, if you allow it, add to them. You write in plain language what you want, for example:

> Which pictures show Anna Bakke? Show them to me with her number marked.

> My cousin sent me the names for this photo. Please enter them.

The assistant works with the files you saved with AutoNumber (JPG and PDF). AutoNumber itself does not have to be open.

*This feature is new and still being tried out. The example names on this page are invented. The extension's settings and the texts in the images are German, as in the app.*

---

## 1. What the Assistant Can Do

| Task | Example |
|---|---|
| **List images** | All numbered images of a folder with title, description, numbers, rows, names and details |
| **Find persons** | Find a person by name, place, date or reference in all images; umlauts, upper and lower case and the order of the words do not matter |
| **Show images** | Show an image in the chat, with numbers marked in red or cut down to one person if you like |
| **Enter names** | Enter, change or remove the names of numbers |
| **Enter details** | Enter birth and death (date and place), note and reference of a person (see [manual 7.1](MANUAL_EN.md#71-person-details)) |
| **Change title and description** | Set the title and the description of an image |
| **Undo a change** | Bring back the state before a change |

The assistant does everything else itself: matching spellings, building tables, reading an e-mail, searching your family tree. The extension gives it the data from the images and saves changes the way AutoNumber would: the name list in the image is redrawn, and the file opens in AutoNumber as usual afterwards.

**What the assistant cannot do:**

- number photos, move or delete numbers
- change fonts, colours, the position of the name list or other settings
- read files outside the picture folders you chose

Use AutoNumber for these, as before.

---

## 2. Setting Up

You need a Windows PC on which AutoNumber runs, and the chat program **Claude Desktop**.

1. Install Claude Desktop and sign in.
2. Download the file `AutoNumber.mcpb` from the [releases page](https://github.com/luni64/AutoNum/releases/latest).
3. Open the file with a double-click, or drag it into Claude Desktop under **Settings → Extensions**.
4. During installation choose your **picture folders** ("Bilderordner"): the folders that hold your numbered images. Subfolders are included.
5. Leave **"Änderungen erlauben"** (allow changes) switched off at first. The assistant can then only read.

You can change both later in the extension's settings.

For other chat programs that support the MCP protocol, the extension can be set up by hand. The technical description is in the [README file on GitHub](https://github.com/luni64/AutoNum/blob/main/AutoNumberCli/README.md).

---

## 3. Privacy

- The extension runs on your PC and reads only in the picture folders you chose.
- What the assistant reads or shows (names, details, titles, images) becomes part of the chat and is therefore **sent to the provider of the AI assistant**. Choose the picture folders accordingly.
- AutoNumber itself still sends no data to the internet.

---

## 4. Changes: Look First, Then Agree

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

---

## 5. Examples

Folder and file names are examples. "My pictures" means the picture folders you set up; you can also name a subfolder, such as "in the folder Bakke".

### 5.1 Getting an Overview

> Which numbered images are in my picture folders? Give me a list with title, number of persons and how many of them have a name.

> Which images still lack names? Start with those where the fewest are missing.

> Create an Excel table of all persons in my pictures with the columns image, file, number, row, name, year of birth and year of death.

> Are there photos that exist twice, for example as JPG and as PDF? Do the names differ between the two versions?

### 5.2 Finding Persons

> Which pictures show Anna Bakke? Show me each one with her number marked.

> Show me Ole Haugen in the picture "Familie im Garten" as a close-up.

> Who is in the second row of the picture "Familie im Garten"?

> Who in my pictures was born in Sogndal?

> Which pictures show Anna Bakke and Lars Bakke together?

> Are there persons who are spelled differently on different pictures, for example once with and once without the birth name?

> There are two persons called Ole Haugen in my pictures. How can I tell them apart?

### 5.3 Entering Names

> In the picture "Familie im Garten", enter "Kari Moen, née Lien" for number 4.

> Number 7 is not Lars but Lasse Bakke. Please correct it.

> I am no longer sure about number 12. Take the name out again.

The assistant takes names from an e-mail or a filled-in name template (see [manual 9.7](MANUAL_EN.md#97-name-template-for-others)) when you paste the text into the chat or attach the file:

> My cousin wrote to me about the picture "Familie im Garten":
>
> "Hello, I had a look at the photo. Number 4 is Aunt Kari, 9 should be Sigrid Dahl, and the man with the beard, 18, is Grandfather Ole. Number 20 is probably Knut as a little boy, but I am not sure."
>
> Please enter the names. Mark uncertain ones with a question mark.

Matching two versions whose numbers do not agree works as well:

> I renumbered the photo "Schulklasse"; the file is Schulklasse_neu_num.jpg. The names are still in the old file Schulklasse_num.jpg, but with different numbers. Transfer the names to the new file by the positions of the persons, and show me the matching first.

### 5.4 Adding Details

> For number 3 in the picture "Familie im Garten" enter: born 2.3.1887 in Sogndal, died 1961 in Bergen, sister of Lars Bakke.

> I am attaching an extract from my family tree (GEDCOM file). Add birth and death dates and the reference from the family tree to the persons in the picture "Familie im Garten". Ask me when more than one person fits, and enter nothing that is not in the family tree.

> Which persons in my pictures still have no birth date?

> Check the life dates in the picture "Familie im Garten": do the ages of the persons fit a photo taken around 1910?

> The death date of number 7 is uncertain. Change it to "vor 1930".

### 5.5 Title and Description

> Suggest a title and a short description for the picture "Familie im Garten": occasion, place, approximate year and who is shown. Enter them only when I agree.

> Add to the description of the picture that the photo comes from the estate of Ingrid Haugen.

### 5.6 Passing On and Asking

> Write an e-mail to my aunt asking for the missing names in the picture "Familie im Garten". Name the numbers that are still open.

> Make a list of all pictures that show Ole Haugen, with title and number, to paste into my family chronicle.

### 5.7 Undoing

> Undo the last change to the picture "Familie im Garten".

> Which earlier states exist of the picture "Familie im Garten"?

### 5.8 Ready-Made Requests

In the input field of Claude Desktop, under the plus symbol at **AutoNumber**, there are three ready-made requests (in German) that you only have to send:

- **"Namensliste als Tabelle":** all persons of a folder as an Excel table
- **"Wer ist noch unbekannt?":** the numbers without a name, per image
- **"Person auf den Bildern suchen":** find a person and show them in the pictures

---

## 6. How a Change Goes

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

---

## 7. Tips

- **Say where the information comes from.** The assistant should enter only what you give it or what your records say, and guess nothing. If in doubt, ask it explicitly to check back with you when something is unclear.
- **Read the preview.** It shows every old and new text. This is the moment when a mistake is easiest to correct.
- **Mark uncertain information.** Dates are free text: "um 1854" (about 1854), "vor 1860" (before 1860) or a question mark after a name stay exactly as entered.
- **Same names:** mother and daughter or father and son often carry the same name. A search hit is a match of the name, not proof that it is the same person. Details and the reference from the family tree program help to tell them apart.
- **One image after the other.** With many changes this keeps the preview manageable.

---

## 8. If Something Does Not Work

**The assistant finds no images.**
Check the picture folders in the extension's settings. Only JPG and PDF files saved with AutoNumber are found; a photo without numbers has to be numbered in AutoNumber first.

**The assistant reports that changes are switched off.**
Switch on **"Änderungen erlauben"** in the extension's settings.

**The assistant reports that the file is open in AutoNumber.**
Close the image in AutoNumber and ask the assistant to try again.

**The names or details entered do not appear in the image.**
The name list is hidden for this image, or "Nur Name" or "Lebensdaten" is chosen under **Details**. The information is saved; change the display in AutoNumber (see [manual chapter 7](MANUAL_EN.md#7-name-list)).

**A very old image cannot be changed or shown.**
Files from very early AutoNumber versions do not contain the original photo. Open such a file once in AutoNumber and save it again.

**A change was wrong.**
Ask the assistant to undo it. The earlier states are also ordinary files in the subfolder `AutoNumber-Sicherung`.
