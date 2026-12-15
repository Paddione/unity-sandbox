# Hover-Tooltips (sloplike-ui-tooltips)

Stand: 2026-12-15 — Belege für das Goal `.agents/goals/sloplike-ui-tooltips/`.
Implementierung: `490a218` (Verdrahtung + Loc-Katalog + `-tooltip-shots`),
`e6bd909` (Loc-Allowlist), `8d62010` (Shotcheck-Diagnose, Ziel-Balken-Seam);
RED-Commit `a30d0c7` (Tests zuerst, Fehlschlag belegt).

## Was neu ist

Beim Überfahren mit der Maus zeigt jede zuvor stumme Fläche die geteilte
`InfoTooltip`-Karte (Titel/Meta/Body, DE+EN über `LocCatalog`,
`DiabloPalette`-Look, folgt der Maus, Overlay ohne Raycaster):

- **Lebenskugel** — Titel LEBEN, exakt `Leben cur / max`, Schild-Zeile (Betrag
  + Restzeit) solange aktiv, Hotfix-Umhang-Regen nur wenn getragen
  (`GearUniqueEffects.FenWrapRegenPerSecond`, ab 4 s nach letztem Treffer).
  Kein Regenerationswert — das Spiel hat keine passive Regeneration; erfundene
  Werte bleiben aus.
- **Stim-Flask-Slot** — Ladungen (`x von y`) oder Auffüllzeit, Heilwert aus
  `HealingFlask.HealAmount` (40 % des Lebens über 5 s).
- **XP-Balken** — Stufe, `XpToNext`-Fortschritt, am Cap „Höchststufe", plus
  unvergebene Punkte (bestehendes `hud.globe.points`-Format).
- **Ziel-Balken** — Name, Tier-Plakette (ELITE/BOSS), `Leben: cur / max (p %)`;
  Hit-Image fängt nur Rays, solange der Balken sichtbar ist
  (`CanvasGroup.blocksRaycasts` an `SetVisible` gekoppelt).
