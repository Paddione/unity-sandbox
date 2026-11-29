# Progress: sloplike-act-four

Prozent: 75 % (Integration steht, Tests grün; Autoplay/Shots/Voice ausstehend)

## Erledigt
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
1. `KayKitAssets.Verify` per repo.yaml-Befehl laufen lassen.
2. Autoplay bis Jensen (`-seed 0` Exit 0 bis `complete`) + Windows-Shots (Mensch-/Monsterform je Boss) + Voice-QA.
3. Cutscene `intro.jensen` registrieren (BossIntroTimelineBuilder, eigenes Paket), h20/h21-Pickups im Builder, Altman/Maude-Szenenplatzierung (BarrensBuilder, eigenes Paket).

## Offene Punkte
- Eigner-Abnahme 2026-11-29 („abnahme erteilt“): Zone, Jensen-Kampf und Pointe (Design/Texte) sind abgenommen; ausstehend nur Integration und technische Belege.
- Kriterien 1–3 brauchen Autoplay-/Shot-/Voice-Belege (s. oben); PROGRESS bleibt bis dahin unter 100 %.
- Altman/Maude haben Controller + FBX, aber keine Szenen-Encoder (BarrensBuilder gehört einem anderen Paket).
- Jensen-Intro-Cutscene fehlt (kein `intro.jensen`-Eintrag); Gate-Retry läuft, bis er registriert ist.
