---
goal: sloplike-story-throughline
health_goals: [G-DIABLO03, G-DIABLO07, G-QUESTCOVER01]
branch: feature/sloplike-story-throughline
---

# Plan: sloplike-story-throughline

Spine: the vehicle recorder (Fahrtenschreiber) from H1 stores six stops; every
boss defeat cracks the next one (beatsheet `docs/sloplike/story-throughline/beatsheet.md`).
New quests are appended (save contract: append, never reorder); no new save field.

## File Structure

| File | Change |
|---|---|
| `sandbox/Assets/Scripts/Story/StoryModel.cs` | `StoryIds.Sperrvermerk`, `StoryIds.Allokation`; quests `h22` (Akt III, Steve), `h23`, `h24` (Akt IV, Linus) appended |
| `sandbox/Assets/Scripts/Story/StoryDialogs.cs` | dialogs `h13.talk.ottilie`, `h22.offer/hint/done`, `h23.hint`, `h24.talk.ottilie`; extra lines `h1.done.6`, `h5.done.7`, `h9.talk.ottilie.9` |
| `sandbox/Assets/Scripts/Story/StoryBarks.cs`, `StoryDirector.cs` | bark `h23.done` (Linus over radio) when h23 completes |
| `sandbox/Assets/Scripts/Story/StoryFindArt.cs` | find art for both new items |
| `sandbox/Assets/Scripts/Localization/LocCatalog.Story.cs`, `LocCatalog.Dialog.cs` | DE + EN texts |
| `sandbox/Assets/Editor/TownBuilder.cs` | pickups `sperrvermerk` (Sektortor) and 3× `allokation` (Crucible) |
| `sandbox/Assets/Scenes/DiabloZone.unity` | rebuilt via `BuildDiabloZone` |
| `sandbox/Assets/Scripts/SessionAutoplay.cs` | quest round in the Crucible before Jensen, epilogue round at home |
| `sandbox/Assets/Tests/EditMode/StoryThroughlineTests.cs` | catalog, gate and dialog rules (quest:h22 quest:h23 quest:h24) |
| `sandbox/Assets/Tests/PlayMode/StoryThroughlineJourneyTests.cs` | journeys through real triggers incl. the H13 talk window, placements |
| `scripts/test_story_throughline.py` | beatsheet gate |
| `docs/story-bible.md`, `docs/quest-inventory.{json,md}` | Akt III/IV tables, spine section |
| `docs/audio/voice-lines.lock.json`, `sandbox/Assets/AddressableAssets/Voice/*.ogg` | new clips |

## Tasks

1. RED: `python3 -m pytest scripts/test_story_throughline.py -q` fails (h22–h24 and cited keys missing).
2. Model + dialogs + loc + barks + find art; quest inventory `python3 scripts/quest_inventory.py` then `--check` Exit 0.
3. Tests (EditMode/PlayMode) with coverage marks; `python3 scripts/check-quest-coverage.py` → `uncovered entries: 0` after the scene rebuild.
4. Placements in `TownBuilder.SpawnStoryPickups`, scene rebuild `bash scripts/run-unity-build.sh SandboxBuilder.BuildDiabloZone "<marker>"`, then `SandboxBuilder.VerifyDiabloZone`.
5. Autoplay: Crucible quest round before `PhaseJensen` kills, epilogue round after; `-seed 0` Exit 0 with all quests Done.
6. Voice: `render_voices.py --device cuda:0`, `check-voice-lines.py` 0 problems, `qa_transcribe.py --max-cer 0.25 --json docs/sloplike/voice-qa-story-throughline.json`, `AddressablesSetup.Ensure`.
7. Bible + SLOPLIKE.md + goal progress.
8. Verify: `python3 ~/scripts/unity-verify.py <worktree> --tests all`, `python3 -m pytest scripts -q`, `python3 scripts/check-meta.py`, then `python3 ~/scripts/agent-workspace.py land`.
