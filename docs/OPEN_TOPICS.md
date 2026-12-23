# Open topics

Working notes from 2026-12-23. Not part of the published manual. Bugs and features from the
forum feedback are tracked as GitHub issues (#22–#26) and in `docs/release/NEXT_RELEASE.md`;
this file holds the two topics that have no issue yet.

## 1. Licensing

Status: analysed, nothing changed yet. Based on the licence texts shipped inside the NuGet
packages (`emgu.cv` 4.10.0.5680, `questpdf` 2026.6.1). Not legal advice.

### Findings

- **Emgu.CV** is GPLv3 or a paid commercial licence. Used under GPLv3, the shipped binary as
  a whole falls under GPLv3. The source can stay MIT (MIT is GPL-compatible), but the README
  statement "this project is MIT" is misleading for the downloads.
- **QuestPDF** Community License describes itself as "a source-available commercial license",
  not OSI-approved, with eligibility rules and a reverse-engineering ban. On its own it is
  fine for AutoNumber (individual use, and open-source project under an OSI licence).
- **Conflict:** GPLv3 requires the whole program to be distributable under GPLv3. QuestPDF's
  licence does not permit that, so Emgu.CV (GPLv3) and QuestPDF cannot be shipped together
  cleanly. This is the one point paperwork cannot fix.
- **GPL text is not shipped.** The installer includes only `LICENSE.txt` (MIT) and
  `THIRD_PARTY_LICENCES.md`, which points to a NuGet cache path end users do not have.
- **`THIRD_PARTY_LICENCES.md` is out of date:** PdfPig and the YuNet model file are missing;
  MahApps IconPacks BoxIcons and JamIcons are listed but no longer referenced.
- Source availability is satisfied (public repo, every release tagged).
- All other dependencies are MIT or Apache-2.0 (CommunityToolkit.Mvvm, MahApps, PdfPig,
  OpenCV itself) and compatible either way.

### Options

1. **Replace Emgu.CV with a permissive OpenCV wrapper (recommended).** Emgu is used in two
   files only: `AutoNum/ViewModels/FaceDetector.cs` (YuNet `FaceDetectorYN`, resize, colour
   conversion, `Bitmap.ToMat()`) and `AutoNum/Model/BitmapExtensions.cs` (area resize).
   Candidate: OpenCvSharp4 (Apache-2.0). No GPL component remains, the project stays MIT.
   Also helps the Linux port (#26), which needs Linux OpenCV runtimes anyway.
2. Buy Emgu's commercial licence — no code change, but costs money for a free tool.
3. Stay GPL and replace QuestPDF with a GPL-compatible PDF library — means rewriting the PDF
   renderer; far more work than option 1.

### Next steps

- [ ] Confirm that a current OpenCvSharp4 release exposes the YuNet detector
      (`FaceDetectorYN`) and has a `win-x64` runtime package of acceptable size.
- [ ] Check the licence of `Classifiers/face_detection_yunet_2023mar.onnx` and list it.
- [ ] Decide on the option; open a GitHub issue for the swap if option 1.
- [ ] Bring `THIRD_PARTY_LICENCES.md` up to date and ship the full third-party licence texts
      with installer and ZIP.
- [ ] Do this before promoting AutoNumber more widely (see section 2).

## 2. Visibility

Numbers on 2026-12-23: repo page 48 views / 14 visitors in 14 days, 2 stars. Downloads are
much higher: 107 for 2.5.0, 79 for 2.4.0, 22 for 2.5.1 so far. Referrers: Google 9,
niggl-schlagbauer.de 6, Bing 3. Users are genealogists, not developers — they arrive through
the forum and the manual site, not by browsing GitHub. Effort belongs where they search.

Done: eleven repository topics set (genealogy, ahnenforschung, family-history,
photo-annotation, face-detection, opencv, wpf, dotnet, csharp, windows, desktop-app).

### Highest value

- [ ] Software directories for genealogists: GenWiki software pages, Cyndi's List
      (submission rules not checked yet).
- [ ] Short demo video ("Gruppenfoto in zwei Minuten nummerieren") on YouTube, embedded in
      manual and README.
- [ ] CompGen: software notice in the magazine "Computergenealogie" or the blog.
- [ ] More communities: Facebook groups for Ahnenforschung, Reddit (r/Genealogy,
      r/Ahnenforschung), with before/after pictures.

### Search engines

- [ ] Landing block at the top of the manual start page: what it does, one screenshot,
      download button.
- [ ] Register the site with Google Search Console and Bing Webmaster Tools.
- [ ] Check that the English manual is reachable and indexed as its own page.

### Smaller things

- [ ] Social preview image for the repo (Settings → Social preview); none is set, so shared
      links show GitHub's generic card.
- [ ] winget package (`winget install`).
- [ ] AlternativeTo listing.

## 3. Other loose ends from the same session

- Forum reply on the numbering question: the reporter works with face detection disabled.
  Workaround until #25 is decided: set the labels, then insert a row boundary in the
  Reihenmodus between the rows.
- In the reporter's screenshot the last names-list row showed "1 j" instead of "10 j". Not
  reproduced; check whether the number column clips two-digit numbers.
- Linux: before starting the port (#26), test whether the current Windows build runs under
  Wine.
- `test images/forum_familie.jpg` is the reporter's original photo. It is git-ignored
  (`test images/forum_*`) and therefore only exists on the machine it was copied to.
