# Sloplike – Questinventar

Quelle für Änderungen an Questregeln ist `StoryCatalog.All` in `sandbox/Assets/Scripts/Story/StoryModel.cs`. Titel, Orte im Auftragstext und Zieltexte stammen aus `LocCatalog.Story.cs`. Nach Änderungen `python3 scripts/quest_inventory.py` ausführen.

Bei den Aktbossen kommt die Freigabe durch `ActBossGate.RequiredQuests` hinzu. Die Karte bestimmt konkrete NPC-, Fund- und Gegnerpositionen aus der laufenden Szene.

## Akt 1

### H1 · Der leere Lieferwagen

Hauptquest · Questgeber Ottilie · Annahme bei Ottilie

- Voraussetzungen: keine
- Questbelohnung: keine
- Ziele und Schauplätze:
  - Den Fahrtenschreiber am Wrack im Schrottsektor sichern
  - Den Schrottbrecher am Frachter ausschalten
- Abschluss: Abgabe bei Ottilie
- Nachträglicher Abschluss über KilnOpen

### H2 · Wer spielt deinen Account, Bro?

Hauptquest · Questgeber Ottilie · Annahme bei Ottilie

- Voraussetzungen: H1 mindestens Done
- Questbelohnung: keine
- Ziele und Schauplätze:
  - Das Kaltarchiv betreten
  - Farm-Bots zerlegen (×4)
  - Den Geister-Piloten ausloggen
- Abschluss: Abgabe bei Ottilie
- Nachträglicher Abschluss über KilnOpen

### H3 · Spaltmaße und Wärmebild

Hauptquest · Questgeber Ottilie · Annahme bei Ottilie

- Voraussetzungen: H2 mindestens Done
- Questbelohnung: keine
- Ziele und Schauplätze:
  - Mit Steve \
  - Musks Gigafabrik betreten
- Abschluss: automatisch nach den Zielen
- Nachträglicher Abschluss über ActOneComplete

### H4 · Ping vom Mars

Hauptquest · Questgeber Ottilie · Annahme automatisch

- Voraussetzungen: H3 mindestens Done
- Questbelohnung: keine
- Ziele und Schauplätze:
  - Musk in seiner Gigafabrik bezwingen
- Abschluss: Abgabe bei Ottilie
- Nachträglicher Abschluss über ActOneComplete

### H5 · Siebenundvierzig Hirntoast-Feeds

Hauptquest · Questgeber Ottilie · Annahme bei Ottilie

- Voraussetzungen: H4 mindestens Done
- Questbelohnung: keine
- Ziele und Schauplätze:
  - Mit Marc \
- Abschluss: Abgabe bei Ottilie

### N1 · Marcs geheimes Pitch-Deck

Nebenquest · Questgeber Ilsabe · Annahme bei Ilsabe

- Voraussetzungen: H1 mindestens Active
- Questbelohnung: 150 Gold
- Ziele und Schauplätze:
  - Marcs Series-B-Pitch-Deck im Schrottsektor bergen
- Abschluss: Abgabe bei Ilsabe

### N2 · Die unbezahlten Maintainer

Nebenquest · Questgeber Ottilie · Annahme bei Ottilie

- Voraussetzungen: H2 mindestens Active
- Questbelohnung: RareHelm
- Ziele und Schauplätze:
  - Git-Commit-Tags im Kaltarchiv auslesen (×3)
- Abschluss: Abgabe bei Ottilie

### N3 · Bühnen-Demo-Rückruf

Nebenquest · Questgeber Jorin · Annahme bei Jorin

- Voraussetzungen: KilnOpen
- Questbelohnung: SmithKit, 50 Gold
- Ziele und Schauplätze:
  - Hydraulik-Lanzer in Musks Gigafabrik ausschalten (×6)
- Abschluss: Abgabe bei Jorin

### H14 · Autopilot-Revision zwei

