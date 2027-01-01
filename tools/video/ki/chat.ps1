# Drives the Claude Desktop window for the chat video and records it. One action per call, so the
# next line can be chosen after looking at the answer. Moves mouse and keyboard: hands off meanwhile.
#   chat.ps1 size                      window so that its visible part is 820x866 at 366,64
#   chat.ps1 rec  -Take <dir>          records the window until 'chat.ps1 stop' (run in the background) and
#                                      copies every new state of the pictures in -Watch to <dir>\pics
#   chat.ps1 say <textfile> <name> -Take <dir> [-At x,y] [-Attach <file>] [-Max 300]
#                                      types the text into the reply box (or at x,y), after attaching the
#                                      file with the + button; sends it, waits until the answer stands
#                                      still, saves a picture
#   chat.ps1 big | grab | show         pictures the assistant shows, see below
#   chat.ps1 scroll <name> -Take <dir> wheels down to the end of the answer
#   chat.ps1 stop -Take <dir>          ends the recording
#   chat.ps1 shot <file> | click <x> <y> | key <keys> | max
# Times of all steps go to <dir>\log.txt; cut.py makes the video from them. The raw recording contains
# the file dialog with private folder names; cut.py leaves it out.
param([Parameter(Position = 0)][string]$Action, [Parameter(ValueFromRemainingArguments = $true)]$Rest,
    [string]$Take, [string]$At, [string]$Attach, [string]$Plus = '89,801,135,615', [string]$Watch = 'C:\AutoNumber-Demo', [int]$Max = 300)
$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.Drawing, System.Windows.Forms
Add-Type @"
using System; using System.Runtime.InteropServices;
public class CW {
  [DllImport("user32.dll")] public static extern bool GetWindowRect(IntPtr h, out RECT r);
  [DllImport("user32.dll")] public static extern bool SetForegroundWindow(IntPtr h);
  [DllImport("user32.dll")] public static extern IntPtr GetForegroundWindow();
  [DllImport("user32.dll")] public static extern bool IsIconic(IntPtr h);
  [DllImport("user32.dll")] public static extern bool ShowWindow(IntPtr h, int c);
  [DllImport("user32.dll")] public static extern bool MoveWindow(IntPtr h, int x, int y, int w, int ht, bool repaint);
  [DllImport("user32.dll")] public static extern bool SetCursorPos(int x, int y);
  [DllImport("user32.dll")] public static extern void mouse_event(uint f, uint x, uint y, int d, UIntPtr e);
  [DllImport("user32.dll")] public static extern void keybd_event(byte k, byte s, uint f, UIntPtr e);
  [DllImport("user32.dll")] public static extern bool SetProcessDPIAware();
  [DllImport("user32.dll")] public static extern bool GetCursorPos(out PT p);
  [DllImport("user32.dll")] public static extern bool IsWindow(IntPtr h);
  [DllImport("user32.dll")] public static extern int GetClassName(IntPtr h, System.Text.StringBuilder s, int n);
  [DllImport("user32.dll")] static extern uint SendInput(uint n, INPUT[] i, int size);
  public struct PT { public int X, Y; }
  [StructLayout(LayoutKind.Sequential)] struct KI { public ushort vk, scan; public uint flags, time; public IntPtr extra; public uint pad1, pad2; }
  [StructLayout(LayoutKind.Sequential)] struct INPUT { public uint type; public KI ki; }
  public static void Char(char c) {   // one character as a key press, whatever the keyboard layout
    var i = new INPUT[2]; i[0].type = 1; i[0].ki.scan = c; i[0].ki.flags = 4; i[1].type = 1; i[1].ki.scan = c; i[1].ki.flags = 6;
    SendInput(2, i, Marshal.SizeOf(typeof(INPUT)));
  }
  public struct RECT { public int L, T, R, B; }
}
"@
[CW]::SetProcessDPIAware() | Out-Null
$X0 = 366; $Y0 = 64; $W0 = 820; $H0 = 866   # recorded area; the window has 8 more pixels left, right and below (invisible border)

function Log($event, $name) {
    if (-not $Take) { return }
    $t = [DateTimeOffset]::UtcNow.ToUnixTimeMilliseconds() / 1000.0
    Add-Content "$Take\log.txt" ("{0}`t{1}`t{2}" -f $t.ToString([Globalization.CultureInfo]::InvariantCulture), $event, $name) -Encoding UTF8
}

