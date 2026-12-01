# Sloplike Skill VFX Pipeline (O1 + Flipbooks)

Reproducible Konzern-Cyberpunk ability VFX toolchain for `unity-sandbox` (URP 17.0.4, Unity 6000.0.85f2, Linux-`llvmpipe` portable).

## Motivkatalog

Jede Fähigkeit trägt ein eigenes Tech-Motiv; die Namen folgen `LocCatalog.Names.cs` (`name.skill.*`) (Goal `sloplike-cyberpunk-abilities`). Prefab-Adressen, `DiabloSkills.Skill`, Audio-Keys und Kampfwerte bleiben unverändert. Farben stammen aus `sandbox/Assets/Scripts/Vfx/AbilityPalette.cs`, Builder sind `ClassAbilityVfxBuilder` und `SkillArtBuilder`, Sounds `docs/audio/manifest.json` + `scripts/audio/render_sfx.py`.

| Fähigkeit | Prefab | Motiv | Palette | Quellen | Sound-Key |
|---|---|---|---|---|---|
| Thermal-Burst | `SkillArt/FireballProjectile`, `FireballBlast` | Plasmagranate | Cyan-Kern, Magenta-Rand | `GlowAdditive`, `HazeAlpha` | `Whoosh`, `Blast` |
| Rail-Bolzen | `SkillArt/ArrowProjectile` | Railbolzen mit Ionenspur | Weiß-Cyan | KayKit `arrow_bow`, `GlowAdditive`-Trail | `Twang` |
| Kabel-Schnitt | `SkillArt/CleaveArc` | Vibroklinge, Hardlight-Ring | Cyan | `GlowAdditive` | `Whoosh` |
| Kabel-Schnitt (Sektor-Tank) | `FenCleave360`, `FenCleaveCone90` | Hydraulikschwung | Warnamber, Stahl | `VfxSlashArc360`, `VfxSlashCone90` | `Whoosh` |
| Schlepphaken | `FenMireHook` | Magnetgreifer am Kabel | Amber, Glykolgrün | `VfxHookChain`, `CoolantSplash` | `MireHook` |
| Rack-Beben | `FenSeismicSlam` | Hydraulikstampfer mit Rissgitter | Amber | `VfxShockwaveRing`, `VfxGroundDisc` | `Whoosh` |
| Schicht-Ramme | `FenBogCharge` | Rammsporn mit Kühlmittelspur | Glykolgrün | `VfxChargeChevron`, `CoolantSplash` | `BogCharge` |
| Öl-Lache | `FenMireGround` | Kühlmittel-Lache mit Dampf | Glykolgrün, Petrol | `VfxGroundDisc`, `CoolantSplash` | `MireGround` |
| Firewall-Schild | `FenIronVow` | Hardlight-Schildkuppel | Weiß, Amber | `VfxShieldDome` | `IronVow` |
| Signal-Puls | `LanternBoltVfx` | Laserimpuls aus dem Drohnenemitter | Weiß-Cyan | `VfxDroneCore`, `VfxBoltStreak` | `Lantern` |
| Micro-Drohnen | `LanternWispVfx`, `LanternWispStrike` | Begleitdrohne mit Rotorring | Cyan | `VfxDroneCore`, `PlasmaBurst` | `Lantern` |
| Overheat-Ring | `LanternSearingHalo`, `LanternHaloWard` | Plasmaring | Magenta, Cyan | `VfxShockwaveRing`, `PlasmaBurst` | `Halo` |
| Proxy-Blink | `LanternVeilStep` | Glitch-Teleport | Magenta | `VfxHealPillar`, `JammerStatic` | `Veil` |
| Hotfix-Strahl | `LanternMendingLight` | Nanobot-Reparaturstrahl | Mint | `VfxHealPillar` | `Heal` |
| Patch-Feld | `LanternRenewingCircle` | Reparaturfeld | Mint | `VfxGroundDisc` | `Heal` |
| Burst-Schuss | `RogueQuickShotTrail` | Smartgun-Tracer | Gelb, Cyan | `VfxBoltStreak` | `Twang` |
| Klingen-Takt | `RogueBladeFlurry` | Monofaser-Klingen | Magenta | `VfxSlashCone90` | `Whoosh` |
| Nebel-Ventil | `RogueSmokePot` | Ventil-Dampf mit Signalrauschen | Grau, Cyan-Rand | `VfxGroundDisc`, `JammerStatic` | `SmokePot` |
| Ghost-Roll | `RogueShadowRoll` | Tarnfeld-Flimmern | Violett | `VfxChargeChevron`, `JammerStatic` | `ShadowRoll` |
| Säure-Ampulle | `RogueVenomVial` | Säure-Kartusche | Säuregrün | `VfxGroundDisc`, `CoolantSplash` | `VenomVial` |
| Akku-Bombe | `RoguePowderKegBody`, `RoguePowderKegBlast` | Akku-Sprengsatz mit Lichtbogenentladung | Weiß-Cyan, Säuregrün | `VfxCellCharge`, `PlasmaBurst` | `PowderKeg` |

