---
goal: sloplike-cyberpunk-abilities
health_goals: [G-UNITYASSETS01]
branch: feature/sloplike-cyberpunk-abilities
status: completed
---

# Plan: sloplike-cyberpunk-abilities

Alle 21 Fähigkeiten bekommen Konzern-Cyberpunk-Motive in VFX und SFX. Adressen, Enum, Audio-Keys und Kampfwerte bleiben stabil (GOAL D4).

## Motivkatalog (Kriterium 1)

| Fähigkeit | Prefab | Motiv | Palette |
|---|---|---|---|
| Feuerkugel | FireballProjectile/Blast | Plasmagranate | Cyan-Kern, Magenta-Rand |
| Pfeil | ArrowProjectile | Railbolzen mit Ionenspur | Weiß-Cyan |
| Spalten | CleaveArc | Vibroklinge, Hardlight-Bogen | Cyan |
| Spalten (Fen) | FenCleave360/Cone90 | Hydraulikschwung | Warnamber + Stahl |
| Kettenhaken | FenMireHook | Magnetgreifer am Kabel, Kühlmittelspritzer | Amber + Glykolgrün |
| Erdstoß | FenSeismicSlam | Hydraulikstampfer, Rissgitter | Amber |
| Moorsturm | FenBogCharge | Rammsporn mit Kühlmittelspur | Glykolgrün |
| Sumpfgrund | FenMireGround | Kühlmittel-Lache mit Dampf | Glykolgrün-Cyan |
| Eisenschwur | FenIronVow | Hardlight-Schildkuppel | Amber-Weiß |
| Lichtblitz | LanternBoltVfx | Laserimpuls aus Drohnenemitter | Cyan |
| Irrlichter | LanternWispVfx/Strike | Begleitdrohne mit Rotorring | Cyan |
| Brennender Kranz | LanternSearingHalo/HaloWard | Plasmaring | Magenta-Cyan |
| Schleiersprung | LanternVeilStep | Glitch-Teleport | Magenta |
| Heilendes Licht | LanternMendingLight | Nanobot-Reparaturstrahl | Mint |
| Erneuernder Kreis | LanternRenewingCircle | Reparaturfeld | Mint |
| Schnellschuss | RogueQuickShotTrail | Smartgun-Tracer | Gelb-Cyan |
| Klingenwirbel | RogueBladeFlurry | Monofaser-Klingen | Magenta |
| Rauchtopf | RogueSmokePot | Störsender-Nebel | Grau mit Signalrauschen |
| Schattenrolle | RogueShadowRoll | Tarnfeld-Flimmern | Violett |
| Giftphiole | RogueVenomVial | Nanotoxin-Kartusche | Säuregrün |
| Pulverfass | RoguePowderKegBody/Blast | Akku-Sprengsatz, Lichtbogenentladung | Weiß-Cyan + Säuregrün |

## File Structure

- `docs/skill-vfx/README.md` — Motivkatalog, neue Asset-Namen
- `docs/skill-vfx/build_vfx_meshes.py` — `VfxDroneCore`, `VfxCellCharge`, `VfxNanoCartridge` ersetzen `VfxLanternOrb`, `VfxPowderKeg`, `VfxFlaskProjectile`
- `docs/skill-vfx/build_vfx_flipbooks.py` — `PlasmaBurst`, `CoolantSplash`, `JammerStatic` ersetzen `FireBlast`, `MireSplash`, `SmokePuff`
- `sandbox/Assets/Editor/ClassAbilityVfxBuilder.cs`, `sandbox/Assets/Editor/SkillArtBuilder.cs` — Palette und Asset-Namen
- `sandbox/Assets/Art/SkillVfx/{Meshes,Textures,Materials}/` — regenerierte Assets, alte Fantasy-Dateien gelöscht
- `sandbox/Assets/AddressableAssets/{SkillVfx,SkillArt}/` — neu gebaute Prefabs
- `docs/audio/manifest.json`, `scripts/audio/render_sfx.py`, `docs/audio/sfx.lock.json`, `sandbox/Assets/AddressableAssets/Sfx/*.wav` — 18 Skill-SFX
- `sandbox/Assets/Tests/EditMode/SkillVfxToolingTests.cs`, `scripts/test_vfx_pipeline.py` — neue Namen, Motiv-Guard

## Tasks

### T1 Guard zuerst (RED)
- `scripts/test_vfx_pipeline.py`: Test `test_skill_vfx_assets_have_no_fantasy_motifs` prüft Dateinamen unter `sandbox/Assets/Art/SkillVfx/{Meshes,Textures,Materials}` und SkillArt-Materialien gegen `Keg|Wood|Fire|Mire|Smoke|Flask|Ember|Bog|LanternOrb`; Test `test_skill_vfx_readme_lists_all_motifs` prüft 21 Zeilen im Motivkatalog.
- `docs/audio`: Test, dass die 18 Skill-Cues keine Prompt-Wörter `bronze|lantern|wooden|clay|mud|bog|harp|oath|powder` enthalten.
- Verify: `python3 -m pytest scripts/test_vfx_pipeline.py -q` → rot.

### T2 Blender-Meshes
- Drei neue Builder-Funktionen, alte entfernen; `<= 1500` Verts.
- `~/.local/blender/current/blender -b --factory-startup -P docs/skill-vfx/build_vfx_meshes.py -- --out sandbox/Assets/Art/SkillVfx/Meshes`; alte FBX + `.meta` löschen.

### T3 Flipbooks
- Drei neue Konfigurationen (Plasma: Kern weiß-cyan, Rand magenta; Coolant: glykolgrün, hohe Streuung; Jammer: grau mit harten Kanten und Rauschen).
- `blender -b --factory-startup -P docs/skill-vfx/build_vfx_flipbooks.py -- --out sandbox/Assets/Art/SkillVfx/Textures`; alte PNG + `.meta` löschen.

### T4 Builder
- `ClassAbilityVfxBuilder.cs`: Palette `NeonCyan`, `PlasmaMagenta`, `HazardAmber`, `CoolantGreen`, `RepairMint`, `JammerGrey`, `CloakViolet`, `AcidGreen`; Materialnamen ohne Fantasy-Wörter; neue Meshes/Flipbooks.
- `SkillArtBuilder.cs`: Plasmagranate, Railbolzen, Vibroklinge; Materialien `PlasmaAdditive`, `IonHaze` statt `FireAdditive`, `FireSmoke`.
- Unity batch: `-executeMethod ClassAbilityVfxBuilder.Build` und `SkillArtBuilder.Build`, danach `AddressablesSetup.Ensure`; verwaiste `.mat` löschen.
- `SkillVfxToolingTests.cs` Namenslisten anpassen.

### T5 SFX
- 18 Cyberpunk-Prompts in `docs/audio/manifest.json` und `render_sfx.py`.
- `python3 scripts/audio/render_sfx.py --only <18 Keys> --force`; `python3 scripts/check-sfx-clips.py`, `python3 scripts/check-audio-manifest.py`.

### T6 Doku + Kontaktbogen
- README-Motivkatalog; Kontaktbogen `docs/skill-vfx/shots/` über Unity-Kameraaufnahme je Prefab.

### T7 Verify
- `python3 ~/scripts/agent-workspace.py check`, `python3 -m pytest scripts -q`, `python3 scripts/check-meta.py`, `bash scripts/run-unity-tests.sh` (EditMode + PlayMode `failed == 0`), `python3 ~/scripts/check-unity-assets.py` (G-UNITYASSETS01), Windows-Shotcheck `scripts/shotcheck-windows.sh`.
