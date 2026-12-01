# Goal: sloplike-cyberpunk-abilities

health_goals: [G-UNITYASSETS01]
plan_refs: [.agents/plans/sloplike-cyberpunk-abilities/tasks.md]

## Objective
Alle 18 Klassenfähigkeiten und die drei Basisfähigkeiten (Feuerkugel, Pfeil, Spalten) von Sloplike sehen und klingen wie industrieller Konzern-Cyberpunk statt Fantasy. Jede Fähigkeit bekommt ein eigenes Tech-Motiv (z. B. Sumpf → Kühlmittel/Hydraulik, Irrlichter → Drohnen, Lichtkranz → Plasmaring, Rauchtopf → Störsender-Nebel, Pulverfass → Akku-Sprengsatz), während Wirkung, Reichweite und Lesbarkeit im Kampf unverändert bleiben.

## Ist-Befunde
- B1 `sandbox/Assets/Scripts/Vfx/ClassAbilityVfx.cs` lädt 22 Prefabs unter `sandbox/Assets/AddressableAssets/SkillVfx/` (`Fen*`, `Lantern*`, `Rogue*`); Basisfähigkeiten liegen in `AddressableAssets/SkillArt/` (`FireballProjectile`, `FireballBlast`, `ArrowProjectile`, `CleaveArc`, `FireAdditive.mat`, `FireSmoke.mat`).
- B2 Die VFX-Quellen stammen aus `docs/skill-vfx/` (`build_vfx_meshes.py`: 12 Meshes, `build_vfx_flipbooks.py`: `FireBlast`, `MireSplash`, `SmokePuff`, `build_vfx_textures.py`: Material-Maker-Masken) und `sandbox/Assets/Editor/ClassAbilityVfxBuilder.cs`. `sloplike-industrial-art` (100 %) hat davon nur `VfxFlaskProjectile`, `VfxLanternOrb`, `VfxPowderKeg` und `Mat_Rogue_KegWood` umgefärbt; Formen (Fass, Laterne, Irrlicht) und Flipbooks (Feuer, Schlamm, Rauch) sind Fantasy.
- B3 Skill-Sounds kommen aus `DiabloAudio.Play*` (`Lantern`, `Halo`, `Veil`, `MireHook`, `BogCharge`, `MireGround`, `IronVow`, `SmokePot`, `ShadowRoll`, `VenomVial`, `PowderKeg`, `Fireball`, `Arrow`, `Cleave`, `Whoosh`, `Twang`, `Blast`, `Heal`) als `sandbox/Assets/AddressableAssets/Sfx/<key>.wav`, gerendert über `scripts/audio/render_sfx.py` (Unsloth Studio, Stable-Audio-3-Small-SFX auf GPU 0) mit Prompts in `docs/audio/manifest.json`, Lock `docs/audio/sfx.lock.json`, Gates `scripts/check-sfx-clips.py` und `scripts/check-audio-manifest.py`.
- B4 Tests: EditMode `ClassAbilityVfxTests`, `SkillVfxToolingTests`, PlayMode `VfxSpawnTests`; `scripts/test_vfx_pipeline.py`; Shotcheck `scripts/shotcheck-windows.sh`.
- B5 Fähigkeitsnamen und -beschreibungen (`LocCatalog.Skill.cs`, `LocCatalog.Names.cs`) gehören zum Goal `sloplike-cyberpunk-world-quests`.

## Entscheidungen
- D1 Umfang VFX + SFX; Namen/Texte bleiben im Goal `sloplike-cyberpunk-world-quests` (Eigner-Antwort, 2026-12-01).
- D2 Neue Tech-Motive je Fähigkeit mit neuen Meshes/Flipbooks aus Blender, nicht nur Umfärben (Eigner-Antwort, 2026-12-01).
- D3 SFX lokal über `render_sfx.py` neu generieren (Eigner-Antwort, 2026-12-01).
- D4 Prefab-Adressen, `DiabloSkills.Skill`-Enum, Audio-Keys, Spawn-Zähler und Kampfwerte bleiben stabil, damit Tests, Netzwerk-Sync und Saves unberührt bleiben.
- D5 Health-Kopplung über `G-UNITYASSETS01` (`~/scripts/check-unity-assets.py`).

## Erfolgskriterien
1. Ein Motivkatalog `docs/skill-vfx/README.md` ordnet allen 21 Fähigkeiten Tech-Motiv, Palette und Asset-Quellen zu — Nachweis: Diff der README.
2. Alle 22 SkillVfx-Prefabs und die SkillArt-Prefabs der Basisfähigkeiten nutzen neue bzw. überarbeitete Meshes und Flipbooks aus den Blender-/Material-Maker-Quellen; keine Holzfass-, Laternen-, Feuer- oder Schlamm-Motive mehr — Nachweis: Builder-Läufe, `python3 -m pytest scripts/test_vfx_pipeline.py -q`, Kontaktbogen aller Fähigkeiten unter `docs/skill-vfx/shots/`.
3. Alle Skill-SFX-Keys aus B3 sind mit Cyberpunk-Prompts neu gerendert und gemastert — Nachweis: `python3 scripts/check-sfx-clips.py` und `python3 scripts/check-audio-manifest.py` grün, geänderte Hashes in `docs/audio/sfx.lock.json`.
4. Repo- und Unity-Prüfungen grün — Nachweis: `python3 -m pytest scripts -q`, `python3 scripts/check-meta.py`, `bash scripts/run-unity-tests.sh` (EditMode + PlayMode `failed == 0`, R4-Beleg in `docs/test-runs.jsonl`).
5. Der Windows-Player zeigt die neuen Fähigkeiten im Kampf — Nachweis: Shotcheck über `scripts/shotcheck-windows.sh` mit Aufnahmen je Klasse ohne FAIL. Geschmacksabnahme durch den Eigner bleibt separat.

## Nicht-Ziele
- Fähigkeitsnamen, -beschreibungen und UI-Texte (Goal `sloplike-cyberpunk-world-quests`).
- Änderungen an Schaden, Abklingzeiten, Reichweiten, Statuseffekten oder Netzwerkprotokoll.
- Skill-Icons der Aktionsleiste (bereits durch `sloplike-industrial-art` erneuert).

## Abhängigkeiten
- Blender 4.2 (`~/.local/blender/current/blender`), Material Maker CLI, Unsloth Studio auf GPU 0 für SFX, Windows-Shotcheck gemäß `repo.yaml`.
