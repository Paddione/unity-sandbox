# Sloplike Art Bible

Stand 2026-12-12, geschrieben aus dem Ist-Stand nach dem Konzern-Cyberpunk-Umbau (keine neue Stilwahl).
Code-Quelle der Farben: `sandbox/Assets/Scripts/DiabloPalette.cs` (UI) und `Vfx/AbilityPalette.cs`
(Fähigkeiten). Oberflächen: `art-src/industrial-zones/surfaces.py` → `Assets/Art/Zones`.

## Stil in drei Zeilen

1. **Welt:** Konzern-Industrie als Voxel-Klötzchenwelt. Stahlplatten mit Nieten, Warnstreifen, Server, Rohre, Roboter; jede Zone hat eine Signalfarbe auf demselben Plattenbau.
2. **Figuren:** Chibi-Helden mit großem Kopf (KayKit-Rig), Gegner als kantige Industrie-Roboter; Lesbarkeit kommt aus Form und Kontrast, nicht aus Details.
3. **UI:** Gothic-Industrie-Rahmen. Krypta-Violett-Panels, Glutgold-Rand, Blutrot für Leben und Primäraktionen, Cinzel für Titel und Zahlen, Alegreya Sans für Fließtext. Die UI darf altmodisch-feierlich wirken, der Witz liegt im Inhalt.

## Paletten-Rollen (UI)

| Rolle | Farbe | Verwendung |
|---|---|---|
| `Panel`, `MenuPanel`, `HudPanel` | #14101A | alle Flächen |
| `PanelEdge` | #3A2E22 | Rahmen, Ränder |
| `TrimGold`, `TrimGoldSoft`, `GoldBright` | #F2B134 | Rahmen-Akzent, Titel, Fokus |
| `Parchment`, `ParchmentDim` | #E8D9BE | Text |
| `Blood`, `MenuPrimary` | #B31217 / #761A1A | Leben, Primärknopf |
| `LanternEmber`, `EffectEmber` | #F58F2E | Held, Effekte |
| `FenSteel`, `Shield`, `MagicText` | #8CB7E0 / #6E9BF2 | Schild, Magie |
| `Map*` | – | Kartensymbole je Kategorie |

Transparenzen laufen über `DiabloPalette.WithAlpha`, `Shadow` (Schwarz) und `Tint` (Weiß, erhält Sprite-Farben). Literale `new Color(...)` in UI-Skripten bricht `LookScorecardScanTests.UiScripts_UsePaletteInsteadOfLiteralColours`.

## Zonen: Signalfarbe und Licht

Ein kühles Mondlicht als Schlüssellicht (`WorldArtBuilder`, #D1DBFF) für alle Zonen; die Zonenstimmung trägt der globale Grade-Volume `ZoneGradeVolume`, den `ZoneAtmosphere.ForZone` je Zone überblendet (Weißabgleich, Bloom, Vignette, Belichtung).

| Zone | Boden | Signalfarbe | Grade |
|---|---|---|---|
| Lantern Hold / Schrottsektor (Town) | `FenMoor` Stahldeck | Gelb-Orange #DBA55A | warm (+25 K), sanfter Bloom |
| Ossuary / Kaltarchiv | `CryptFlagstone` | Eisblau #B6CDDD | dunkel, kühl, Vignette |
| Kiln / Musks Gigafabrik | `KilnBasalt` mit Glühbahnen | Orange #ED733E | heiß, Bloom auf Laserbahnen |
| Glasbrache / Altmans Speicherpark | `BarrensSand`, `BarrensGlass` | Türkis #4BB6A8 | blass, kalt, hell |
| Schmelze / Jensens Siliziumschmelze | `CrucibleWafer` Platine, `CrucibleRack` | Silizium-Grün #4FE08A | dunkel, grünstichig, starker Bloom |

## Typografie

- Cinzel Bold: Titel, Zahlen (Schaden, Level-up-Banner, Lebenskugel).
- Alegreya Sans: Fließtext, Beschriftungen, HUD-Labels.
- Die Engine-Standardschrift (`LegacyRuntime.ttf`) kommt nur als Fallback in `DiabloUIFactory.LoadFont` vor; `LookScorecardScanTests.Text_NeverUsesTheEngineDefaultFont` prüft das.

## Verboten

- Engine-Default-Material, ungetönte weiße Partikel, sprite-lose weiße HUD-Panels (`LookScorecardScanTests`).
- Greybox-Primitive ohne Oberflächenregel in `ZoneSurfaceBuilder.Rules`.
