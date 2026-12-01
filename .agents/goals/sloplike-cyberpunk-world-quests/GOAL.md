# Goal: sloplike-cyberpunk-world-quests

health_goals: [G-QUESTCOVER01]
plan_refs: [.agents/plans/sloplike-cyberpunk-world-quests/tasks.md]

## Objective
Die gesamte Welt-Textschicht von Sloplike — Story-Bibel, alle 36 Quests, NPCs, Zonen, Gegner, Items, Skills, Affixe und UI-Texte — spricht konsistent den neuen industriellen Konzern-Cyberpunk mit trockener Tech-/Meme-Satire in Deutsch und Englisch. Alle verbleibenden mittelalterlichen Alt-Fantasy-Begriffe sind ersetzt, während Quest-IDs, Spielregeln und Spielstände unverändert kompatibel bleiben.

## Ist-Befunde
- B1 `sloplike-industrial-art` (100 %, 2026-12-01) hat die sichtbaren 3D-Assets auf industriellen Konzern-Cyberpunk umgestellt; `docs/story-bible.md` trägt bereits die AI-Satire-Prämisse (Musk, Altman, Maude, Huang, 5070 Ti, Brainrot, „Actually Indians“, SI), enthält aber noch altdeutsche Figuren-/Zonen- und Weltnamen (Laternenwacht, Aschenmoor, Beinhaus, Glutofen, Glasbrache, Ottilie/Ilsabe/Jorin/Merle).
- B2 `sandbox/Assets/Scripts/Localization/LocCatalog.Story.cs` (36 Quests, `docs/quest-inventory.json`), `LocCatalog.Names.cs`, `LocCatalog.Item.cs`, `LocCatalog.Skill.cs`, `LocCatalog.Affix.cs`, `LocCatalog.Shrine.cs`, `LocCatalog.Smith.cs`, `LocCatalog.Contract.cs` sowie UI-Kataloge tragen überwiegend mittelalterliche Begriffe (Fuhrbuch, Laternenwacht, Kurzschwert, Heiltrank, Ofenmutter, Glutmalklinge).
- B3 Bestehende Gates: `python3 scripts/check-quest-coverage.py` (`G-QUESTCOVER01`), `python3 scripts/quest_inventory.py --check`, `python3 scripts/loc_lint.py`, `python3 scripts/check_no_cinderreach.py`, `python3 -m pytest scripts -q`, `bash scripts/run-unity-tests.sh`.

## Entscheidungen
- D1 Komplettpaket für Welt, Quests, Namen, Items, Skills, Affixe und UI-Texte in DE + EN (Eigner-Antwort A1/A3, 2026-12-01).
- D2 Voller industrieller Konzern-Cyberpunk mit trockener Tech-/Meme-Satire; bestehende Satire-Leitplanke aus `docs/story-bible.md` bleibt verbindlich (Eigner-Antwort A2, 2026-12-01).
- D3 Interne Quest-IDs, Item-IDs, Kill-Ziele, Save-Struktur und Kampfregeln bleiben unverändert; Kilnmother-Gate-Boss-Zusammenlegung in Akt I ist ausdrücklich nicht Teil dieses Goals.
- D4 Health-Kopplung über bestehendes `G-QUESTCOVER01` (`scripts/check-quest-coverage.py`).

## Erfolgskriterien
1. `docs/story-bible.md` definiert das vollständige Konzern-Cyberpunk-Glossar (Figuren, Zonen, Gegner, Fraktionen, Items, Tonregeln) ohne mittelalterliche Dorf-/Alt-Fantasy-Reste — Nachweis: Diff und Prüfung von `docs/story-bible.md`.
2. Alle 36 Quests (`LocCatalog.Story.cs`) sowie Zonen, NPCs, Gegner, Klassen, Skills, Items, Affixe, Schreine, Schmied und UI-Texte (`LocCatalog.*.cs`, außer Dialog-/Voice-Dateien in `sloplike-cyberpunk-voicelines`) sind in DE und EN konsistent auf das Memey-Cyberpunk-Theme umgeschrieben — Nachweis: `python3 scripts/loc_lint.py`, `python3 scripts/quest_inventory.py --check`, `python3 scripts/check-quest-coverage.py`, `python3 scripts/check_no_cinderreach.py`.
3. `docs/quest-inventory.json` ist gegen den aktualisierten Katalog regeneriert und konsistent — Nachweis: `python3 scripts/quest_inventory.py --check` Exit 0.
4. Alle Repo- und Unity-Prüfungen sind nach der Umstellung grün (inkl. R4-Beleg in `docs/test-runs.jsonl`) — Nachweis: `python3 -m pytest scripts -q`, `python3 scripts/check-meta.py`, `bash scripts/run-unity-tests.sh` (EditMode + PlayMode `failed == 0`).

## Nicht-Ziele
- Neuvertonung oder Umschreiben der ~260 Dialog- und Bark-Voicelines (eigenes Folge-Goal `sloplike-cyberpunk-voicelines`).
- Änderungen an Kampfregeln, Save-Format oder Zusammenlegung von Kilnmother und Musk in Akt I.

## Abhängigkeiten
- Keine.
