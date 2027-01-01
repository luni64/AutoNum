![Nummeriertes Gruppenfoto](Pictures/banner.png)

# AutoNumber – Benutzerhandbuch

*[English version](MANUAL_EN.md)*

## 1. Einführung

AutoNumber hilft Ihnen dabei,

- Gesichter auf Fotos automatisch zu erkennen und mit Nummern zu versehen,
- Nummern manuell direkt auf dem Bild zu platzieren,
- eine passende Namensliste zu pflegen,
- das Ergebnis als **JPG** oder **bearbeitbares PDF** zu speichern,
- auf Wunsch viele Bilder in einem Durchgang zu nummerieren,
- und Ihre nummerierten Bilder mit einem KI-Assistenten auszuwerten und zu ergänzen (siehe [Kapitel 12](#12-ki-assistent)).

So können Sie Familienfotos, Klassenbilder oder Gruppenaufnahmen schnell aufbereiten.

---

## 2. Oberfläche im Überblick

Oben im Fenster befindet sich die Menüleiste mit den Menüs **Datei** und **Hilfe**. Darunter besteht die Oberfläche aus zwei Bereichen:

1. **Links: Bildvorschau**
   - Hier sehen Sie das Foto mit Nummern und Zusatztexten.
   - Unten befinden sich Aktionsgruppen **Bild** (Drehen, Zoom) und **Nummerierung** (Nummerierungsart, Reihenmodus, Nummern sperren, Alle löschen, Gesichter neu erkennen, Formatieren).

2. **Rechts: Text- und Listenbereich**
   - Überschrift
   - Beschreibung/Bildinformation
   - Bild-ID
   - Namensliste (Nr. / Name)

Jeder Block rechts hat ein Augen-Symbol zum Ein-/Ausblenden und ein Zahnrad-Symbol zum Formatieren.

Das Menü **Datei** enthält alle Aktionen zum Öffnen, Speichern und Exportieren (siehe [Kapitel 4](#4-bild-öffnen) und [Kapitel 9](#9-speichern--export)) sowie den Zugang zu den **Einstellungen** (siehe [Kapitel 10](#10-einstellungen)). Das Menü **Hilfe** verlinkt auf dieses Handbuch und öffnet die Protokolldatei (siehe [10.7](#107-protokoll)).

![Hauptfenster – Gesamtansicht](Pictures/02_oberflaeche_gesamt.png)
<!-- Zeigt: Hauptfenster mit dem Klassenfoto von 1910, Namensliste als Tabelle mit 4 Spalten, Beschriftung der Bedienelemente (Quelle: GUI.svg). Screenshot für V2.7 aufgenommen. -->

*Die Beispielfotos in diesem Handbuch sind historische Aufnahmen aus Wikimedia Commons. Die Namen darin sind frei erfunden (siehe [Kapitel 17](#17-bildnachweis)).*

---

## 3. Schnellstart

1. **Datei → Öffnen...** wählen und ein Bild auswählen.
2. Bei Bedarf das Bild mit **Drehen** (Button unter der Vorschau) korrekt ausrichten.
3. Gesichter werden automatisch erkannt und nummeriert.
4. In der **Namensliste** rechts die Namen zu den Nummern eintragen.
5. Optional Überschrift, Beschreibung und Bild-ID ergänzen.
6. Das Ergebnis über **Datei → Speichern unter...** als **JPG** oder **PDF** speichern.

Die wichtigsten Schritte zeigen auch die [Kurzvideos auf YouTube](https://www.youtube.com/playlist?list=PLUnAHePqKPKk).

[![Video](Pictures/video.svg)](https://www.youtube.com/watch?v=fcaSpdGS7Xc) Video auf YouTube: [Vom Foto zur fertigen Namensliste](https://www.youtube.com/watch?v=fcaSpdGS7Xc), 37 Sekunden, ohne Ton.

---

## 4. Bild öffnen

- Wählen Sie **Datei → Öffnen...** oder ziehen Sie das Bild aus dem Windows-Explorer **in das Programmfenster**.
- Sie können ein Bild auch **auf das Programmsymbol** auf dem Desktop ziehen. AutoNumber startet dann mit diesem Bild. Läuft das Programm bereits, öffnet sich ein zweites Fenster.
- Im Windows-Explorer geht es auch mit einem Rechtsklick auf das Bild:
    - **Öffnen mit → AutoNumber** steht zur Verfügung, wenn Sie AutoNumber mit dem Installationsprogramm installiert haben. Ihre Standardprogramme bleiben unverändert.
    - **Senden an → AutoNumber** schalten Sie in den Einstellungen ein (siehe [10.8](#108-explorer)).
- Mehrere Bilder oder ein ganzer Ordner werden in einem eigenen Fenster in einem Durchgang nummeriert (siehe [9.6](#96-mehrere-bilder-nummerieren)). Bei nicht unterstützten Formaten zeigt der Mauszeiger beim Ziehen „nicht erlaubt" an.
- Sind im aktuellen Bild schon Namen eingetragen, fragt AutoNumber nach, bevor es durch ein anderes ersetzt wird.
- Unterstützte Formate: JPG, PDF, PNG, TIFF, BMP, GIF.
- Nach dem Öffnen startet die Gesichtserkennung automatisch (sofern in den Einstellungen aktiviert).
- Sehr große Fotos und Scans werden beim Öffnen auf die in den Einstellungen festgelegte Größe gebracht (Standard: 24 Megapixel, siehe [10.5](#105-bildgröße)). Ihre Originaldatei bleibt dabei unverändert.
- Bereits mit AutoNumber bearbeitete JPG- oder PDF-Dateien können ebenfalls hier geöffnet werden – Layout, Sichtbarkeit und Schriftgrößen werden dabei wiederhergestellt (siehe [Kapitel 9](#9-speichern--export)).

![Datei-Menü mit Öffnen](Pictures/04_bild_oeffnen.png)

[![Video](Pictures/video.svg)](https://www.youtube.com/watch?v=OuN6Br5BskE) Video auf YouTube: [Bilder schneller öffnen](https://www.youtube.com/watch?v=OuN6Br5BskE), 35 Sekunden, ohne Ton.

---

## 5. Werkzeugleiste

Unter der Bildvorschau befinden sich zwei Werkzeuggruppen: **Bild** (Zoom und Drehen) und **Nummerierung** (Nummerierungsart, Reihenmodus, Alle löschen, Gesichter neu erkennen, Formatieren). Dieses Kapitel behandelt die Gruppe **Bild**; die Nummerierungs-Werkzeuge werden ausführlich in [Kapitel 6](#6-gesichter--nummerierung) erklärt.

![Werkzeuge unter der Bildvorschau](Pictures/05_werkzeugleiste.png)
<!-- Zeigt: die Bild- und Nummerierungs-Werkzeugleiste unter der Vorschau mit Beschriftung (Quelle: toolbar.svg). Screenshot für V2.7 aufgenommen. -->

### 5.1 Navigation in der Bildvorschau

- **Mausrad:** Ein-/Auszoomen
- **Linke Maustaste (ziehen):** Bild verschieben
- **Zoom auf Bild einpassen:** passt das ganze Bild in den sichtbaren Bereich ein
- **Zoom auf Bild:** zoomt auf 100 % der Bildauflösung

Tipp: Wenn die Ansicht „verrutscht“ ist, hilft meist ein Klick auf **Zoom auf Bild einpassen**.

### 5.2 Bild drehen

- Nutzen Sie den **Drehen-Button** in der Gruppe „Bild“ unter der Bildvorschau.
- Jeder Klick dreht das Bild um **90° im Uhrzeigersinn**.

Wichtig:
- Wenn bereits Namen in der Namensliste eingetragen sind, erscheint vorher eine Sicherheitsabfrage.
- Nach dem Drehen wird das Bild neu ausgewertet (Gesichtserkennung läuft erneut, sofern aktiviert).

---

## 6. Gesichter & Nummerierung

Die Werkzeuggruppe **Nummerierung** enthält die Auswahl der Nummerierungsart (siehe [6.2](#62-nummern-setzen-verschieben-und-löschen)) und vier Werkzeuge: Reihenmodus, Alle löschen, Gesichter neu erkennen und Formatieren. Sie werden im Folgenden im Detail erklärt.

### 6.1 Automatische Erkennung

Wenn die automatische Gesichtserkennung aktiviert ist (siehe [Kapitel 10](#10-einstellungen)), erkennt AutoNumber beim Öffnen eines neuen Bildes Gesichter automatisch und setzt Nummern-Label. Dabei erkennt es auch die Reihen und nummeriert die Personen standardmäßig reihenweise.

- **Gesichter neu erkennen:** Startet die automatische Erkennung erneut auf dem aktuellen Bild. Bitte beachten Sie, dass eine erneute Erkennung alle bestehenden Nummern-Labels und Namen entfernt – die Namen müssen anschließend erneut zugeordnet werden.
- **Alle löschen:** Entfernt alle aktuell gesetzten Nummern-Label und die zugehörigen Namen. Sinnvoll, wenn die automatische Erkennung ein unpassendes Ergebnis geliefert hat und Sie lieber sauber manuell starten möchten.

**Wichtiger Hinweis:** Wenn bereits Namen eingetragen sind, erscheint bei **Alle löschen** und **Gesichter neu erkennen** eine Sicherheitsabfrage, damit keine Zuordnungen versehentlich verloren gehen.

### 6.2 Nummern setzen, verschieben und löschen

Direkt in der Bildvorschau können Sie die Nummern-Label mit der Maus bearbeiten:

- **Rechte Maustaste auf freie Stelle:** erzeugt eine neue Nummer.
- **Rechte Maustaste auf bestehende Nummer:** löscht diese Nummer. Was mit den übrigen Nummern passiert, hängt von der Nummerierungsart ab.
- **Nummerierungsart wählen:** In der Auswahlliste **Nummerierung** unter dem Bild legen Sie fest, was beim Hinzufügen, Löschen und Verschieben mit den Nummern passiert:
    - **Reihenweise:** Reihe für Reihe, jeweils von links nach rechts. AutoNumber sortiert beim Hinzufügen, Löschen und Verschieben neu. Ziehen Sie ein Label über eine Reihengrenze, gehört es zur neuen Reihe – auch wenn der Reihenmodus ausgeschaltet ist und die Grenzen nicht zu sehen sind. Gut geeignet, solange Sie das Bild einrichten.
    - **Von links nach rechts:** über das ganze Bild, ohne Reihen. Auch hier wird beim Hinzufügen, Löschen und Verschieben neu sortiert. Der Reihenmodus ist nicht verfügbar, und die Namensliste enthält keine Reihentrenner.
    - **Manuelle Nummerierung:** Vorhandene Nummern ändern sich nicht. Eine neue Person erhält die nächste freie Nummer; wird eine Person gelöscht, bleibt ihre Nummer frei, bis Sie die nächste hinzufügen. Wählen Sie diese Art, wenn Sie das nummerierte Bild schon weitergegeben haben. Der Reihenmodus ist nicht verfügbar, „Gesichter neu erkennen" nur, solange das Bild noch keine Nummern hat. Die Namensliste wird nach Nummern statt nach Reihen unterteilt (siehe [Kapitel 7](#7-namensliste)).

    Die Auswahl gilt für das aktuelle Bild und wird mit ihm gespeichert. Wenn Sie die manuelle Nummerierung verlassen, werden die Nummern neu vergeben; würden dabei von Hand festgelegte Nummern oder Trennungen verloren gehen, fragt AutoNumber vorher nach. Die Namen bleiben den Personen zugeordnet. Den Standard für neue Bilder legen Sie in den Einstellungen fest (siehe [10.4](#104-erkennung)).

    ![Auswahlliste Nummerierung](Pictures/06e_nummerierung.png)
    <!-- Zeigt: aufgeklappte Auswahlliste "Nummerierung" mit den drei Arten. Screenshot für V2.6 aufgenommen. -->

- **Linke Maustaste auf einem Label ziehen:** verschiebt nur dieses eine Label.
- **Strg gedrückt halten und ein Label ziehen:** verschiebt alle anderen Label um denselben Versatz mit. Die Reihengrenzen wandern dabei mit, die Nummern bleiben also unverändert. Das ist praktisch, um die gesamte Nummerierung nach einem Zoom oder einer Drehung schnell neu auszurichten, ohne jedes Label einzeln zu verschieben.
- **Nummern sperren** (Schloss-Symbol unter der Bildvorschau): Solange die Sperre eingeschaltet ist, lassen sich die Nummern nicht verschieben. Ziehen auf einer Nummer verschiebt dann das Bild, wie an jeder anderen Stelle. Das verhindert, dass beim Verschieben des Bildes versehentlich eine Nummer mitgenommen wird. Auch Hinzufügen und Löschen mit der rechten Maustaste ist dann abgeschaltet. Das Symbol zeigt den Zustand: offenes Schloss = Nummern frei, geschlossenes Schloss = Nummern gesperrt. Die Sperre gilt, bis Sie sie ausschalten oder das Programm beenden.
- **Mauszeiger über einer Nummer halten:** zeigt den zugeordneten Namen als Tooltip an – praktisch, um die Namenszuordnung schnell zu prüfen, ohne in der Namensliste nachzusehen.

So können Sie auch bei schwierigen Fotos (unscharf, seitlich, teilweise verdeckt) schnell eine saubere Nummerierung aufbauen.

[![Video](Pictures/video.svg)](https://www.youtube.com/watch?v=Op_MwiMH_OE) Video auf YouTube: [Nummern setzen, verschieben, gestalten](https://www.youtube.com/watch?v=Op_MwiMH_OE), 47 Sekunden, ohne Ton.

[![Video](Pictures/video.svg)](https://www.youtube.com/watch?v=64ivAXk8Yzs) Video auf YouTube: [Drei Arten zu nummerieren](https://www.youtube.com/watch?v=64ivAXk8Yzs), 42 Sekunden, ohne Ton.

### 6.3 Reihenmodus

Der **Reihenmodus** (Icon mit Reihenlinien) ersetzt das manuelle Sortieren der Nummern nach Reihen: Sie fügen Reihengrenzen ein oder entfernen sie, und AutoNumber nummeriert automatisch reihenweise (erste Reihe von links nach rechts, dann die nächste usw.).

**Reihenfolge der Reihen:** Standardmäßig beginnt die Zählung bei der **obersten** Reihe. Auf vielen alten Gruppenfotos – Schulklassen, Vereinen, Hochzeitsgesellschaften – sind die Namen jedoch von der vordersten Reihe aus überliefert. Deshalb lässt sich die Richtung umstellen, sodass mit der **untersten** Reihe begonnen wird. Innerhalb einer Reihe wird in beiden Fällen von links nach rechts gezählt. Sie stellen die Richtung als Standard für neu geöffnete Bilder in den Einstellungen ein (siehe [10.4](#104-erkennung)) oder nur für das aktuell geöffnete Bild im Formatierungsdialog der Nummern (siehe [6.4](#64-formatieren)).

So funktioniert es:

- **Reihenmodus einschalten** (Toggle-Button). Am rechten Bildrand erscheint ein schmaler Streifen mit farbigen Abschnitten – jede Farbe steht für eine Reihe. Passend dazu werden die Reihengrenzen als farbige Linien direkt im Bild eingezeichnet, und die Nummern-Label werden entsprechend ihrer Reihe eingefärbt. So sehen Sie auf einen Blick, welche Person zu welcher Reihe gehört. Falls Sie den Streifen nicht sehen, zoomen Sie das Bild etwas heraus.

- Eine Reihe kann über die Papierkorb-Symbole rechts neben dem Streifen entfernt werden. Um eine neue Reihe einzufügen, bewegen Sie den Mauszeiger über den Streifen: An der Mausposition erscheint eine horizontale Vorschaulinie. Ein Klick an dieser Stelle fügt dort die neue Reihengrenze ein. Nach dem Löschen oder Einfügen einer Reihe werden die Label automatisch aufsteigend von links nach rechts nummeriert.

- Die Grenzlinien zwischen den Reihen lassen sich direkt im Bild per Maus anpassen:
   - **Ziehen der Linie:** verschiebt die ganze Reihengrenze parallel.
   - **Ziehen an einem Endpunkt:** kippt die Grenze (nützlich bei leicht schräg fotografierten Gruppen).

  Sobald Sie die Maustaste loslassen, werden alle Label, die durch die neue Position der Grenze auf die andere Seite gerutscht sind, automatisch der entsprechenden Reihe zugeordnet und neu nummeriert.

- Umgekehrt können Sie auch ein einzelnes Label über eine Reihengrenze ziehen: Es wird dabei sofort der neuen Reihe zugeordnet und die Nummerierung aktualisiert sich entsprechend.

Der Reihenmodus erhält die Zuordnung der Namens-Label zu den Personen. Sie müssen die Namen also nicht erneut eintragen.

Wenn Sie das Bild gar nicht in Reihen aufteilen möchten, wählen Sie die Nummerierungsart **Von links nach rechts** (siehe [6.2](#62-nummern-setzen-verschieben-und-löschen)). Der Reihenmodus ist nur bei der Nummerierungsart **Reihenweise** verfügbar.

![Reihenmodus mit Reihengrenzen](Pictures/06c_reihenmodus.png)
<!-- Zeigt: Reihenmodus aktiv, Namensliste rechts neben dem Bild, farbiger Streifen am rechten Rand, zwei Reihengrenzen direkt im Bild, Nummern-Label entsprechend ihrer Reihe eingefärbt. Screenshot für V2.7 aufgenommen. -->

**Typischer Arbeitsweg bei schlechtem Erkennungsergebnis:**
1. „Alle löschen“
2. Nummern manuell setzen/verschieben (rechte Maustaste)
3. Bei Bedarf Reihenmodus nutzen, um die Zählreihenfolge reihenweise zu korrigieren
4. Namen in der Liste eintragen

[![Video](Pictures/video.svg)](https://www.youtube.com/watch?v=iWV1IP_z9Tg) Video auf YouTube: [Reihen erkennen und anpassen](https://www.youtube.com/watch?v=iWV1IP_z9Tg), 38 Sekunden, ohne Ton.

### 6.4 Formatieren

Öffnet die Darstellungseinstellungen für die Nummern (Größe, Schriftart, Rand- und Hintergrundfarbe) – analog zu den Formatierungsdialogen von Überschrift, Beschreibung, Bild-ID und Namensliste (siehe [Kapitel 8](#8-überschrift-beschreibung-bild-id)).

Zusätzlich enthält dieser Dialog ein 3x3-Raster **Position des Labels im Gesicht**, mit dem Sie festlegen, an welcher Stelle des erkannten Gesichts das Nummern-Label zentriert wird. Anders als in den Einstellungen (siehe [Kapitel 10.3](#103-erkennung)) wirkt sich die Auswahl hier nur auf das **aktuell geöffnete Bild** aus und ändert nicht den Standardwert für künftig geöffnete Bilder. Über den Button **„Neu Erkennen"** direkt daneben wiederholen Sie die Gesichtserkennung mit der gewählten Position; sind bereits Namen eingetragen, erscheint vorher dieselbe Sicherheitsabfrage wie unter [6.1](#61-automatische-erkennung). Über **„Als Standard übernehmen"** lässt sich die aktuelle Auswahl – wie auch Größe und Farben – als neuer Standardwert für künftig geöffnete Bilder speichern.

![Formatierungsdialog der Nummern-Label](Pictures/06d_nummern_formatieren.png)
<!-- Zeigt: Formatierungsdialog der Nummern mit Schrift/Farben, 3x3-Raster, "Neu Erkennen" und dem Schalter "Mit der untersten Reihe beginnen". Screenshot für V2.6 aufgenommen. -->

Darunter finden Sie das Kontrollkästchen **„Mit der untersten Reihe beginnen"** (siehe [6.3](#63-reihenmodus)). Es gilt nur für das **aktuell geöffnete Bild**; im Gegensatz zur Label-Position wirkt es sofort: Die Nummern werden unmittelbar neu vergeben, und die Namensliste zieht direkt nach – ein „Neu Erkennen" ist dafür nicht nötig und die eingetragenen Namen bleiben erhalten. Die gewählte Richtung wird beim Speichern **im Bild mitgespeichert**: Öffnen Sie das Bild später wieder, behält es seine Nummerierung, auch wenn der Standardwert inzwischen ein anderer ist.

### 6.5 Alte und beschädigte Fotos

Die Gesichtserkennung kommt auch mit Aufnahmen zurecht, die über hundert Jahre alt sind und deutlich gelitten haben. Die beiden folgenden Beispiele sind Glasplattennegative aus der Zeit um 1910, jeweils mit rund 140 Personen. Die Nummern stammen aus der automatischen Erkennung und wurden nicht nachbearbeitet.

**Großflächig zerstörte Platte:** Ein großer Teil des Bildes fehlt. AutoNumber hat 136 Gesichter nummeriert.

![Hochzeitsgesellschaft, großer Teil der Platte zerstört, mit Nummern](Pictures/06f_beschaedigt_gross.jpg)

![Ausschnitt aus dem Bild darüber](Pictures/06f_beschaedigt_gross_detail.jpg)

*Ausschnitt aus dem Bild darüber.*

**Flecken und Löcher:** Die Schäden ziehen sich mitten durch die Gruppe. AutoNumber hat 141 Gesichter nummeriert.

![Hochzeitsgesellschaft mit Flecken und Löchern, mit Nummern](Pictures/06g_beschaedigt_flecken.jpg)

![Ausschnitt aus dem Bild darüber](Pictures/06g_beschaedigt_flecken_detail.jpg)

*Ausschnitt aus dem Bild darüber.*

Nicht gefunden werden Gesichter, die verdeckt, abgewandt oder vom Schaden zerstört sind. Solche Personen ergänzen Sie mit der rechten Maustaste (siehe [6.2](#62-nummern-setzen-verschieben-und-löschen)).

---

## 7. Namensliste

Rechts im Bereich **Namensliste**:

- Spalte *Nr.* zeigt die Bildnummer (nicht editierbar).
- In die Spalte *Name* tragen Sie die Person ein.
- Die Liste wird in Vorschau und Export übernommen.

Über das Augen-Symbol blenden Sie die Namensliste ein/aus, über das Zahnrad-Symbol öffnen Sie die Formatierung (Schrift/Farben/Größe). Dort legen Sie auch die **Zahl der Spalten** (1–4) fest, in die die Namensliste in der Bildvorschau und im Export (JPG/PDF) aufgeteilt wird. Die Eingabetabelle im Text-/Listenbereich bleibt davon unverändert und zeigt weiterhin nur die zwei Spalten *Nr.* und *Name*.

![Formatierungsdialog der Namensliste](Pictures/07c_namensliste_formatieren.png)
<!-- Zeigt: Formatierungsdialog der Namensliste mit Schrift/Farben, Aufbau (Darstellung, Spalten, Ausrichtung, Nummerntext, Reihentrenner, Reihentext, Ohne Namen mit Sammelzeile, Details), Position und Breite. Screenshot für V3.0 aufgenommen. -->

**Tabelle oder Fließtext:** Unter **Darstellung** wählen Sie, wie die Namen im Bild stehen. Die *Tabelle* zeigt eine Zeile je Person. Der *Fließtext* schreibt alle Namen fortlaufend hintereinander, zum Beispiel „(1) Anna Huber, (2) Josef Maier, …", und braucht deutlich weniger Platz. Für den Fließtext gibt es drei weitere Einstellungen:

- **Ausrichtung:** linksbündig, zentriert oder Blocksatz. Im Blocksatz reichen alle Zeilen bis zum rechten Rand, nur die letzte Zeile nicht.
- **Nummerntext:** wie die Nummer vor dem Namen steht. Das „n" steht für die Nummer: „(n)" ergibt „(1)", „n:" ergibt „1:".
- **Jede Reihe in neuer Zeile:** Normalerweise läuft der Text über alle Reihen durch, und der Reihentext (z. B. „Reihe 2:") steht mitten im Text. Mit dieser Einstellung beginnt jede Reihe in einer neuen Zeile.

**Nummern ohne Namen:** Mit **Nummern ohne Namen anzeigen** legen Sie fest, ob Nummern, zu denen noch kein Name eingetragen ist, in der Liste stehen. Eingeschaltet bleibt in der Tabelle das Namensfeld leer, im Fließtext steht ein kurzer Strich zum Ausfüllen (z. B. „(7) _____“). Ausgeschaltet fehlen diese Nummern in der Liste, auch im PDF; eine Reihe ganz ohne Namen entfällt dann mitsamt ihrem Reihentext. Im Feld **sonst Sammelzeile** daneben können Sie für diesen Fall einen Text eintragen, z. B. „Nicht identifiziert:“. Die Liste endet dann mit einem eigenen Block für diese Nummern – praktisch, wenn Sie ein Foto verschicken, um nach den fehlenden Namen zu fragen: Im Fließtext ist es eine Zeile, die die Nummern aufzählt („Nicht identifiziert: 1, 7, 9“), in der Tabelle und im PDF steht der Text als Überschrift über je einer leeren Zeile pro Nummer. Leer gelassen entfällt der Block. Das Feld ist nur aktiv, solange **Nummern ohne Namen anzeigen** ausgeschaltet ist.

Ein Name wird nur zwischen seinen Wörtern umbrochen; die Nummer bleibt immer beim ersten Wort des Namens. Der Fließtext erscheint in der Bildvorschau und im gespeicherten JPG, auch rechts neben dem Bild. Das PDF zeigt die Namen weiterhin als Tabelle.

![Klassenfoto mit Namensliste als Fließtext](Pictures/07e_namensliste_fliesstext.jpg)

*Namensliste als Fließtext im Blocksatz: 41 Namen in sechs Zeilen.*
<!-- Zeigt: gespeichertes JPG des Klassenfotos von 1910 mit Namensliste als Fließtext (Blocksatz) unter dem Bild. Für V2.7 erstellt. -->

**Reihentrenner:** Bei der Nummerierungsart *Reihenweise* steht vor jeder Reihe eine Trennzeile, im Fließtext der Reihentext. Bei der *manuellen Nummerierung* wird die Liste nach Nummern unterteilt: Tragen Sie im Formatierungsdialog unter **Trennen nach Nr.** die letzte Nummer jeder Gruppe ein. „7, 16" ergibt zum Beispiel die Gruppen 1–7, 8–16 und ab 17. Ein leeres Feld bedeutet keine Unterteilung. Wechseln Sie von *Reihenweise* zur manuellen Nummerierung, ist das Feld mit den bisherigen Reihen vorbelegt. Den Text der Trennzeilen ändern Sie unter **Reihentext**, z. B. in „Gruppe n:".

![Formatierungsdialog der Namensliste bei manueller Nummerierung](Pictures/07d_namensliste_manuell.png)
<!-- Zeigt: Formatierungsdialog der Namensliste bei manueller Nummerierung mit dem Feld "Trennen nach Nr." und der Auswahl "Details". Screenshot für V3.0 aufgenommen. -->

**Position der Namensliste:** Standardmäßig steht die Namensliste unter dem Bild. Alternativ lässt sie sich **rechts neben das Bild** setzen – praktisch bei Hochformat-Fotos oder wenn das Ergebnis eher breit als hoch werden soll. Position und Breite der seitlichen Liste (15–100 % der Bildbreite) stellen Sie im Formatierungsdialog der Namensliste für das aktuelle Bild ein; über „Als Standard übernehmen" oder im Reiter *Formatierung* der Einstellungen (siehe [10.1](#101-formatierung)) wird die Wahl zum Standard für neu geöffnete Bilder. Überschrift und Beschreibung erstrecken sich dann über Bild und Liste, die Bild-ID bleibt unter dem Bild. Ist die Liste länger als das Bild hoch ist, wird das Ergebnis entsprechend höher.

![Namensliste rechts neben dem Bild](Pictures/07b_namensliste_seitlich.jpg)
<!-- Zeigt: gespeichertes JPG eines nummerierten Gruppenfotos mit der Namensliste (mit Reihentrennern) rechts daneben. Für V2.7 erstellt. -->

[![Video](Pictures/video.svg)](https://www.youtube.com/watch?v=JWMS7Up6q1w) Video auf YouTube: [Die Namensliste gestalten](https://www.youtube.com/watch?v=JWMS7Up6q1w), 45 Sekunden, ohne Ton.

### 7.1 Details zur Person

Ein Name allein hilft späteren Generationen oft nicht weiter: Einen „Hans Müller“ gibt es in den Kirchenbüchern viele Male. Zu jeder Person können Sie deshalb Details eintragen, mit denen sie sich in den Quellen wiederfinden lässt.

Am rechten Rand jeder Zeile der Namensliste steht dazu ein kleiner Button. Er öffnet den Dialog **Details zu Nr. …** für genau diese Person:

- **Geboren** und **Gestorben:** jeweils Datum und Ort. Das Datum ist freier Text, zum Beispiel „2.3.1854“, „1854“, „um 1854“ oder „vor 1860“.
- **Zusatz:** freier Text, zum Beispiel „Sohn des Joseph Müller *1799“, ein Beruf oder ein Hofname.
- **Kennung:** die Nummer oder ID der Person in Ihrem Stammbaumprogramm. Sie wird mit dem Bild gespeichert, aber nie gedruckt.

Alle Felder sind freiwillig. Was Sie eintippen, gilt sofort; der Dialog hat deshalb nur den Button **Schließen**.

<img src="Pictures/07g_details_dialog.png" alt="Dialog „Details zu Nr. 3“" width="520">
<!-- Zeigt: Dialog "Details zu Nr. 3" mit Name, Geboren/Gestorben (Datum und Ort), Zusatz und Kennung, ausgefüllt mit erfundenen Daten. Screenshot für V3.0 aufgenommen. -->

In der Namensliste stehen die Details klein unter dem Namen. Der Button ist farbig, sobald zu einer Person Details eingetragen sind.

![Hauptfenster mit Details in der Namensliste](Pictures/07f_details_namensliste.png)
<!-- Zeigt: Hauptfenster mit dem Familienfoto im Garten; in der Namensliste rechts stehen bei fünf Personen Details unter dem Namen, in der Bildvorschau die Lebensdaten hinter den Namen. Screenshot für V3.0 aufgenommen. -->

**Was im Bild steht:** Im Formatierungsdialog der Namensliste (Zahnrad-Symbol) wählen Sie unter **Details**, wie viel hinter dem Namen steht:

| Auswahl | Beispiel |
|---|---|
| **Nur Name** | Anna Bakke |
| **Lebensdaten** | Anna Bakke (1887–1961) |
| **Alle Details** | Anna Bakke (*2.3.1887 Sogndal, †1961 Bergen, Schwester von Lars Bakke (7)) |

- Bei **Lebensdaten** stehen nur die Jahre. Ist nur ein Datum bekannt, steht davor ein Stern oder ein Kreuz: „(*1889)“ oder „(†1961)“. Ein Wort vor dem Jahr bleibt erhalten: „(*um 1892)“.
- Die Details stehen immer in derselben Zeile und Schrift wie der Name, in der Tabelle, im Fließtext und im PDF.
- Die Auswahl gilt für Vorschau, JPG und PDF gleichermaßen und wird mit dem Bild gespeichert. Möchten Sie ein kompaktes JPG und ein ausführliches PDF, stellen Sie die Auswahl zwischen den beiden Speichervorgängen um.
- Voreingestellt ist **Lebensdaten**. Den Standard für neue Bilder ändern Sie in den Einstellungen (siehe [10.2](#102-namensliste)).
- Personen ohne Details sehen bei jeder Auswahl gleich aus.

![Gespeichertes Bild mit Lebensdaten hinter den Namen](Pictures/07h_details_bild.jpg)

*Gespeichertes JPG mit der Auswahl „Lebensdaten“.*
<!-- Zeigt: gespeichertes JPG des Familienfotos im Garten, Namensliste rechts neben dem Bild, bei sechs Personen mit Lebensdaten. Für V3.0 erstellt. -->

Die Details werden mit dem Bild gespeichert (JPG und PDF) und stehen beim erneuten Öffnen wieder zur Verfügung. Sie erscheinen auch in der Namensvorlage (siehe [9.7](#97-namensvorlage-für-andere)) und im CSV/JSON-Export (siehe [Kapitel 11](#11-csvjson-metadaten-export)). Wenn Sie ein Bild ohne die Details weitergeben möchten, speichern Sie eine Kopie ohne Details (siehe [9.8](#98-kopie-ohne-details-speichern)). Details lassen sich auch von einem KI-Assistenten eintragen, etwa aus Ihrem Stammbaum (siehe [Kapitel 12](#12-ki-assistent)).

---

## 8. Überschrift, Beschreibung, Bild-ID

Rechts stehen eigene Felder für:

- **Überschrift**
- **Beschreibung** (Bildinformation)
- **Bild-ID** (z. B. Archivsignatur)

Jeder Block kann separat über das Augen-Symbol ein- oder ausgeblendet und über das Zahnrad-Symbol formatiert werden. Für Überschrift und Beschreibung lässt sich dort auch die **Ausrichtung** wählen: linksbündig, zentriert oder rechtsbündig. Wenn Sie alle Elemente einschließlich der Namensliste ausblenden, erhalten Sie ein reines Bild mit Nummern, das sich z. B. für Präsentationen oder den Druck eignet.

![Überschrift, Beschreibung, Bild-ID](Pictures/08_ueberschrift_info_id.png)
<!-- Zeigt: rechte Spalte mit ausgefüllten Feldern für Überschrift/Beschreibung/Bild-ID -->

---

## 9. Speichern & Export

Das Menü **Datei** bietet zwei Speichern-Befehle, die sich wie in den meisten anderen Programmen verhalten:

### 9.1 Speichern

- Schreibt die aktuelle Bearbeitung ohne Dialog direkt in die bereits gespeicherte bzw. geöffnete Datei zurück.
- Bei einem frisch geöffneten Originalfoto ist **Speichern** deaktiviert (ausgegraut) – so wird verhindert, dass das Original versehentlich überschrieben wird. Sobald das Bild einmal über **Speichern unter...** gespeichert oder eine bereits gespeicherte Datei erneut geöffnet wurde, ist **Speichern** verfügbar.
- Das Dateiformat (JPG oder PDF) richtet sich nach der aktuellen Datei und ändert sich beim Speichern nicht.

### 9.2 Speichern unter...

- Öffnet den Standard-Speichern-Dialog von Windows. Sie wählen Ort und Dateinamen frei; das Format ergibt sich aus der gewählten Dateiendung (`.jpg` oder `.pdf`).
- Welches Format im Dialog vorausgewählt ist, legen Sie in den Einstellungen fest (siehe [10.6](#106-export), „Standardformat“).
- Die Original-Bilddatei wird unter keinen Umständen verändert oder überschrieben – ein Speichern unter dem Originalnamen wird von AutoNumber verweigert.
- In beiden Formaten (JPG und PDF) werden zusätzlich unsichtbar Bearbeitungsdaten eingebettet, sodass sich die gespeicherte Datei später in AutoNumber erneut öffnen und weiterbearbeiten lässt (siehe [9.5](#95-wieder-öffnen-zur-bearbeitung)).

![Beispiel für eine gespeicherte PDF-Datei](Pictures/09b_pdf_beispiel.png)
<!-- Zeigt: erste Seite der exportierten PDF-Datei des Klassenfotos von 1910. Für V2.7 erstellt. -->

### 9.3 Eigener Ausgabeordner

In den Einstellungen (Tab **Export**) können Sie einen eigenen Ausgabeordner festlegen, der beim Speichern eines neuen Fotos im Dialog **Speichern unter...** als Ordner vorgeschlagen wird – Sie können im Dialog jederzeit einen anderen Ort wählen, der Ausgabeordner ist nur ein Vorschlag.

- **Absoluter Pfad** (z. B. `C:\Fotos\Nummeriert`): muss bereits existieren; wählen Sie ihn am besten über den Button „Durchsuchen...“.
- **Relativer Pfad** (z. B. `Nummeriert` oder `Nummeriert\2024`): wird als Unterordner direkt neben dem jeweiligen Originalfoto verwendet und bei Bedarf automatisch angelegt – praktisch, wenn Sie mehrere Fotos aus verschiedenen Ordnern bearbeiten und die nummerierten Versionen jeweils lokal in einem Unterordner sammeln möchten, statt alle in einem einzigen festen Ordner zu sammeln.

### 9.4 Dateiname beim Speichern

In den Einstellungen (Tab **Export**) können Sie zusätzlich ein Suffix festlegen, das AutoNumber automatisch an den Dateinamen anhängt (Standard: `_num`), damit Original und bearbeitete Version klar getrennt bleiben. Ein bereits vorhandenes Original wird dabei nie überschrieben.

### 9.5 Wieder öffnen zur Bearbeitung

- Bereits bearbeitete Dateien (JPG, PDF) können jederzeit erneut über **Datei → Öffnen...** geladen und weiterbearbeitet werden.
- Layout, Sichtbarkeit der Elemente, Schriftgrößen und Namenszuordnung werden dabei wiederhergestellt.
- Da es sich nicht mehr um das Originalfoto handelt, ist **Speichern** danach sofort verfügbar.

[![Video](Pictures/video.svg)](https://www.youtube.com/watch?v=sYOpCIm5LBI) Video auf YouTube: [Speichern und später weiterbearbeiten](https://www.youtube.com/watch?v=sYOpCIm5LBI), 33 Sekunden, ohne Ton.

### 9.6 Mehrere Bilder nummerieren

Viele Fotos, zum Beispiel ein ganzes digitalisiertes Album, können Sie in einem Durchgang nummerieren. Die Namen tragen Sie später ein, indem Sie die Ergebnisse einzeln öffnen.

So öffnen Sie das Fenster:

- **Datei → Mehrere Bilder nummerieren...**
- mehrere Bilder oder einen Ordner in das Programmfenster oder auf das Programmsymbol ziehen
- im Windows-Explorer mehrere Bilder oder einen Ordner markieren und **Senden an → AutoNumber** wählen (siehe [10.8](#108-explorer))

Ein bereits geöffnetes Bild bleibt davon unberührt, und Sie können währenddessen daran weiterarbeiten.

1. Wählen Sie über **Ordner...** oder **Bilder...** aus, was nummeriert werden soll. Mit **mit Unterordnern** werden auch die Bilder darin nummeriert; die Ordnerstruktur bleibt im Zielordner erhalten.
2. Prüfen Sie den **Zielordner**. Vorgeschlagen wird der Ausgabeordner aus den Einstellungen (siehe [9.3](#93-eigener-ausgabeordner)), sonst der Unterordner `Nummeriert`.
3. Wählen Sie das Format JPG oder PDF.
4. Wählen Sie, ob AutoNumber eine **Namensvorlage** zum Eintragen der Namen erstellt, als Word-Dokument oder Text (siehe [9.7](#97-namensvorlage-für-andere)): **je Bild**, **eine gemeinsame für alle Bilder** oder **beides**.
5. Zum Weitergeben können Sie **Alle erzeugten Bilder in einer ZIP-Datei zusammenfassen**. Im Zielordner liegt dann nur die ZIP-Datei, die auch die Namensvorlagen enthält. Mit **Bilder zusätzlich einzeln speichern** erhalten Sie beides.
6. Klicken Sie auf **Starten**.

Die Liste zeigt zu jedem Bild das Ergebnis. Ein Doppelklick öffnet das Bild in AutoNumber, zum Beispiel um Nummern zu korrigieren.

![Fenster „Mehrere Bilder nummerieren“ nach einem Durchgang](Pictures/09c_mehrere_bilder.png)
<!-- Zeigt: Fenster "Mehrere Bilder nummerieren" mit vier fertigen Bildern. Screenshot für V2.6 aufgenommen. -->

- Schrift, Farben, Art der Nummerierung und die übrigen Vorgaben kommen aus den Einstellungen (siehe [Kapitel 10](#10-einstellungen)). Gesichter werden immer gesucht, auch wenn die automatische Erkennung dort ausgeschaltet ist.
- Es wird nichts überschrieben. Gibt es eine Datei schon, erhält die neue eine Nummer, z. B. `Foto_num (2).jpg`.
- Bereits mit AutoNumber gespeicherte Bilder (JPG und PDF) werden nicht neu nummeriert. Sie erhalten aber eine Namensvorlage, in der die vorhandenen Namen schon stehen, und kommen unverändert mit in die ZIP-Datei.
- Bilder ohne erkannte Gesichter stehen in der Liste, werden aber nicht gespeichert. Bei einem Fehler geht es mit dem nächsten Bild weiter.
- CSV- und JSON-Dateien werden hier nicht erstellt. Sie entstehen wie gewohnt, wenn Sie ein Bild mit seinen Namen speichern (siehe [Kapitel 11](#11-csvjson-metadaten-export)).
- Mit **Abbrechen** wird nur das laufende Bild noch fertiggestellt. Bis dahin einzeln gespeicherte Bilder bleiben erhalten, eine ZIP-Datei wird nicht erstellt.

[![Video](Pictures/video.svg)](https://www.youtube.com/watch?v=FFLpG0M2FVI) Video auf YouTube: [Viele Bilder auf einmal nummerieren](https://www.youtube.com/watch?v=FFLpG0M2FVI), 51 Sekunden, ohne Ton.

### 9.7 Namensvorlage für andere

Oft wissen Verwandte oder Bekannte, wer auf einem Foto zu sehen ist. Mit einer Namensvorlage können sie die Namen eintragen, ohne AutoNumber zu haben. Bereits bekannte Namen stehen schon darin.

- Für das geöffnete Bild: **Datei → Namensvorlage exportieren...**
- Für viele Bilder auf einmal: im Fenster **Mehrere Bilder nummerieren** (siehe [9.6](#96-mehrere-bilder-nummerieren))

Es gibt zwei Formate:

- **Word (.docx):** enthält das Foto mit Nummern in einer für E-Mails geeigneten Größe, dazu eine Tabelle mit **Nr.**, **Name** und **Bemerkung**. Sie lässt sich am Computer ausfüllen oder ausdrucken.
- **Text (.txt):** eine Zeile je Person, zum Beispiel `4 = Maria Huber`, geeignet zum Einfügen in E-Mails und Messenger. Das nummerierte Bild schicken Sie dazu mit.

Titel, Beschreibung, Bild-ID und Reihentrenner werden übernommen, sofern vorhanden. Die Namen stehen in der Vorlage so wie in der Namensliste des Bildes, also mit den Details, die dort unter **Details** gewählt sind (siehe [7.1](#71-details-zur-person)); die Kennung steht nie darin. Die zurückgeschickten Namen tragen Sie selbst in AutoNumber ein.

<img src="Pictures/09d_namensvorlage_word.png" alt="Namensvorlage als Word-Dokument" width="480">

*Die Namensvorlage als Word-Dokument.*
<!-- Zeigt: erste Seite der Word-Namensvorlage zum Klassenfoto von 1910; nur drei Namen sind schon eingetragen, der Rest ist leer. Für V2.7 erstellt. -->

[![Video](Pictures/video.svg)](https://www.youtube.com/watch?v=tyo82w1ym4A) Video auf YouTube: [Namensvorlage: andere tragen die Namen ein](https://www.youtube.com/watch?v=tyo82w1ym4A), 31 Sekunden, ohne Ton.

### 9.8 Kopie ohne Details speichern

Die Details zu den Personen (siehe [7.1](#71-details-zur-person)) stehen nicht nur sichtbar im Bild, sondern auch unsichtbar in der gespeicherten Datei. Wenn Sie ein Bild weitergeben möchten, das nur die Namen enthält, wählen Sie **Datei → Kopie ohne Details speichern...**.

<img src="Pictures/09e_kopie_ohne_details.png" alt="Menü Datei mit „Kopie ohne Details speichern...“" width="302">
<!-- Zeigt: Menü Datei mit dem Eintrag "Kopie ohne Details speichern...". Screenshot für V3.0 aufgenommen. -->

- Die Kopie (JPG oder PDF) enthält die Namen, aber keine Details: weder gedruckt noch in den eingebetteten Daten.
- Als Dateiname wird der Name Ihrer Datei mit dem Zusatz `_ohne_Details` vorgeschlagen.
- Das geöffnete Bild behält seine Details, und **Speichern** schreibt weiterhin in Ihre eigene Datei.
- Der Menüpunkt ist nur aktiv, wenn zu mindestens einer Person Details eingetragen sind.

---

## 10. Einstellungen

Über **Datei → Einstellungen...** öffnen Sie die **Einstellungen**. Der Dialog ist in sieben Tabs gegliedert. Die hier festgelegten Werte sind Standardwerte für neue Bilder und überschreiben nie die Werte eines bereits bearbeiteten (gespeicherten) Bildes.

Für die meisten Nutzer reichen die mitgelieferten Standardwerte aus – ein Blick in die Einstellungen lohnt sich vor allem, wenn Sie viele ähnliche Fotos in Serie bearbeiten und einmalig eigene Standardgrößen/-farben festlegen möchten.

### 10.1 Formatierung

AutoNumber berechnet beim Laden eines Bildes automatisch eine Basis-Schriftgröße aus Auflösung und Größe des Bildes. Die Schieberegler in diesem Tab setzen jeweils einen Faktor relativ zu dieser Basis (100 % = Basisgröße).

Für jeden der folgenden Blöcke lassen sich Schriftgröße, Schriftfarbe und Hintergrundfarbe festlegen; bei den Nummern zusätzlich die Randfarbe:

- Nummern (inkl. Randfarbe)
- Titel
- Beschreibung
- Bild-ID
- Namensliste

Für Titel und Beschreibung legen Sie hier auch die **Ausrichtung** (linksbündig, zentriert, rechtsbündig) als Standard für neue Bilder fest.

Position und Aufbau der Namensliste stehen auf einem eigenen Tab (siehe [10.2](#102-namensliste)).

Der Button **„Auf das aktuelle Bild anwenden"** überträgt alle hier eingestellten Standardwerte sofort auf das gerade geöffnete Bild.

![Einstellungen – Tab Formatierung](Pictures/10a_einstellungen_formatierung.png)
<!-- Zeigt: Formatierung-Tab mit Schriftgrößen/Farben und der Ausrichtung von Titel und Beschreibung. Screenshot für V2.7 aufgenommen. -->

### 10.2 Namensliste

Hier legen Sie fest, wo die Namensliste bei neuen Bildern steht und wie sie aufgebaut ist (siehe [Kapitel 7](#7-namensliste)):

- **Position:** unter dem Bild oder rechts daneben, mit der Breite der seitlichen Liste
- **Aufbau:** Tabelle oder Fließtext, mit Ausrichtung, Nummerntext und Zeilenumbruch je Reihe; die **Spaltenzahl** der Tabelle
- **Nummern ohne Namen:** ob sie angezeigt werden, und sonst der Text der **Sammelzeile**
- **Details zur Person:** was hinter dem Namen steht: nur der Name, die Lebensdaten oder alle Details (siehe [7.1](#71-details-zur-person))
- **Reihentrenner** und **Reihentext**

Schriftgröße und Farben der Namensliste stellen Sie im Tab *Formatierung* ein. Der Button **„Auf das aktuelle Bild anwenden"** wirkt wie dort.

![Einstellungen – Tab Namensliste](Pictures/10h_einstellungen_namensliste.png)
<!-- Zeigt: Namensliste-Tab mit Position, Breite der seitlichen Liste und Aufbau (Darstellung, Ausrichtung, Nummerntext, Spalten, Nummern ohne Namen mit Sammelzeile, Details zur Person, Reihentrenner, Reihentext). Screenshot für V3.0 aufgenommen. -->

### 10.3 Sichtbarkeit

Legt fest, welche Elemente bei neu geöffneten Bildern standardmäßig sichtbar sind:

- Titel anzeigen
- Beschreibung anzeigen
- Bild-ID anzeigen
- Namensliste anzeigen

Diese Einstellungen wirken sich nur auf neue Bilder aus; die Sichtbarkeit lässt sich pro Bild jederzeit über die Augen-Symbole im Text-/Listenbereich individuell anpassen. Der Button **„Anwenden"** überträgt die gewählten Standardwerte sofort auf das gerade geöffnete Bild.

![Einstellungen – Tab Sichtbarkeit](Pictures/10b_einstellungen_sichtbarkeit.png)
<!-- Zeigt: Sichtbarkeit-Tab mit den vier Schaltern. Screenshot für V2.6 aufgenommen. -->

### 10.4 Erkennung

Dieser Tab steuert die automatische Gesichtserkennung für neu geöffnete Bilder:

- **Gesichter beim Öffnen automatisch erkennen:** schaltet die automatische Erkennung beim Öffnen ein/aus. „Gesichter neu erkennen" funktioniert auch bei ausgeschalteter automatischer Erkennung.
- **Nummerierung:** legt die Nummerierungsart für neu geöffnete Bilder fest: **Reihenweise**, **Von links nach rechts** oder **Manuelle Nummerierung** (siehe [6.2](#62-nummern-setzen-verschieben-und-löschen)). Für das aktuelle Bild wählen Sie sie im Hauptfenster.
- **Mit der untersten Reihe beginnen:** legt den **Standardwert** für die Zählrichtung neu geöffneter Bilder fest (siehe [6.3](#63-reihenmodus)). Ist der Schalter aus, beginnt die Nummerierung wie bisher bei der obersten Reihe; ist er ein, bei der untersten. Innerhalb einer Reihe wird immer von links nach rechts gezählt. Wie die Label-Position wirkt sich auch diese Änderung nicht auf ein bereits geöffnetes Bild aus – dafür nutzen Sie den Formatierungsdialog der Nummern (siehe [6.4](#64-formatieren)).

**Position des Labels im Gesicht:** Ein 3x3-Raster legt den **Standardwert** fest, an welcher Stelle des erkannten Gesichts das Nummern-Label bei neu geöffneten Bildern zentriert wird (z. B. oben links, Mitte, unten rechts) – der Standard ist „Unten Mitte" (leicht unterhalb des Kinns). Wie bei allen anderen Werten auf dieser Seite wird die Auswahl sofort als Standardwert gespeichert; es gibt hier keinen „Neu Erkennen"-Button, da sich die Änderung nicht auf ein bereits geöffnetes Bild auswirkt. Um die Position für das **aktuell geöffnete Bild** anzupassen und die Gesichter damit neu zu erkennen, nutzen Sie stattdessen den Formatierungsdialog der Nummern-Label (siehe [Kapitel 6.4](#64-formatieren)).

Die Gesichtserkennung läuft vollständig lokal auf Ihrem Rechner: Es werden keine Bilder oder Daten über das Internet verschickt, und es ist keine Internetverbindung erforderlich. AutoNumber nutzt dafür ein bewährtes Verfahren aus der Bildverarbeitungsbibliothek OpenCV, das speziell auf die Erkennung von Gesichtern spezialisiert ist. Es erkennt Gesichter auch auf alten oder gescannten Fotos zuverlässig – bei seitlicher Kopfhaltung, kleinen oder unscharfen Gesichtern und ungleichmäßiger Beleuchtung. Die Erkennungsschwelle ist fest auf einen Wert eingestellt, der für die allermeisten Fotos gute Ergebnisse liefert, und daher nicht über die Einstellungen veränderbar.

Für Nutzer mit technischem Interesse: eine ausführliche Erklärung des Verfahrens findet sich im offiziellen [OpenCV-Beitrag zu YuNet](https://docs.opencv.org/4.x/df/d20/classcv_1_1FaceDetectorYN.html).

![Einstellungen – Tab Erkennung](Pictures/10c_einstellungen_erkennung.png)
<!-- Zeigt: Erkennung-Tab mit automatischer Erkennung, 3x3-Raster und den drei Nummerierungsarten. Screenshot für V2.6 aufgenommen. -->

### 10.5 Bildgröße

Hier legen Sie fest, wie groß das Foto im nummerierten Bild (JPG oder PDF) höchstens wird.

- **Maximale Größe:** Wert in Megapixeln (1–500, Standard: **24**). 24 Megapixel entsprechen etwa einem A3-Blatt mit 300 dpi – zum Erkennen der Personen reicht das auch bei großen Gruppenfotos gut aus.

Ist ein Foto oder Scan größer als dieser Wert, bringt AutoNumber es **beim Öffnen** auf diese Größe und arbeitet anschließend nur noch mit dem verkleinerten Bild: Vorschau, Gesichtserkennung und das gespeicherte JPG/PDF haben alle diese Größe. So bleiben die erzeugten Dateien auch bei hochauflösenden Archivscans handlich (etwa für E-Mail oder Forum), und das Programm arbeitet flüssig. **Ihre Originaldatei bleibt immer unverändert.** Fotos, die kleiner sind als der eingestellte Wert, werden nicht verändert.

Wenn Sie Fotos einer hochauflösenden Kamera (z. B. 45 oder 60 Megapixel) in voller Größe nummerieren möchten, stellen Sie einen entsprechend höheren Wert ein.

**Achtung:** Sehr hohe Werte können dazu führen, dass AutoNumber sehr langsam wird, Gesichter nicht mehr zuverlässig erkennt oder – abhängig vom verfügbaren Arbeitsspeicher – mit einer Fehlermeldung oder ganz ohne Meldung abstürzt. Ab etwa 200 Megapixeln ist mit Abstürzen zu rechnen. Auch die gespeicherten Dateien werden entsprechend groß.

Die Einstellung gilt für neu geöffnete Fotos. Bereits mit AutoNumber gespeicherte JPG- oder PDF-Dateien werden immer in ihrer gespeicherten Größe geöffnet, unabhängig vom hier eingestellten Wert.

![Einstellungen – Tab Bildgröße](Pictures/10f_einstellungen_bildgroesse.png)
<!-- Zeigt: Bildgröße-Tab mit dem Zahlenfeld "Maximale Größe" (24 Megapixel) und dem Warnhinweis. Screenshot für V2.6 aufgenommen. -->

### 10.6 Export

- **Standardformat für „Speichern unter“:** JPG oder PDF – legt fest, welches Format im Speichern-unter-Dialog vorausgewählt ist (siehe [9.2](#92-speichern-unter)).
- **Suffix für gespeicherte Dateien:** wird beim Speichern automatisch an den Dateinamen angehängt (Standard: `_num`), z. B. auch `revision_01` oder leer für kein Suffix.
- **Eigenen Ausgabeordner verwenden:** schlägt beim Speichern unter... einen festgelegten Ordner statt des Fotoordners vor (absolut oder relativ – siehe [9.3](#93-eigener-ausgabeordner)).
- **CSV (Excel) Daten** / **JSON Daten:** aktiviert den zusätzlichen Metadaten-Export beim Speichern (siehe [Kapitel 11](#11-csvjson-metadaten-export)).

![Einstellungen – Tab Export](Pictures/10d_einstellungen_export.png)
<!-- Zeigt: Export-Tab mit Standardformat, Suffix, Ausgabeordner und den CSV/JSON-Schaltern. Screenshot für V2.6 aufgenommen. -->

### 10.7 Protokoll

AutoNumber hält die wichtigsten Schritte – geöffnete und gespeicherte Dateien, gefundene AutoNum-Daten, erkannte Gesichter, Warnungen und Fehler – in einer Protokolldatei fest. Sie enthält keine Bildinhalte oder Namen, nur Dateinamen und technische Angaben. Wenn etwas nicht wie erwartet funktioniert, hilft diese Datei bei der Fehlersuche: Bitte fügen Sie sie einer Fehlermeldung bei. Über **Hilfe → Protokolldatei öffnen** wird die aktuelle Datei im Standard-Texteditor geöffnet.

![Hilfe-Menü mit Protokolldatei öffnen](Pictures/12_hilfe_menu.png)

- **Protokoll schreiben:** schaltet die Protokolldatei ein oder aus (Standard: ein).
- **Speicherort der Protokolldatei:** leer lassen für den Standard-Speicherort `%AppData%\AutoNum\autonum.log`, oder über **Durchsuchen...** eine andere Datei wählen. Wird die Datei größer als etwa 1 MB, wird sie beim nächsten Programmstart als `autonum.log.1` beiseitegelegt und eine neue begonnen.

![Einstellungen – Tab Protokoll](Pictures/10e_einstellungen_protokoll.png)
<!-- Zeigt: Protokoll-Tab mit dem Schalter "Protokoll schreiben" und dem Speicherort (Beispielpfad). Screenshot für V2.6 aufgenommen. -->

### 10.8 Explorer

- **AutoNumber im Menü „Senden an" anzeigen:** fügt AutoNumber dem Menü **Senden an** des Windows-Explorers hinzu (Standard: aus). Klicken Sie dann mit der rechten Maustaste auf ein Bild und wählen Sie **Senden an → AutoNumber**. Mit mehreren Bildern oder einem Ordner öffnet sich das Fenster **Mehrere Bilder nummerieren** (siehe [9.6](#96-mehrere-bilder-nummerieren)). Unter Windows 11 finden Sie **Senden an** unter **Weitere Optionen anzeigen**.

Die Einstellung gilt für den angemeldeten Windows-Benutzer und funktioniert auch mit der ZIP-Version. Bevor Sie die ZIP-Version löschen, schalten Sie den Eintrag wieder aus. Windows zeigt ihn bei allen Dateitypen an, AutoNumber öffnet aber nur die unterstützten Formate (siehe [Kapitel 4](#4-bild-öffnen)).

![Einstellungen – Tab Explorer](Pictures/10g_einstellungen_explorer.png)
<!-- Zeigt: Explorer-Tab mit dem Schalter für das Menü "Senden an" (aus). Screenshot für V2.6 aufgenommen. -->

---

## 11. CSV/JSON-Metadaten-Export

Es gibt zwei Wege, Metadaten als eigene `.csv`- oder `.json`-Datei zu erhalten:

- **Automatisch beim Speichern:** Aktivieren Sie in den Einstellungen (Tab **Export**) „CSV (Excel) Daten“ und/oder „JSON Daten“. Ab dann wird bei jedem **Speichern** und **Speichern unter...** zusätzlich zur Bild-/PDF-Datei automatisch eine gleichnamige `.csv`- bzw. `.json`-Datei erzeugt.
- **Auf Wunsch, unabhängig vom Speichern:** Wählen Sie **Datei → Metadaten exportieren...**. Es öffnet sich ein Speichern-Dialog, in dem Sie Ort und Dateinamen wählen; ob eine CSV- oder JSON-Datei entsteht, ergibt sich aus der gewählten Dateiendung. Dieser Weg ist unabhängig von den Toggles in den Einstellungen – praktisch, wenn Sie z. B. nur die Namensliste aktualisiert haben und dafür nicht extra das Bild neu speichern möchten.

Diese Metadaten enthalten:
- Titel
- Beschreibung
- Bild-ID
- Namensliste (Nr. / Name)
- Details zu den Personen, sofern eingetragen (siehe [7.1](#71-details-zur-person)): Geburt und Tod mit Datum und Ort, Zusatz und Kennung. Die CSV-Datei erhält dafür sechs weitere Spalten.

**Anwendungsfall (Weiterverarbeitung):**
Die Metadaten können in **Excel**, **Datenbanken** oder anderen Anwendungen weiterverarbeitet werden.

Beispiel:
- Sie suchen in einer Datenbank oder Excel-Tabelle nach einem Namen.
- Als Ergebnis erhalten Sie die **Bild-ID** des Fotos, auf dem die Person vorkommt.
- Über die zugehörige **Nummer** im Bild können Sie die Person im Foto eindeutig zuordnen.

<img src="Pictures/11a_csv_export.png" alt="CSV-Metadaten in Excel" width="480">

*Die exportierte CSV-Datei, geöffnet in Excel.*
<!-- Zeigt: exportierte CSV-Datei in Excel geöffnet -->

<img src="Pictures/11b_json_export.png" alt="JSON-Metadaten" width="480">

*Die exportierte JSON-Datei, geöffnet in einem Text-/Code-Editor.*
<!-- Zeigt: exportierte JSON-Datei in einem Text-/Code-Editor -->

Hinweis:
- Für reine Ansicht, Druck oder einfache Weitergabe können Sie auch ohne Metadaten-Export speichern.
- Für Auswertung, Archivierung und strukturierte Suche ist der Export **mit** Metadaten empfehlenswert.

---

## 12. KI-Assistent

Mit der AutoNumber-Erweiterung kann ein KI-Assistent (ein Chat-Programm wie Claude Desktop oder ein anderes, das den Standard MCP unterstützt) Ihre nummerierten Bilder lesen und, wenn Sie es erlauben, ergänzen. Sie schreiben in normaler Sprache, was Sie möchten, zum Beispiel:

> Auf welchen Bildern ist Anna Bakke zu sehen? Zeig sie mir mit markierter Nummer.

> Meine Cousine hat mir die Namen zu diesem Foto geschickt. Trag sie bitte ein.

Der Assistent arbeitet mit den Dateien, die Sie mit AutoNumber gespeichert haben (JPG und PDF). AutoNumber selbst muss dazu nicht geöffnet sein.

*Diese Funktion ist neu und wird noch erprobt. Die Beispielnamen in diesem Kapitel sind frei erfunden.*

[![Video](Pictures/video.svg)](https://www.youtube.com/watch?v=LfLcLpZbel0) Video auf YouTube: [Bilder beschriften mit dem KI-Assistenten](https://www.youtube.com/watch?v=LfLcLpZbel0), 4 Minuten, ohne Ton. Es zeigt die Bildschirmaufnahme einer echten Sitzung: Namen aus einer E-Mail eintragen, mit dem Stammbaum abgleichen, eine Person auf mehreren Bildern suchen.

### 12.1 Was der Assistent kann

| Aufgabe | Beispiel |
|---|---|
| **Bilder auflisten** | Alle nummerierten Bilder eines Ordners mit Titel, Beschreibung, Nummern, Reihen, Namen und Details |
| **Personen suchen** | Eine Person über Namen, Ort, Datum oder Kennung in allen Bildern finden; Umlaute, Groß- und Kleinschreibung und die Reihenfolge der Wörter spielen keine Rolle |
| **Bilder zeigen** | Ein Bild im Chat anzeigen, auf Wunsch mit rot markierten Nummern oder als Ausschnitt um eine Person |
| **Namen eintragen** | Namen zu Nummern eintragen, ändern oder entfernen |
| **Details eintragen** | Geburt und Tod (Datum und Ort), Zusatz und Kennung einer Person eintragen (siehe [Abschnitt 7.1](#71-details-zur-person)) |
| **Titel und Beschreibung ändern** | Überschrift und Beschreibung eines Bildes setzen |
| **Änderung rückgängig machen** | Den Stand vor einer Änderung zurückholen |

Alles Weitere erledigt der Assistent selbst: Schreibweisen abgleichen, Tabellen erstellen, eine E-Mail auswerten, Ihren Stammbaum durchsuchen. Die Erweiterung liefert ihm dafür die Daten aus den Bildern und speichert die Änderungen so, wie AutoNumber es tun würde: Die Namensliste im Bild wird neu gezeichnet, und die Datei lässt sich danach wie gewohnt in AutoNumber öffnen.

**Was der Assistent nicht kann:**

- Fotos nummerieren, Nummern verschieben oder löschen
- Schriften, Farben, Position der Namensliste oder andere Einstellungen ändern
- Dateien außerhalb der von Ihnen gewählten Bilderordner lesen

Dafür verwenden Sie wie bisher AutoNumber.

### 12.2 Einrichten

Die Erweiterung ist ein sogenannter **MCP-Server**: ein kleines Programm auf Ihrem PC, über das ein Chat-Programm auf Ihre Bilder zugreift. MCP ist ein offener Standard, den viele Chat-Programme unterstützen. Die Erweiterung ist daher nicht an einen bestimmten Anbieter gebunden; erprobt ist sie bisher mit Claude Desktop.

Sie brauchen:

- einen Windows-PC, auf dem AutoNumber läuft,
- ein Chat-Programm, das **auf dem PC installiert** ist und **lokale** MCP-Server starten kann. Ein Assistent, der nur im Browser läuft, erreicht die Dateien auf Ihrem PC nicht,
- die Datei `AutoNumber-MCP-0.9.0.mcpb` (oder eine neuere Version) von der [Releases-Seite](https://github.com/luni64/AutoNum/releases/latest).

Wie eine Erweiterung eingebunden wird, ist von Programm zu Programm verschieden und ändert sich häufig. Fragen Sie deshalb am besten Ihren Assistenten selbst, zum Beispiel:

> Ich möchte den lokalen MCP-Server aus der Datei AutoNumber-MCP-0.9.0.mcpb in diesem Programm einrichten. Wie geht das Schritt für Schritt?

Die Programme verwenden dafür unterschiedliche Wörter: Erweiterung, Connector, Plugin, Tool oder MCP-Server. Manche öffnen die Datei mit einem Doppelklick, bei anderen tragen Sie das enthaltene Programm `autonum.exe` von Hand ein; die Angaben dazu stehen in der [README-Datei auf GitHub](https://github.com/luni64/AutoNum/blob/main/AutoNumberCli/README.md).

Zwei Dinge legen Sie beim Einrichten fest:

- **Bilderordner:** die Ordner, in denen Ihre nummerierten Bilder liegen. Unterordner gehören dazu; außerhalb liest die Erweiterung nichts.
- **Änderungen erlauben:** Lassen Sie das zunächst ausgeschaltet. Der Assistent kann dann nur lesen.

Beides können Sie später in den Einstellungen der Erweiterung ändern.

### 12.3 Datenschutz

- Die Erweiterung läuft auf Ihrem PC und liest nur in den Bilderordnern, die Sie gewählt haben.
- Was der Assistent liest oder anzeigt (Namen, Details, Titel, Bilder), wird Teil des Chats und damit **an den Anbieter des KI-Assistenten übertragen**. Wählen Sie die Bilderordner entsprechend aus.
- AutoNumber selbst schickt weiterhin keine Daten ins Internet.

### 12.4 Änderungen: erst ansehen, dann zustimmen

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

### 12.5 Beispiele

Die folgenden Anfragen sind nur Beispiele und sollen zeigen, was möglich ist. Sie brauchen keine bestimmte Formulierung: Schreiben Sie dem Assistenten in Ihren eigenen Worten, was Sie möchten. Auch die Ordner- und Dateinamen sind Beispiele. Mit „meine Bilder“ sind die eingestellten Bilderordner gemeint; Sie können auch einen Unterordner nennen, etwa „im Ordner Bakke“.

#### 12.5.1 Überblick gewinnen

> Welche nummerierten Bilder gibt es in meinen Bilderordnern? Gib mir eine Liste mit Titel, Zahl der Personen und wie viele davon einen Namen haben.

> Auf welchen Bildern fehlen noch Namen? Fang mit denen an, bei denen am wenigsten fehlt.

> Erstelle eine Excel-Tabelle aller Personen auf meinen Bildern mit den Spalten Bild, Datei, Nummer, Reihe, Name, Geburtsjahr und Sterbejahr.

> Gibt es Fotos, die doppelt vorhanden sind, zum Beispiel als JPG und als PDF? Unterscheiden sich die Namen in den beiden Fassungen?

#### 12.5.2 Personen finden

> Auf welchen Bildern ist Anna Bakke zu sehen? Zeig mir jedes Bild mit markierter Nummer.

> Zeig mir Ole Haugen auf dem Bild „Familie im Garten“ als Ausschnitt.

> Wer steht auf dem Bild „Familie im Garten“ in der zweiten Reihe?

> Wer auf meinen Bildern ist in Sogndal geboren?

> Auf welchen Bildern sind Anna Bakke und Lars Bakke gemeinsam zu sehen?

> Gibt es Personen, die auf verschiedenen Bildern unterschiedlich geschrieben sind, zum Beispiel einmal mit und einmal ohne Geburtsnamen?

> Auf meinen Bildern gibt es zwei Personen namens Ole Haugen. Woran kann ich sie unterscheiden?

#### 12.5.3 Namen eintragen

> Trag im Bild „Familie im Garten“ bei Nummer 4 „Kari Moen, geb. Lien“ ein.

> Nummer 7 heißt nicht Lars, sondern Lasse Bakke. Bitte korrigieren.

> Bei Nummer 12 bin ich mir nicht mehr sicher. Nimm den Namen wieder heraus.

Die Namen aus einer E-Mail oder einer ausgefüllten Namensvorlage (siehe [Abschnitt 9.7](#97-namensvorlage-für-andere)) übernimmt der Assistent, wenn Sie den Text in den Chat kopieren oder die Datei anhängen:

> Meine Cousine hat mir zu dem Bild „Familie im Garten“ geschrieben:
>
> „Hallo, ich habe mir das Foto angesehen. Die 4 ist Tante Kari, die 9 müsste Sigrid Dahl sein, und der Mann mit dem Bart, die 18, ist Großvater Ole. Die 20 ist vermutlich Knut als kleiner Junge, sicher bin ich nicht.“
>
> Trag bitte die Namen ein. Unsichere Angaben kennzeichne mit einem Fragezeichen.

Auch der Abgleich zweier Fassungen funktioniert, bei denen die Nummern nicht übereinstimmen:

> Ich habe das Foto „Schulklasse“ neu nummeriert, die Datei heißt Schulklasse_neu_num.jpg. Die Namen stehen noch in der alten Datei Schulklasse_num.jpg, dort aber mit anderen Nummern. Übertrage die Namen anhand der Positionen der Personen in die neue Datei und zeig mir vorher die Zuordnung.

#### 12.5.4 Details ergänzen

> Trag bei Nummer 3 im Bild „Familie im Garten“ ein: geboren am 2.3.1887 in Sogndal, gestorben 1961 in Bergen, Schwester von Lars Bakke.

> Ich hänge einen Auszug aus meinem Stammbaum an (GEDCOM-Datei). Ergänze bei den Personen auf dem Bild „Familie im Garten“ Geburts- und Sterbedaten und die Kennung aus dem Stammbaum. Frag nach, wenn mehrere Personen in Frage kommen, und trag nichts ein, was nicht im Stammbaum steht.

> Bei welchen Personen auf meinen Bildern fehlt noch ein Geburtsdatum?

> Prüfe die Lebensdaten auf dem Bild „Familie im Garten“: Passt das Alter der Personen zum Aufnahmejahr um 1910?

> Das Sterbedatum von Nummer 7 ist unsicher. Ändere es in „vor 1930“.

#### 12.5.5 Titel und Beschreibung

> Schlag mir für das Bild „Familie im Garten“ eine Überschrift und eine kurze Beschreibung vor: Anlass, Ort, ungefähres Jahr und wer zu sehen ist. Trag sie erst ein, wenn ich einverstanden bin.

> Ergänze in der Beschreibung des Bildes, dass das Foto aus dem Nachlass von Ingrid Haugen stammt.

#### 12.5.6 Weitergeben und nachfragen

> Was ist auf dem Bild „Familie im Garten“ noch offen? Stell mir die Fragen zusammen, die ich meiner Tante beim nächsten Besuch stellen sollte.

> Erstelle eine Liste aller Bilder, auf denen Ole Haugen zu sehen ist, mit Titel und Nummer, zum Einfügen in meine Familienchronik.

#### 12.5.7 Rückgängig machen

> Mach die letzte Änderung am Bild „Familie im Garten“ rückgängig.

> Welche früheren Stände gibt es von dem Bild „Familie im Garten“?

#### 12.5.8 Fertige Vorlagen

Die Erweiterung bringt drei fertige Anfragen mit, die Sie nur noch abschicken müssen. Wo sie zu finden sind, hängt vom Chat-Programm ab, meist in einem Menü am Eingabefeld:

- **Namensliste als Tabelle:** alle Personen eines Ordners als Excel-Tabelle
- **Wer ist noch unbekannt?:** je Bild die Nummern ohne Namen
- **Person auf den Bildern suchen:** eine Person suchen und in den Bildern zeigen

### 12.6 So läuft eine Änderung ab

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

### 12.7 Tipps

- **Sagen Sie, woher die Angaben stammen.** Der Assistent soll nur eintragen, was Sie ihm geben oder was in Ihren Unterlagen steht, und nichts erraten. Bitten Sie ihn im Zweifel ausdrücklich, bei Unklarheiten nachzufragen.
- **Lesen Sie die Vorschau.** Sie zeigt jeden alten und neuen Text. Das ist der Moment, in dem sich ein Irrtum am leichtesten korrigieren lässt.
- **Unsichere Angaben kennzeichnen.** Daten sind freier Text: „um 1854“, „vor 1860“ oder ein Fragezeichen hinter einem Namen bleiben so stehen, wie sie eingetragen werden.
- **Gleiche Namen:** Mutter und Tochter oder Vater und Sohn heißen oft gleich. Ein Treffer bei der Suche ist eine Übereinstimmung des Namens, kein Beweis, dass es dieselbe Person ist. Details und die Kennung aus dem Stammbaumprogramm helfen bei der Unterscheidung.
- **Ein Bild nach dem anderen.** Bei vielen Änderungen behalten Sie so den Überblick über die Vorschau.

### 12.8 Wenn etwas nicht klappt

**Der Assistent findet keine Bilder.**
Prüfen Sie die Bilderordner in den Einstellungen der Erweiterung. Gefunden werden nur JPG- und PDF-Dateien, die mit AutoNumber gespeichert wurden; ein Foto ohne Nummern muss zuerst in AutoNumber nummeriert werden.

**Der Assistent meldet, dass Änderungen ausgeschaltet sind.**
Schalten Sie in den Einstellungen der Erweiterung **Änderungen erlauben** ein.

**Der Assistent meldet, dass die Datei in AutoNumber geöffnet ist.**
Schließen Sie das Bild in AutoNumber und bitten Sie den Assistenten, es noch einmal zu versuchen.

**Die eingetragenen Namen oder Details sind im Bild nicht zu sehen.**
Die Namensliste ist für dieses Bild ausgeblendet, oder unter **Details** ist „Nur Name“ oder „Lebensdaten“ gewählt. Die Angaben sind gespeichert; ändern Sie die Anzeige in AutoNumber (siehe [Kapitel 7](#7-namensliste)).

**Ein sehr altes Bild lässt sich nicht ändern oder anzeigen.**
Dateien aus sehr frühen AutoNumber-Versionen enthalten das Originalfoto nicht. Öffnen Sie eine solche Datei einmal in AutoNumber und speichern Sie sie neu.

**Eine Änderung war falsch.**
Bitten Sie den Assistenten, sie rückgängig zu machen. Die früheren Stände liegen außerdem als normale Dateien im Unterordner `AutoNumber-Sicherung`.

---

## 13. Tipps für die Ahnenforschung

- Arbeiten Sie das Foto zuerst komplett auf, bevor Sie Namen eintragen: zunächst die **Ausrichtung** (Drehen), danach bei Bedarf den **Reihenmodus** einrichten und die Positionen der Nummern-Label feinjustieren. Reihenmodus und Label-Positionen lassen sich zwar auch später noch ändern, aber es ist effizienter, das vor der Namenszuordnung zu erledigen.
- Nutzen Sie die **Bild-ID** für Signaturen (Archiv, Albumseite, Quelle).
- Verwenden Sie kurze, klare Namensformen und tragen Sie Geburts- und Sterbedaten als Details ein (siehe [7.1](#71-details-zur-person)). So bleibt die Namensliste lesbar, und die Person lässt sich später trotzdem eindeutig zuordnen.
- Speichern Sie Zwischenschritte als bearbeitbare Datei (PDF), wenn noch Unsicherheiten bei Personen bestehen.
- Halten Sie den Mauszeiger über eine Nummer, um den zugeordneten Namen als Tooltip zu sehen – so prüfen Sie die Zuordnung schnell, gerade bei Fotos mit vielen Personen.

---

## 14. Häufige Fragen (FAQ)

**Gesichter wurden nicht erkannt – was tun?**
- Prüfen Sie Ausrichtung und Bildqualität.
- Nutzen Sie „Gesichter neu erkennen“.
- Wenn das Ergebnis weiter unpassend ist: „Alle löschen“ und Nummern manuell setzen.

**Die Nummerierungsreihenfolge passt nicht zu den Reihen im Foto?**
- Nutzen Sie den Reihenmodus (siehe [6.3](#63-reihenmodus)), um Reihengrenzen direkt im Bild festzulegen.
- Soll die Zählung bei der vordersten statt bei der obersten Reihe beginnen, aktivieren Sie „Mit der untersten Reihe beginnen" – für das aktuelle Bild im Formatierungsdialog der Nummern (siehe [6.4](#64-formatieren)), als Standard für neue Bilder in den Einstellungen (siehe [10.4](#104-erkennung)).

**Namensliste wirkt zu klein/groß?**
- Öffnen Sie den Formatierungsdialog der Namensliste (Zahnrad-Symbol) und passen Sie die Größe an.

**Warum kommt eine Warnung vor dem Öffnen/Drehen/Löschen/Neu erkennen?**
- Damit bereits eingetragene Namen und von Hand gesetzte Nummern (bei **Manueller Nummerierung**) nicht versehentlich verloren gehen.

---

## 15. Installation

AutoNumber steht auf der [GitHub-Releases-Seite](https://github.com/luni64/AutoNum/releases) zum Download bereit. Dort finden Sie zu jeder Version zwei Download-Möglichkeiten:

1. **ZIP-Archiv (portabel):** Laden Sie die ZIP-Datei herunter und entpacken Sie sie in einen beliebigen Ordner auf Ihrem PC. Starten Sie AutoNumber anschließend durch Doppelklick auf `AutoNum.exe` – es ist keine Installation nötig.
2. **Installer:** Laden Sie die Setup-Datei (`.exe`) herunter und führen Sie sie aus. Der Installer richtet AutoNumber wie eine gewöhnliche Windows-Anwendung ein, inklusive Startmenü-Eintrag.

Beide Varianten enthalten dieselbe Programmversion – welche Sie wählen, ist reine Geschmackssache. Das ZIP-Archiv eignet sich z. B. für den Einsatz von einem USB-Stick, ohne Spuren auf dem PC zu hinterlassen; der Installer ist für die dauerhafte Nutzung auf einem PC bequemer.

---

## 16. Anhang

### 16.1 Tastatur- und Maus-Kurzreferenz

| Aktion | Bedienung |
|---|---|
| Bild verschieben | Linke Maustaste ziehen |
| Zoomen | Mausrad |
| Neues Nummern-Label | Rechtsklick auf freie Bildstelle |
| Nummern-Label löschen | Rechtsklick auf bestehendes Label |
| Alle Label gemeinsam verschieben | Strg + Label ziehen |
| Reihengrenze verschieben | Ziehen der Linie |
| Reihengrenze kippen | Ziehen an einem Endpunkt |
| Speichern | Strg+S |

### 16.2 Versionshinweis

Dieses Handbuch beschreibt AutoNumber V3.0. Es wird bei Bedarf um weitere Screenshots und Beispiele ergänzt.

---

## 17. Bildnachweis

Die Beispielfotos in diesem Handbuch sind historische Aufnahmen aus Wikimedia Commons. Sie sind gemeinfrei, weil der Fotograf vor mehr als 70 Jahren gestorben ist oder die Aufnahme anonym vor über 100 Jahren entstand; für das Titelbild sind laut dem besitzenden Archiv keine urheberrechtlichen Beschränkungen bekannt. Für das Handbuch wurden sie mit AutoNumber bearbeitet: Nummern, Namen und Texte wurden ergänzt, einige Bilder sind beschnitten.

**Alle Namen in den Beispielen sind frei erfunden.** Sie haben nichts mit den abgebildeten Personen zu tun.

| Bild | Verwendet in | Nachweis |
|---|---|---|
| Schulklasse, Hebenshausen, 1910 | [Kapitel 2](#2-oberfläche-im-überblick), [7](#7-namensliste), [9.2](#92-speichern-unter), [9.7](#97-namensvorlage-für-andere) | Foto: unbekannter Fotograf, Hebenshausen 1910 / heimatgeschichte-hebenshausen.de, gemeinfrei, via [Wikimedia Commons](https://commons.wikimedia.org/?curid=153733056) |
| Familie im Garten, Norwegen, um 1900–1922 | [Kapitel 6.3](#63-reihenmodus), [7](#7-namensliste) | Foto: Knut A. Aaning (1880–1922) / Fylkesarkivet i Sogn og Fjordane, gemeinfrei, via Wikimedia Commons ([Datei](https://commons.wikimedia.org/?curid=25675203)) |
| Studentengruppe, Wake Forest College, North Carolina, um 1910 | Titelbild | Foto: J. C. Knowles Collection, PhC.182, State Archives of North Carolina, keine bekannten urheberrechtlichen Beschränkungen, via [Wikimedia Commons](https://commons.wikimedia.org/?curid=54991396) |
| Hochzeitsgesellschaft, Platte großflächig zerstört, Norwegen, um 1900–1922 | [Kapitel 6.5](#65-alte-und-beschädigte-fotos) | Foto: Knut A. Aaning (1880–1922) / Fylkesarkivet i Sogn og Fjordane, gemeinfrei, via Wikimedia Commons ([Datei](https://commons.wikimedia.org/?curid=30457032)) |
| Hochzeitsgesellschaft, Platte mit Flecken und Löchern, Norwegen, um 1900–1922 | [Kapitel 6.5](#65-alte-und-beschädigte-fotos) | Foto: Knut A. Aaning (1880–1922) / Fylkesarkivet i Sogn og Fjordane, gemeinfrei, via Wikimedia Commons ([Datei](https://commons.wikimedia.org/?curid=30457030)) |
