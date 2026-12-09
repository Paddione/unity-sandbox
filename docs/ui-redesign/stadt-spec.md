# Stadt-Panels: Spezifikation (sloplike-ui-stadt)

Quelle: Seite „Stadt“ im Design-Canvas `JHgZfCWrHt6N8P1cdHwR4G`, sechs vom Eigner am 2026-12-09 freigegebene Artboards (Händler, Schmied, Schließfach, Auftragsbrett, Uplink-Knoten, Overclock-Terminal). Dazu kommen die Eigner-Entscheidungen zu Q1 (Filter-Chips planen und umsetzen) und Q2 („Aufgeben“ für Aufträge einführen). Referenzauflösung 1920×1080 (CanvasScaler match 0.5). Belege: `docs/ui-redesign/stadt/before/` (main vor dem Umbau) und `after/` (dieser Stand), beide per Windows-Shotcheck `-town-shots` (`DiabloShotCheck.Town.cs`).

## Bausteine (`HudChrome.Town.cs`, auf `HudChrome.Menu.cs`)

| Baustein | Maß / Regel |
|---|---|
| `TownPanel` | `MenuPanel` mit festgepinntem 64-px-Header und gepolsterter Layout-Spalte (22 px Rand, unten Platz für die Fußzeile) |
| `ItemTile` | quadratische Kachel mit Slot-Rahmen in der Seltenheitsfarbe, Icon und optionaler Zeile `Price` (Preis, Verkaufswert, Material), Goldring bei Auswahl |
| `TileGrid` | `Scroll/Viewport/<Rows>` mit `GridLayoutGroup`, feste Spaltenzahl 8 |
| `FilterBar` | Chips `Filter_All`, `Filter_Weapons`, `Filter_Armor`, `Filter_Consumables`. Regel in `HudChrome.MatchesFilter`: Waffe = `Weapon`, Rüstung = alle tragbaren Nicht-Waffen-Slots, Verbrauch = `Consumable` |
| `CompareCard` | Inset mit Rich-Text-Vergleich gegen das angelegte Teil |
| `StatTile` | Inset mit Beschriftung und Cinzel-Wert (Gold, Material) |
| `ListRow` / `ListScroll` | 48-px-Auswahlzeilen im Chip-Look, gelockt = ausgegraut und inaktiv |
| `KeyFooter` / `FooterClose` | 44-px-Fußzeile mit Tasten-Badges, Schließen-Knopf `SmallButton` unten rechts |

Alle Stadt-Canvases sortieren auf 23: über der Minimap (22), unter Pause (24) und Tooltip (60). Ein Vollbild-Scrim dunkelt die Welt ab. Geschlossene Fenster schalten den Canvas ab.

## Panels

| Panel | Datei | Größe | Inhalt |
|---|---|---|---|
| Händler | `DiabloVendorUI.BuildUI` | Panel 900×960 links, Taschen-Blatt 860×960 rechts | Filter-Chips und Kontostand, Bestand als 8er-Raster (Preis rot, wenn zu teuer), Vergleichskarte, Kaufen-Knopf (Primary) für die Auswahl, „Alle Rares verkaufen“ mit Bestätigung, Statuszeile nur bei Meldung. Taschen-Blatt: Kacheln mit Verkaufswert, Klick verkauft. |
| Schmied | `DiabloSmithUI.BuildUI` | 900×960 mittig | Kacheln Gold, Material, Umbaukosten. Schritt 1 Gegenstand (Kachel mit Material-Ausbeute), Schritt 2 Stat (gelockt nach einem Umbau), Schritt 3 Ersatz mit Spanne. Zerlegen (Danger) und Umbauen (Primary) |
| Schließfach | `DiabloStashUI.BuildUI` | Panel 900×960 links, Taschen-Blatt rechts | Filter-Chips, Zähler, 40 Plätze als 8er-Raster mit leeren Feldern, Vergleichskarte beim Überfahren. Klick nimmt heraus bzw. legt hinein. |
| Auftragsbrett | `DiabloContractUI.Build` | 900×760 | Aktiver Auftrag als Karte oben (Aufgeben / Belohnung abholen), darunter Angebotskarten mit Typ, Ziel, Zone, Gold und Annehmen. Der aktive Auftrag fehlt in der Angebotsliste. |
| Uplink-Knoten | `DiabloWaypointUI.Build` | 600×740 | Hinweiszeile, Liste mit Sigil. Hier = gold, erreichbar = Pfeil, nicht synchronisiert/gesperrt = ausgegraut und inaktiv |
| Overclock-Terminal | `DiabloRiskShrineUI` | 800×580, Warnrand | uGUI statt OnGUI. Zwei gleich breite Deal-Karten (Voll-Repair, Wächter fordern), danach die Karte „Seltener Drop“ oder eine Statuszeile, „Zurücktreten“ (Dim) |

