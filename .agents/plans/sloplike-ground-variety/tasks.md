---
goal: sloplike-ground-variety
health_goals: none
branch: feat/sloplike-ground-variety
status: active
---

# Plan: sloplike-ground-variety

## File Structure
- `art-src/industrial-zones/surfaces.py`: Boden-Grundtexturen bekommen interne Variation (Patina, Fleckengradienten, Riss-/Nahtmuster, Farb-Jitter je Kachel); neue Patch-Maps je Zone (je 3 Motive mit Alpharahmen, z. B. Risse/Ölflecken für Deck, Knochenhaufen/Krypt-Schutt, Schlacken-Glut, Glasscherben, Datenpad-Gravur).
- `sandbox/Assets/Art/Zones/Textures/*_Patch*.png` (neu): gebackene Albedo/Height/Alpha-Maps.
- `sandbox/Assets/Editor/ZoneSurfaceBuilder.cs`: Material-Regeln für Patch-Quads (transparent, kein Collider,RenderQueue nach Boden).
- `sandbox/Assets/Editor/ZoneGroundBuilder.cs` (neu): streut je Zone deterministisch (seeded) Patch-Quads auf den Boden — grid-jittered, rotiert/skaliert, hält Gameplay-Anker frei, läuft nach `ZoneSurfaceBuilder.Apply` in der Builder-Pipeline.
- `sandbox/Assets/Tests/EditMode/ZoneGroundTests.cs` (neu): Determinismus (zwei Läufe gleiche Platzierung), Kollisionsfreiheit, Anker-Abstand, je Zone ≥3 unterschiedliche Motive, Material-Zuweisung.
- `docs/sloplike/ground-variety/` (neu): Shots + README.

## Tasks
1. surfaces.py v2: Grundtexturen mit interner Variation backen, Patch-Motive je Zone ergänzen, Blender-Vollauf headless, Sichtprobe der PNGs.
2. `ZoneGroundBuilder` nach ZoneStencils-Muster: Platzierung je Zonen-Extent, Anker-Freiheit, Builder-Hook, Material-Regeln.
3. `ZoneGroundTests` + gefilterter EditMode-Lauf, danach `unity-verify.py <worktree> --tests all` mit Volllauf-Belegen in `docs/test-runs.jsonl`.
4. Look-Shots je Zone (`DiabloShotCheck.Look`-Pattern) unter `docs/sloplike/ground-variety/`, Sichtprüfung, Nachjustieren der Streuparameter.
5. Doku (`SLOPLIKE.md`-Abschnitt, README), PROGRESS auf 100 %, Eigner-Abnahme, `land`.
