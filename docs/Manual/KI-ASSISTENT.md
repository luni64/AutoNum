# AutoNumber und KI-Assistenten

*[English version](AI_ASSISTANT_EN.md) · [Zurück zum Handbuch](index.md)*

Mit der AutoNumber-Erweiterung kann ein KI-Assistent (ein Chat-Programm wie Claude Desktop) Ihre nummerierten Bilder lesen und, wenn Sie es erlauben, ergänzen. Sie schreiben in normaler Sprache, was Sie möchten, zum Beispiel:

> Auf welchen Bildern ist Anna Bakke zu sehen? Zeig sie mir mit markierter Nummer.

> Meine Cousine hat mir die Namen zu diesem Foto geschickt. Trag sie bitte ein.

Der Assistent arbeitet mit den Dateien, die Sie mit AutoNumber gespeichert haben (JPG und PDF). AutoNumber selbst muss dazu nicht geöffnet sein.

*Diese Funktion ist neu und wird noch erprobt. Die Beispielnamen auf dieser Seite sind frei erfunden.*

---

## 1. Was der Assistent kann

| Aufgabe | Beispiel |
|---|---|
| **Bilder auflisten** | Alle nummerierten Bilder eines Ordners mit Titel, Beschreibung, Nummern, Reihen, Namen und Details |
| **Personen suchen** | Eine Person über Namen, Ort, Datum oder Kennung in allen Bildern finden; Umlaute, Groß- und Kleinschreibung und die Reihenfolge der Wörter spielen keine Rolle |
| **Bilder zeigen** | Ein Bild im Chat anzeigen, auf Wunsch mit rot markierten Nummern oder als Ausschnitt um eine Person |
| **Namen eintragen** | Namen zu Nummern eintragen, ändern oder entfernen |
| **Details eintragen** | Geburt und Tod (Datum und Ort), Zusatz und Kennung einer Person eintragen (siehe [Handbuch 7.1](index.md#71-details-zur-person)) |
| **Titel und Beschreibung ändern** | Überschrift und Beschreibung eines Bildes setzen |
| **Änderung rückgängig machen** | Den Stand vor einer Änderung zurückholen |

Alles Weitere erledigt der Assistent selbst: Schreibweisen abgleichen, Tabellen erstellen, eine E-Mail auswerten, Ihren Stammbaum durchsuchen. Die Erweiterung liefert ihm dafür die Daten aus den Bildern und speichert die Änderungen so, wie AutoNumber es tun würde: Die Namensliste im Bild wird neu gezeichnet, und die Datei lässt sich danach wie gewohnt in AutoNumber öffnen.

**Was der Assistent nicht kann:**

- Fotos nummerieren, Nummern verschieben oder löschen
- Schriften, Farben, Position der Namensliste oder andere Einstellungen ändern
- Dateien außerhalb der von Ihnen gewählten Bilderordner lesen

Dafür verwenden Sie wie bisher AutoNumber.

---

## 2. Einrichten

Sie brauchen einen Windows-PC, auf dem AutoNumber läuft, und das Chat-Programm **Claude Desktop**.

1. Installieren Sie Claude Desktop und melden Sie sich an.
2. Laden Sie die Datei `AutoNumber.mcpb` von der [Releases-Seite](https://github.com/luni64/AutoNum/releases/latest) herunter.
3. Öffnen Sie die Datei mit einem Doppelklick, oder ziehen Sie sie in Claude Desktop unter **Einstellungen → Erweiterungen**.
4. Wählen Sie bei der Installation Ihre **Bilderordner**: die Ordner, in denen Ihre nummerierten Bilder liegen. Unterordner gehören dazu.
5. Lassen Sie **Änderungen erlauben** zunächst ausgeschaltet. Der Assistent kann dann nur lesen.

Beide Angaben können Sie später in den Einstellungen der Erweiterung ändern.

Für andere Chat-Programme, die das Protokoll MCP unterstützen, lässt sich die Erweiterung von Hand einrichten. Die technische Beschreibung steht in der [README-Datei auf GitHub](https://github.com/luni64/AutoNum/blob/main/AutoNumberCli/README.md).

---

## 3. Datenschutz

- Die Erweiterung läuft auf Ihrem PC und liest nur in den Bilderordnern, die Sie gewählt haben.
- Was der Assistent liest oder anzeigt (Namen, Details, Titel, Bilder), wird Teil des Chats und damit **an den Anbieter des KI-Assistenten übertragen**. Wählen Sie die Bilderordner entsprechend aus.
- AutoNumber selbst schickt weiterhin keine Daten ins Internet.

---

## 4. Änderungen: erst ansehen, dann zustimmen

Solange **Änderungen erlauben** ausgeschaltet ist, kann der Assistent nichts verändern. Eingeschaltet gilt:

1. **Vorschau:** Der Assistent zeigt Ihnen zuerst, was sich ändern würde, mit altem und neuem Text. Dabei wird nichts geschrieben.
2. **Zustimmung:** Erst wenn Sie zustimmen, schreibt er die Datei.
3. **Sicherung:** Vor jeder Änderung wird die Datei in den Unterordner `AutoNumber-Sicherung` neben dem Bild kopiert, mit Datum und Uhrzeit im Namen.
4. **Rückgängig:** Sie können den Assistenten jederzeit bitten, eine Änderung zurückzunehmen.

Außerdem:

- Ein Bild, das gerade in AutoNumber geöffnet ist, ändert der Assistent nicht. Schließen Sie es dort zuerst.
- Ein JPG wird bei jedem Speichern neu komprimiert. Geben Sie dem Assistenten deshalb möglichst alle Änderungen zu einem Bild auf einmal.
- JPG und PDF desselben Fotos sind zwei Dateien. Eine Änderung an der einen ändert die andere nicht.
- Wie viel von den Details im Bild steht (nur der Name, die Lebensdaten oder alles), bleibt so, wie Sie es in AutoNumber eingestellt haben. Der Assistent sagt Ihnen, wenn Details gespeichert, aber im Bild nicht zu sehen sind.

---

## 5. Beispiele

Die Ordner- und Dateinamen sind Beispiele. Mit „meine Bilder“ sind die eingestellten Bilderordner gemeint; Sie können auch einen Unterordner nennen, etwa „im Ordner Bakke“.

### 5.1 Überblick gewinnen

> Welche nummerierten Bilder gibt es in meinen Bilderordnern? Gib mir eine Liste mit Titel, Zahl der Personen und wie viele davon einen Namen haben.

> Auf welchen Bildern fehlen noch Namen? Fang mit denen an, bei denen am wenigsten fehlt.

> Erstelle eine Excel-Tabelle aller Personen auf meinen Bildern mit den Spalten Bild, Datei, Nummer, Reihe, Name, Geburtsjahr und Sterbejahr.

> Gibt es Fotos, die doppelt vorhanden sind, zum Beispiel als JPG und als PDF? Unterscheiden sich die Namen in den beiden Fassungen?

### 5.2 Personen finden

> Auf welchen Bildern ist Anna Bakke zu sehen? Zeig mir jedes Bild mit markierter Nummer.

> Zeig mir Ole Haugen auf dem Bild „Familie im Garten“ als Ausschnitt.

> Wer steht auf dem Bild „Familie im Garten“ in der zweiten Reihe?

> Wer auf meinen Bildern ist in Sogndal geboren?

> Auf welchen Bildern sind Anna Bakke und Lars Bakke gemeinsam zu sehen?

> Gibt es Personen, die auf verschiedenen Bildern unterschiedlich geschrieben sind, zum Beispiel einmal mit und einmal ohne Geburtsnamen?

> Auf meinen Bildern gibt es zwei Personen namens Ole Haugen. Woran kann ich sie unterscheiden?

### 5.3 Namen eintragen

> Trag im Bild „Familie im Garten“ bei Nummer 4 „Kari Moen, geb. Lien“ ein.

> Nummer 7 heißt nicht Lars, sondern Lasse Bakke. Bitte korrigieren.

> Bei Nummer 12 bin ich mir nicht mehr sicher. Nimm den Namen wieder heraus.

Die Namen aus einer E-Mail oder einer ausgefüllten Namensvorlage (siehe [Handbuch 9.7](index.md#97-namensvorlage-für-andere)) übernimmt der Assistent, wenn Sie den Text in den Chat kopieren oder die Datei anhängen:

> Meine Cousine hat mir zu dem Bild „Familie im Garten“ geschrieben:
>
> „Hallo, ich habe mir das Foto angesehen. Die 4 ist Tante Kari, die 9 müsste Sigrid Dahl sein, und der Mann mit dem Bart, die 18, ist Großvater Ole. Die 20 ist vermutlich Knut als kleiner Junge, sicher bin ich nicht.“
>
> Trag bitte die Namen ein. Unsichere Angaben kennzeichne mit einem Fragezeichen.

Auch der Abgleich zweier Fassungen funktioniert, bei denen die Nummern nicht übereinstimmen:

> Ich habe das Foto „Schulklasse“ neu nummeriert, die Datei heißt Schulklasse_neu_num.jpg. Die Namen stehen noch in der alten Datei Schulklasse_num.jpg, dort aber mit anderen Nummern. Übertrage die Namen anhand der Positionen der Personen in die neue Datei und zeig mir vorher die Zuordnung.

### 5.4 Details ergänzen

> Trag bei Nummer 3 im Bild „Familie im Garten“ ein: geboren am 2.3.1887 in Sogndal, gestorben 1961 in Bergen, Schwester von Lars Bakke.

> Ich hänge einen Auszug aus meinem Stammbaum an (GEDCOM-Datei). Ergänze bei den Personen auf dem Bild „Familie im Garten“ Geburts- und Sterbedaten und die Kennung aus dem Stammbaum. Frag nach, wenn mehrere Personen in Frage kommen, und trag nichts ein, was nicht im Stammbaum steht.

> Bei welchen Personen auf meinen Bildern fehlt noch ein Geburtsdatum?

> Prüfe die Lebensdaten auf dem Bild „Familie im Garten“: Passt das Alter der Personen zum Aufnahmejahr um 1910?

> Das Sterbedatum von Nummer 7 ist unsicher. Ändere es in „vor 1930“.

### 5.5 Titel und Beschreibung

> Schlag mir für das Bild „Familie im Garten“ eine Überschrift und eine kurze Beschreibung vor: Anlass, Ort, ungefähres Jahr und wer zu sehen ist. Trag sie erst ein, wenn ich einverstanden bin.

> Ergänze in der Beschreibung des Bildes, dass das Foto aus dem Nachlass von Ingrid Haugen stammt.

### 5.6 Weitergeben und nachfragen

> Schreib eine E-Mail an meine Tante, in der ich nach den fehlenden Namen auf dem Bild „Familie im Garten“ frage. Nenne die Nummern, die noch offen sind.

> Erstelle eine Liste aller Bilder, auf denen Ole Haugen zu sehen ist, mit Titel und Nummer, zum Einfügen in meine Familienchronik.

### 5.7 Rückgängig machen

> Mach die letzte Änderung am Bild „Familie im Garten“ rückgängig.

> Welche früheren Stände gibt es von dem Bild „Familie im Garten“?

### 5.8 Fertige Vorlagen

Im Eingabefeld von Claude Desktop finden Sie unter dem Plus-Symbol bei **AutoNumber** drei fertige Anfragen, die Sie nur noch abschicken müssen:

- **Namensliste als Tabelle:** alle Personen eines Ordners als Excel-Tabelle
- **Wer ist noch unbekannt?:** je Bild die Nummern ohne Namen
- **Person auf den Bildern suchen:** eine Person suchen und in den Bildern zeigen

---

## 6. So läuft eine Änderung ab

Ein Beispiel mit der E-Mail aus 5.3. Der Wortlaut des Assistenten ist von Fall zu Fall verschieden.

**Sie:** Meine Cousine hat mir zu dem Bild „Familie im Garten“ geschrieben: „Die 4 ist Tante Kari, die 9 müsste Sigrid Dahl sein, und der Mann mit dem Bart, die 18, ist Großvater Ole.“ Trag bitte die Namen ein.

**Assistent:** Ich habe das Bild gefunden: Familie_im_Garten_num.jpg, 24 Personen. Ich würde Folgendes eintragen:

| Nr. | bisher | neu |
|---|---|---|
| 4 | (leer) | Kari Moen |
| 9 | (leer) | Sigrid Dahl |
| 18 | (leer) | Ole Haugen |

Bei Nummer 4 und 18 nennt die E-Mail nur den Vornamen. Auf dem Bild stehen bereits „Johan Moen“ und „Olav Haugen“; ich habe die Familiennamen deshalb als Moen und Haugen angenommen. Stimmt das, und soll ich die Namen eintragen?

**Sie:** Ja, das stimmt. Bitte eintragen.

**Assistent:** Erledigt. Die Namensliste im Bild ist neu gezeichnet. Der Stand von vorher liegt im Ordner AutoNumber-Sicherung; sagen Sie Bescheid, wenn ich die Änderung zurücknehmen soll.

---

## 7. Tipps

- **Sagen Sie, woher die Angaben stammen.** Der Assistent soll nur eintragen, was Sie ihm geben oder was in Ihren Unterlagen steht, und nichts erraten. Bitten Sie ihn im Zweifel ausdrücklich, bei Unklarheiten nachzufragen.
- **Lesen Sie die Vorschau.** Sie zeigt jeden alten und neuen Text. Das ist der Moment, in dem sich ein Irrtum am leichtesten korrigieren lässt.
- **Unsichere Angaben kennzeichnen.** Daten sind freier Text: „um 1854“, „vor 1860“ oder ein Fragezeichen hinter einem Namen bleiben so stehen, wie sie eingetragen werden.
- **Gleiche Namen:** Mutter und Tochter oder Vater und Sohn heißen oft gleich. Ein Treffer bei der Suche ist eine Übereinstimmung des Namens, kein Beweis, dass es dieselbe Person ist. Details und die Kennung aus dem Stammbaumprogramm helfen bei der Unterscheidung.
- **Ein Bild nach dem anderen.** Bei vielen Änderungen behalten Sie so den Überblick über die Vorschau.

---

## 8. Wenn etwas nicht klappt

**Der Assistent findet keine Bilder.**
Prüfen Sie die Bilderordner in den Einstellungen der Erweiterung. Gefunden werden nur JPG- und PDF-Dateien, die mit AutoNumber gespeichert wurden; ein Foto ohne Nummern muss zuerst in AutoNumber nummeriert werden.

**Der Assistent meldet, dass Änderungen ausgeschaltet sind.**
Schalten Sie in den Einstellungen der Erweiterung **Änderungen erlauben** ein.

**Der Assistent meldet, dass die Datei in AutoNumber geöffnet ist.**
Schließen Sie das Bild in AutoNumber und bitten Sie den Assistenten, es noch einmal zu versuchen.

**Die eingetragenen Namen oder Details sind im Bild nicht zu sehen.**
Die Namensliste ist für dieses Bild ausgeblendet, oder unter **Details** ist „Nur Name“ oder „Lebensdaten“ gewählt. Die Angaben sind gespeichert; ändern Sie die Anzeige in AutoNumber (siehe [Handbuch Kapitel 7](index.md#7-namensliste)).

**Ein sehr altes Bild lässt sich nicht ändern oder anzeigen.**
Dateien aus sehr frühen AutoNumber-Versionen enthalten das Originalfoto nicht. Öffnen Sie eine solche Datei einmal in AutoNumber und speichern Sie sie neu.

**Eine Änderung war falsch.**
Bitten Sie den Assistenten, sie rückgängig zu machen. Die früheren Stände liegen außerdem als normale Dateien im Unterordner `AutoNumber-Sicherung`.