## Neue Funktionen

- **Filter-Chips (Q1):** Händler und Schließfach filtern nach Alles, Waffen, Rüstung, Verbrauch. Der Filter blendet nur aus und ändert keinen Bestand. Ist die Auswahl beim Händler danach unsichtbar, wird sie verworfen.
- **Auswahl, dann kaufen:** Ein Klick auf eine Ware wählt sie aus und füllt die Vergleichskarte. Gekauft wird erst über den Knopf „Für N Gold kaufen“. Das verhindert Fehlkäufe durch Klicks. Verkäufe aus der Tasche bleiben Ein-Klick.
- **Aufträge aufgeben (Q2):** `ContractProgress.TryAbandon` gibt nur einen offenen (`Active`) Auftrag auf. Danach gilt `HasContract = false`, das Ziel-Objekt verschwindet und die Angebote stehen wieder offen. Erledigte und abgeholte Aufträge lassen sich nicht aufgeben, die Belohnung bleibt. Gold fließt dabei nicht.
- **Zerlegen-Knopf:** Der Schmied zerlegt die Auswahl über `SalvageSelected` (vorher nur über die API erreichbar).

## Abweichungen vom Artboard

- **Taschen-Blatt statt bestehendem Inventar.** Das Artboard zeigt rechts das bestehende Inventar. Händler und Schließfach öffnen es nicht mit, weil das eine neue Fensterlogik bräuchte. Stattdessen steht rechts ein eigenes Taschen-Blatt im selben Raster. Es hängt unter `Panel/Columns/BagColumn`, damit Klicks darauf als innen gelten.
- **Schmied mittig.** Seine Tasche liegt im Panel, ein rechtes Blatt entfällt.
- **Schließfach ohne „In die Tasche nehmen“-Knopf.** Klick verschiebt sofort, wie vorher, weil Verschieben nichts kostet.
- **Filter „Schmuck“ entfällt.** Das Spiel hat keinen Ring- oder Amulett-Slot (`ItemSlot`). Das Schließfach nutzt dieselben vier Chips wie der Händler.
- **Uplink-Knoten ohne Akt-Spalte.** `WaypointShrine` kennt nur die Zone, keine Akt-Nummer. Statt der Spalte steht das Sigil.

## Tests

- `Tests/EditMode/TownPanelTests.cs`: Filterregel je Slot, Händler-Filter und aktiver Chip, Auswahl plus Kaufen-Knopf, Schließfach-Filter, geschlossene Fenster ohne Scrim, Zerlegen braucht eine Auswahl, Aufgeben nur bei offenem Auftrag, UI-Aufgeben entfernt das Ziel und zeigt die Angebote wieder.
- `Tests/PlayMode/TownPanelPlayTests.cs`: Auftragsbrett mit Karten, Annehmen, Aufgeben, Bewegungssperre. Overclock-Terminal als uGUI-Panel mit Zurücktreten.
- `DiabloMenuPolishTests.VendorUI_ColumnsAndRowHoldersHaveLayoutGroups` prüft jetzt `LayoutGroup` (Raster statt Liste).
