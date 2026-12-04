# Release Notes V2.5.1 (für Ahnenforschung)

Diese Version geht auf Meldungen aus dem Forum zurück: Sehr große Scans – etwa TIFF-Dateien mit mehreren hundert Megabyte – ließen das Programm ohne jede Meldung abstürzen. AutoNumber kommt damit jetzt zurecht, und Sie können selbst festlegen, wie groß das nummerierte Bild höchstens werden soll. Außerdem werden Gesichter in Nahaufnahmen und Porträts jetzt gefunden.

## Neue Funktionen

- **Größe des nummerierten Bildes einstellbar**
  - Im neuen Reiter **Bildgröße** der Einstellungen (Datei → Einstellungen) legen Sie fest, wie groß das Foto im nummerierten Bild (JPG oder PDF) höchstens wird. Voreingestellt sind **24 Megapixel** – das entspricht etwa einem A3-Blatt mit 300 dpi.
  - Größere Fotos und Scans werden beim Öffnen auf diese Größe gebracht. So bleiben die erzeugten Dateien auch bei hochauflösenden Archivscans handlich, etwa für E-Mail oder Forum, und das Programm arbeitet flüssig. Zum Erkennen der Personen ist eine sehr hohe Auflösung nicht nötig.
  - **Ihre Originaldatei bleibt immer unverändert.**
  - Wer Fotos einer hochauflösenden Kamera in voller Größe behalten möchte, stellt einfach einen höheren Wert ein. Sehr hohe Werte können das Programm allerdings verlangsamen oder – je nach Arbeitsspeicher – zum Absturz bringen; ab etwa 200 Megapixeln ist damit zu rechnen.

## Fehlerbehebungen

- **Absturz bei sehr großen Scans:** Scans ab etwa 230 Megapixeln (z. B. eine TIFF-Datei mit 695 MB) beendeten das Programm beim Öffnen ohne jede Meldung. Solche Bilder lassen sich jetzt öffnen, bearbeiten und speichern.
- **Fehlermeldung „UCEERR_RENDERTHREADFAILURE"** bei sehr großen Scans, z. B. nach „Gesichter neu erkennen", tritt nicht mehr auf.
- **Gesichter in Nahaufnahmen wurden nicht erkannt:** Füllte ein Gesicht einen großen Teil eines hochauflösenden Bildes (z. B. ein gescanntes Porträt), fand die Erkennung „0 Gesichter". Große Gesichter werden jetzt ebenfalls gefunden; bei normalen Gruppenfotos ändert sich nichts.

## Hinweise für bestehende Dateien

- Bereits mit AutoNumber gespeicherte Bilder und PDFs werden unverändert in ihrer gespeicherten Größe geöffnet – die neue Einstellung wirkt nur auf neu geöffnete Fotos.

---

Vielen Dank fürs Nutzen von AutoNum bei Ihrer Ahnenforschung – und herzlichen Dank an alle, die Fehler im Forum melden und Vorabversionen testen.
