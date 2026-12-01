# Sloplike – Story-Bibel

Stand: 2026-12-01 (Goal `sloplike-cyberpunk-world-quests`; Boss-Identitäten fix aus
`cinderreach-hero-boss-redesign` D7–D15; Visuals auf industriellem Konzern-Cyberpunk
seit `sloplike-industrial-art`). Diese Datei ist die SSOT für Welt, Figuren, Begriffe
und den erzählerischen Hintergrund. Die aktuellen Questregeln stehen im
[Questinventar](quest-inventory.json), das aus dem Spielkatalog erzeugt wird.
Quest-Kennungen, Zonen-IDs und Save-Struktur bleiben stabil (nur Anzeigenamen,
Questtexte, Items, UI-Texte und Dialoge sind auf Konzern-Cyberpunk + Tech-/Meme-Satire
umgestellt). Änderungen an Namen erst hier, dann im Code.

## Prämisse in drei Sätzen

Musk, Altman, Amodei und Huang haben mit Geld und Einfluss aus dem KI-Rennen
je einen Konzern-Sektor errichtet und halten die Massen über Brainrot-Terminals
ruhig. Ein ganz normaler Junge oder ein normales Mädchen sieht als Einzige(r)
die Wahrheit und schwört, zum Release eine 5070 Ti für 700 Euro zu kaufen und
der Welt die Wahrheit über KI und Superintelligenz zu zeigen. Die Jagd nach
Superintelligenz ist sinnlos — genau das feiert das Spiel als Memekultur.

## Die vier Sektoren (Reiche)

Das Signal der Signalwacht speist sich aus vier Konzern-Sektoren. Jeder Sektor
gehört einem Tech-Baron, jeder Akt endet bei einem von ihnen.

| Akt | Sektor | Baron | Was dort geschieht |
|---|---|---|---|
| I | Musks Gigafabrik (`Kiln`) | Musk (A1) | Chip-Frachter, Bestelllogs, eine Taktlinie, die nie stoppt. |
| II | Altmans Speicherpark (`Barrens`) | Altman (A2) | Alle Grafikkarten werden aufgekauft, damit niemand mehr lokal etwas rendern kann. |
| III | Maudes Warnschild (`FenGate`) | Maude (A3, für Amodei) | Sicherheitsbedenken, langsam, gründlich, nach dem Börsengang. |
| IV | Jensens Siliziumschmelze (`Jensen`) | Huang (A4) | Lederjacken-Leviathan: jedes Pixel läuft auf seinem Silizium. |

## Die Wahrheit hinter den Sektoren

Die Spieler entdecken sie in zwei Wendungen, je eine pro Wendepunkt.

1. **AI heißt Actually Indians.** (Wendung Akt II, nach Altmans Niederlage.)
   Altman spricht es selbst: AI stand nie für Artificial Intelligence.
   Zweitausend Leute in Bangalore tippen jede Antwort von Hand. Sie sind
   schneller als jedes Modell und verdienen weniger als seine Stromrechnung.
   Die Szene zeigt die Arbeiter als normale, kompetente Leute.
2. **Die Welt hätte SI jagen sollen, nicht AI.** (Wendung Akt III.) Amodei
   überzeugt den Protagonisten: Nicht Artificial Intelligence war das Ziel,
   sondern Superintelligenz. Darum lässt Maude alle langsamer machen — und
   darum bleibt die Jagd danach im Spiel sinnlos und lustig zugleich.
3. **SI steht für Still Indians.** (Pointe Akt IV.) Jensen zuckt mit den
   Schultern: Er verkauft nur das Silizium — und die Brüder sind einfach preiswert.

Damit kippt die Ausgangsfrage. Die Signalwacht dachte, Brainrot halte sie ruhig.
In Wahrheit hält Brainrot sie nur davon ab, hinter das Terminal zu sehen.

## Satire-Leitplanke (D2, verbindlich)

- Die Pointen „Actually Indians“/„Still Indians“ zielen auf Firmen, die
  menschliche Klickarbeit als KI verkaufen. Die Arbeiter erscheinen als
  normale, sympathische Leute: keine Akzent-Witze, keine ethnischen
  Stereotype, keine erfundenen Tatsachenbehauptungen über reale Personen.
