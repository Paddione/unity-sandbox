# Goal: sloplike-act-one-musk-fight

health_goals: none (Kampfinhalt, belegt durch PlayMode-Tests und Autoplay)

## Objective
Der Akt-I-Bosskampf gegen Musk läuft so: Menschform im Spawn-Intro mit Voiceline, Verwandlung in den Auto-Roboter, nach dem ersten Treffer Verwandlung in das E-Auto und Flucht. Danach folgt eine Verfolgungsjagd in der Arena: Das Auto rast mit Rammangriffen samt Warnlinie im Kreis, die Gruppe trifft es, bis die HP leer sind. Beim Wegfahren erscheint eine Tweet-Karte, in der er prahlt, letzte Season ganz oben in der Sloplike-Ladder mitgespielt zu haben, darunter spottende Retweets. Beim Sieg folgt ein „Ratio“-Tweet.

## Ist-Befunde
- B1 Akt-I-Boss heute: `KilnmotherController` (320 HP, Feuerwellen, Phase 2), Spawn über `KilnBuilder.cs:193`, Cutscene über `CutsceneDirector`, Freischaltung über `ActBossGate`.
- B2 Modelle: `art-src/hero-boss-redesign/ceo_bosses.py` (Menschform), `musk_forms.py` (Roboter `robot()`, Auto `car()`), Renders `docs/hero-boss-redesign/15`/`16`.

## Entscheidungen
- D1 (Eigner 2026-11-28) Ablauf wie im Objective; Verfolgungsjagd in der Arena statt Flucht aus dem Akt.
- D2 (Eigenentscheidung) Tweet-Karten als X-artige Parodie mit eigenem Logo-Zeichen (kein echtes X-Logo), Texte DE/EN, keine erfundenen Tatsachenbehauptungen über die Person; die Ladder-Prahlerei spielt satirisch auf die bekannte Account-Boosting-Geschichte an.
- D4 (Eigner 2026-11-28) Musk-Zeilen:
  - 1d Spawn-Intro: DE „Eine 5070 Ti? Da läuft ja nicht mal Qwen 27B in 4-Bit-Quantisierung mit brauchbarem Kontext.“ / EN "A 5070 Ti? That won't even run Qwen 27B at 4-bit quantization with usable context."
  - 1e Verwandlung zum Roboter: DE „Wie schmeckt dir Mecha-Hitler?“ / EN "How do you like Mecha-Hitler?" (Anspielung auf die Grok-Entgleisung). Geste: Faust nach oben wie beim Raketenstart, Rückenleuchten zünden, dann Rammangriff auf den Spieler.
  - 1f Kollision mit dem Spieler, dann Auto-Verwandlung und Flucht: DE „Planänderung: Das tat weh. Wir sehen uns auf X.“ / EN "Change of plans: that hurt. See you on X."
  - 1g Tweet beim Wegfahren: DE „Hab letzte Season ganz oben in der Sloplike-Ladder gespielt. Persönlich. Mit meinen eigenen Händen. 🚀“ / EN "Played top of the Sloplike ladder last season. Personally. With my own hands. 🚀"
  - 1h Spott-Retweets: DE „wer hat deinen account gespielt bro“ / „community note: nein“ / „ratio + lern skillen“; EN "who played your account bro" / "community note: no" / "ratio + learn to skill"
  - 1i Sieg-Tweet: DE „Lag. Eindeutig Lag. Mein Ping kam vom Mars.“ / EN "Lag. Clearly lag. My ping was coming from Mars." (Alternativen: Trainingsdaten-Crash, gekaufte Niederlage)
- D5 (Eigenentscheidung 2026-11-28) Keine Hitlergruß-Pose (vom Eigner gewünscht: erhobene rechte Hand). Abgelehnt, weil NS-Symbolik nicht ins Spiel kommt; zusätzlich §86a StGB, Satire-Ausnahme unsicher. Ersatzgeste siehe 1e.
- D3 (Eigenentscheidung) Rammangriff nutzt das vorhandene Telegraph-Muster (Linien-Warnung wie Ash Lancer), Treffer am Auto laufen über `EnemyHealth`; kein neues Bosssystem.

## Erfolgskriterien
1. Spawn-Intro zeigt Menschform, Voiceline, Verwandlung zum Roboter — Nachweis: PlayMode-Test der Phasenfolge, Windows-Shot.
2. Verwandlung mit Zeile 1e und Rammangriff; Kollision löst Zeile 1f aus, erster Treffer bzw. Kollision löst Auto-Verwandlung und Flucht samt Tweet-Karte aus — Nachweis: PlayMode-Test, Windows-Shot der Tweet-Karte.
3. Verfolgungsjagd mit Rammangriffen (Warnlinie) bis HP 0, danach Sieg-Tweet und Akt-I-Abschluss wie bisher — Nachweis: PlayMode-Test, Autoplay `-seed 0` Exit 0 bis `complete`, Koop-Autoplay Host+Client Exit 0.

## Nicht-Ziele
- Andere Bosse; neue Bosssysteme.

## Abhängigkeiten
- `cinderreach-hero-boss-redesign` (Modelle, Voicelines), `sloplike-story-rewrite` (Akt-I-Kontext).
