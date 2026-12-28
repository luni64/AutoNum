$Title='Vom Foto zur fertigen Namensliste'; $Credit='Beispielfoto: KI-generiert'; $Icons='Fotos\Fasching_1953.jpg@165@170'
function Setup { $h=StartApp 330 5 930 630; [W]::Glide($X0+250,$Y0+560,100) }
function Play {
 Cap 'Foto in AutoNumber ziehen oder über „Datei“ → „Öffnen“ laden'; Nap 1.6; Drag 165 170 600 300; Nap 1.2; Cut
 Nap 1.5; Place $h 20 5 1240 630; Fit 20 5 630; On
 Cap 'AutoNumber findet und nummeriert die Gesichter'; Nap 2.6
 Cap 'Gesicht übersehen? Rechtsklick setzt die Nummer'; RTap 479 260; Nap 0.3; Go 560 555 400; Nap 1.3
 Cap 'Überschrift und Beschreibung eingeben'; Tap 1010 100; Keys 'Fasching 1953'; Nap 0.2; Tap 1010 190 400; Keys 'Kinder des Dorfes vor dem Umzug' 30; Nap 0.8
 Cap 'Namen in die Liste eintragen'; Tap 1025 376; EnterNames 0 1; Fast 4; EnterNames 2 11; Nap 0.4; Fast 1; [W]::Glide($X0+800,$Y0+565,400); Nap 1.2
 Cap '„Datei“ → „Speichern unter“, als JPG oder PDF'; Tap 66 55 700; Nap 0.4; Tap 120 187 450; Nap 0.6; SaveAs 'Fasching_1953_num.jpg'
 Still 'result' 4.5 'Fertig – zum Weitergeben, Drucken oder Archivieren'
}
function After { FitCard "$take\disk\Fasching_1953_num.jpg" "$take\result.png" }
