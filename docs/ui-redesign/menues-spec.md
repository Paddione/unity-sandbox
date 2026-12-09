# Menü-Redesign: Spezifikation (sloplike-ui-menues)

Quelle: Seite „Menüs“ im Design-Canvas `JHgZfCWrHt6N8P1cdHwR4G`, sieben vom Eigner freigegebene Artboards (Start & Klassenwahl, Figur erstellen, Pause, Einstellungen, Spieler & Konto, Koop, Dialoge). Referenzauflösung 1920×1080 (CanvasScaler match 0.5). Belege: `docs/ui-redesign/menues/before/` (main vor dem Umbau) und `after/` (dieser Stand), beide per Windows-Shotcheck `-menu-shots`.

## Bausteine (`HudChrome.Menu.cs`)

| Baustein | Maß / Regel |
|---|---|
| `MenuPanel` | deckend `MenuPanel` #14101A, 1 px Bronze-Rand plus 3 px Ring (`MenuRing`, gold α .20; Warnung: `MenuWarnRing` blutrot) |
| `MenuHeader` | 64 px, Wappen, Titel Cinzel Bold in Gold, Schließen-X 46 px rechts |
| `MenuButton` | Mindesthöhe 44 px, Arten `Primary` (#761A1A, Rand #A03030), `Plain`, `Dim`, `Gold` (#1F1812, Goldrand), `Danger` |
| `Chip` | Auswahlknopf, aktiv `MenuChipActive` #2B2018 mit Goldrand |
| `Switch` | 78×46 Schiene, Knauf links/rechts, Text AN/AUS |
| `MenuSlider` | Goldfüllung, Prozentzahl rechts |
| `SettingRow` | 60 px, Label links (Alegreya), Hinweis mittig, Regler rechts, Trennlinie `MenuRowLine` |
| `StatusRow` | Inset #0F0C13 mit farbigem Punkt |
| `MenuField` | Inset #0F0C13, Rand `MenuInsetEdge` |
| Schrift | nur Cinzel Bold (`DisplayFont`) und Alegreya Sans (`BodyFont`), kein LegacyRuntime mehr |

## Panels

| Panel | Datei | Größe | Inhalt |
|---|---|---|---|
| Start & Klassenwahl | `ClassSelectUI.Build` | Spalte 1171×972 links, Vorschau 560×912 rechts | Markenzeile mit Konto-Knopf, Klassenkarte 600 px (Figur 380 px, Info, 3 Skillkacheln), roter Start-Knopf 60 px, Fortsetzen (Gold 48 px), Fußzeile mit Schwierigkeit, Koop, Server, Einstellungen, Beenden |
| Figur erstellen | `ClassSelectUI.BuildCustomize` | 1100×820 | Vorschau 400 px links, rechts Chipgruppen Geschlecht/Frisur/Körperbau, 10 Haarfarb-Kreise, Name mit Würfeln, Regelhinweis (rot bei ungültigem Namen) |
| Pause | `PauseMenuUI.Build` | 460×640 | Heldenbanner 68 px, Weiterspielen (Primary, Esc), Inventar (I), Figur (C), Einstellungen, Trenner, Speichern/Hauptmenü, Speichern/Beenden (Dim), Tastenhinweise |
| Einstellungen | `MenuSettingsPanel.Build` | 760×740 | Tabs Ton/Anzeige/Spielgefühl/Beute, Fußzeile Standardwerte (Dim) und Fertig (Primary); dieselbe Klasse dient Start und Pause |
| Spieler & Konto | `AccountPanel.Build` | 560×680 | Anzeigename mit Regel und Speichern (Gold), Konto mit Benutzer/Passwort nebeneinander, Anmelden (Primary) / Konto erstellen, Status-Zeile |
| Koop | `JoinPanel.Build` | 800×580 | Server-Box mit Server beitreten (Primary), Direkt-Box (Adresse, Leiten, Beitreten), Relay-Box (Code in Cinzel, Relay leiten, Per Code beitreten), Status-Zeile |
| Dialog Neustart | `ClassSelectUI.BuildConfirm` | 640×340, Warnrand | Frage mit Klassenname in Akzentfarbe, Folgehinweis, Zurück / Als … starten |
| Dialog Figurwahl | `ClassSelectUI.BuildHeroChoice` | 860×460 | zwei Karten (Konto / dieser PC) mit Porträt, Stufe, Gold, je „Diese behalten“ |
| Legacy-Menüs | `MainMenu`, `PauseMenu` | 560×640, 460×380 | auf dieselben Bausteine umgestellt |

## Abweichungen vom Artboard

- **Eine Klassenkarte statt vier.** Das Artboard zeigt vier Klassen. Das Spiel hat seit dem Einzelhelden-Umbau nur `ClassCatalog.Hero` („Normalo“); neue Klassen wären eine neue Mechanik und sind Nicht-Ziel. Die Kartenreihe ist datengetrieben: bei einer Karte füllt sie die Reihe, bei mehreren teilt sie sie auf.
- **Anzeige-Tab.** Die FPS-Limit-Zeile des Artboards existiert in `GameSettings` nicht. Statt einer neuen Einstellung zeigt der Tab die vorhandenen: Qualität, Auflösung, Vollbild/Fenster, VSync, FPS-Anzeige.
- Klassen-Akzent ist Glut-Orange (`DiabloPalette.ClassAccent`), wie im Artboard.

## Tests

`Tests/PlayMode/MenuRedesignTests.cs`: nur Menü-Schriften und Klickflächen ≥ 44 px in allen fünf Menüklassen; Einstellungen zeigen genau eine Seite je Tab und Schalter schreiben `GameSettings`; Klassenkarte wählt und der rote Knopf startet die gewählte Klasse; Chips und Haarfarben setzen den Entwurf.
