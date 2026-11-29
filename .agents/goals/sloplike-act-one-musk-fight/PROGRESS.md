# Progress: sloplike-act-one-musk-fight

Prozent: 80 %

## Erledigt
- `sandbox/Assets/Scripts/Bosses/MuskBossController.cs` (neu): Phasen Human → Robot → Car → Dead; Spawn-Intro mit Voiceline-Key `musk.line.1d`; `TransformToRobot()` mit 1e, Faust-nach-oben (`FistUp`) + Rückenleuchten (`BackGlowOn`), kein Hitlergruss (D5); Rammangriff mit Telegraph-Linie + Charge (Ash-Lancer-Muster, 0,7 s/14 m/s Robot, 0,5 s/18 m/s Car, 4 Schaden via `PlayerHealth`, Treffer über `EnemyHealth` — kein neues Bosssystem); erster Treffer ODER Ramm-Kollision löst `TransformToCar()` mit 1f + Flight-Tweet aus; `OnEnemyDeath()` zeigt Sieg-Tweet (1i) und schließt Akt I wie bisher (`RunProfile.Act.CompleteAct`, `SpellbookGate`, Save, `BroadcastActBossKill`, `SessionComplete`).
- `sandbox/Assets/Scripts/Bosses/MuskTweetCard.cs` (neu): X-Parodie mit eigenem Mark `S` (kein X-Logo), `ShowFlightTweet()` (1g + 3 Retweets 1h), `ShowVictoryTweet()` (1i), headless-Statik mit Seams (`FlightShown`, `VictoryShown`, `LastFlightText`, ...).
- `sandbox/Assets/Scripts/Localization/LocCatalog.Musk.cs` (neu): alle D4-Zeilen 1d–1i wortwörtlich, DE+EN, keine erfundenen Tatsachenbehauptungen. `LocCatalog.cs`: eine Zeile `yield return Musk;` in `Domains()` (sonst findet `EveryKeyUsedInCode` die Keys nicht; `LocCatalog.Story.cs` unangetastet).
- `sandbox/Assets/Editor/KilnBuilder.cs` (nur Spawn-Wiring): `SpawnMusk()` neben `SpawnKilnmother()` — Kilnmother bleibt als Fallback, bis die Story landet. Modelle (human v3, robot v2, car v1) liegen nur als Blender-Quellen (`art-src/`, Renders `docs/hero-boss-redesign/15*`/`16*`) vor, kein FBX im Repo → primitiver Capsule-Platzhalter (gemeldet).
- `sandbox/Assets/Tests/PlayMode/MuskFightPlayTests.cs` (neu): Phasenfolge (Intro→Roboter→Treffer→Auto→Tweet), Kollision→Auto+Flucht+Tweet (3 Retweets, Logo ≠ X), Verfolgung bis HP 0 (Sieg-Tweet, Akt I komplett), Katalog DE/EN.
- Neue Dateien enthalten keine Alt-Strings (Rebrand bleibt grün).

- 2026-11-29 (Paket `sloplike-boss-forms`): Musk trägt die FBX-Formen Mensch v3, Roboter v2, Auto v1 (`Assets/Art/Characters/Bosses/Musk*.fbx`, `BossForms`); `MuskBossController` schaltet je Phase die Form; Zeilen `musk.line.1d`–`1f` vertont (generische Stimme `musk`, CER 0,03/0,04/0,00). Windows-Shots `docs/hero-boss-redesign/30_ingame_a1_musk_human.png`, `31_…_robot.png`, `32_…_car.png`.

## Nachweise
- `python3 scripts/loc_lint.py sandbox/Assets/Scripts`: keine Findings in `Bosses/Musk*`, `LocCatalog.Musk.cs`, `MuskFightPlayTests.cs`, `KilnBuilder.cs` (377 Zeilen nur Bestand, über Allowlist abgedeckt).
- `grep -ri alter-name` über alle neuen/geänderten Dateien im Write-Set: keine Treffer.
- Unity-Checks (EditMode/PlayMode) in dieser Umgebung: PlayMode `MuskFightPlayTests` 4/4 grün (Unity 6000.0.85f2, 2026-11-29) — Phasenfolge, Kollision→Auto+Flucht+Tweet, Verfolgung bis HP 0 mit Akt-I-Abschluss, Katalog DE/EN. Autoplay/Koop-Belege sowie Windows-Shots stehen noch aus (siehe Offene Punkte).

## Nächste Schritte
- CI: EditMode + `MuskFightPlayTests` grün bestätigen; Autoplay `-seed 0` bis `complete` prüfen.
- Story-Paket: Bark-Registrierung + Untertitel-Hookup (`musk.line.*`), danach Kilnmother-Fallback entfernen.

## Offene Punkte
- Eigner-Abnahme 2026-11-29 („abnahme erteilt“): Ablauf, Phasen und Tweet-Karten (Eigner-Spec 1d–1i) sind abgenommen; ausstehend nur Umsetzung.
- Autoplay-`complete`-Beleg und Koop-Beleg ausstehend.
- Windows-Shots (Spawn-Intro, Tweet-Karte) ausstehend.
