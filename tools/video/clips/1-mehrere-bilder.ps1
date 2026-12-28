$Head='AutoNumber 2.6'; $Title='Viele Bilder auf einmal nummerieren'; $Credit='Beispielfoto: KI-generiert'; $Icons='Fotos@240@240'
function Setup { $h=StartApp 20 5 1240 630; [W]::Glide($X0+640,$Y0+420,100) }
function Play {
 Cap 'Viele Fotos in einem Durchgang nummerieren'; Nap 1.9
 Cap '„Datei“ → „Mehrere Bilder nummerieren“'; Tap 66 55 800; Nap 0.4; Tap 168 116 450; Nap 0.6; Cut
 $b=WaitWin 'Mehrere Bilder nummerieren'; Nap 0.6; [W]::Close($h); Nap 0.8; Place $b 505 20 760 600; [W]::Glide($X0+300,$Y0+400,200); Nap 0.4; On
 Cap 'Ordner auswählen oder mehrere Bilder (Strg / Umschalt + Klick)'; Nap 0.4; Go 1133 80; Nap 1.1; Go 1209 80 300; Nap 1.5
 Cap 'Oder einfach den Ordner ins Fenster ziehen'; Nap 0.3; Drag 240 240 880 430; Nap 1.3
 Cap 'Ergebnisse in eigenem Ordner, Originale bleiben unverändert'; Go 800 160; Nap 2.3
 Cap 'Auf Wunsch mit Namensvorlagen für Word'; Tap 951 234; Nap 1.9
 Cap 'Starten: Gesichter finden und nummerieren'; Tap 1083 583; [W]::Glide($X0+1000,$Y0+635,300); Nap 0.7
 Fast 2.5; WaitFile 'F:\Fotos\Nummeriert\Fotos_Namen.docx'; Fast 1; Nap 0.8
 Cap 'So viele Personen wurden gefunden'; Go 960 400 450; Nap 1.6
 Cap 'Doppelklick öffnet das Bild'; Go 640 327 450; Nap 0.6; Tap2 640 327 100; Nap 0.7; Cut
 $e=WaitWin 'Fasching_1953_num.jpg'; Nap 0.4; [W]::Close($b); Nap 2.5; Place $e 20 5 1240 630; Fit 20 5 630; On
 Cap 'Nummern und Namensliste sind fertig'; Nap 2.1
 Cap 'Jemand fehlt? Rechtsklick setzt die Nummer'; RTap 479 260 700; Nap 0.5; Go 700 560 450; Nap 1.3
 Cap 'Namen eintragen – fertig!'; Tap 1025 476; Keys 'Max Huber'; Nap 0.2; $keys.SendKeys('{ENTER}'); Nap 2; Cut
 Still 'word' 3.5 'Word-Vorlage: Verwandte tragen die Namen ein, ganz ohne AutoNumber'
}
function After { & "$V\page.ps1" (Get-ChildItem "$take\disk\Fotos\Nummeriert\Fasching*.docx").FullName $take; PageCard "$take\page1.png" "$take\word.png" 630 20 652 922 }
