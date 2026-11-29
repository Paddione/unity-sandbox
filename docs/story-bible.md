# Sloplike – Story-Bibel

Stand: 2026-11-29 (Goal `sloplike-story-rewrite`; Boss-Identitäten fix aus
`cinderreach-hero-boss-redesign` D7–D15). Diese Datei ist die SSOT für Welt,
Figuren, Begriffe und den erzählerischen Hintergrund. Die aktuellen
Questregeln stehen im [Questinventar](quest-inventory.json), das aus dem
Spielkatalog erzeugt wird. Quest-Kennungen, Zonen und Save-Struktur bleiben
stabil (nur Namen, Dialoge, Questtexte und Boss-Bezüge sind umgeschrieben).
Änderungen an Namen erst hier, dann im Code.

## Prämisse in drei Sätzen

Musk, Altman, Amodei und Huang haben mit Geld und Einfluss aus dem KI-Rennen
je ein Reich errichtet und halten die Massen mit Italian Brainrot ruhig. Ein
ganz normaler Junge oder ein normales Mädchen sieht als Einzige(r) die
Wahrheit und schwört, zum Release eine 5070 Ti zu kaufen und der Welt die
Wahrheit über KI und Superintelligenz zu zeigen. Die Jagd nach
Superintelligenz ist sinnlos — genau das feiert das Spiel als Memekultur.

## Die Reiche

Das Licht der Wacht entsteht in vier Reichen. Jedes Reich gehört einem Baron,
jeder Akt endet bei einem von ihnen.

| Akt | Reich | Baron | Was dort geschieht |
|---|---|---|---|
| I | Musks Autofabrik (Glutofen) | Musk (A1) | Chip-Karren, Bestellbücher, ein Ofen, der nie ausgeht. |
| II | Altmans Speicherreich (Glasbrache) | Altman (A2) | Alle Grafikkarten werden aufgekauft, damit niemand mehr etwas zeigen kann. |
| III | Maudes Warnschild (Moortor) | Maude (A3, für Amodei) | Sicherheitsbedenken, langsam, gründlich, nach dem Börsengang. |
| IV | Huangs Lederjacken-Reich | Huang (A4) | Eigenes Folge-Goal (`sloplike-act-four`); hier nur angeteasert. |

Historischer Kern: Glasmacher brauchten früher Pottasche aus verbrannten
Wäldern. In Sloplike ist das Holz ausgegangen — und die Karten auch.

## Die Wahrheit hinter den Reichen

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

Damit kippt die Ausgangsfrage. Die Wacht dachte, Brainrot halte sie ruhig.
In Wahrheit hält Brainrot sie nur davon ab, hinzusehen.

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

- Düster, knapp, konkret — aber die Meme werden gefeiert, nicht erklärt.
  Kurze Sätze, Dinge statt Abstrakta: Karren, Ruß, Siegel, Karte, Speicher.
- Niemand hält Monologe über das Böse. Barone reden über Skalierung,
  Börsengänge und Preise. Figuren reden über Arbeit, Schulden, Wetter, Karten.
- Keine Auserwählten, keine Prophezeiung, kein erwachendes Urböses. Der Held
  ist ein ganz normaler Junge oder ein ganz normales Mädchen mit einer 5070 Ti.
- Ironie trocken: bei Ilsabe, bei Altman (Skalierung), bei Maude (Bedenken).
- Anrede: Die Figuren duzen die Gruppe („ihr“). Der Vogt siezt schriftlich.
- UI-Texte sachlich und kurz, Imperativ ohne Ausrufezeichen.
- Zahlen mit deutschem Dezimalkomma („1,5 s“), Prozent mit Leerzeichen („25 %“).
- Englisch folgt sinngetreu; „Actually Indians“, „Brainrot“ und „SI“ stehen in
  beiden Sprachen gleich.

## Die Gruppe

Die Wacht schickt keine Helden, sie schickt einen ganz normalen Jungen oder
ein ganz normales Mädchen: jemand, der zum Release eine 5070 Ti kauft, um der
Welt die Wahrheit über KI und Superintelligenz zu zeigen. Kein Training, kein
Schicksal — nur ein Karrenplatz und ein Traum.

## Figuren

