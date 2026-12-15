# Progress: sloplike-boss-uniques

Prozent: 100 %

## Erledigt
- 2026-12-15: Kriterium 1 — Beleg: `BossUniqueCatalogTests` (5×5, eindeutig, 25 verschiedene Mechanik-Tags, DE/EN für Name, Wirkung, Lore, Quelle, Modell je Stück) grün in EditMode 932/932 (`809b813`, `docs/test-runs.jsonl`); Katalog `fe58e63`.
- 2026-12-15: Kriterium 2 — Beleg: `BossUniqueDropTests` (Erstkill garantiert je Held, 10 000 Seed-Würfe bei 35 % ±2 %, MF-Skalierung und 75-%-Deckel, Erstkill je Boss getrennt, Sektor-Pools) und PlayMode `BossKill_DropsAPoolPieceOnTheFloor` grün (`809b813`); Windows-Autoplay `-seed 0` droppte je Boss das Erstkill-Stück: `ghostpilot:afk-farmer musk:cybertruck-plating altman:orb-scanner-grips maude:slow-down-sabatons jensen:keynote-blade` (`artifacts/autoplay-windows.log`).
- 2026-12-15: Kriterium 3 — Beleg: `BossUniqueEffectPlayTests` 25 Wirkungsfälle mit und ohne Stück plus `HostRelay_CooldownCutReachesTheOwner` (Client-Pfad `GearEffectClientRpc` → `TryApplyRelayed`) grün in PlayMode 568/568 (`809b813`). Testklasse abweichend benannt, siehe D5a.
- 2026-12-15: Kriterium 4 — Beleg: 25 × `MenuArt/Unique_*.png` (256 px, Blender `equipment.py -- "Unique_*"`), `EveryPiece_ResolvesItsOwnBakedIcon` (Sprite-Import, Addressables-Auflösung, eigenes Icon je Stück, auch über `BagIcon` in Tasche und Paperdoll, Fix `9a2f132`); Kontaktbogen `docs/sloplike/boss-uniques/icons-sheet.png`.
- 2026-12-15: Kriterium 5 — Beleg: Windows-Shotcheck `-boss-unique-shots` (41 Shots, Exit 0) auf `Games\sloplike-wip`; Auswahl unter `docs/sloplike/boss-uniques/shots/` (Tasche je Boss mit eigenen Icons, Tooltips mit Wirkung, Lore und „Beute von …“, getragenes Set, Bodendrop „Die Lederjacke“), Commit `809b813`.
- 2026-12-15: Kriterium 6 — Beleg: `python3 ~/scripts/unity-verify.py <worktree> --tests all` Exit 0 (compile pass, EditMode 932/932, PlayMode 568/568, ungefiltert in `docs/test-runs.jsonl` für `809b813`); Windows-Autoplay `-seed 0` Exit 0, Phasen bis `boss5`, 0 Exceptions, Quests 39/39; `python3 scripts/check-meta.py` OK; `python3 -m pytest scripts -q` 108 passed.
- 2026-12-15: Kriterium 7 — Beleg: Abschnitt „Boss-Uniques“ in `.agents/goals/SLOPLIKE.md` (Progression, Beute und Wirtschaft) und Eintrag unter „Abgeschlossene Ziele vom 15. Dezember“, Doku `docs/sloplike/boss-uniques/README.md`, Eigner-Abnahme als Abschnitt „Sloplike Boss-Uniques“ in `docs/playtest-protocol.md` markiert; Landung per `agent-workspace.py land` (ff) auf `main`.

## Nächste Schritte
- Keine.

## Offene Punkte
- Keine.
