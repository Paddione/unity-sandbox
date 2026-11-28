---
goal: sloplike-rebrand
health_probe: G-SLOPLIKE01
branch: feature/sloplike-rebrand
---

# Plan: sloplike-rebrand (Cinderreach → Sloplike, vollständig)

Goal: `.agents/goals/sloplike-rebrand/GOAL.md` (D1–D7). Folge-Goal: `dotfiles-sloplike-rename` (dotfiles, Server-Deploy, Board, Probes).

## Ansatz

Zuerst kommt ein Gate (Skript plus Test), das jeden Rest zählt. Danach wird stufenweise umbenannt: erst Spielerdaten-Migration, dann Spielersichtbares und Netz, dann Dateien und Bezeichner, dann Kommentare, Tests, Skripte und Doku. Am Ende ist das Gate `0`. Dateien wechseln nur per `git mv` samt `.meta`, damit GUIDs und Szenen-/Material-Referenzen halten. Addressables-Adressen ändert ausschließlich `AddressablesSetup.Ensure` (R7). Der Branch wird in einem Zug gelandet, weil parallele Goals (`sloplike-protagonist-evolution`, `sloplike-robot-roster`) dieselben Dateien anfassen. Ein Rebase nach `land` ist eingeplant, ein Rollback nicht (Eigner).

Ersetzungsregel (Groß-/Kleinschreibung erhalten): `Cinderreach` → `Sloplike`, `cinderreach` → `sloplike`, `CINDERREACH` → `SLOPLIKE`. Goal-Slugs in Kommentaren `cinderreach-<x>` → `sloplike-<x>`. Ausnahmen stehen nur in der Allowlist (D5).

## File Structure

