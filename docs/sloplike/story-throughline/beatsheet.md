# Sloplike – Beatsheet Story-Durchgang (Akt I–IV)

Stand: 2026-12-12 (Goal `sloplike-story-throughline`). Ergänzt `docs/story-bible.md`
um die Übergaben zwischen den Quests, die Boss-Vorahnungen an den Aktgrenzen und den
Fahrtenschreiber als durchgehenden Faden. `scripts/test_story_throughline.py` prüft
diese Datei gegen `docs/quest-inventory.json` und die Lokalisierung.

## Review-Befunde (Ist vor diesem Goal)

- F1 Der Lieferwagen aus dem Intro („Wo hat der Wagen gehalten?“) wurde nach H1 nie
  wieder aufgegriffen. Die Frage, wo die 5070 Ti geblieben ist, blieb offen.
- F2 Akt IV hatte keinen Auftraggeber, keinen Dialog und nur Betreten + Bosskampf.
- F3 Akt III war dünn (H10 nur Gespräche, H11 Sammeln, H12 Boss, H13 Entscheidung),
  und die H13-Entscheidung hatte keine erzählte Folge.
- F4 H13 hatte keinen Dialog (`h13.talk.ottilie` fehlte, `Akt3FinaleTests` buchte
  das Gespräch direkt). Im echten Spiel öffnete ein Klick auf Linus nichts:
  `StoryDirector.TryOpenTalk` bricht bei `plan.dialog == null` ab. Akt IV war nur
  per Autoplay erreichbar.
- F5 Altman und Jensen wurden vor ihrem Akt kaum angekündigt. Maude hatte mit
  `dlg.h9.talk.ottilie.5` bereits eine gute Vorahnung.

## Der Faden: sechs Halte des Fahrtenschreibers

Der Fahrtenschreiber aus H1 speichert sechs Halte, jeder mit einem anderen
Konzernschlüssel. Jeder Boss-Sieg liefert den Schlüssel für den nächsten Halt.
Die Spieler lesen die Route rückwärts: vom Wrack bis zur Abfahrt.

| Halt | Ort | Eintrag | Entschlüsselt in | Dialogschlüssel |
|---|---|---|---|---|
| 6 | Schrottsektor | Unfall, Autopilot eine Millisekunde vorher aus | Akt I (H1, H14) | `dlg.h1.done.3`, `dlg.h14.done.2` |
| 5 | Kaltarchiv | Rechnung für Ladder-Boosting | Akt I (H1) | `dlg.h1.done.4`, `dlg.h1.done.6` |
| 4 | Musks Gigafabrik | Ladung als FSD-Hardware vorverkauft | Akt I (H5, nach Musk) | `dlg.h5.done.7` |
| 3 | Altmans Speicherpark | Ladung ins Lager umgebucht, nie angekommen | Akt II (H9, nach Altman) | `dlg.h9.talk.ottilie.9` |
| 2 | Sektortor | Ladung aus Sicherheitsgründen angehalten | Akt III (H22) | `dlg.h22.done.1` |
| 1 | Jensens Siliziumschmelze | Abfahrt: zwölf Karten, gewogen zwölf Kilo Luftpolsterfolie | Akt III (H22), Akt IV (H23) | `dlg.h22.done.3`, `bark.h23.done` |

Auflösung: Dieselben zwölf Karten wurden an Musk, Altman und Maude verkauft und
haben die Schmelze nie verlassen (H23). Nach Jensens Sieg bringen die Spieler die
Palette zu Linus (H24). Die eigene 5070 Ti ist echt, die Rechnung über siebenhundert
Euro liegt bei.

## Aktgrenzen und Boss-Vorahnung

