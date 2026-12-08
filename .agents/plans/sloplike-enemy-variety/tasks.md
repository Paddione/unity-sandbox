---
goal: sloplike-enemy-variety
health_goals: [G-DIABLO03, G-DIABLO06]
---

# Plan: sloplike-enemy-variety

## Ist (main `eec10cd`)

| Zone | Rollen heute | Anzahl |
|---|---|---|
| 1 Fen | Nahkampf (Husks, Ash Elite, Fen Brute) | 1 |
| 2 Ossuary | Fernkampf (Bone Wardens), Nahkampf (Seeder-Husks) | 2 |
| 3 Kiln | Nahkampf (Thralls), Ansturm (Ash Lancer), Fernkampf (Kiln Wardens), Fläche (Industrieroboter) | 4 |
| 4 Barrens | Schild (Shardbacks), Fernkampf (Dune Augurs) | 2 |
| 5 Crucible | Nahkampf (Silicon Husks, Fan Wardens) | 1 |

## Neue Rollen (D2, mindestens drei plus Affixe)

- **Springer** (`Enemies/Leaper.cs`, Sprung): Landering 0,8 s auf der Heldenposition (`AttackTelegraph.Ring`), Sprung 0,45 s, 3 Schaden im 2,2-m-Kreis, 1,6 s Erholung.
- **Flickerin** (`Enemies/Mender.cs`, Unterstützer): hält 9 m Abstand, heilt alle 4 s den verletztesten Verbündeten im 10-m-Radius um 35 % (0,8-s-Bahn in Grün), Heilung auf Host/Solo über `EnemyHealth.Heal` (NetHP repliziert).
- **Rufer** (`Enemies/Summoner.cs`, Beschwörer): hält 8 m, markiert alle 6 s einen Ring in Violett (0,9 s) und ruft einen schwachen Husk (`HuskModelLibrary.SpawnHusk`, Netz-Spawn wie die Abt-Adds), höchstens 2 lebend, Diener zerfallen mit dem Rufer.
- **Elite-Affixe** (`Enemies/EliteAffix.cs`): Schnell (×1,5 Lauftempo über `EnemyAttack.speedScale`), Gepanzert (−40 % gerichteter Schaden, `IDamageFilter`), Explosiv (Ring 0,8 s nach dem Tod, 3 Schaden in 2,6 m). Zielbalken zeigt das Affix.
- Rollenklassifikator `Enemies/EnemyRoles.cs` (Of, InPlaza); `TelegraphCatalog` um Springer und Explosiv ergänzt.

## Soll-Matrix (Umbesetzung, keine Vergrößerung)

| Zone | Umbesetzung | Rollen danach |
|---|---|---|
| 1 Fen | Pack-Slots 3, 8 → Springer, 11 → Flickerin, 14 → Rufer; Ash Elite Schnell, Fen Brute Gepanzert | Nahkampf, Sprung, Unterstützer, Beschwörer, Elite |
| 2 Ossuary | Pack-Slots 2, 9 → Rufer, 12 → Flickerin; Bone Warden Elites Explosiv/Gepanzert | Fernkampf, Nahkampf, Beschwörer, Unterstützer, Elite |
| 3 Kiln | Kiln Elites Schnell/Gepanzert | Nahkampf, Ansturm, Fernkampf, Fläche, Elite |
| 4 Barrens | Pack-Slots 4, 13 → Springer, 9 → Flickerin (eigene Präfixe); Barrens Elites Gepanzert/Explosiv/Schnell | Schild, Fernkampf, Sprung, Unterstützer, Elite |
| 5 Crucible | Husk 1 → Springer, Husk 5 → Rufer; Fan Wardens Explosiv/Gepanzert | Nahkampf, Sprung, Beschwörer, Elite |

## Aufgaben

1. RED: `EnemyRoleMatrixTests` (Szene `DiabloZone.unity`, je Zone ≥ `EnemyRoles.MinRolesPerZone`), PlayMode `EnemyVarietyPlayTests` (Springer-Landung mit Ring, Flickerin-Heilung, Rufer-Diener und Zerfall, Affixe Panzer/Explosion/Tempo), `TelegraphCatalogTests` bleibt grün.
2. Umsetzung: Rollen-Skripte, `EnemyHealth.Heal`, `EnemyAttack.speedScale`, `AttackTelegraph.Tint`, Builder-Umbesetzung (`EncounterBuilder.Dress`), Loc-Namen und Affix-Präfix im Zielbalken, Autoplay-Zielwahl/Abschlusszeile, Shotcheck-Posen `-enemy-variety-shots`.
3. Szene neu bauen (`SandboxBuilder.BuildDiabloZone`), `VerifyDiabloZone`.
4. Verify: `unity-verify.py --tests all` (inkl. `WorldEdgeTests`, `LayoutSeedTests`), Autoplay `-seed 0`, Team-Autoplay (`COOP_SERVER=1 COOP_CLIENTS=2`), Koop-Paar mit Rollen-Zählern im Client-Log, Windows-Shotcheck je Rolle nach `docs/sloplike/enemy-variety/`.
5. Abschluss: PROGRESS 100 %, SLOPLIKE.md, Goal/Plan entfernen, `land`.
