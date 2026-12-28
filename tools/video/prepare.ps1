# Builds the copy of AutoNumber that the clips use: settings and "Senden an" go to out\ instead of
# the user profile, so that recording never touches the real settings.
$ErrorActionPreference='Stop'; $V=$PSScriptRoot; $root="$V\..\.."; $src="$V\out\src"
robocopy "$root\AutoNum" "$src\AutoNum" /MIR /XD bin obj /NFL /NDL /NJH /NJS | Out-Null
robocopy "$root\licenses" "$src\licenses" /MIR /NFL /NDL /NJH /NJS | Out-Null
Copy-Item "$root\LICENSE.txt","$root\THIRD_PARTY_LICENCES.md" $src
function Redirect($file,$folder,$var){
 $p="$src\AutoNum\$file"; $t=[IO.File]::ReadAllText($p); $old="Environment.GetFolderPath(Environment.SpecialFolder.$folder)"
 if(-not $t.Contains($old)){ throw "$file no longer contains $old - adapt prepare.ps1" }
 [IO.File]::WriteAllText($p,$t.Replace($old,"(Environment.GetEnvironmentVariable(`"$var`") ?? $old)"),(New-Object Text.UTF8Encoding $true)) }
Redirect 'Model\AppSettings.cs' 'ApplicationData' 'AN_APPDATA'
Redirect 'Infrastructure\SendToShortcut.cs' 'SendTo' 'AN_SENDTO'
# Without the suffix of a test version in the window title
$ver=([regex]'<Version>(\d+\.\d+\.\d+)').Match([IO.File]::ReadAllText("$root\AutoNum\AutoNumber.csproj")).Groups[1].Value
dotnet publish "$src\AutoNum\AutoNumber.csproj" -c Release -o "$V\out\app" "-p:Version=$ver" -p:IncludeSourceRevisionInInformationalVersion=false -v q -nologo
if($LASTEXITCODE){ throw 'build failed' }; "ready: out\app, version $ver"
