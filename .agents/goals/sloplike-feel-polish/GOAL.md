# Goal: sloplike-feel-polish

health_goals: [G-DIABLO03, G-DIABLO06]
plan_refs: [.agents/plans/sloplike-feel-polish/tasks.md]

## Objective
Jedes wichtige Spielereignis antwortet sichtbar, hörbar und in der Bewegung: Aufheben, Gold, Seltenheitsdrop, Treffer, Tod eines Gegners, eigener Schaden, Levelaufstieg, Quest-Abschluss, Zonenwechsel, Wegpunkt-Reise, Tod und Wiederkehr. Balken gleiten statt zu springen. Das gilt auch für Koop-Clients.

## Ist-Befunde
- B1 `Scripts/DiabloJuice.cs` liefert Schadenszahlen, Krits, Partikel-Bursts und Trauma-Screenshake (respektiert `DiabloSettings.ScreenShake`); `Core/HitStop.cs` und `EnemyHealth.PlayHitReaction` (0,07 s) existieren aus `sloplike-combat-feel`.
- B2 Der XP-Balken gleitet (`DiabloProgression.cs:293`), Lebenskugel, Zielbalken und Boss-Balken springen (`DiabloLifeGlobe.cs:80`, `DiabloTargetBar.cs:70`, `DiabloTargetBar.cs:201`).
- B3 Level-up hat `LevelUpMoment` (`DiabloProgression.cs:247`) und `LevelUp.wav`; ob die Sequenz Flash, Banner-Überschwinger und Burst nach `craft-game-floors/references/game-feel.md` erfüllt, ist ungeprüft.
- B4 Es gibt keinen Katalog, der Ereignisse auf Rückmeldungskanäle abbildet (vergleichbar `Enemies/TelegraphCatalog.cs` für Telegraphen).

## Entscheidungen
- D1 Eigner (2026-12-12): Abnahme über Messwerte und Shots; Spielgefühl-Playtest ist Zusatz.
- D2 Neuer `FeelCatalog`: je Ereignis mindestens drei Kanäle aus {Partikel/VFX, Sound, Bewegung/Skalierung, UI-Animation, Kamera}; ein Quellscan-Test erzwingt den Katalog wie bei `TelegraphCatalog`.
- D3 Werte aus `game-feel.md` als Startpunkt (Pickup-Pop 1→1,25→1 in 0,15 s, Balken 0,3 s OutCubic, Level-up-Sequenz), angepasst an vorhandene Werte aus `sloplike-combat-feel`.
- D4 Lebens- und Boss-Balken bekommen eine verzögerte Schadensspur (Chip-Trail).
- D5 Sounds neuer Kanäle laufen über die SFX-Gruppe aus `sloplike-audio-mix`.

## Erfolgskriterien
1. `FeelCatalog` deckt alle 12 Ereignisse mit ≥ 3 Kanälen ab — Nachweis: EditMode-Test `FeelCatalogTests` grün.
2. Lebenskugel, Zielbalken und Boss-Balken gleiten mit Chip-Trail — Nachweis: PlayMode-Test misst Zwischenwerte nach 0,1 s.
3. Level-up-Sequenz erfüllt Flash, Banner-Überschwinger, Burst und Balken-Nachfüllung — Nachweis: PlayMode-Test + Windows-Shot.
4. Koop-Clients sehen dieselbe Rückmeldung — Nachweis: Team-Autoplay (G-DIABLO06) PASS bis `boss5`, Client-Zähler je Kanal > 0 im Log.
5. Windows-Shots je Ereignis unter `docs/sloplike/feel-polish/` und keine Perf-Regression (Autoplay-A/B Median ≤ 1,05).
6. Repo-Gates grün — Nachweis: `unity-verify.py --tests all`, `python3 -m pytest scripts -q`, `check-meta.py`.

## Nicht-Ziele
- Neue Fähigkeiten, Gegnerverhalten oder Telegraphen (abgeschlossen in `sloplike-combat-feel`).
- Mixer und Musik (`sloplike-audio-mix`).

## Abhängigkeiten
- `sloplike-audio-mix` (SFX-Gruppe für neue Sounds, D5).
- Windows-Player-Stage für Shots und Perf.
