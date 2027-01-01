# Changelog

Alle wesentlichen Änderungen an AutoNumber werden in dieser Datei dokumentiert. Das Format orientiert sich an [Keep a Changelog](https://keepachangelog.com/de/1.1.0/); die Versionen entsprechen den getaggten [GitHub-Releases](https://github.com/luni64/AutoNum/releases).

## V3.0.0 - 2027-01-01

**Neu**

- Details zur Person: Jede Zeile der Namensliste hat am rechten Rand eine kleine Schaltfläche. Sie öffnet „Details zur Person“ mit Geburt und Tod (Datum und Ort), einem Zusatz (zum Beispiel „Sohn des Joseph Müller *1799“) und einer Kennung, etwa der Nummer der Person im Stammbaumprogramm. So bleibt eine Person auch für spätere Generationen eindeutig zu finden. Im Formatierungsdialog der Namensliste wählen Sie unter „Details“, wie viel davon im Bild steht: nur der Name, die Lebensdaten („(1839–1901)“, „(*1839)“, „(†1901)“) oder alle Details. Die Details werden mit dem Bild gespeichert und erscheinen auch in der Namensvorlage und im CSV/JSON-Export.
- Kopie ohne Details: „Datei → Kopie ohne Details speichern...“ schreibt ein JPG oder PDF zum Weitergeben, das die Namen enthält, aber keine Details, weder sichtbar noch in der Datei verborgen.
- Namensliste als Fließtext: Im Formatierungsdialog der Namensliste schalten Sie unter „Darstellung“ zwischen Tabelle und Fließtext um („(1) Anna Huber, (2) Josef Maier, …“). Der Fließtext braucht deutlich weniger Platz. Einstellbar sind die Ausrichtung (linksbündig, zentriert, Blocksatz), die Schreibweise der Nummer („Nummerntext“) und ob jede Reihe in einer neuen Zeile beginnt. Der Fließtext erscheint in der Vorschau und im JPG; das PDF zeigt weiterhin die Tabelle.
- Nummern ohne Namen: Mit dem neuen Schalter „Nummern ohne Namen anzeigen“ lassen sich Nummern ohne Namen aus der Liste weglassen. Auf Wunsch nennt eine Sammelzeile am Ende die weggelassenen Nummern, zum Beispiel „Nicht identifiziert: 1, 7, 9“.
- Nummern sperren: Ein neuer Schalter (Vorhängeschloss) neben der Nummerierung schützt die Nummern vor versehentlichem Verschieben, Hinzufügen und Löschen. Solange er eingeschaltet ist, verschiebt das Ziehen auf einer Nummer den Bildausschnitt.
- Ausrichtung für Überschrift und Beschreibung: Beide lassen sich linksbündig, zentriert oder rechtsbündig setzen.
- KI-Assistent (experimentell): Mit der neuen AutoNumber-Erweiterung kann ein KI-Assistent Ihre nummerierten Bilder lesen und, wenn Sie es erlauben, Namen, Details, Überschrift und Beschreibung eintragen, zum Beispiel aus einer E-Mail oder aus Ihrem Stammbaum. Er zeigt jede Änderung vorher an; der alte Stand bleibt als Sicherung erhalten. Die Erweiterung ist nicht Teil des Installationsprogramms, sondern eine eigene Datei auf der Download-Seite. Das Handbuch beschreibt sie in Kapitel 12, ein Video zeigt eine Sitzung. Erprobt ist sie bisher mit Claude Desktop.

**Geändert**

- Einstellungen: Position und Aufbau der Namensliste stehen jetzt in einem eigenen Reiter „Namensliste“. Der Reiter „Formatierung“ enthält nur noch Größen, Farben und die Ausrichtung von Überschrift und Beschreibung.
- Im gespeicherten JPG sind die Reihentexte der Namensliste („Reihe 2:“) jetzt fett, wie in der Vorschau.
- Jedes gespeicherte Bild trägt jetzt eine unsichtbare Kennung des Fotos. Damit lassen sich verschiedene Fassungen desselben Fotos (JPG, PDF, Kopien) als zusammengehörig erkennen. Ältere Dateien erhalten sie beim nächsten Speichern.
- Handbuch: Die Beispielbilder sind jetzt gemeinfreie historische Fotos mit erfundenen Namen; ein neues Kapitel „Bildnachweis“ nennt die Quellen. Neu ist außerdem der Abschnitt „Alte und beschädigte Fotos“.

**Behoben**

- Die Beschreibung stand in der Vorschau linksbündig, im gespeicherten JPG aber zentriert. Jetzt ist sie auch im JPG linksbündig.
- Im gespeicherten JPG wurde eine mehrzeilige Beschreibung am Rand des Fotos abgeschnitten, wenn es auch eine Überschrift gab. Jeder Text bekommt jetzt die Höhe, die seine Zeilen brauchen.
- Dateien aus AutoNumber 2.2 oder älter wurden mit viel zu großen Texten geöffnet (Namensliste, Überschrift, Beschreibung, Bild-ID). Sie öffnen sich jetzt mit den gespeicherten Schriftgrößen.
- Beim Verschieben aller Nummern mit Strg+Ziehen konnten Nummern über eine Reihengrenze geraten und wurden dann neu nummeriert. Die Reihengrenzen wandern jetzt mit.
- In der Namensliste wurde eine Zeile ohne Namen bei drei oder vier Spalten doppelt so hoch.
- In den Einstellungen war die Beschriftung von „Jede Reihe in neuer Zeile“ bei der Standardbreite des Fensters abgeschnitten.

## V2.6.1 - 2026-12-30

**Behoben**

- In der Namensliste wurden Nummern mit zwei oder mehr Stellen abgeschnitten, wenn die Schrift der Namensliste groß war, etwa bei hochauflösenden Fotos: Statt „10“ stand dort nur „1“. Die Nummernspalte passt sich jetzt der Schriftgröße an. Das betrifft die Vorschau und das gespeicherte JPG.

## V2.6.0 - 2026-12-28

**Neu**

- Mehrere Bilder auf einmal nummerieren: Unter „Datei → Mehrere Bilder nummerieren...“ nummerieren Sie einen ganzen Ordner oder ausgewählte Bilder in einem Durchgang, auf Wunsch mit Unterordnern. Alle erzeugten Bilder lassen sich in einer ZIP-Datei zusammenfassen. Vorhandene Dateien werden nie überschrieben.
- Namensvorlage für andere: Unter „Datei → Namensvorlage exportieren...“ erstellen Sie ein Word-Dokument mit dem nummerierten Foto und einer Tabelle oder eine Textdatei, in die Verwandte und Bekannte die Namen eintragen können. AutoNumber brauchen sie dafür nicht. Bereits bekannte Namen stehen schon darin.
- Drei Arten der Nummerierung, wählbar neben dem Reihenmodus: „Reihenweise“ wie bisher, „Von links nach rechts“ über das ganze Bild und „Manuelle Nummerierung“, bei der sich vorhandene Nummern nicht mehr ändern. Den Standard für neue Bilder legen Sie in den Einstellungen unter „Erkennung“ fest.
- Bilder und Ordner lassen sich in das Programmfenster oder auf das Programmsymbol ziehen. Im Windows-Explorer steht AutoNumber unter „Öffnen mit“ zur Verfügung, einen Eintrag unter „Senden an“ können Sie in den Einstellungen (neuer Reiter „Explorer“) einschalten.

**Geändert**

- Bevor ein Bild mit eingetragenen Namen durch ein anderes ersetzt wird, fragt AutoNumber nach. Bei der manuellen Nummerierung gibt es auch vor „Alle löschen“ und „Bild drehen“ eine Rückfrage, wenn von Hand gesetzte Nummern verloren gingen.
- Für die Gesichtserkennung wird eine andere Programmbibliothek verwendet. Die Ergebnisse sind gleich geblieben.
- Installer und ZIP-Datei sind kleiner geworden und enthalten jetzt alle Lizenztexte der verwendeten Bibliotheken.

**Behoben**

- Gespeicherte JPG-Dateien mit Überschrift oder Beschreibung ließen sich in manchen Fällen nicht wieder öffnen, wenn die Namensliste neben dem Bild stand oder ausgeblendet war. Auch bereits betroffene Dateien lassen sich jetzt wieder öffnen.
- Im Feld „Reihentext“ der Namensliste verschwanden eingegebene Leerzeichen am Ende sofort wieder.
- „Gesichter neu erkennen“ erkennt die Reihen jetzt auch, wenn die automatische Gesichtserkennung ausgeschaltet ist.
- Reihentrenner, Reihentext und Spaltenzahl der Namensliste werden mit „Als Standard übernehmen“ gespeichert.
- Ohne Gesichtserkennung gesetzte Nummern waren zu groß.
- Wird eine Nummer an ihrer Nachbarin vorbei oder in eine andere Reihe gezogen, wird sofort neu nummeriert. Bisher konnte die Namensliste nach dem erneuten Öffnen durcheinandergeraten.
- Bei Bildern mit 16, 32 oder 48 Bit Farbtiefe schlug die Gesichtserkennung fehl oder fand nichts.

## V2.5.1 - 2026-12-04

**Neu**

- Die Größe des nummerierten Bildes ist einstellbar: Im neuen Reiter „Bildgröße" der Einstellungen legen Sie fest, wie groß das Foto im nummerierten Bild (JPG oder PDF) höchstens wird (Standard: 24 Megapixel, etwa ein A3-Blatt mit 300 dpi). Größere Fotos und Scans werden beim Öffnen auf diese Größe gebracht; die Originaldatei bleibt unverändert. Bereits mit AutoNumber gespeicherte Dateien werden weiterhin in ihrer gespeicherten Größe geöffnet.

**Behoben**

- Sehr große Scans (ab etwa 230 Megapixeln, z. B. eine TIFF-Datei mit 695 MB) beendeten das Programm beim Öffnen ohne jede Meldung.
- Die Fehlermeldung „UCEERR_RENDERTHREADFAILURE" bei sehr großen Scans, z. B. nach „Gesichter neu erkennen", tritt nicht mehr auf.
- Gesichter in Nahaufnahmen und hochauflösenden Porträtscans wurden nicht erkannt („0 Gesichter"). Große Gesichter werden jetzt ebenfalls gefunden; bei normalen Gruppenfotos ändert sich nichts.

## V2.5.0 - 2026-10-15

**Neu**

- Die Namensliste kann rechts neben dem Bild stehen statt darunter. Position und Breite der seitlichen Liste (15–100 % der Bildbreite) werden pro Bild im Formatieren-Dialog der Namensliste eingestellt und lassen sich als Standard übernehmen; der Standard für neue Bilder steht auch unter Datei → Einstellungen → Formatierung. Überschrift und Beschreibung erstrecken sich dann über Bild und Liste, die Bild-ID bleibt unter dem Bild. Die Position wird im Bild mitgespeichert.
- Protokolldatei: AutoNumber hält die wichtigsten Schritte (geöffnete und gespeicherte Dateien, gefundene AutoNum-Daten und deren Version, erkannte Gesichter, Warnungen und Fehler) in `%AppData%\AutoNum\autonum.log` fest. Hilfe → Protokolldatei öffnen zeigt sie an; im neuen Reiter „Protokoll" der Einstellungen lässt sie sich abschalten oder der Speicherort ändern. Bei Problemen bitte diese Datei der Fehlermeldung beifügen.

**Geändert**

- Die AutoNum-Daten eines gespeicherten JPG liegen jetzt in einem eigenen Abschnitt der JPEG-Datei statt im EXIF-Feld „UserComment". Die EXIF-Daten des Originals bleiben dadurch vollständig erhalten, und Programme wie digiKam, die das UserComment-Feld überschreiben, löschen die AutoNum-Daten nicht mehr. Ältere Bilder werden weiterhin geöffnet; ältere AutoNumber-Versionen können mit V2.5 gespeicherte Bilder dagegen nur noch als normales Foto öffnen.
- Die Formatieren-Dialoge für Nummern und Namensliste sind übersichtlicher gestaltet: Abschnitte mit Überschriften und sauber ausgerichtete Felder.
- Der Einstellungsdialog ist etwas höher, sodass der Reiter „Erkennung" ohne Scrollen vollständig sichtbar ist; die Reiterleiste hat keinen weißen Hintergrund mehr.

**Behoben**

- Absturz beim Speichern als JPG bei Fotos mit umfangreichen EXIF-Daten (z. B. einem großen eingebetteten Vorschaubild der Kamera).
- Ein Fehler des JPEG-Encoders beim Speichern führt nicht mehr zum Absturz, sondern zu einer Fehlermeldung.
- Unerwartete Fehler beenden das Programm nicht mehr stillschweigend: Es erscheint eine Fehlermeldung, und die Details werden in der Protokolldatei festgehalten.

## V2.4.0 - 2026-07-27

**Neu**

- Die Nummerierung kann jetzt wahlweise bei der untersten (vordersten) Reihe beginnen statt bei der obersten; innerhalb einer Reihe wird weiterhin von links nach rechts gezählt.
- Einstellbar als Standard für neue Bilder unter Datei → Einstellungen → Erkennung und pro Bild im Formatieren-Dialog der Nummern, wo die Nummern sofort neu vergeben werden.
- Die gewählte Richtung wird pro Bild mitgespeichert und bleibt beim erneuten Öffnen erhalten.
- Die Reihentrenner der Namensliste zählen beim Nummerieren von unten die vorderste Reihe als „Reihe 1", sodass die Liste in Vorschau, JPG und PDF durchgehend von 1 bis n lesbar bleibt.

## V2.3.0 - 2026-07-12

**Neu**

- Datei-Menü ersetzt die bisherigen Öffnen-/Speichern-Buttons und das Einstellungen-Zahnrad: Öffnen, Speichern (Strg+S), Speichern unter... (JPG oder PDF in einem Dialog), Metadaten exportieren... und Datei → Einstellungen; die Bildvorschau hat dadurch mehr Platz.
- Neues Hilfe-Menü mit Link zum Online-Handbuch unter [autonumber.niggl-schlagbauer.de](https://autonumber.niggl-schlagbauer.de/).
- Gesichtserkennung auf ein modernes DNN-Verfahren (YuNet) umgestellt — deutlich zuverlässiger auf alten und gescannten Fotos.
- Deutlich verbesserte automatische Reihenerkennung: Reihen werden wie von einem Menschen gezählt gruppiert, die Reihengrenzen folgen als schräge, parallele Linien der Neigung des Fotos.
- Die Größe der Nummern richtet sich bei neuen Bildern wieder nach der erkannten Gesichtsgröße statt nur nach der Bildbreite.
- Wählbarer Anker für neu erkannte Nummern relativ zum Gesicht (3×3-Raster), als App-Standard in den Einstellungen und pro Bild im Formatieren-Dialog.
- Bewegt man die Maus über einen Eintrag der Namensliste, wird die zugehörige Nummer im Bild hervorgehoben.
- Strg+Ziehen verschiebt alle Nummern gemeinsam.
- Die Schriftgröße von Namensliste, Überschrift, Beschreibung und Bild-ID ist unabhängig von der Nummerngröße einstellbar.

**Geändert**

- Der Öffnen-Dialog merkt sich den Ordner der Originalfotos, unabhängig davon, wohin gespeichert wurde.
- Der Einstellungen-Dialog hat jetzt OK und Abbrechen: Änderungen werden erst mit OK übernommen und gespeichert.
- Öffnen und Drehen großer Fotos ist deutlich schneller; das Speichern großer Scans belegt nicht mehr kurzzeitig sehr viel Arbeitsspeicher.
- Flüssigeres Arbeiten bei Fotos mit vielen Personen (Hervorheben, Ziehen von Reihengrenzen).
- Die Version im Fenstertitel kommt aus der Projektdatei und kann bei Releases nicht mehr vergessen werden.

**Behoben**

- „Speichern unter..." hängt einen relativen Ausgabeordner nicht mehr bei jedem Speichern erneut an; relative Ausgabeordner funktionieren jetzt generell zuverlässig, und bei unbrauchbarem Ausgabeordner erscheint eine Meldung statt eines stillen Ausweichens.
- Graustufen-JPEGs ließen die Gesichtserkennung abstürzen.
- Die gespeicherte Nummernposition war um den halben Nummerndurchmesser versetzt; alte Dateien werden beim Öffnen automatisch korrigiert.
- Fehler beim Öffnen eines Bildes werden nicht mehr verschluckt, sondern angezeigt; Speichern ohne geladenes Bild meldet sich jetzt ebenfalls.
- PDF: Das Bild verschwand in Acrobat DC beim Scrollen bei 100 % Zoom; außerdem einen ungültigen Eintrag im PDF-Dateiverzeichnis behoben.
- Die Anker-Auswahl in den Erkennungs-Einstellungen sprang teils auf die vorherige Auswahl zurück.

## V2.2.0 - 2026-07-06

**Neu**
- Automatische Reihenerkennung und -verwaltung: Reihen können automatisch erkannt, manuell bearbeitet und flexibel zurückgesetzt werden.
- Neuer Button „Zoom auf Bild", der im Reihenmodus Bild und Reihen-Bedienelemente gemeinsam in den sichtbaren Bereich einpasst.
- Neuer Bereich „Erkennung" in den Einstellungen für Gesichtserkennung und Reihenerkennung.
- Gesichtserkennung und Reihenerkennung lassen sich für neue Bilder unabhängig voneinander ein- und ausschalten.
- Erkennungsparameter können direkt in den Einstellungen angepasst und mit einem Klick erneut angewendet werden, inklusive Zurücksetzen auf die Standardwerte.
- Die Formatierung der Nummern kann als Standard gespeichert werden.

**Geändert**
- Namensliste und Reihenbearbeitung wurden optisch überarbeitet und sind einfacher zu bedienen.
- Die Bedienelemente des Reihenmodus wurden vereinfacht: Das Eingabefeld für die Reihenanzahl entfällt, und der Reihenmodus-Schalter befindet sich jetzt in der Gruppe „Nummerierung".
- Das Standardlayout für neue Bilder wurde überarbeitet und ist kompakter.
- Bearbeitbare PDF-Dateien werden als standardkonforme PDF-Anhänge gespeichert und können wieder geöffnet werden.
- Viele Symbole der Werkzeugleiste wurden durch einen einheitlicheren Symbolsatz ersetzt.

**Behoben**
- AutoNum fragt jetzt mit „Wiederholen/Abbrechen" nach, wenn die zu speichernde Datei gerade in einem anderen Programm geöffnet ist.
- Der sichtbare Bildausschnitt wird beim erneuten Öffnen eines gespeicherten Bildes wieder korrekt hergestellt.
- Die Zuordnung von Personen zu Reihen funktioniert jetzt auch dann korrekt, wenn Reihengrenzen schräg gezogen wurden.
- Die Namensliste im PDF verwendet eine schmalere Nummernspalte.
- Lange Überschriften und Bildinformationen werden umbrochen statt abgeschnitten.

## V2.1.0 - 2026-07-01

**Neu**
- Neuer Button „Jetzt exportieren" unter Einstellungen → Export für den direkten Metadaten-Export.

**Behoben**
- Der PDF-Export berücksichtigt jetzt wie der JPG-Export die Metadaten-Optionen unter Einstellungen → Export (CSV-/JSON-Begleitdateien).
- Zuvor eingegebene bildbezogene Texte (Überschrift, Bildinformationen, Bild-ID) werden beim Öffnen eines neuen Bildes korrekt zurückgesetzt.

## V2.0.0 - 2026-06-30

**Neu**
- Neue Bild-Aktionsleiste unter der Vorschau: Drehen um 90°, Zoom auf Inhalt anpassen.
- Getrennte Speichern-Buttons: „Als JPG speichern" und „Als PDF speichern" (bleibt bearbeitbar).
- Metadaten-Export: Überschrift, Beschreibung, Bild-ID und Namensliste können als `.csv` oder `.json` exportiert werden, z. B. zur Weiterverarbeitung in Excel oder Datenbanken.
- PDFs wieder öffnen: Mit AutoNumber erstellte PDF-Dateien lassen sich wie JPGs erneut öffnen und weiterbearbeiten.
- Mehr Kontrolle über die Namensliste: Die Spaltenanzahl ist pro Bild einstellbar (1–4), z. B. für kompakte Listen bei größeren Gruppenfotos.
- Eigene Felder für Bildinformationen und Bild-ID, getrennt von der Überschrift, jeweils unabhängig ein-/ausblendbar und formatierbar.

**Geändert**
- Einheitlicher Formatierungsdialog für Überschrift, Bildinformationen, Bild-ID und Namensliste mit klarerer Prozentanzeige für Größen.
- Überarbeitetes Einstellungsfenster mit klareren Bereichen für Schriften, Erkennung und Speichern; Standardwerte lassen sich einfacher übernehmen.
- Größen, Schriftarten und Sichtbarkeit werden beim erneuten Öffnen einer Datei zuverlässiger wiederhergestellt.
- Verbesserte Darstellungsqualität für kleine Nummern und Namenslisten im JPG- und PDF-Export.
- AutoNum-Dateien benötigen zum Bearbeiten nicht mehr das Originalbild — alle nötigen Informationen sind direkt in den Metadaten gespeichert.

## V1.3.0 - 2025-10-25

**Behoben**
- Beim Öffnen von mit AutoNum erstellten Bildern wurde die Nummerngröße falsch (zu klein) gesetzt.
- Das Öffnen von mit AutoNum erstellten Bildern löste eine automatische Neunummerierung aus und veränderte damit manuell angepasste Nummerierungen.

## V1.2.1 - 2025-03-10

**Neu**
- Beim Öffnen eines nummerierten Bildes, dessen Original nicht automatisch gefunden wird, kann jetzt danach gesucht werden.

**Geändert**
- Umstellung auf `Bitmap.Open` statt der OpenCV-Lademethode; die unterstützten Eingabeformate reduzieren sich dadurch auf JPG, PNG, TIFF, BMP, GIF und EXIF.
- Der Export ist vorübergehend auf JPG beschränkt (wegen der Metadaten-Verarbeitung).

**Behoben**
- Beim Öffnen eines nummerierten Bildes war die Nummerngröße falsch.
- Abstürze beim Öffnen von Nicht-Bilddateien behoben.

## V1.2.0 - 2025-03-05

**Neu**
- Beta-Unterstützung für das Öffnen und Bearbeiten bereits nummerierter Bilder, z. B. um nachträglich identifizierte Personen in einem vorhandenen Bild zu ergänzen.

> **Hinweis:** AutoNumber benötigt in dieser Version zum Bearbeiten eines nummerierten Bildes das Originalbild; dessen Speicherort wird beim Speichern in den Metadaten abgelegt. Mit älteren Versionen erstellte Bilder ohne diese Metadaten können nicht bearbeitet werden.

## V1.1.15 - 2025-03-03

**Geändert**
- Neue Oberfläche und neue Funktionen (erste dokumentierte Version).
