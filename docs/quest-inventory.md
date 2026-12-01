# Sloplike – Questinventar

Quelle für Änderungen an Questregeln ist `StoryCatalog.All` in `sandbox/Assets/Scripts/Story/StoryModel.cs`. Titel, Orte im Auftragstext und Zieltexte stammen aus `LocCatalog.Story.cs`. Nach Änderungen `python3 scripts/quest_inventory.py` ausführen.

Bei den Aktbossen kommt die Freigabe durch `ActBossGate.RequiredQuests` hinzu. Die Karte bestimmt konkrete NPC-, Fund- und Gegnerpositionen aus der laufenden Szene.

## Akt 1

### H1 · Der letzte Chip-Frachter

Hauptquest · Questgeber Ottilie · Annahme bei Ottilie

- Voraussetzungen: keine
- Questbelohnung: keine
- Ziele und Schauplätze:
  - Das Frachtmanifest am Chip-Frachter im Schrottsektor sichern
  - Den Schrottbrecher am Frachter ausschalten
- Abschluss: Abgabe bei Ottilie
- Nachträglicher Abschluss über KilnOpen

### H2 · Das Kaltarchiv

Hauptquest · Questgeber Ottilie · Annahme bei Ottilie

- Voraussetzungen: H1 mindestens Done
- Questbelohnung: keine
- Ziele und Schauplätze:
  - Das Kaltarchiv betreten
  - Archiv-Bots zerlegen (×4)
  - Den Hohlen Admin abschalten
- Abschluss: Abgabe bei Ottilie
- Nachträglicher Abschluss über KilnOpen

### H3 · Lies die Logs

Hauptquest · Questgeber Ottilie · Annahme bei Ottilie

- Voraussetzungen: H2 mindestens Done
- Questbelohnung: keine
- Ziele und Schauplätze:
  - Mit Jorin \
  - Musks Gigafabrik betreten
- Abschluss: automatisch nach den Zielen
- Nachträglicher Abschluss über ActOneComplete

### H4 · Der Mann am Band

Hauptquest · Questgeber Ottilie · Annahme automatisch

- Voraussetzungen: H3 mindestens Done
- Questbelohnung: keine
- Ziele und Schauplätze:
  - Musk in seiner Gigafabrik bezwingen
- Abschluss: Abgabe bei Ottilie
- Nachträglicher Abschluss über ActOneComplete

### H5 · Siebenundvierzig Feeds

Hauptquest · Questgeber Ottilie · Annahme bei Ottilie

- Voraussetzungen: H4 mindestens Done
- Questbelohnung: keine
- Ziele und Schauplätze:
  - Mit Ilsa \
- Abschluss: Abgabe bei Ottilie

### N1 · Ilsas Schattenbuch

Nebenquest · Questgeber Ilsabe · Annahme bei Ilsabe

- Voraussetzungen: H1 mindestens Active
- Questbelohnung: 150 Gold
- Ziele und Schauplätze:
  - Ilsas Schattenbuch im Schrottsektor bergen
- Abschluss: Abgabe bei Ilsabe

### N2 · Die stillen Accounts

Nebenquest · Questgeber Ottilie · Annahme bei Ottilie

- Voraussetzungen: H2 mindestens Active
- Questbelohnung: RareHelm
- Ziele und Schauplätze:
  - Rack-Tags im Kaltarchiv auslesen (×3)
- Abschluss: Abgabe bei Ottilie

### N3 · Jorins Lanzenköpfe

Nebenquest · Questgeber Jorin · Annahme bei Jorin

- Voraussetzungen: KilnOpen
- Questbelohnung: SmithKit, 50 Gold
- Ziele und Schauplätze:
  - Hydraulik-Lanzer in Musks Gigafabrik ausschalten (×6)
- Abschluss: Abgabe bei Jorin

### H14 · Der zweite Frachter

Hauptquest · Questgeber Ottilie · Annahme bei Ottilie

- Voraussetzungen: H1 mindestens Active
- Questbelohnung: keine
- Ziele und Schauplätze:
  - Manifest-Fetzen am zweiten Frachter im Schrottsektor sichern (×2)
  - Den Schrottbrecher am zweiten Frachter ausschalten
- Abschluss: Abgabe bei Ottilie
- Nachträglicher Abschluss über KilnOpen

