# AutoNumber

*[Deutsche Version](README.md)*

**AutoNumber** helps genealogists identify people in group photos: faces are detected automatically, numbered, and linked to a name list — exportable as a JPG or an editable PDF.

![AutoNumber main window](docs/Manual/Pictures/02_oberflaeche_gesamt.png)

## 📖 User Manual

The full manual (installation, all features, tips, FAQ) is available in the **[online User Manual](https://autonumber.niggl-schlagbauer.de/MANUAL_EN/)** (source: [docs/Manual/MANUAL_EN.md](docs/Manual/MANUAL_EN.md)).

## Features

- Automatic face detection with manual fine-tuning (add, move, delete numbers)
- Numbering row by row, from left to right, or by hand
- Number many pictures or whole folders in one go
- Name template (Word or text) for others to fill in the names
- Name list, title, description, and image ID as metadata
- Export as a flat JPG or as an editable, reopenable PDF
- Optional CSV/JSON metadata export for Excel, databases, or archive systems
- Customizable appearance (font, color, size per element)

## Installation

Ready-to-use builds are available on the [releases page](https://github.com/luni64/AutoNum/releases):

- Download the **ZIP archive**, extract it, and run `AutoNumber.exe` — no installation needed, or
- Download the **setup installer** and run it.

Requires the **.NET 8.0** runtime; if automatic installation fails, it can be downloaded manually from [Microsoft's website](https://dotnet.microsoft.com/download/dotnet/8.0).

## Dependencies

| Library | Purpose | License |
|------------|-------|--------|
| **CommunityToolkit.Mvvm** | MVVM utilities and messenger | [MIT](https://licenses.nuget.org/MIT) |
| **MahApps.Metro (+ IconPacks)** | WPF UI styling and icons | [MIT](https://licenses.nuget.org/MIT) |
| **OpenCvSharp4** | Face detection (OpenCV for .NET) | [Apache-2.0](https://licenses.nuget.org/Apache-2.0) |
| **PdfPig** | Reading saved PDFs | [Apache-2.0](https://licenses.nuget.org/Apache-2.0) |
| **QuestPDF** | PDF generation | Dual license (Community / Professional / Enterprise) |

See [THIRD_PARTY_LICENCES.md](THIRD_PARTY_LICENCES.md) for full details and license notices.

## Changelog

All versions and their changes are listed in the [changelog](https://autonumber.niggl-schlagbauer.de/CHANGELOG/).

## License

This project is licensed under the MIT License. See [LICENSE](LICENSE.txt) for details.

## Contact

For support or questions, please open a ticket on the GitHub issue tracker.
