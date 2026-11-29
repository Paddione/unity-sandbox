---
goal: sloplike-hero-boss-redesign
health_goals: [G-DIABLO02]
branch: feature/sloplike-boss-forms
---

# Plan: sloplike-boss-forms (Boss-Modelle A1–A4 im Spiel, Verwandlung im Spawn-Intro)

Goal: `.agents/goals/sloplike-hero-boss-redesign/GOAL.md`, Kriterien 4–6 (D7–D15).

## Ansatz

Die Bosse behalten ihren KayKit-`Skeleton_Warrior`-Körper (Animator, Husk-Animationen,
Collider, Netcode). Die Builder entfernen die KayKit-Meshes und binden die freigegebenen
Blender-Formen an die Knochen des Bosses (Namensabgleich wie `ClassAppearance.MapSkin`).
`BossForms` hält je Form eine Renderer-Gruppe (Mensch, Monster, Auto) und zeigt genau eine.
Das Spawn-Intro (`CutsceneDirector.TryStartSpawnIntro`) zeigt die Menschform, spielt ihre
Zeile und verwandelt sie nach `transformAt` in die Monsterform. Bosse, deren Intro schon in
einer früheren Sitzung lief, starten in der Monsterform. Musk schaltet die Formen über
`MuskBossController` (Mensch → Roboter → Auto).

## Entscheidungen

- P1: Armature beim Export `Rig_Medium` (KayKit-Name), damit Clip-Pfade auch am Leichenmodell passen.
- P2: Die Kampfform steht in der Hierarchie vorn und ist `corpseModel` (DiabloCorpse kopiert Materialien nach Index).
- P3: Spawn-Zeilen (Eigner-Wahl 2026-11-29): Altman „Lager-Zeile“ (`boss.altman.spawn`), Amodei „Papier-Zeile“ (`boss.amodei.spawn`), Musk `musk.line.1d`, Jensen `intro.jensen.4a`. Generische Stimmen `musk`, `amodei` neu in `docs/audio/voices.json`.
- P4: Jensen nur als Prefab (`Assets/Art/Characters/Bosses/JensenBoss.prefab`); Einbindung in Zone/Gate gehört `sloplike-act-four` (D10). Glasmacher-Krone entfällt (Hörner von RAM Altman).

## File Structure

- `art-src/hero-boss-redesign/boss_export.py` (neu): headless FBX-Export der 9 Formen.
- `sandbox/Assets/Art/Characters/Bosses/*.fbx`, `JensenBoss.prefab` (neu).
- `sandbox/Assets/Scripts/Bosses/BossForms.cs` (neu), `MuskBossController.cs`.
- `sandbox/Assets/Editor/BossFormsBuilder.cs` (neu), `KilnBuilder.cs`, `BarrensBuilder.cs`.
- `sandbox/Assets/Scripts/Story/CutsceneDirector.cs`, `Localization/LocCatalog.Story.cs`.
- `scripts/voice/voice_lines.py`, `docs/audio/voices.json`, Voice-Clips.
- `sandbox/Assets/Tests/EditMode/BossFormsTests.cs` (neu), `PlayMode/BossFormsPlayTests.cs` (neu).

## Tasks

1. FBX-Export: `blender -b --factory-startup --python art-src/hero-boss-redesign/boss_export.py` → 9 FBX.
2. `BossForms` + `BossFormAssets` + `BossFormsBuilder.Dress`; Kiln/Barrens-Builder kleiden Musk, Glasmacher (Altman/RAM Altman), Thewes (Amodei/Maude).
3. Spawn-Verwandlung im `CutsceneDirector`; Musk-Phasen schalten Formen.
4. Loc-Zeilen + Vertonung: `render_voices.py --device cpu --only …`, QA `qa_transcribe.py --only …` (CER ≤ 0,25).
5. Jensen-Prefab: `-executeMethod BossFormsBuilder.BuildJensenPrefab`; `AddressablesSetup.Ensure` für die Clips.
6. Verifikation (final): `bash scripts/run-unity-tests.sh` (EditMode+PlayMode, Zeilen in `docs/test-runs.jsonl`),
   `bash scripts/run-unity-build.sh`, `python3 scripts/check-meta.py`, `python3 -m pytest scripts -q`,
   `KayKitAssets.Verify` (repo.yaml), Autoplay `-seed 0` bis `complete`, Health `G-DIABLO02`.
