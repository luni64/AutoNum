# Records one clip:  .\record.ps1 2-nummerierung     result: out\<clip>.mp4
#   .\record.ps1 2-nummerierung -Rebuild      only cuts the last recording again
# Moves mouse and keyboard, so hands off until it is done.
param([Parameter(Mandatory)]$Clip,[switch]$Rebuild,$App); $ErrorActionPreference='Stop'; $V=$PSScriptRoot; . "$V\common.ps1"; if(-not $App){ $App="$V\out\app" }; $exe="$App\AutoNumber.exe"
if(-not (Test-Path $exe)){ throw 'run prepare.ps1 first' }; if(-not $Rebuild -and (Get-Process AutoNumber -ErrorAction SilentlyContinue)){ throw 'AutoNumber is running' }; if(Test-Path F:\){ throw 'F: is in use' }
$ff=(Get-Command ffmpeg -ErrorAction SilentlyContinue).Source
if(-not $ff){ $ff=(Get-ChildItem "$env:LOCALAPPDATA\Microsoft\WinGet\Packages\Gyan.FFmpeg*" -Recurse -Filter ffmpeg.exe | Select-Object -First 1).FullName }
if(-not $ff){ throw 'ffmpeg not found (winget install Gyan.FFmpeg.Essentials)' }
$Settings='{ "SchemaVersion": 13, "DefaultNamesPlacement": 1, "DefaultLabelDiameterScale": 1.3, "DefaultNamesSideWidthScale": 0.45 }'
$Head='AutoNumber'
# defined by the clip: $Title, $Credit, $Icons (file or folder names on the backdrop), Setup, Play, optionally $Head (line above the title), $Settings, After
. "$V\clips\$Clip.ps1"
if($Rebuild){ $take=(Get-ChildItem "$V\out\$Clip" -Directory | Sort-Object LastWriteTime | Select-Object -Last 1).FullName; $log=[IO.File]::ReadAllLines("$take\log.txt") }
else {
$take="$V\out\$Clip\$(Get-Date -Format HHmmss)"; New-Item -ItemType Directory "$take\disk\Fotos","$take\ad\AutoNum","$take\st" | Out-Null
Copy-Item "$V\photos\*.jpg" "$take\disk\Fotos"
$Settings | Set-Content "$take\ad\AutoNum\settings.json"
$env:AN_APPDATA="$take\ad"; $env:AN_SENDTO="$take\st"
while([W]::Idle() -lt 5){ Nap 1 }
subst F: "$take\disk"; $rec=$null; $bk=$null
try {
 $bk=Start-Process powershell -ArgumentList '-NoProfile','-WindowStyle','Hidden','-ExecutionPolicy','Bypass','-File',"`"$V\backdrop.ps1`"","`"$($Icons -join ',')`"" -PassThru
 [void][W]::SetForegroundWindow((WaitWin 'VideoBackdrop' 20 $bk.Id)); . Setup
 $si=New-Object Diagnostics.ProcessStartInfo $ff,"-y -loglevel error -progress `"$take\prog.txt`" -f gdigrab -framerate 30 -offset_x $X0 -offset_y $Y0 -video_size 1280x720 -i desktop -c:v libx264 -preset ultrafast -crf 10 -pix_fmt yuv444p `"$take\raw.mkv`""
 $si.UseShellExecute=$false; $si.RedirectStandardInput=$true; $si.CreateNoWindow=$true; $rec=[Diagnostics.Process]::Start($si)
 for($i=0;-not ((Test-Path "$take\prog.txt") -and (Get-Content "$take\prog.txt" -Raw) -match 'frame=[1-9]');$i++){ if($i -gt 500){ throw 'ffmpeg does not record' }; Start-Sleep -Milliseconds 20 }
 $m=[regex]::Matches((Get-Content "$take\prog.txt" -Raw),'out_time_us=(\d+)'); $off=if($m.Count){[double]$m[$m.Count-1].Groups[1].Value/1e6}else{0}; $sw.Start()
 Ev 'offset' $off.ToString([Globalization.CultureInfo]::InvariantCulture); . Play; Ev 'end'; Nap 0.7
} finally {
 if($rec){ $rec.StandardInput.Write('q'); if(-not $rec.WaitForExit(8000)){ $rec.Kill() } }
 [W]::Up(); $log | Set-Content "$take\log.txt" -Encoding UTF8
 StopApp
 if($bk){ Stop-Process -Id $bk.Id -ErrorAction SilentlyContinue }; subst F: /D
}
}
. "$V\cards.ps1"; if(Get-Command After -ErrorAction SilentlyContinue){ . After }
python "$V\build.py" $take $ff "$V\out\$Clip.mp4"; $take
