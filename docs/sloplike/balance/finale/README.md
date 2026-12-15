# Finale-Abstimmung boss4/boss5 (sloplike-run-review-polish K5)

Sterbliche Autoplay-Läufe, je `AUTOPLAY_MORTAL=1 bash scripts/run-autoplay.sh <out> -seed N [-difficulty Kindled]`, geprüft mit `scripts/balance_check.py` gegen `docs/sloplike/balance-targets.json`. Normal 0 = `-seed 0`, Normal 1 = `-seed 1`, Kindled 0 = `-seed 0 -difficulty Kindled`. Jede Phase führt seit bf2bfa4 zusätzlich `hits_taken`, `attacks`, `dodges`, `fight_s` und `idle_s` (Kampfsekunden ohne Angriffsbeginn seit 2,5 s).

## Ergebnis

| Lauf | Commit | boss4 HP/min | boss5 HP/min | boss4 Kampf / Leerlauf | boss5 Kampf / Leerlauf | Balancecheck |
|---|---|---:|---:|---|---|---|
| [Normal 0 vorher](before/n0.json) | bf2bfa4 | 0,17 | 0,14 | 12 s / 3 s, 2 Treffer, 1 Ausweichen | 11 s / 3 s, 3 Treffer | FAIL (zone4 0,25) |
| [Normal 1 vorher](before/n1.json) | bf2bfa4 | 0,16 | 0,17 | 12 s / 3 s, 2 Treffer | 11 s / 3 s, 3 Treffer | PASS |
| [Kindled 0 vorher](before/k0.json) | bf2bfa4 | 0,93 | 0,80 | 18 s / 3 s | 25 s / 2 s, 1 Tod | PASS |
| [Normal 0 nachher](after/n0.json) | 30cb549 | 0,29 | 0,41 | 16 s / 4 s, 4 Treffer, 1 Ausweichen | 15 s / 3 s, 5 Treffer, 2 Ausweichen | PASS |
| [Normal 1 nachher](after/n1.json) | 30cb549 | 0,27 | 0,32 | 16 s / 4 s, 4 Treffer | 15 s / 2 s, 5 Treffer | PASS |
| [Kindled 0 nachher](after/k0.json) | 30cb549 | 0,95 | 0,54 | 25 s / 5 s | 39 s / 14 s, kein Tod | PASS |

## Befund

Der geringe Druck kam nicht aus langen Angriffspausen: Leerlauf lag bei 2–3 von 11–12 Kampfsekunden. Der Held auf Level 8 beendete beide Kämpfe nach fünf bis acht gegen ihn gerichteten Angriffen. Der Rest der Phase ist Anreise. Eine kürzere Erholung hätte daran wenig geändert.

## Abstimmung (`BalanceTable`)

- Thewes/Maude 420 → 660 HP (`ThewesHP`), Jensen 600 → 850 HP (`JensenHP`). Die versionierte Szene trägt noch die alten Werte; `EnemyHealth.EnsureBaseMaxHP` setzt beim Start den Tabellenwert.
- Maude-Langsamfeld 8 → 12, Sicherheitswand 10 → 12, Jensen-Keynote 7 → 9, Ramp-Basis 3 → 5.

## Zwischenstände

- [after-1](after-1/): nur der Schaden griff, die HP-Werte standen noch in der Szene (boss4 0,22/0,21). Kindled 0 starb zweimal in zone3, einer unveränderten Zone.
- [after-2](after-2/): Tabellen-HP zur Laufzeit (Thewes 600). Normal 0 boss4 0,247.
- [after-3](after-3/), 71f0a69: Thewes 660 HP, Normal 0 boss4 wieder 0,247, weil drei Treffer in 16 s die Rate quantisieren. Danach Langsamfeld 10 → 12.

Bekannte Grenze: Der Bot weicht selten aus (0–2 von 8–19 Angriffen). Ob geringer Schaden bei Menschen auf aktives Ausweichen zurückgeht, misst nur ein Playtest.
