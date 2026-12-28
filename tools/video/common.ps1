Add-Type -AssemblyName System.Drawing,System.Windows.Forms
Add-Type @"
using System;using System.Text;using System.Threading;using System.Runtime.InteropServices;
public static class W{
 public delegate bool P(IntPtr h,IntPtr l);
 [DllImport("user32.dll")] static extern bool EnumWindows(P p,IntPtr l);
 [DllImport("user32.dll",CharSet=CharSet.Unicode)] static extern int GetWindowText(IntPtr h,StringBuilder s,int n);
 [DllImport("user32.dll")] static extern bool IsWindowVisible(IntPtr h);
 [DllImport("user32.dll")] public static extern bool SetForegroundWindow(IntPtr h);
 [DllImport("user32.dll")] public static extern bool SetWindowPos(IntPtr h,IntPtr a,int x,int y,int w,int he,uint f);
 [DllImport("user32.dll")] static extern bool PostMessage(IntPtr h,uint m,IntPtr w,IntPtr l);
 [DllImport("user32.dll")] static extern bool SetCursorPos(int x,int y);
 [DllImport("user32.dll")] static extern bool GetCursorPos(out PT p);
 [DllImport("user32.dll")] static extern void mouse_event(uint f,int x,int y,uint d,IntPtr e);
 [DllImport("user32.dll")] static extern bool GetLastInputInfo(ref LI l);
 public struct PT{public int X,Y;} public struct LI{public uint S,T;}
 public static double Idle(){var l=new LI();l.S=8;GetLastInputInfo(ref l);return unchecked((uint)Environment.TickCount-l.T)/1000.0;}
 [DllImport("user32.dll")] static extern uint GetWindowThreadProcessId(IntPtr h,out uint pid);
 public static IntPtr Find(string part,int[] pids){IntPtr r=IntPtr.Zero;EnumWindows((h,l)=>{if(!IsWindowVisible(h))return true;uint q;GetWindowThreadProcessId(h,out q);if(Array.IndexOf(pids,(int)q)<0)return true;var s=new StringBuilder(300);GetWindowText(h,s,300);if(s.ToString().Contains(part)){r=h;return false;}return true;},IntPtr.Zero);return r;}
 public static void Close(IntPtr h){PostMessage(h,0x10,IntPtr.Zero,IntPtr.Zero);}
 public static void Glide(int x,int y,int ms){PT a;GetCursorPos(out a);int n=Math.Max(1,ms/12);for(int i=1;i<=n;i++){double t=(double)i/n;t=t*t*(3-2*t);SetCursorPos((int)Math.Round(a.X+(x-a.X)*t),(int)Math.Round(a.Y+(y-a.Y)*t));mouse_event(1,0,0,0,IntPtr.Zero);Thread.Sleep(12);}}
 public static void Down(){mouse_event(2,0,0,0,IntPtr.Zero);} public static void Up(){mouse_event(4,0,0,0,IntPtr.Zero);}
 public static void Wheel(int n){mouse_event(0x800,0,0,unchecked((uint)(n*120)),IntPtr.Zero);}
 [DllImport("user32.dll")] static extern void keybd_event(byte k,byte s,uint f,IntPtr e);
 public static void Ctrl(bool d){keybd_event(0x11,0x1D,d?0u:2u,IntPtr.Zero);}
 public static void Click(){Down();Thread.Sleep(60);Up();} public static void RClick(){mouse_event(8,0,0,0,IntPtr.Zero);Thread.Sleep(60);mouse_event(16,0,0,0,IntPtr.Zero);}
}
"@
# Recorded part of the screen (100 % display scaling). All coordinates in the clips are relative to it.
$X0=320;$Y0=100
$sw=New-Object Diagnostics.Stopwatch; $log=New-Object Collections.ArrayList; $keys=New-Object -ComObject WScript.Shell
function Nap($s){ Start-Sleep -Milliseconds ([int]($s*1000)) }
function Ev($k,$a=''){ [void]$log.Add($sw.Elapsed.TotalSeconds.ToString('0.000',[Globalization.CultureInfo]::InvariantCulture)+'|'+$k+'|'+$a) }
function Cap($text){ Ev 'cap' $text }                    # caption until the next one
function Cut { Ev 'cut' }                                # leave out what follows ...
function On { Ev 'on' }                                  # ... until here
function Still($png,$sec,$text){ Ev 'still' "$png|$sec|$text" }   # picture from cards.ps1, between Cut and On
function Fast($speed){ Ev 'speed' $speed }               # 1 = normal
function Go($x,$y,$ms=600){ [W]::Glide($X0+$x,$Y0+$y,$ms); Nap 0.2 }
function Tap($x,$y,$ms=600){ Go $x $y $ms; Ev 'click' "$x,$y"; [W]::Click() }
function RTap($x,$y,$ms=600){ Go $x $y $ms; Ev 'click' "$x,$y"; [W]::RClick() }
function Tap2($x,$y,$ms=600){ Tap $x $y $ms; Start-Sleep -Milliseconds 90; [W]::Click() }
function Drag($x1,$y1,$x2,$y2){ Go $x1 $y1 500; Ev 'click' "$x1,$y1"; [W]::Down(); Nap 0.25; [W]::Glide($X0+$x2,$Y0+$y2,900); Nap 0.2; [W]::Up() }
function Keys($text,$ms=45){ foreach($c in $text.ToCharArray()){ $keys.SendKeys([string]$c); Start-Sleep -Milliseconds $ms } }
# Only windows of AutoNumber (or the given process), other programs can have the same titles
function WaitWin($t,$sec=20,$id){ for($i=0;$i -lt $sec*10;$i++){ $ids=[int[]]$(if($id){$id}else{@((Get-Process AutoNumber -ErrorAction SilentlyContinue).Id)}); $h=[W]::Find($t,$ids); if($h -ne [IntPtr]::Zero){return $h}; Start-Sleep -Milliseconds 100 }; throw "no window '$t'" }
function WaitFile($f,$sec=30){ for($i=0;$i -lt $sec*10;$i++){ if(Test-Path $f){ return }; Start-Sleep -Milliseconds 100 }; throw "no file '$f'" }
# $w=0 keeps the size
function Place($h,$x,$y,$w,$he){ [void][W]::SetWindowPos($h,[IntPtr]::Zero,$X0+$x,$Y0+$y,$w,$he,$(if($w){0x4}else{0x5})); [void][W]::SetForegroundWindow($h); Nap 0.8 }
# Starts AutoNumber (with a picture) in the given place. $fit: click "Zoom auf Bild einpassen"
function StartApp($x,$y,$w,$he,$photo){
 if($photo){ Start-Process $exe "`"$photo`"" } else { Start-Process $exe }
 $h=WaitWin 'AutoNumber V'; Nap 4; Place $h $x $y $w $he; if($photo){ Fit $x $y $he }; $h }
function Fit($x,$y,$he){ [W]::Glide($X0+$x+114,$Y0+$y+$he-38,100); [W]::Click(); [W]::Glide($X0+$x+500,$Y0+$y+$he-75,100); Nap 0.8 }
function Snap($f){ $b=New-Object Drawing.Bitmap 1280,720; $g=[Drawing.Graphics]::FromImage($b); $g.CopyFromScreen($X0,$Y0,0,0,$b.Size); $b.Save($f); $g.Dispose(); $b.Dispose() }
# The AI photo Fasching_1953.jpg in the window 20,5,1240x630: the fox is the 12th person, invented names
$Names='Anna Huber','Josef Berger','Maria Lang','Karl Wimmer','Max Huber','Rosa Berger','Elisabeth Moser','Theresia Lang','Magdalena Moser','Franz Huber','Georg Wimmer','Alois Berger'
function AddFox { [W]::Glide($X0+479,$Y0+260,200); [W]::RClick(); Nap 0.5 }
function EnterNames($from,$to,$ms=45){ foreach($n in $Names[$from..$to]){ Nap 0.15; Keys $n $ms; $keys.SendKeys('{ENTER}') } }
# Finishes a save dialog, which stays out of the picture because it shows the folders of this computer
function SaveAs($file){ Cut; $s=WaitWin 'Speichern unter'; Nap 0.8; $keys.SendKeys("F:\$file{ENTER}"); WaitFile "F:\$file"; Nap 1 }
function StopApp { Get-Process AutoNumber -ErrorAction SilentlyContinue | Where-Object Path -eq (Resolve-Path $exe).Path | Stop-Process -Force }