Die Cue-Keys `Fireball`, `Arrow` und `Cleave` (`DiabloAudio.PlayCue`) sind im selben Stil neu gerendert.

Flipbooks: `VfxFlipbook_PlasmaBurst_4x4` (Plasma, Lichtbogen), `VfxFlipbook_JammerStatic_4x4` (Störnebel, Tarnfeld), `VfxFlipbook_CoolantSplash_4x4` (Kühlmittel, Nanotoxin). Die Aufnahmen aller Fähigkeiten aus dem Windows-Player (`-ability-vfx-shots` und Standard-Shotcheck, 1920×1080) liegen unter [shots](shots), der [Kontaktbogen](shots/abilities_contact.webp) zeigt alle 21 im Überblick.

## Tool Stack

1. **Blender 4.2.9 LTS (`~/.local/blender/current/blender` / MCP `localhost:9876`)**
   - Generates 11 UV0- and vertex-color-authored low-poly (`<= 1500` verts) VFX meshes in `sandbox/Assets/Art/SkillVfx/Meshes/`:
     ```bash
     ~/.local/blender/current/blender -b --factory-startup -P docs/skill-vfx/build_vfx_meshes.py -- --out sandbox/Assets/Art/SkillVfx/Meshes
     ```
   - Renders 3 deterministic 4x4 RGBA flipbook atlases (`1024x1024`, row-major top-left to bottom-right) plus `VfxFlipbook_ZeroMotion.png` in `sandbox/Assets/Art/SkillVfx/Textures/`:
     ```bash
     ~/.local/blender/current/blender -b --factory-startup -P docs/skill-vfx/build_vfx_flipbooks.py -- --out sandbox/Assets/Art/SkillVfx/Textures
     ```

2. **Material Maker 1.8 CLI (`scripts/install-material-maker.sh` -> `~/.local/bin/material-maker`)**
   - Install or verify:
     ```bash
     bash scripts/install-material-maker.sh
     ```
   - Exports 5 procedural noise and radial mask `.ptex` graphs (`docs/skill-vfx/ptex/*.ptex`) to `<= 512 px` PNGs in `sandbox/Assets/Art/SkillVfx/Textures/`:
     ```bash
     python3 docs/skill-vfx/build_vfx_textures.py --out sandbox/Assets/Art/SkillVfx/Textures
     ```

3. **Unity URP Shaders (`sandbox/Assets/Art/SkillVfx/Shaders/`)**
   - `Sloplike/VFX/AbilityMesh`: dual UV scroll, optional polar UVs (`_UsePolar`), noise dissolve with glowing `_EdgeColor`, Fresnel rim, vertex/particle color support, configurable blend modes (`_SrcBlend`, `_DstBlend`), HDR `_Intensity`.
   - `Sloplike/VFX/AbilityFlipbook`: 4x4 row-major flipbook playback (`_Rows`, `_Cols`, `_FPS`, or `_UseManualFrame` + `_Frame`), smooth frame crossfade, and optional EmberGen-compatible RG motion-vector UV warping (`_MotionTex`, `_MotionStrength`).
   - `Sloplike/VFX/AbilityGroundZone`: radial telegraph rim (`_RimColor`, `_RimWidth`), animated inner swirl noise, pulse, and `_Progress` reveal/fade.

## EmberGen (O2) Drop-in Workflow

The `Sloplike/VFX/AbilityFlipbook` shader uses EmberGen's standard 4x4 row-major top-to-bottom layout:
1. Export a 4x4 RGBA color/emissive sheet (1024x1024 or 2048x2048 max per `AssetPipelineImportRules`) and optionally a 4x4 RG motion-vector sheet from EmberGen.
2. Place them under `sandbox/Assets/Art/SkillVfx/Textures/` (never under `Assets/AddressableAssets/SkillArt/`, which forces UI Sprite import).
3. Assign the color sheet to `_MainTex` and the motion-vector sheet (imported with sRGB disabled / Linear) to `_MotionTex`, then set `_MotionStrength` to `0.02–0.06`.