| Grenze | Boss | Vorahnung (Dialogschlüssel) | Was die Spieler erfahren |
|---|---|---|---|
| Start → Akt I | Musk | `intro.beat3.line`, `quest.h1.summary` | Musks Lieferwagen, leer; der Fahrtenschreiber ist der Auftrag. |
| Akt I → Akt II | Altman | `dlg.h5.done.7` | Der Halt vor der Gigafabrik heißt Altmans Speicherpark. Danach tritt Ilya auf (`dlg.h6.offer.4`). |
| Akt II → Akt III | Maude | `dlg.h9.talk.ottilie.5`, `dlg.h9.talk.ottilie.9` | Lila Warnschild mit Schnecke am Sektortor; der nächste Halt liegt am Sektortor. |
| Akt III → Akt IV | Jensen | `dlg.h22.done.3`, `dlg.h13.talk.ottilie.1` | Abfahrt war Jensens Siliziumschmelze; die Karten haben sie nie verlassen. |
| Akt IV → Ende | — | `dlg.h24.talk.ottilie.2` | Zwölf Karten, sechs Halte, vier Barone, eine Palette. |

## Quest-Übergaben

Vorgänger und Nachfolger beschreiben den erzählten Anschluss (wer übergibt an wen),
nicht nur das technische `prereq`. „Start“ und „Ende“ markieren Anfang und Schluss der
Hauptkette; Nebenquests nennen die Hauptquest, an der sie hängen.

| ID | Akt | Typ | Vorgänger | Nachfolger | Faden / Übergabe | Boss-Vorahnung |
|---|---|---|---|---|---|---|
| h1 | I | Haupt | Start | h2 | Fahrtenschreiber: Halte 6 und 5 lesbar, Rest verschlüsselt (`dlg.h1.done.6`). | Musk (sein Wagen) |
| h14 | I | Haupt | h1 | h2 | Zweiter Frachter: Autopilot schaltet vor dem Aufprall ab. | Musk |
| n1 | I | Neben | h1 | h5 | Marcs Pitch-Deck, Edding-Kurve (Zeile in H5). | — |
| n8 | I | Neben | h1 | h2 | Prüfer Opt-Ins Gefälligkeits-Siegel (Zeilen in H2/H14). | — |
| h2 | I | Haupt | h1 | h3 | Rechnung aus Halt 5 führt ins Kaltarchiv zum Geister-Piloten. | Musk (Ladder-Lüge) |
| h15 | I | Haupt | h2 | h3 | Geschönte Benchmarks im Kaltarchiv. | Musk |
| n2 | I | Neben | h2 | h3 | Unbezahlte Maintainer (Zeile in H3). | — |
| n9 | I | Neben | h2 | h3 | Diagnose-LED liest die H15-Fußnote. | — |
| h3 | I | Haupt | h2 | h4 | Login-Log mit Gigafabrik-Chatlogs, Briefing bei Steve. | Musk (Mecha-Bot, 5070-Ti-Spott) |
| h16 | I | Haupt | h3 | h4 | Steves Teardown: umgelabelte Toaster-Chips. | Musk |
| n3 | I | Neben | h3 | h4 | Bühnen-Demo-Greifer (Zeile in H4). | Musk |
| n10 | I | Neben | h3 | h4 | Lüfterlose Akkuknechte (Zeile in H4). | Musk |
| n11 | I | Neben | h3 | h5 | Marcs Scalper-Tabelle (Zeilen in H5). | — |
| h4 | I | Haupt | h3 | h5 | Musk flieht auf X; Finanz-Log gesichert. | Musk (Bosskampf) |
| h17 | I | Haupt | h4 | h5 | Marc und Opt-In haben alles durchgewunken. | — |
| h5 | I | Haupt | h4 | h6 | Finanz-Log knackt Halt 4 (Gigafabrik) und nennt Halt 3: Speicherpark (`dlg.h5.done.7`). | Altman |
| h6 | II | Haupt | h5 | h7 | Ilya flieht aus dem Speicherpark; Altman hortet jede Karte. | Altman |
| n4 | II | Neben | h6 | h9 | Greg als VRAM-Vogt (Zeile in H9). | Altman |
| n5 | II | Neben | h5 | h9 | Marc will Prompt-Optiken (Zeile in H9). | — |
| h7 | II | Haupt | h6 | h8 | Prompt-Seher: menschliche Tippfehler im Datenstrom. | Altman (Wendung angedeutet) |
| h18 | II | Haupt | h7 | h8 | Rückkanal beweist Menschen an Tastaturen. | Altman |
| n12 | II | Neben | n4 | h9 | Gregs Rollkoffer (Zeile in H9). | — |
| n13 | II | Neben | n5 | h9 | Fünfte Optik (Zeile in H9). | — |
| n14 | II | Neben | h18 | h9 | Gregs Dummy-Wafer. | — |
| n15 | II | Neben | n5 | h9 | Marcs Tarifliste (Zeile in H9). | — |
| h8 | II | Haupt | h7 | h9 | RAM Altman gesteht: Actually Indians. | Altman (Bosskampf) |
| h19 | II | Haupt | h8 | h9 | Keynote-Attrappen mit Lager-Nummer. | — |
| h9 | II | Haupt | h8 | h10 | Beichte knackt Halt 3 (Speicherpark) und nennt Halt 2: Sektortor (`dlg.h9.talk.ottilie.9`); Maudes Schild erscheint. | Maude |
| h10 | III | Haupt | h9 | h22 | Standup: alle vier räumen das Sektortor. | Maude, Jensen (Lederjacke) |
| n6 | III | Neben | h10 | h11 | Steves Schrottpresse (Zeile in H10). | — |
| n7 | III | Neben | h10 | h11 | Marcs Ethik-Pivot (Zeile in H10). | — |
| h22 | III | Haupt | h10 | h11 | Steve liest den Sperrvermerk: Halt 2 (Sektortor) und Halt 1, Abfahrt Siliziumschmelze. | Maude, Jensen |
| h11 | III | Haupt | h22 | h12 | Drei Safety-Fußnoten führen zu Maudes Warnschild. | Maude |
| h12 | III | Haupt | h11 | h13 | Maudes Warnschild fällt. | Maude (Bosskampf) |
| h13 | III | Haupt | h12 | h20 | Linus: Die Karten haben die Schmelze nie verlassen; Entscheidung Stecker ziehen oder laufen lassen (`dlg.h13.talk.ottilie.*`). | Jensen |
| h20 | IV | Haupt | h13 | h23 | Jensens Siliziumschmelze betreten. | Jensen |
| h23 | IV | Haupt | h20 | h21 | Allokationsscheine: dieselben zwölf Karten an drei Barone verkauft (`bark.h23.done`). | Jensen („Je mehr ihr kauft …“) |
| h21 | IV | Haupt | h23 | h24 | Jensen fällt, Pointe „Still Indians“. | Jensen (Bosskampf) |
| h24 | IV | Haupt | h21 | Ende | Palette zu Linus; die eigene 5070 Ti; H13-Folge (`h13.shatter`/`h13.hold`). | — |

