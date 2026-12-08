# Goal: sloplike-combat-feel

health_goals: [G-DIABLO03, G-DIABLO06]

## Objective
Jeder Treffer, jeder gegnerische Angriff und jedes Ausweichen ist im isometrischen Blick eindeutig lesbar und fühlt sich gewichtig an, solo wie im Koop. Fokus sind Lücken im vorhandenen Juice-Stack, kein Neubau.

## Ist-Befunde
- B1 Vorhanden: `sandbox/Assets/Scripts/Core/HitStop.cs` (0,06 s, nur solo), `DiabloJuice.cs` (Crits, Schadenszahlen, Partikel, Trauma-Shake), `Vfx/MeleeConeVfx.cs`.
- B2 Telegraphs existieren nur punktuell (`EnemyAttack.cs`, `Enemies/RangedCaster.cs`, Boss-Controller); kein gemeinsamer Telegraph-Baustein.
- B3 Ausweichen/Dash nur als Skill in `DiabloSkills.cs`; keine I-Frames-Rückmeldung dokumentiert.
- B4 Spielgefühl des LMB-Sprung-Slams ist offene Eigner-Abnahme (`.agents/goals/SLOPLIKE.md`).

## Entscheidungen
- D1 Erst Lückenanalyse (Gegner-Angriffe ohne Wind-up, Treffer ohne Reaktion, Koop ohne Hitstop-Ersatz) als Tabelle im Plan, dann Umsetzung.
- D2 Gemeinsamer Telegraph-Baustein (Bodenmarker + Wind-up), den alle Nahkampf- und Flächenangriffe von Gegnern nutzen.
- D3 Gegner-Trefferreaktion (Flash, Knockback oder Stagger) und Koop-taugliche Treffer-Rückmeldung ohne `timeScale`.
- D4 Abnahme per Messwerten und Shots; Eigner-Playtest markiert, nicht blockierend.

## Erfolgskriterien
1. Jeder Gegnerangriff hat einen sichtbaren Telegraph von mindestens 0,4 s — Nachweis: EditMode-Test über alle Angriffsquellen, 0 Ausnahmen.
2. Jeder Spielertreffer löst eine Gegnerreaktion aus, auch für Koop-Clients — Nachweis: PlayMode-Test plus Koop-Paar-Log.
3. Windows-Shotcheck mit Telegraph-, Treffer- und Ausweich-Posen — Nachweis: Shots unter `docs/sloplike/combat-feel/`.
4. Windows-Perf höchstens 5 % unter dem Vorwert — Nachweis: Autoplay-Perf-A/B (`fps_windows`).
5. Voll-Suiten grün — Nachweis: `unity-verify.py --tests all`.
6. Eigner-Playtest (Eigner-Abnahme, blockiert 100 % nicht): Abschnitt in `docs/playtest-protocol.md` ergänzt — Nachweis: Commit des Protokollabschnitts.

## Nicht-Ziele
- Neue Skills, neue Gegnertypen, Balance-Zahlen.

## Abhängigkeiten
- Keine.
