$Head='AutoNumber 2.6'; $Title='Drei Arten zu nummerieren'; $Credit='Beispielfoto: KI-generiert'; $Icons=@()
function Setup { $h=StartApp 20 5 1240 560 'F:\Fotos\Fasching_1953.jpg'; [W]::Glide($X0+300,$Y0+500,100) }
function Mode($y){ Tap 611 527; Nap 0.5; Tap 590 $y 350; [W]::Glide($X0+680,$Y0+500,250) }
function Play {
 Cap 'Neu: Sie wählen, wie nummeriert wird'; Nap 0.7; Tap 611 527; Nap 1.4; Tap 590 552 300; Nap 0.3
 Cap 'Reihenweise: Reihe für Reihe, von links nach rechts'; Go 320 225; [W]::Glide($X0+400,$Y0+225,500); Nap 2
 Cap 'Neue Person: die folgenden Nummern rücken auf'; RTap 485 250; Nap 0.4; Go 560 440 400; Nap 2.3
 Cap 'Von links nach rechts: quer über das ganze Bild'; Mode 574; Nap 3
 Cap 'Manuell: vorhandene Nummern ändern sich nicht mehr'; Mode 596; Nap 2.2
 Cap 'Person gelöscht: alle anderen behalten ihre Nummer'; RTap 241 230; Nap 0.3; Go 140 400 400; Nap 2.6
 Cap 'Die nächste neue Person bekommt die freie Nummer'; RTap 241 222; Nap 0.3; Go 140 400 400; Nap 2.4
 Cap 'Ideal, wenn das nummerierte Bild schon verschickt ist'; Nap 3
}
