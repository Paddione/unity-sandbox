# Progress: sloplike-rebrand

Prozent: 100 % (2026-12-01)

## Erledigt
- 2026-12-01: Kriterium 1 — `check_no_cinderreach.py --count` = 0 (`scripts/test_stage_windows.py` begründet erlaubt: testet den D4-Altordner-Cleanup).
- 2026-12-01: Kriterium 3 — Migration las nur `…/Sloplike/cinderreach-save.json`; echte Alt-Saves liegen im Nachbarordner `…/Cinderreach` (alter productName). Fix `LegacyDataMigration.LegacyDirFor` + Test `ReadsTheOldProductFolder_BesideTheNewOne`. Windows-Lauf aus `Games\sloplike` mit echtem Alt-Save (Sicherung `LocalLow/Unity Technologies/Cinderreach-backup-2026-12-01`): `sloplike-save.json` byte-identisch zur alten `cinderreach-save.json` (Held Benno, Stufe 5), Original gelöscht; Menü-Shot `docs/sloplike/shots-2026-12-01/17_legacy_save_menu.png` („Fortsetzen — Held • Stufe 5 • 591 Gold“).
- 2026-12-01: Kriterium 4 — Stage nach `Games\sloplike` (`stage-windows.sh`), Titel/Wappen/Hauptmenü `docs/sloplike/shots-2026-12-01/01_sloplike_title_menu.png`, Pause `02_sloplike_pause_menu.png`.
- 2026-12-01: Kriterium 5 — ungefiltert EditMode 844/844, PlayMode 503/503 auf `5501310` (`docs/test-runs.jsonl`); Autoplay `-seed 0` (Xvfb-GPU, `docs/sloplike/autoplay-seed0-2026-12-01.{json,log}`, Commit `9d2d2b4`): Exit 0, 15 Phasen inkl. `complete`, `boss4`, `boss5`, `quests`; Quests 36/36; Akt-Bosse fallen zuletzt; 0 Exceptions; Build-Metrik `windows-player` Commit `9d2d2b4` (58,1 s, 211 MB) in `docs/build-metrics.jsonl`; `check-meta` OK. Kriterium 6 unverändert belegt (Digest oben).

- S1 Gate: `scripts/check_no_cinderreach.py` + pytest-Test, Commit `dbb0640`
  (Basis: 343 Pfade). Aktuell: `--count` = 1 (nur
  `game-content.asset`, wartet auf `AddressablesSetup.Ensure` im Batchmode).
- S2 Migration: `LegacyDataMigrationTests` (RED `6c718bb`), `LegacyDataMigration`
  (`BeforeSceneLoad`) + neue Namen/Keys in `SaveService`, `GameSettings`,
  `PlayerAccount`, `AccountSmoke`, Commit `5d0681a`.
- S3+S4: `productName`/`projectName` = Sloplike, Loc DE/EN (`name.region`,
  Join-, Session-Texte), Wappen-`git mv` + Aufrufer, `SessionName`/`LobbyName`;
  HeroArt/AssetAudit-`git mv` + Klassen, Shader-`git mv` + `Sloplike/VFX/*`,
  `ClassAbilityVfxBuilder`, `KayKitAssets`, `SandboxBuilder`-Pfade,
  `SloplikeBrandingTests` (RED `c8b6a76`), Commit `31fbb75`.
- S5: Ersetzungsregel über Scripts/Tests/Editor/scripts/docker/docs (265 Dateien),
  Installer-`git mv` (AppId gleich), Dockerfile/Publish/Stage/Shotcheck/Autoplay,
  `stage-windows.sh` entfernt `Games\cinderreach` nach Erfolg (D4),
  Commit `6f16b69`. `pytest scripts` 75 grün, `check-meta` grün.
- S6: `CINDERREACH.md` → `SLOPLIKE.md`, Goal-Ordner-`git mv`, `AGENTS.md`,
  `README.md`, `docs/*.md` (außer Allowlist), Commit `a4591bf`. `goal-lint` still.
