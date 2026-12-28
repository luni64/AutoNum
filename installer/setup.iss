; AutoNum Inno Setup Script

; Application metadata
#define MyAppName      "AutoNum"
#define MyAppPublisher "luni64"
#define MyAppURL       "https://github.com/luni64/AutoNum"
#define MyAppExeName   "AutoNumber.exe"

; Source paths (relative to this script — one level up from installer folder).
; The win-x64 publish output contains only win-x64 natives (the csproj pins
; RuntimeIdentifier). Build it with:
;   dotnet publish AutoNum\AutoNumber.csproj -c Release
#define SourceDir  "..\AutoNum\bin\Release\net8.0-windows\win-x64\publish"
#define IconFile   "..\AutoNum\autonumber_taskbar.ico"
#define InstallerDir "."

; Version — update manually before each release
#define MyAppVersion "2.6.0-beta1"

; Generate WHATS_NEW.txt from template with version substituted at compile time
#define WhatsNewTemplate SourcePath + "\WHATS_NEW.template"
#define WhatsNewOutput   SourcePath + "\WHATS_NEW.txt"
#expr Exec("powershell", "-NoProfile -Command ""(Get-Content '" + WhatsNewTemplate + "' -Raw) -replace '\$\{VERSION\}', '" + MyAppVersion + "' | Set-Content -NoNewline '" + WhatsNewOutput + "'""", SourcePath, 1, SW_HIDE)

; CodeDependencies helper (provides Dependency_AddDotNet80Desktop)
; Download from: https://github.com/DomGries/InnoDependencyInstaller
#include "CodeDependencies.iss"

[Setup]
; Installer code signing using an Inno Setup Sign Tool profile named "certum"
; (configure it in the Inno Setup IDE: Tools -> Configure Sign Tools).
; For command-line builds pass the same command via /S, e.g.:
;   ISCC.exe "/Scertum=signtool.exe sign /sha1 <thumbprint> ... $f" setup.iss
SignTool=certum $f
SignedUninstaller=yes

