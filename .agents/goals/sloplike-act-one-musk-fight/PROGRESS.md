# Progress: sloplike-act-one-musk-fight

Prozent: 100 % (2026-12-01)

## Erledigt
- 2026-12-01: Kriterium 1 — Phasenfolge PlayMode `MuskFightPlayTests` 4/4 (Bestand), Windows-Shots `docs/hero-boss-redesign/30_ingame_a1_musk_human.png`/`31_…_robot.png`/`32_…_car.png`.
- 2026-12-01: Kriterium 2 — Tweet-Karte war nur Zustand ohne Anzeige; neu `MuskTweetCardView` (eigenes S-Zeichen, Fluchtkarte mit drei Antworten, Siegkarte), PlayMode `SloplikeViewsPlayTests.TweetCard_DrawsFlightThenVictory`. Windows-Shotcheck `-sloplike-shots` (Build `5501310`, 1920×1080): `docs/sloplike/shots-2026-12-01/07_a1_musk_tweet_flight.png`, `08_a1_musk_tweet_victory.png`.
- 2026-12-01: Kriterium 3 — Autoplay `-seed 0` Exit 0 bis `complete` (`docs/sloplike/autoplay-seed0-2026-12-01.{json,log}`, 36/36 Quests, 0 Exceptions); Koop-Paar (Xvfb-GPU) Host Exit 0 (13 Phasen, 36/36, Akt-Bosse `1:Kilnmother:- … 4:Jensen:-`) und Client Exit 0 (8 Phasen inkl. `actboss`, 0 Exceptions), `docs/sloplike/coop-pair-2026-12-01.log`.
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

Keine.

## Offene Punkte

Keine.
