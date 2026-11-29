# Progress: sloplike-rebrand

Prozent: 90 %

## Erledigt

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

- Auf Editor-Lock warten (derzeit CI-PlayMode-Lauf pid 515705): dann
  `PLATFORMS=EditMode TEST_FILTER=LegacyDataMigrationTests` und
  `TEST_FILTER=SloplikeBrandingTests`, danach `AddressablesSetup.Ensure`
  (Batchmode, R7) → `game-content.asset`-Diff committen, Gate auf 0 prüfen.
- Danach: voller `run-unity-tests.sh` (EditMode+PlayMode), Zeilen in
  `docs/test-runs.jsonl` (R4), `run-unity-build.sh` + Metrikzeile
  (R2 für ProjectSettings-/SandboxBuilder-Commits), Push, `land`.
- S7 (Windows-Build/Stage/Server-Publish) ist explizit OUT OF SCOPE.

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

- S7: Windows-Build, `stage-windows.sh` nach `Games\sloplike`, Shotcheck,
  `publish-server-image.sh` + Digest, Installer — OUT OF SCOPE, kein 100 %.
