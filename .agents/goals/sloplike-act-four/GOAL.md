# Goal: sloplike-act-four

health_goals: none (Inhaltsausbau, belegt durch Autoplay und PlayMode)

## Objective
Akt IV ist spielbar: eine neue Zone von Jensen Huang, eigene Quests, Jensen als Finalboss (Menschform, Verwandlung in das Lederjacken-Monster). Nach seinem Sieg folgt die Schlusspointe: SI war „Still Indians“.

## Ist-Befunde
- B1 Heute drei Akte, `ActProgress`/`ActBossGate` kennen Akt I–III; Thewes ist Finalboss (H12), danach Entscheidung H13.
- B2 Jensen-Modelle entstehen im Goal `cinderreach-hero-boss-redesign` (Kriterium 3/6).

## Entscheidungen
- D1 (Eigner 2026-11-28) Akt IV als eigenes Goal jetzt; Jensen ist Finalboss, Pointe nach seinem Sieg.
- D2 Satire-Leitplanke (Eigenentscheidung 2026-11-28): Die Pointen „Actually Indians“/„Still Indians“ zielen auf Firmen, die menschliche Klickarbeit als KI verkaufen; die Arbeiter erscheinen als normale, sympathische Leute, keine Akzent-Witze, keine ethnischen Stereotype. Reale Personen nur als erkennbare Parodie, keine erfundenen Tatsachenbehauptungen; erkennbare Abbilder realer Personen sind bei öffentlicher oder kommerzieller Verbreitung rechtlich heikel (Persönlichkeitsrecht).
- D4 (Eigner 2026-11-28) Jensen-Zeilen:
  - 4a Spawn-Intro: DE „Je mehr ihr kauft, desto mehr spart ihr. Leider nicht euer Leben.“ / EN "The more you buy, the more you save. Not your lives, though."
  - 4b Verwandlung zum Lederjacken-Leviathan: DE „Die Jacke bleibt an. Die Handschuhe ziehe ich aus.“ / EN "The jacket stays on. The gloves come off."
  - 4c Im Kampf: DE „Jedes Pixel dieser Welt läuft auf meinem Silizium.“ / EN "Every pixel in this world runs on my silicon."
  - 4d Nach dem Sieg (Schlusspointe): DE „Du willst ‚Superintelligenz‘? Was habe ich damit zu tun? Ich bin nur wegen der Frauen hier, steht doch in der Zeitung. Wenn du mich fragst, steht SI für ‚Still Indians‘. Die Brüder sind einfach preiswert.“ / EN "You want 'superintelligence'? What's that got to do with me? I'm only here for the women, it's in the papers. If you ask me, SI stands for 'Still Indians'. The guys are just cheap."
- D5 (2026-11-28) 4d bezieht sich mit „steht doch in der Zeitung“ auf reale Berichterstattung über gemeldete Affären mit Mitarbeiterinnen (ZDFheute, „Nvidia-Chef Jensen Huang: Ein CEO als Sicherheitsrisiko“, Nils Metzger, 27.11.2026, Formulierung dort „offenbar“). Der Satz bleibt als Anspielung auf diese Berichte, ohne Details hinzuzuerfinden; ein erster Ersatzvorschlag des Agenten („Schaufeln“) beruhte auf fehlender Kenntnis des Berichts und ist verworfen.
- D3 (Eigenentscheidung) Zone, Gegner und Quests nutzen die vorhandenen Systeme (Layout-Builder, Encounter, `ActBossGate`); Save-Migration nur falls neue Felder nötig.

## Erfolgskriterien
1. Akt IV ist nach Akt III erreichbar und hat eigene Zone und Quests — Nachweis: PlayMode-Test, Autoplay bis Jensen.
2. Jensen-Kampf mit Verwandlung im Spawn-Intro und Schlusspointe „Still Indians“ — Nachweis: PlayMode-Test, Windows-Shots, Voice-QA.
3. Spiel endet mit neuem Abschluss — Nachweis: Autoplay `-seed 0` Exit 0 bis `complete`.

## Nicht-Ziele
- Neues Bosssystem oder neue Arena-Mechaniken.

## Abhängigkeiten
- `cinderreach-hero-boss-redesign`, `sloplike-story-rewrite`.
