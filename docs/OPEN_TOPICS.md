# Open topics

Working notes from 2026-12-23. Not part of the published manual. Bugs and features from the
forum feedback are tracked as GitHub issues (#22–#26) and in `docs/release/NEXT_RELEASE.md`;
this file holds the topics that have no issue yet.

## 1. Licensing

Status: solved with the next release (option 1 of the original analysis, see the git history of
this file). Emgu.CV (GPLv3) could not be combined with QuestPDF's licence, so it was replaced by
OpenCvSharp4 (Apache-2.0). All licence texts are in `licenses/` and ship with installer and ZIP.
Not legal advice.

- [ ] Promote AutoNumber more widely (section 2) only once this release is out.
- OpenCvSharp4 is in maintenance mode. Its successor OpenCvSharp5 leaves the `dnn` module, which
  YuNet needs, out of the slim runtime, so a later move would need the full one.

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
