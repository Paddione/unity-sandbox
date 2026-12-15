# Goal: sloplike-boss-unique-models

health_goals: none (einmalige Art-Erweiterung; Dauerprüfung über `SloplikeHeroArt.Verify`, die Unity-Suites und das R4-Test-Gate)
plan_refs: [.agents/plans/sloplike-boss-unique-models/tasks.md]

## Objective
Jedes der 25 Boss-Uniques aus `sloplike-boss-uniques` bekommt ein eigenes, modelliertes 3D-Modell, das am Helden getragen wird und auf den ersten Blick zu Item und Boss passt. Die Icons zeigen dasselbe Modell.

## Ist-Befunde
- B1 Die 25 Stücke tragen prozedurale Platzhalter aus Platten und Quadern (`Classes/HeroGearModels.BossUniques.cs`). Handschuhe, Stiefel und Gürtel nutzen nur die generische `LimbLook`-Form mit einem Akzent-Quader.
- B2 Die Icons (`MenuArt/Unique_*.png`) sind eigene Kompositionen in `art-src/industrial-gear/equipment.py` und zeigen andere Formen als am Helden.
- B3 Montage: Waffe, Rüstung und Helm hängen an Charakterraum-Mounts (`HeroEquipmentAppearance.Mount`, Helm +0,47 y, x/z ×1,85), Handschuhe, Stiefel und Gürtel an Knochen (`wrist.*`, `lowerleg.*`/`foot.*`, `hips`). `SloplikeHeroArt.Verify` verlangt je Unique eigene Geometrie und Material.
- B4 Blender 4.0.2 headless läuft. Für Bosse gibt es eine FBX-Pipeline (`art-src/hero-boss-redesign/boss_export.py`).

## Entscheidungen
- D1 Die Modelle werden in Blender per Skript gebaut (`art-src/industrial-gear/boss_unique_models.py`) und als kompaktes Mesh-Binärformat (`AddressableAssets/GearMeshes/Unique_*.bytes`, Teile mit Untermeshes und Oberflächenwerten) exportiert. Unity baut daraus zur Laufzeit gecachte Meshes. Grund: Die Ausrüstung entsteht bisher vollständig im Code mit eigenem Material-Cache. Das Format vermeidet Importer-, Achsen- und URP-Materialfragen und ist im EditMode prüfbar. (Eigenentscheidung, 2026-12-15)
- D2 Modelliert wird direkt im Montageraum von Unity (y oben, z vorn). Waffe, Rüstung und Helm liefern das Teil `main`, Handschuhe `glove`, Stiefel `shaft` und `shoe`, Gürtel `belt`. (Eigenentscheidung)
- D3 Die Icons werden aus denselben Modellen gerendert, im bisherigen Workbench-Stil mit Boss-Emblem. (Eigenentscheidung: Icon und Modell sollen übereinstimmen)
- D4 Die Bodendrops bleiben beim Icon auf der Beutekugel, wie bei allen Items. (Eigenentscheidung: kein Systemwechsel für eine Itemgruppe)

## Erfolgskriterien
1. Für alle 25 Ids gibt es ein Mesh-Asset mit den Teilen ihres Slots, mindestens 300 Vertices je Modell und Abmessungen im Montagerahmen des Slots. — Nachweis: EditMode `BossUniqueModelTests`.
2. Am Helden erscheint das modellierte Mesh, auch bei Handschuhen, Stiefeln und Gürtel, nicht mehr die Platzhalterform. Die Geometrie ist je Stück verschieden. — Nachweis: `SloplikeHeroArt.Verify` (EditMode-Test), `HeroEquipmentAppearanceTests` und `BossUniqueModelTests` (Limb-Teile hängen an den Knochen).
3. Die Icons sind aus den Modellen gerendert. — Nachweis: Kontaktbogen `docs/sloplike/boss-unique-models/icons-sheet.png`, `BossUniqueCatalogTests` grün.
4. Im Spiel sichtbar und passend sitzend: getragene Sets je Boss vorn und hinten. — Nachweis: Windows-Shotcheck `-boss-unique-shots`, Shots unter `docs/sloplike/boss-unique-models/`.
5. Keine Regression. — Nachweis: `python3 ~/scripts/unity-verify.py <worktree> --tests all` Exit 0 mit ungefiltertem Volllauf in `docs/test-runs.jsonl`, `python3 scripts/check-meta.py` grün.
6. Doku und Abschluss: `SLOPLIKE.md` und `docs/sloplike/boss-uniques/README.md` beschreiben die Modelle, Landung per `land` auf `main`.

## Nicht-Ziele
- 3D-Modelle auf der Beutekugel am Boden
- Neue Modelle für andere Uniques oder Basistypen
- Animierte oder geriggte Teile

## Abhängigkeiten
- Goal `sloplike-boss-uniques` (100 %), Blender 4.0.2 headless, Windows-Stage `Games\sloplike-wip`
