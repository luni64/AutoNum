# Captions, click ring, title and end card as PNG in $take. Dot-sourced by record.ps1.
function New-Pic($w,$h,$bg){ $b=New-Object Drawing.Bitmap $w,$h,([Drawing.Imaging.PixelFormat]::Format32bppArgb); $g=[Drawing.Graphics]::FromImage($b); $g.SmoothingMode='AntiAlias'; $g.TextRenderingHint='AntiAliasGridFit'; $g.InterpolationMode='HighQualityBicubic'; if($bg){$g.Clear($bg)}; $b,$g }
function Font($s,$n='Segoe UI'){ New-Object Drawing.Font $n,$s,([Drawing.GraphicsUnit]::Pixel) }
$cf=New-Object Drawing.StringFormat; $cf.Alignment='Center'; $cf.LineAlignment='Center'
$blue=[Drawing.Color]::FromArgb(50,146,223); $bg=[Drawing.Color]::FromArgb(222,230,238); $wb=[Drawing.Brushes]::White; $db=New-Object Drawing.SolidBrush ([Drawing.Color]::FromArgb(32,44,58))
function RoundRect($x,$y,$w,$h,$r){ $p=New-Object Drawing.Drawing2D.GraphicsPath; $p.AddArc($x,$y,$r,$r,180,90);$p.AddArc($x+$w-$r,$y,$r,$r,270,90);$p.AddArc($x+$w-$r,$y+$h-$r,$r,$r,0,90);$p.AddArc($x,$y+$h-$r,$r,$r,90,90);$p.CloseFigure(); $p }
function Line($g,$t,$size,$y,$h,$font='Segoe UI'){ $g.DrawString($t,(Font $size $font),$wb,(New-Object Drawing.RectangleF 0,$y,1920,$h),$cf) }
function Caption($t,$file){ $b,$g=New-Pic 1920 100 $null; $f=Font 40 'Segoe UI Semibold'; $w=[int]$g.MeasureString($t,$f).Width+60; if($w -gt 1880){ throw "caption too wide: $t" }
 $g.FillPath($db,(RoundRect (960-$w/2) 11 $w 78 26)); $g.DrawString($t,$f,$wb,(New-Object Drawing.RectangleF (960-$w/2),11,$w,78),$cf); $b.Save($file) }
# Picture of a page on the backdrop: top left corner and size of the page in the 1920x1080 frame
function PageCard($page,$file,$x,$y,$w,$h){ $b,$g=New-Pic 1920 1080 $bg; $im=[Drawing.Image]::FromFile($page); $g.FillRectangle((New-Object Drawing.SolidBrush ([Drawing.Color]::FromArgb(60,0,0,0))),$x+8,$y+8,$w,$h); $g.DrawImage($im,$x,$y,$w,$h); $im.Dispose(); $b.Save($file) }
# Same, as large as possible above the caption
function FitCard($page,$file){ $im=[Drawing.Image]::FromFile($page); $f=[Math]::Min(1700/$im.Width,890/$im.Height); $w=[int]($im.Width*$f); $h=[int]($im.Height*$f); $im.Dispose(); PageCard $page $file ([int]((1920-$w)/2)) ([int]((960-$h)/2)) $w $h }
$i=0; foreach($l in $log){ $k=($l -split '\|',3); $t=if($k[1] -eq 'cap'){$k[2]}elseif($k[1] -eq 'still'){($k[2] -split '\|',3)[2]}else{$null}; if($t){ Caption $t "$take\cap$i.png" }; $i++ }
$b,$g=New-Pic 120 120 $null; $g.DrawEllipse((New-Object Drawing.Pen ([Drawing.Color]::FromArgb(230,255,140,0)),7),12,12,96,96); $b.Save("$take\ring.png")
$src=[Drawing.Image]::FromFile("$V\icon.png"); $z=$src.Width*0.095; $sq,$sg=New-Pic 200 200 $null; $sg.DrawImage($src,(New-Object Drawing.RectangleF 0,0,200,200),(New-Object Drawing.RectangleF $z,$z,($src.Width-2*$z),($src.Width-2*$z)),'Pixel')
$ico,$ig=New-Pic 200 200 $null; $ig.FillPath((New-Object Drawing.TextureBrush $sq),(RoundRect 0 0 199 199 70))
$b,$g=New-Pic 1920 1080 $blue; $g.DrawImage($ico,860,250,200,200); Line $g $Head 60 480 90; Line $g $Title 84 580 130 'Segoe UI Semibold'; $b.Save("$take\title.png")
$b,$g=New-Pic 1920 1080 $blue; $g.DrawImage($ico,860,280,200,200); Line $g 'Download und Handbuch' 56 520 90; Line $g 'github.com/luni64/AutoNum' 46 605 80 'Segoe UI Semibold'; Line $g $Credit 30 980 50; $b.Save("$take\end.png")
