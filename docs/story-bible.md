# Sloplike – Story-Bibel

Stand: 2026-12-12 (Goal `sloplike-story-throughline`: Fahrtenschreiber-Faden, H22–H24;
davor 2026-12-10 Goal `sloplike-tech-satire-dialogues`; Boss-Identitäten fix aus
`cinderreach-hero-boss-redesign` D7–D15; Visuals auf industriellem Konzern-Cyberpunk
seit `sloplike-industrial-art`). Diese Datei ist die SSOT für Welt, Figuren, Begriffe
und den erzählerischen Hintergrund. Die aktuellen Questregeln stehen im
[Questinventar](quest-inventory.json), das aus dem Spielkatalog erzeugt wird.
Quest-Kennungen, Zonen-IDs und Save-Struktur bleiben stabil; Figuren, Questtexte,
Items, UI-Texte und Dialoge sind auf Tech-Milieu-Satire im Ton der vier CEO-Bosse
umgestellt. Änderungen an Namen erst hier, dann im Code.

## Kampagnenstart

Eine Werbetafel verspricht die 5070 Ti für 700 Euro. Darunter liegt der Lieferwagen auf der Seite, der Laderaum ist leer. Linus hat die Lieferbestätigung und will wissen, wo der Wagen gehalten hat. In der Signalwacht nimmt die Figur den Auftrag bei ihm an und holt den Fahrtenschreiber aus dem Schrottsektor.

Die Spur führt durch die vier Konzern-Sektoren von Musk, Altman, Amodei und Huang. Jeder hat mit den Versprechen rund um KI sein Geschäft gemacht.

## Der Faden: der Fahrtenschreiber

Der Fahrtenschreiber speichert sechs Halte, jeder mit einem anderen Konzernschlüssel.
Jeder Boss-Sieg knackt den nächsten Halt; die Spieler lesen die Route rückwärts vom
Wrack bis zur Abfahrt: Schrottsektor (Unfall) → Kaltarchiv (Boosting-Rechnung) →
Gigafabrik (als FSD-Hardware vorverkauft, nach Musk) → Speicherpark (ins Lager
umgebucht, nach Altman) → Sektortor (aus Sicherheitsgründen angehalten, H22) →
Abfahrt Jensens Siliziumschmelze (zwölf Karten, gewogen zwölf Kilo Luftpolsterfolie).
In Akt IV zeigen die Allokationsscheine, dass dieselben zwölf Karten an Musk, Altman
und Maude verkauft wurden und die Schmelze nie verlassen haben (H23). Nach Jensen
bringen die Spieler die Palette zu Linus (H24). Übergaben je Quest, Boss-Vorahnungen
und Boss-Profile stehen im
[Beatsheet](sloplike/story-throughline/beatsheet.md).

## Die vier Sektoren (Reiche)

Das Signal der Signalwacht speist sich aus vier Konzern-Sektoren. Jeder Sektor
gehört einem Tech-Baron, jeder Akt endet bei einem von ihnen.

| Akt | Sektor | Baron | Was dort geschieht |
|---|---|---|---|
| I | Musks Gigafabrik (`Kiln`) | Musk (A1) | FSD-Frachter-Crashes, geboostete Sloplike-Ladder-Accounts, schmelzende Akkus und X-Posts vom Mars. |
| II | Altmans Speicherpark (`Barrens`) | Altman (A2) | Alle Grafikkarten und Speicherriegel werden mit sieben Billionen Dollar aufgekauft, damit niemand lokal testen kann. |
| III | Maudes Warnschild (`FenGate`) | Maude (A3, für Amodei) | Vierzigseitiges Safety-PDF, langsam, gründlich, nach dem Börsengang — und der Schwenk von AI zu SI. |
| IV | Jensens Siliziumschmelze (`Jensen`) | Huang (A4) | Lederjacken-Leviathan: „Je mehr ihr kauft, desto mehr spart ihr“ — jedes Pixel läuft auf seinem Silizium. |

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

Damit kippt die Ausgangsfrage. Die Signalwacht dachte, Hirntoast halte sie ruhig.
In Wahrheit hält Hirntoast sie nur davon ab, hinter das Terminal zu sehen.

## Satire-Leitplanke (D2, verbindlich)

- Die Pointen „Actually Indians“/„Still Indians“ zielen auf Firmen, die
  menschliche Klickarbeit als KI verkaufen. Die Arbeiter erscheinen als
  normale, sympathische Leute: keine Akzent-Witze, keine ethnischen
  Stereotype, keine erfundenen Tatsachenbehauptungen über reale Personen.
