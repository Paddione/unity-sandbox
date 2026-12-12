# Goal: sloplike-look-scorecard

health_goals: [G-DIABLO03, G-DIABLO05]

plan_refs: [.agents/plans/sloplike-look-scorecard/tasks.md]

## Objective
Sloplike sieht in jeder Spielfläche wie ein fertiges Spiel aus und nicht wie zusammengesetzte Einzelteile. Die sechs Zonen (Lantern Hold, Fen, Ossuary, Kiln, Glasbrache, Schmelze) und die Menü-/HUD-Fläche erreichen auf allen sechs Scorecard-Achsen (Palette, Stil, Licht, Silhouette, UI, Feedback) mindestens 4/5. Die Art Bible beschreibt den heutigen Konzern-Cyberpunk-Stand.

## Ist-Befunde
- B1 `sandbox/Assets/Scripts/DiabloPalette.cs` (46 Farben) beschreibt sich noch als „gothic ashen-fen dark fantasy“, obwohl Welt, Quests und Fähigkeiten seit 2026-12-02 auf Konzern-Cyberpunk umgestellt sind (`.agents/goals/SLOPLIKE.md`).
- B2 URP 17.0.4, Unity 6000.0.85f2; Zonen-Überblendung über `Scripts/ZoneAtmosphere.cs`, Zonen-IDs in `Scripts/Zones/ActProgress.cs` (Town 1 … Crucible 5).
- B3 Shotcheck-Schalter: `-sloplike-shots`, `-town-shots`, `-story-shots`, `-menu-shots`, `-map-shots`, `-sector-shots`, `-locomotion-shots`, `-equipment-shots`, `-charselect-shots`; Ablauf über `scripts/stage-windows.sh` + `scripts/shotcheck-windows.sh` (WIP-Stage `Games\sloplike-wip`).
- B4 Es gibt bisher kein Scorecard-Board unter `docs/`; alle bisherigen Polish-Goals bewerteten einzelne Flächen (UI, Combat-Feel), nicht die Gesamtoptik.

## Entscheidungen
- D1 Eigner (2026-12-12): Abnahme über Messwerte und Shots; ein Eigner-Playtest ist Zusatz, kein Blocker.
- D2 Rubrik ist `craft-game-floors/references/visual-scorecard.md` (sechs Achsen, feste Zeilengrammatik `axis: <score>/5 — <Beleg>`), zuerst ein Baseline-Board vor jeder Änderung.
- D3 Bestehende Entscheidungen (Modelle, Palette-Grundtöne, Menü-Redesign) bleiben; der Fix-Pass behebt nur Zellen unter 4 und nennt Abweichungen. Die Art Bible wird aus dem Ist-Stand geschrieben, kein neuer Stil.
- D4 Der Instant-Fail-Scan (Default-Material, ungefärbte Partikel-`startColor`, weiße/graue HUD-Panels ohne Tönung) wird als EditMode-Test maschinell geprüft.
- D5 Perf-Nachweis nur auf Windows (Autoplay-A/B), Linux-fps nur Hinweis.
- D6 Präzisierung von Kriterium 4 (2026-12-12): Der Quellscan gilt für UI-Skripte (Menü, HUD, Karte, Tooltips; Liste in `LookScorecardScanTests.IsUiScript`) und für konstante Farbliterale. Grund: Die Palette ist laut eigenem Vertrag die Quelle für UI-Farben; Gameplay-VFX-, Gegner- und Weltfarben (u. a. `AttackTelegraph`, `ClassKitSkills`, Builder) gehören zu `AbilityPalette` bzw. den Gegnern und wären ein eigener Umbau ohne Bezug zur Scorecard. Berechnete Farben aus Paletteneingaben (Verläufe in generierter Menü-Art) zählen nicht als Literal.
- D7 Befund beim Baseline-Board (2026-12-12): Szene ohne Volume und Kamera ohne Post-Processing, die Zonen-Grades aus `ZoneAtmosphere.ForZone` kamen nie im Bild an. Fix: globaler `ZoneGradeVolume` (`LightingBuilder.InstallGradeVolume`), Kamera-Post an, `ZoneAtmosphere` hängt sich an den Volume; das kühle Mondlicht als Schlüssellicht bleibt (bestehende Wahl).

## Erfolgskriterien
1. Baseline-Board mit 7 Flächen × 6 Achsen und Windows-Shots liegt vor — Nachweis: `docs/sloplike/look-scorecard/baseline.md` + Shots unter `docs/sloplike/look-scorecard/before/`.
2. Instant-Fail-Scan meldet 0 Treffer in `DiabloZone.unity`, Prefabs und Laufzeit-Fabriken — Nachweis: EditMode-Test `LookScorecardScanTests` grün in `python3 ~/scripts/unity-verify.py <worktree> --tests all`.
3. Alle 42 Zellen ≥ 4/5 mit routengleichen Nachher-Shots — Nachweis: `docs/sloplike/look-scorecard/after.md` + Shots unter `after/` aus `Games\sloplike-wip`.
4. Art Bible beschreibt den Cyberpunk-Stand (`DiabloPalette.cs`-Kopf + `docs/sloplike/look-scorecard/art-bible.md`), keine konstanten Farbliterale in UI-Skripten (D6) — Nachweis: bestehender Palettentest plus neuer Quellscan grün.
5. Keine Perf-Regression — Nachweis: Windows-Autoplay-A/B, Median-Frametime nachher/vorher ≤ 1,05.
6. Repo-Gates grün — Nachweis: `unity-verify.py --tests all`, `python3 -m pytest scripts -q`, `python3 scripts/check-meta.py`, `KayKitAssets.Verify`.

## Nicht-Ziele
- Neue Modelle, Zonen oder Layout-Redesigns von Menü/HUD (abgeschlossen in `sloplike-ui-*`).
- Boss-Mechaniken (`sloplike-boss-signature-fights`), Audio (`sloplike-audio-mix`), Bewegungs-Juice (`sloplike-feel-polish`).

## Abhängigkeiten
- Windows-Player-Stage und Shotcheck auf dem 5070-Ti-Host.