AppId={{6F3A2B1C-9D4E-4F7A-B1C2-3D4E5F6A7B8C}
AppName={#MyAppName}
AppVersion={#MyAppVersion}
AppPublisher={#MyAppPublisher}
AppPublisherURL={#MyAppURL}
AppSupportURL={#MyAppURL}
AppUpdatesURL={#MyAppURL}
DefaultDirName={autopf}\{#MyAppName}
DefaultGroupName={#MyAppName}
AllowNoIcons=yes

; Show "What's New" page after installation completes
InfoAfterFile={#InstallerDir}\WHATS_NEW.txt

OutputDir=bin
OutputBaseFilename=AutoNum-{#MyAppVersion}-Setup
SetupIconFile={#IconFile}
Compression=lzma
SolidCompression=yes
WizardStyle=modern
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
PrivilegesRequired=admin
; Tell Explorer to refresh its "Open with" lists after (un)installing
ChangesAssociations=yes
; [UninstallDelete] removes the current user's "Send to" entry on purpose
UsedUserAreasWarning=no
UninstallDisplayIcon={app}\{#MyAppExeName}
DisableProgramGroupPage=yes
; Required so the dependency installer can elevate if needed
PrivilegesRequiredOverridesAllowed=dialog

[Languages]
Name: "english"; MessagesFile: "compiler:Default.isl"
Name: "german";  MessagesFile: "compiler:Languages\German.isl"

[Tasks]
Name: "desktopicon"; Description: "{cm:CreateDesktopIcon}"; GroupDescription: "{cm:AdditionalIcons}"; Flags: unchecked

[InstallDelete]
; Files of versions up to 2.5.1 (Emgu.CV and what it brought along) that an update would leave behind
Type: files; Name: "{app}\Emgu.CV*.dll"
Type: files; Name: "{app}\cvextern.dll"
Type: files; Name: "{app}\opencv_videoio_ffmpeg4100_64.dll"
Type: files; Name: "{app}\libusb-1.0.dll"
Type: files; Name: "{app}\concrt140.dll"
Type: files; Name: "{app}\msvcp140*.dll"
Type: files; Name: "{app}\vcruntime140*.dll"
Type: files; Name: "{app}\System.IO.Pipelines.dll"
Type: files; Name: "{app}\System.Text.Encodings.Web.dll"
Type: files; Name: "{app}\System.Text.Json.dll"

[Files]
; Main executable
Source: "{#SourceDir}\{#MyAppExeName}";  DestDir: "{app}"; Flags: ignoreversion

; All DLLs (including subdirectories such as runtimes\, de\)
Source: "{#SourceDir}\*.dll";            DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs

; Runtime configuration files
Source: "{#SourceDir}\*.json";           DestDir: "{app}"; Flags: ignoreversion

; Face detection model required for face detection
Source: "{#SourceDir}\Classifiers\*";   DestDir: "{app}\Classifiers"; Flags: ignoreversion recursesubdirs createallsubdirs

; License documentation
Source: "{#SourceDir}\licenses\*";      DestDir: "{app}\licenses"; Flags: ignoreversion recursesubdirs createallsubdirs

[Icons]
Name: "{group}\{#MyAppName}";                            Filename: "{app}\{#MyAppExeName}"
Name: "{group}\{cm:UninstallProgram,{#MyAppName}}";      Filename: "{uninstallexe}"
Name: "{autodesktop}\{#MyAppName}";                      Filename: "{app}\{#MyAppExeName}"; Tasks: desktopicon

[Registry]
; Offer AutoNumber under "Open with" for the supported formats. This only adds it to the list,
; the default programs stay as they are.
Root: HKA; Subkey: "Software\Classes\AutoNumber.File"; ValueType: string; ValueName: ""; ValueData: "AutoNumber"; Flags: uninsdeletekey
Root: HKA; Subkey: "Software\Classes\AutoNumber.File\DefaultIcon"; ValueType: string; ValueName: ""; ValueData: "{app}\{#MyAppExeName},0"
Root: HKA; Subkey: "Software\Classes\AutoNumber.File\shell\open\command"; ValueType: string; ValueName: ""; ValueData: """{app}\{#MyAppExeName}"" ""%1"""
Root: HKA; Subkey: "Software\Classes\.jpg\OpenWithProgids"; ValueType: string; ValueName: "AutoNumber.File"; ValueData: ""; Flags: uninsdeletevalue
Root: HKA; Subkey: "Software\Classes\.jpeg\OpenWithProgids"; ValueType: string; ValueName: "AutoNumber.File"; ValueData: ""; Flags: uninsdeletevalue
Root: HKA; Subkey: "Software\Classes\.png\OpenWithProgids"; ValueType: string; ValueName: "AutoNumber.File"; ValueData: ""; Flags: uninsdeletevalue
Root: HKA; Subkey: "Software\Classes\.tif\OpenWithProgids"; ValueType: string; ValueName: "AutoNumber.File"; ValueData: ""; Flags: uninsdeletevalue
Root: HKA; Subkey: "Software\Classes\.tiff\OpenWithProgids"; ValueType: string; ValueName: "AutoNumber.File"; ValueData: ""; Flags: uninsdeletevalue
Root: HKA; Subkey: "Software\Classes\.bmp\OpenWithProgids"; ValueType: string; ValueName: "AutoNumber.File"; ValueData: ""; Flags: uninsdeletevalue
Root: HKA; Subkey: "Software\Classes\.gif\OpenWithProgids"; ValueType: string; ValueName: "AutoNumber.File"; ValueData: ""; Flags: uninsdeletevalue
Root: HKA; Subkey: "Software\Classes\.pdf\OpenWithProgids"; ValueType: string; ValueName: "AutoNumber.File"; ValueData: ""; Flags: uninsdeletevalue

[UninstallDelete]
; "Send to" entry, created by the program itself if switched on in its settings
Type: files; Name: "{usersendto}\AutoNumber.lnk"

[Run]
Filename: "{app}\{#MyAppExeName}"; Description: "{cm:LaunchProgram,{#StringChange(MyAppName, '&', '&&')}}"; Flags: nowait postinstall skipifsilent

[Code]
function InitializeSetup: Boolean;
begin
  // Ensure .NET 8 Desktop Runtime (x64) is present; downloads it if missing.
  Dependency_AddDotNet80Desktop;
  Result := True;
end;
