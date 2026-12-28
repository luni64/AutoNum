$Title='Reihen erkennen und anpassen'; $Credit='Beispielfoto: KI-generiert'; $Icons=@()
$Settings='{ "SchemaVersion": 13, "DefaultNamesEnabled": false, "DefaultLabelDiameterScale": 1.3 }'
function Setup { $h=StartApp 20 5 1240 630 'F:\Fotos\Fasching_1953.jpg'; [W]::Glide($X0+440,$Y0+310,100); [W]::Wheel(-1); Nap 0.2; [W]::Wheel(-1); Nap 0.5
 [W]::Glide($X0+597,$Y0+285,100); [W]::RClick(); Nap 0.3; [W]::Glide($X0+640,$Y0+555,100) }
function Play {
 Cap 'AutoNumber erkennt die Reihen von selbst'; Nap 2.2
 Cap 'Der Reihenmodus zeigt sie an, jede in eigener Farbe'; Tap 725 597; Nap 2.4
 Cap 'Falsche Reihe? Die Grenze mit der Maus verschieben'; Drag 715 270 715 300; Nap 0.3; Go 640 555 400; Nap 2
 Cap 'Papierkorb: Reihe entfernen'; Tap 736 320; Nap 0.3; Go 640 555 400; Nap 1.8
 Cap 'Klick in den Farbstreifen: neue Reihe'; Go 725 300; Nap 0.4; Tap 725 340 400; Nap 0.3; Go 640 555 400; Nap 1.8
 Cap 'Die Zählung kann auch mit der untersten Reihe beginnen'; Tap 836 597; Nap 0.5; Cut
 $d=WaitWin 'formatieren'; Nap 0.5; Place $d 676 60 0 0; On; Tap 713 406; Nap 1.8; Tap 1213 463; Nap 0.8
 Cap 'Reihenmodus ausschalten – fertig!'; Tap 725 597; Nap 0.3; Go 640 555 400; Nap 1.8
}
