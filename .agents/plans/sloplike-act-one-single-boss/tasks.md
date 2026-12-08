---
goal: sloplike-act-one-single-boss
health_goals: [G-DIABLO03, G-DIABLO06, G-DIABLO07]
branch: feature/sloplike-act-one-single-boss
---

# Plan: sloplike-act-one-single-boss

Musk wird einziger Akt-I-Boss. Der Kilnmother-Körper, `KilnmotherController` und `KilnSectorPattern` entfallen.

## File Structure
- `sandbox/Assets/Editor/KilnBuilder.cs`: `SpawnKilnmother` entfernt, Musk an `KilnLayout.ActBossPos` (vormals `KilnmotherPos`), `VerifyKiln` prüft Musk.
- `sandbox/Assets/Scripts/Zones/KilnLayout.cs`: `KilnmotherName`/`KilnmotherPos` → `ActBossPos`; Name kommt aus `MuskBossController.BossName`.
- `sandbox/Assets/Scripts/Story/StoryModel.cs`: `StoryIds.Musk`; h4-Ziel `Kill(StoryIds.Musk, …)`; `KillTarget` mappt Alt-Namen `Kilnmother` → `Musk`.
- `sandbox/Assets/Scripts/Story/ActBossGate.cs`: Akt 1 ankert an Musk, `intro.musk`.
- `sandbox/Assets/Scripts/Story/CutsceneDirector.cs`: `intro.musk` (Ramme + Auto als Showcase), Phase-2-Showcase beim Auto-Wechsel.
- `sandbox/Assets/Scripts/Bosses/MuskBossController.cs`: `HoldBosses`, Intro beim ersten Aggro, Phase-2-Showcase.
- `sandbox/Assets/Scripts/Story/StoryBarks.cs`: Kilnmother-Barks entfernt; Clips `kilnmother.*` gelöscht.
- `SessionAutoplay.cs`, `Autoplay/AutoplayCombat.cs`, `Autoplay/AutoplayQuests.cs`, `DiabloTargetBar.cs`, `DiabloShotCheck.Gallery.cs`, `DiabloNetworkPlayer.cs`: Musk statt Kilnmother.
- Tests: `KilnmotherLoopTests`, `KilnSectorPatternTests` entfernt; übrige Tests auf Musk; neue `ActOneSingleBossTests` (EditMode).
- dotfiles `scripts/health_probes/diablo_unity.py` + Test: Cutscene-Vertrag auf Musk.

## Tasks
1. RED: `ActOneSingleBossTests` — Gate-Boss Akt 1 ist Musk, h4-Ziel ist Musk, `KillTarget("The Kilnmother")` == Musk, Save mit h4 offen/Done lädt korrekt.
2. Laufzeit + Editor umstellen, Kilnmother-Teile löschen, Szene neu bauen (`run-unity-build.sh`), `VerifyDiabloZone`.
3. Voice: `check-voice-lines.py` 0 fehlend.
4. Verify: `python3 ~/scripts/unity-verify.py <wt> --tests all`; Autoplay `-seed 0` Exit 0 mit `actBossKills` `1:Musk:-`; Protokoll unter `docs/sloplike/`.
5. dotfiles-Probe anpassen, `pytest scripts/test_diablo_unity_health.py`.