Hauptquest · Questgeber Ottilie · Annahme bei Ottilie

- Voraussetzungen: H1 mindestens Active
- Questbelohnung: keine
- Ziele und Schauplätze:
  - Telemetrie-Fetzen am zweiten Frachter im Schrottsektor sichern (×2)
  - Den Schrottbrecher am zweiten Frachter ausschalten
- Abschluss: Abgabe bei Ottilie
- Nachträglicher Abschluss über KilnOpen

### H15 · Das gelöschte Benchmark-Board

Hauptquest · Questgeber Ottilie · Annahme bei Ottilie

- Voraussetzungen: H2 mindestens Active
- Questbelohnung: keine
- Ziele und Schauplätze:
  - Benchmark-Scherben im Kaltarchiv bergen (×3)
  - Mit Linus \
- Abschluss: automatisch nach den Zielen
- Nachträglicher Abschluss über KilnOpen

### H16 · Steves zensierter Teardown

Hauptquest · Questgeber Jorin · Annahme bei Jorin

- Voraussetzungen: H3 mindestens Active, KilnOpen
- Questbelohnung: keine
- Ziele und Schauplätze:
  - Steves Teardown-Bericht in Musks Gigafabrik sichern
  - Hydraulik-Lanzer in Musks Gigafabrik ausschalten (×2)
- Abschluss: Abgabe bei Jorin
- Nachträglicher Abschluss über ActOneComplete

### H17 · Das Seed-Round-Term-Sheet

Hauptquest · Questgeber Ottilie · Annahme bei Ottilie

- Voraussetzungen: H4 mindestens Done
- Questbelohnung: keine
- Ziele und Schauplätze:
  - Mit Marc \
  - Mit Linus \
- Abschluss: automatisch nach den Zielen

### N8 · Das gekaufte Prüfsiegel

Nebenquest · Questgeber Ottilie · Annahme bei Ottilie

- Voraussetzungen: H1 mindestens Active
- Questbelohnung: 100 Gold
- Ziele und Schauplätze:
  - Das Gefälligkeits-Prüfsiegel am zweiten Frachter bergen
- Abschluss: Abgabe bei Ottilie

### N9 · Die ewige Diagnose-LED

Nebenquest · Questgeber Ottilie · Annahme bei Ottilie

- Voraussetzungen: H2 mindestens Active
- Questbelohnung: 60 Gold
- Ziele und Schauplätze:
  - Die Diagnose-LED im Kaltarchiv bergen
- Abschluss: Abgabe bei Ottilie

### N10 · Spontane thermische Demontage

Nebenquest · Questgeber Jorin · Annahme bei Jorin

- Voraussetzungen: KilnOpen
- Questbelohnung: 80 Gold
- Ziele und Schauplätze:
  - Akkuknechte in Musks Gigafabrik ausschalten (×4)
- Abschluss: Abgabe bei Jorin

### N11 · Marcs Scalper-Tabelle

Nebenquest · Questgeber Ilsabe · Annahme bei Ilsabe

- Voraussetzungen: H3 mindestens Active, KilnOpen
- Questbelohnung: 120 Gold
- Ziele und Schauplätze:
  - Marcs Scalper-Tabelle in Musks Gigafabrik bergen
- Abschluss: Abgabe bei Ilsabe

## Akt 2

### H6 · Sieben Billionen, null Karten

Hauptquest · Questgeber Merle · Annahme bei Merle

- Voraussetzungen: ActOneComplete
- Questbelohnung: keine
- Ziele und Schauplätze:
  - Altmans Speicherpark betreten
- Abschluss: automatisch nach den Zielen
- Nachträglicher Abschluss über ZoneBossDefeated

### H7 · Menschliche Latenz

Hauptquest · Questgeber Merle · Annahme automatisch

- Voraussetzungen: H6 mindestens Done
- Questbelohnung: keine
- Ziele und Schauplätze:
  - Prompt-Seher ausschalten (×3)