if ($Action -eq 'stop') { Set-Content "$Take\stop" 'stop'; 'stop requested'; return }
if ($Action -eq 'rec') {
    $ff = (Get-Command ffmpeg -ErrorAction SilentlyContinue).Source
    if (-not $ff) { $ff = (Get-ChildItem "$env:LOCALAPPDATA\Microsoft\WinGet\Packages\Gyan.FFmpeg*" -Recurse -Filter ffmpeg.exe | Select-Object -First 1).FullName }
    if (-not $ff) { throw 'ffmpeg not found (winget install Gyan.FFmpeg.Essentials)' }
    New-Item -ItemType Directory $Take -Force | Out-Null; Remove-Item "$Take\stop", "$Take\prog.txt" -ErrorAction SilentlyContinue
    $si = New-Object Diagnostics.ProcessStartInfo $ff, "-y -loglevel error -progress `"$Take\prog.txt`" -f gdigrab -framerate 20 -offset_x $X0 -offset_y $Y0 -video_size ${W0}x$H0 -i desktop -c:v libx264 -preset ultrafast -crf 14 -pix_fmt yuv444p `"$Take\raw.mkv`""
    $si.UseShellExecute = $false; $si.RedirectStandardInput = $true; $si.CreateNoWindow = $true
    $rec = [Diagnostics.Process]::Start($si)
    try {
        for ($i = 0; -not ((Test-Path "$Take\prog.txt") -and (Get-Content "$Take\prog.txt" -Raw) -match 'frame=[1-9]'); $i++) { if ($i -gt 500) { throw 'ffmpeg does not record' }; Start-Sleep -Milliseconds 20 }
        $m = [regex]::Matches((Get-Content "$Take\prog.txt" -Raw), 'out_time_us=(\d+)')
        Log 'rec' $(if ($m.Count) { $m[$m.Count - 1].Groups[1].Value } else { '0' })   # name = microseconds already recorded at this moment
        $seen = @{}; $n = 0; New-Item -ItemType Directory "$Take\pics" -Force | Out-Null
        while (-not (Test-Path "$Take\stop") -and -not $rec.HasExited) {
            foreach ($f in Get-ChildItem $Watch -Filter *.jpg) {   # a copy of every state of the pictures, for the picture section
                if ($seen[$f.Name] -eq $f.LastWriteTimeUtc) { continue }
                $copy = '{0:000}-{1}' -f $n, $f.Name
                try { Copy-Item $f.FullName "$Take\pics\$copy" -ErrorAction Stop } catch { continue }   # still being written: next round
                $seen[$f.Name] = $f.LastWriteTimeUtc; $n++; Log 'pic' $copy
            }
            Start-Sleep -Milliseconds 300
        }
        Log 'recstop' ''
    }
    finally { if (-not $rec.HasExited) { $rec.StandardInput.Write('q'); if (-not $rec.WaitForExit(10000)) { $rec.Kill() } } }
    'recording ended'; return
}

