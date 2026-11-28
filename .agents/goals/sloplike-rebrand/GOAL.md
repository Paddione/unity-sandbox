# Goal: sloplike-rebrand

health_probe: {"id":"G-SLOPLIKE01","title":"Keine Cinderreach-Reste in unity-sandbox","cmd":"python3 ~/unity-sandbox/scripts/check_no_cinderreach.py --count","target":0}

plan_refs: [.agents/plans/sloplike-rebrand/tasks.md]

## Objective
Das Spiel heißt überall „Sloplike“, für Spieler wie für Entwickler. Das gilt für Fenster- und Produktname, Startbildschirm, Menüs, Spieltexte (DE/EN), Weltname, Build-Ausgabe, Installer, Server-Image, Shader, Assets, Klassen, Skripte, Doku und aktive Goals. Bestehende Spieler behalten beim ersten Start ihren Helden und ihre Einstellungen. Nur unveränderliche Belege nennen noch „Cinderreach“.

## Ist-Befunde
- B1 `git grep -c -i cinderreach | awk -F: '{s+=$2}END{print s}'` ergibt 1437 Zeilen. `git ls-files | grep -ic cinderreach` ergibt 46 Dateinamen. Unter `sandbox/Assets` sind 263 Dateien betroffen. Schwerpunkte sind Tests (95), Localization (34), Net (15) und Story (14).
- B2 Spielersichtbar sind `ProjectSettings.asset` Zeile 16 `productName: Cinderreach` und Zeile 929 `projectName: Cinderreach`. In der Loc stehen `name.region` = „Cinderreach“ (`LocCatalog.Names.cs`), `join.status.serverconnected` (`LocCatalog.Join.cs`) und ein Session-Text „The ash settles over Cinderreach“ (`LocCatalog.Session.cs`). Dazu kommt das Menü-Wappen `MenuArt/CrestCinderreach.png`, das `ClassSelectUI`, `DiabloInventoryUI.Layout`, `SessionComplete` über `DiabloMenuArt.MenuArtSprite("CrestCinderreach")` laden.
- B3 Persistenz: `Save/SaveService.cs:24` `cinderreach-save.json`, `Menu/GameSettings.cs:13` `cinderreach-settings.json`, PlayerPrefs `cinderreach.playerName` (`Net/PlayerAccount.cs:24`) und `cinderreach.smokeId` (`Net/AccountSmoke.cs`). Der Ordner `persistentDataPath` hängt an `productName`, die Umbenennung verschiebt also `LocalLow\…\Cinderreach` → `…\Sloplike`.
- B4 Netz: `RelayJoin.SessionName = "Cinderreach"` und `ServerDirectory.LobbyName = "Cinderreach Server"`. Client und Dedicated Server finden sich über diesen Namen und müssen deshalb gleichzeitig wechseln.
- B5 Bezeichner und Dateien: `Editor/CinderreachHeroArt.cs` mit Asset `AddressableAssets/CinderreachHeroArt.asset`, das auch in `AddressableAssetsData/AssetGroups/game-content.asset` steht. Außerdem `Editor/CinderreachAssetAudit.cs` und drei Shader `Art/SkillVfx/Shaders/Cinderreach_*.shader` mit den Namen `Cinderreach/VFX/*`, die `Editor/ClassAbilityVfxBuilder.cs:20-21` referenziert.
- B6 Build und Deploy: `SandboxBuilder.cs:1413/1441` gibt `builds/cinderreach-windows/cinderreach.exe` und `builds/cinderreach-server/cinderreach-server` aus. Das Image heißt `docker/server/Dockerfile` (`/app/cinderreach-server`), `scripts/publish-server-image.sh` pusht nach `ghcr.io/paddione/cinderreach-server`. Weitere Fundstellen sind `scripts/installer/cinderreach.iss`, `scripts/stage-windows.sh` und `scripts/shotcheck-windows.sh` mit dem Ziel `Games\cinderreach`, außerdem `run-autoplay.sh`, `run-coop-pair.sh`, `run-team-autoplay.sh`, `voice/*`, `loc_*.py` und `quest_inventory.py`.
- B7 Agenten-Doku: `.agents/goals/CINDERREACH.md` ist die Ist-Stand-SSOT und in `AGENTS.md` verlinkt. Aktive Goals mit altem Slug sind `cinderreach-hero-boss-redesign` (50 %) und `cinderreach-questkatalog`. Unter `.agents` liegen 122 Zeilen. Dazu kommen `docs/cinderreach-asset-inventory.{md,tsv}`, `docs/cinderreach-{equipment,inventory}-shots/` und `docs/menu-art/refs/cinderreach-startup-concept.jpg`.
- B8 Das Vorgänger-Goal D2 (2026-11-28) schloss interne Bezeichner aus und wird durch D3 ersetzt.

