# Goal: sloplike-melee-leap-slam

health_goals: none (Gameplay-Umbau des LMB-Schlags, belegt durch EditMode/PlayMode-Tests und Shotcheck)

## Objective
Jeder LMB-Schwerthieb lässt den Helden ~2 m in Richtung Mauszeiger hüpfen. Beim Aufkommen schlägt er auf den Boden und trifft alle Gegner im Umkreis des Landepunkts, die radial zurückgestoßen werden (analog Riven-Q). Der Schlag fühlt sich wie ein Sprung-Slam an statt wie ein ortsfester Kegel.

## Ist-Befunde
- B1 LMB ist ein ortsfester 120°-Kegel bis 2,2 m ohne Bewegung (`sandbox/Assets/Scripts/DiabloMelee.cs:TryConeAttack`, Aufruf aus `DiabloClickController.Strike`).
- B2 Rückstoß 0,6 m normal / 0,2 m Elite (`DiabloMelee.KnockbackNormal/Elite`), Quelle ist `attacker.position` in `HitSingle`; `EnemyHealth.ApplyKnockback` versetzt sofort.
- B3 Held bewegt sich per `CharacterController` mit eigener Schwerkraft (`DiabloClickController.ApplyGravity`), Aim nur als Richtung (`AimDirection`).
- B4 Koop-Pfad: `DiabloNetworkPlayer.Attack` je Ziel, Server prüft Reichweite `MeleeValidateRange` 4 m und Cooldown 0,5 s.
- B5 Rund 15 PlayMode-Tests rufen `controller.Strike()` und erwarten sofortigen Treffer (`DiabloMeleeReworkTests`, `DiabloD2FeelLoopTests`, `DiabloFeelPolishLoopTests`, `DiabloP2LoopTests`, `VfxSpawnTests`, `DiabloAshenFenLoopTests`, `DiabloSkillsTests`); `DiabloD2FeelTests` pinnt 0,6/0,2.

## Entscheidungen
- D1 Trefferform: Kreis-AoE am Landepunkt, Radius 2,2 m, ersetzt den Kegel (Eigner-Antwort, 2026-12-02).
- D2 Hop: jeder Hieb ~2 m, begrenzt auf Cursor-Distanz, Dauer ~0,25 s, Kollision über `CharacterController`, Cooldown bleibt 0,5 s (Eigner-Antwort).
- D3 Rückstoß 1,5 m normal / 0,5 m Elite, radial vom Landepunkt (Eigner-Antwort).
- D4 Eigenentscheidung: RMB-Stoß, Block-Sperre, Begleiter (`PartyCompanion` nutzt weiter `TryConeAttack`) und Autoplay-Chase (`TryAttack`) bleiben unverändert. Koop nutzt den bestehenden Validierungspfad nach der Landung.
- D5 Eigenentscheidung: Whiff (kein Gegner im Landekreis) hüpft trotzdem und zeigt den blassen Kreis; Tests warten die Landung ab statt einer Test-Abkürzung im Spielcode.

## Erfolgskriterien
1. LMB versetzt den Helden in Cursor-Richtung um min(2 m, Cursor-Distanz) mit sichtbarem Bogen — Nachweis: PlayMode-Test misst Verschiebung 2 m ± 0,15 und Höhe > 0 während des Sprungs.
2. Bei Landung erhalten alle Gegner im 2,2-m-Kreis um den Landepunkt Schaden, auch hinter dem Helden; Gegner außerhalb nicht — Nachweis: PlayMode-Test mit Gegnern vorne, hinten und außerhalb.
3. Getroffene Gegner werden radial vom Landepunkt 1,5 m (Elite 0,5 m) weggestoßen — Nachweis: EditMode-Konstantentest + PlayMode-Test misst Abstandszuwachs.
4. Bestehende Suites grün nach Anpassung — Nachweis: ungefilterter Volllauf `bash scripts/run-unity-tests.sh` EditMode und PlayMode mit `failed == 0`, Eintrag in `docs/test-runs.jsonl`.
5. Sichtprüfung des Sprung-Slams — Nachweis: Shotcheck-Screenshot mit Landekreis; Spielgefühl als Eigner-Abnahme markiert.

## Nicht-Ziele
- Keine 3-Hieb-Kombo, kein Knock-up, keine Änderung an RMB-Stoß, Block, Skills oder Begleitern.
- Kein neues Animations-Asset.

## Abhängigkeiten
- Keine.
