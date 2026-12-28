$Title='Die Namensliste gestalten'; $Credit='Beispielfoto: KI-generiert'; $Icons=@()
function Setup { $h=StartApp 20 5 1240 630 'F:\Fotos\Fasching_1953.jpg'; AddFox; [W]::Glide($X0+1025,$Y0+376,100); [W]::Click(); EnterNames 0 11 5; Nap 0.4
 [W]::Glide($X0+320,$Y0+150,100); [W]::Wheel(-1); Nap 0.2; [W]::Wheel(-1); Nap 0.2; [W]::Glide($X0+640,$Y0+555,100); Nap 0.5 }
function Play {
 Cap 'Das Zahnrad neben der Namensliste öffnet die Gestaltung'; Nap 1; Tap 1211 354 800; Nap 0.5; Cut
 $d=WaitWin 'formatieren'; Nap 0.5; Place $d 660 60 0 0; On; Nap 1
 Cap 'Die Liste kann unter dem Bild stehen ...'; Tap 787 348; Nap 1.6
 Cap '... in bis zu vier Spalten'; Tap 810 213; Nap 0.6; Tap 800 283 400; Nap 2
 Cap 'Der Text über jeder Reihe ist frei wählbar'; Tap 900 277; $keys.SendKeys('{HOME}+{RIGHT 5}'); Nap 0.4; Keys 'Gruppe' 90; Nap 1.8
 Cap 'Die Reihentrenner lassen sich ausblenden'; Tap 787 245; Nap 1.8; Tap 787 245 100; Nap 0.5
 Cap 'Schriftgröße und Farben ändern'; Drag 813 148 822 148; Nap 1.6
 Cap 'Oder rechts neben dem Bild, mit einstellbarer Breite'; Tap 810 213; Nap 0.4; Tap 800 239 300; Nap 0.3; Tap 914 348; Nap 0.6; Drag 926 379 975 379; Nap 0.4; Tap 1197 449; Nap 2
 Cap 'Das Auge blendet die Liste aus und wieder ein'; Tap 1173 354; Nap 1.4; Tap 1173 354 100; [W]::Glide($X0+640,$Y0+560,400); Nap 1.6
}
