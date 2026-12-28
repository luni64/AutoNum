# Next Release

## Features

- Face detection library changed from Emgu.CV (GPLv3) to OpenCvSharp4 (Apache-2.0); detection results are unchanged. Installer and ZIP get smaller and now contain all third-party licence texts.

## Bug Fixes

- Face detection failed on 32-bit RGB images and found no faces in 16-bit and 48-bit colour images

## TODO

Open items from forum feedback (2026-12-23, AutoNumber 2.5.1). Details are in the GitHub
issues — move each entry to Features / Bug Fixes once it is done.

- [ ] #22 — No row detection on manual "Gesichter neu erkennen" when face detection is disabled in the settings
- [ ] #23 — "Reihentrenner" of the names list is not saved as a default
- [ ] #24 — Labels too large when no face detection has run
- [ ] #25 — Manual numbering is re-sorted after every click (decision pending on the use case)
