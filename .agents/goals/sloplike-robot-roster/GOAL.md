# Goal: sloplike-robot-roster

health_goals: none (einmalige Kampagnenerweiterung mit Szenen- und Kampfregressionstests)
plan_refs: [docs/sloplike/robot-roster/tasks.md]

## Objective
Drei weitere Maschinen treten einzeln und später gemeinsam in der Kampagne auf. Das Planinventar beschreibt die sieben Roboter und ihre Gegenreaktionen.

## Ist-Befunde
- B1 IndustrialRobot und IndustrialRobotBuilder stellen vier vorhandene Gegner.
- B2 Die freigegebenen Boss-Renderstände stehen im Fortschritt von cinderreach-hero-boss-redesign.

## Entscheidungen
- D1 Drei getrennte Einführungen und späterer Mischkampf, vom Eigner gewählt.
- D2 Das Inventar steht ausschließlich im Plan außerhalb des Spiels.
- D3 Veraltete Entwürfe mit freigegebenem Nachfolger aus dem Artbestand entfernen.
- D4 (Eigner 2026-11-29) Umsetzung freigegeben. Die opencode-Session mit dem Lock auf `feature/sloplike-robot-roster` lief nicht mehr, Claude Code übernimmt ihren unfertigen Stand.
- D5 (Eigenentscheidung 2026-11-29) Taktmeister und Pulsdrohne richten jeden Auftrag auf ihr Ziel aus (`Destination` = Zielpunkt). Ohne Ausrichtung wäre jeder Angriff von hinten gefahrlos. Der Lastenriese stampft an Ort und Stelle.
- D6 (Eigenentscheidung 2026-11-29) Das Rudel bleibt in der Szene aktiv gespeichert, `RobotGroupGate` versteckt es zur Laufzeit über `ActBossGate.MayHide`. NGO spawnt nur aktive In-Scene-Objekte, ein inaktiv gespeichertes Rudel bliebe für Koop-Clients unsichtbar.

## Erfolgskriterien
1. Drei neue Silhouetten, Angriffe und Gegenreaktionen — Nachweis: EditMode- und PlayMode-Suiten.
2. Der Mischkampf wartet auf die Einzelbegegnungen — Nachweis: Szenenreferenzen und PlayMode-Test.
3. Ein Plan führt alle sieben Typen und die Bereinigung auf — Nachweis: docs/sloplike/robot-roster/tasks.md und Git-Diff.

## Nicht-Ziele
- Neue Inventar-Oberfläche oder reale Robotersteuerung.

## Abhängigkeiten
- Vier implementierte Roboter und bestehendes HUD.
