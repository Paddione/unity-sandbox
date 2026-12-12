# Look-Scorecard: Baseline (vorher)

Stand: 2026-12-12, Build aus `feature/sloplike-look-scorecard` (Code von `main` a72b01c plus Shot-Sequenz),
Windows-Player `Games\sloplike-wip`, 1920×1080, Shots unter `before/` (auf 1280×720 verkleinert).
Rubrik: `craft-game-floors/references/visual-scorecard.md`, sechs Achsen je 1–5. Bewertet aus der
Spielkamera (`*_wide`, `*_combat`) und der flachen Seitenansicht (`*_side`); Menü/HUD aus
`menu_*` und dem HUD in allen Spielshots.

Befehle:
`SHOTCHECK_GAME=/mnt/c/Users/PatrickKorczewski/Games/sloplike-wip SHOTCHECK_SIZE=1920x1080 SHOTCHECK_EXTRA_ARGS=-look-shots bash scripts/shotcheck-windows.sh`,
danach dasselbe mit `-menu-shots`.

## Board

### Lantern Hold (`01`, `02`)
palette: 4/5 — Stahlgrau-Boden mit orangen/gelben Warnstreifen, NPC-Akzente lila/grün; einzig die gelbe Kugel am Loot-Marker (`02`) wirkt wie Primitiv-Default.
style: 4/5 — Voxel-Industrie durchgehend, Hero-Chibi passt zur Klötzchenwelt.
light: 3/5 — Schatten kräftig, aber neutral-dunkel; kein warmer Key gegen kühle Füllung, Seitenansicht wirkt flach grau.
silhouette: 4/5 — Held liest sich über Kopf und Haarfarbe klar, auch in der Seitenansicht.
ui: 3/5 — HUD-Panels im Menü-Look, aber Lebenskugel als flache rote Scheibe mit Glanzpunkt, Skillbar-Text in Engine-Standardschrift (`SkillBarHud.cs:132`).
feedback: 4/5 — Quest-Marker, Namensschilder und Loot-Marker sichtbar; kein Kampfbild in der Stadt.

### Fen / Schrottsektor (`03`–`05`)
palette: 3/5 — Welt stimmig, aber Level-up-Banner und Schadenszahlen in `LegacyRuntime.ttf` (Engine-Standardschrift, Instant-Fail-Kandidat der Palettenachse für Text).
style: 4/5 — gleiche Bodenplatten wie die Stadt, Dekor (Antennen, Kabelinseln) trägt den Zonenwechsel.
light: 3/5 — wie Lantern Hold, neutrale Schatten, kaum Tiefenstaffelung.
silhouette: 4/5 — Gegner-Roboter grau-kantig, vom Boden getrennt.
ui: 3/5 — „STUFE 2“ und Werte-Zeile in Standardschrift, sonst wie oben.
feedback: 4/5 — Treffer zeigt Krit-Zahl, Ring und Funken; Level-up mit Banner und Partikeln.

### Ossuary / Kaltarchiv (`06`–`08`)
palette: 4/5 — kühles Blau mit Cyan-Strichmarken, lila Akzente an Servern.
style: 4/5 — Serverschränke und Kühlrohre passen; Boden identisch mit Fen bis auf Streifenfarbe.
light: 3/5 — Ossuary-Grade dunkler mit Vignette, aber Licht bleibt eine flache Richtung ohne Akzentlichter.
silhouette: 4/5 — klar.
ui: 3/5 — Boss-Balken im Menü-Look, Zahlen weiter Standardschrift.
feedback: 4/5 — Treffer gut lesbar.

### Kiln / Musks Gigafabrik (`09`–`11`)
palette: 4/5 — Violettgrau mit Orange, Laserbahnen gelb; stimmig zur Hitze.
style: 4/5 — Tankkuppeln und Roboter im gleichen Voxel-Industrie-Stil.
light: 3/5 — Bloom auf Laserbahnen, sonst neutral; Seitenansicht flach.
silhouette: 4/5 — Held vor Kuppel gut getrennt.
ui: 3/5 — wie oben.
feedback: 4/5 — Laser, Ring und Zahl.

### Glasbrache / Altmans Speicherpark (`12`–`14`)
palette: 3/5 — beige Bodenplatten mit Cyan; die große Türkis-Fläche (`12`, `13`) ist ungetextet und flach, liest sich als Greybox.
style: 3/5 — Platzhalter-Fläche bricht den Platten-Stil.
light: 3/5 — hell und blass, kaum Schattentiefe auf der Türkis-Fläche.
silhouette: 4/5 — klar.
ui: 3/5 — wie oben.
feedback: 4/5 — klar.

### Schmelze / Jensens Siliziumschmelze (`15`–`17`)
palette: 2/5 — Boden ist eine ungetexturierte schwarzblaue Fläche, Racks und Keile sind flach eingefärbte Primitive (`ActFourBuilder.Paint`, keine Regel in `ZoneSurfaceBuilder.Rules`); grüne Straßen als einziger Akzent.
style: 2/5 — Greybox neben texturierten Robotern; einzige Zone ohne Oberflächen-Pass.
light: 2/5 — kein eigener Grade (`ZoneAtmosphere.GradeFor` fällt auf den warmen Fen-Wert zurück), dunkel und flach.
silhouette: 3/5 — Held trennt sich, Racks verschwimmen mit dem Boden.
ui: 3/5 — wie oben.
feedback: 4/5 — Treffer und Ring lesbar.

### Menü/HUD (`menu_01`–`menu_12`, HUD in allen Spielshots)
palette: 4/5 — durchgehend `DiabloPalette` (Krypta-Violett, Glutgold, Blutrot); 82 literale `new Color(` in UI-Skripten bleiben ein Disziplin-Risiko.
style: 4/5 — Cinzel/Alegreya, goldene Rahmen, gleiche Panel-Sprache in Start, Einstellungen, Pause.
light: 4/5 — Menü-Hintergrund mit Serverschränken und Tiefenstaffelung.
silhouette: 4/5 — Vorschaufigur auf Ellipse klar.
ui: 3/5 — Reglerknöpfe zu Ellipsen gestreckt (`menu_06`), Lebenskugel flach, HUD-Zahlen in Standardschrift.
feedback: 4/5 — Hover-/Aktiv-Zustände sichtbar (Tabs, Primärknopf).

## Zellen unter 4 und Ursache

| Fläche | Achse | Ursache | Fix |
|---|---|---|---|
| alle Zonen | light | eine neutrale Richtung, keine warm/kalt-Trennung | Key/Fill je Zone über `ZoneAtmosphere` (Temperatur, Schattenfarbe/Ambient), Akzentlichter |
| alle Zonen + Menü | ui | `LegacyRuntime.ttf` in `DiabloProgression.NewText`, `SkillBarHud`, `DiabloJuice` (Zahlen), `DiabloUIFactory.DefaultFont`; flache Lebenskugel; gestreckte Reglerknöpfe | Cinzel/Alegreya, Kugel mit Rand/Verlauf, Knopf-Seitenverhältnis |
| Fen | palette | Standardschrift im Banner | wie ui |
| Glasbrache | palette, style, light | ungetextete Türkis-Fläche | Oberflächenregel |
| Schmelze | palette, style, light, silhouette | kein Oberflächen-Pass, kein Grade | Oberflächen `CrucibleWafer`/`CrucibleRack`, Regeln, Grade |
