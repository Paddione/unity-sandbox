---
goal: sloplike-ui-tooltips
health_goals: none (einmalige UI-Ergänzung; Dauerprüfung über die Unity-Suites und das R4-Test-Gate)
branch: sloplike-ui-tooltips
status: completed
---

# Plan: sloplike-ui-tooltips

## File Structure
- `sandbox/Assets/Scripts/Menu/TooltipWiring.cs` (neu): kleiner Helfer — Bild raycast-fähig schalten (`raycastTarget = true` mit Kommentar wie `DiabloCharacterUI.AttrTile`), `HoverInfoSource` binden, Host-Auswahl (Gameplay: Hero `Player`; menü-only Flächen: eigenes UI-GameObject, besteht `IsRemoteMirror` trivial).
- `sandbox/Assets/Scripts/DiabloLifeGlobe.cs`: `GlobeGoldRim` als Hover-Trigger; Provider: HP aktuell/max (`PlayerHealth`), Schild (`ShieldAmount`/Restzeit, nur wenn aktiv), Flask (`HealingFlask`: Ladungen/Abklingzeit). Kein Regenerationswert — es existiert keine passive Regeneration als Simulationsgröße; FenWrap/Flask werden datengetrieben genannt, nichts erfunden.
- `sandbox/Assets/Scripts/DiabloProgression.cs`: `XpCanvas` um `GraphicRaycaster` ergänzen, `XpBack` zum Hover-Trigger; Provider: Stufe, XP/`XpToNext` (`XpAmountText` am Cap), Bonusleben, freie Attributspunkte (`Sheet`).
- `sandbox/Assets/Scripts/DiabloTargetBar.cs`: `GraphicRaycaster` ergänzen; transparentes Hit-Image, aktiv nur bei sichtbarem Balken (unsichtbares Panel darf keine Rays fangen); Provider: `DisplayName`, Tier (`TierLabel`), HP-Prozent (`PercentText`), Boss-Phase (`PhaseLabel`).
- `sandbox/Assets/Scripts/PartyFramesHud.cs`: `GraphicRaycaster` ergänzen; je Frame ein Hit-Image (Frames-`CanvasGroup` fängt sonst Rays ab); Provider: Name, Klasse, Stufe, HP cur/max (own: `PlayerHealth`; remote: repliziertes `hpState`), Schild nur im eigenen Frame (Remote-Schild existiert nicht).
- `sandbox/Assets/Scripts/Map/MinimapHud.cs`: `GraphicRaycaster` + Hit-Image; Provider: Zonenname (`ActProgress.ZoneName`), Icon-Legende mit echten Counts aus `MapScene.Gather` (Gegner, Wegpunkte, NPCs, Gates, Quest-Marks). Nur Owner (Canvas ist auf Mirrors aus).
- `sandbox/Assets/Scripts/Map/MapIcons.cs` + `sandbox/Assets/Scripts/Map/WorldMapUI.cs`: Karten-Icons (Gates mit Lock-Status, Wegpunkte, NPCs, Quest-Marks) werden raycast-fähig, Provider liest die aktuellen Layer-Daten des gepoolten Icons; Knöpfe `MapPrev`/`MapNext`/`MapZoomOut`/`MapZoomIn`/`MapModeButton` und `MapFilter_<Category>` bekommen Provider (Wirkung + aktueller Zustand, Zoom mit Wert).
- `sandbox/Assets/Scripts/Town/DiabloContractUI.cs`: Karten-Insets (`ActiveContract`, `Offer_i`) raycast-fähig + Bind; Provider: Vertragstyp-Beschreibung, Ziel (`targetName`), Zone (`ActProgress.ZoneName`), Gold-Belohnung, Status (`ContractText.Status`).
- `sandbox/Assets/Scripts/Menu/MenuSettingsPanel.cs`: je Steuerelement (Slider-Hit-Images, Switch-Tracks, Chips, Buttons) Bind; Titel = Label, Body = Hint + aktueller Wert (`HudChrome.Percent` für Fader, Zustand für Switches/Chips); Quellen sind die `DiabloSettings`-Statics, die das Panel selbst editiert.
- `sandbox/Assets/Scripts/Localization/LocCatalog.{Hud,Map,Contract,Settings}.cs`: neue `E(key, de, en)`-Zeilen für alle Tooltip-Texte (Domänen bereits in `Domains()` registriert).
- `sandbox/Assets/Tests/PlayMode/HudTooltipPlayTests.cs` (neu): PointerEnter/Exit via `ExecuteEvents` (Muster `InventoryStatBreakdownPlayTests`): Globus, XP-Balken, Ziel-Balken, eigenes Party-Frame, Minimap, Weltkarten-Knöpfe + Filter, Vertragskarten — je `InfoTooltip.IsVisible` und Titel/Body gegen echte Werte.
- `sandbox/Assets/Tests/EditMode/SettingsTooltipTests.cs` (neu): Settings-Panel-Hover (Slider/Chips) und Loc-Vollständigkeit: jeder neue Schlüssel nicht-leer in DE und EN (Muster `CharacterStatBreakdownTests`: `InfoTooltip.For(new GameObject)` + EN-Switch).
- `sandbox/Assets/Scripts/DiabloShotCheck.Tooltips.cs` (neu) + Dispatch in `DiabloShotCheck.cs`: `-tooltip-shots` pinnt Karten über jede neue Fläche (`PinnedScreen`/CompareShot-Muster), `Shot()` in den Shotdir.
- `docs/sloplike/ui-tooltips/` (neu): Shots, Befundliste, README.

