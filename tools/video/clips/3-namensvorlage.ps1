$Head='AutoNumber 2.6'; $Title='Namensvorlage: andere tragen die Namen ein'; $Credit='Beispielfoto: KI-generiert'; $Icons=@()
function Setup { $h=StartApp 20 5 1240 630 'F:\Fotos\Fasching_1953.jpg'; [W]::Glide($X0+479,$Y0+260,200); [W]::RClick(); Nap 0.5
 [W]::Glide($X0+1010,$Y0+100,200); [W]::Click(); $keys.SendKeys('Fasching 1953{TAB}{TAB}{TAB}{TAB}'); Nap 0.3; [W]::Glide($X0+640,$Y0+550,200) }
function Play {
 Cap 'Sie wissen nicht, wer auf dem Foto ist? Fragen Sie andere!'; Nap 2.8
 Cap '„Datei“ → „Namensvorlage exportieren“'; Tap 66 55 700; Nap 0.4; Tap 130 240 450; Nap 0.5; SaveAs 'Vorlage.docx'
 Still 'word1' 4 'Word-Dokument mit Foto und Tabelle, fertig zum Verschicken'
 Still 'word2' 4 'Verwandte tragen die Namen ein, ganz ohne AutoNumber'
 [W]::Glide($X0+66,$Y0+55,200); [W]::Click(); Nap 0.4; [W]::Glide($X0+130,$Y0+240,200); [W]::Click(); SaveAs 'Vorlage.txt'
 Still 'text' 4 'Oder als einfacher Text, für E-Mail und Messenger'
 [W]::Glide($X0+640,$Y0+550,200); Nap 0.3; On
 Cap 'Kommt die Antwort, tragen Sie die Namen ein'; Tap 1025 376; Keys $Names[0]; $keys.SendKeys('{ENTER}'); Nap 0.3; Keys $Names[1]; $keys.SendKeys('{ENTER}')
 Fast 4; foreach($n in $Names[2..11]){ Nap 0.15; Keys $n; $keys.SendKeys('{ENTER}') }; Nap 0.4; Fast 1
 Cap 'Fertig: Alle Namen stehen beim Bild'; [W]::Glide($X0+800,$Y0+560,400); Nap 2.6
}
function After {
 & "$V\page.ps1" "$take\disk\Vorlage.docx" $take $Names
 PageCard "$take\page1.png" "$take\word1.png" 630 20 652 922; 
 # only the part with the names, so that they are readable
 $im=[Drawing.Bitmap]::FromFile("$take\page2.png"); $im.Clone((New-Object Drawing.Rectangle 0,680,1300,1013),$im.PixelFormat).Save("$take\part2.png"); $im.Dispose(); PageCard "$take\part2.png" "$take\word2.png" 370 20 1180 920
 $b,$g=New-Pic 1300 1300 ([Drawing.Color]::White); $g.DrawString([IO.File]::ReadAllText("$take\disk\Vorlage.txt"),(Font 35),[Drawing.Brushes]::Black,(New-Object Drawing.RectangleF 60,50,1180,1220)); $b.Save("$take\textpage.png"); PageCard "$take\textpage.png" "$take\text.png" 500 20 920 920
}
