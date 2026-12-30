# DetectionEval

Developer tool: measures AutoNumber's face detection against annotated photos and tries
other detector settings. Not part of `AutoNum.sln`, not shipped.

It references the app project, so it runs the app's own `FaceDetector` on photos loaded and
reduced exactly as the app does (24 MP limit). The tunable values are
`FaceDetectorOptions` in `AutoNum/ViewModels/FaceDetector.cs`; `FaceDetectorOptions.Default`
is what the app uses.

## Run

```
dotnet build tools/DetectionEval/DetectionEval.csproj -c Release
set EXE=tools\DetectionEval\bin\Release\net8.0-windows\DetectionEval.exe

%EXE% eval "test images\public images" tools\DetectionEval\groundtruth          # the app's settings
%EXE% eval "test images\public images" tools\DetectionEval\groundtruth --grid   # all combinations
```

`--only <text>` restricts the run to photos whose file name contains the text. The grid
(score, overlap threshold, pyramid step, minimum width in a coarse pass) is at the top of
`Eval` in `Program.cs`. Output: the 15 best combinations by F1 (`--all`: every combination), the app's row,
and the counts per photo.

The photos are not in the repository (`test images/` is ignored); the ground truth is.

## Ground truth

`groundtruth/<photo name>.json`: one point per face in pixels of the reduced photo.

- `kind: "center"`: face centres with the face size. A detection matches a face whose centre
  lies in its rectangle widened by 15 %.
- `kind: "label"`: positions of AutoNumber's numbers (see below), matched with 75 % margin.
- `optional: true` on a face: one can argue about it (destroyed, turned away, blurred). It
  counts neither as missed nor as a false detection.

Two ways to make or correct a file:

1. **In AutoNumber** (the reliable way): open the photo, add the missing numbers, delete the
   wrong ones, save as `<name>_num.jpg`, then
   `%EXE% import <name>_num.jpg tools\DetectionEval\groundtruth`. This replaces the file
   for that photo. Keep the size limit in the settings at 24 MP while doing this.
2. **From the detector's candidates**: `%EXE% candidates <images> <work folder>` writes all
   candidates down to score 0.3 plus the reduced photo. Decide which are faces, note it in
   `REVIEW` in `build_groundtruth.py`, and run
   `python build_groundtruth.py <work folder> groundtruth "<review folder>"`. The review
   folder gets each photo with the faces circled (green = face, orange = optional).

The current files come from way 2. Lutz then checked all 14 review pictures (2026-12-30) and
his corrections are in `REVIEW`. Heads destroyed by damage count as faces: the person is
there and needs a number, even if no detector can find the face.
