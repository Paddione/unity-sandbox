# Kampfgefühl: Windows-Perf-A/B (sloplike-combat-feel, Kriterium 4)

Messung: `bash scripts/shotcheck-windows.sh --autoplay`, `SHOTCHECK_SIZE=1920x1080`, WIP-Stage `Games\sloplike-wip`,
abwechselnd main (`2659d80`) und Branch (`bd3389f`), vier Paare am 2026-12-08. Werte aus den `[Perf]`-Fenstern
(erstes Fenster = Ladezeit, verworfen). Die rendernde RTX 5070 Ti lief durchgehend mit ~96 % Fremdlast
(Agent-Modell; `nvidia-smi` alle 15 s, Paare 3–4), daher streut schon main gegen main stark.

| Paar | Lauf main | Lauf Branch | schlechtestes Fenster main/Branch | Median main/Branch | Median Kampf main/Branch |
|---|---|---|---|---|---|
| 1 | phases=15 huskKills=135 bossKills=1 | phases=15 huskKills=148 bossKills=1 | 21.1 / 13.8 (0.65) | 43.0 / 37.5 (0.87) | 42.8 / 34.3 (0.80) |
| 2 | phases=15 huskKills=141 bossKills=1 | phases=15 huskKills=149 bossKills=1 | 17.2 / 17.9 (1.04) | 39.5 / 46.9 (1.19) | 39.5 / 43.3 (1.10) |
| 3 | phases=15 huskKills=147 bossKills=1 | phases=10 huskKills=43 bossKills=0 | 16.3 / 17.8 (1.09) | 53.3 / 24.2 (0.45) | 45.8 / 22.5 (0.49) |
| 4 | phases=15 huskKills=150 bossKills=1 | phases=15 huskKills=130 bossKills=1 | 18.7 / 15.0 (0.80) | 42.3 / 39.2 (0.93) | 35.6 / 33.5 (0.94) |

Paar 3 ist nicht routengleich: Der Branch-Held starb im Ossuary, der Autoplay fand danach nicht zum Abt
(30 Nav-Warps in der Fen, Exit 1). Das ist eine vorbestehende Autoplay-Lücke nach Tod; Linux-Autoplay `-seed 0`/`-seed 1` des Branches siehe `autoplay-seed*.json`.

## Ergebnis (Paare 1, 2, 4, routengleich)

- Median aller Fenster: Branch/main = **0.99** (Schwelle ≥ 0,95) — erfüllt.
- Median der Kampfphasen: 0.94.
- Schlechtestes Fenster: 0.82. Nicht belastbar: main allein streut darin zwischen 16.3 und 21.1 fps (0.77), das schlechteste Fenster ist je Lauf ein einzelnes 5-s-Fenster unter Fremdlast.
- Alle vier Paare inklusive Paar 3: Median 0.83, Kampf 0.82, schlechtestes Fenster 0.88.

Kosten der Neuerung: höchstens zwei additive Decal-Quads (Ring + Füllscheibe, 80 Dreiecke) je laufendem Wind-up,
Pool 32, ein `LateUpdate` über den Pool; Trefferpause und Ausweichen sind reine Skriptlogik ohne Renderkosten.
60-fps-Gate auf diesem Rechner unter Fremdlast weder für main noch Branch erfüllbar (beide ~16–21 fps schlechtestes Fenster).