### H15 · Das siebte Rack-Tag

Hauptquest · Questgeber Ottilie · Annahme bei Ottilie

- Voraussetzungen: H2 mindestens Active
- Questbelohnung: keine
- Ziele und Schauplätze:
  - Tag-Fragmente im Kaltarchiv bergen (×3)
  - Mit Otti \
- Abschluss: automatisch nach den Zielen
- Nachträglicher Abschluss über KilnOpen

### H16 · Jorins Stückliste

Hauptquest · Questgeber Jorin · Annahme bei Jorin

- Voraussetzungen: H3 mindestens Active, KilnOpen
- Questbelohnung: keine
- Ziele und Schauplätze:
  - Die Versandliste in Musks Gigafabrik sichern
  - Hydraulik-Lanzer in Musks Gigafabrik ausschalten (×2)
- Abschluss: Abgabe bei Jorin
- Nachträglicher Abschluss über ActOneComplete

### H17 · Die zweite Signatur

Hauptquest · Questgeber Ottilie · Annahme bei Ottilie

- Voraussetzungen: H4 mindestens Done
- Questbelohnung: keine
- Ziele und Schauplätze:
  - Mit Ilsa \
  - Mit Otti \
- Abschluss: automatisch nach den Zielen

### N8 · Drehers Plombe

Nebenquest · Questgeber Ottilie · Annahme bei Ottilie

- Voraussetzungen: H1 mindestens Active
- Questbelohnung: 100 Gold
- Ziele und Schauplätze:
  - Die Compliance-Plombe am zweiten Frachter bergen
- Abschluss: Abgabe bei Ottilie

### N9 · Die Status-LED

Nebenquest · Questgeber Ottilie · Annahme bei Ottilie

- Voraussetzungen: H2 mindestens Active
- Questbelohnung: 60 Gold
- Ziele und Schauplätze:
  - Die Status-LED im Kaltarchiv bergen
- Abschluss: Abgabe bei Ottilie

### N10 · Überhitzte Knechte

Nebenquest · Questgeber Jorin · Annahme bei Jorin

- Voraussetzungen: KilnOpen
- Questbelohnung: 80 Gold
- Ziele und Schauplätze:
  - Akkuknechte in Musks Gigafabrik ausschalten (×4)
- Abschluss: Abgabe bei Jorin

### N11 · Ilsas Preisliste

Nebenquest · Questgeber Ilsabe · Annahme bei Ilsabe

- Voraussetzungen: H3 mindestens Active, KilnOpen
- Questbelohnung: 120 Gold
- Ziele und Schauplätze:
  - Die lose Bestellseite in Musks Gigafabrik bergen
- Abschluss: Abgabe bei Ilsabe

## Akt 2

### H6 · Leerer Transporter

Hauptquest · Questgeber Merle · Annahme bei Merle

- Voraussetzungen: ActOneComplete
- Questbelohnung: keine
- Ziele und Schauplätze:
  - Altmans Speicherpark betreten
- Abschluss: automatisch nach den Zielen
- Nachträglicher Abschluss über ZoneBossDefeated

### H7 · Prompt-Scherben

Hauptquest · Questgeber Merle · Annahme automatisch

- Voraussetzungen: H6 mindestens Done
- Questbelohnung: keine
- Ziele und Schauplätze:
  - Prompt-Seher ausschalten (×3)
- Abschluss: automatisch nach den Zielen
- Nachträglicher Abschluss über ZoneBossDefeated

### H8 · RAM

Hauptquest · Questgeber Merle · Annahme automatisch

- Voraussetzungen: H7 mindestens Done
- Questbelohnung: keine
- Ziele und Schauplätze:
  - RAM Altman bezwingen
- Abschluss: automatisch nach den Zielen
- Nachträglicher Abschluss über ZoneBossDefeated

### H9 · Wessen Signal

Hauptquest · Questgeber Ottilie · Annahme automatisch

- Voraussetzungen: H8 mindestens Done
- Questbelohnung: keine
- Ziele und Schauplätze:
  - Mit Merle \
  - Mit Otti \
- Abschluss: automatisch nach den Zielen

### N4 · Tamm

Nebenquest · Questgeber Merle · Annahme bei Merle