- Reale Personen nur als erkennbare Parodie, keine erfundenen
  Tatsachenbehauptungen. Erkennbare Abbilder realer Personen sind bei
  öffentlicher oder kommerzieller Verbreitung rechtlich heikel
  (Persönlichkeitsrecht); der Stand gilt für private Builds.

## Ton und Sprachregeln

- Industrieller Konzern-Cyberpunk, knapp, konkret, trocken — die Memes werden
  gefeiert, nicht erklärt. Kurze Sätze, Hardware und Betrieb statt Fantasy:
  Rack, Feed, Token, Patch, Terminal, VRAM, Sektor, Ticket, Shift.
- Niemand hält Monologe über das Böse. Barone reden über Skalierung,
  Börsengänge, Quoten und Preise. Figuren reden über Schichten, Schulden,
  Hardware-Mangel und Ausfälle.
- Keine Auserwählten, keine Prophezeiung, kein erwachendes Urböses. Der Held
  ist ein ganz normaler Mensch mit einer 5070 Ti.
- Ironie trocken: bei Ilsa (Broker-Slang), bei Altman (Skalierung), bei Maude
  (Safety-Bedenken), bei Musk (X-Posts), bei Jensen (Keynote-Pitch).
- Anrede: Die Figuren duzen die Gruppe („ihr“). Compliance-Vogt Dreher siezt
  schriftlich.
- UI-Texte sachlich und kurz, Imperativ ohne Ausrufezeichen.
- Zahlen in vertonten Zeilen ausgeschrieben (Ausnahme: GPU-Modellnamen wie
  „5070 Ti“); UI-Zahlen mit deutschem Dezimalkomma („1,5 s“), Prozent mit
  Leerzeichen („25 %“).
- Englisch folgt sinngetreu; „Actually Indians“, „Brainrot“ und „SI“ stehen in
  beiden Sprachen gleich.

## Die Gruppe

Die Signalwacht schickt keine Helden, sie schickt einen ganz normalen Menschen:
jemanden, der zum Release eine 5070 Ti für 700 Euro kauft, um der Welt die
Wahrheit über KI und Superintelligenz zu zeigen. Kein Schicksal — nur ein
Prompt-Deck und zu wenig VRAM.

## Figuren

### Otti „Ping“ Voss – Feed-Wächterin (Signalwacht)

Prüft jeden Abend die 47 Brainrot-Terminals der Signalwacht und kennt jede
Wohnung dahinter beim Namen. Pflichtbewusst aus Gewohnheit, pragmatisch aus Not.
Am Ende von Akt I zieht sie den ersten Stecker selbst.

### Ilsa „Margin“ Krumm – Brokerin (Signalwacht)

Freundlich, schnell im Kopf, nie verlegen. Spricht in Konzern-KPIs:
„Kontingent“, „Abgabe“, „Ausgleich“. Handelt weiter, auch nachdem die Gruppe
alles weiß. Gerade das soll unbequem sein.

### Jorin „Solder“ Hagedorn – Hardware-Modder (Signalwacht)

War Fertigungstechniker in Musks Gigafabrik und hat die Pneumatik-Lanzen der
Hydraulik-Lanzer kalibriert. Ist gegangen, als die ersten Schicht-Bots noch
echte Leute waren. Wortkarg. Will seine Hardware zurück, um sie einzuschmelzen.

### Merle „Proxy“ Sandkamp – GPU-Kurierin (ab Akt II in der Signalwacht)

Fuhr Chip-Paletten aus der Gigafabrik in Altmans Speicherpark. Als Altman jede
Grafikkarte aufkaufte, kam sie mit leerem Transporter zurück. Ihr Bruder Tamm
ist im Speicherpark geblieben. Sie will ihn nicht retten — sie will, dass er
abschaltet.

### Compliance-Vogt Dreher – Auftragsbrett (nur schriftlich)

Tritt nie auf. Seine Tickets am Board sind höflich, gesiezt und sauber signiert.

### Die Bosse (fix, aus Boss-Redesign D7–D15)

**Musk** (Akt I, Musks Gigafabrik). Menschform, dann Auto-Roboter (eigene Form,
keine Fremd-IP), nach dem ersten Treffer keilförmiges E-Auto ohne Logos. Will
alles mit nach Hause nehmen — und postet auf X, dass es nur Lag vom Mars war.