$p = Get-Process claude | Where-Object { $_.Path -like '*WindowsApps*' -and $_.MainWindowHandle -ne 0 } | Select-Object -First 1
if (-not $p) { throw 'Claude Desktop window not found' }
$h = $p.MainWindowHandle
if ([CW]::IsIconic($h)) { [CW]::ShowWindow($h, 9) | Out-Null; Start-Sleep 1 }
function Rect { $q = New-Object CW+RECT; [CW]::GetWindowRect($h, [ref]$q) | Out-Null; $q }
$r = Rect; $w = $r.R - $r.L; $ht = $r.B - $r.T
function Front {
    if ([CW]::GetForegroundWindow() -eq $h) { return }
    foreach ($try in 1..3) {
        [CW]::keybd_event(0x12, 0, 0, [UIntPtr]::Zero); [CW]::keybd_event(0x12, 0, 2, [UIntPtr]::Zero)   # an Alt tap lifts the foreground lock
        [CW]::SetForegroundWindow($h) | Out-Null; Start-Sleep -Milliseconds 400
        if ([CW]::GetForegroundWindow() -eq $h) { return }
    }
    throw 'Claude Desktop is not in the foreground'
}
function Bitmap($x, $y, $bw, $bh) {
    $bmp = New-Object System.Drawing.Bitmap $bw, $bh
    $g = [System.Drawing.Graphics]::FromImage($bmp); $g.CopyFromScreen($r.L + $x, $r.T + $y, 0, 0, $bmp.Size); $g.Dispose(); $bmp
}
function Hash {   # the chat without the reply box, whose caret blinks
    $bmp = Bitmap 20 100 ($w - 60) ($ht - 230)
    $ms = New-Object System.IO.MemoryStream; $bmp.Save($ms, [System.Drawing.Imaging.ImageFormat]::Png); $bmp.Dispose()
    [BitConverter]::ToString([System.Security.Cryptography.MD5]::HashData($ms.ToArray()))
}
function Shot($file) { Front; $bmp = Bitmap 0 0 $w $ht; $bmp.Save($file); $bmp.Dispose() }
function Glide($x, $y) {   # moves the pointer so that the eye can follow it
    $c = New-Object CW+PT; [CW]::GetCursorPos([ref]$c) | Out-Null; $tx = $r.L + $x; $ty = $r.T + $y
    $n = [Math]::Max(8, [Math]::Min(40, [int]([Math]::Sqrt(($tx - $c.X) * ($tx - $c.X) + ($ty - $c.Y) * ($ty - $c.Y)) / 14)))
    foreach ($i in 1..$n) { $f = $i / $n; $f = $f * $f * (3 - 2 * $f); [CW]::SetCursorPos([int]($c.X + ($tx - $c.X) * $f), [int]($c.Y + ($ty - $c.Y) * $f)) | Out-Null; Start-Sleep -Milliseconds 16 }
}
function TypeText($text) {
    $rnd = New-Object Random 7
    foreach ($ch in $text.ToCharArray()) {
        if ([CW]::GetForegroundWindow() -ne $h) { throw 'Claude Desktop lost the foreground while typing' }
        [CW]::Char($ch); Start-Sleep -Milliseconds $(if ($ch -eq ' ') { $rnd.Next(50, 110) } else { $rnd.Next(25, 70) })
    }
}
function Click($x, $y) {
    Front; Glide $x $y; Start-Sleep -Milliseconds 250
    [CW]::mouse_event(2, 0, 0, 0, [UIntPtr]::Zero); [CW]::mouse_event(4, 0, 0, 0, [UIntPtr]::Zero)
}
function Attach($file, $px, $py, $ix, $iy, $name) {   # + button, "Upload", then the path in the file dialog
    Click $px $py; Start-Sleep -Milliseconds 900; Click $ix $iy; Log 'dialog' $name
    $d = [IntPtr]::Zero
    foreach ($i in 1..50) { Start-Sleep -Milliseconds 200; $f = [CW]::GetForegroundWindow(); $c = New-Object Text.StringBuilder 64; [CW]::GetClassName($f, $c, 64) | Out-Null; if ($f -ne $h -and $c.ToString() -eq '#32770') { $d = $f; break } }
    if ($d -eq [IntPtr]::Zero) { throw 'the file dialog did not open' }
    Start-Sleep -Milliseconds 800
    if ([CW]::GetForegroundWindow() -ne $d) { throw 'the file dialog lost the foreground' }
    [System.Windows.Forms.SendKeys]::SendWait(([regex]::Replace((Resolve-Path $file).Path, '[+^%~(){}\[\]]', '{$0}')) + '{ENTER}')
    foreach ($i in 1..100) { Start-Sleep -Milliseconds 200; if (-not [CW]::IsWindow($d)) { break } }   # the path is still being typed when SendWait returns
    Front; Start-Sleep -Milliseconds 400; Log 'attached' $name
}
function WaitStill($max) {   # until nothing has changed for three looks, 4 s apart
    $sw = [Diagnostics.Stopwatch]::StartNew(); $last = ''; $same = 0
    while ($sw.Elapsed.TotalSeconds -lt $max) {
        Front; $x = Hash
        if ($x -eq $last) { $same++ } else { $same = 0; $last = $x }
        if ($same -ge 3) { return $true }
        Start-Sleep 4
    }
    $false
}

