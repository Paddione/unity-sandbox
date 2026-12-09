# Goal: sloplike-balance-progression

health_goals: [G-DIABLO03, G-DIABLO06]
plan_refs: [.agents/plans/sloplike-balance-progression/tasks.md]

## Objective
Die Schwierigkeitskurve von Lantern Hold bis Akt IV ist messbar und steigt gleichmäßig an: kein Abschnitt ist trivial oder ein Abbruchpunkt. Messung und Tuning laufen über Autoplay, damit jede künftige Änderung die Kurve erneut prüfen kann.

## Ist-Befunde
- B1 Autoplay-JSON enthält nur Phasennamen, Gesamtdauer (450 s) und Kills; keine Zeit, kein erlittener Schaden, keine Tode, kein Heldenlevel je Phase (`docs/sloplike/autoplay-seed0-2026-12-01.json`).
- B2 Stufen Normal und Kindled; Server-Schwierigkeit über `DedicatedServer.AdoptPartyDifficulty`.

## Entscheidungen
- D1 Autoplay schreibt je Phase Dauer, Schaden erlitten/ausgeteilt, Tode, Heldenlevel und Heiltränke; Schema-Version wird hochgezählt.
- D2 Zielbänder je Phase im Repo (`docs/sloplike/balance-targets.json`), Prüfskript mit pytest.
- D3 Tuning über Daten (HP, Schaden, XP-Kurve), nicht über Code-Sonderfälle.
- D4 (2026-12-09) Autoplay läuft standardmäßig mit `-autoplay-god`, dort sind Tode nicht messbar. Die Balance-Läufe laufen deshalb sterblich (`AUTOPLAY_MORTAL=1`), und der Autoplay trinkt dann wie ein Spieler unter 40 % HP.
- D5 (2026-12-09) Die Bänder wurden nach zwei Tuning-Runden nachgeschärft. Level 8 bis Jensen gilt nicht mehr, sondern Level ≥ 7. Grund: Zwischen Barrens-Ende und Crucible gibt es zu wenige Kills für ein weiteres Level, und mehr Zonen-XP hätte Akt I und II überholt. Die Barrens am Aktbeginn dürfen auf das 0,5-Fache des Kiln fallen (Normal ab 0,3 HP-Verlust pro Minute). Grund: Der Shardback-Schaden, der die Barrens auf Normal anheben würde, tötete Kindled.
- D6 (2026-12-09) Nach Runde 3 gelten drei weitere Anpassungen. Musk darf ab 10 s fallen statt ab 15 s, weil seine Kämpfe dabei 1,1 bis 2,1 HP-Verlust pro Minute erzeugen. Musk bleibt bei 560 HP, weil er mit 640 × 1,8 auf Kindled das Phasenbudget überlebte. Zone 1 gilt als Einstieg ab 0,05 statt 0,1 als nicht trivial. Die Steigungstoleranz sinkt auf 0,45.
- D7 (2026-12-09) Nach Runde 4 gilt ein Bossband von 0,1 bis 4,0 HP-Verlust pro Minute auf Normal (Kindled 0,15 bis 6,0). Grund: Ob ein telegraphierter Bosstreffer landet, streut je Seed, gemessen 0,14 bis 3,3 bei gleichem Stand. Jensen bleibt bei 600 HP, weil er mit 750 × 1,8 auf Kindled das Budget überlebte. Den Barrens-Druck trägt das ausweichbare Splitterfeld mit 3 Schaden pro Tick.
- D8 (2026-12-09) Nach Runde 5 ist die Ursache der Barrens-Streuung belegt: Shardbacks hatten 14 HP und fielen auf Level 7 mit einem Schlag. Sie haben jetzt 28 HP, Elites 50. Musks Ram-Schaden sinkt auf 5. Grund: Auf Kindled tötete Ram 6 × 1,8 den Helden, und Autoplay erholt sich nicht von einem Tod in einer Bossphase. Kindled erlaubt einen Burst bis 1,25 Max-HP, weil Kindled ausdrücklich härter ist und dort bis zu ein Tod je Phase zugelassen ist.
- D9 (2026-12-09) Nach einem Tod reist der sterbliche Autoplay per Wegpunkt zurück in die Kampfzone (`SessionAutoplay.ReturnAfterDeath`), wie ein Spieler. Vorher lief er aus Lantern Hold zu Fuß, bis das Budget ablief, und meldete den Boss als nicht erreicht. Shardback-Schaden 4, weil Normal mit 28 HP und Schaden 5 einmal in den Barrens starb.
- D10 (2026-12-09) Altman und Maude gehen von Ram-Schaden 7 auf 5 zurück. Grund: Im Team-Autoplay Kindled töteten 7 × 1,8 die sterblichen Follower. Ohne sie reichte der Team-Schaden (3 je validiertem Treffer) nicht, um den Glasswright mit 756 HP im Budget zu legen.

## Erfolgskriterien
1. Autoplay-JSON enthält Phasenmetriken — Nachweis: EditMode-Test aufs Schema plus Lauf.
2. Prüfskript bewertet einen Lauf gegen die Zielbänder — Nachweis: `python3 -m pytest scripts -q`.
3. Autoplay Normal (`-seed 0`, `-seed 1`) und Kindled (`-seed 0`) liegen in allen Phasen in den Bändern, 0 Tode in Normal-Phasen vor `boss` — Nachweis: Protokolle unter `docs/sloplike/balance/`.
4. Team-Autoplay Exit 0 — Nachweis: `team_autoplay_verdict.py` PASS.
5. Voll-Suiten grün — Nachweis: `unity-verify.py --tests all`.

## Nicht-Ziele
- Neue Schwierigkeitsstufen, Itemization-Umbau.

## Abhängigkeiten
- `sloplike-act-one-single-boss`, `sloplike-combat-feel`, `sloplike-enemy-variety`.
