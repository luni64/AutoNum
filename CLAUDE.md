# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Project

AutoNum (product name "AutoNumber") is a Windows WPF desktop app (.NET 8, C# 12) for genealogists. It opens a photo, detects faces via OpenCV (OpenCvSharp4), places numbered markers on them, lets the user attach a name list/title/metadata, and exports a flattened JPG or an editable PDF. Single project, no test suite exists in this repo.

**Read `docs/ARCHITECTURE.md` first** — it is the authoritative architecture reference (project structure, design patterns, data flow for open/save/rotate, the scale-factor sizing model, and the slider↔scale mapping). Keep it in sync when architecture changes.

## Commands

```
dotnet build AutoNum.sln -c Debug          # build
dotnet build AutoNum.sln -c Release        # build release
dotnet run --project AutoNum\AutoNumber.csproj
dotnet publish AutoNum\AutoNumber.csproj -c Release   # produces build for the installer
```

There is no automated test project — verification is manual (run the app and exercise the UI flow).

In VS Code, **F5** runs the "AutoNumber (Debug)" configuration in `.vscode/launch.json` (builds first, then launches with breakpoints). Its `cwd` is the build output folder on purpose — `FaceDetector` resolves the YuNet model through the relative path `Classifiers/face_detection_yunet_2023mar.onnx`, so launching from anywhere else breaks face detection. Requires the `ms-dotnettools.csharp` extension.

Building the installer (after a Release publish): open `installer\setup.iss` in Inno Setup (signs via the IDE's `certum` sign-tool profile), or via command-line `ISCC.exe` — which needs the sign command passed with `/S`; see `docs/release/RELEASE_PROCESS.md` for the exact invocation. Requires Inno Setup 6 plus `installer\CodeDependencies.iss` (from InnoDependencyInstaller, checked in). See `installer/README.md`. Before building, bump the version in `installer\setup.iss` **and** the `<Version>` property in `AutoNum\AutoNumber.csproj` (the window title reads it from the assembly).

## Architecture summary

This is a stable, high-level index only — it intentionally omits specifics (version numbers, exact formulas, full class lists) that change often. For those, and for anything you're about to rely on, **read `docs/ARCHITECTURE.md`** — that's the single source of truth; update it (not this list) when architecture changes.

- **MVVM + Messenger**: Views bind only to ViewModels. Cross-VM communication uses `CommunityToolkit.Mvvm.WeakReferenceMessenger`.
- **`MainVM` is the composition root**, owning the per-feature managers (`ImageVM`, `FileManager`, `LabelManager`, `NameManager`, `TitleManager`, `ImageInfoManager`, `ImageIdManager`, `SettingsManager`).
- **Scale-factor sizing model**: text/label managers hold a scale factor plus a computed base size; displayed size is derived from the two. UI sliders map to scale non-linearly.
- **Versioned metadata**: `AutoNumMetaData` schemas are embedded in a custom JPEG APP4 segment (`AppSegmentIO`; the EXIF `UserComment` is only read as a fallback for files from AutoNum ≤ 2.4) or in a PDF-embedded payload zip (`PdfPayloadStore`); older versions are migrated on load.
- **Patch-based restore**: saved JPEGs/PDFs embed pixel patches (regions hidden under labels), so reopening doesn't require the original source file (see `docs/PATCH_RESTORE_PLAN.md`).
- **Three renderers must stay visually consistent**: WPF/XAML live preview, GDI+ JPG export, and QuestPDF PDF export. Shared layout engines (e.g. names-table geometry) avoid drift between them.
- **Settings**: app-wide defaults persist to `%AppData%/AutoNum/settings.json` via `SettingsManager`; they seed new/fresh-image sessions and detector defaults but never override per-image values restored from metadata.

## Coding conventions

- C# 12 / .NET 8 features; file-scoped namespaces; single-line usings.
- Pattern matching, switch expressions, expression-bodied members where natural.
- `nameof(...)` instead of string literals for member names.
- PascalCase for public types/members, camelCase for private fields/locals/methods; interfaces prefixed `I`.
- Respect nullable annotations; use `is null` / `is not null`.
- Follow MVVM strictly — no business logic in code-behind.
- Use `ObservableCollection<T>` / `INotifyPropertyChanged` for bindings; prefer async/await for hardware/I/O, never block the UI thread.
- Persist only model-level scale values in settings/model code — never persist view-specific slider positions (slider↔scale mapping is a UI implementation detail that can change).

## Working conventions

- When asked to "review" code, report findings only — do not make changes unless explicitly asked.
- Never commit, stage, or push without an explicit user request.
- Prefer direct file-edit tools over terminal-based file writing.
- Git/terminal: use `--no-pager` for `git diff`/`log`/`show`. For multi-line commit messages, write to a temp file and use `git --no-pager commit -F <file>` rather than inline here-strings.

## Release docs & manual site

- `docs/release/NEXT_RELEASE.md` is the scratchpad for the unreleased version — add bug-fix/improvement notes here as you go.
- `docs/release/RELEASE_NOTES_DE.md` holds the German user-facing notes for the current/most recent release.
- Workflow: at release time, roll `NEXT_RELEASE.md` entries into the release notes and `docs/Manual/CHANGELOG.md`, then reset `NEXT_RELEASE.md`. The changelog is user-facing and written in German (sections `Neu`/`Geändert`/`Behoben`), published at https://autonumber.niggl-schlagbauer.de/CHANGELOG/.
- **`docs/release/RELEASE_PROCESS.md` is the authoritative step-by-step release guide** (version bump, doc rolling, win-x64 publish, ZIP, signed installer via ISCC, draft GitHub release, publish after user testing). Follow it when asked to prepare a release.
- `docs/Manual/` (index.md = German manual, MANUAL_EN.md, CHANGELOG.md, Pictures/) is published to https://autonumber.niggl-schlagbauer.de/ as an MkDocs Material site (`mkdocs.yml`, deployed by `.github/workflows/manual.yml` on push to main). Nothing else under `docs/` is published. The app's Hilfe menu links to the site root.
