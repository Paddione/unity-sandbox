# Story & Figur: Spec (sloplike-ui-story-figur)

Artboards: Canvas `JHgZfCWrHt6N8P1cdHwR4G`, Seite „Story & Figur“ (Story-Dialog, Ticket-Log, Entscheidung H13, Figurenbogen, Tooltips). Eigner-Freigabe am 2026-12-09 („freigabe erteilt für alles“).

## Bausteine (`HudChrome.Story.cs`)

- `TipCard`/`SetTipRing`: Tooltip-Karte in #14101A, 1 px Bronzekante, 2,5 px Ring. Item-Karten färben den Ring in der Seltenheitsfarbe, Info-Karten in Gold.
- `TipText`, `TipRule`: Kartentexte (Titel in Cinzel, Rest in Alegreya Sans) und eine Trennlinie unter Kopf und Meta-Zeile.
- `ContentCard`, `FlowText`: Inset-Karten, deren Höhe dem Inhalt folgt (für den Ticket-Log).
- `Tag`: kleine Marke ohne Klickfläche (Akt, „bereit zur Abgabe“).
- `Pips`: Rangpunkte als Rich Text, gefüllt gold, leer bronze.

## Panels

| Panel | Umsetzung |
|---|---|
| Story-Dialog | `StoryDialogUI`: 1100×230 über der Fertigkeitsleiste (200 px vom unteren Rand). Initialen-Feld des Sprechers, Sprecher in Cinzel, Fortschritt als Punkte plus „3 / 5“, Text 21 px, Tastenhinweis, Primärknopf „Weiter“ (`AdvanceButton`). Erzählerzeilen ohne Initialen-Feld und kursiv. Koop-Zuhörer: Leiste über dem Panel, Knopf „Ausblenden“. |
| Ticket-Log (J) | `StoryQuestUI`: Stadt-Panel 800×900 mit Scrim, Lead-Zeile, Abschnitte Angebote, Hauptaufgaben, Nebenaufgaben, Erledigt. Offene Aufgaben als Karte `Quest_<id>`: Titel, Akt-Marke, „bereit zur Abgabe“, Verfolgen-Chip `Track_<id>` (44 px), Zusammenfassung, Sektor, Ziele mit ○/✓ und Zählern. Erledigte Aufgaben als einzeilige Liste. Tastenfußzeile J/Esc. |
| Entscheidung H13 | `H13ChoiceUI`: Panel 800×560 mit Warnring und Scrim, kein Schließen-Knopf. Zwei gleich breite Karten mit Folge-Text und 48-px-Knopf (`H13Shatter` Primär, `H13Hold` Gold), Hinweisleiste „endgültig, gilt für die ganze Gruppe“. |
| Figurenbogen (C) | `DiabloCharacterUI`: Menü-Panel 560 breit am rechten Rand, Höhe folgt dem Inhalt. Porträt und Klasse, drei Attribut-Kacheln (`AttrRow/RowSTR|RowVIT|RowFOC`: Wert in Cinzel, Wirkung darunter, Hover-Aufschlüsselung), Vorlage je Stufe, Fertigkeitszeilen 56 px mit Icon, Taste, Name, Rangpunkten, Variantenknopf und Plus-Knopf je 44 px, Variantenzeilen, Detailkarte, Tastenfußzeile. Sortierung 23. Der Quest-Tracker blendet sich aus, solange der Bogen offen ist (wie bei offener Karte). |
| Tooltips | `ItemTooltip` und `InfoTooltip` nutzen `TipCard`: gleiche Fläche wie die Menüs, Titel in Cinzel, Trennlinie, Ring in Seltenheitsfarbe bzw. Gold. Inventar, Schließfach, Händler und Schmied erben das ohne eigene Änderung. |

## Abweichungen von den Artboards

- Initialen statt Porträtbild im Dialog: Für NPCs gibt es keine Porträt-Sprites.
- Der Figurenbogen-Titel bleibt „FIGUR UND FERTIGKEITEN (C)“ (bestehender Katalogtext); die Fußzeile nennt die Taste zusätzlich.
- Die Folge-Texte der H13-Karten nennen nur die Öffnung von Akt IV, die `StoryDirector.BookDecision` bei beiden Wahlen bucht. Weitere Folgen der Wahl stehen nicht auf den Karten.
- Karte und HUD bleiben unverändert (Goal-Entscheidung D1: nur angleichen). Angeglichen wurde der Tracker, der Figurenbogen und Karte nicht mehr überdeckt.

## Tests

- `StoryFigurPanelTests` (EditMode): Dialog mit Initialen, Fortschritt und Primärknopf; Ticket-Log-Karte mit Verfolgen-Chip und Umschalten; H13 mit zwei 48-px-Knöpfen und ohne Schließen; Figurenbogen mit drei Kacheln und 44-px-Knöpfen; Tooltip-Karte mit Ring in Seltenheitsfarbe bzw. Gold.
- `ClassSheetUiTests` folgt dem neuen Pfad `Panel/AttrRow/RowSTR`.
- Shots: `-story-shots` (`DiabloShotCheck.Story.cs`), Vorher/Nachher unter `docs/ui-redesign/story-figur/`.
