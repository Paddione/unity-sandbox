# Goal: sloplike-protagonist-evolution

health_goals: [G-DIABLO02]
plan_refs: [.agents/plans/single-hero/tasks.md]

## Objective
Es gibt nur noch einen Helden ohne Klassen: einen ganz normalen Jungen oder ein normales Mädchen. Alle vorhandenen Skills stehen in einem Zauberbuch und werden über die Stufen freigeschaltet. Das Zauberbuch öffnet sich erst nach dem Sieg über den Akt-I-Boss in einer Story-Szene. Ausrüstung ist für jeden tragbar, die bisherigen Klassen-Combos lösen alle aus, die die passenden Skills kombinieren. Bestehende Saves spielen ohne Bruch weiter.

## Ist-Befunde
- B1 `ClassCatalog.cs` (50 Zeilen) mit 3 Klassen, `ClassDefinition.cs` (86), `ClassCombos.cs` (666); `classId` in 22 Dateien, `ClassCatalog.` in 32 Dateien unter `sandbox/Assets/Scripts`.
- B2 Skill-Eingabe fest auf Q/E/R/Leertaste/F/G in `DiabloSkills.cs:1106ff` über das Klassen-Kit (`skills[0..5]`); HUD-Leiste `SkillBarHud.cs`.
- B3 Klassengebundene Beute: `ItemDatabase.UniqueWeaponForClass` (`ItemDatabase.cs:689ff`), `LootDrop.cs:62` (70 % passend zur Klasse des Finders).
- B4 `SaveGame.CurrentVersion = 17`; `HeroProfile` in `RunProfile.Hero`, Charaktererstellung in `ClassSelectUI`.

## Entscheidungen
- D1 (Eigner 2026-11-28) Klassensystem gestrichen: ein Held, ein Zauberbuch (ersetzt die frühere Klassen-Evolution dieses Goals, Ziel fortgeschrieben statt neu).
- D2 (Eigner) Alle vorhandenen Skills im Zauberbuch, Freischaltung über Stufen (z. B. alle 2 Stufen ein Skill), Ränge weiter über Skillpunkte.
- D3 (Eigner) Das Zauberbuch öffnet sich nach dem Akt-I-Boss (Musk) in einer Story-Szene; vorher wenige Basis-Skills.
- D4 (Eigner) Klassenbindung von Waffen/Uniques entfällt; Klassen-Combos werden Skill-Wechselwirkungen für alle.
- D5 (Eigenentscheidung) Normalo-Modelle Junge/Mädchen ersetzen die Klassenmodelle; Charaktererstellung ohne Klassenwahl; Migration v17→v18: freigeschaltete Skills aus Stufe ableiten, bisherige Kit-Belegung auf die neuen Leisten übernehmen, Zauberbuch gilt als geöffnet, wenn Akt I abgeschlossen ist. Netz-Int-Vertrag der `Skill`-Werte bleibt (nur anhängen).

## Erfolgskriterien
1. Neue Kampagne startet klassenlos mit Normalo-Modell (Junge/Mädchen) und Basis-Skills — Nachweis: PlayMode-Test, Windows-Shot.
2. Skills schalten über Stufen frei; Zauberbuch öffnet sich nach dem Akt-I-Boss in einer Story-Szene — Nachweis: EditMode-Test der Freischaltregel, PlayMode-Test des Story-Gates.
3. Jede Waffe und jedes Unique ist für den Helden tragbar; Combos lösen bei passender Skill-Kombination aus — Nachweis: EditMode-Tests `ItemDatabase`/`ClassCombos`, Autoplay mit Combo-Zählern.
4. v17-Saves laden ohne Verlust (Stufe, Skills, Ränge, Ausrüstung) — Nachweis: EditMode-Migrationstest v17→v18.
5. Spiel und Koop laufen — Nachweis: EditMode/PlayMode grün, Autoplay `-seed 0` Exit 0 bis `complete`, Koop-Autoplay Host+Client Exit 0.

## Nicht-Ziele
- Zauberbuch-Oberfläche und Aktionsleisten (Goal `sloplike-spellbook-hud`).
- Neue Skills.

## Abhängigkeiten
- `sloplike-story-rewrite` (Story-Szene nach Akt I).