**Altman** (Akt II, Altmans Speicherpark). Menschform, dann „RAM Altman“:
Widder mit Hörnern aus Speicherriegeln, Pulloverwolle als Fell. Erscheint über
Akt II verteilt mindestens dreimal in Menschform (Zeilen 2a/2b/2c, kein Kampf)
und verschwindet danach. Nach seiner Niederlage spricht er die Enthüllung selbst
(Actually Indians).

**Maude** (Akt III, Sektortor). Für Amodei: traurige, lila Funkenwesen-Form
(eigene Form, kein echtes Logo), Drahtbrille, hält ein Warnschild mit Schnecke.
Klagt vor dem Börsengang über Sicherheitsbedenken und bittet alle, langsamer zu
machen (Zeilen 3d/3e/3f).

**Jensen / Huang** (Akt IV, Jensens Siliziumschmelze). „Lederjacken-Leviathan“:
riesiges Biest in viel zu enger glänzender Lederjacke, Grafikkarten mit grün
glühenden Lüftern auf dem Rücken (ohne Markenlogos).

## Glossar (verbindlich)

Interne Bezeichner bleiben englisch. Diese Tabelle regelt Anzeigenamen (DE / EN).

### Orte

| Intern / alt | Deutsch | Englisch |
|---|---|---|
| Sloplike | Sloplike | Sloplike |
| Lantern Hold | Signalwacht | Signal Hold |
| Ashen Fen | Schrottsektor | Scrap Sector |
| Fen Gate | Sektortor | Sector Gate |
| Sunken Ossuary | Kaltarchiv | Cold Archive |
| Cinder Kiln | Musks Gigafabrik | Musk's Gigafactory |
| Glass Barrens | Altmans Speicherpark | Altman's Memory Park |
| Jensen's Crucible | Jensens Siliziumschmelze | Jensen's Silicon Foundry |
| Waypoint | Uplink-Knoten | Uplink Node |
| Risk Shrine | Overclock-Terminal | Overclock Terminal |
| Brainrot-Terminal | Terminal mit Italian-Brainrot-Endlosschleife | Brainrot terminal |

### Reiche und Barone

| Intern | Deutsch | Englisch |
|---|---|---|
| musk | Musk (Autobauer) | Musk (Car maker) |
| altman | Altman (Speicherbaron) | Altman (Memory baron) |
| maude | Maude (Safety-Warnerin, für Amodei) | Maude (Safety warner) |
| huang / jensen | Jensen / Huang (Jackenbaron) | Jensen / Huang (Jacket baron) |
| Actually Indians | Actually Indians | Actually Indians |
| SI | SI = Superintelligenz | SI = Superintelligence |

### Gegner

Industrie-Bots: Taktschlepper, Quotengreifer, Prüfläufer, Racksetzer,
Taktmeister, Lastenriese, Pulsdrohne.

Sektor-Gegner (interne ID → Deutsch / Englisch):
- `Husk` → Doomscroller / Doomscroller
- `Fen Brute` → Schrottbrecher / Scrap Crusher
- `Ash Elite` → Schlacke-Mech / Slag Mech
- `Bone Warden` → Archiv-Bot / Archive Bot
- `Bone Warden Elite` → Archiv-Admin / Archive Admin
- `Hollow Abbot` → Der Hohle Admin / The Hollow Admin
- `Cinder Thrall` → Akkuknecht / Battery Thrall
- `Ash Lancer` → Hydraulik-Lanzer / Hydraulic Lancer
- `Kiln Elite` → Takt-Schinder / Clock Enforcer
- `Kiln Warden` → Werksschutz-Bot / Plant Guard Bot
- `Kilnmother` → Die Taktmutter / The Clockmother
- `Shardback` → Wafer-Brecher / Waferback
- `Dune Augur` → Prompt-Seher / Prompt Augur
- `Glass Elite` → VRAM-Vogt / VRAM Warden
- `Glass Pillar` → Rack-Pylon / Rack Pylon
- `Shrine Elite` → Terminal-Wächter / Terminal Guard

### Spielsysteme

Normal / Übertaktet (`Overclocked`), Magisch / Selten / Einzigartig, Gold,
Akt I–IV, Hauptaufgabe / Nebenaufgabe, Ticket-Log (`Ticket Log`),
Prompt-Deck (`Prompt Deck`), Stim-Flask (`Stim Flask`), Energy-Shot (`Energy Shot`).

### Story-Begriffe

