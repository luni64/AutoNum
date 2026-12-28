$Title='Nummern setzen, verschieben, gestalten'; $Credit='Beispielfoto: KI-generiert'; $Icons=@()
function Setup { $h=StartApp 20 5 1240 630 'F:\Fotos\Fasching_1953.jpg'; [W]::Glide($X0+640,$Y0+555,100) }
function Play {
 Cap 'Rechtsklick auf eine freie Stelle setzt eine Nummer'; Nap 0.8; RTap 479 260; Nap 0.3; Go 560 555 400; Nap 1.4
 Cap 'Rechtsklick auf eine Nummer löscht sie wieder'; RTap 286 396; Nap 0.3; Go 330 555 400; Nap 1.3; RTap 286 396; Nap 0.3; Go 330 555 400; Nap 0.5
 Cap 'Mit der Maus lässt sich jede Nummer verschieben'; Drag 479 260 486 226; Nap 0.3; Go 560 555 400; Nap 1
 Cap 'Strg + Ziehen verschiebt alle gemeinsam'; Go 344 244; Ev 'click' '344,244'; [W]::Ctrl($true); [W]::Down(); Nap 0.25; [W]::Glide($X0+362,$Y0+251,900); Nap 0.2; [W]::Up(); [W]::Ctrl($false); Nap 0.3; Go 560 555 400; Nap 1
 Cap 'Das Zahnrad öffnet Größe und Farben'; Tap 836 597; Nap 0.5; Cut
 $d=WaitWin 'formatieren'; Nap 0.5; Place $d 560 60 0 0; On; Drag 730 148 748 148; Nap 1
 Tap 1024 148; Nap 1; Tap 1016 399; Nap 1; Tap 1024 148 400; Nap 0.6; Tap 1097 463; Nap 0.5
 Cap 'Mausrad: ins Bild zoomen'; Go 290 280; for($i=0;$i -lt 9;$i++){ [W]::Wheel(1); Nap 0.09 }; Nap 1.8
 Cap 'Dieser Knopf zeigt wieder das ganze Bild'; Tap 134 597; Nap 2
}
