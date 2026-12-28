# Plain background with files/folders of F:\ that can be dragged into AutoNumber
param([string]$icons)
Add-Type -AssemblyName System.Windows.Forms,System.Drawing
Add-Type 'using System;using System.Runtime.InteropServices;public class I{[DllImport("user32.dll",CharSet=CharSet.Unicode)]public static extern uint PrivateExtractIcons(string f,int i,int w,int h,IntPtr[] p,uint[] id,uint n,uint fl);}'
# WM_MOUSEACTIVATE: never come to the front
Add-Type -ReferencedAssemblies System.Windows.Forms 'using System;using System.Windows.Forms;public class BF:Form{protected override void WndProc(ref Message m){if(m.Msg==0x21){m.Result=(IntPtr)3;return;}base.WndProc(ref m);}}'
$f=New-Object BF; $f.FormBorderStyle='None'; $f.Text='VideoBackdrop'; $f.StartPosition='Manual'; $f.Bounds=[Windows.Forms.Screen]::PrimaryScreen.Bounds; $f.BackColor=[Drawing.Color]::FromArgb(222,230,238); $f.ShowInTaskbar=$false
$entries=@($icons -split ',' | Where-Object { $_ }); $n=0
# Files that do not exist yet appear as soon as they are saved
$shown=@{}
function Show-New { foreach($e in $entries){ if($shown[$e]){ continue } # name@x@y: centre of the icon, relative to the recorded part
 $name,$x,$y=$e -split '@'; $x=320+[int]$x; $y=100+[int]$y; $path="F:\$name"; if(-not (Test-Path $path)){ continue }
 $pic=New-Object Windows.Forms.PictureBox; $pic.Tag=$path; $pic.Bounds=New-Object Drawing.Rectangle ($x-60),($y-50),120,100; $pic.SizeMode='CenterImage'
 if($name -match '\.jpg$'){ try { $im=[Drawing.Image]::FromStream((New-Object IO.MemoryStream (,[IO.File]::ReadAllBytes($path)))) } catch { continue }; $w=100; $h=[int](100*$im.Height/$im.Width); $t=New-Object Drawing.Bitmap $w,$h; $g=[Drawing.Graphics]::FromImage($t); $g.InterpolationMode='HighQualityBicubic'; $g.DrawImage($im,0,0,$w,$h); $g.Dispose(); $im.Dispose(); $pic.Image=$t }
 else { $p=New-Object 'IntPtr[]' 1; [void][I]::PrivateExtractIcons("$env:SystemRoot\System32\imageres.dll",3,96,96,$p,(New-Object 'uint32[]' 1),1,0); $pic.Image=[Drawing.Icon]::FromHandle($p[0]).ToBitmap() }
 $l=New-Object Windows.Forms.Label; $l.Text=[IO.Path]::GetFileName($name); $l.Font=New-Object Drawing.Font 'Segoe UI',11; $l.TextAlign='MiddleCenter'; $l.Bounds=New-Object Drawing.Rectangle ($x-105),($y+50),210,28
 $pic.Add_MouseDown({ param($s,$a) $d=New-Object Windows.Forms.DataObject; $c=New-Object Collections.Specialized.StringCollection; [void]$c.Add($s.Tag); $d.SetFileDropList($c); [void]$s.DoDragDrop($d,'Copy') })
 $f.Controls.AddRange(@($pic,$l)); $shown[$e]=$true } }
Show-New; $timer=New-Object Windows.Forms.Timer; $timer.Interval=300; $timer.Add_Tick({ Show-New }); $timer.Start()
[Windows.Forms.Application]::Run($f)
