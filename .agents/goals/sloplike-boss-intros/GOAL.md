# Goal: sloplike-boss-intros

health_goals: [G-DIABLO07]
plan_refs: [.agents/plans/sloplike-boss-intros/tasks.md]

## Objective
Jeder Spieler sieht den Boss und seine angekündigten Aktionen. Der Kampf beginnt, sobald alle teilnehmenden Spieler ihr Intro beendet haben.

## Ist-Befunde
- B1 CutsceneDirector.TickInner startet Intros unter lokaler Autorität. End hebt HoldBosses lokal auf.
- B2 FrameSpawn verwendet feste Abstände und einen konstanten Fokuspunkt. Der Abt hat zusätzlich einen Timeline-Pfad.

## Entscheidungen
- D1 Alle Boss-Intros und beide Abschlussreihenfolgen im Koop prüfen.

## Erfolgskriterien
1. Boss und Aktionen sind in den Einstellungen erkennbar, danach übernimmt die Spielkamera. Nachweis durch gerenderte Aufnahmen je Intro.
2. Alle Teilnehmer sehen das Intro. Der Server verhindert Kampf bis zum letzten Abschluss. Nachweis durch Koop-Läufe mit wechselnder Abschlussreihenfolge.
3. Der Checkout besteht das Unity-Verify-Gate und die Repo-Prüfungen. Nachweis durch Testberichte.

## Nicht-Ziele
- Neue Bossfähigkeiten oder Dialoge.

## Abhängigkeiten
- Unity-Editor und spielbare Koop-Instanzen.