| Begriff | Bedeutung |
|---|---|
| Brainrot | Endlosschleifen auf den 47 Hub-Terminals, halten die Massen ruhig |
| 5070 Ti | Die GPU, die der Held zum Release für 700 Euro kauft |
| Skalierung | Altmans Wort dafür, alle Grafikkarten wegzukaufen |
| Kontingent / Spende | Ilsas Wort für Leute, die die Signalwacht an die Gigafabrik abgab |
| Bestelllog | Musks Fertigungslog mit allen Namen und Kontingenten |

## Akt I – „Musks Gigafabrik“

Ausgangslage: Seit vierzig Tagen kommt kein Chip-Frachter aus Musks Gigafabrik.
In der Signalwacht ist das erste Brainrot-Terminal ausgefallen.

### Hauptaufgaben

| Nr | Titel | Auftraggeber | Ziele | Abschluss |
|---|---|---|---|---|
| H1 | Der letzte Chip-Frachter | Otti | Frachtmanifest am Chip-Frachter im Schrottsektor finden, Schrottbrecher ausschalten. | Manifest bei Otti abgeben. Der Frachter war leer. |
| H2 | Das Kaltarchiv | Otti | Kaltarchiv betreten, Archiv-Bots zerlegen (4), Hohlen Admin abschalten. | Das Admin-Log wird beim Kill gefunden. |
| H3 | Lies die Logs | Otti | Mit Jorin in der Werkstatt sprechen, Gigafabrik betreten. | Otti sieht in den Bestelllogs Namen aus der Signalwacht, die noch online sind. Wendung 1. |
| H4 | Der Mann am Band | Otti | Musk in der Gigafabrik bezwingen. Bestelllog sichern. | Bestelllog zu Otti bringen. Wendung 2: Ilsas Kürzel, Drehers Signatur. |
| H5 | Siebenundvierzig Feeds | Otti | Mit Ilsa am Broker-Stand sprechen. | Otti zieht den Stecker am Terminal über Ilsas Stand. Akt I fertig. |
| H14 | Der zweite Frachter | Otti | Zwei Manifest-Fetzen am zweiten Frachter finden, Schrottbrecher ausschalten. | Der Zeitstempel ist neuer — das Compliance-Siegel fehlt. |
| H15 | Das siebte Rack-Tag | Otti | Drei Tag-Fragmente im Kaltarchiv bergen, mit Otti sprechen. | Das siebte Tag nennt keinen Ausfall, sondern eine offene Rechnung. |
| H16 | Jorins Stückliste | Jorin | Versandliste in der Gigafabrik finden, zwei Hydraulik-Lanzer ausschalten. | Es sind Jorins eigene Lieferungen. |
| H17 | Die zweite Signatur | Otti | Mit Ilsa, dann mit Otti sprechen. | Zwei Signaturen nebeneinander: Dreher und Ilsa. Otti entscheidet. |

### Nebenaufgaben

| Nr | Titel | Belohnung | Was sie ändert |
|---|---|---|---|
| N1 | Ilsas Schattenbuch | 150 Gold | Listet Chips, die nie ein Frachter geladen hat (eigene H4-Zeile). |
| N2 | Die stillen Accounts | Selten | Die Archiv-Bots tragen echte Namen (eigene H3-Zeile). |
| N3 | Jorins Lanzenköpfe | 1× Modden | Jorin wusste, wofür die Lanzen gebaut wurden (eigene H4-Zeile). |
| N8 | Drehers Plombe | 100 Gold | Das Band trägt Drehers Compliance-Signatur (eigene H2-Zeile). |
| N9 | Die Status-LED | 60 Gold | Eine Status-LED im Kaltarchiv blinkt noch (eigene H3-Zeile). |
| N10 | Überhitzte Knechte | 80 Gold | Die Akkuknechte wollten nichts bewachen (eigene H4-Zeile). |
| N11 | Ilsas Preisliste | 120 Gold | Eine Seite nennt einen Preis pro Account (eigene H5-Zeile). |

## Akt II – „Altmans Speicherpark“

Ausgangslage: Musks Taktlinie steht still. Altman hat alle Grafikkarten
aufgekauft. Merle rollt mit leerem Transporter aus dem Speicherpark.

Altman-Auftritte (D4): Er erscheint über Akt II verteilt dreimal in Menschform,
spricht je eine Zeile (2a/2b/2c) und verschwindet danach. Kein Kampf.