## Entscheidungen
- D1 (Eigner 2026-11-28) Neuer Titel „Sloplike“.
- D2 (Eigner 2026-11-29) Die Region bzw. Welt heißt ebenfalls „Sloplike“ (`name.region`, Loc-Texte DE/EN).
- D3 (Eigner 2026-11-29, ersetzt altes D2) Alle Referenzen werden umbenannt: Code, Kommentare, Bezeichner, Dateinamen, Assets, Shader, Skripte, Doku und aktive Goal-Slugs. Ein Rollback ist nicht nötig, eine Kompatibilitätsschicht gibt es nur für Spielerdaten (D4).
- D4 (Eigner 2026-11-29) Spielerdaten werden einmalig migriert. Beim ersten Start liest das Spiel `cinderreach-save.json`, `cinderreach-settings.json` und die PlayerPrefs `cinderreach.*` aus dem alten Pfad `…\Cinderreach`, schreibt sie unter `sloplike-*` bzw. `…\Sloplike` und löscht die alten. Der alte Windows-Ordner `Games\cinderreach` wird nach erfolgreichem Stage nach `Games\sloplike` entfernt.
- D5 (Eigner 2026-11-29) Unveränderliche Belege bleiben: `docs/*.jsonl`, `docs/*-run-log.md`, `docs/dev-journal.md`, `docs/decision-log.md`, bestehende Shot-Ordner und Bilddateien sowie die Git-Historie. Sie stehen als Allowlist in `scripts/check_no_cinderreach.py`. Abgeschlossene Goal-Slugs in Code-Kommentaren werden auf `sloplike-*` umgeschrieben.
- D6 (Eigenentscheidung) Klassennamen mit `Diablo*` bleiben. Sie sind nicht Teil dieses Auftrags. Shader-Namen werden `Sloplike/VFX/*` und Asset-GUIDs bleiben erhalten (`git mv` inklusive `.meta`), damit Szenen- und Material-Referenzen halten.
- D7 (Eigenentscheidung) UGS-Projektname im Dashboard und GitHub-Repo-Name `unity-sandbox` bleiben, weil sie außerhalb des Codes liegen und für Spieler unsichtbar sind.

## Erfolgskriterien
1. Außerhalb der Allowlist (D5) findet sich keine Cinderreach-Referenz, weder im Inhalt noch im Dateinamen. Nachweis: `python3 scripts/check_no_cinderreach.py --count` = `0` und pytest `scripts/test_check_no_cinderreach.py` grün.
2. Spielersichtbar steht überall Sloplike. Nachweis: `productName: Sloplike`, und der EditMode-Test `SloplikeBrandingTests` über `LocCatalog` (DE+EN) findet 0 Treffer für „Cinderreach“.
3. Alte Spielerdaten werden übernommen. Nachweis: Der EditMode-Test `LegacyDataMigrationTests` zeigt, dass Save, Settings und PlayerPrefs aus dem alten Namen gelesen, neu geschrieben und alt gelöscht werden. Dazu ein Windows-Lauf mit vorhandenem altem Save, bei dem derselbe Held im Menü erscheint (Shot unter `docs/sloplike/`).
4. Startbildschirm und Hauptmenü zeigen den neuen Titel und das neue Wappen. Nachweis: Windows-Shotcheck aus `Games\sloplike`, Shots unter `docs/sloplike/`.
5. Das Spiel läuft unverändert. Nachweis: EditMode und PlayMode grün (`bash scripts/run-unity-tests.sh`, Zeilen in `docs/test-runs.jsonl`), Autoplay `-seed 0` mit Exit 0 bis `complete`, Build-Metrikzeile in `docs/build-metrics.jsonl` (R2), `python3 scripts/check-meta.py` grün.
6. Das Server-Image `ghcr.io/paddione/cinderreach-server` heißt jetzt `ghcr.io/paddione/sloplike-server` und ist veröffentlicht. Nachweis: Digest aus `scripts/publish-server-image.sh`, in `PROGRESS.md` vermerkt (Übergabe an `dotfiles-sloplike-rename`).

## Nicht-Ziele
- `Diablo*`-Klassen, Repo-Name `unity-sandbox`, UGS-Projektname im Dashboard.
- Umschreiben von Belegen nach D5.
- Neue Story-Inhalte (Goal `sloplike-story-rewrite`).
- Live-Deploy des Servers im devmesh (Goal `dotfiles-sloplike-rename` in `~`).

## Abhängigkeiten
- Keine. Folge-Goal `dotfiles-sloplike-rename` (dotfiles) braucht den Image-Digest aus Kriterium 6.
