# Goal: sloplike-ui-tooltips

health_goals: none (einmalige UI-Ergänzung; Dauerprüfung über die Unity-Suites und das R4-Test-Gate)
plan_refs: [.agents/plans/sloplike-ui-tooltips/tasks.md]

## Objective
Beim Überfahren mit der Maus zeigt jede relevante Sloplike-UI-Fläche eine sinnvolle, datengetriebene Tooltip-Karte im bestehenden InfoTooltip-Look (Titel/Meta/Body, DE+EN über LocCatalog): HUD (Lebenskugel, Ziel-/Boss-Balken, XP-Balken, Party-Frames, Minimap), Weltkarte (Knöpfe und Zonen-Pins), Vertragsbrett und Einstellungs-Regler. Wo ein Label selbsterklärend ist, bleibt es bewusst ohne Tooltip. Bestehende Panels (Inventar, Spellbook, Charakterblatt, Skill-Bar, Händler/Stash/Schmied) bleiben unangetastet, außer ihr Hovern liefert heute nichts.

## Ist-Befunde
- B1 Geteilte Tooltip-Infrastruktur existiert: `sandbox/Assets/Scripts/Menu/InfoTooltip.cs` (Karte mit Titel/Meta/Body/Hint, folgt der Maus, `PinnedScreen`-Naht für Shotcheck-Automatisierung, Overlay-Canvas ohne Raycaster) und `sandbox/Assets/Scripts/Menu/HoverInfoSource.cs` (PointerEnter/Exit-Trigger mit optionalem Row-Tint).
- B2 Bereits Tooltips verdrahtet (rg `HoverInfoSource|InfoTooltip|ItemTooltip`): Inventar (`ItemTooltip`/`InventoryCell`), Skill-Bar (`SkillBarHud`), Spellbook, Charakterblatt, Vendor, Stash, Schmied.
- B3 Tooltip-frei: Lebenskugel (`DiabloLifeGlobe.cs`), Ziel-/Boss-Balken (`DiabloTargetBar.cs`), XP-Balken (`HudChrome.cs`), Party-Frames (`PartyFramesHud.cs`), Minimap (`Map/MinimapHud.cs`), Weltkarten-Knöpfe Zoom/Vor/Zurück/Modus/Filter (`Map/WorldMapUI.cs`) und Zonen-Pins (`Map/MapIcons.cs`), Vertragsbrett (`Town/DiabloContractUI.cs`), Einstellungs-Regler (`Menu/MenuSettingsPanel.cs`, `Menu/GameSettings.cs`); `IPointerEnterHandler` existiert nur an `InventoryCell` und `HoverInfoSource`.
- B4 Alle Sloplike-Goals stehen bei 100 % (`.agents/goals/*/PROGRESS.md`), keine Überschneidung; `.agents/goals/SLOPLIKE.md` listet keine offene Tooltip-Arbeit.
- B5 Spieltexte laufen ausschließlich über LocCatalog (DE+EN) mit `Loc.T`; UI-Farben über `DiabloPalette` (`LookScorecardScanTests` erzwingt Farbliteral-Freiheit und Standardschrift).

## Entscheidungen
- D1 Umfang „Lücken schließen“ (Eigner, 2026-12-15): HUD, Weltkarte, Vertragsbrett, Einstellungen; bestehende Panels nur dort ergänzen, wo Hovern heute nichts liefert.
- D2 Inhalt datengetrieben (Eigner, 2026-12-15): echte Werte in der InfoTooltip-Karte (z. B. HP aktuell/max samt Regeneration, Stufe und XP-Fortschritt, Reglerwirkung mit aktuellem Wert), DE+EN über LocCatalog; selbsterklärende Labels bekommen bewusst keinen Tooltip.
- D3 Abnahme Verify-Gate plus Eigner-Kurzplaytest (Eigner, 2026-12-15): `unity-verify.py` Exit 0 und eine Hover-Runde des Eigners über die neuen Flächen.

## Erfolgskriterien
1. Hover über Lebenskugel, XP-Balken, Ziel-/Boss-Balken, Party-Frames und Minimap zeigt eine InfoTooltip-Karte mit echten Werten (z. B. HP aktuell/max, Stufe + XP-Fortschritt, Gegnername + HP, Mitspielerwerte, Zonenname) — Nachweis: neuer PlayMode-Test, der PointerEnter simuliert und `InfoTooltip.IsVisible` plus Titel-/Body-Inhalt gegen erwartete Werte prüft, grün.
2. Hover über Weltkarten-Knöpfe (Zoom, Modus, Blättern, Filter) und Zonen-Pins, Vertragsbrett-Zeilen und Einstellungs-Regler zeigt je eine sinnvolle Karte — Nachweis: EditMode-/PlayMode-Test je Fläche grün.
3. Alle neuen Tooltip-Texte liegen als LocCatalog-Schlüssel mit nicht-leerem DE- und EN-Text vor — Nachweis: Test, der jeden neuen Schlüssel in beiden Sprachen prüft, grün; `LookScorecardScanTests` bleibt grün (keine Farbliterale, Standardschrift).
4. Sichtbeleg mit gepinntem Tooltip über jeder neuen Fläche — Nachweis: neuer `-tooltip-shots`-Shotcheck-Modus, Bilder unter `docs/sloplike/ui-tooltips/` mit README.
5. Projekt- und Testgates grün — Nachweis: `python3 ~/scripts/unity-verify.py <worktree> --tests all` Exit 0, ungefilterte Volläufe in `docs/test-runs.jsonl` mit `failed == 0`, Repo-Verify (`KayKitAssets.Verify`, `pytest scripts`, `check-meta`) grün.
6. Eigner-Playtest: Hover-Runde über alle neuen Flächen ohne fehlende, falsche oder überlappte Tooltips — Nachweis: Eigner-Abnahme (Playtest, Geschmack).

## Nicht-Ziele
- Gamepad-/Controller-Navigation als Tooltip-Auslöser (Maus-Hover bleibt der Auslöser; Touch unsupported).
- Inhaltliche Überarbeitung der bestehenden Panel-Tooltips (Inventar, Spellbook, Charakterblatt, Skill-Bar, Händler), außer Hovern liefert dort heute nichts.
- Neu gestaltete Tooltip-Optik; die bestehende `InfoTooltip`-Karte ist der Style.

## Abhängigkeiten
- Unity 6000.0.85f2 (Batchmode-Verify ohne laufenden Editor).
- Windows-Shotcheck-Stage (`scripts/shotcheck-windows.sh`, WIP-Stage) für Kriterium 4; falls die Stage nicht verfügbar ist, alternativer PlayMode-Render-Nachweis mit `PinnedScreen`.