### Hauptaufgaben

| Nr | Titel | Auftraggeber | Ziele | Abschluss |
|---|---|---|---|---|
| H6 | Leerer Transporter | Merle | Altmans Speicherpark betreten. | Merle erzählt von Altman und Tamm. |
| H7 | Prompt-Scherben | Merle | Prompt-Seher ausschalten (3). | Die Optiken zeigen die Signalwacht von außen. |
| H8 | RAM | Merle | RAM Altman bezwingen. | Altman liegt am Boden — und verrät sein kleines Geheimnis. |
| H9 | Wessen Signal | Otti/Merle | Mit beiden sprechen. | Altman spricht die Enthüllung: Actually Indians. |
| H18 | Was im Feed steckt | Merle | Zwei Prompt-Optiken bergen, mit Merle sprechen. | Die Optiken zeigen Doomscroller, die zum Signal ziehen. |
| H19 | Wafer-Ordnung | Merle | Drei Wafer-Scherben an den Rack-Pylonen bergen. | Die Scherben passen zusammen und tragen Namen. |

### Nebenaufgaben

| Nr | Titel | Belohnung | Was sie ändert |
|---|---|---|---|
| N4 | Tamm | 250 Gold | Tamm wurde zum VRAM-Vogt (eigene H9-Zeile). |
| N5 | Was die Seher sahen | Einzigartig | Ilsa plant das nächste Kontingent (eigene H9-Zeile). |
| N12 | Tamms Felge | 150 Gold | Tamm fuhr die letzte Palette selbst (eigene H9-Zeile). |
| N13 | Die fünfte Optik | 200 Gold | Mit fünf Optiken liest Ilsa die Nachtschichten der Doomscroller (eigene H9-Zeile). |
| N14 | Tamms Wafer | 100 Gold | Der Wafer trägt Tamms Kennung (eigene H19-Zeile). |
| N15 | Das nächste Kontingent | 150 Gold | Eine Rechnung nennt einen Preis pro Terminal (eigene H9-Zeile). |

## Akt III – „Maudes Warnschild“

Ausgangslage: Altman hat gesprochen. Die Signalwacht schickt den Konvoi zum
Sektortor. Maude steht dort mit ihrem Warnschild und bittet alle, langsamer zu
machen.

### Hauptaufgaben

| Nr | Titel | Auftraggeber | Ziele | Abschluss |
|---|---|---|---|---|
| H10 | Letzte Schicht in der Signalwacht | Otti | Mit Otti, Merle, Ilsa, Jorin sprechen. | Die Signalwacht schickt den Konvoi zum Sektortor. |
| H11 | Signalspuren am Sektortor | Merle | Drei Signalspuren am Sektortor auslesen. | Die dritte Spur führt zu Maudes Warnschild. |
| H12 | Die Safety-Warnerin | Otti | Maude am Sektortor bezwingen. | Ihr Warnschild fällt. |
| H13 | Stecker ziehen oder laufen lassen | Otti | In die Signalwacht zurückkehren und entscheiden. | Eine Schlusszeile je Ausgang; öffnet Akt IV. |

### Nebenaufgaben

| Nr | Titel | Belohnung | Was sie ändert |
|---|---|---|---|
| N6 | Jorins Schrottpresse | 1× Modden | Die Lanzenköpfe werden Bolzen für die Werkstore (eigene H13-Zeile). |
| N7 | Ilsas letztes Angebot | 200 Gold | Ilsa bietet sich selbst als Kontingent an (eigene H13-Zeile). |

## Akt IV – „Jensens Siliziumschmelze“

| Nr | Titel | Auftraggeber | Ziele | Abschluss |
|---|---|---|---|---|
| H20 | Die Siliziumschmelze | — | Jensens Siliziumschmelze betreten. | Zugang zum Endsektor hinter dem Sektortor. |
| H21 | Die Lederjacke | — | Jensen bezwingen. | Pointe 4d: „Still Indians“. |

## Sprachausgabe

Jede Figur hat eine synthetische Stimme (keine reale Person), definiert in
`docs/audio/voices.json`. Textänderungen an vertonten Zeilen werden über
`scripts/voice/render_voices.py` neu gerendert und per
`scripts/voice/qa_transcribe.py` geprüft (Goal `sloplike-cyberpunk-voicelines`).
Mit `-lang en` bleiben die Clips stumm.
