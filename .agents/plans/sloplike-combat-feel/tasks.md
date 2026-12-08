---
goal: sloplike-combat-feel
health_goals: [G-DIABLO03, G-DIABLO06]
branch: feature/sloplike-combat-feel
---

# Plan: sloplike-combat-feel

## Lückenanalyse (Ist, 2026-12-08)

| Quelle | Wind-up | Sichtbarer Marker | Lücke |
|---|---|---|---|
| `EnemyAttack` (Husks, Elites, Jensen) | 0,4 s | Squash/Animation | kein Bodenmarker |
| `MoorbrutCombat` (über `EnemyAttack`) | 0,54 s | Animation | kein Bodenmarker |
| `AshLancer` | 0,7 s | Linie | – |
| `CinderThrall` | 0,6 s | Ring | – |
| `RangedCaster`/`DiabloProjectile` | 0,6 s | wachsende Kugel | – |
| `DuneAugur` | 1,0 s | Feld | – |
| `IndustrialRobot` | 1,25 s | Warnung | – |
| `BossController` (Abt) | 0,8 s | `PresentationVfx.BossTelegraph` | – |
| `GlasswrightController`/`ShardLance` | 1,2/0,9 s | Ring/Linie | – |
| `MuskBossController` | 0,7/0,5 s | Linie | – |
| `AltmanBossController`, `MaudeBossController` | 0,6 s | keiner | kein Marker |
| Treffer auf Gegner | – | Flash, Hit-Anim, Zahl, Shake | HitStop nur solo |
| Ausweichen (Shadow Roll, Bog Charge, Veil Step) | – | – | keine I-Frames |

## File Structure
- neu `sandbox/Assets/Scripts/Vfx/AttackTelegraph.cs`: gepoolter Bodenmarker (Ring mit Füllscheibe, Linie), füllt sich über die Wind-up-Dauer.
- neu `sandbox/Assets/Scripts/Combat/TelegraphCatalog.cs`: alle Gegner-Schadensquellen mit Wind-up, `MinWindup = 0.4f`.
- `EnemyAttack.cs`: Ring bei Wind-up-Start.
- `Bosses/AltmanBossController.cs`, `Bosses/MaudeBossController.cs`: Linie im Telegraph-Zustand.
- `EnemyHealth.cs`: `HitReaction` (Animator-Pause 0,06 s Echtzeit + Skalenpuls) im Solo-/Host- und Client-Pfad.
- `PlayerHealth.cs`: `EvadeFor`, I-Frames verwerfen Treffer mit „Ausgewichen“.
- `Classes/ClassKitSkills.cs`, `DiabloSkills.cs`: Dash-Skills geben 0,35 s I-Frames.
- Tests: `EditMode/TelegraphCatalogTests.cs`, `PlayMode/CombatFeelPlayTests.cs`.
- Shotcheck: Posen `telegraph_husk`, `telegraph_ram`, `hit_reaction`, `dodge_evade`.

## Tasks
1. RED-Tests: Katalog vollständig (Quellscan) und ≥ 0,4 s; Husk-Wind-up zeigt Marker; Treffer pausiert Animator auch im Client-Pfad; Ausweichen verwirft Schaden.
2. Umsetzung wie oben, Loc-Key `juice.evaded` DE/EN.
3. Verify: `unity-verify.py --tests all`; Koop-Paar `run-coop-pair.sh`; Windows-Shotcheck + Perf-A/B.
4. `docs/playtest-protocol.md` um Kampfgefühl-Abschnitt ergänzen.
