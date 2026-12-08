# Progress: sloplike-combat-feel

Prozent: 100 %

## Erledigt
- 2026-12-08: Kriterium 1 (Telegraph ≥ 0,4 s je Angriffsquelle) — Beleg: `39645be`, `TelegraphCatalogTests` (Quellscan über `Scripts/Enemies`, `Scripts/Bosses`, `EnemyAttack.cs`, `DiabloProjectile.cs`; 11 Dateien, 0 Ausnahmen), EditMode 850/850.
- 2026-12-08: Kriterium 2 (Trefferreaktion auch für Koop-Clients) — Beleg: `CombatFeelPlayTests` 5/5 (inkl. Client-Pfad `OnNetHPChanged`), Koop-Paar `docs/sloplike/combat-feel/coop-pair.log` (Client `hitReactions=284 telegraphRings=117`, Host und Client Exit 0).
- 2026-12-08: Kriterium 3 (Windows-Shotcheck) — Beleg: `SHOTCHECK_EXTRA_ARGS=-combat-feel-shots`, Build `bd3389f`, `docs/sloplike/combat-feel/0{1..4}_*.png` (Husk-Ring, Trefferpause, Rammbahn, „Ausgewichen“).
- 2026-12-08: Kriterium 4 (Windows-Perf ≤ 5 % unter Vorwert) — Beleg: `docs/sloplike/combat-feel/perf-ab.md`, vier Paare main `2659d80` gegen Branch `bd3389f`; Median aller `[Perf]`-Fenster über die drei routengleichen Paare 0,99. Schlechtestes Fenster 0,82 unter 96 % GPU-Fremdlast nicht belastbar (main allein streut 0,77), dokumentiert.
- 2026-12-08: Kriterium 5 (Voll-Suiten) — Beleg: `unity-verify.py --tests all` pass (EditMode 850/850, PlayMode 504/504); Autoplay `-seed 0`/`-seed 1` Exit 0, 0 Exceptions, 0 Tode (`docs/sloplike/combat-feel/autoplay-seed*.json`).
- 2026-12-08: Kriterium 6 (Eigner-Playtest-Abschnitt, nicht blockierend) — Beleg: `3fcb2f4`, `docs/playtest-protocol.md` „Sloplike Kampfgefühl“.

## Nächste Schritte
- Keine.

## Offene Punkte
- Keine.
