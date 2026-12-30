# Open topics

Working notes, last updated 2026-12-29. Not part of the published manual. Bugs and features are
tracked as GitHub issues and in `docs/release/NEXT_RELEASE.md`; this file holds the topics that have
no issue yet.

## 1. Face detection library

OpenCvSharp4 is in maintenance mode. Its successor OpenCvSharp5 leaves the `dnn` module, which YuNet
needs, out of the slim runtime, so a later move would need the full one.

## 2. Visibility

Numbers on 2026-12-23: repo page 48 views / 14 visitors in 14 days, 2 stars. Downloads are
much higher: 107 for 2.5.0, 79 for 2.4.0, 22 for 2.5.1 so far. Referrers: Google 9,
niggl-schlagbauer.de 6, Bing 3. Users are genealogists, not developers — they arrive through
the forum and the manual site, not by browsing GitHub. Effort belongs where they search.

Done: eleven repository topics set (genealogy, ahnenforschung, family-history,
photo-annotation, face-detection, opencv, wpf, dotnet, csharp, windows, desktop-app); nine short
videos on YouTube, linked in both manuals; 2.6.0 announced in the forum. The licence question that
held back wider promotion is solved since 2.6.0.

### Highest value

- [ ] Software directories for genealogists: GenWiki software pages, Cyndi's List
      (submission rules not checked yet).
- [ ] Link the videos in the README.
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

## 3. Manual pictures: replace private photos

Done on 2026-12-30 except for the videos. `test images/public images/` (local only, the folder is
in `.gitignore`) holds group photos from Wikimedia Commons, sorted by how safe they are to publish;
its `README.txt` lists source, rights and a ready-made credit line for each one.

- [x] Replace the private photos in the manual with photos from `1_safest/` (the banner, chosen by the user, is `09_large_student_group` from `2_no_known_restrictions/`; main
      window, row mode, list beside the photo, PDF example, Word template). Never publish anything
      from `3_INTERNAL_TEST_ONLY_do_not_publish/`.
- [x] State the credits: not in the pictures, but in the new last chapter "Bildnachweis" /
      "Image Credits" of both manuals, using the credit lines from the README.
- [x] Add more example pictures of old and damaged photos: new section 6.5 with
      `04_wedding_large_damage` (136 faces) and `05_wedding_stains` (141 faces), each as the whole
      picture plus a detail. The numbers are the detector's, not edited.
- [x] Add the note that the names in the examples are fictitious (below the first picture and in
      the credits chapter; the example pictures say so in their description text as well).
- The annotated pictures `02_oberflaeche_gesamt.png` and `05_werkzeugleiste.png` are rendered
  from `GUI.svg` / `toolbar.svg` with Inkscape; the SVGs embed the screenshot.
- [ ] The photos in `tools/video/photos/` and the video thumbnails are a separate question.

## 4. Other loose ends

- Linux: before starting the port (#26), test whether the current Windows build runs under Wine.
