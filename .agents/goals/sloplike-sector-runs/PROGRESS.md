# Progress: sloplike-sector-runs

Prozent: 100 %

## Erledigt
- 2026-12-09: Kriterium 1 (Terminal gesperrt/offen) — Beleg: `SectorRunTests.Terminal_IsLockedBeforeTheJensenKill_AndOpensAfter`, `SectorRulesTests.Unlock_NeedsJensenKillOrStickyFlag`.
- 2026-12-09: Kriterium 2 (Teleport, 3 Wellen D5, Skalierung D4, HUD) — Beleg: `SectorRunTests.Run_ThreeScaledWavesWithRolesAffixesAndHud_ThenChestAndNextTier`, `Start_SealsTheArena_ZoneEnemiesNearbyLeave_FarOnesStay`, `SectorRulesTests.Scaling_FollowsD4`/`Waves_*`.
- 2026-12-09: Kriterium 3 (Truhe, Stufe S+1, Abbruch ohne Belohnung) — Beleg: `SectorRunTests.Chest_SpillsTheRolledItems_ThenTheHeroReturnsHome`, `TimeOut_EndsWithoutReward_AndClearsTheWave`, `Death_EndsWithoutReward`, `SectorRulesTests.Chest_*`.
- 2026-12-09: Kriterium 4 (Save v19) — Beleg: `SectorRulesTests.Save_V18MigratesToNoSectorProgress_V19RoundTripKeepsIt`, `NewCampaign_KeepsSectorProgress`.
- 2026-12-09: Kriterium 5 (im Spiel sichtbar) — Beleg: Windows-Shotcheck `-sector-shots`, 7 Shots plus Log unter `docs/sloplike/sector-runs/` (Stufe 5, Kiln-Arena, `sealed=32`, Truhe mit 3 Gegenständen).
- 2026-12-09: Kriterium 6 (keine Regression) — Beleg: `unity-verify.py --tests all` PlayMode 519/519 (`c3c1526`), EditMode 865/865 (`da4bb72`); `KayKitAssets.Verify` Exit 0; `pytest scripts` 89 passed; `check-meta` OK.
- 2026-12-09: Kriterium 7 (Playtest vorbereitet) — Beleg: Abschnitt „Sloplike Sektor-Runs“ in `docs/playtest-protocol.md`; Verdikt ist Eigner-Abnahme.

## Nächste Schritte
- Keine.

## Offene Punkte
- Keine.
