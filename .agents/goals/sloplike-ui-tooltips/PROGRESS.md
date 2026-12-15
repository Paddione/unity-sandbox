# Progress: sloplike-ui-tooltips

Prozent: 83 %

## Erledigt
- 2026-12-15: Kriterium 1 — Beleg: PlayMode `HudTooltipPlayTests` (5/5, `a30d0c7` RED → `490a218` grün): PointerEnter/Exit via ExecuteEvents auf Globus-Rand (`LEBEN`, „20 / 20“ aus `Equipment.BaseMaxHP`), Flask-Frame (`Stim-Flask`), XpBack (`Stufe 1`, Meta = `XpAmountText`) und `PartyFrameOwn` („Du“, „Leben: 100 %“); Ziel-Balken im eigenen Test (`Schlacke-Mech`, ELITE-Meta). Ungefiltert: PlayMode 574/574 (`docs/test-runs.jsonl`).
- 2026-12-15: Kriterium 2 — Beleg: PlayMode `HudTooltipPlayTests.MinimapAndWorldMap_...` (Minimap-Karte mit Zonenname; `MapPrev` → „Vorheriger Sektor“, `MapFilter_Quests` → „Tickets“), `ContractCards_...` (Offer_0: Zone im Meta, eingefrorenes Gold im Body), `SettingsControls_...` (MasterSlider → „Gesamt“ + Hint; Quality2 nach Tab-Wechsel → Quality-Hint) — gefiltert grün in `490a218`, ungefiltert PlayMode 574/574.
- 2026-12-15: Kriterium 3 — Beleg: EditMode `TooltipLocTests` 1/1 (alle 48 neuen Schlüssel nicht-leer in DE und EN, `490a218`); `LocalizationTests.Catalog_KeysUniqueAndBothLanguagesFilled` + `EveryKeyUsedInCode_ExistsInCatalog` + `NoUnlistedPlayerVisibleLiterals` (Allowlist `e6bd909`/`8d62010`) grün im ungefilterten EditMode-Vollauf (946/946, `docs/test-runs.jsonl`); `LookScorecardScanTests` grün (keine Farbliterale, nur `DiabloPalette`; `Color.clear`-Hit-Image ist kein `new Color(...)`-Literal).
- 2026-12-15: Kriterium 4 — Beleg: Windows-WIP-Stage (`sloplike-wip`, Build aus Worktree `8d62010` auf Basis `5a8e75e`; Erstbau-FPE-Flake, inkrementeller Retry grün), `-tooltip-shots` Exit 0 mit 14 Shots; je Shot Diagnosezeile `hover …: visible=True title='…'` im `shotcheck.log` (LEBEN, Stim-Flask, Ilsabe, Stufe 1, Schlacke-Mech, Schrottsektor, Vorheriger Sektor, Hineinzoomen, Ansicht wechseln, Tickets, Schleuse, Jagd, Gesamt, Hoch) plus numerische Pixelprüfung der Karten-Geometrie (dunkle MenuPanel-Karte ≥ 0.83 Anteil bei (1135..1495, 616..726), alle 14) — Bilder + README unter `docs/sloplike/ui-tooltips/`.
- 2026-12-15: Kriterium 5 — Beleg: `python3 ~/scripts/unity-verify.py <worktree> --tests all` (PlayMode 574/574; EditMode-Vollauf nach Allowlist-Fix 946/946, `e6bd909`) plus erneute ungefilterte Volläufe nach dem Diagnose-Commit `8d62010` (siehe `docs/test-runs.jsonl`, letzte Zeilen je Plattform); Repo-Verify (`KayKitAssets.Verify`, `pytest scripts`, `check-meta`) über `agent-workspace.py land`.
- 2026-12-15: Doku — Abschnitt „Hover-Tooltips (2026-12-15)“ in `.agents/goals/SLOPLIKE.md` ergänzt, `docs/sloplike/ui-tooltips/README.md` mit Implementations-, Test-, Shot- und Befundliste.

## Nächste Schritte
- Eigner-Hover-Runde (Kriterium 6): gebauchter Kurzplaytest über die neuen Flächen; danach PROGRESS auf 100 %, Goal-Verzeichnis aufräumen (SLOPLIKE.md-Konsolidierung ist vorbereitet).

## Offene Punkte
- Kriterium 6 (Eigner-Playtest): Hover-Runde des Eigners über Globus, Flask, XP, Ziel-/Boss-Balken, Party-Frames, Minimap, Weltkarte (Knöpfe, Filter, Pins), Vertragsbrett und Settings — Abnahme ausstehend (Eigner-Entscheid, nicht selbst belegbar).
