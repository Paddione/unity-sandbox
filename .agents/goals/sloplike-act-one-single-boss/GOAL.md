# Goal: sloplike-act-one-single-boss

health_goals: [G-DIABLO03, G-DIABLO06]
plan_refs: [.agents/plans/sloplike-act-one-single-boss/tasks.md]

## Objective
Akt I endet mit genau einem Bosskampf gegen Musk, wie es die Story-Bibel vorsieht. Der Kilnmother-Körper verschwindet aus dem Cinder Kiln; Quest-Gate `h4`, Kill-Ziel und Akt-II-Freischaltung hängen an Musk. Bestehende Spielstände laden ohne Bruch.

## Ist-Befunde
- B1 `sandbox/Assets/Editor/KilnBuilder.cs:113` spawnt Musk zusätzlich, `KilnBuilder.cs:204` kommentiert die Kilnmother als "fallback".
- B2 Kill-Ziel `Kilnmother` in `sandbox/Assets/Scripts/Story/StoryModel.cs:58`; Anzeige in `DiabloTargetBar.cs:95`, Name in `LocCatalog.Names.cs:38`.
- B3 Autoplay-Phase `actboss` und Feld `actBossKills` werten den Akt-I-Bosskill aus (`docs/sloplike/autoplay-seed0-2026-12-01.json`).
- B4 Kilnmother-Barks `kilnmother.*` und `name.enemy.kilnmother` sind vertont (`.agents/goals/SLOPLIKE.md`, "Weiter offen ohne Goal").

## Entscheidungen
- D1 Musk erbt Gate-Rolle, Loot-Tier `ActBoss` und Kill-Ziel; Save-Kompatibilität über Alias statt Save-Migration, falls möglich.
- D2 Nicht mehr erreichbare Kilnmother-Barks/Clips werden entfernt, `check-voice-lines` bleibt grün.

## Erfolgskriterien
1. DiabloZone enthält keinen Kilnmother-Körper, Musk ist Gate-Boss für `h4` — Nachweis: `VerifyDiabloZone` plus neue EditMode-Regression.
2. Alter Save mit offenem `h4` und alter Save mit erledigtem Kilnmother-Kill laden korrekt — Nachweis: EditMode-Tests mit beiden Fixtures.
3. Autoplay `-seed 0` Exit 0 mit `actBossKills` = `-`, Phase `actboss` über Musk — Nachweis: Laufprotokoll unter `docs/sloplike/`.
4. Voll-Suiten EditMode/PlayMode grün, `check-voice-lines` 0 fehlend — Nachweis: `unity-verify.py --tests all`, `docs/test-runs.jsonl`.

## Nicht-Ziele
- Neue Musk-Mechaniken oder neue Voicelines.

## Abhängigkeiten
- Keine.