### Ottilie Wachs – Lampenwärterin (Laternenwacht)

Zählt jeden Abend die Brainrot-Laternen und kennt jede beim Namen der
Familie, über deren Tür sie hängt. Fromm aus Gewohnheit, praktisch aus Not.
Am Ende von Akt I löscht sie die erste Laterne mit eigener Hand.

### Ilsabe Krumm – Händlerin (Laternenwacht)

Freundlich, schnell im Kopf, nie verlegen. Spricht in Verwaltungswörtern:
„Abgabe“, „Spender“, „Ausgleich“. Handelt weiter, auch nachdem die Gruppe
alles weiß. Gerade das soll unbequem sein.

### Jorin Hagedorn – Schmied (Laternenwacht)

War Lehrling in Musks Fabrik und hat die Lanzen der Aschenlanzer geschmiedet.
Ist gegangen, als die ersten Knechte noch atmeten. Wortkarg. Bittet nicht um
Vergebung, sondern darum, seine Arbeit zurückzubekommen.

### Merle Sandkamp – Karrnerin (ab Akt II in der Laternenwacht)

Fuhr Chips von der Fabrik in die Glasbrache. Als Altman jede Karte aufkaufte,
kam sie mit leerem Karren zurück. Ihr Bruder Tamm ist in der Brache
geblieben. Sie will ihn nicht retten. Sie will, dass er aufhört.

### Vogt Anselm Dreher – Auftragsbrett (nur schriftlich)

Tritt nie auf. Seine Anschläge am Auftragsbrett sind höflich, gesiezt und
sauber gesiegelt.

### Die Bosse (fix, aus Boss-Redesign D7–D15)

**Musk** (Akt I, Autofabrik). Menschform, dann Auto-Roboter (eigene Form, keine
Fremd-IP), nach dem ersten Treffer keilförmiges E-Auto ohne Logos. Will alles
mit nach Hause nehmen — nicht zum Benutzen, nur zum Haben.

**Altman** (Akt II, Speicherreich). Menschform, dann „RAM Altman“: Widder mit
Hörnern aus Speicherriegeln, Pulloverwolle als Fell. Erscheint über Akt II
verteilt mindestens dreimal in Menschform (Zeilen 2a/2b/2c, kein Kampf dabei)
und verschwindet danach in die Nacht. Nach seiner Niederlage spricht er die
Enthüllung selbst (Actually Indians).

**Maude** (Akt III, Moortor). Für Amodei: traurige, lila Funkenwesen-Form
(eigene Form, kein echtes Logo), behält Darios Drahtbrille, hält ein
Warnschild mit Schnecke. Klagt vor dem Börsengang über Sicherheitsbedenken
und bittet alle, langsamer zu machen (Zeilen 3d/3e/3f, alle drei im Kampf
verteilt). Der Börsengang ist nur ein Gerücht-Gag, keine Daten, keine Zahlen.

**Huang** (Akt IV, eigenes Goal). „Lederjacken-Leviathan“: riesiges Biest in
viel zu enger glänzender Lederjacke, Grafikkarten mit grün glühenden Lüftern
auf dem Rücken (ohne Markenlogos). Hier nur angeteasert.

## Glossar (verbindlich)

Interne Bezeichner bleiben englisch. Diese Tabelle regelt Anzeigenamen.

### Orte

| Intern / alt | Deutsch |
|---|---|
| Sloplike | Sloplike (Produkt- und Landschaftsname, unverändert) |
| Lantern Hold | Laternenwacht |
| Ashen Fen | Aschenmoor |
| Fen Gate | Moortor |
| Sunken Ossuary | Versunkenes Beinhaus (stilles Archiv) |
| Cinder Kiln | Musks Autofabrik (intern Glutofen) |
| Glass Barrens | Altmans Speicherreich (intern Glasbrache) |
| Brainrot-Laterne | Laterne mit Italian-Brainrot-Schleife |

### Reiche und Barone

| Intern | Deutsch |
|---|---|
| musk | Musk (Autobauer) |
| altman | Altman (Speicherbaron) |
| maude | Maude (Warnerin, für Amodei) |
| huang | Huang (Jackenbaron) |
| Actually Indians | Actually Indians (beide Sprachen) |
| SI | SI = Superintelligenz (beide Sprachen) |

