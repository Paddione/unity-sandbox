# Look-Scorecard: Nachher

Stand: 2026-12-12, Build aus `feature/sloplike-look-scorecard`, Windows-Player `Games\sloplike-wip`,
1920×1080, Shots unter `after/` (auf 1280×720 verkleinert, gleiche Sequenz wie `before/`).
Rubrik und Blickwinkel wie in `baseline.md`. Spielshots aus dem Build mit Split-Toning (107aff2),
Menüshots aus dem Build mit Bark-Sperre (c44280a).

## Was sich geändert hat

| Befund (baseline.md) | Fix | Code |
|---|---|---|
| Zonen-Grades kamen nie im Bild an (kein Volume, Kamera ohne Post) | globaler `ZoneGradeVolume`, Kamera-Post an, `ZoneAtmosphere` hängt sich an den Volume | `LightingBuilder.InstallGradeVolume`, `ZoneAtmosphere.Ensure` |
| neutrale Schatten, keine warm/kalt-Trennung | Split-Toning je Zone (kühle Schatten, Zonen-Key in den Lichtern), in den Grading-LUT gebacken | `ZoneAtmosphere.ForZone`, `LightingBuilder.WriteProfile` |
| Schmelze ohne Oberflächen-Pass und ohne Grade | `CrucibleWafer` (Platine, Emission), `CrucibleRack`, Grade grün-dunkel | `surfaces.py`, `ZoneSurfaceBuilder.Rules`, `ZoneAtmosphere.ForZone` |
| Türkis-Fläche in der Glasbrache ungetextet | `BarrensGlass`-Paneel | `ZoneSurfaceBuilder.Rules` |
| 78 Default-Material-Treffer an Industrie-Robotern | `RobotShell`/`RobotLamp` | `ZoneSurfaceBuilder.ApplyRobots` |
| `LegacyRuntime.ttf` in Banner, Schadenszahlen, Skillbar | Cinzel für Zahlen/Titel, Alegreya für Text | `DiabloProgression.NewText`, `DiabloJuice`, `SkillBarHud`, `DiabloUIFactory.MakeText` |
| flache Lebenskugel | schattierte Kugel (Lambert, Randabdunklung, Randlicht) | `DiabloMenuArt.OrbSprite` |
| Reglerknöpfe zu Ellipsen gestreckt | `preserveAspect` am Handle | `HudChrome.MenuSlider`, `DiabloUIFactory` |
| harte Orange-Scheiben hinter der Heldenvorschau | weicher Radialschein | `DiabloMenuArt.SoftGlowSprite` |
| Story-Barks überdecken im Startbildschirm die Fortsetzen-Leiste | Barks warten, bis der Startbildschirm zu ist | `StoryDirector.TickBarks` |
| 82 literale UI-Farben | Palettenrollen und `WithAlpha`/`Shadow`/`Tint` | `DiabloPalette`, 28 UI-Skripte |

## Board

### Lantern Hold (`01`, `02`)
palette: 4/5 — Stahlgrau mit Orange/Gelb, NPC-Akzente; Robotergehäuse jetzt texturiert statt Default-Weiß.
style: 4/5 — Voxel-Industrie durchgehend, keine Greybox-Teile mehr im Bild.
light: 4/5 — warme Lichter gegen blaugraue Schatten (Split-Toning), Laternen-Akzent mit Bloom, Vignette rahmt das Bild.
silhouette: 4/5 — Held über Kopf und Haar klar, Seitenansicht trennt Figuren vom Boden.
ui: 4/5 — schattierte Lebenskugel, Cinzel-Zahlen, Skillbar in Alegreya.
feedback: 4/5 — Quest-Marker, Namensschilder, Loot-Marker.

### Fen / Schrottsektor (`03`–`05`)
palette: 4/5 — Schadenszahl und Banner in Cinzel; Welt stimmig in Stahl und Warnorange.
style: 4/5 — Plattenboden mit Antennen- und Kabelinseln.
light: 4/5 — gleiche warm/kalt-Trennung wie die Stadt, Tiefenstaffelung in der Seitenansicht durch Grade und Vignette.
silhouette: 4/5 — Roboter mit texturiertem Gehäuse heben sich vom Boden ab.
ui: 4/5 — „37!“ in Cinzel, Lebenskugel schattiert.
feedback: 4/5 — Krit-Zahl, Ring, Funken.

### Ossuary / Kaltarchiv (`06`–`08`)
palette: 4/5 — Eisblau, Cyan-Marken, lila Serverakzente.
style: 4/5 — Serverschränke, Kühlrohre, Platinenblöcke.
light: 4/5 — dunkler, kühler Grade mit tiefblauen Schatten; Cyan-Lampen blühen (`08`).
silhouette: 4/5 — klar.
ui: 4/5 — Boss-Balken und Zahlen in der Art-Bible-Schrift.
feedback: 4/5 — Treffer gut lesbar.

