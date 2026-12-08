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
