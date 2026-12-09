# Goal: sloplike-ui-menues

health_goals: [G-DIABLO02, G-DIABLO03]

## Objective
Alle Menü-Panels von Sloplike (Hauptmenü, Klassenwahl, Pause, Einstellungen, Account, Join) folgen derselben visuellen Sprache wie das überarbeitete HUD. Die Entwürfe entstehen als Artboards im Claude-Design-Canvas und werden nach Eigner-Freigabe in Unity uGUI umgesetzt.

## Ist-Befunde
- B1 Design-Sprache: `docs/hud-redesign/design-spec.md` (Cinzel/Alegreya, `DiabloPalette`, `HudChrome.Panel/Badge/Bar`, HD-Scaler 1920×1080). Quelle Canvas `JHgZfCWrHt6N8P1cdHwR4G`.
- B2 Panels: `sandbox/Assets/Scripts/Menu/{MainMenu,ClassSelectUI,PauseMenuUI,PauseMenu,GameSettings,AccountPanel}.cs`, `Net/JoinPanel.cs`. Alle referenzieren bereits `DiabloPalette`/`HudChrome`, haben aber kein Canvas-Artboard.
- B3 Shot-Tooling: `DiabloShotCheck.CharSelect.cs`. Shot-Nachweise über den Windows-Shotcheck (`Games\sloplike-wip`).

## Entscheidungen
- D1 Richtung: bestehende HUD-Sprache, keine neuen Fonts oder Farben. Fehlende Bausteine werden in `HudChrome` ergänzt (Eigner, 2026-12-09).
- D2 Ablauf: Artboards im Canvas, Link an Eigner, Freigabe, dann Umsetzung (Eigner, 2026-12-09).
- D3 Spec lokal in `docs/ui-redesign/menues-spec.md`, da der Canvas außerhalb von claude.ai nicht abrufbar ist.

## Erfolgskriterien
1. Je Panel gibt es ein Artboard im Canvas, vom Eigner freigegeben — Nachweis: Canvas-Link plus Freigabe im Chat (Eigner-Abnahme).
2. `docs/ui-redesign/menues-spec.md` beschreibt Maße, Farben und Bausteine je Panel — Nachweis: Datei im Commit.
3. Die Unity-Panels entsprechen der Spec — Nachweis: Vorher/Nachher-Shots je Panel unter `docs/ui-redesign/menues/` aus dem Windows-Shotcheck.
4. Keine Regression — Nachweis: `unity-verify.py --tests all` mit 0 Fehlschlägen, `KayKitAssets.Verify` Exit 0, `pytest scripts` und `check-meta` grün.

## Nicht-Ziele
- TMP-Umstieg, neue Spielmechanik, Localization-Texte über Layout-Labels hinaus.

## Abhängigkeiten
- Keine.