### Gegner (unverändert, mechanisch)

Hülle, Moorschläger, Aschenhüne, Knochenwächter, Der Hohle Abt,
Schlackenknecht, Aschenlanzer, Ofenschinder, Ofenwächter, Scherbenrücken,
Dünenseher, Glasvogt, Glassäule.

### Spielsysteme

Normal / Entfacht, Magisch / Selten / Einzigartig, Gold, Akt I / Akt II /
Akt III, Hauptaufgabe / Nebenaufgabe, Fuhrbuch (Quest-Log).

### Story-Begriffe

| Begriff | Bedeutung |
|---|---|
| Brainrot | Endlosschleifen in den Laternen, halten die Massen ruhig |
| 5070 Ti | Die Karte, die der Held zum Release kauft, um die Wahrheit zu zeigen |
| Skalierung | Altmans Wort dafür, alle Karten zu kaufen, damit niemand mehr zeigt |
| Spende | Ilsabes Wort für einen Menschen, den die Wacht der Fabrik gab |
| Bestellbuch | Musks Brennbuch mit allen Namen und Spendern |

## Akt I – „Musks Autofabrik“

Ausgangslage: Seit vierzig Tagen kommt kein Chip-Karren aus Musks Fabrik. In
der Laternenwacht ist die erste Brainrot-Laterne erloschen.

### Hauptaufgaben

| Nr | Titel | Auftraggeber | Ziele | Abschluss |
|---|---|---|---|---|
| H1 | Der letzte Frachtkarren | Ottilie | Chip-Karren im Aschenmoor finden (Frachtbrief), Moorschläger erschlagen. | Frachtbrief bei Ottilie abgeben. Der Karren war leer. |
| H2 | Das stille Archiv | Ottilie | Beinhaus betreten, Knochenwächter zerschlagen (4), Abt bezwingen. | Das Brevier des Abts wird beim Kill gefunden. |
| H3 | Lest die Namen | Ottilie | Mit Jorin über die Fabrik sprechen, Fabrik betreten. | Ottilie erkennt in den Bestellisten Namen aus der Wacht, die noch lebten. Wendung 1. |
| H4 | Der Mann im Ofen | Ottilie | Musk bezwingen. Das Bestellbuch aufheben (fällt beim Kill). | Bestellbuch zu Ottilie bringen. Wendung 2: Ilsabes Hand, Vogts Siegel. |
| H5 | Siebenundvierzig | Ottilie | Mit Ilsabe sprechen. | Ottilie löscht die Laterne über Ilsabes Tür. Akt I abgeschlossen. |
| H14 | Der zweite Karren | Ottilie | Zwei Fuhrfetzen am zweiten Chip-Karren finden, Moorschläger erschlagen. | Die Schrift ist jünger als der erste Frachtbrief — das Siegelband fehlt. |
| H15 | Die siebte Tafel | Ottilie | Drei Tafelbruchstücke bergen, mit Ottilie sprechen. | Die siebte Tafel nennt keinen Toten, sondern eine Schuld. |
| H16 | Jorins Liste | Jorin | Fuhrliste in der Fabrik finden, zwei Aschenlanzer erschlagen. | Es sind Jorins Lieferungen. |
| H17 | Das zweite Siegel | Ottilie | Mit Ilsabe, dann mit Ottilie sprechen. | Zwei Siegel nebeneinander: Vogt und Ilsabe. Ottilie entscheidet. |

### Nebenaufgaben

| Nr | Titel | Belohnung | Was sie ändert |
|---|---|---|---|
| N1 | Ilsabes Lieferbuch | 150 Gold | Das Lieferbuch listet Chips, die nie ein Karren gefahren hat (eigene H4-Zeile). |
| N2 | Die stillen Brüder | Selten | Die Knochenwächter haben Namen (eigene H3-Zeile). |
| N3 | Hagedorns Spitzen | 1× Umschmieden | Jorin wusste, wofür die Lanzen waren (eigene H4-Zeile). |
| N8 | Vogts Bote | 100 Gold | Das Band trägt das Siegel des Vogts (eigene H2-Zeile). |
| N9 | Das wache Licht | 60 Gold | Ein Grablicht, das nie erlosch (eigene H3-Zeile). |
| N10 | Schlackeglut | 80 Gold | Die Knechte wollten nichts bewachen (eigene H4-Zeile). |
| N11 | Ilsabes Preis | 120 Gold | Eine Seite nennt einen Preis pro Name (eigene H5-Zeile). |

