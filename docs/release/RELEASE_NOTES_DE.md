# Release Notes V3.0.0 (für Ahnenforschung)

Diese Version bringt drei größere Neuerungen: Details zu jeder Person (Lebensdaten, Orte, Kennung aus dem Stammbaum), die Namensliste als platzsparenden Fließtext und, als Experiment, eine Erweiterung für KI-Assistenten. Dazu kommen einige Verbesserungen und Fehlerbehebungen.

## Neue Funktionen

- Details zur Person: Jede Zeile der Namensliste hat am rechten Rand eine kleine Schaltfläche. Sie öffnet „Details zur Person“ mit Geburt und Tod (Datum und Ort), einem Zusatz (zum Beispiel „Sohn des Joseph Müller *1799“) und einer Kennung, etwa der Nummer der Person im Stammbaumprogramm. So bleibt eine Person auch für spätere Generationen eindeutig zu finden. Im Formatierungsdialog der Namensliste wählen Sie unter „Details“, wie viel davon im Bild steht: nur der Name, die Lebensdaten („(1839–1901)“, „(*1839)“, „(†1901)“) oder alle Details. Die Details werden mit dem Bild gespeichert und erscheinen auch in der Namensvorlage und im CSV/JSON-Export.
- Kopie ohne Details: „Datei → Kopie ohne Details speichern...“ schreibt ein JPG oder PDF zum Weitergeben, das die Namen enthält, aber keine Details, weder sichtbar noch in der Datei verborgen.
- Namensliste als Fließtext: Im Formatierungsdialog der Namensliste schalten Sie unter „Darstellung“ zwischen Tabelle und Fließtext um („(1) Anna Huber, (2) Josef Maier, …“). Der Fließtext braucht deutlich weniger Platz. Einstellbar sind die Ausrichtung (linksbündig, zentriert, Blocksatz), die Schreibweise der Nummer („Nummerntext“) und ob jede Reihe in einer neuen Zeile beginnt. Der Fließtext erscheint in der Vorschau und im JPG; das PDF zeigt weiterhin die Tabelle.
- Nummern ohne Namen: Mit dem neuen Schalter „Nummern ohne Namen anzeigen“ lassen sich Nummern ohne Namen aus der Liste weglassen. Auf Wunsch nennt eine Sammelzeile am Ende die weggelassenen Nummern, zum Beispiel „Nicht identifiziert: 1, 7, 9“.
- Nummern sperren: Ein neuer Schalter (Vorhängeschloss) neben der Nummerierung schützt die Nummern vor versehentlichem Verschieben, Hinzufügen und Löschen. Solange er eingeschaltet ist, verschiebt das Ziehen auf einer Nummer den Bildausschnitt.
- Ausrichtung für Überschrift und Beschreibung: Beide lassen sich linksbündig, zentriert oder rechtsbündig setzen.
- KI-Assistent (experimentell): Mit der neuen AutoNumber-Erweiterung kann ein KI-Assistent Ihre nummerierten Bilder lesen und, wenn Sie es erlauben, Namen, Details, Überschrift und Beschreibung eintragen, zum Beispiel aus einer E-Mail oder aus Ihrem Stammbaum. Er zeigt jede Änderung vorher an; der alte Stand bleibt als Sicherung erhalten. Die Erweiterung ist nicht Teil des Installationsprogramms, sondern eine eigene Datei auf der Download-Seite. Das Handbuch beschreibt sie in Kapitel 12, ein Video zeigt eine Sitzung. Erprobt ist sie bisher mit Claude Desktop.

## Verbesserungen

- Einstellungen: Position und Aufbau der Namensliste stehen jetzt in einem eigenen Reiter „Namensliste“. Der Reiter „Formatierung“ enthält nur noch Größen, Farben und die Ausrichtung von Überschrift und Beschreibung.
- Im gespeicherten JPG sind die Reihentexte der Namensliste („Reihe 2:“) jetzt fett, wie in der Vorschau.
- Jedes gespeicherte Bild trägt jetzt eine unsichtbare Kennung des Fotos. Damit lassen sich verschiedene Fassungen desselben Fotos (JPG, PDF, Kopien) als zusammengehörig erkennen. Ältere Dateien erhalten sie beim nächsten Speichern.
- Handbuch: Die Beispielbilder sind jetzt gemeinfreie historische Fotos mit erfundenen Namen; ein neues Kapitel „Bildnachweis“ nennt die Quellen. Neu ist außerdem der Abschnitt „Alte und beschädigte Fotos“.

## Fehlerbehebungen

- Die Beschreibung stand in der Vorschau linksbündig, im gespeicherten JPG aber zentriert. Jetzt ist sie auch im JPG linksbündig.
- Im gespeicherten JPG wurde eine mehrzeilige Beschreibung am Rand des Fotos abgeschnitten, wenn es auch eine Überschrift gab. Jeder Text bekommt jetzt die Höhe, die seine Zeilen brauchen.
- Dateien aus AutoNumber 2.2 oder älter wurden mit viel zu großen Texten geöffnet (Namensliste, Überschrift, Beschreibung, Bild-ID). Sie öffnen sich jetzt mit den gespeicherten Schriftgrößen.
- Beim Verschieben aller Nummern mit Strg+Ziehen konnten Nummern über eine Reihengrenze geraten und wurden dann neu nummeriert. Die Reihengrenzen wandern jetzt mit.
- In der Namensliste wurde eine Zeile ohne Namen bei drei oder vier Spalten doppelt so hoch.
- In den Einstellungen war die Beschriftung von „Jede Reihe in neuer Zeile“ bei der Standardbreite des Fensters abgeschnitten.

## Hinweise für bestehende Dateien

- Bereits mit AutoNumber gespeicherte Bilder und PDFs lassen sich wie gewohnt öffnen. Bilder ohne Details sehen aus wie bisher.
- Dateien, die mit Version 3.0 gespeichert wurden und Details enthalten, zeigen in älteren Versionen von AutoNumber nur die Namen. Wird eine solche Datei dort erneut gespeichert, gehen die Details verloren.

## KI-Assistent: bitte beachten

- Die Erweiterung ist experimentell und hat eine eigene Versionsnummer (0.9). Sie wird getrennt vom Programm als Datei `AutoNumber-MCP-0.9.0.mcpb` angeboten.
- Was der Assistent liest oder anzeigt, wird Teil des Chats und damit an den Anbieter des Assistenten übertragen. AutoNumber selbst schickt weiterhin keine Daten ins Internet.
- Ohne die Einstellung „Änderungen erlauben“ kann der Assistent nur lesen.

---

Vielen Dank fürs Nutzen von AutoNum bei Ihrer Ahnenforschung – und herzlichen Dank an alle, die Fehler melden und Verbesserungen vorschlagen.
