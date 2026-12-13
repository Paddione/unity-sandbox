# sloplike-feel-polish: Belege

## Katalog

`sandbox/Assets/Scripts/Feel/FeelCatalog.cs` ordnet 12 Ereignissen je drei bis vier der Kanäle
VFX, Sound, Motion, UI und Kamera zu. `Feel.Fire` spielt genau diese Kanäle und zählt jeden
gespielten Kanal. `FeelCatalogTests` prüft je Ereignis einen Eintrag mit mindestens drei Kanälen und
den Aufruf `Feel.Fire(FeelEvent.X` in der Quelldatei. `FeelPlayTests.EveryCatalogChannel_RunsWhenItsEventFires`
feuert jedes Ereignis und verlangt für jeden katalogisierten Kanal einen Zähler größer 0.

| Ereignis | Kanäle | Quelle |
|---|---|---|
| Pickup | Sound, VFX, UI | `Loot/LootDrop.cs` |
| Gold | Sound, VFX, UI (Zähler-Pop 1 → 1,25 → 1 in 0,15 s) | `Loot/GoldDrop.cs` |
| RareDrop | Sound, VFX, UI, Kamera (nur Unique; Rare ist der Normalfall, Solo-Autoplay 106 von 113 Drops) | `Loot/LootDrop.cs` |
| Hit | VFX, UI, Motion, Kamera | `EnemyHealth.cs` |
| EnemyDeath | Sound, VFX, Kamera | `EnemyHealth.cs` |
| PlayerHurt | Sound, VFX, UI, Kamera | `EnemyAttack.cs` und 11 weitere Angreifer |
| LevelUp | Sound, VFX, UI, Kamera | `DiabloProgression.cs` |
| QuestComplete | Sound, VFX, UI | `Story/StoryDirector.cs` |
| ZoneChange | Sound, VFX, UI (Fade + Zonenbanner) | `Zones/ZoneGate.cs` |
| WaypointTravel | Sound, VFX, UI (Fade + Ortsbanner) | `Zones/WaypointShrine.cs` |
| PlayerDeath | Sound, VFX, UI, Kamera | `EnemyAttack.cs` |
| Respawn | Sound, VFX, UI | `PlayerHealth.cs` |

## Balken

Life-Globe, Zielbalken und Boss-Balken laufen über `BarGlide`: 0,3 s OutCubic-Gleiten, Chip-Trail
hält 0,35 s und läuft in 0,45 s nach. `BarGlideTests` prüft die Kurve, `FeelPlayTests` misst nach
0,1 s Zwischenwerte und einen stehenden Chip an allen drei Balken.

## Shots (Windows, RTX 3060 Ti, `-feel-shots`)

`shots/01_feel_hit.jpg` bis `shots/12_feel_respawn.jpg`, ein Frame je Ereignis, Build mit allen Fixes.
Spiel-Log: `feel: vfx=43 sound=24 motion=12 ui=36 camera=31`, alle 12 Ereignisse mit allen
Katalogkanälen, `flashes=6 banners=2`, `DONE 12 feel shots`.

## Perf-A/B (Windows, 1920×1080, Autoplay `-seed 0 -force-device-index 0`)

`main`-Build (4497b4d) unter `Games\sloplike-wip-base`, Branch-Build (7c8d009) unter `Games\sloplike-wip`,
drei verschränkte Paare, jeder Lauf erst nach 30 s unter 40 % Last auf der 3060 Ti. Auswertung
`python3 perf/perf_ab.py perf` (erstes Fenster je Lauf verworfen).

| Lauf | Median ms | Lauf | Median ms |
|---|---|---|---|
| main b1 | 31,3 | Branch x1 | 23,9 |
| main b2 | 23,8 | Branch x2 | 21,0 |
| main b3 | 20,0 | Branch x3 | 19,4 |

Gepoolt: main 23,80 ms, Branch 22,10 ms, Ratio 0,929 (Gate ≤ 1,05). Die Läufe streuen stark (b1 bis b3
31,3 → 20,0 ms), der Wert belegt keine Regression, keinen Gewinn. Alle sechs Läufe: `DONE phases=15`,
`exceptions=0`, `quests=39/39`, bis `boss5`. Die späteren Commits ändern Material des Lieferwagens,
Unique-Filter und Koop-RPCs; der Solo-Frame-Pfad bleibt gleich.

Solo-Autoplay x3: `[Feel] vfx=1113 sound=599 motion=352 ui=951 camera=947`.

## Team-Autoplay (G-DIABLO06, Normal, Dedicated Server + 3 Clients)

Erster Lauf auf 7c8d009 (`team/team-verdict-normal-before-fix.json`): FAIL. Drei Befunde:

- Die Follower schreiben ihr Ergebnis über `CoopAutoplay.Finish`, das `feel` nicht befüllte.
- `DiabloProgression.AwardKill` suchte den Relay über `GetLocalPlayerObject()`. Auf dem Dedicated
  Server ist der null, die XP ging an einen Helden, den der Server nicht hat: alle Clients blieben die
  ganze Kampagne auf Stufe 1. `HostRelay()` deckt den Fall ab.
- `ShareKillXPClientRpc` verwarf XP über `XpElite` (40), also Boss-XP und Tiefzonen-Kills
  (`ZoneXpMul` bis 3). Neue Grenze `MaxKillXp` = 720, `CoopKillXpTests` prüft alle Tiers × Zonen.

Dazu bekommen Clients den Gegnertod über den Corpse-RPC (der Despawn überholt NetHP = 0) und Quest-Abschlüsse
über den Story-Snapshot des Hosts.

Zweiter Lauf (`team/team-verdict-normal.json`): PASS, Lead bis `boss5`, 39/39 Quests, alle drei Clients
Stufe 8 (7 Level-ups je Client):

| Client | vfx | sound | motion | ui | camera |
|---|---|---|---|---|---|
| client1 (Lead) | 1531 | 410 | 571 | 1387 | 1410 |
| client2 | 1327 | 323 | 571 | 1183 | 1270 |
| client3 | 1311 | 329 | 570 | 1167 | 1249 |

Beobachtung: Follower zählen `ZoneChange` und `WaypointTravel` 0. Ihr Log zeigt keinen `[Zone] Gate`-Übergang,
nur `[CoopAutoplay] following the host`; der Autoplay-Follower reist nicht selbst durch Tor oder Schrein.
