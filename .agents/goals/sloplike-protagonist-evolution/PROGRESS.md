# Progress: sloplike-protagonist-evolution

Prozent: 90 %

## Erledigt
- 2026-11-29: Kriterium 1 (Modelle) — Eigner-Go („looks good“) für `22_normalo_boy_v1.png` (blau) + `23_normalo_girl_v1.png`/`23_normalo_girl_back_v1.png` (pink, Zopf). `NormaloBoy.fbx`/`NormaloGirl.fbx` nach `sandbox/Assets/Art/Characters/` exportiert, `.blend`-Quelle + Builder unter `art-src/hero-boss-redesign/normalo*.py`, `ClassAppearance` (Boy/Girl-Pfade + `LoadArtModel`) und `SandboxBuilder.AddClassAppearance` verdrahtet; Beleg: `check-meta` OK, `KayKitAssets.Verify` Exit 0, EditMode `HeroClassTests;ClassItemTests` 9/9.
- 2026-11-29: Kriterium 3 — Beleg: `HeroClassTests` (jede Waffe/jedes Unique passt, Drops aus allen drei Waffenfamilien, Varianten am Skill), angepasste `PartyGearLevelTests`/`KindledFinaleRewardTests`; Windows-Autoplay mit Combo-Zählern `FenShackle=15,Retribution=6,Shatter=6` (`docs/sloplike/single-hero-autoplay-windows.log`).
- 2026-11-29: Kriterium 4 — Beleg: `SaveMigrationV18Tests` (Rogue-/Fenwalker-/Unbekannt-Fixtures: Kit auf die untere Leiste, `grandfathered`, `spellbookOpen` aus Akt I, Varianten auf `hero`), `CharacterSheetTests.Points_SurviveSaveRoundtrip` (Fireball/Arrow-Ränge bleiben).
- 2026-11-29: Kriterium 5 — Beleg: EditMode 805/805, PlayMode 457/457 (ungefiltert, `docs/test-runs.jsonl`); Windows-Autoplay `-seed 0` auf der RTX 5070 Ti Exit 0, 13 Phasen bis `complete`, 34/34 Quests, Party `hero,fenwalker,lanternbearer`, 131 FPS; Koop-Paar (Xvfb) Host und Client Exit 0, Host mit `complete` und 34/34 Quests.

- 2026-11-29 (Paket `sloplike-boss-forms`): `NormaloBoy.fbx`/`NormaloGirl.fbx` neu exportiert mit Knochen-Skalierung 1 (`normalo_export.py`, `FBX_SCALE_ALL`); vorher standen die Knochen in Unity auf 100, sodass `ClassAppearance.MapSkin` die Teile am Knight-Rig auf Zentimetergröße schrumpfte. Test `BossFormsTests.HeroModels_HaveUnitScaleBones` 2/2.

## Nächste Schritte
- Kriterium 2: Freischaltregel und Gate sind umgesetzt und per EditMode belegt (`SkillUnlocksTests`, `HeroClassTests.SpellbookGateOpensOnceAndFlagsTheMoment`); der PlayMode-Teil ist über `sloplike-spellbook-hud` belegt (`SpellbookHudPlayTests.Bars_HaveTwoRowsWithHudOptics_AndOpeningMomentOpensTheBook`, 100 % gelandet). Eigner-Entscheid 2026-11-29 („freigabe erteilt“): das automatische Öffnen gilt als „Story-Szene“ im Sinne von D3 — keine zusätzliche Dialog-Szene nötig.
- Kriterium 1: Modelle sind drin (Eigner-Go, FBX + Verdrahtung, siehe Erledigt); offen nur noch der Windows-Shot einer neuen Kampagne.

## Offene Punkte
- Eigner-Abnahme 2026-11-29 („abnahme erteilt“): Modelle, Freischaltung und Gate-Umsetzung sind abgenommen; ausstehend nur der technische Beleg.
- Kriterium 1 (Shot): Windows-Shot einer neuen Kampagne mit Normalo-Modell unter `docs/sloplike/` (braucht Windows-Editor). Kriterium 2 per Eigner-Entscheid 2026-11-29 geschlossen.
