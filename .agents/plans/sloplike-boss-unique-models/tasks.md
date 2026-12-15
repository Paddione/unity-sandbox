---
goal: sloplike-boss-unique-models
health_goals: none
branch: feature/sloplike-boss-unique-models
status: completed
---

# Plan: sloplike-boss-unique-models

## File Structure
- `art-src/industrial-gear/gear_kit.py` (neu): Körperprobe, Primitive, Körperanpassung, Export, Vorschau.
- `art-src/industrial-gear/boss_unique_models.py` (neu): Modellbau je Id im Unity-Montageraum, Export `.bytes`, `Unique_*`-Icons aus den Modellen.
- `art-src/industrial-gear/equipment.py`: alte `Unique_*`-Kompositionen entfernt, Volllauf überspringt `Unique_*`.
- `sandbox/Assets/AddressableAssets/GearMeshes/Unique_*.bytes` (neu, 25).
- `sandbox/Assets/Scripts/Classes/GearMeshAsset.cs` (neu): Parser, Mesh-Cache, Material-Cache nach Oberfläche.
- `sandbox/Assets/Scripts/Classes/HeroGearModels.BossUniques.cs`: Modelle und Limb-Teile aus den Assets.
- `sandbox/Assets/Scripts/Classes/HeroGearModels.cs`: `CreateGlove`/`CreateBoot`/`CreateBelt` nutzen Assets, `LimbLook.Accent` entfällt.
- `sandbox/Assets/Tests/EditMode/BossUniqueModelTests.cs` (neu).

## Format `.bytes` (little endian)
`"BUG1"`, int32 Teile; je Teil: uint8 Namenslänge + UTF-8, int32 Untermeshes; je Untermesh: float32 r g b a (sRGB), metallic, smoothness, emission, int32 Vertices, je Vertex 6 × float32 (Position, Normale), int32 Indizes, int32 je Index.

## Tasks
1. Blender-Skript mit Helfern und 25 Modellen, Export, Sichtprüfung per Render.
2. Unity-Loader und Anbindung (Montage, Limb-Teile, Vorschau), Akzent-Code entfernen.
3. `BossUniqueModelTests` (Teile, Vertices, Rahmen, Knochen), `SloplikeHeroArt`, `HeroEquipmentAppearanceTests`.
4. Icons aus Modellen neu rendern, Sprite-Import, Kontaktbogen.
5. Windows-Build, `-boss-unique-shots`, Sichtprüfung, Nachjustieren.
6. Verify-Gate `--tests all`, check-meta, Doku, PROGRESS 100 %, `land`.