## Akt II – „Altman Speicherreich“

Ausgangslage: Die Feuer in der Fabrik sind erloschen. Altman hat alle
Grafikkarten gekauft. Merle kommt mit leerem Karren aus der Glasbrache.

Altman-Auftritte (D4): Er erscheint über den Akt verteilt mindestens dreimal
in Menschform, spricht je eine Zeile (2a/2b/2c) und verschwindet danach in
die Nacht. Kein Kampf bei diesen Auftritten.

### Hauptaufgaben

| Nr | Titel | Auftraggeber | Ziele | Abschluss |
|---|---|---|---|---|
| H6 | Die letzte Fuhre | Merle | Glasbrache betreten. | Merle erzählt von Altman und Tamm. |
| H7 | Scherben lesen | Merle | Dünenseher erschlagen (3). | Die Sehgläser zeigen die Wacht von außen. |
| H8 | RAM | Merle | Altman, den Widder aus Speicherriegeln, bezwingen. | Altman liegt am Boden — und hat ein kleines Geheimnis. |
| H9 | Wessen Licht | Ottilie/Merle | Mit beiden sprechen. | Altman spricht die Enthüllung: Actually Indians. |
| H18 | Was im Glas liegt | Merle | Zwei Sehgläser bergen, mit Merle sprechen. | Die Gläser zeigen Hüllen, die zum Licht ziehen. |
| H19 | Die Ordnung der Scherben | Merle | Drei Glasscherben bergen. | Die Scherben passen aneinander und nennen Namen. |

### Nebenaufgaben

| Nr | Titel | Belohnung | Was sie ändert |
|---|---|---|---|
| N4 | Tamm | 250 Gold | Tamm war ein Glasvogt (eigene H9-Zeile). |
| N5 | Was die Seher sahen | Einzigartig | Ilsabe plant die nächste Spende (eigene H9-Zeile). |
| N12 | Tamms Rad | 150 Gold | Tamm fuhr die letzte Fuhre selbst (eigene H9-Zeile). |
| N13 | Das fünfte Glas | 200 Gold | Mit fünf Gläsern liest Ilsabe die Nächte der Hüllen (eigene H9-Zeile). |
| N14 | Tamms Scherbe | 100 Gold | Die Scherbe trägt Tamms Namen (eigene H19-Zeile). |
| N15 | Die nächste Spende | 150 Gold | Eine Seite nennt einen Preis pro Laterne (eigene H9-Zeile). |

## Akt III – „Maudes Warnschild“

Ausgangslage: Altman hat gesprochen. Die Wacht schickt die Fuhre zum Moortor.
Maude steht dort mit ihrem Warnschild und bittet alle, langsamer zu machen.

Amodeis SI-Wende (D6-Kontext): Amodei überzeugt den Helden, die Welt hätte
statt AI die SI jagen sollen. Darum lässt Maude die Superintelligenz alles in
Ruhe herausfinden: langsam, gründlich, nach dem Börsengang.

### Hauptaufgaben

| Nr | Titel | Auftraggeber | Ziele | Abschluss |
|---|---|---|---|---|
| H10 | Die letzte Nacht in der Wacht | Ottilie | Mit Ottilie, Merle, Ilsabe, Jorin sprechen. | Die Wacht schickt die Fuhre zum Moortor. |
| H11 | Glut am Moortor | Merle | Drei Glutspuren am Moortor deuten. | Die dritte Spur nennt Maude. |
| H12 | Die Warnerin | Ottilie | Maude am Moortor bezwingen. | Ihr Warnschild fällt. |
| H13 | Zerschlagen oder halten | Ottilie | In die Wacht zurückkehren und entscheiden. | Eine Schlusszeile je Ausgang bei gleichem Durchlauf. |

### Nebenaufgaben