- **Boss-Balken** — Name, Phase (`PhaseLabel`), Leben.
- **Party-Frames** — Name („Du" für den namenlosen lokalen Helden), Klasse +
  Stufe, Leben in Prozent aus dem replizierten `hpState` (Remote lügt nicht),
  Schild nur im eigenen Frame (Remote-Schild existiert nicht als Wert).
- **Minimap** — Zonenname + Live-Zählung (Uplink-Knoten, Schleusen samt
  versiegelter, Kontakte, Gegner, Ticket-Ziele) + „M öffnet die Karte".
- **Weltkarte** — Knöpfe (◀/▶ Sektor, −/+ Zoom, Ansicht wechseln nennt den
  Zielmodus), Legenden-Filter („Blendet Tickets ein oder aus …") und getippte
  Pins: Schleusen (Ziel + Schließzustand), Uplink-Knoten, Kontakte mit Namen,
  Ticket-Markierungen mit Quest-Titel und Art (Angebot/Abgabe/Ziel, geroutet
  mit „Weiter über die Schleuse nach …").
- **Vertragsbrett** — Karten erklären den Typ (Jagd/Bergung mit Sektor),
  Zielzone + Status und die eingefrorene Gold-Prämie.
- **Einstellungen** — Jeder Regler, Chip und Switch: Label als Titel, Hint als
  Body (14 neue Hint-Schlüssel für Lautstärke/Anzeige/Beute-Filter/Reset/
  Neuer Lauf).

Bestehende Panels (Inventar, Spellbook, Charakterblatt, Skill-Bar,
Händler/Stash/Schmied) blieben unangetastet — sie hatten bereits Tooltips.

## Wie (Kurzform)

`Scripts/Menu/TooltipWiring.cs` macht eine Grafik raycast-fähig (AttrTile-
Präzedenz) und bindet `HoverInfoSource`; Host ist im Gameplay der Held, in
menü-only Kontexten das Panel selbst. `MapIcon` trägt `tipTitle/tipBody`
(Gefüllt in `MapScene.Gather`), `MapIconLayer.EnableHover` schaltet nur Icons
mit Tip raycast-fähig — Gegner-, Team- und Selbst-Markierungen bleiben
strahlungsfrei. Alle Texte laufen über `LocCatalog.{Hud,Map,Contract,Settings}`
mit DE+EN (`TooltipLocTests` pinnt die 48 neuen Schlüssel).

## Tests

- PlayMode `HudTooltipPlayTests` (5 Tests): PointerEnter/Exit via
  `ExecuteEvents` je Fläche, Titel/Meta/Body gegen echte Werte
  (nackter Held: `Equipment.BaseMaxHP` = 20; Ziel: „Ash Elite" →
  „Schlacke-Mech", ELITE-Plakette; Vertrags-Gold aus dem eingefrorenen Offer).
- EditMode `TooltipLocTests`: jeder neue Schlüssel nicht-leer in DE und EN.
- Voll-Läufe (ungefiltert): `docs/test-runs.jsonl`, siehe Goal-PROGRESS.

## Sichtbelege (Windows-WIP-Stage, `-tooltip-shots`)

`DiabloShotCheck.Tooltips.cs` pinnt die Karte an festem Bildpunkt (0.58/0.45,
+22 px Versatz, Pivot oben-links → Karten-Obwkante bei Pixel (1135, 616) auf
1920×1080) und betritt/verlässt die `HoverInfoSource` direkt (`PinnedScreen`,
kein Mausbezug). Lauf:

```sh
bash scripts/run-unity-build.sh SandboxBuilder.BuildDiabloZoneWindows \
  "DiabloZone Windows build result: Succeeded" 1200
STAGE_SRC=/home/patrick/unity-sandbox/builds/sloplike-windows \
STAGE_DEST=/mnt/c/Users/PatrickKorczewski/Games/sloplike-wip \
  bash scripts/stage-windows.sh
SHOTCHECK_GAME=/mnt/c/Users/PatrickKorczewski/Games/sloplike-wip \
SHOTCHECK_EXTRA_ARGS="-tooltip-shots" SHOTCHECK_TIMEOUT_S=300 \
SHOTCHECK_SIZE=1920x1080 bash scripts/shotcheck-windows.sh
```

BUILD_INFO.json nennt den Main-Basisstand `5a8e75e`; gebaut wurde aus dem
Worktree-Stand `8d62010` (Implementierung `490a218`/`e6bd909` auf Basis
`5a8e75e`). Der erste Vollbau crashte mit einem FPE in der
Player-Postverarbeitung (Flake, siehe Mishap-Log); der inkrementelle Retry
war grün, ebenso der zweite komplette Durchlauf.

Laufprotokoll (zweiter Lauf, `shotcheck.log` der Stage, Auszug — je Shot die
Diagnosezeile aus `HoverShot`):

```
[ShotCheck] hover tip_globe: visible=True title='LEBEN'
[ShotCheck] hover tip_flask: visible=True title='Stim-Flask'
[ShotCheck] hover tip_party_own: visible=True title='Ilsabe'
[ShotCheck] hover tip_xp: visible=True title='Stufe 1'
[ShotCheck] target bar shown=True cubeAlive=True dist=3
[ShotCheck] hover tip_target: visible=True title='Schlacke-Mech'
[ShotCheck] hover tip_minimap: visible=True title='Schrottsektor'
[ShotCheck] hover tip_map_prev: visible=True title='Vorheriger Sektor'
[ShotCheck] hover tip_map_zoom: visible=True title='Hineinzoomen'
[ShotCheck] hover tip_map_mode: visible=True title='Ansicht wechseln'
[ShotCheck] hover tip_map_filter: visible=True title='Tickets'
[ShotCheck] hover tip_map_icon: visible=True title='Schleuse'
[ShotCheck] hover tip_contract: visible=True title='Jagd'
[ShotCheck] hover tip_settings_slider: visible=True title='Gesamt'
[ShotCheck] hover tip_settings_chip: visible=True title='Hoch'
[ShotCheck] DONE 14 tooltip shots
```

Zusätzlich numerische Pixelprüfung jedes Shots gegen die Karten-Geometrie
(PIL, Region (1135..1495, 616..726)): alle 14 Shots halten dort die dunkle
`MenuPanel`-Karte (Anteil ≥ 0.83) mit TrimGold-Ring- und Text-Pixeln —
`01..05` Welt/HUD, `06` Minimap, `07–11` Weltkarte über Map-Panel,
`12` Vertragsbrett, `13–14` Settings.

| Bild | Fläche | Titel (aus dem Log) |
|---|---|---|
| `shots/01_tip_globe.png` | Lebenskugel | LEBEN |
| `shots/02_tip_flask.png` | Stimm-Flask | Stim-Flask |
| `shots/03_tip_party_own.png` | Eigenes Party-Frame | Ilsabe (Heldennamen des Laufs) |
| `shots/04_tip_xp.png` | XP-Balken | Stufe 1 |
| `shots/05_tip_target.png` | Ziel-Balken | Schlacke-Mech (Elite-Würfel 3 m vorn, TestBarShown=True) |
| `shots/06_tip_minimap.png` | Minimap | Schrottsektor (Startzone des Laufs) |
| `shots/07_tip_map_prev.png` | Weltkarte ◀ | Vorheriger Sektor |
| `shots/08_tip_map_zoom.png` | Weltkarte + | Hineinzoomen |
| `shots/09_tip_map_mode.png` | Weltkarte Modus | Ansicht wechseln |
| `shots/10_tip_map_filter.png` | Weltkarte Filter Tickets | Tickets |
| `shots/11_tip_map_icon.png` | Weltkarten-Pin | Schleuse (Tor des Startsektors) |
| `shots/12_tip_contract.png` | Vertragskarte | Jagd (Offer 0) |
| `shots/13_tip_settings_slider.png` | Settings Master-Regler | Gesamt |
| `shots/14_tip_settings_chip.png` | Settings Qualität Hoch | Hoch |

Anmerkung: Der Boss-Balken teilt die Ziel-Balken-Implementierung
(`DiabloTargetBar.BuildBossBar`, gleiche `hud.tip.target.hp`-Zeile); er ist
im Shotcheck nicht beprobt, weil er einen lebenden Boss in Reichweite
braucht — die PlayMode-Abdeckung prüft die geteilte Provider-Logik.

