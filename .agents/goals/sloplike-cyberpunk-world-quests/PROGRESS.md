# Progress: sloplike-cyberpunk-world-quests

Prozent: 100 %

## Erledigt
- 2026-12-01: Kriterium 1 (`docs/story-bible.md` mit vollständigem Konzern-Cyberpunk-Glossar für Figuren, Zonen, Gegner, Items und Tonregeln aktualisiert) — Beleg: Commit `e6698e4`.
- 2026-12-01: Kriterium 2 (alle 36 Quests in `LocCatalog.Story.cs` sowie `LocCatalog.Names.cs`, `LocCatalog.Name.cs`, `LocCatalog.Class.cs`, `LocCatalog.Item.cs`, `LocCatalog.Unique.cs`, `LocCatalog.Skill.cs`, `LocCatalog.Shrine.cs`, `LocCatalog.Smith.cs`, `LocCatalog.Vendor.cs`, `LocCatalog.Hud.cs`, `LocCatalog.Menu.cs`, `LocCatalog.Map.cs`, `LocCatalog.Stash.cs`, `LocCatalog.Waypoint.cs`, `LocCatalog.Gate.cs`, `LocCatalog.Spellbook.cs`, `LocCatalog.Affix.cs`, `LocCatalog.Inv.cs`, `LocCatalog.Loot.cs`, `LocCatalog.Reward.cs`, `LocCatalog.Session.cs`, `LocCatalog.Char.cs`, `LocCatalog.Key.cs`, `LocCatalog.Settings.cs`, `LocCatalog.StatBreakdown.cs`, `LocCatalog.ActFour.cs` in DE + EN umgestellt, inkl. `NameAliases` für Scene-/Save-Kompatibilität) — Beleg: Commit `e6698e4`, `python3 scripts/check-quest-coverage.py` (`uncovered entries: 0`), `python3 scripts/check-voice-lines.py` (`260/0`).
- 2026-12-01: Kriterium 3 (`docs/quest-inventory.json` und `docs/quest-inventory.md` regeneriert) — Beleg: `python3 scripts/quest_inventory.py --check` Exit 0.
- 2026-12-01: Kriterium 4 (alle Repo- und Unity-Tests grün inkl. R4-Beleg in `docs/test-runs.jsonl`) — Beleg: `python3 -m pytest scripts -q` (79 passed), `python3 scripts/check-meta.py` (OK), EditMode 845/845 (`c5838dd`), PlayMode 503/503 (`e6698e4`).

## Nächste Schritte
- Keine.

## Offene Punkte
- Keine.
