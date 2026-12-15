# Progress: sloplike-boss-unique-models

Prozent: 100 %

## Erledigt
- 2026-12-15: Kriterium 1 — Beleg: 25 × `sandbox/Assets/AddressableAssets/GearMeshes/Unique_*.bytes` (1,3k–7,4k Vertices) aus `blender -b -P art-src/industrial-gear/boss_unique_models.py -- export`; `BossUniqueModelTests.EveryPiece_HasAMeshAssetWithItsSlotParts` grün (`213c0f8`).
- 2026-12-15: Kriterium 2 — Beleg: `KayKitAssets.Verify` „Sloplike hero art verified: light outfit and 61 distinct Unique models.“; `BossUniqueModelTests` (Rahmen, Mount, beide Seiten an ihren Knochen) und `HeroEquipmentAppearanceTests` grün.
- 2026-12-15: Kriterium 3 — Beleg: 25 Icons `MenuArt/Unique_*.png` aus den Modellen (`-- icons`), Kontaktbogen `docs/sloplike/boss-unique-models/icons-sheet.png`.
- 2026-12-15: Kriterium 4 — Beleg: Windows-Shotcheck `-boss-unique-shots` (1920×1080), Shots `docs/sloplike/boss-unique-models/shots/` (worn front/back je Boss, Bodendrop, `worn-closeups.png`). Der Ghost-Pilot-Frontshot wird vom Stufenaufstieg-Effekt verdeckt; Rückansicht und Blender-Vorschau `preview/ghost_*.png` zeigen das Set.
- 2026-12-15: Kriterium 5 — Beleg: `unity-verify.py --tests all` verdict pass, EditMode 937/937, PlayMode 568/568 (`4cd3156`, `docs/test-runs.jsonl`); `check-meta.py` exit 0; `pytest scripts` grün.
- 2026-12-15: Kriterium 6 — Beleg: `docs/sloplike/boss-uniques/README.md` (Abschnitt Art), `.agents/goals/SLOPLIKE.md`, Plan `status: completed`; Abschluss per `agent-workspace.py land`.

## Nächste Schritte
- Keine.

## Offene Punkte
- Keine.