- Reale Personen und Tech-Milieu-Archetypen nur als erkennbare Parodie, keine
  erfundenen Tatsachenbehauptungen. Erkennbare Abbilder realer Personen sind bei
  öffentlicher oder kommerzieller Verbreitung rechtlich heikel
  (Persönlichkeitsrecht); der Stand gilt für private Builds.

## Ton und Sprachregeln

- Trockene Tech-Milieu- und KI-Branchen-Satire im selben Tempo wie die Boss-Zeilen —
  die Memes werden gefeiert, nicht erklärt. Kurze, bissige Sätze: 5070 Ti, Kernel,
  Pitch-Deck, FSD-Beta, Spaltmaß, Wärmebild, Safety-PDF, Börsengang, Skalierung.
- Niemand hält düstere Melodramen. Barone reden über Skalierung, Börsengänge,
  Mars-Ping und Lederjacken; die Stadtfiguren über Open-Source-Maintainer,
  VC-Aufschläge, geschmolzene Stecker und leere GPU-Paletten.
- Keine Auserwählten, keine Prophezeiung, kein erwachendes Urböses. Der Held
  ist ein ganz normaler Mensch mit einer 5070 Ti für siebenhundert Euro.
- Anrede: Die Figuren duzen die Gruppe („ihr/euch“). Prüfer Opt-In stempelt nur
  schriftlich ab.
- UI-Texte sachlich und kurz, Imperativ ohne Ausrufezeichen.
- Zahlen in vertonten Zeilen ausgeschrieben (Ausnahme: GPU-Modellnamen wie
  „5070 Ti“); UI-Zahlen mit deutschem Dezimalkomma („1,5 s“), Prozent mit
  Leerzeichen („25 %“).
- Englisch folgt sinngetreu; „Actually Indians“ und „SI“ stehen in beiden
  Sprachen gleich; „Brainrot“ heißt deutsch „Hirntoast“.

## Die Gruppe

Die Signalwacht schickt keine Helden, sie schickt einen ganz normalen Menschen:
jemanden, der zum Release eine 5070 Ti für 700 Euro kauft, um der Welt die
Wahrheit über KI und Superintelligenz zu zeigen. Kein Schicksal — nur ein
Prompt-Deck und zu wenig VRAM.

## Figuren (Tech-Milieu-Karikaturen)

### Linus „RTFM“ (`ottilie`) – Kernel-Grantler (Signalwacht)

Cholerischer Open-Source-Veteran. Hasst Closed-Source-KI-Slop, Cloud-Zwang,
gefakte Benchmarks und Jensen („schuldet ihm noch einen ganz bestimmten Finger“).
Feiert den Helden als einzigen vernünftigen Menschen weit und breit, weil er
lokal auf einer 5070 Ti für siebenhundert Euro rechnet. Zieht am Ende von Akt I
persönlich das Netzkabel am Hirntoast-Terminal über Marcs Stand.

### Marc „100x“ (`ilsabe`) – VC-Broker (Signalwacht)

Schamloser Techno-Optimist, Podcast-Bro und GPU-Scalper. Verkauft Ausrüstung als
„Series-B-Allokation“, malt Wachstumskurven mit Edding über den Seitenrand und
hat Musks siebenundvierzig Hirntoast-Terminals wegen „Engagement-Metriken“
mitfinanziert. Plant nach dem Platzen von AI und SI bereits seinen Pivot zum
„Chef-Berater für ethische Superintelligenz-Governance“.

### Steve „Teardown“ (`jorin`) – Hardware-Prüfer (Signalwacht)

Pedantischer Hardware-Tester mit Wärmebildkamera, Multimeter und Lötstation.
Wurde aus Musks Gigafabrik gefeuert, nachdem er ein fünfundvierzigminütiges
Zerlegevideo über zehn Millimeter Spaltmaß, umgelabelte Toaster-Chips und
spontan explodierende Akkus veröffentlichte. Presst Musks gefakte Bühnen-Demo-Arme
zu offenen Hardware-Bolzen ein.

### Ilya „Scale“ (`merle`) – Ex-Chef-Forscher (ab Akt II in der Signalwacht)