- Gate-Allowlist begründet erweitert: `docs/story-bible.md` (read-only,
  gehört `sloplike-story-rewrite`), `docs/sloplike/*.log` (Windows-Beleg),
  `Quadruped.fbx` (Binär, eingebetteter Tmp-Pfad), Migrations-/Branding-Testdateien
  (D4-Kompatibilitätsschicht), `scripts/stage-windows.sh` (D4-Altfolder-Cleanup).

## Nächste Schritte

Keine.

## Belege (lokale Verifikation)

- `python3 scripts/check_no_cinderreach.py --count` = `0`, Exit 0.
- `python3 -m pytest scripts -q`: 75 passed. `python3 scripts/check-meta.py`: OK.
- `PLATFORMS=EditMode TEST_FILTER=LegacyDataMigrationTests`: 5/5 (Exit 0).
- `PLATFORMS=EditMode TEST_FILTER=SloplikeBrandingTests`: erst 3/4
  (`CrestSprite_Loads` null, Adresse fehlte); nach `AddressablesSetup.Ensure`
  (Commit `527bb8d`, nur via Ensure nach R7): 4/4.
- Voller Gate-Lauf: EditMode 815/815, PlayMode 461/461, Zeilen in
  `docs/test-runs.jsonl` (Commit `527bb8d`, R4).
- `measure-build.py --targets linux-player`: 355 s, 211 MB, Zeile in
  `docs/build-metrics.jsonl` (R2). `KayKitAssets.Verify` (repo.yaml):
  „Sloplike hero art verified“, Exit 0.

## Offene Punkte

Keine.

## S7 Linux-Belege (Branch feature/sloplike-s7-deploy, Basis 28e72f7)

- Voller `run-unity-tests.sh`: EditMode 823/823, PlayMode 486/486, Exit 0.
  Zeilen in `docs/test-runs.jsonl` (Commit `28e72f7`, R4).
- `measure-build.py --targets linux-player`: 410.0 s, 211 MB, Zeile in
  `docs/build-metrics.jsonl` (R2).
- Windows-Player aus Linux-Editor (`BuildDiabloZoneWindows`): Succeeded,
  304.2 s, 206 MB, Zeile in `docs/build-metrics.jsonl`.
  Artefakt `builds/diablo-zone-windows/diablo-zone-windows.exe` (656 KB,
  Dir 208 MB). Stage/Shotcheck brauchen Windows — dort ausführen.
- Server-Publish: `PUSH=1 bash scripts/publish-server-image.sh`, Exit 0.
  Digest: `ghcr.io/paddione/sloplike-server@sha256:178dcfe124aa0487a686aa7271893b8ddfadaaf1e2542227d37dbe8c4e4212d5`
  (Tags `:28e72f7` + `:latest`; Handoff an dotfiles-sloplike-rename S3).
- Autoplay `-seed 0` (`AUTOPLAY_DISPLAY=xvfb`,
  `artifacts/autoplay/2026-11-29/`, `AUTOPLAY_EXIT:0`): player exit 0,
  12 Phasen inkl. `complete`, Quests 34/34 (open []), actBossKills
  1:Kilnmother 2:Glasswright 3:Thewes, finalBoss True, huskKills 143,
  exceptions 0. Erstversuch scheiterte im Autoplay-Player-Build mit
  nativem SIGFPE (`PreparePlayerBuild`, Exit 136, kein Success-Marker);
  Retry 1 grün. fps-gate FAIL (4.4 fps worst, llvmpipe) — advisory per
  `run-autoplay.sh` (Perf-Gate ist der Windows-GPU-Shotcheck), Exit bleibt 0.
- Nicht angefasst (Fremd-Besitz): `sandbox/Assets/Scripts/Zones/*`,
  `Bosses/JensenBossController.cs`, `Story/ActBossGate.cs`,
  `Story/ActProgress.cs`, `Localization/LocCatalog*.cs`. Build-Nebenprodukte
  (`addressables_content_state.bin`, `link.xml[.meta]`) uncommitted liegen
  gelassen (außerhalb Write-Set, keine Hand-Edits nach R7).
