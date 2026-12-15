---
goal: sloplike-hero-gear-display
health_goals: none
branch: feat/sloplike-hero-gear-display
status: completed
---

# Plan: sloplike-hero-gear-display

## File Structure
- `sandbox/Assets/Scripts/Classes/HeroGearModels.Bases.cs` (neu): prozedurale Looks für die Rüstungsbasen `ClothTunic`, `LeatherVest`, `Breastplate` und die Helmbasen `Hood`, `Helm`, `Circlet`; `BodyVisualKey(ItemInstance, ItemSlot)` liefert Unique-ID mit Modell, sonst `<Basis>` (Magic) oder `<Basis>:rare` (Rare); Rarität färbt nur den Akzent.
- `sandbox/Assets/Scripts/Classes/HeroGearModels.cs`: `IsKnown`/`Create` lösen Basis-Keys mit Raritätssuffix auf; Helm-Sitz je Modell statt fester Konstante, falls die Shots es verlangen.
- `sandbox/Assets/Scripts/Classes/HeroEquipmentAppearance.cs`: Rüstung und Helm über `BodyVisualKey` statt `Id()`.
- `sandbox/Assets/Scripts/DiabloNetworkPlayer.Items.cs`: `VisualId` über `BodyVisualKey`, Mirrors sehen dieselben Basis-Looks.
- `sandbox/Assets/Scripts/DiabloShotCheck.HeroGear.cs` (neu) + Dispatch in `DiabloShotCheck.cs`: `-hero-gear-shots` nimmt Boy und Girl nackt sowie jede Basis × Rarität und jedes Rüstungs-/Helm-Unique je Platz (inkl. Handschuhe, Stiefel, Gürtel) vorn/hinten und im Paperdoll auf.
- `sandbox/Assets/Tests/EditMode/HeroGearVisualKeyTests.cs` (neu): Key-Ableitung je Basis, Rarität und Unique; jeder Key ist `IsKnown`.
- `sandbox/Assets/Tests/PlayMode/HeroEquipmentAppearanceTests.cs`: neuer Test über alle Basen × Rarität und alle Rüstungs-/Helm-Uniques (sichtbarer Renderer, Bounds nahe Knochen, Ablegen räumt auf).
- `docs/sloplike/hero-gear-display/` (neu): Kontaktbögen, Befundliste, README.

## Tasks
1. RED: `HeroGearVisualKeyTests` und PlayMode-Test für sichtbare Basis-Rüstung/-Helme schreiben, gefiltert laufen lassen, Fehlschlag belegen, Commit `test(red): …`.
2. `HeroGearModels.Bases.cs` mit sechs Basis-Looks und `BodyVisualKey`; Verdrahtung in `HeroEquipmentAppearance` und `DiabloNetworkPlayer.Items`; gefilterte Tests grün.
3. Shotcheck-Modus `-hero-gear-shots` mit Kontaktbogen-Ausgabe; Windows-Build, Stage nach `Games\sloplike-wip`, Shotcheck-Lauf, Befundliste je Bild (Schweben, Clipping, Unsichtbarkeit).
4. Gefundene Sitzfehler korrigieren (Helm-Versatz/-Skalierung je Modell, Brustteil-Tiefe, Limb-Offsets), erneuter Shotcheck mit Vorher-/Nachher-Bildern.
5. `unity-verify.py <worktree> --tests all`, ungefilterte Volläufe in `docs/test-runs.jsonl`, Repo-Verify, Doku (`SLOPLIKE.md`, README unter `docs/sloplike/hero-gear-display/`), PROGRESS auf 100 %, `land`.