Geflohener Ex-Chef-Wissenschaftler aus Altmans Speicherpark. Hat jahrelang
„Feel the AGI“ gechantet, bis er nach dem Vorstands-Drama in Altmans Lagerhalle
schaute und sah, dass die Racks leer sind. Sein alter Mitgründer **Greg** ist
drüben geblieben und bewacht mit goldenem Firmen-Lanyard ungeöffnete Paletten.

### Der Geister-Pilot (`abbot`) – Akt-I-Midboss (Kaltarchiv)

`xX_HardcoreCarry_Xx`: Musks heimlich bezahlter Pro-Gamer-Booster im Keller des
Kaltarchivs, der rund um die Uhr Musks Hardcore-Charakter auf Platz eins der
Sloplike-Ladder grindet — das direkte Setup für Musks X-Flucht-Tweet.

### Prüfer Opt-In – Auftragsbrett & Compliance-Stempel (nur schriftlich)

Automatisierter Compliance-Bürokrat. Stempelt jedes Schrott-Produkt als
„vollautonom und DSGVO-konform“ ab, solange ein Haftungsausschluss in Schriftgröße
vier dranhängt.

### Die Bosse (fix, aus Boss-Redesign D7–D15)

**Musk** (Akt I, Musks Gigafabrik). Menschform, dann Auto-Roboter (eigene Form,
keine Fremd-IP), nach dem ersten Treffer keilförmiges E-Auto ohne Logos. Spottet
über die 5070 Ti („Qwen 27B in 4-Bit“), packt Mecha-Hitler aus und postet auf X,
er spiele persönlich ganz oben in der Ladder — die Niederlage sei nur Mars-Ping.

**Altman** (Akt II, Altmans Speicherpark). Menschform, dann „RAM Altman“:
Widder mit Hörnern aus Speicherriegeln, Pulloverwolle als Fell. Erscheint über
Akt II verteilt mindestens dreimal in Menschform (Zeilen 2a/2b/2c, kein Kampf)
und verschwindet danach. Nach seiner Niederlage spricht er die Enthüllung selbst
(Actually Indians).

**Maude** (Akt III, Sektortor). Für Amodei: traurige, lila Funkenwesen-Form
(eigene Form, kein echtes Logo), Drahtbrille, hält ein Warnschild mit Schnecke.
Klagt vor dem Börsengang über vierzig Seiten Sicherheitsbedenken und bittet alle,
langsamer zu machen (Zeilen 3d/3e/3f).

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
| Brainrot-Terminal | Hirntoast-Terminal (Italian-Brainrot-Endlosschleife) | Brainrot terminal |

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
- `Hollow Abbot` → Der Geister-Pilot / The Ghost Pilot
- `Cinder Thrall` → Akkuknecht / Battery Thrall
- `Ash Lancer` → Hydraulik-Lanzer / Hydraulic Lancer
- `Kiln Elite` → Takt-Schinder / Clock Enforcer
- `Kiln Warden` → Werksschutz-Bot / Plant Guard Bot
- `Shardback` → Wafer-Brecher / Waferback
- `Dune Augur` → Prompt-Seher / Prompt Augur
- `Glass Elite` → VRAM-Vogt / VRAM Warden
- `Glass Pillar` → Rack-Pylon / Rack Pylon
- `Shrine Elite` → Terminal-Wächter / Terminal Guard

### Spielsysteme

Normal / Übertaktet (`Overclocked`), Magisch / Selten / Einzigartig, Gold,
Akt I–IV, Hauptaufgabe / Nebenaufgabe, Ticket-Log (`Ticket Log`),
Prompt-Deck (`Prompt Deck`), Stim-Flask (`Stim Flask`), Energy-Shot (`Energy Shot`).

## Akt I – „Musks Gigafabrik“

Ausgangslage: Siebenundvierzig Hirntoast-Terminals dudeln in der Signalwacht,
während Musks „vollautonomer“ FSD-Frachter im Schrottsektor gegen eine Kiste
gefahren ist.

### Hauptaufgaben