| Nr | Titel | Belohnung | Was sie ändert |
|---|---|---|---|
| N6 | Jorins Einschmelzen | 1× Umschmieden | Die Spitzen werden Nägel für die Fensterläden (eigene H13-Zeile). |
| N7 | Ilsabes letztes Angebot | 200 Gold | Ilsabe bietet sich selbst gegen Glas (eigene H13-Zeile). |

### Die Entscheidung (H13)

- Zerschlagen: „Dann löscht sie eine Laterne nach der anderen. Bei jeder nennt sie einen Namen, und bei jedem Namen wird es draußen einen Schritt leiser.“
- Halten: „Dann hängt sie die Scherbe zurück an die Tür. Das Licht flackert weiter im Takt eines Atems, und draußen warten sie. Sie haben Zeit.“

## Sloplike-Wendungen (vertont, `bark.*`)

| Anlass | Sprecher | Zeile (DE) |
|---|---|---|
| Akt II, 1. Auftritt | Altman | „Eine 5070 Ti. Am Release-Tag. Für dich. … Und dann kostet die nächste das Dreifache.“ |
| Akt II, 2. Auftritt | Altman | „Du hast eine Grafikkarte gekauft, um die Wahrheit zu zeigen? Süß. … Das nennt man Skalierung.“ |
| Akt II, 3. Auftritt | Altman | „Sinnlos. Völlig sinnlos. … Ich hab sieben Billionen, eine Lagerhalle und keinen Plan. Rate mal, wer gewinnt.“ |
| Akt II, nach Niederlage | Altman | „Okay. Du hast gewonnen. … AI heißt Actually Indians. …“ |
| Akt III, im Kampf | Maude | „Bitte. Langsamer. … Pro Angriff.“ |
| Akt III, im Kampf | Maude | „Ich bin nicht traurig. Ich bin aligned. …“ |
| Akt III, im Kampf | Maude | „Lasst die Superintelligenz das in Ruhe herausfinden. … Nach dem Börsengang.“ |

Volle Zeilen: `LocCatalog.Story.cs` (`bark.altman.*`, `bark.maude.*`),
Stimmen: `docs/audio/voices.json` (`altman`, `maude` — generische
Parodiestimmen, keine echten Personen).

## Dialog- und Questtexte

Questtitel, Zusammenfassungen und Ziele (`quest.*` in `LocCatalog.Story.cs`)
tragen die Sloplike-Geschichte. Die ausführlichen Dialogzeilen
(`LocCatalog.Dialog.cs`) folgen im Dialog-Pass; bis dahin sprechen die
NPCs teils noch alte Namen — das Fuhrbuch (Quest-Log) ist die Wahrheit.

## Sprachausgabe

Jede Figur hat eine synthetische Stimme (keine reale Person), definiert in
`docs/audio/voices.json`: Ottilie, Ilsabe, Jorin, Merle, Erzähler, Abt —
sowie neu `altman` (glatter Gründer-Ton) und `maude` (leise, besorgte
Warnerin). Textänderung an einer Zeile macht ihren Clip ungültig, neu rendern
mit `scripts/voice/render_voices.py`. Mit `-lang en` bleiben die Clips stumm.

## Zwischentexte

| Anlass | Titel | Text |
|---|---|---|
| Musk besiegt (Akt I) | AKT I ABGESCHLOSSEN | Zum ersten Mal seit drei Generationen kühlt der Ofen aus. Dahinter liegt Altmans Speicherreich offen. |
| Altman besiegt (Akt II) | DIE ENTHÜLLUNG | Altman liegt am Boden und lächelt. „Okay. Du hast gewonnen. Mein kleines Geheimnis …“ |
| Maude besiegt (Akt III) | DIE WARNUNG IST STILL | Das Warnschild liegt im Staub. Zum ersten Mal seit vierzig Tagen ist es am Moortor leise. |
| H13 entschieden | AKT III ABGESCHLOSSEN | Die Wacht hat entschieden: zerschlagen oder halten. Der Durchlauf bleibt gleich, nur die letzte Zeile nicht. |
| Akt II beginnt | AKT II – ALTMANS SPEICHERREICH | Ein leerer Karren rollt durch das Moortor. Alle Karten sind weg. Die Frau darauf hat seit Tagen niemanden gesehen, der noch zeigt. |