| Datei | Aktion | Zweck |
|---|---|---|
| `scripts/check_no_cinderreach.py` | neu | Zählt Treffer in `git grep -il cinderreach` plus Dateinamen aus `git ls-files`, abzüglich Allowlist. `--count` gibt eine Zahl aus, ohne Flag gibt es eine Liste. Exit 1 bei > 0 |
| `scripts/test_check_no_cinderreach.py` | neu | Allowlist-Logik (jsonl, run-logs, dev-journal, decision-log, Shot-Ordner, Bilder) und Zählung auf Fixture-Repo |
| `sandbox/Assets/Scripts/Save/LegacyDataMigration.cs` | neu | Läuft einmal vor `SaveService`/`GameSettings`. Alter Ordner = `persistentDataPath` mit letztem Segment `Cinderreach`. Kopiert `cinderreach-save.json` → `sloplike-save.json` und `cinderreach-settings.json` → `sloplike-settings.json`, ebenso `automation-save.json` und `-save-file`-Varianten. PlayerPrefs `cinderreach.playerName`/`.smokeId` → `sloplike.*`. Danach Alte löschen. Idempotent, bei vorhandenem Ziel kein Überschreiben |
| `sandbox/Assets/Scripts/Save/SaveService.cs`, `Menu/GameSettings.cs`, `Net/PlayerAccount.cs`, `Net/AccountSmoke.cs` | ändern | Neue Dateinamen und Keys, Aufruf der Migration |
| `sandbox/ProjectSettings/ProjectSettings.asset` | ändern | `productName: Sloplike`, `projectName: Sloplike` (R2: Build-Metrik) |
| `sandbox/Assets/Scripts/Localization/*` | ändern | `name.region` = „Sloplike“ (D2), Join- und Session-Texte DE/EN, alle übrigen Treffer |
| `sandbox/Assets/Scripts/Net/RelayJoin.cs`, `Net/ServerDirectory.cs`, `MultiplayerAutoStarter.cs`, `Net/JoinPanel.cs`, `Net/JoinArgs.cs` | ändern | `SessionName = "Sloplike"`, `LobbyName = "Sloplike Server"`, Logs |
| `sandbox/Assets/AddressableAssets/MenuArt/CrestCinderreach.png(.meta)` | `git mv` → `CrestSloplike.png` | Wappen. Aufrufer `ClassSelectUI`, `DiabloInventoryUI.Layout`, `SessionComplete` auf `"CrestSloplike"` |
| `sandbox/Assets/Editor/CinderreachHeroArt.cs`, `AddressableAssets/CinderreachHeroArt.asset` (+ `.meta`) | `git mv` → `SloplikeHeroArt.*` | Klasse plus Asset. Adresse über `AddressablesSetup.Ensure` neu setzen, `game-content.asset` neu erzeugen statt von Hand editieren |
| `sandbox/Assets/Editor/CinderreachAssetAudit.cs` | `git mv` → `SloplikeAssetAudit.cs` | Klasse und Menüpfad |
| `sandbox/Assets/Art/SkillVfx/Shaders/Cinderreach_*.shader` | `git mv` → `Sloplike_*.shader` | `Shader "Sloplike/VFX/*"`. `Editor/ClassAbilityVfxBuilder.cs:20-21` und Shader.Find-Aufrufer anpassen. Materialien neu bauen über den Builder |
| `sandbox/Assets/Editor/SandboxBuilder.cs` | ändern | Ausgaben `builds/sloplike-windows/sloplike.exe` und `builds/sloplike-server/sloplike-server` (R2) |
| `sandbox/Assets/Tests/EditMode/SloplikeBrandingTests.cs` | neu | Prüft `LocCatalog` DE+EN auf 0 × „Cinderreach“, `Application.productName == "Sloplike"`, und dass das Wappen-Sprite lädt |
| `sandbox/Assets/Tests/EditMode/LegacyDataMigrationTests.cs` | neu | Temp-Ordner: alt → neu, alt gelöscht, Ziel vorhanden → kein Überschreiben, zweiter Lauf no-op, PlayerPrefs |
| `sandbox/Assets/Tests/**` (95 Dateien) | ändern | Ersetzungsregel. Assertions auf Dateinamen und Lobby werden nachgezogen |
| `docker/server/Dockerfile`, `scripts/publish-server-image.sh` | ändern | `/app/sloplike-server`, `/tmp/sloplike-ready`, `ghcr.io/paddione/sloplike-server` |
| `scripts/installer/cinderreach.iss` | `git mv` → `sloplike.iss` | AppName, Pfade, Exe, Icon. `build-installer.sh`-Aufruf anpassen. AppId bleibt gleich, damit der Installer die Altinstallation ersetzt |
| `scripts/stage-windows.sh`, `scripts/shotcheck-windows.sh` | ändern | Ziel `Games\sloplike`, `sloplike.exe`. `stage-windows.sh` entfernt nach erfolgreichem Stage `Games\cinderreach` (D4) |
| `scripts/run-autoplay.sh`, `run-coop-pair.sh`, `run-team-autoplay.sh`, `team_autoplay_verdict.py`, `quest_inventory.py`, `loc_*.py`, `voice/*.py`, `check-*.py` + `test_*.py` | ändern | Ersetzungsregel, pytest grün |
| `sandbox/Assets/Scripts/**` (übrige ~100 Dateien) | ändern | Kommentare und Goal-Slugs nach Ersetzungsregel |
| `.agents/goals/CINDERREACH.md` | `git mv` → `SLOPLIKE.md` | Ist-Stand-SSOT, Inhalt umbenannt |
| `AGENTS.md`, `README.md` | ändern | Link auf `SLOPLIKE.md`, Spielname |
| `.agents/goals/cinderreach-hero-boss-redesign/`, `cinderreach-questkatalog/` | `git mv` → `sloplike-*` | Slug-Wechsel aktiver Goals. Verweise in allen `sloplike-*`-GOALs nachziehen |
| `docs/cinderreach-asset-inventory.{md,tsv}` | `git mv` → `sloplike-asset-inventory.*` | Plus Verweise in `docs/*.md` (außer Allowlist) |

## Stufen

### S1 Gate (RED)
1. `scripts/check_no_cinderreach.py` und Test schreiben. Allowlist: `docs/*.jsonl`, `docs/*-run-log.md`, `docs/dev-journal.md`, `docs/decision-log.md`, `docs/cinderreach-equipment-shots/`, `docs/cinderreach-inventory-shots/`, `docs/menu-art/refs/cinderreach-startup-concept.jpg`, das Skript selbst und sein Test, sowie `.agents/plans/sloplike-rebrand/` und `.agents/goals/sloplike-rebrand/` (beschreiben die Migration).
2. `python3 -m pytest scripts/test_check_no_cinderreach.py -q` ist grün. `python3 scripts/check_no_cinderreach.py --count` liefert den Ausgangswert (erwartet ≈ 1300) und wird im Commit vermerkt.
3. Commit `feat(scripts): Gate zählt Cinderreach-Reste`.

### S2 Spielerdaten-Migration (Kriterium 3)
1. `LegacyDataMigrationTests` RED (`PLATFORMS=EditMode TEST_FILTER=LegacyDataMigrationTests bash scripts/run-unity-tests.sh`), committen als `test(red): …`.
2. `LegacyDataMigration` implementieren und in `SaveService`, `GameSettings` und `PlayerAccount` vor dem ersten Zugriff aufrufen (`RuntimeInitializeOnLoadMethod(BeforeSceneLoad)`). Danach die neuen Dateinamen und Keys setzen.
3. Filter grün, Commit `feat(save): Spielerdaten ziehen einmalig von Cinderreach nach Sloplike um`.