- Abschluss: automatisch nach den Zielen
- Nachträglicher Abschluss über ZoneBossDefeated

### H8 · RAM Altman

Hauptquest · Questgeber Merle · Annahme automatisch

- Voraussetzungen: H7 mindestens Done
- Questbelohnung: keine
- Ziele und Schauplätze:
  - RAM Altman bezwingen
- Abschluss: automatisch nach den Zielen
- Nachträglicher Abschluss über ZoneBossDefeated

### H9 · Actually Indians

Hauptquest · Questgeber Ottilie · Annahme automatisch

- Voraussetzungen: H8 mindestens Done
- Questbelohnung: keine
- Ziele und Schauplätze:
  - Mit Ilya \
  - Mit Linus \
- Abschluss: automatisch nach den Zielen

### N4 · Präsident Greg

Nebenquest · Questgeber Merle · Annahme bei Merle

- Voraussetzungen: H6 mindestens Active
- Questbelohnung: 250 Gold
- Ziele und Schauplätze:
  - Einen VRAM-Vogt in Altmans Speicherpark bezwingen
- Abschluss: Abgabe bei Merle

### N5 · Echtzeit-Hype-Tracker

Nebenquest · Questgeber Ilsabe · Annahme bei Ilsabe

- Voraussetzungen: H5 mindestens Done, ActOneComplete
- Questbelohnung: SeerCirclet
- Ziele und Schauplätze:
  - Prompt-Seher in Altmans Speicherpark ausschalten (×4)
- Abschluss: Abgabe bei Ilsabe

### H18 · Tippfehler im Datenstrom

Hauptquest · Questgeber Merle · Annahme automatisch

- Voraussetzungen: H7 mindestens Active
- Questbelohnung: keine
- Ziele und Schauplätze:
  - Prompt-Optiken der Prompt-Seher bergen (×2)
  - Mit Ilya \
- Abschluss: automatisch nach den Zielen
- Nachträglicher Abschluss über ZoneBossDefeated

### H19 · Keynote-Attrappen

Hauptquest · Questgeber Merle · Annahme automatisch

- Voraussetzungen: H8 mindestens Done
- Questbelohnung: keine
- Ziele und Schauplätze:
  - Dummy-Wafer an den Rack-Pylonen bergen (×3)
- Abschluss: automatisch nach den Zielen
- Nachträglicher Abschluss über ZoneBossDefeated

### N12 · Gregs Firmen-Rollkoffer

Nebenquest · Questgeber Merle · Annahme bei Merle

- Voraussetzungen: N4 mindestens Done
- Questbelohnung: 150 Gold
- Ziele und Schauplätze:
  - Gregs Rollkoffer in Altmans Speicherpark bergen
  - Zu Ilya \
- Abschluss: Abgabe bei Merle

### N13 · Das fünfte Dashboard-Auge

Nebenquest · Questgeber Ilsabe · Annahme bei Ilsabe

- Voraussetzungen: N5 mindestens Done
- Questbelohnung: 200 Gold
- Ziele und Schauplätze:
  - Die fünfte Prompt-Optik bergen
- Abschluss: Abgabe bei Ilsabe

### N14 · Gregs Mitarbeiter-Wafer

Nebenquest · Questgeber Merle · Annahme bei Merle

- Voraussetzungen: H18 mindestens Active
- Questbelohnung: 100 Gold
- Ziele und Schauplätze:
  - Gregs Dummy-Wafer an den Rack-Pylonen bergen
- Abschluss: Abgabe bei Merle

### N15 · Marcs Hirntoast-Tarifliste

Nebenquest · Questgeber Ilsabe · Annahme bei Ilsabe

- Voraussetzungen: N5 mindestens Done
- Questbelohnung: 150 Gold
- Ziele und Schauplätze:
  - Den Governance-Vertrag in Altmans Speicherpark bergen
