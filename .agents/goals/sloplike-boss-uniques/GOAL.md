# Goal: sloplike-boss-uniques

health_goals: none (einmalige Inhaltserweiterung; Dauerprüfung über die Unity-Suites und das R4-Test-Gate)
plan_refs: [.agents/plans/sloplike-boss-uniques/tasks.md]

## Objective
Jeder der fünf Signaturbosse von Sloplike (Geister-Pilot, Musk, RAM Altman, Maude, Jensen) hat einen eigenen Pool aus fünf Unique-Gegenständen. Name, Lore-Zeile und Fähigkeit jedes Stücks greifen Thema und Signaturmechanik des Bosses auf. Die Bosse lassen sie per Chance fallen. Jedes Stück hat ein eigenes Icon und eine Fähigkeit, die im Spiel tatsächlich wirkt, auch im Koop.

## Ist-Befunde
- B1 Bosse droppen keine eigenen Uniques. `BossController.OnBossDeath` (`Enemies/BossController.cs:287`) setzt nur `LastBossDrop`. Einzige Ausnahme ist `GlasswrightController.DropZoneUnique` (`:235`) mit `ZoneUniqueIds`.
- B2 Uniques stehen als Factory-Map `UniqueFactories` in `Items/ItemDatabase.cs`. Fähigkeiten laufen über Id-Prüfungen in `Items/BuildUniqueEffects.cs` und `Items/GearUniqueEffects.cs`. Koop-Effekte nutzen `GearEffect` und den Host-Relay.
- B3 Unique-Icons nutzen das Icon des Basistyps (`DiabloMenuArt.ItemIcon` → `UniqueBaseFor` → `MenuArt/<baseType>`), sonst Glyph-Fallback. 47 gebackene PNG unter `sandbox/Assets/AddressableAssets/MenuArt/`, gerendert von `art-src/industrial-gear/equipment.py` (Blender, `icon(name)`).
- B4 Boss-Controller: `Bosses/{Musk,Altman,Maude,Jensen}BossController.cs`, Geister-Pilot über `Enemies/BossController.cs`. Signaturmechaniken in `SLOPLIKE.md`, Abschnitt „Boss-Signaturkämpfe (2026-12-14)“.
- B5 Itemlevel von Bossen: Zone + 2 (`ItemLevelRules.ForDrop(..., LootTier.Boss)`). `RollUnique` setzt die Werte an die Obergrenze des Brackets. Unique-Pity und Magic Find existieren.
- B6 Baseline `24cace9`: EditMode 918/918, PlayMode 541/541 (`docs/test-runs.jsonl`). Save-Version 19.

## Entscheidungen
- D1 Umfang: die fünf Signaturbosse, also 25 Items. Glasswright behält seine zwei Zonen-Uniques. (Eigner, 2026-12-15)
- D2 Dropregel: Der erste Kill je Boss und Lauf droppt garantiert ein Stück aus dem Pool des Bosses, danach 35 % je Kill, skaliert mit Magic Find. Im Koop würfelt jeder Held einzeln. Sektorwächter nutzen den Pool des Bosses, dessen Boden der Run belegt. (Eigner, 2026-12-15)
- D3 Art: ein eigenes 256-px-Blender-Icon je Item aus `equipment.py` im Farb- und Formenlook des Bosses. Am Helden bleibt das Modell der Slot-Basis. (Eigner, 2026-12-15)
- D4 Slotverteilung je Boss: Waffe, Rüstung, Helm und zwei aus Handschuhe/Stiefel/Gürtel, über die Bosse rotiert. Die Waffen verteilen sich über die drei Klassen. (Eigenentscheidung: deckt alle sechs Slots ab und nutzt die bestehende Klassenbindung)
- D5 Jede Fähigkeit ist eine eigene Mechanik (Proc, Aura, Trigger oder Fertigkeitsumbau), kein reiner Werteträger. Keine zwei Items teilen sich eine Mechanik. Werte stehen in `Balance/BalanceTable`. (Eigenentscheidung analog zu `BossSignatureCatalogTests.NoTwoBosses_ShareAMechanic`)
- D6 Die Erstkill-Garantie läuft über Story-Flags pro Lauf. Ein neues Save-Feld kommt nur, falls nötig, dann mit Migration v19→v20. (Eigenentscheidung)
- D7 Texte (Name, Lore, Effekt) auf DE und EN im Loc-Katalog im Tech-Satire-Ton der Bosse. (Eigenentscheidung)
- D3a Nachtrag 2026-12-15: Am Helden trägt jedes Stück ein eigenes prozedurales Modell (`HeroGearModels.BossUniques.cs`). Grund: `SloplikeHeroArt.Verify` und `HeroEquipmentAppearanceTests` verlangen für jede Unique-Id ein eigenes Modell mit eigener Geometrie. Das Basis-Modell hätte beide Gates gebrochen.
- D5a Nachtrag 2026-12-15: Vier Mechaniken wurden für die Koop-Autorität auf eine Seite gelegt: `leather-jacket` gibt Schild statt Schadensring, `buy-more-belt` heilt statt den Flask-Cooldown zu kürzen, `constitution-lantern` markiert Angreifer beim Besitzer, `compute-censer` lässt GPUs nach 10 s verfallen statt bei Treffer. Grund: Gegnerschaden gilt nur auf dem Host, Heldenschaden nur beim Besitzer. Kriterium 3 prüft die Klasse `BossUniqueEffectPlayTests` (PlayMode), die als `BossUniqueEffectTests` geplant war.

