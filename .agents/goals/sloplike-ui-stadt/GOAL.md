# Goal: sloplike-ui-stadt

health_goals: [G-DIABLO02, G-DIABLO03]

## Objective
Die Stadt- und NPC-Panels (Händler, Schmied, Truhe, Aufträge, Wegpunkt, Risiko-Schrein) teilen die HUD-Sprache und ein einheitliches Händler-Layout neben dem Inventar. Entwurf im Claude-Design-Canvas, Umsetzung nach Eigner-Freigabe.

## Ist-Befunde
- B1 Panels: `sandbox/Assets/Scripts/Town/{DiabloVendorUI,DiabloSmithUI,DiabloStashUI,DiabloContractUI}.cs`, `Zones/{DiabloWaypointUI,DiabloRiskShrineUI}.cs`.
- B2 Das Inventar-Layout (`DiabloInventoryUI.Layout.cs`, `docs/inventory-redesign`) ist bereits überarbeitet und belegt die rechte Bildschirmhälfte.

## Entscheidungen
- D1 Sprache und Ablauf wie `sloplike-ui-menues` D1–D3. Spec in `docs/ui-redesign/stadt-spec.md` (Eigner, 2026-12-09).

## Erfolgskriterien
1. Je Panel ein Artboard, vom Eigner freigegeben — Nachweis: Canvas-Link plus Freigabe (Eigner-Abnahme).
2. Spec-Datei committet — Nachweis: Commit.
3. Vorher/Nachher-Shots je Panel unter `docs/ui-redesign/stadt/` — Nachweis: Windows-Shotcheck.
4. Suites grün wie `sloplike-ui-menues` Kriterium 4 — Nachweis: `unity-verify.py --tests all`.

## Nicht-Ziele
- Ökonomie- oder Preisänderungen.

## Abhängigkeiten
- `sloplike-ui-menues` (gemeinsame `HudChrome`-Erweiterungen).