## Tasks
1. RED: `HudTooltipPlayTests` (PlayMode, ExecuteEvents-PointerEnter je Fläche) und `SettingsTooltipTests` (EditMode, Settings-Hover + Loc-Schlüssel DE/EN) schreiben, gefiltert laufen lassen, Fehlschlag belegen, Commit `test(red): …`.
2. `TooltipWiring.cs` + HUD-Flächen verdrahten: Lebenskugel (Schild/Flask datengetrieben, keine erfundene Regeneration), XP-Balken, Ziel-/Boss-Balken (Hit nur bei sichtbarem Balken), Party-Frames (Schild nur own, Remote-HP aus `hpState`), Minimap (Zonenname + Icon-Legende); Hud-Loc-Schlüssel; gefilterte Tests grün.
3. Weltkarte (Knöpfe, Filter, Icons Gates/Wegpunkte/NPCs/Quest-Marks), Vertragsbrett (Typ, Ziel, Zone, Gold, Status) und Settings (Label + Hint + aktueller Wert) verdrahten; Map/Contract/Settings-Loc-Schlüssel; gefilterte Tests grün; `LookScorecardScanTests` bleibt grün (nur `DiabloPalette`, Standardschrift).
4. `-tooltip-shots`-Modus implementieren; Windows-WIP-Build stagen (`Games\sloplike-wip`) und Shotcheck-Lauf mit `-tooltip-shots`; Bilder + Befundliste (falsche, fehlende, überlappte, gelogene Tooltips) nach `docs/sloplike/ui-tooltips/`, gefundene Fehler fixen und erneut belegen. Stage nicht verfügbar → PlayMode-Fallback belegen und als Offener Punkt benennen.
5. Verify: `python3 ~/scripts/unity-verify.py <worktree> --tests all` Exit 0, ungefilterte Volläufe in `docs/test-runs.jsonl` mit `failed == 0`, Repo-Verify (`KayKitAssets.Verify`, `pytest scripts`, `check-meta`) über `land` (ff). Doku: Abschnitt in `.agents/goals/SLOPLIKE.md`, README unter `docs/sloplike/ui-tooltips/`, PROGRESS-Fortschreibung je Kriterium. Kriterium 6 (Eigner-Playtest, Hover-Runde) bleibt als Eigner-Abnahme offen und wird nach `land` zur Abnahme gestellt.
