# Progress: sloplike-act-four

Prozent: 100 % (2026-12-01)

## Erledigt
- 2026-12-01 (Branch `feature/sloplike-goal-closeout`): Kriterium 1 — Zone 5 steht in `DiabloZone.unity` (`SandboxBuilder.BuildDiabloZone` ruft `ActFourBuilder.BuildActFour`, `VerifyDiabloZone: OK` inkl. `[ActFourBuilder] Verify: OK`), Schlund am Moortor in der Glasbrache (`ActFourZone.JensenGatePos`), `WorldBounds`-Zone `Crucible`, Karte, Wegschrein `Jensen`, Randmauern; H13-Auswahl `H13ChoiceUI` bucht `StoryDirector.BookDecision` (hatte keinen Aufrufer, die Schmelze blieb zu). Tests `ActFourIntegrationTests`, `WorldInteractionTests.WaypointShrine_Jensen_OpensWithTheCrucible`, `ActFourPlayTests`.
- 2026-12-01: Kriterium 2 — Jensen trägt Huang-Menschform + Leviathan (`BossFormsBuilder.Dress`), Spawn-Intro `intro.jensen` registriert; Barks 4b/4c/4d jetzt in `StoryBarks.All` (vorher verworfen). Windows-Shots `docs/sloplike/shots-2026-12-01/12_a4_crucible_arrival.png`, `13_a4_jensen_intro_human.png`, `14_a4_jensen_intro_monster.png`, `15_a4_jensen_human.png`, `16_a4_jensen_monster.png`. Voice: generische Parodiestimme `jensen` (`docs/audio/voices.json`), Clips 4a–4d; `qa_transcribe.py --only intro.jensen.4a intro.jensen.4b boss.jensen.4c pointe.jensen.4d`: 4 Clips, mittlere CER 0,000, 0 über 0,25.
- 2026-12-01: Kriterium 3 — Autoplay `-seed 0` (Xvfb-GPU, `docs/sloplike/autoplay-seed0-2026-12-01.{json,log}`, Commit `9d2d2b4`): Exit 0, 15 Phasen inkl. `complete`, `boss4`, `boss5`, `quests`; Quests 36/36; Akt-Bosse fallen zuletzt; 0 Exceptions; Log `[Autoplay] phase boss5: jensen=True … h20=4 h21=4`, `[Jensen] slain, pointe booked.` ungefiltert EditMode 844/844, PlayMode 503/503 auf `5501310` (`docs/test-runs.jsonl`).
- `sandbox/Assets/Scripts/Zones/ActFourZone.cs`: Jensen's Crucible, Zone 5, +900 m X; Wafer-Floor, Server-Rack-/Fan-Wall-Anker, Husk-/Warden-Anker, Gate-Paar-Koordinaten, Arrival-Plaza (BarrensLayout-Muster). `EntryOpen()`-Live-Regel neu (H13-Entscheidung + Moortor offen aus `RunProfile.Finale`); reine `EntryOpen(bool, bool)`-Variante bleibt für Headless-Tests.
- `sandbox/Assets/Scripts/Zones/ActProgress.cs`: `Crucible = 5`, `LastZone = Crucible`, `ZoneName`-Fall `name.zone.jensen`. Generisches `Unlock(5)` bleibt `false` (Scaffold-Pin `ActProgressTests` hält); Zone 5 öffnet nur `TryUnlockCrucible(finale)` direkt nach den Barrens bei Moortor + H13-Entscheidung. `FromSave`-Leitplanke: Crucible ohne `ZoneBossDefeated` fällt auf Barrens zurück (Save-Vertrag: keine Migration, keine neuen Felder).
- `sandbox/Assets/Scripts/Bosses/JensenBossController.cs` (integriert): Spawn-Intro 4a, Transform 4b bei 50 % genau 1x, HeatGlow, Combat-Bark 4c, Pointe 4d; `IEnemyDeathHook` schließt Akt IV (Pointe-Flag, Save, Act-Complete-Screen, Relay wie Musk-Präzedenz). Kill selbst läuft über `EnemyHealth` → `BookKill("Jensen")` → h21.
- `sandbox/Assets/Scripts/Story/ActBossGate.cs`: 4. Eintrag `{act 4, h21, Jensen, intro.jensen}`; `Spawns` auf 4 gewachsen; `Defeated` Fall 4 (h21 Done, kein Akt-State danach); `Tick` öffnet die Crucible via `TryUnlockCrucible` (kein Save-, kein Netz-Eingriff).
- `sandbox/Assets/Scripts/Story/StoryModel.cs`: append-only `h20` (Akt IV, prereq h13, Enter Crucible) + `h21` (prereq h20, Kill Jensen), beide autoAccept ohne Turn-in; neue Konstanten `Altman/Maude/Jensen/ZoneCrucible` (additiv, Save-Vertrag unberührt).
- `sandbox/Assets/Scripts/Localization/LocCatalog.cs`: `yield return ActFour` in `Domains()`; ActFour-Doc aktualisiert (kein TODO mehr).
- `sandbox/Assets/Editor/ActFourBuilder.cs`: Gate-Paar auf `ActFourZone.ActFour`; Jensen-Modell `Leviathan.fbx` mit KayKit-Fallback; Menü `Sloplike/ActFour/Build + Verify` (eigene Datei, `SandboxBuilder` unberührt — S7-Paket läuft parallel).
- `sandbox/Assets/Tests/PlayMode/ActFourPlayTests.cs`: Gate-Test integriert (locked → H13+Tick → offen), neu BossGate-Freigabe (h20 einzige Pflichtquest, Jensen wacht genau 1x auf) und Jensen-Tod (Pointe-Flag, Save, Complete-Screen). 9/9 grün.
- `sandbox/Assets/Tests/PlayMode/AltmanMaudePlayTests.cs` (neu): 5 Tests — Altman-Visits 2a–2c (Flags, kein Kampf), RAM-Transform + Charge, Reveal bei Tod; Maude-Intro 3d, Transform 3e bei 50 %, Bark 3f, SI-Twist bei Tod. 5/5 grün.
- `sandbox/Assets/Tests/EditMode/StoryModelTests.cs`: erwartete Kennungen um `h20/h21` (Akt IV) ergänzt — minimaler Eingriff außerhalb der Datei-Grenze, von den Akzeptanzkriterien erzwungen (append-only + Suite grün); hier dokumentiert.
- FBX-Einbau: `RamAltman.fbx` (169 Meshes), `Maude.fbx` (39), `Leviathan.fbx` (94) via `xvfb-run blender` aus `art-src/hero-boss-redesign` (RAM-/Maude-/Leviathan-Builder), alle auf Skeleton-Rig (23 Bones, alle Meshes skinned, kein Rig-Mismatch). `.meta`-Guids frisch; `check-meta.py` OK (Characters-Verzeichnis).
- EditMode 93/93 grün (StoryModel/ActBossGate/ActProgress/Localization/StoryState/Akt3/QuestRule), PlayMode 17/17 grün (ActFour/AltmanMaude/Musk-Regression), Unity 6000.0.85f2. `loc-allowlist.txt` unverändert (neuer Code nutzt nur einwortige/underscore-Literale).
- Keine Änderung an BarrensBuilder/SandboxBuilder/ZoneGate/StoryDirector/CutsceneDirector/Build-Metriken (S7-Grenze eingehalten); keine neuen persistierten Felder.

## Nächste Schritte

Keine.

## Offene Punkte

Keine.