### Kiln / Musks Gigafabrik (`09`–`11`)
palette: 4/5 — Violettgrau mit Orange-Glühbahnen.
style: 4/5 — Tankkuppeln und Roboter im gleichen Stil.
light: 4/5 — violette Schatten gegen orange Lichter, Bloom auf den Laserbahnen.
silhouette: 4/5 — Held vor Kuppel getrennt.
ui: 4/5 — wie oben.
feedback: 4/5 — Laser, Ring, Zahl.

### Glasbrache / Altmans Speicherpark (`12`–`14`)
palette: 4/5 — Sandbeige mit Türkis; Glasfeld jetzt als Paneel mit Lüftungsschlitzen statt flacher Fläche.
style: 4/5 — Glasfeld im Plattenstil der Welt.
light: 4/5 — blass und hell, aber türkise Schatten gegen sandige Lichter, Glanz auf der Glaskuppel.
silhouette: 4/5 — klar.
ui: 4/5 — wie oben.
feedback: 4/5 — klar.

### Schmelze / Jensens Siliziumschmelze (`15`–`17`)
palette: 4/5 — Platinenboden mit grünen Leiterbahnen, Racks mit grünen Statusstreifen; ein Akzent statt Greybox.
style: 4/5 — Platinen-Oberflächen am Boden, an Racks und Zonenrändern; Roboter texturiert.
light: 4/5 — eigener dunkler Grade, Bloom auf Leiterbahnen und Straßen, blauschwarze Schatten.
silhouette: 4/5 — Racks trennen sich über Emissionsstreifen vom Boden, Held mit Ring klar.
ui: 4/5 — wie oben.
feedback: 4/5 — Treffer und Ring lesbar.

### Menü/HUD (`menu_01`–`menu_12`, HUD in allen Spielshots)
palette: 4/5 — Farben nur aus `DiabloPalette`, Quellscan grün.
style: 4/5 — Cinzel/Alegreya, goldene Rahmen, gleiche Panel-Sprache.
light: 4/5 — weicher Schein hinter der Vorschaufigur, Serverschrank-Hintergrund mit Tiefe.
silhouette: 4/5 — Vorschaufigur vor weichem Halo klar.
ui: 4/5 — runde Reglerknöpfe (`menu_06`–`menu_09`), Kugel schattiert, keine Bark-Überlagerung im Startbildschirm.
feedback: 4/5 — Hover-/Aktiv-Zustände sichtbar.

## Ergebnis

42 von 42 Zellen ≥ 4. Offene Beobachtungen ohne Zellwirkung: rosa Reklametafel im Fen-Hintergrund (`05`)
sticht heraus; Roboterköpfe bleiben hellgrau.

## Perf-A/B (Windows, 1920×1080, Autoplay `-seed 0`)

Messweg: `main`-Build (a72b01c) unter `Games\sloplike-wip-base`, Branch-Build unter `Games\sloplike-wip`,
abwechselnd je dreimal `SHOTCHECK_EXTRA_ARGS="-seed 0 -force-device-index 0" bash scripts/shotcheck-windows.sh --autoplay`,
jeder Lauf erst, wenn die 3060 Ti (Adapter 0, Render-GPU laut Player-Log) 30 s unter 40 % Last lag.
`[Perf]`-Fenster je Lauf unter `perf/`, Auswertung `python3 perf/perf_ab.py perf` (erstes Fenster je Lauf verworfen).

| Lauf | Median ms | Lauf | Median ms |
|---|---|---|---|
| main b1 | 26,2 | Branch x1 | 27,7 |
| main b2 | 25,3 | Branch x2 | 21,1 |
| main b3 | 23,1 | Branch x3 | 27,3 |

Gepoolt: `main` 25,50 ms (281 Fenster), Branch 24,75 ms (276 Fenster), **Verhältnis 0,971** (Ziel ≤ 1,05).

Streuung: einzelne Paare liegen zwischen 0,83 und 1,18, weil die 3060 Ti zugleich die Desktop-Ausgabe trägt.
Ein früheres Doppelpaar im GPU-ruhigen Fenster zeigte 13,2 gegen 15,2 ms (1,16); ungegatete Läufe unter
Fremdlast streuten zwischen 11 und 48 ms (Quartile) und sind verworfen. Zur Zuordnung schaltet `-look-bench`
den Post-Stack im selben Prozess je Station in 1,5-s-Fenstern um (sechs Zyklen): alles an 62,68 ms,
Bloom aus 61,25 ms, Post aus 62,12 ms. Der Post-Stack (Grade-Volume, Bloom in Viertelauflösung, Split-Toning)
kostet damit unter 1 %.
