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

## 3. Other loose ends

- In a forum screenshot the last names-list row showed "1 j" instead of "10 j". Not reproduced; check
  whether the number column clips two-digit numbers.
- Linux: before starting the port (#26), test whether the current Windows build runs under Wine.
- The description is left-aligned in the preview but centred in the exported JPG.
- Strg+Ziehen can push numbers over a row border, which renumbers them.
