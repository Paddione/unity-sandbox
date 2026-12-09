# Goal: sloplike-sector-runs

health_goals: [G-DIABLO02, G-DIABLO03]
plan_refs: [.agents/plans/sloplike-sector-runs/tasks.md]

## Objective
Nach dem Jensen-Kill hat Sloplike eine wiederholbare Endgame-Schleife: An einem Sektor-Terminal in Lantern Hold startet der Spieler einen zeitbegrenzten Sektor-Run auf einer wählbaren Stufe. Ein Run spielt in einer vorhandenen Kampfzone, besteht aus Gegnerwellen mit den vorhandenen Rollen und Elite-Affixen und endet bei Erfolg mit einer Belohnungstruhe und der Freischaltung der nächsten Stufe. Höhere Stufen sind härter und geben bessere Beute.

## Ist-Befunde
- B1 Die Kampagne endet mit dem Jensen-Kill (`Story/StoryModel.cs` Quest `h21`, Kill-Ziel `StoryIds.Jensen`); danach gibt es keinen wiederholbaren Inhalt. Ein Autoplay-Durchlauf dauert ~637 s Spielzeit (`docs/sloplike/balance/after/k0.json`).
- B2 Zonen: `Zones/ActProgress.cs` (Town=1, Ossuary=2, Kiln=3, Barrens=4, Crucible=5; Fen=0), Teleport `ZoneTravel.TeleportHero`, Wegpunkte `WaypointShrine.Find/All`.
- B3 Laufzeit-Spawn: `HuskModelLibrary.SpawnHusk(name, pos, scale, hp, tier, damage, model, netServer)` nutzt im Netz das registrierte Prefab `NetworkSummonHusk`. Rollen (`Leaper`, `Mender`, `Summoner`) und `EliteAffix` lassen sich per `AddComponent` anhängen (`Tests/PlayMode/EnemyVarietyPlayTests.cs`).
- B4 Vorbild für ein Ein-Klick-Objekt mit Panel und atomarer Belohnung: `Zones/RiskShrine.cs`, `RiskShrineProgress.cs`, `DiabloRiskShrineUI.cs`.
- B5 Item-Level-Regeln in `Items/ItemLevelRules.cs` (Barrens 15, Boss +2); Seltenheiten `ItemRarity { Magic, Rare, Unique }`.
- B6 Save-Version `SaveGame.CurrentVersion = 18`, Migrationen in `Save/SaveMigrations.cs`.
- B7 Menü-Bausteine `HudChrome.Menu.cs` (MenuPanel, MenuButton, Chip, StatusRow) aus `sloplike-ui-menues`.

## Entscheidungen
- D1 Schlanke Sektor-Runs auf vorhandenen Zonen statt neuem Akt oder reinem Kindled+ (Eigner, 2026-12-09).
- D2 Freischaltung durch den Jensen-Kill (Quest `h21` erledigt). Vorher ist das Terminal sichtbar, aber gesperrt mit Hinweis.
- D3 Ablauf: Terminal → Panel mit Stufenwahl (1 bis höchste geschaffte Stufe + 1) → Teleport in die Sektorzone (Zone aus Stufe und Seed, nur Kampfzonen) → 3 Wellen → Truhe. Zeitlimit 240 s. Zeit abgelaufen oder Held tot: Rückkehr nach Lantern Hold ohne Belohnung.
- D4 Skalierung je Stufe S: Gegner-HP ×(1 + 0,25·(S−1)), Schaden ×(1 + 0,15·(S−1)); Truhe mit 2 + ⌊S/3⌋ Gegenständen auf Item-Level `BarrensLevel + 2 + S`, mindestens Rare, Unique-Chance min(10 % + 4 %·S, 50 %), deterministisch aus Run-Seed.
- D5 Wellen: 6/8/10 Gegner, jede Welle mit mindestens drei Rollen, eine Elite mit Affix je Welle, Welle 3 zusätzlich ein Sektorwächter (Elite mit zwei Affixen).
- D6 Speicherung: höchste geschaffte Stufe als `sectorBest` in Save v19, Migration v18 → v19 setzt 0.
- D7 Koop: Spawns laufen über `SpawnHusk(netServer)`, damit Clients die Gegner sehen; starten darf nur Host oder Solo. Der Nachweis ist solo; ein Live-Koop-Nachweis ist Folgearbeit.
- D8 Das Terminal entsteht zur Laufzeit am Stadtanker (kein Szenen-Umbau), Panel mit den Menü-Bausteinen.

## Erfolgskriterien
1. Terminal gesperrt vor und offen nach dem Jensen-Kill — Nachweis: PlayMode-Test `SectorRunTests`.
2. Ein Run auf Stufe S teleportiert in eine Kampfzone, spawnt 3 Wellen gemäß D5 mit D4-Skalierung und zeigt Timer und Welle im HUD — Nachweis: PlayMode-Tests.
3. Erfolg erzeugt die Truhe gemäß D4, schaltet S+1 frei und bringt den Helden zurück; Zeitablauf und Tod enden ohne Belohnung — Nachweis: PlayMode-Tests.
4. `sectorBest` übersteht Speichern/Laden, alte v18-Saves migrieren auf 0 — Nachweis: EditMode-Tests.
5. Sichtbar im Spiel: Terminal-Panel, laufender Run mit HUD, Elite und Truhe — Nachweis: Windows-Shotcheck `-sector-shots` unter `docs/sloplike/sector-runs/`.
6. Keine Regression — Nachweis: `unity-verify.py --tests all` 0 Fehler, `KayKitAssets.Verify` Exit 0, `pytest scripts`, `check-meta`.
7. Eigner-Playtest vorbereitet — Nachweis: Abschnitt „Sektor-Runs“ in `docs/playtest-protocol.md` (Verdikt ist Eigner-Abnahme).

## Nicht-Ziele
- Neue Zonen, Bosse, Modelle oder Story.
- Bestenlisten, Online-Dienste, Saisons.
- Live-Koop-Nachweis (D7).

## Abhängigkeiten
- Keine.
