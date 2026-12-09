# Goal: sloplike-ui-story-figur

health_goals: [G-DIABLO02, G-DIABLO03]

## Objective
Story-Dialog, Questlog, Entscheidungs-Panel, Figurenbogen und Tooltips folgen der HUD-Sprache. HUD, Inventar und Karte bekommen einen Konsistenz-Nachzug auf die in den vorigen Goals neu entstandenen Bausteine.

## Ist-Befunde
- B1 Panels: `sandbox/Assets/Scripts/Story/{StoryDialogUI,StoryQuestUI,H13ChoiceUI}.cs`, `Progression/DiabloCharacterUI.cs`, `CharacterStatBreakdown.cs`, `ItemTooltip.cs`, `Menu/InfoTooltip.cs`.

## Entscheidungen
- D1 Ablauf wie `sloplike-ui-menues`. Spec in `docs/ui-redesign/story-figur-spec.md`. HUD, Inventar und Karte werden nur angeglichen, nicht neu entworfen (Eigner, 2026-12-09).

## Erfolgskriterien
1. Je Panel ein Artboard, vom Eigner freigegeben — Nachweis: Canvas-Link plus Freigabe (Eigner-Abnahme).
2. Spec-Datei committet — Nachweis: Commit.
3. Vorher/Nachher-Shots je Panel unter `docs/ui-redesign/story-figur/` — Nachweis: Windows-Shotcheck.
4. Suites grün — Nachweis: `unity-verify.py --tests all`.

## Nicht-Ziele
- Neue Story-Inhalte, Stat-Formeln.

## Abhängigkeiten
- `sloplike-ui-stadt`.
