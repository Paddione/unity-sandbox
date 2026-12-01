---
goal: sloplike-cyberpunk-world-quests
health_goals: [G-QUESTCOVER01]
branch: feature/sloplike-cyberpunk-world-quests
---

# Plan: sloplike-cyberpunk-world-quests

## Ziel
Die gesamte Welt-Textschicht von Sloplike (Story-Bibel, 36 Quests, NPCs, Zonen, Gegner, Klassen, Skills, Items, Affixe, Schreine, Schmied, Händler, HUD/Menü/Karte/Truhe/Wegpunkte) in DE und EN konsistent auf industriellen Konzern-Cyberpunk + trockene Tech-/Meme-Satire umstellen. Interne IDs, Save-Struktur, Kampfregeln und Dialog-/Voice-Zeilen (`LocCatalog.Dialog.cs`, `LocCatalog.Intro.cs`, `LocCatalog.Musk.cs`) bleiben unangetastet (Dialoge/Voicelines folgen in `sloplike-cyberpunk-voicelines`).

## Verbindliches Glossar (Auszug)
- **Zonen**: Signalwacht (`Signal Hold`), Schrottsektor (`Scrap Sector`), Sektortor (`Sector Gate`), Kaltarchiv (`Cold Archive`), Musks Gigafabrik (`Musk's Gigafactory`), Altmans Speicherpark (`Altman's Memory Park`), Jensens Siliziumschmelze (`Jensen's Silicon Foundry`), Uplink-Knoten (`Uplink Node`), Overclock-Terminal (`Overclock Terminal`)
- **NPCs**: Otti "Ping" Voss (Feed-Wächterin / Feed Warden), Ilsa "Margin" Krumm (Brokerin / Broker), Jorin "Solder" Hagedorn (Hardware-Modder / Hardware Modder), Merle "Proxy" Sandkamp (GPU-Kurierin / GPU Courier), Compliance-Vogt Dreher, Der Hohle Admin (`The Hollow Admin`), Die Taktmutter (`The Clockmother`), RAM Altman, Maude, Musk, Jensen
- **Gegner (Alt-Set)**: Doomscroller (`Doomscroller`), Schrottbrecher (`Scrap Crusher`), Schlacke-Mech (`Slag Mech`), Archiv-Bot (`Archive Bot`), Akkuknecht (`Battery Thrall`), Hydraulik-Lanzer (`Hydraulic Lancer`), Takt-Schinder (`Clock Enforcer`), Werksschutz-Bot (`Plant Guard Bot`), Wafer-Brecher (`Waferback`), Prompt-Seher (`Prompt Augur`), VRAM-Vogt (`VRAM Warden`), Rack-Pylon (`Rack Pylon`)
- **UI/Systeme**: Ticket-Log (`Ticket Log`), Prompt-Deck (`Prompt Deck`), Übertaktet (`Overclocked`), Stim-Flask (`Stim Flask`), Energy-Shot (`Energy Shot`), Normalo (`Normie`), Sektor-Tank (`Sector Tank`), Feed-Supporterin (`Feed Supporter`), Leaker (`Leaker`)
- **Kompatibilität**: Alle alten englischen Scene-/Internal-Namen kommen in `LocCatalog.NameAliases`, sodass `Loc.Display(...)` und `LootDrop.PrettyName(...)` bruchfrei auflösen.

## Tasks
1. `docs/story-bible.md`: Komplettes Konzern-Cyberpunk-Glossar, NPCs, Zonen, Gegner, Quests (Akt I–IV) und Tonregeln aktualisieren.
2. `LocCatalog.Names.cs` + `LocCatalog.Name.cs` + `LocCatalog.Class.cs` + `LocCatalog.ActFour.cs` (nur Quest-Texte `quest.h20.*`/`quest.h21.*` + Zone): Zonen, Gegner, Klassen, Skills, Schwierigkeit und vollständige `NameAliases` für alle internen Scene-Namen aktualisieren.
3. `LocCatalog.Story.cs`: NPC-Namen/Rollen, Quest-Items, Log-Chrome und alle 36 Quest-Titel, Zusammenfassungen und Ziele (H1–H19, N1–N15) in DE + EN umschreiben.
4. `LocCatalog.Item.cs`, `LocCatalog.Unique.cs`, `LocCatalog.Skill.cs`, `LocCatalog.Shrine.cs`, `LocCatalog.Smith.cs`, `LocCatalog.Vendor.cs`, `LocCatalog.Hud.cs`, `LocCatalog.Menu.cs`, `LocCatalog.Map.cs`, `LocCatalog.Stash.cs`, `LocCatalog.Waypoint.cs`, `LocCatalog.Gate.cs`, `LocCatalog.Spellbook.cs`: Alle Items, Uniques, Skill-Texte und UI-Chrome auf Konzern-Cyberpunk umschreiben.
5. `docs/quest-inventory.json`: Per `python3 scripts/quest_inventory.py --write` regenerieren und mit `--check` prüfen.
6. Betroffene Tests (`LocalizationTests.cs`, `DiabloMenuPolishTests.cs`, `DifficultyTests.cs`, `WaypointTests.cs`, `ItemPresentationTests.cs`, `SpracheTests.cs`) auf die neuen Glossar-Namen aktualisieren.
7. Verifikation: `python3 scripts/loc_lint.py sandbox/Assets/Scripts`, `python3 scripts/quest_inventory.py --check`, `python3 scripts/check-quest-coverage.py`, `python3 scripts/check_no_cinderreach.py`, `python3 -m pytest scripts -q`, `python3 scripts/check-meta.py`, `bash scripts/run-unity-tests.sh` (ungefiltert EditMode + PlayMode → `docs/test-runs.jsonl`).
8. `.agents/goals/sloplike-cyberpunk-world-quests/PROGRESS.md` mit allen Belegen auf `100 %` setzen, `goal-lint.mjs` prüfen, committen und per `agent-workspace.py land` auf `main` landen.
