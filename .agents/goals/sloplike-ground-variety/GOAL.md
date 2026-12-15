# Goal: sloplike-ground-variety

health_goals: none (einmaliger Boden-Art-Pass; Dauerprüfung läuft über die Repo-Ampel R1–R7, das R4-Test-Gate und `LookScorecardScanTests`)
plan_refs: [.agents/plans/sloplike-ground-variety/tasks.md]

## Objective
Die Böden aller sechs Sloplike-Zonen wirken vielfältig statt generisch: Jede Bodenfläche zeigt interne Variation (Patina, Risse, Verfärbungen, Zonen-Motive) plus gestreute Flächen-Patches, sodass keine erkennbare Einzel-Tile-Wiederholung mehr bleibt. Umgesetzt prozedural über die bestehende Blender-Bake-Pipeline, deterministisch und testbar.

## Ist-Befunde
- B1 Jede Zone hat genau eine nahtlose Bodentextur: `art-src/industrial-zones/surfaces.py` backt je Surface ein Albedo/Height/Emission-PNG; `sandbox/Assets/Editor/ZoneSurfaceBuilder.cs` weist sie per Regel-Tabelle zu (z. B. `("Ground","FenMoor",7f)`, `("BarrensFloor","BarrensSand",10f)`) mit world-space Box-UVs auf je einem Primitiv-Boden.
- B2 Die Texturen sind regelmäßige Panel-Muster (Schrauben, Markierungen, Lüftungsschlitze) ohne interne Variation — der Boden liest sich als eine sich wiederholende Fläche.
- B3 `ZoneStencils` (2026-12-14) streut bereits 6 kollisionsfreie Konzernzeichen als Boden-Decals — Muster für deterministische, kollisionsfreie Platzierung inkl. `sandbox/Assets/Tests/EditMode/ZoneStencilsTests.cs`.
- B4 Blender liegt unter `/usr/bin/blender`; Bakes laufen headless (`blender -b -P`), Import via `ZoneSurfaceBuilder.ConfigureTexture`, Metadaten-Gate `scripts/check-meta.py`, Test-Gate `scripts/run-unity-tests.sh` + `unity-verify.py`.
- B5 Screenshot-Nachweis-Pattern: `DiabloShotCheck.Look.cs` (Look-Scorecard-Serie `docs/sloplike/look-scorecard/after/` mit je Wide/Combat/Side je Zone).

## Entscheidungen
- D1 Eigner (2026-12-15): „use ur suggestions" — prozedurale Bodenkomposition (Varianten + Flächen-Decals statt KI-Generierung), alle 6 Zonen, Modus Anlegen + planen + umsetzen.
- D2 Umsetzung rein über die vorhandene Pipeline (surfaces.py/Blender-Bake + Editor-Builder + EditMode-Tests) — konsistent mit allen bisherigen Sloplike-Art-Goals, kein neuer Asset-Workflow. (begründete Eigenentscheidung)

## Erfolgskriterien
1. Jede der 6 Zonen (Hold/Fen als gemeinsames Stahldeck, Ossuary, Kiln, Barrens, Crucible) zeigt im Spiel einen variierten Boden: intern variierte Grundtextur plus je Zone mindestens drei unterschiedliche, gestreute Boden-Patches. — Nachweis: Screenshot-Serie unter `docs/sloplike/ground-variety/` (Look-Shot-Pattern nach B5), je Zone mindestens ein Bodensicht-Frame.
2. Alle neuen Texturen sind headless gebacken und importiert. — Nachweis: `blender -b -P art-src/industrial-zones/surfaces.py` Exit 0, PNGs unter `sandbox/Assets/Art/Zones/Textures/` (Varianten + Patches), `python3 scripts/check-meta.py` grün.
3. Der neue Streu-Builder ist deterministisch, kollisionsfrei und hält Gameplay-Anker (Encounter-, Dune-, Ruin-, Shrine- und Gate-Positionen) frei. — Nachweis: neue EditMode-Tests (Muster `ZoneStencilsTests`) im ungefilterten Volllauf grün; `python3 ~/scripts/unity-verify.py <worktree> --tests all` Exit 0; Zeile in `docs/test-runs.jsonl` mit `failed == 0`.
4. Kein Save-Bruch und keine Gameplay-Regression: Szene wird per Editor-Builder reproduzierbar aufgebaut, Begegnungs- und Layouttests bleiben grün. — Nachweis: Verify-Gate-Szenenverifikation, ungefilterter PlayMode-Volllauf grün.
5. Eigner-Playtest nimmt den Bodeneindruck ab (Geschmack). — Nachweis: Eigner-Abnahme im Anschluss an die Shots (als echte Eigner-Abnahme markiert).

## Nicht-Ziele
- Keine neuen Zonen, Begegnungs- oder Gameplay-Änderungen; keine KI-Bildgenerierung; kein Shader-Rewrite (weiterhin URP/Lit + Box-UVs); keine Perf-Regression (Boden-Patches ohne nennenswerten Draw-Mehraufwand).

## Abhängigkeiten
- Keine.
