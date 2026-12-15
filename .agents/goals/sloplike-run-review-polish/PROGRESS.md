# Progress: sloplike-run-review-polish

Prozent: 100 %

## Erledigt
- 2026-12-15: Goal angelegt.
- 2026-12-15: Kriterium 1 (Arenen rotieren). Beleg: f3e3c15, `SectorRules.ArenaIndex(profileSeed, startIndex)`; PlayMode `SectorRunTests.Terminal_DirectAscentAndRepeatedTier_BothVisitAllThreeArenas` (drei direkte Aufstiege und drei Wiederholungen über den Terminalpfad, beide Serien mit allen drei Arenen), EditMode `SectorRulesTests.Arena_StartsAtTheProfileSeedAndAdvancesPerStart`.
- 2026-12-15: Kriterium 2 (Stufen blättern). Beleg: f3e3c15, PlayMode `SectorRunTests.Terminal_PagesBackToTierOne_PreviewButtonAndRunAgree(8|29)`; Windows-Shot `docs/sloplike/run-review-polish/k2-terminal-tier1-best30.jpg` (Bestwert 30, Stufe 1 gewählt, Log `sector terminal first=1 selected=1`).
- 2026-12-15: Kriterium 3 (Heldenvorschau von vorne). Beleg: 91b7268 (Front je Modell gemessen, Drehen per Ziehen), 4344ab5 und 006592f (Ursache: Haarkappe mit KayKit-Kopfmaßen verdeckte das Normalo-Gesicht; Normalo-Kopfmaße, modellierte Haare ausgeblendet); PlayMode `HeroPreviewTests.Preview_ShowsTheFaceForEveryModel_OnOpenAndAfterAHairChange`, EditMode `HeroPreviewFramingTests.FrontYaw_TurnsAnyModelFrontTowardsTheCamera` und `NormaloHair_LeavesTheFaceOpen_ForEveryStyle`; Windows `-charselect-shots` auf 0ed0abd: `PREVIEW_FACING PASS` 6/6 (weiblich, männlich, nicht-binär je beim Öffnen und nach Frisurwechsel, 8–10°), `docs/sloplike/run-review-polish/k3-preview-all-models.jpg`, Vorher-Bild `k3-before-hair-covered-face.jpg`.
- 2026-12-15: Kriterium 4 (Beutezeit). Beleg: 336466f; PlayMode `SectorRunTests.Chest_SpillsTheRolledItems_ThenTheHeroReturnsHome` (solo: keine Rückkehr ohne Knopf), `Coop_ReturnWaitsForEveryMember_AndShowsTheReadiness` (Dreiergruppe: 2/3 bereit bleibt, Abgang des Letzten startet die Reise), `ClientPrompt_ShowsTheGroupReadiness_AndHidesForOutsiders`, `ReturnVote_CountsMembersOnly_AndAllReadyNeedsEveryone`; Windows `-sector-shots` Stufe 30: `k4-loot-phase-tier30.jpg` (12 Gegenstände, Knopf „Zurück nach Lantern Hold“, Log `sector loot state=Looting`), `k4-back-home.jpg`.
- 2026-12-15: Kriterium 5 (Finale). Beleg: bf2bfa4 (Treffer/Angriffe/Ausweichen/Kampf-/Leerlaufzeit je Phase), 71f0a69 und 30cb549 (Abstimmung). Autoplay `AUTOPLAY_MORTAL=1` auf Normal `-seed 0`/`-seed 1` und Kindled `-seed 0` vor (bf2bfa4) und nach (30cb549): Normal boss4 0,17/0,16 → 0,29/0,27, boss5 0,14/0,17 → 0,41/0,32 HP/min; `balance_check.py` PASS für alle drei Nachher-Läufe, Kindled ohne Tod. Dateien und Zwischenstände: `docs/sloplike/balance/finale/README.md`.
- 2026-12-15: Kriterium 6 (Gate und Volllauf). Beleg: `python3 ~/scripts/unity-verify.py <worktree> --tests all` → `verdict: pass` (compile pass, EditMode 950/950, PlayMode 582/582) auf d79eb68; Zeilen in `docs/test-runs.jsonl` mit `filter: ""`, `failed: 0`; `agent-workspace.py verify` grün (KayKitAssets.Verify, `pytest scripts`, `check-meta.py`); `docs/sloplike/run-review.md` trägt je Abschnitt `**Status.** umgesetzt (<sha>)`, `SLOPLIKE.md` vermerkt die Umsetzung.

## Entscheidungen während der Umsetzung
- K3: Die Vorschau war nicht falsch gedreht (Fuß-Zeh-Messung 8–10° zur Kamera). Das Gesicht lag unter der Haarkappe. Die Ausrichtung wird trotzdem je Modell gemessen.
- K5: Die Review-Hypothese „lange Angriffspausen“ traf nicht zu (Leerlauf 2–3 von 11–12 Kampfsekunden). Abgestimmt wurden Kampfdauer und Signaturschaden statt Erholungszeiten.

## Nächste Schritte
- Keine.

## Offene Punkte
- Keine.
