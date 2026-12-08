# Progress: sloplike-act-one-single-boss

Prozent: 100 %

## Erledigt
- 2026-12-08: Kriterium 1 — Beleg: `63103dc`; `SandboxBuilder.VerifyDiabloZone` OK mit `[KilnBuilder] Verify: … musk=True`, kein Kilnmother-Körper mehr (`KilnmotherController`, `KilnSectorPattern`, `BurningGround` entfernt); `ActOneSingleBossTests.ActOneGateBoss_IsMusk` und `H4Objective_KillsMusk` grün.
- 2026-12-08: Kriterium 2 — Beleg: `ActOneSingleBossTests.OldSave_H4Open_CompletesOnMuskKill`, `OldSave_KilnmotherSlain_StaysDoneAndActOneComplete`, `OldSave_H4NeverStarted_CatchesUpWhenActOneIsComplete`, `LegacyKilnmotherName_MapsToMusk` grün (keine Save-Migration, Alt-Name über `StoryIds.KillTarget`).
- 2026-12-08: Kriterium 3 — Beleg: Autoplay `-seed 0` auf `46ed374` Exit 0, 0 Exceptions, `actBossKills` `1:Musk:-` …, 36/36 Quests, Phase `actboss` „kills=1 robot=1 car=1“ (`docs/sloplike/act-one-single-boss/autoplay-seed0.{json,log}`).
- 2026-12-08: Kriterium 4 — Beleg: `unity-verify.py --tests all` auf `46ed374` Verdict pass, EditMode 846/846, PlayMode 499/499 (`docs/test-runs.jsonl`); `check-voice-lines` 258 Zeilen, 0 Probleme; `pytest scripts` 82 bestanden; `check-meta` OK.

## Nächste Schritte
- Keine.

## Offene Punkte
- Keine.
