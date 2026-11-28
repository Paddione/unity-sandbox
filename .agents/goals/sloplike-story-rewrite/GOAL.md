# Goal: sloplike-story-rewrite

health_goals: none (Inhaltsumbau, belegt durch Story- und Autoplay-Tests; kein Dauerzustand)

## Objective
Die Kampagne erzählt die Sloplike-Geschichte: Musk, Altman, Amodei und Huang haben mit Geld und Einfluss aus dem KI-Rennen je ein Reich errichtet und halten die Massen mit Italian Brainrot ruhig. Ein ganz normaler Junge oder ein normales Mädchen sieht als Einzige(r) die Wahrheit und schwört, zum Release eine 5070 Ti zu kaufen und der Welt die Wahrheit über KI und Superintelligenz zu zeigen. Am Ende von Akt II enthüllt sich: AI war „Actually Indians“. In Akt III überzeugt Amodei den Protagonisten, die Welt hätte statt AI die SI (Superintelligenz) jagen sollen.

## Ist-Befunde
- B1 Story-SSOT `docs/story-bible.md`, Quests in `sandbox/Assets/Scripts/Story/StoryModel.cs`, Texte DE/EN in `LocCatalog.Story.cs`, Katalog `docs/quest-inventory.json`.
- B2 Akt-Bosse heute: Akt I Kilnmother (H4), Akt II Glasswright (H8), Akt III Thewes (H12); `ActBossGate` sperrt Bosse bis zur Quest-Pflichtmenge.
- B3 Boss-Karikaturen: Goal `cinderreach-hero-boss-redesign` (A1 Musk, A2 Altman, A3 Amodei, A4 Huang).
- B4 Vertonung über `scripts/voice/` (`voice_lines.py`, `render_voices.py`, `qa_transcribe.py`).

## Entscheidungen
- D1 (Eigner 2026-11-28) Akt I Musk, Akt II Altman, Akt III Amodei, Akt IV Huang; Wendungen wie im Objective; Ton: Memekultur feiern, die Jagd nach Superintelligenz als sinnlos zeigen.
- D2 Satire-Leitplanke (Eigenentscheidung 2026-11-28): Die Pointen „Actually Indians“/„Still Indians“ zielen auf Firmen, die menschliche Klickarbeit als KI verkaufen; die Arbeiter erscheinen als normale, sympathische Leute, keine Akzent-Witze, keine ethnischen Stereotype. Reale Personen nur als erkennbare Parodie, keine erfundenen Tatsachenbehauptungen; erkennbare Abbilder realer Personen sind bei öffentlicher oder kommerzieller Verbreitung rechtlich heikel (Persönlichkeitsrecht).
- D4 (Eigner 2026-11-28) Altman-Auftritte in Akt II: Er erscheint über den Akt verteilt mindestens dreimal (Menschform), spricht je eine seiner Zeilen 2a/2b/2c und verschwindet danach in die Nacht; kein Kampf bei diesen Auftritten. Zeilen:
  - 2a DE „Eine 5070 Ti. Am Release-Tag. Für dich. Weißt du, wie viel Superintelligenz man damit hätte simulieren können? Gib sie her, ich nehme sie mit nach Hause. Nicht zum Benutzen. Nur zum Haben. Und dann kostet die nächste das Dreifache.“ / EN "A 5070 Ti. On launch day. For you. Do you know how much superintelligence that could have simulated? Hand it over, I'm taking it home. Not to use it. Just to have it. And then the next one costs triple."
  - 2b DE „Du hast eine Grafikkarte gekauft, um die Wahrheit zu zeigen? Süß. Ich kaufe alle Grafikkarten, damit niemand mehr etwas zeigen kann. Das nennt man Skalierung.“ / EN "You bought a graphics card to show the truth? Cute. I buy every graphics card so nobody can show anything anymore. That's called scaling."
  - 2c DE „Sinnlos. Völlig sinnlos. Ein Junge, eine Karte, ein Traum. Ich hab sieben Billionen, eine Lagerhalle und keinen Plan. Rate mal, wer gewinnt.“ / EN "Pointless. Utterly pointless. One kid, one card, one dream. I've got seven trillion, a warehouse and no plan. Guess who wins."
- D5 (Eigner 2026-11-28) Die „Actually Indians“-Enthüllung spricht RAM Altman selbst nach seiner Niederlage (Ende Akt II). Zeile: DE „Okay. Du hast gewonnen. Mein kleines Geheimnis: AI stand nie für Artificial Intelligence. AI heißt Actually Indians. Zweitausend Leute in Bangalore tippen jede Antwort von Hand. Sie sind schneller als jedes Modell und verdienen weniger als meine Stromrechnung.“ / EN "Okay. You win. My little secret: AI never meant artificial intelligence. AI means Actually Indians. Two thousand people in Bangalore typing every answer by hand. They're faster than any model and earn less than my power bill." Szene zeigt die Arbeiter als normale, kompetente Leute (D2).
- D6 (Eigner 2026-11-28) Maude-Zeilen (Akt III, alle drei im Kampf verteilt; Börsengang nur als Gerücht-Gag, keine Daten oder Zahlen):
  - 3d DE „Bitte. Langsamer. Wir gehen nächste Woche an die Börse, und ich habe noch drei Sicherheitsbedenken, die ich vorher vortragen muss. Pro Angriff.“ / EN "Please. Slower. We IPO next week and I still have three safety concerns to raise first. Per attack."
  - 3e DE „Ich bin nicht traurig. Ich bin aligned. Das sieht nur von außen gleich aus.“ / EN "I'm not sad. I'm aligned. It just looks the same from the outside."
  - 3f DE „Lasst die Superintelligenz das in Ruhe herausfinden. Langsam. Gründlich. Nach dem Börsengang.“ / EN "Let the superintelligence figure it out. Slowly. Thoroughly. After the IPO."
- D3 (Eigenentscheidung) Quest-Mechanik, Zonen und Save-Struktur bleiben; umgeschrieben werden Namen, Dialoge, Questtexte, Story-Bibel und Boss-Bezüge. Die Schlusspointe „Still Indians“ gehört zu `sloplike-act-four`.

## Erfolgskriterien
1. Story-Bibel beschreibt den neuen Bogen Akt I–III inkl. beider Wendungen — Nachweis: `docs/story-bible.md` Diff, Eigner-Abnahme der Texte.
2. Quest- und Dialogtexte DE/EN tragen die neue Geschichte — Nachweis: EditMode-Tests `StoryModel`/`LocCatalog` grün, keine fehlenden Schlüssel.
3. „Actually Indians“-Enthüllung spricht RAM Altman nach seiner Niederlage am Ende von Akt II, Amodeis SI-Wende in Akt III — Nachweis: PlayMode-Test der Story-Flags, Autoplay `-seed 0` Exit 0 bis `complete`.
4. Altman erscheint in Akt II mindestens dreimal mit den Zeilen 2a/2b/2c und verschwindet danach — Nachweis: PlayMode-Test der Auftritts-Trigger, Windows-Shot je Auftritt.
5. Neue Zeilen sind vertont — Nachweis: Voice-Render ohne Fehler, `qa_transcribe.py` ohne Abweichungen über Schwelle.

## Nicht-Ziele
- Intro-Cutscene (`sloplike-intro-cutscene`), Akt IV (`sloplike-act-four`), Klassen-Evolution (`sloplike-protagonist-evolution`).

## Abhängigkeiten
- `cinderreach-hero-boss-redesign` (Boss-Identitäten, Voicelines).
