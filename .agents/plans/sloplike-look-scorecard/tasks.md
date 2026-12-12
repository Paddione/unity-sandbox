---
goal: sloplike-look-scorecard
health_goals: [G-DIABLO03, G-DIABLO05]
branch: feature/sloplike-look-scorecard
---

# Plan: sloplike-look-scorecard

Rubric: `craft-game-floors/references/visual-scorecard.md` (six axes, 1–5, line grammar
`axis: <score>/5 — <evidence>`). Surfaces: Lantern Hold, Fen, Ossuary, Kiln, Glass Barrens,
Crucible, Menu/HUD. Existing shot sequences cover town, Ossuary and Crucible but not Fen, Kiln
and Barrens in gameplay, so a dedicated `-look-shots` sequence comes first; the same sequence
produces before and after frames on the same route.

## File Structure

| File | Change |
|---|---|
| `sandbox/Assets/Scripts/DiabloShotCheck.Look.cs` | new partial: per zone one gameplay-camera frame, one busy combat frame, one hero side view; title and HUD frames |
| `sandbox/Assets/Scripts/DiabloShotCheck.cs` | dispatch `-look-shots` |
| `sandbox/Assets/Tests/EditMode/LookScorecardScanTests.cs` | instant-fail scan: `Default-Material`, untinted white/grey `ParticleSystem.startColor`, white/grey HUD `Image` without tint in `DiabloZone.unity`, prefabs and runtime factories; literal-colour source scan |
| `sandbox/Assets/Scripts/DiabloPalette.cs` | header rewritten to the corporate-cyberpunk art bible; colours added only where a fix needs them |
| fix targets (from the baseline board) | `ZoneAtmosphere.cs`, zone lighting/post volumes, materials or HUD images that score below 4 |
| `docs/sloplike/look-scorecard/{baseline.md,after.md,art-bible.md,before/,after/}` | boards, bible, shots |
| `.agents/goals/SLOPLIKE.md`, goal `PROGRESS.md` | state |

## Tasks

1. `-look-shots` sequence; Windows build `bash scripts/run-unity-build.sh SandboxBuilder.BuildDiabloZoneWindows "DiabloZone Windows build result: Succeeded" 900`, stage to `Games\sloplike-wip`, `SHOTCHECK_ARGS=-look-shots bash scripts/shotcheck-windows.sh`; copy PNGs to `before/`.
2. Score all 7×6 cells into `baseline.md`; list every cell below 4 with its cause.
3. RED: `LookScorecardScanTests` fails on the current hits (`PLATFORMS=EditMode TEST_FILTER=LookScorecardScanTests bash scripts/run-unity-tests.sh`), committed as `test(red)`.
4. Fix scan hits until the test is green.
5. Art bible: `art-bible.md` (style, palette roles, light key/fill per zone) from the current look; `DiabloPalette.cs` header follows.
6. Fix pass for every cell below 4 (lighting depth, palette, UI, feedback); scene rebuild via `SandboxBuilder.BuildDiabloZone` if builders change, then `SandboxBuilder.VerifyDiabloZone`.
7. Rebuild, restage, rerun `-look-shots` into `after/`, score `after.md`; repeat 6 until all 42 cells ≥ 4.
8. Perf A/B on Windows: autoplay `-seed 0` from main build and branch build, median frametime ratio ≤ 1.05, numbers into `after.md`.
9. Verify: `python3 ~/scripts/unity-verify.py <worktree> --tests all`, `python3 -m pytest scripts -q`, `python3 scripts/check-meta.py`, `KayKitAssets.Verify` (repo.yaml), PROGRESS 100 %, SLOPLIKE.md, then `python3 ~/scripts/agent-workspace.py land`.
