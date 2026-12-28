$Title='Speichern und später weiterbearbeiten'; $Credit='Beispielfoto: KI-generiert'; $Icons='Fotos\Fasching_1953.jpg@165@170','Fasching_1953_num.jpg@165@400'
function Setup { $h=StartApp 330 5 930 630 'F:\Fotos\Fasching_1953.jpg'; [W]::Glide($X0+1025,$Y0+376,100); [W]::Click(); EnterNames 0 4 5; [W]::Glide($X0+1010,$Y0+100,100); [W]::Click(); Keys 'Fasching 1953' 5; [W]::Glide($X0+1025,$Y0+501,100); [W]::Click(); [W]::Glide($X0+640,$Y0+560,100) }
function Play {
 Cap 'Noch nicht alle Namen bekannt? Trotzdem speichern'; Nap 1.6; Tap 376 55 700; Nap 0.4; Tap 430 187 450; Nap 0.5; SaveAs 'Fasching_1953_num.jpg'; Nap 0.6; On
 Cap 'Das Originalfoto bleibt immer unverändert'; Go 165 170; Nap 0.8; Go 165 400 500; Nap 1.4; Cut
 StopApp; Nap 0.5; $h=StartApp 330 5 930 630; [W]::Glide($X0+250,$Y0+560,100); On
 Cap 'Später: die gespeicherte Datei einfach wieder öffnen'; Nap 0.8; Drag 165 400 600 300; Nap 1.5
 Cap 'Nummern, Namen und Gestaltung sind wieder da'; Nap 2.6
 Cap 'Fehlende Namen ergänzen'; Tap 1025 501; EnterNames 5 5; Fast 4; EnterNames 6 10; Nap 0.4; Fast 1; Nap 0.8
 Cap 'Strg + S speichert in dieselbe Datei'; [W]::Glide($X0+640,$Y0+560,300); $keys.SendKeys('^s'); Nap 2.4; Cut
 [W]::Glide($X0+376,$Y0+55,100); [W]::Click(); Nap 0.4; [W]::Glide($X0+430,$Y0+187,100); [W]::Click(); SaveAs 'Fasching_1953_num.pdf'
 Still 'pdf' 4.5 'Auch als PDF: teilen, drucken und wieder bearbeiten'
}
function After { & "$V\pdf.ps1" "$take\disk\Fasching_1953_num.pdf"; FitCard "$take\disk\Fasching_1953_num.png" "$take\pdf.png" }