| Nr | Titel | Auftraggeber | Ziele | Abschluss |
|---|---|---|---|---|
| H1 | Der leere Lieferwagen | Linus | Fahrtenschreiber am Wrack holen, Schrottbrecher ausschalten. | Kein Chip an Bord — nur eine Rechnung für Account-Boosting im Kaltarchiv. |
| H2 | Wer spielt deinen Account, Bro? | Linus | Kaltarchiv betreten, Farm-Bots zerlegen (4), Geister-Piloten ausloggen. | Login-Log beweist Musks geboosteten Ladder-Rang und Gigafabrik-Chaos. |
| H3 | Spaltmaße und Wärmebild | Linus | Mit Steve an der Lötstation sprechen, Gigafabrik betreten. | Steve warnt vor explodierenden Akkus, Demo-Lanzern und Musks Mecha-Bot. |
| H4 | Ping vom Mars | Linus | Musk in der Gigafabrik bezwingen. Finanz-Log sichern. | Musk flieht auf X („Mars-Ping“); Finanz-Log entlarvt VC-Broker Marc. |
| H5 | Siebenundvierzig Hirntoast-Feeds | Linus | Mit Marc am Stand sprechen. | Marc rechtfertigt den Hype („Alle Cookies akzeptiert“); Linus zieht den Stecker. |
| H14 | Autopilot-Revision zwei | Linus | Zwei Telemetrie-Fetzen am zweiten Frachter sichern, Schrottbrecher ausschalten. | Autopilot schaltet sich eine Millisekunde vor jedem Crash ab. |
| H15 | Das gelöschte Benchmark-Board | Linus | Drei Benchmark-Scherben im Kaltarchiv bergen, mit Linus sprechen. | Mit Diagnose-LED lesbar: Testaufgaben lagen im Trainingsdatensatz. |
| H16 | Steves zensierter Teardown | Steve | Steves Teardown-Bericht in der Gigafabrik sichern, zwei Lanzer ausschalten. | Vierzehn Chargen umgelabelter Toaster-Chips als „Supercomputer“. |
| H17 | Das Seed-Round-Term-Sheet | Linus | Mit Marc, dann mit Linus sprechen. | Marc bietet wertlose KI-Tokens an; Linus bleibt beim Commit-Log. |

### Nebenaufgaben

| Nr | Titel | Belohnung | Was sie ändert |
|---|---|---|---|
| N1 | Marcs geheimes Pitch-Deck | 150 Gold | Mit Edding gemalte Wachstumskurve (eigene H5-Zeile). |
| N2 | Die unbezahlten Maintainer | Selten | Drei Open-Source-Maintainer halten alles am Laufen (eigene H3-Zeile). |
| N3 | Bühnen-Demo-Rückruf | 1× Modden | Lanzen waren für Musks gefakte T-Shirt-Demo gedacht (eigene H4-Zeile). |
| N8 | Das gekaufte Prüfsiegel | 100 Gold | Prüfer Opt-Ins Gefälligkeits-Stempel (eigene H2-/H14-Zeile). |
| N9 | Die ewige Diagnose-LED | 60 Gold | Zwölf Jahre alte LED ohne Cloud/Abo liest H15-Fußnote (eigene H3-Zeile). |
| N10 | Spontane thermische Demontage | 80 Gold | Aufgeblähte Billig-Akkus ohne Lüfter (eigene H4-Zeile). |
| N11 | Marcs Scalper-Tabelle | 120 Gold | Aufschläge pro blauem Haken und 5070 Ti (eigene H5-Zeile). |

## Akt II – „Altmans Speicherpark“

Ausgangslage: Musks Band steht still. Ilya „Scale“ ist nach dem Vorstands-Drama
aus Altmans Speicherpark geflohen: Altman kauft mit sieben Billionen Dollar jede
Grafikkarte auf, damit niemand lokal rechnen kann.

Altman-Auftritte (D4): Er erscheint über Akt II verteilt dreimal in Menschform,
spricht je eine Zeile (2a/2b/2c) und verschwindet danach. Kein Kampf.

### Hauptaufgaben

| Nr | Titel | Auftraggeber | Ziele | Abschluss |
|---|---|---|---|---|
| H6 | Sieben Billionen, null Karten | Ilya | Altmans Speicherpark betreten. | Ilya erklärt Altmans GPU-Hortung und Mitgründer Greg. |
| H7 | Menschliche Latenz | Ilya | Prompt-Seher ausschalten (3). | Optiken zeigen Tippfehler und Teepausen im „KI“-Datenstrom. |
| H8 | RAM Altman | Ilya | RAM Altman bezwingen. | Altman gesteht am Boden: Actually Indians. |
| H9 | Actually Indians | Linus/Ilya | Mit beiden sprechen. | Ilya und Linus verarbeiten die Beichte; Maude taucht am Sektortor auf. |
| H18 | Tippfehler im Datenstrom | Ilya | Zwei Prompt-Optiken bergen, mit Ilya sprechen. | Rückkanal beweist echte Menschen an Tastaturen. |
| H19 | Keynote-Attrappen | Ilya | Drei Dummy-Wafer an den Rack-Pylonen bergen. | Reine Fotoshooting-Attrappen mit Lager-Inventarnummer. |

