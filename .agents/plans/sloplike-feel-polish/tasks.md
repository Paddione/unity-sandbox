---
goal: sloplike-feel-polish
health_goals: [G-DIABLO03, G-DIABLO06]
branch: feature/sloplike-feel-polish
---

# Plan: sloplike-feel-polish

The feedback pieces exist but are scattered: `DiabloJuice` (numbers, bursts, trauma),
`EnemyHealth.PlayHitReaction` (flash, hit pause, punch), `PresentationVfx.RareBeam`, `LevelUpMoment`
(flash, OutBack banner, pillar, refill), cue calls at every event site. Nothing maps events to
channels, several events answer on one or two channels only (rare drop: beam only, `PlayRareDrop`
has no caller; zone change and waypoint travel: sound and music only; respawn: nothing), and the
life globe, target bar and boss bar set `fillAmount` directly.

One entry point `Feel.Fire(FeelEvent, …)` runs every channel an event declares in `FeelCatalog`
and counts each executed channel (`Feel.Count`), so tests and the team autoplay can prove the
channels ran on host and clients.

## File Structure

| File | Change |
|---|---|
| `sandbox/Assets/Scripts/Feel/FeelCatalog.cs` | new: `FeelEvent` (12), `[Flags] FeelChannel` (Vfx, Sound, Motion, Ui, Camera), entries (event, channels, source file, recipe) |
| `sandbox/Assets/Scripts/Feel/Feel.cs` | new: `Fire` dispatch, per event×channel counters, `Summary()` log line, `ResetRun` |
| `sandbox/Assets/Scripts/Feel/FeelHud.cs` | new: overlay canvas with full-screen fade/flash and an area banner (Cinzel, OutBack overshoot) |
| `sandbox/Assets/Scripts/Feel/FeelPop.cs` | new: scale pop 1 → 1.25 → 1 in 0.15 s |
| `sandbox/Assets/Scripts/Feel/BarGlide.cs` | new: shown value glides 0.3 s OutCubic, chip trail holds 0.35 s then drains in 0.45 s |
| event sites | `LootDrop` (pickup, rare drop), `GoldDrop`, `EnemyHealth` (hit, death), `EnemyAttack`/`PlayerHealth` (hurt, death, respawn), `DiabloProgression` (level up), `StoryDirector` (quest), `ZoneGate`, `WaypointShrine` call `Feel.Fire` instead of loose cue/juice calls |
| `DiabloLifeGlobe.cs`, `DiabloTargetBar.cs` | `BarGlide` + chip images for globe, target bar, boss bar |
| `SessionAutoplay.cs` | `[Feel]` summary line at DONE (host and clients) |
| `scripts/team_autoplay_verdict.py` (+ test) | every client logs `[Feel]` with all five channel totals > 0 |
| `DiabloShotCheck.Feel.cs` | `-feel-shots`: one frame per event |
| tests | EditMode `FeelCatalogTests`, `BarGlideTests`; PlayMode `FeelPlayTests` (channels per event, globe/target/boss glide + chip after 0.1 s, level-up flash/banner overshoot/pillar/refill) |

## Tasks

1. RED: tests above. Commit `test(red): …`.
2. `FeelCatalog`, `Feel`, `FeelHud`, `FeelPop`; wire the 12 event sites.
3. `BarGlide` in globe, target bar and boss bar.
4. Level-up seams (flash peak, banner peak scale, pillar count) and `[Feel]` summary; team verdict check.
5. Windows build, stage `Games\sloplike-wip`, `-feel-shots` to `docs/sloplike/feel-polish/`; perf A/B against `main` (autoplay `-seed 0 -force-device-index 0`, 3 interleaved pairs, 3060 Ti gated < 40 %), median ratio ≤ 1.05.
6. Team autoplay normal session (`TEAM_SESSIONS=normal`, xvfb-gpu on the 3060) PASS through boss5 with client `[Feel]` channels > 0.
7. Gates: `unity-verify.py --tests all`, `pytest scripts`, `check-meta.py`; PROGRESS 100 %, fold into `SLOPLIKE.md`, archive, land.