### S3 Spielersichtbar und Netz (Kriterium 2, Teil 6)
1. `SloplikeBrandingTests` RED.
2. `productName`/`projectName`, Loc DE/EN (D2), Wappen `git mv`, Aufrufer, `SessionName`/`LobbyName`.
3. `python3 scripts/loc_sync.py` (falls Kataloge generiert), Filter grün. `bash scripts/run-unity-build.sh` und Metrikzeile in `docs/build-metrics.jsonl` (R2).

### S4 Dateien und Bezeichner
1. `git mv` für HeroArt (cs+asset+meta), AssetAudit und Shader. Klassennamen und Shader-Namen anpassen.
2. `AddressablesSetup.Ensure` setzt die Adressen `SloplikeHeroArt` und `MenuArt/CrestSloplike`. Ausführen per Batchmode (`-executeMethod AddressablesSetup.Ensure` bzw. vorhandener Builder-Einstieg), `game-content.asset`-Diff prüfen.
3. VFX-Materialien über `ClassAbilityVfxBuilder` neu bauen. `python3 scripts/check-meta.py` grün. `SandboxBuilder` mit neuen Ausgabepfaden.
4. `grep AddressableAssetSettings sandbox/Assets` trifft nur `AddressablesSetup.cs` (R7).

### S5 Kommentare, Tests, Skripte, Deploy
1. Ersetzungsregel per Skript über `sandbox/Assets/Scripts`, `sandbox/Assets/Tests`, `sandbox/Assets/Editor` und `scripts/` (ohne Allowlist). Danach `git diff --stat` sichten. Keine Ersetzung in Binärdateien.
2. Installer `git mv`, Dockerfile, Publish-, Stage-, Shotcheck- und Autoplay-Skripte. In `stage-windows.sh` den Schritt „alten Ordner entfernen“ ergänzen.
3. `python3 -m pytest scripts -q` grün.

### S6 Doku und Goals
1. `CINDERREACH.md` → `SLOPLIKE.md`, `AGENTS.md`, `README.md`, `docs/*.md` außerhalb der Allowlist, Inventar-Dateien.
2. Aktive Goal-Ordner umbenennen und Verweise in allen GOAL- und PROGRESS-Dateien sowie in `.agents/plans/*` nachziehen. `node ~/scripts/goal-lint.mjs --repo .` still.
3. `python3 scripts/check_no_cinderreach.py --count` = `0` (Kriterium 1).

### S7 Verifizieren, Deploy, Abschluss (Kriterien 3–6)
1. `bash scripts/run-unity-tests.sh` (EditMode + PlayMode) grün, Zeilen in `docs/test-runs.jsonl` (R4). `repo.yaml:verify` grün.
2. Autoplay `-seed 0` mit Exit 0 bis `complete`.
3. Windows-Build, `stage-windows.sh` nach `Games\sloplike`, alter Ordner weg. Vorher `cinderreach-save.json` im alten `LocalLow\…\Cinderreach` sichern bzw. bestehen lassen. Nach dem ersten Start erscheint derselbe Held, Shot unter `docs/sloplike/` (Kriterium 3). Shotcheck Startbildschirm und Hauptmenü (Kriterium 4).
4. `scripts/publish-server-image.sh` ausführen und den Digest in `PROGRESS.md` eintragen (Kriterium 6). Installer neu bauen (NGO-Hashes, gleicher Commit wie Image).
5. Commit, `python3 ~/scripts/agent-workspace.py land`. `PROGRESS.md` auf 100 % mit Belegen.
6. Übergabe: Im dotfiles-Goal `dotfiles-sloplike-rename` den Digest unter `Ist-Befunde` nachtragen.

## Risiken

- R1 Bis `dotfiles-sloplike-rename` deployt ist, finden neue Clients den alten Server nicht, weil `LobbyName` wechselt. Deshalb S7.4 und den dotfiles-Deploy direkt hintereinander ausführen.
- R2 Parallele Goals erzeugen Merge-Konflikte über die ~260 Dateien. Deshalb kurz vor dem Start auf `origin/main` rebasen und S1–S7 ohne Pause durchziehen.
- R3 Shader-Rename: Die Server-Subtarget-Shader werden gestrippt. `ServerShaderGuardTests` muss grün bleiben.
