# Bodenvielfalt (sloplike-ground-variety)

Stand: 2026-12-15 · Branch `feat/sloplike-ground-variety`

Die Böden aller sechs Zonen bestehen nicht mehr aus einer einzigen sich
wiederholenden Panel-Textur. Zwei Schichten brechen die Wiederholung:

1. **Interne Variation der Grundtextur** — `art-src/industrial-zones/surfaces.py`
   backt in jede der fünf Bodenflächen nahtlose Patina-Flecken, Verfärbungen
   und Zonen-Motive: Öl- und Rostspuren auf dem Stahldeck (Hold/Fen),
   Staub und Risse im Krypten-Flagstone, Schwärze und Glut-Risse im
   Basalt, Sandrippen in der Glassbrache, Brand-Sektoren auf dem
   Crucible-Wafer. Alle Muster bleiben periodisch (Wrapped-Lattice-Noise,
   ganzzahlige Frequenzen) und damit nahtlos kachelbar.

2. **Gestreute Flächen-Patches** — 15 neue Decal-Maps (je Zone drei Motive)
   werden pro Zone deterministisch (Seed je Zonenindex) über ein
   Jitter-Grid gestreut (`Scripts/ZoneGroundQuilt.cs`, Editor-Builder
   `Editor/ZoneGroundBuilder.cs`):

   | Zone | Motive |
   | --- | --- |
   | Hold/Fen (Stahldeck) | `DeckStain` (Ölfleck), `DeckRust` (Rostblüte), `DeckScrape` (Farbschabs) |
   | Ossuary | `CryptBone` (Knochenstreu), `CryptAsh` (Aschefleck), `CryptSlab` (gebrochene Platte) |
   | Kiln | `KilnEmber` (Glutrisse, Emission), `KilnChar` (Ruß), `KilnSlagSpill` (Schlacke) |
   | Barrens | `SandShards` (Glasscherben), `SandRipple` (Rippen), `SandDrift` (Staubaufwehung) |
   | Crucible | `WaferScorch` (Brandsektor), `WaferCoolant` (Kühlmittel, Emission), `WaferChips` (Chipstreu) |

   Die Patches sind alpha-blendende URP/Lit-Materialien ohne Z-Write in
   Deckhöhe 0,024 m wie die `ZoneStencils`-Werbeflächen. Pro Zone entsteht
   **ein** kombiniertes Quad-Mesh mit einem Submesh je Motiv — der ganze
   Boden-Look kostet drei Draw-Calls je Zone, ohne Collider. Platzierung
   filtert gegen alle Collider (Pillar, Sarkophage, Domen, Gates,
   Randmauern) und hält Werbung, Schreine, Stadtzentrum, Dünen und Spires
   frei (`KeepClearPoints`).

## Reproduzieren

- Texturen: `blender -b -P art-src/industrial-zones/surfaces.py` (PNGs unter
  `sandbox/Assets/Art/Zones/Textures/`, deterministisch geseedet).
- Materialien + Szene: `bash scripts/run-unity-build.sh SandboxBuilder.BuildDiabloZone
  "Saved Assets/Scenes/DiabloZone.unity" 2400` — importiert Maps, streut die
  Quilts und speichert die Szene.
- Tests: `PLATFORMS=EditMode TEST_FILTER=ZoneGroundTests bash scripts/run-unity-tests.sh`
  (`ZoneGroundTests` pinnt Determinismus, Kollisionsfreiheit, Anker-Abstand
  und dass jede gespeicherte Quad exakt einem Seed-Kandidaten entspricht).

## Belege

- Zonen-Shots: `after/` (Look-Shot-Pattern, je Zone Wide/Combat/Side).
- Patch-Closeups: `patches/` (`-patch-shots`, je Zone ein Frame je Motiv).
  Sichtbarkeitsnachweis numerisch: Bildzentrum vs. Bodenring über alle
  Motive — Zentrum durchgehend dunkler (z. B. Fen_0 0,263 vs. 0,316), wärmer
  (25–30 % vs. 11–16 % Warmanteil) und gesättigter; DeckScrape-Streifen
  ×12,8 Helligkeitssignal im Zentrum. Der Layer rendert.
- Test-Läufe: `docs/test-runs.jsonl` (ungefilterte Vollläufe: EditMode
  940/940, PlayMode 568/568, Verify-Gate Exit 0 auf dem Worktree).
- `-patch-shots` bleibt als Shotcheck-Modus erhalten (Debug-Familie in
  `DiabloShotCheck`).