switch ($Action) {
    'size' { Log 'back' ''; [CW]::ShowWindow($h, 9) | Out-Null; Start-Sleep -Milliseconds 500; [CW]::MoveWindow($h, $X0 - 8, $Y0, $W0 + 16, $H0 + 8, $true) | Out-Null; Start-Sleep 1; $q = Rect; "window $($q.L),$($q.T) $($q.R - $q.L)x$($q.B - $q.T)" }
    'max' { [CW]::ShowWindow($h, 3) | Out-Null; 'maximized' }
    'shot' { Shot $Rest[0]; "saved $($Rest[0]) ${w}x$ht" }
    'click' { Click ([int]$Rest[0]) ([int]$Rest[1]); 'clicked' }
    'attach' { Attach $Rest[0] ([int]$Rest[1]) ([int]$Rest[2]) ([int]$Rest[3]) ([int]$Rest[4]) 'test'; Start-Sleep 2; 'attached' }
    'key' { Front; [System.Windows.Forms.SendKeys]::SendWait($Rest[0]); 'sent' }
    'say' {   # with -Attach the file is attached first, then the line is typed
        $name = $Rest[1]; Front; Log 'paste' $name
        if ($Attach) {
            $q = $Plus -split ','; Attach $Attach ([int]$q[0]) ([int]$q[1]) ([int]$q[2]) ([int]$q[3]) $name; Start-Sleep -Milliseconds 1500
            Click 560 ($ht - 128)   # the text line has moved up: the attachment sits above it, the + below
        }
        elseif ($At) { $xy = $At -split ','; Click ([int]$xy[0]) ([int]$xy[1]) } else { Click ([int]($w / 2)) ($ht - 73) }
        Start-Sleep -Milliseconds 600
        TypeText ((Get-Content $Rest[0] -Raw -Encoding UTF8).Trim()); Start-Sleep -Milliseconds 900
        Front; Log 'enter' $name; [System.Windows.Forms.SendKeys]::SendWait('{ENTER}'); Start-Sleep -Milliseconds 300
        Glide ([int]($w / 2)) ([int]($ht / 2))   # over the chat, for the wheel
        Start-Sleep 6
        $still = WaitStill $Max; Log 'stable' $name
        if ($Take) { Shot "$Take\$name-1.png" }
        "answer still=$still"
    }
    # Pictures the assistant shows are small in this window. They are fetched from the maximized
    # window (this part is cut out) and then shown in the picture section of the video:
    #   big <file> -> look for the thumbnail -> grab <x> <y> <file> (once per picture) -> size
    #   -> crop the picture out of the grabbed screenshot -> show <picture> <seconds>
    'big' { Log 'away' ''; [CW]::ShowWindow($h, 3) | Out-Null; Start-Sleep -Milliseconds 1500; $r = Rect; $w = $r.R - $r.L; $ht = $r.B - $r.T; Shot $Rest[0]; "saved $($Rest[0]) ${w}x$ht" }
    'grab' {
        Click ([int]$Rest[0]) ([int]$Rest[1]); Start-Sleep -Milliseconds 1800; [CW]::SetCursorPos($r.L + 40, $r.T + $ht - 200) | Out-Null; Start-Sleep -Milliseconds 300
        Shot $Rest[2]; [System.Windows.Forms.SendKeys]::SendWait('{ESC}'); Start-Sleep -Milliseconds 600; "saved $($Rest[2])"
    }
    'show' { Front; Glide ([int]($w / 2)) ([int]($ht / 2)); Log 'show' $Rest[0]; Start-Sleep -Milliseconds ([int]([double]$Rest[1] * 1000)); Log 'showend' $Rest[0]; 'shown' }
    'scroll' {   # scroll <name>: wheels down to the end of the answer and holds there
        $name = $Rest[0]; $n = 1; $before = Hash
        [CW]::SetCursorPos($r.L + [int]($w / 2), $r.T + [int]($ht / 2)) | Out-Null; Start-Sleep -Milliseconds 300
        Log 'scroll' $name
        foreach ($i in 1..80) {
            Front; [CW]::mouse_event(0x0800, 0, 0, -120, [UIntPtr]::Zero); Start-Sleep -Milliseconds 450
            $now = Hash; if ($now -eq $before) { break }; $before = $now
            if ($Take -and $i % 5 -eq 0) { $n++; Shot "$Take\$name-$n.png" }
        }
        Start-Sleep -Milliseconds 2500; Log 'done' $name
        if ($Take) { $n++; Shot "$Take\$name-$n.png" }
        "scrolled pictures=$n"
    }
    default { throw "unknown action '$Action'" }
}
