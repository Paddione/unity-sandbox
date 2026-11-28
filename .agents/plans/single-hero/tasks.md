---
goal: sloplike-protagonist-evolution
health_goals: [G-DIABLO02]
branch: feature/single-hero
---

# Plan: single-hero (Ein-Helden-System statt Klassen)

Goal: `.agents/goals/sloplike-protagonist-evolution/GOAL.md` (D1–D5). Folge-Goal: `sloplike-spellbook-hud`
(Zauberbuch-UI und Drag & Drop baut auf `HeroLoadout` aus diesem Plan auf).

## Ansatz

Kleinster Eingriff statt Abriss: `ClassCatalog` bleibt als Fassade, liefert aber für jede Id einen
einzigen `ClassDefinition` **Hero** (`id = "hero"`), dessen `skills` alle Nicht-Basis-Skills enthält.
Damit gelten `Has`/`CanCast`/`IsSpecialty` für alle Skills, die Klassen-Combos (`ClassCombos`,
schon skill- statt klassenbasiert) wirken für jeden, und `RefundForeignRanks` erstattet nichts
mehr. Welche Skills auf welcher Taste liegen, bestimmt neu `HeroLoadout` (12 Slots), welche
gewirkt werden dürfen `SkillUnlocks` (Stufe + Zauberbuch-Gate). Netz-Int-Vertrag der `Skill`-Werte
bleibt unverändert.

## File Structure

| Datei | Aktion | Zweck |
|---|---|---|
| `sandbox/Assets/Scripts/Classes/ClassCatalog.cs` | ändern | `Hero` (alle Kit-Skills, Faktoren 1,25/1,25, Attribute 2/2/1, Modellpfad Normalo), `Get` → immer `Hero`, `All = { Hero }`; alte Id-Konstanten bleiben für Migration |
| `sandbox/Assets/Scripts/Classes/HeroLoadout.cs` | neu | 12 Slots (`Skill?` als int, −1 leer), Tasten Q/E/R/Space/F/G + 1–6, `Set/Swap/Clear`, Serialisierung `int[12]` |
| `sandbox/Assets/Scripts/Classes/SkillUnlocks.cs` | neu | feste Freischaltreihenfolge aller Kit-Skills, Stufen-Schwellen (Start: Fireball, Arrow, Cleave, Quick Shot; danach alle 2 Stufen einer), `IsUnlocked(skill, level, spellbookOpen)`; vor dem Zauberbuch-Gate nur Startskills |
| `sandbox/Assets/Scripts/DiabloSkills.cs` | ändern | Eingabe liest `HeroLoadout` (12 Tasten), `Cast` prüft `SkillUnlocks` |
| `sandbox/Assets/Scripts/Save/SaveGame.cs`, `Save/SaveService.cs`, `Save/RunProfile.cs` | ändern | v18: Felder `loadout int[12]`, `spellbookOpen`; Migration `V17ToV18`: `classId` → `hero`, altes Klassen-Kit auf Slots 0–5, `spellbookOpen = Akt I abgeschlossen` |
| `sandbox/Assets/Scripts/Zones/ActProgress.cs` | ändern | Akt-I-Abschluss setzt `spellbookOpen` und spielt eine kurze Story-Zeile (Zauberbuch-Moment) |
| `sandbox/Assets/Scripts/Items/ItemDatabase.cs`, `Loot/LootDrop.cs` | ändern | Klassenbindung weg: Unique-Waffen aus dem Gesamtpool, kein 70-%-Klassenfilter, Ausrüsten ohne Klassenprüfung |
| `sandbox/Assets/Scripts/Menu/ClassSelectUI.cs` | ändern | Charaktererstellung ohne Klassenschritt (Gender/Frisur/Haarfarbe/Build/Name bleiben) |
| `sandbox/Assets/Scripts/Classes/ClassAppearance.cs` | ändern | Normalo-Basis Junge/Mädchen (vorerst KayKit-Basis neutral eingefärbt; eigene Blender-Modelle als Folgeschritt im Boss-/Art-Goal) |
| `sandbox/Assets/Scripts/Localization/*` | ändern | Texte „Held“/„Zauberbuch geöffnet“ DE/EN |
| `sandbox/Assets/Tests/EditMode/HeroLoadoutTests.cs`, `SkillUnlocksTests.cs`, `SaveMigrationV18Tests.cs` | neu | Regeln, Migration |
| `sandbox/Assets/Tests/PlayMode/SpellbookGatePlayTests.cs` | neu | Gate nach Akt-I-Boss, Tasten wirken Loadout |
| bestehende Tests mit Klassenannahmen | anpassen | `ClassCatalog`-/Kit-/Loot-Klassentests auf Hero-Semantik |

## Partials

### P1 — Datenmodell (`ClassCatalog`, `HeroLoadout`, `SkillUnlocks`) + EditMode-Tests
- Tests zuerst (`HeroLoadoutTests`, `SkillUnlocksTests`), dann Implementierung.
- Verify: `PLATFORMS=EditMode TEST_FILTER=HeroLoadoutTests bash scripts/run-unity-tests.sh` und `TEST_FILTER=SkillUnlocksTests` grün.

### P2 — Eingabe und Wirken (`DiabloSkills`)
- 12 Tasten auf `HeroLoadout`, `Cast` lehnt gesperrte Skills ab (kein Cooldown-Verbrauch).
- Verify: EditMode `DiabloSkills`-Tests grün; PlayMode-Fall „Taste 1 wirkt Slot 6“.

### P3 — Save v18 + Migration
- `SaveGame.CurrentVersion = 18`, `V17ToV18`, `RefundForeignRanks` bleibt, erstattet bei Hero nichts.
- Verify: `SaveMigrationV18Tests` (v17-Fenwalker/Lanternbearer/Rogue-Fixtures → Hero mit Kit auf Slots 0–5, Ränge erhalten).

### P4 — Beute ohne Klassenbindung
- Verify: angepasste `ItemDatabase`/`LootDrop`-Tests; `G-DIABLO02`-Probe grün.

### P5 — Charaktererstellung + Aussehen + Gate
- `ClassSelectUI` ohne Klassenschritt, `ClassAppearance` Normalo, `ActProgress` setzt `spellbookOpen` mit Story-Zeile.
- Verify: `SpellbookGatePlayTests`; Koop-Peers übernehmen Gate über bestehende Story-Übertragung.

### P6 — Gesamtverifikation
- `bash scripts/run-unity-tests.sh` (EditMode + PlayMode grün), Autoplay `-seed 0` Exit 0 bis `complete`, Koop-Autoplay Host+Client Exit 0, `python3 ~/scripts/agent-workspace.py verify` (KayKitAssets.Verify, pytest, check-meta), Einträge in `docs/test-runs.jsonl` (R4).

## Risiken
- Viele Tests setzen Klassen-Kits voraus (`classId` in 22 Dateien): P1 sammelt die Liste per `grep -rln 'ClassCatalog\.\|classId' sandbox/Assets` und passt sie in den jeweiligen Partials an.
- Autoplay nutzt `-class`: bleibt als No-Op-Option erhalten, damit CI-Skripte nicht brechen.
- Normalo-Modelle aus Blender sind nicht Teil dieses Plans (Blender-Fenster aktuell geschlossen); P5 nutzt eine neutrale KayKit-Basis als Platzhalter.
