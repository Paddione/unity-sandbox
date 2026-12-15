# Goal: sloplike-hero-gear-display

health_goals: none (Einmalige Darstellungskorrektur; die Regression sichert ein PlayMode-Test im R4-Testgate.)
plan_refs: [.agents/plans/sloplike-hero-gear-display/tasks.md]

## Objective
Der Sloplike-Held (NormaloBoy und NormaloGirl) sieht in Spielkamera und Paperdoll ohne Ausrüstung sauber aus und zeigt jede angelegte Rüstung sichtbar und passend sitzend. Das gilt für alle Rüstungsplätze (Rüstung, Helm, Handschuhe, Stiefel, Gürtel) und jede Rarität. Kein angelegtes Teil bleibt unsichtbar, schwebt oder durchdringt Kopf, Haare oder Hoodie sichtbar.

## Ist-Befunde
- B1 `HeroEquipmentAppearance.Id()` (`sandbox/Assets/Scripts/Classes/HeroEquipmentAppearance.cs`) liefert nur für `ItemRarity.Unique` eine ID. Gewöhnliche, magische und seltene Rüstungen und Helme haben daher kein Modell, der Held wirkt unausgerüstet.
- B2 Handschuhe, Stiefel und Gürtel haben über `HeroGearModels.VisualKey` und `Limbs` bereits Basis-Looks je Basistyp. Rüstung und Helm haben keine.
- B3 Basistypen ohne Look (`Items/ItemDatabase.cs`): Rüstung `Breastplate`, `ClothTunic`, `LeatherVest`; Helm `Helm`, `Circlet`, `Hood`.
- B4 Unique-Rüstung und -Helm sind starre Meshes am `chest`- bzw. `head`-Knochen. Helme sitzen mit festem Versatz `(0, .47, 0)` und Skalierung `(1.85, 1, 1.85)` (`HeroGearModels.Create`). Die Boss-Uniques sind `GearMeshAsset`-Meshes aus Blender (`sloplike-boss-unique-models`).
- B5 `ClassCatalog.All` enthält nur `hero`. Die Messing-Starterplatte erscheint nur für `fenwalker` und ist für den Helden unsichtbar.
- B6 Vorhandene Belege: `HeroEquipmentAppearanceTests` (PlayMode), Shotcheck-Partials `DiabloShotCheck.Equipment.cs` und `DiabloShotCheck.BossUniques.cs`, Trage-Aufnahmen unter `docs/sloplike/boss-unique-models/shots/`.

## Entscheidungen
- D1 Volle Matrix prüfen: nackt, jede Basis je Rüstungsplatz und jedes Rüstungs-Unique an Boy und Girl. Alle gefundenen Darstellungsfehler werden behoben (Eigner, 2026-12-15).
- D2 Jede Rüstungs- und Helmbasis bekommt einen eigenen prozeduralen Look nach dem Muster von `Limbs`. Die Rarität ändert nur Farbe oder Akzent. Uniques mit eigenem Modell behalten es (Eigner, 2026-12-15).
- D3 Abnahme über Windows-Shotcheck-Kontaktbögen und automatisierte Tests, ohne gesonderten Eigner-Playtest (Eigner, 2026-12-15).
- D4 Die Sichtbarkeit wird für Netz-Mirrors mitgeführt (`visualArmor`/`visualHelmet` tragen den Visual-Key statt nur die Unique-ID), damit Koop-Mitspieler denselben Look sehen. Begründung: sonst bleibt B1 für entfernte Helden bestehen.

## Erfolgskriterien
1. Jede angelegte Rüstung und jeder Helm jeder Rarität erzeugt ein sichtbares Modell, und das Ablegen stellt den nackten Zustand wieder her — Nachweis: PlayMode-Test über alle Basen und Rüstungs-/Helm-Uniques an Boy und Girl (Renderer vorhanden, aktiv, Bounds am Knochen) grün.
2. Lokaler Held und Netz-Mirror zeigen denselben Visual-Key — Nachweis: EditMode- oder PlayMode-Test für die `visualArmor`/`visualHelmet`-Ableitung grün.
3. Kein sichtbares Schweben oder Durchdringen in Spielkamera und Paperdoll, nackt und für jede Basis und jedes Unique je Rüstungsplatz an Boy und Girl — Nachweis: Windows-Shotcheck-Kontaktbögen unter `docs/sloplike/hero-gear-display/` mit Befundliste je Bild; jeder gefundene Fehler mit Vorher-/Nachher-Bild behoben.
4. Projekt- und Testgates sind grün — Nachweis: `python3 ~/scripts/unity-verify.py <worktree> --tests all` Verdict pass, ungefilterte Volläufe in `docs/test-runs.jsonl` mit `failed == 0`, Repo-Verify (`KayKitAssets.Verify`, `pytest scripts`, `check-meta`) grün.

## Nicht-Ziele
- Waffenmodelle für Nicht-Unique-Waffen und Änderungen am Kampfsystem oder an Item-Werten.
- Begleiter, Gegner und Bosse.
- Neue Blender-Meshes für Basistypen; Basen bekommen prozedurale Looks.

## Abhängigkeiten
- Unity 6000.0.85f2, Windows-Shotcheck über `scripts/shotcheck-windows.sh` mit WIP-Stage `Games\sloplike-wip`.
