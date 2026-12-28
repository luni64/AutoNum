$Head='AutoNumber 2.6'; $Title='Bilder schneller öffnen'; $Credit='Beispielfoto: Stadsmuseet i Stockholm, um 1910, gemeinfrei'; $Icons='Fotos\Schulklasse_1910.jpg@165@170','Fotos@165@400'
# 47 names would leave little room for the photo
$Settings='{ "SchemaVersion": 13, "DefaultNamesEnabled": false, "DefaultLabelDiameterScale": 1.7 }'
function Setup { $h=StartApp 330 5 930 630; [W]::Glide($X0+250,$Y0+560,100) }
function Play {
 Cap 'Neu: Bild einfach ins Fenster ziehen'; Nap 1; Drag 165 170 600 300; Nap 0.6
 Cap 'Die Gesichter werden sofort erkannt und nummeriert'; Nap 4
 Cap 'Mehrere Bilder oder ein ganzer Ordner? Geht genauso'; Drag 165 400 600 300; Nap 0.6; Cut
 $b=WaitWin 'Mehrere Bilder nummerieren'; Nap 1; Place $b 420 20 760 600; On
 Cap 'Sie werden in einem Durchgang nummeriert'; Nap 3; Cut; [W]::Close($b); Nap 0.8; [void][W]::SetForegroundWindow($h); On
 Cap 'Neu in den Einstellungen: „Senden an“'; Tap 376 55; Nap 0.4; Tap 430 317 450; Nap 0.6; Cut
 $s=WaitWin 'Einstellungen'; Nap 0.8; Place $s 420 5 740 600; On; Nap 0.4; Tap 480 217; Nap 1.4
 Cap 'Einmal einschalten ...'; Tap 598 169; Nap 1.5; Tap 955 570; Nap 0.8
 Cap '... dann im Explorer: Rechtsklick aufs Bild → „Senden an“ → „AutoNumber“'; Nap 3.5
}
