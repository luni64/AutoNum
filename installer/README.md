# AutoNum Installer

## Prerequisites

| Tool | Notes |
|------|-------|
| [Inno Setup 7](https://jrsoftware.org/isinfo.php) | Must be installed to compile `setup.iss` |
| [InnoDependencyInstaller](https://github.com/DomGries/InnoDependencyInstaller) | `CodeDependencies.iss` is checked in, nothing to do |

### CodeDependencies.iss

Provides the `Dependency_AddDotNet80Desktop` helper used in `InitializeSetup`. To update it, replace
the file with the latest one from the
[InnoDependencyInstaller releases](https://github.com/DomGries/InnoDependencyInstaller/releases).

## Build the installer

1. Publish the AutoNum project in **Release** configuration:

   ```
   dotnet publish AutoNum\AutoNumber.csproj -c Release
   ```

   The project pins `<RuntimeIdentifier>win-x64</RuntimeIdentifier>`, so the
   output contains only win-x64 native libraries (a RID-less build would also
   copy natives for win-x86/arm64, linux and osx — roughly double the size).
   The release ZIP is created from the same folder the installer uses:
   `AutoNum\bin\Release\net8.0-windows\win-x64\publish`.

2. Open `installer\setup.iss` in the Inno Setup IDE and compile it. The command line needs the sign
   command as well, see [RELEASE_PROCESS.md](../docs/release/RELEASE_PROCESS.md), section 5.

3. The resulting installer is written to `installer\bin\AutoNum-<version>-Setup.exe`.

## Code signing

`setup.iss` signs the setup EXE and the uninstaller with the Inno Setup sign tool profile **`certum`**
(IDE: **Tools -> Configure Sign Tools...**). Certificate, command and known pitfalls are described in
[RELEASE_PROCESS.md](../docs/release/RELEASE_PROCESS.md), section 5.

## Version

Before building the installer, set the version in `setup.iss` (`MyAppVersion`) **and** in
`AutoNum\AutoNumber.csproj` (`<Version>`).
