# Goal: sloplike-landmarks

health_goals: [G-DIABLO03]
plan_refs: [.agents/plans/sloplike-landmarks/tasks.md]

## Objective
Spieler erkennen die sechs Schauplätze an Bodenstruktur, Farbe und einem eigenen Konzernzeichen. Die Zeichen greifen die Satire des Spiels auf und lassen die Sicht auf Kämpfe frei.

## Ist-Befunde
- B1 Die Weitwinkelbilder unter docs/sloplike/look-scorecard/after/ zeigen ähnliche Stahlplatten in vier Bereichen.
- B2 art-src/industrial-zones/surfaces.py erzeugt fünf Bodenmaterialien. Hold und Fen teilen sich eines.

## Entscheidungen
- D1 Alle sechs Orte erhalten eigene Bodenzeichen. Vertiefungen, Kantenlicht und Materialwechsel geben den Flächen mehr Tiefe.
- D2 Der bestehende Unity-Check wird um gezielte Tests ergänzt.

## Erfolgskriterien
1. Alle sechs Zeichen unterscheiden sich in Motiv und Text — Nachweis durch eine Bildübersicht und Unity-Tests.
2. Fünf Bodenmaterialien zeigen eigene Strukturen — Nachweis durch Vergleichsbilder der Texturen.
3. Die Zeichen haben keine Kollision und erscheinen nur in der Spielwelt — Nachweis durch Unity-Tests.

## Nicht-Ziele
- Änderungen an HUD, Bossmechaniken, Dialogen oder Laufwegen.

## Abhängigkeiten
- Unity und Blender im lokalen Checkout.
