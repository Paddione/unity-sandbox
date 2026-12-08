# Goal: sloplike-enemy-variety

health_goals: [G-DIABLO03, G-DIABLO06]
plan_refs: [.agents/plans/sloplike-enemy-variety/tasks.md]

## Objective
Begegnungen verlangen unterschiedliche Antworten: Zonen mischen Gegner mit klar verschiedenen Verhaltensrollen statt überwiegend Nahkampf-Husks. Bestehende Zonen werden umbesetzt, nicht vergrößert.

## Ist-Befunde
- B1 13 Gegnerkomponenten unter `sandbox/Assets/Scripts/Enemies/` (u. a. `AshLancer`, `CinderThrall`, `DuneAugur`, `RangedCaster`, `GlassWard`, `ShardGuard`, `IndustrialRobot`, `BrainrotCreatures`).
- B2 35 zusätzliche Gegnerpaare (8/9/9/9) seit `2578868`, Aggro-Abstände gesperrt durch `WorldEdgeTests`/`LayoutSeedTests`.
- B3 Autoplay `-seed 0`: 146 Husk-Kills in 450 s (`docs/sloplike/autoplay-seed0-2026-12-01.json`).

## Entscheidungen
- D1 Rollenmatrix (Nahkampf, Fernkampf, Ansturm, Beschwörer, Unterstützer/Schild, Elite-Affix) je Zone im Plan; fehlende Rollen werden ergänzt.
- D2 Mindestens drei neue Verhaltensrollen und ein Elite-Affix-System (z. B. schnell, gepanzert, explodierend), auf dem Telegraph-Baustein aus `sloplike-combat-feel`.
- D3 Modelle aus vorhandenen Packs (`robot-art`, KayKit), keine neue Art-Pipeline.

## Erfolgskriterien
1. Jede Kampfzone hat mindestens 4 Verhaltensrollen — Nachweis: EditMode-Test über die Szenenaufstellung.
2. Jede neue Rolle hat einen PlayMode-Test für ihr Kernverhalten, Koop-Sync belegt — Nachweis: Tests grün plus Koop-Paar-Log.
3. Autoplay `-seed 0` und Team-Autoplay Exit 0 — Nachweis: Logs unter `docs/sloplike/`.
4. Windows-Shotcheck je neuer Rolle — Nachweis: `docs/sloplike/enemy-variety/`.
5. Voll-Suiten grün, `WorldEdgeTests` grün — Nachweis: `unity-verify.py --tests all`.

## Nicht-Ziele
- Neue Zonen, neue Bosse, Balance-Feinjustierung.

## Abhängigkeiten
- `sloplike-combat-feel` (Telegraph-Baustein).