- Voraussetzungen: H6 mindestens Active
- Questbelohnung: 250 Gold
- Ziele und Schauplätze:
  - Einen VRAM-Vogt in Altmans Speicherpark bezwingen
- Abschluss: Abgabe bei Merle

### N5 · Was die Seher sahen

Nebenquest · Questgeber Ilsabe · Annahme bei Ilsabe

- Voraussetzungen: H5 mindestens Done, ActOneComplete
- Questbelohnung: SeerCirclet
- Ziele und Schauplätze:
  - Prompt-Seher in Altmans Speicherpark ausschalten (×4)
- Abschluss: Abgabe bei Ilsabe

### H18 · Was im Feed steckt

Hauptquest · Questgeber Merle · Annahme automatisch

- Voraussetzungen: H7 mindestens Active
- Questbelohnung: keine
- Ziele und Schauplätze:
  - Prompt-Optiken der Prompt-Seher bergen (×2)
  - Mit Merle sprechen
- Abschluss: automatisch nach den Zielen
- Nachträglicher Abschluss über ZoneBossDefeated

### H19 · Wafer-Ordnung

Hauptquest · Questgeber Merle · Annahme automatisch

- Voraussetzungen: H8 mindestens Done
- Questbelohnung: keine
- Ziele und Schauplätze:
  - Wafer-Scherben an den Rack-Pylonen bergen (×3)
- Abschluss: automatisch nach den Zielen
- Nachträglicher Abschluss über ZoneBossDefeated

### N12 · Tamms Felge

Nebenquest · Questgeber Merle · Annahme bei Merle

- Voraussetzungen: N4 mindestens Done
- Questbelohnung: 150 Gold
- Ziele und Schauplätze:
  - Die Transporter-Felge in Altmans Speicherpark bergen
  - Zu Merle bringen
- Abschluss: Abgabe bei Merle

### N13 · Die fünfte Optik

Nebenquest · Questgeber Ilsabe · Annahme bei Ilsabe

- Voraussetzungen: N5 mindestens Done
- Questbelohnung: 200 Gold
- Ziele und Schauplätze:
  - Die fünfte Prompt-Optik bergen
- Abschluss: Abgabe bei Ilsabe

### N14 · Tamms Wafer

Nebenquest · Questgeber Merle · Annahme bei Merle

- Voraussetzungen: H18 mindestens Active
- Questbelohnung: 100 Gold
- Ziele und Schauplätze:
  - Tamms Wafer-Scherbe an den Rack-Pylonen bergen
- Abschluss: Abgabe bei Merle

### N15 · Das nächste Kontingent

Nebenquest · Questgeber Ilsabe · Annahme bei Ilsabe

- Voraussetzungen: N5 mindestens Done
- Questbelohnung: 150 Gold
- Ziele und Schauplätze:
  - Den Kontingent-Beleg in Altmans Speicherpark bergen
- Abschluss: Abgabe bei Ilsabe

## Akt 3

### H10 · Letzte Schicht in der Signalwacht

Hauptquest · Questgeber Ottilie · Annahme bei Ottilie

- Voraussetzungen: H9 mindestens Done
- Questbelohnung: keine
- Ziele und Schauplätze:
  - Mit Otti sprechen
  - Mit Merle sprechen
  - Mit Ilsa sprechen
  - Mit Jorin sprechen
- Abschluss: Abgabe bei Ottilie

### N6 · Jorins Schrottpresse

Nebenquest · Questgeber Jorin · Annahme bei Jorin

- Voraussetzungen: H10 mindestens Active
- Questbelohnung: SmithKit
- Ziele und Schauplätze:
  - Lanzenköpfe in der Werkstatt abgeben (×4)
- Abschluss: Abgabe bei Jorin

### N7 · Ilsas letztes Angebot

Nebenquest · Questgeber Ilsabe · Annahme bei Ilsabe

- Voraussetzungen: H10 mindestens Active
- Questbelohnung: 200 Gold
- Ziele und Schauplätze:
  - Den letzten Kontingent-Beleg zu Ilsa bringen
- Abschluss: Abgabe bei Ilsabe

### H11 · Signalspuren am Sektortor

Hauptquest · Questgeber Merle · Annahme automatisch

- Voraussetzungen: H10 mindestens Done
- Questbelohnung: keine
- Ziele und Schauplätze:
  - Drei Signalspuren am Sektortor auslesen (×3)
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