## Boss-Profile

Öffentliches Profil als Parodie (Satire-Leitplanke D2 der Bibel: nur bekannte Auftritte
und Memes, keine erfundenen Tatsachenbehauptungen). Die Spalte „Kampfsignatur“ ist die
Eingabe für `sloplike-boss-signature-fights` (D2 dort).

| Boss | Akt | Öffentliches Profil (Parodie) | Akt-Thema | Kampfsignatur Mensch/Phase 1 | Kampfsignatur Monster/Phase 2 |
|---|---|---|---|---|---|
| Geister-Pilot | I (Midboss) | Bezahlter Account-Booster, „Rang eins“ eines anderen | Gekaufte Leistung | Bot-Grind: starre, wiederholte Angriffsrotation | Account-Wechsel: Klone, nur der echte nimmt Schaden |
| Musk | I | Vollautonomie-Versprechen, Posts auf X, Mars | Versprechen statt Produkt | Tweet-Salven mit Mars-Ping-Verzögerung | FSD-Rammfahrt, die kurz vor dem Ziel abschaltet und abdriftet |
| Altman | II | Billionen-Kapital, Rechenzentren, Skalierung | Hortung | GPU-Hortung: sperrt kurz Tränke oder Fertigkeiten | Speicherriegel-Säulen, an denen er wächst |
| Maude (Amodei) | III | Safety-Papiere, „langsamer machen“, Börsengang | Verzögerung | Verlangsamungsfelder („bitte langsamer“) | Warnschild-Wände aus PDF-Seiten, die Fertigkeiten verweigern |
| Jensen | IV | Lederjacke, Keynotes, „The more you buy …“ | Verkauf | Keynote-Hitzekegel aus den Rücken-GPUs | „Je mehr ihr kauft“-Rampe |
