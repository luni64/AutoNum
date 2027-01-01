# Builds the extension (AutoNumber-MCP-<version>.mcpb): the server plus manifest.json in one file
# the user installs by double-click. A .mcpb is a zip file with manifest.json at its root, so no
# extra tool is needed; 'npx @anthropic-ai/mcpb validate artifacts\mcpb' checks the manifest if Node.js is there.
#   pwsh AutoNumberCli\build-mcpb.ps1
$ErrorActionPreference = 'Stop'
$repo = Split-Path $PSScriptRoot -Parent
$stage = Join-Path $repo 'artifacts\mcpb'
$version = (Get-Content (Join-Path $PSScriptRoot 'mcpb\manifest.json') -Raw | ConvertFrom-Json).version
if ((Get-Content (Join-Path $PSScriptRoot 'AutoNumberCli.csproj') -Raw) -notmatch "<Version>$([regex]::Escape($version))</Version>") { throw "manifest.json says $version, AutoNumberCli.csproj does not" }
$bundle = Join-Path $repo "artifacts\AutoNumber-MCP-$version.mcpb"

if (Test-Path $stage) { Remove-Item $stage -Recurse -Force }
dotnet publish (Join-Path $PSScriptRoot 'AutoNumberCli.csproj') -c Release -o (Join-Path $stage 'server') --nologo -v q
if ($LASTEXITCODE -ne 0) { throw 'publish failed' }
Get-ChildItem (Join-Path $stage 'server') -Filter *.pdb -Recurse | Remove-Item -Force
Copy-Item (Join-Path $PSScriptRoot 'mcpb\manifest.json') $stage

if (Test-Path $bundle) { Remove-Item $bundle -Force }
Get-Content (Join-Path $stage 'manifest.json') -Raw | ConvertFrom-Json | Out-Null   # fails on broken JSON
Add-Type -AssemblyName System.IO.Compression.FileSystem
[System.IO.Compression.ZipFile]::CreateFromDirectory($stage, $bundle, [System.IO.Compression.CompressionLevel]::Optimal, $false)
Get-Item $bundle | Select-Object Name, @{ n = 'MB'; e = { [math]::Round($_.Length / 1MB, 1) } }
