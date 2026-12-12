---
goal: sloplike-boss-signature-fights
health_goals: [G-DIABLO03, G-DIABLO06, G-DIABLO07]
---
# Plan: sloplike-boss-signature-fights

Zwei Signaturen je Boss (Goal D2), Ramm-Basis nur bei Musk (D3), Brain auf der Authority und Fan-out per ClientRpc (D5), Kampfzeilen vertont (D6).

## File Structure
- `sandbox/Assets/Scripts/Bosses/BossSignatures.cs`: `SignatureSpec` (Ring/Kegel/Wand, netzwerkserialisierbar), `SignatureZone` (je Peer gegen den eigenen Helden aufgelöst), `HeroDebuffs` (Verlangsamung, Trank- und Fertigkeitssperre), `BossSignatureRelay` (NetworkBehaviour, Zonen und Visual-Events per ClientRpc), `BossSignatureCatalog` (zehn Einträge, Familie je Mechanik).
- `Enemies/BossController.cs`: Geister-Pilot. Bot-Grind (3 Slams, dann AFK-Fenster mit ×1,5 Schaden), Account-Wechsel in Phase 2 (Teleport auf einen von drei Punkten, zwei Köder aus gebackenen Meshes).
- `Bosses/MuskBossController.cs`: FSD-Rammfahrt (Auto, ab 60 % der Bahn Abdrift um 35°, Tempo ×0,55), Tweet-Salven unter 60 % HP (3 Ringe, Mars-Ping 1,3 s).
- `Bosses/AltmanBossController.cs`: Ramme entfernt. GPU-Hortung (Ring sperrt den Trank 4 s), Speicherriegel-Säulen unter 50 % (je Säule +12 % Größe und +1 Nahkampf).
- `Bosses/MaudeBossController.cs`: Ramme entfernt. „Bitte langsamer“-Felder über 50 % (Tempo ×0,5), Warnschild-Wände unter 50 % (Fertigkeiten gesperrt).
- `Bosses/JensenBossController.cs`: Keynote-Hitzekegel aus drei Rücken-GPUs (Treffer von hinten schalten sie ab), „Je mehr ihr kauft“-Puls als Leviathan (wächst mit erlittenen Treffern, Deckel 9).
- Hooks: `DiabloClickController` (Tempo), `HealingFlask.TryDrink`, `DiabloSkills.CastToward`; Knöpfe in `Balance/BalanceTable.cs`; `TelegraphCatalog` um sechs Zoneneinträge ergänzt, Altman/Maude-Ramme entfernt.
- Builder (`KilnBuilder`, `BarrensBuilder`, `ActFourBuilder`) hängen `BossSignatureRelay` an die Boss-Objekte; Szene neu bauen.
- Barks/Loc: zehn `StoryBarks` plus DE/EN in `LocCatalog.Story.cs`, vertont.
- Tests: `EditMode/BossSignatureCatalogTests.cs`, `PlayMode/BossSignaturePlayTests.cs`, `AltmanMaudePlayTests` angepasst.

## Tasks
1. Infrastruktur und Hooks, Katalogtest. Verify: `unity-verify --tests editmode --filter BossSignatureCatalogTests`.
2. Zehn Signaturen in den Controllern, PlayMode-Tests. Verify: gefilterter PlayMode-Lauf.
3. Builder-Relay, Szene neu bauen (`BuildDiabloZone`, `VerifyDiabloZone`), Build-Metrik.
4. Barks vertonen (`render_voices.py`, `qa_transcribe.py`), `AddressablesSetup.Ensure`, `check-meta`.
5. Balance: Autoplay mortal Normal `-seed 0`/`-seed 1`, Kindled `-seed 0`, `balance_check.py`, JSON nach `docs/sloplike/boss-signatures/`.
6. Koop: Team-Autoplay bis `boss5` (G-DIABLO06), G-DIABLO07.
7. Windows-Shotcheck je Signatur nach `docs/sloplike/boss-signatures/`.
8. Finaler Verify: `python3 ~/scripts/unity-verify.py <worktree> --tests all`, `python3 -m pytest scripts -q`, `python3 scripts/check-meta.py`; PROGRESS, `land`.
