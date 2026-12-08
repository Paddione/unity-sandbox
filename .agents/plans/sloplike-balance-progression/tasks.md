---
goal: sloplike-balance-progression
health_goals: [G-DIABLO03, G-DIABLO06]
---
# Plan: sloplike-balance-progression

Ziel: Die Schwierigkeitskurve von Lantern Hold bis Akt IV wird je Phase gemessen, gegen Zielbänder geprüft und über Daten getunt.

## Befunde
- Autoplay läuft immer mit `-autoplay-god` (`scripts/run-autoplay.sh:81`, `SessionAutoplay.TickGod` füllt HP jeden Tick). Tode sind darin nicht messbar.
- Autoplay trinkt nur einmal in `PhaseFlask`. Ein sterblicher Lauf ohne Trank-Logik wäre unfair gegenüber einem Spieler.
- Kein Phasen-Zeitstempel und kein Schaden je Phase im Ergebnis (`AutoplayResult` Schema 1).

## File Structure
- `sandbox/Assets/Scripts/AutoplayResult.cs`: Schema 2, `PhaseMetric`, `phase_metrics`, `RecordPhase`.
- `sandbox/Assets/Scripts/PlayerHealth.cs`: Instanzzähler `DamageTaken`, `Deaths`.
- `sandbox/Assets/Scripts/EnemyHealth.cs`: statischer Zähler `DamageDealt`.
- `sandbox/Assets/Scripts/SessionAutoplay.cs`: Snapshot je erreichter Phase, Burst-Spitze, sterblicher Modus trinkt unter 40 % HP.
- `scripts/run-autoplay.sh`: `AUTOPLAY_MORTAL=1` lässt `-autoplay-god` weg.
- `scripts/balance_check.py`, `scripts/test_balance_check.py`, `docs/sloplike/balance-targets.json`.
- Tests: `Tests/EditMode/AutoplayResultTests.cs` (Schema 2, Delta-Rechnung).
- Tuning: Builder-/Enemy-Daten (HP, Schaden, XP), nur wo ein Lauf außerhalb der Bänder liegt.

## Tasks
1. Schema 2 und Metrik-Delta in `AutoplayResult`; EditMode-Test rot, dann grün (`PLATFORMS=EditMode TEST_FILTER=AutoplayResultTests`).
2. Zähler in `PlayerHealth`/`EnemyHealth`, Snapshot in `SessionAutoplay` an jedem `result.Reach`, Burst-Spitze (max. Schaden in 5 s relativ zu Max-HP), Trank-Logik im sterblichen Modus; `AUTOPLAY_MORTAL` in `run-autoplay.sh`.
3. `balance_check.py` + pytest (`python3 -m pytest scripts -q`).
4. Messläufe sterblich: Normal `-seed 0`, `-seed 1`, Kindled `-seed 0`. Bänder aus Spielersicht festlegen (Dauer, HP-Verlust je Minute steigt über die Akte, Burst < 1,0 Max-HP, 0 Tode vor `boss`), in `balance-targets.json` schreiben.
5. Tunen über Daten, bis alle drei Läufe PASS; Protokolle unter `docs/sloplike/balance/`.
6. Team-Autoplay (`scripts/run-team-autoplay.sh`) PASS, `unity-verify.py --tests all` grün, SLOPLIKE.md, Goal abschließen, `land`.
