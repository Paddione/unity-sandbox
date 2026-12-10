# Goal: sloplike-campaign-opening

health_goals: none (Einmalige Neufassung des Kampagnenstarts mit eigener Illustration.)
plan_refs: [.agents/plans/sloplike-campaign-opening/tasks.md]

## Objective
Eine Werbetafel verspricht Grafikkarten. Der leere Lieferwagen darunter erklärt, weshalb Linus den Fahrtenschreiber braucht. Bild und Dialog führen zum ersten Auftrag.

## Ist-Befunde
- B1 IntroCutsceneView.Begin startet beim Anlegen einer Figur. IntroCutscene verwaltet Überspringen und den Spielstand.
- B2 H1 wird bei Linus angenommen und verlangt den Gegenstand am Wrack sowie den Sieg über den Wachroboter.

## Entscheidungen
- D1 Vereinbarter Entwurf mit Werbetafel, leerem Laderaum und beleuchteter Fahrertür.
- D2 Eine zusammenhängende Illustration erhält bewegte Bildausschnitte. Linus erklärt den Auftrag im Funk und bei der Annahme.

## Erfolgskriterien
1. Preis, leeres Wrack und Fahrerhaus sind im Bild erkennbar — Nachweis: CampaignWreck.png und Sichtprüfung.
2. Untertitel, Stimmen und Auftrag verwenden verständliche Begriffe — Nachweis: deutsche Introclips, Dialogkatalog und Questinventarprüfung.
3. Der Spielstart zeigt die Szene, Überspringen und Fortsetzen funktionieren — Nachweis: Unity-Verify mit PlayMode-Tests.

## Nicht-Ziele
- Änderungen an Bosskämpfen und Questregeln.

## Abhängigkeiten
- Vorhandener Kampagnenstart, Linus-Dialog und Unity-Editor.