### Nebenaufgaben

| Nr | Titel | Belohnung | Was sie ändert |
|---|---|---|---|
| N4 | Präsident Greg | 250 Gold | Greg aus dem Keynote-Koma geholt (eigene H9-Zeile). |
| N5 | Echtzeit-Hype-Tracker | Einzigartig | Marc will Prompt-Optiken für Dynamik-Preise (eigene H9-Zeile). |
| N12 | Gregs Firmen-Rollkoffer | 150 Gold | Ilya behält Gregs Rolle als Mahnmal (eigene H9-Zeile). |
| N13 | Das fünfte Dashboard-Auge | 200 Gold | Marc überwacht jeden Klick; Linus hängt Sniffer dran (eigene H9-Zeile). |
| N14 | Gregs Mitarbeiter-Wafer | 100 Gold | Greg wusste, dass die Racks leer waren (eigene H18-Zeile). |
| N15 | Marcs Hirntoast-Tarifliste | 150 Gold | Governance-Vertrag nennt Marcs Terminal-Gebühr (eigene H9-Zeile). |

## Akt III – „Maudes Warnschild“

Ausgangslage: Nach „Actually Indians“ blockiert Maude das Sektortor mit einem
vierzigseitigen Safety-PDF, einem Schnecken-Schild und dem Schwenk zu SI —
dahinter wartet Jensen in seiner Siliziumschmelze.

### Hauptaufgaben

| Nr | Titel | Auftraggeber | Ziele | Abschluss |
|---|---|---|---|---|
| H10 | Die letzte Standup-Runde | Linus | Mit Linus, Ilya, Marc, Steve sprechen. | Alle vier sind sich einig: Sektortor räumen, weiter zu Jensen. |
| H11 | Die vierzigseitige Warnung | Ilya | Drei Safety-Fußnoten am Sektortor einsammeln. | Führen direkt zu Maudes Schnecken-Warnschild. |
| H22 | Die angehaltene Fracht | Steve | Den Sperrvermerk an der Schranke am Sektortor sichern, bei Steve abgeben. | Halt zwei (angehalten bis nach dem Börsengang) und die Abfahrt: Jensens Siliziumschmelze. |
| H12 | Die Safety-Warnerin | Linus | Maude am Sektortor bezwingen. | Ihr Warnschild fällt. |
| H13 | Stecker ziehen oder laufen lassen | Linus | In die Signalwacht zurückkehren, mit Linus sprechen, entscheiden. | Linus: Die Karten haben die Schmelze nie verlassen. Schließt Akt III ab und öffnet Akt IV. |

### Nebenaufgaben

| Nr | Titel | Belohnung | Was sie ändert |
|---|---|---|---|
| N6 | Steves finale Schrottpresse | 1× Modden | Demo-Greifer werden offene Hardware-Bolzen (eigene H10-Zeile). |
| N7 | Marcs Ethik-Beratervertrag | 200 Gold | Marc plant Pivot zum Superintelligenz-Berater (eigene H10-Zeile). |

## Akt IV – „Jensens Siliziumschmelze“

| Nr | Titel | Auftraggeber | Ziele | Abschluss |
|---|---|---|---|---|
| H20 | Die Siliziumschmelze | Linus (Funk) | Jensens Siliziumschmelze betreten. | Zugang zum Endsektor hinter dem Sektortor. |
| H23 | Zwölf Karten, drei Käufer | Linus (Funk) | Drei Allokationsscheine an den Wafer-Racks sichern. | Dieselben zwölf Karten an Musk, Altman und Maude verkauft; Jensen erscheint. |
| H21 | Die Lederjacke | Linus (Funk) | Jensen bezwingen. | Pointe 4d: „Still Indians“. |
| H24 | Zugestellt | Linus | In der Signalwacht mit Linus sprechen. | Die eigene 5070 Ti ist echt; Linus' Zeile zeigt die H13-Folge (Terminals aus oder an). |

## Sprachausgabe

Jede Figur hat eine synthetische Parodiestimme (keine reale Person), definiert in
`docs/audio/voices.json`. Text- oder Stimmänderungen an vertonten Zeilen werden
über `scripts/voice/render_voices.py` neu gerendert und per
`scripts/voice/qa_transcribe.py` geprüft. Mit `-lang en` bleiben die Clips stumm.
