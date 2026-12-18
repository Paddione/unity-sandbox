# Progress: sloplike-boss-intro-spektakel

Prozent: 86 %

## Erledigt
- 2026-12-18: Goal angelegt, Plan `.agents/plans/sloplike-boss-intro-spektakel/tasks.md` (bb71b09).
- 2026-12-18: Kriterium 1 (Titelkarte je Boss mit Grafik und Untertitel). Beleg: 4bf7c0d, 0d455d0, 20f8e38; EditMode `BossTitleCardTests.FullIntro_EveryBossSlamsTitleCardWithArtAndSubtitle` (5 Bosse × DE/EN: Sprite-Textur `<boss>_<lang>`, Loc-Untertitel), `PaintedArt_LoadsForEveryBossAndLanguage`, PlayMode `BossIntroSpectaclePlayTests`.
- 2026-12-18: Kriterium 2 (Phase-2-Stinger ≤ 1,5 s, keine Sperre). Beleg: `BossTitleCardTests.PhaseTwo_ShowsMiniStingerWithoutLockingTheHero` (MiniSeconds 1,4, ThirdPersonController aktiv, `CombatLocked` false).
- 2026-12-18: Kriterium 3 (Riser, Slam, Stinger synchron, richtige Busse, Lautheit). Beleg: 0d888ba; `BossTitleCardTests.FullIntro_ActionCuesFireOnceInOrder`, PlayMode-Zählung im Echtzeit-Intro; Wiedergabe über `DiabloAudio.PlaySfx` (SFX-Bus); `scripts/audio_loudness.py --check` rc 0 (SFX max TP −1,0 dBFS), `check-sfx-clips.py` 77/77, `check-audio-manifest.py` OK.
- 2026-12-18: Kriterium 4 (Koop-Gate, Skip-Pfad). Beleg: `BossIntroPlaybackTests`, `CutsceneDirectorTests`, `ActBossGateTests` im Volllauf grün; `G-DIABLO07`-Probe `_probe_cutscene_contract` = 0 Befunde.
- 2026-12-18: Kriterium 5 (Verify-Gate). Beleg: `unity-verify.py --tests all` verdict pass auf 643a8f2, EditMode 968/968, PlayMode 583/583 (`docs/test-runs.jsonl`).
- 2026-12-18: Kriterium 6 (Sichtbeleg je Boss). Beleg: Windows-Shotcheck `-boss-intro-shots` auf Stand 1dd805b, `docs/sloplike/boss-intro-spektakel/intro.<boss>_title.jpg` und `_closeup.jpg` für alle 5 Bosse, Log `shotcheck-title-cards.log.txt` (visible/art/frozen = True je Boss).

## Nächste Schritte
- Eigner-Playtest (Kriterium 7), z. B. im WIP-Build `Games\sloplike-wip`.

## Offene Punkte
- Kriterium 7: Eigner-Abnahme „so spannend wie gewünscht“ per Playtest steht aus (Eigner-Schritt, nicht vom Agenten belegbar).
