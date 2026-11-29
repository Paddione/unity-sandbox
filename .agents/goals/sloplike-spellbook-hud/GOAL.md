# Goal: sloplike-spellbook-hud

health_goals: none (UI-Ausbau, belegt durch PlayMode-Tests und Shots)

## Objective
Der Spieler öffnet ein Zauberbuch mit allen freigeschalteten Skills und zieht beliebige Skills per Drag & Drop auf zwei Aktionsleisten mit zusammen 12 Slots. Buch und Leisten passen optisch zum umgesetzten HUD-Redesign (Claude-Design-Artboard „HUD im Spiel“). Die Belegung wird gespeichert und gilt im Koop.

## Ist-Befunde
- B1 HUD-Redesign umgesetzt: Goal `sloplike-hud-redesign` 100 % (`7176e5a`), lokale Spec `docs/hud-redesign/design-spec.md` (Quelle: Design-Artefakt „Sloplike HUD & Inventar“, Artboard `Main.dc.html`, zuletzt geändert 2026-11-27 vor der Umsetzung). Bausteine `HudChrome` (`Panel`, `Badge`, `Bar`), Geometrie `HudLayout`, Farben `DiabloPalette`, Fonts Cinzel/Alegreya Sans, HD-Scaler 1920×1080.
- B2 Skillplatte heute: 6 Slots à 72 px (Q/E/R/Leertaste/F/G) plus Flaschenslot, radialer Cooldown-Sweep, EP-Leiste darin (`SkillBarHud.cs`).

## Entscheidungen
- D1 (Eigner 2026-11-28) Zwei Leisten, 12 Slots: unten Q/E/R/Leertaste/F/G wie bisher, darüber 1–6; beide frei belegbar per Drag & Drop aus dem Zauberbuch.
- D2 (Eigenentscheidung) Zauberbuch als Panel im HUD-Stil (`HudChrome.Panel` mit Gold-Oberkante, Cinzel-Überschrift, Skillkacheln 72 px mit Rang und Tooltip), Taste `B`; zweite Leiste über der Skillplatte mit gleicher Slotoptik, EP-Leiste bleibt in der unteren Platte; Slots tauschen per Ziehen, Rechtsklick leert. Ein Design-Entwurf im Canvas-Artefakt ist optional, die Spec wird um einen Abschnitt „Zauberbuch“ ergänzt.
- D3 (Eigenentscheidung) Belegung im Save (Teil der v18-Migration aus `sloplike-protagonist-evolution`), Koop überträgt nur die gewirkten Skills wie bisher.
- D4 (Eigenentscheidung 2026-11-29) Umsetzung: `SpellbookUI` (MonoBehaviour am Helden, Overlay 11, 860×560, 10-spaltiges Kachelraster, Rang-Pips bzw. Sperrgrund, Drag-Quellen `SpellbookTileDrag`), zweite Leiste als `SkillSlotsRowTop` über der Platte (`HudLayout.TopBarY`, gleiche 72-px-Optik, `BuildRow` für beide Reihen, Drop-/Rechtsklick-Ziele `SpellbookBarDrop`), Buch offen blockt Skilltasten (`DiabloSkills`, `DiabloUIFactory`), Öffnungsmoment über `SpellbookGate.JustOpened` mit Auto-Öffnen; Tests `SpellbookSaveTests` + `SpellbookHudPlayTests`, Loc-Domäne `spellbook`.

## Erfolgskriterien
1. Zauberbuch (Taste B) zeigt freigeschaltete und gesperrte Skills mit Rang und Tooltip — Nachweis: PlayMode-Test, Windows-Shot unter `docs/sloplike/`.
2. Drag & Drop belegt, tauscht und leert alle 12 Slots; Tasten wirken die belegten Skills — Nachweis: PlayMode-Test.
3. Belegung überlebt Speichern/Laden — Nachweis: EditMode-Test.
4. Optik passt zum HUD-Redesign — Nachweis: Windows-Shots Solo/Gruppe neben `docs/hud-redesign/hud_solo.jpg`, Eigner-Abnahme.

## Nicht-Ziele
- Neue Skills, Balance.

## Abhängigkeiten
- `sloplike-protagonist-evolution` (Skill-Freischaltung, Save v18).