## Erfolgskriterien
1. `BossUniqueCatalog` ordnet jedem der fünf Bosse genau fünf eindeutige Unique-Ids zu, und `ItemDatabase.CreateUnique` erzeugt jedes Stück. — Nachweis: EditMode `BossUniqueCatalogTests` (5×5, keine Duplikate, keine geteilte Mechanik, DE- und EN-Texte vorhanden).
2. Die Dropregel D2 greift: Erstkill garantiert, Folgekills nach 10 000 Seed-Würfen bei 35 % ±2 %, Koop-Helden würfeln einzeln. — Nachweis: EditMode `BossUniqueDropTests` plus ein PlayMode-Test, in dem ein Boss-Kill ein Item aus dem richtigen Pool spawnt.
3. Alle 25 Fähigkeiten wirken. — Nachweis: je Item ein Test, der den Effekt mit angelegtem Stück misst und ohne Stück ausschließt (25 grüne Fälle in `BossUniqueEffectTests`), dazu ein Test für den Client-Pfad über den Host-Relay.
4. 25 neue Icons liegen unter `AddressableAssets/MenuArt/` und ersetzen bei Boss-Uniques das Basis-Icon. — Nachweis: EditMode-Test (jede Boss-Unique-Id löst ein gebackenes Sprite auf, kein Glyph-Fallback) und der Kontaktbogen `docs/sloplike/boss-uniques/icons-sheet.png`.
5. Im Spiel sichtbar: Tooltip-Shots je Boss (Icon, Name, Lore, Effekt) und mindestens ein Bodendrop nach Boss-Kill. — Nachweis: Windows-Shotcheck, Shots unter `docs/sloplike/boss-uniques/`.
6. Keine Regression. — Nachweis: `python3 ~/scripts/unity-verify.py <worktree> --tests all` Exit 0 mit ungefiltertem Volllauf (EditMode ≥ 918 + neu, PlayMode ≥ 541 + neu, 0 failed) in `docs/test-runs.jsonl`, Autoplay `-seed 0` Exit 0 bis `boss5`, `python3 scripts/check-meta.py` grün.
7. `SLOPLIKE.md` ist um den Abschnitt ergänzt, das Goal per `land` auf `main`. Eigner-Playtest ist als Abnahme markiert. — Nachweis: Commit auf `main`, Abschnitt in `SLOPLIKE.md`.

## Nicht-Ziele
- Importierte oder modellierte 3D-Assets für die Stücke (die prozeduralen Heldenmodelle aus D3a bleiben im Scope)
- Neue Bosse oder Uniques für Glasswright, Thewes oder Eliten
- Änderungen an Raritätsgewichten der normalen Droptabellen und an der Unique-Pity

## Abhängigkeiten
- Blender headless für die Icon-Renders, Unity 6000.0.85f2 (Batchmode oder Editor), Windows-Stage `Games\sloplike-wip` für den Shotcheck