- Abschluss: Abgabe bei Ilsabe

## Akt 3

### H10 · Die letzte Standup-Runde

Hauptquest · Questgeber Ottilie · Annahme bei Ottilie

- Voraussetzungen: H9 mindestens Done
- Questbelohnung: keine
- Ziele und Schauplätze:
  - Mit Linus \
  - Mit Ilya \
  - Mit Marc \
  - Mit Steve \
- Abschluss: Abgabe bei Ottilie

### N6 · Steves finale Schrottpresse

Nebenquest · Questgeber Jorin · Annahme bei Jorin

- Voraussetzungen: H10 mindestens Active
- Questbelohnung: SmithKit
- Ziele und Schauplätze:
  - Demo-Greifer an Steves Lötstation abgeben (×4)
- Abschluss: Abgabe bei Jorin

### N7 · Marcs Ethik-Beratervertrag

Nebenquest · Questgeber Ilsabe · Annahme bei Ilsabe

- Voraussetzungen: H10 mindestens Active
- Questbelohnung: 200 Gold
- Ziele und Schauplätze:
  - Den letzten Governance-Vertrag zu Marc bringen
- Abschluss: Abgabe bei Ilsabe

### H11 · Die vierzigseitige Warnung

Hauptquest · Questgeber Merle · Annahme automatisch

- Voraussetzungen: H10 mindestens Done
- Questbelohnung: keine
- Ziele und Schauplätze:
  - Drei Safety-Fußnoten am Sektortor einsammeln (×3)
- Abschluss: automatisch nach den Zielen

### H12 · Die Safety-Warnerin

Hauptquest · Questgeber Ottilie · Annahme automatisch

- Voraussetzungen: H11 mindestens Done
- Questbelohnung: keine
- Ziele und Schauplätze:
  - Maude am Sektortor bezwingen
- Abschluss: automatisch nach den Zielen

### H13 · Stecker ziehen oder laufen lassen

Hauptquest · Questgeber Ottilie · Annahme automatisch

- Voraussetzungen: H12 mindestens Done
- Questbelohnung: keine
- Ziele und Schauplätze:
  - In die Signalwacht zurückkehren und entscheiden
- Abschluss: automatisch nach den Zielen

### H22 · Die angehaltene Fracht

Hauptquest · Questgeber Jorin · Annahme bei Jorin

- Voraussetzungen: H10 mindestens Active
- Questbelohnung: keine
- Ziele und Schauplätze:
  - Den Sperrvermerk an der Schranke am Sektortor sichern
- Abschluss: Abgabe bei Jorin

## Akt 4

### H20 · Die Siliziumschmelze

Hauptquest · Questgeber Ottilie · Annahme automatisch

- Voraussetzungen: H13 mindestens Done
- Questbelohnung: keine
- Ziele und Schauplätze:
  - Jensens Siliziumschmelze betreten
- Abschluss: automatisch nach den Zielen

### H21 · Die Lederjacke

Hauptquest · Questgeber Ottilie · Annahme automatisch

- Voraussetzungen: H20 mindestens Done
- Questbelohnung: keine
- Ziele und Schauplätze:
  - Jensen bezwingen
- Abschluss: automatisch nach den Zielen

### H23 · Zwölf Karten, drei Käufer

Hauptquest · Questgeber Ottilie · Annahme automatisch

- Voraussetzungen: H13 mindestens Done
- Questbelohnung: keine
- Ziele und Schauplätze:
  - Allokationsscheine in Jensens Siliziumschmelze sichern (×3)
- Abschluss: automatisch nach den Zielen

### H24 · Zugestellt

Hauptquest · Questgeber Ottilie · Annahme automatisch

- Voraussetzungen: H21 mindestens Done
- Questbelohnung: keine
- Ziele und Schauplätze:
  - In der Signalwacht mit Linus \
- Abschluss: automatisch nach den Zielen
