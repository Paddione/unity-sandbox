# Helden-Ausrüstungsdarstellung (sloplike-hero-gear-display)

Stand: 2026-12-15, Build aus `feat/sloplike-hero-gear-display` (`bd498fa`), Windows-Player
`Games\sloplike-wip`, 1600×900, Shotcheck `-hero-gear-shots` (255 Shots).

## Was sich geändert hat

| Befund (GOAL.md) | Fix | Code |
|---|---|---|
| B1 `HeroEquipmentAppearance.Id()` lieferte nur für Uniques eine ID; gewöhnliche, magische und seltene Rüstungen und Helme hatten kein Modell | `BodyVisualKey(item)` liefert die Unique-ID (mit Modell), sonst den Basis-Look: `<Basis>` (Magic) bzw. `<Basis>:rare` (Rare); Rarität färbt nur den Akzent | `HeroGearModels.Bases.cs`, `HeroEquipmentAppearance.cs` |
| Helm-/Rüstungsbasen ohne Look (`ClothTunic`, `LeatherVest`, `Breastplate`; `Hood`, `Helm`, `Circlet`) | sechs prozedurale Basis-Looks nach dem Muster von `Limbs` (Platten, Bänder, Buckles, Akzentbalken), je Slot am `chest`-/`head`-Knochen | `HeroGearModels.Bases.cs` |
| Netz-Mirrors sahen nur Unique-IDs | `DiabloNetworkPlayer.VisualId` nutzt `BodyVisualKey`; `visualArmor`/`visualHelmet` tragen denselben Schlüssel wie lokal | `DiabloNetworkPlayer.Items.cs` |
| `IsKnown`/`Create` kannten nur Uniques | lösen jetzt auch Basis-Keys mit `:rare`-Suffix auf | `HeroGearModels.cs` |
| keine Shot-Abdeckung für die getragene Matrix | `-hero-gear-shots`: 3 Gender nackt (vorn/hinten/Seite/Spielkamera/Paperdoll), 3 Basis-Stufen × 2 Raritäten, 13 Unique-Sets (Rüstung/Helm zippt mit Handschuh-/Stiefel-/Gürtel-Uniques), schwerstes Set je Build | `DiabloShotCheck.HeroGear.cs` |

## Befundliste (Kriterium 3)

Methode: numerischer Pixelvergleich jeder getragenen Aufnahme gegen die Nackt-Referenz
derselben Gender/Ansicht (228 Vergleiche: Front/Back/Side 3,3–3,9 % veränderte Pixel,
Spielkamera ~1 % — Held klein im Bild; keine Aufnahme ohne sichtbares Getragenes);
3D-Sitzmessung `[GearFit]` aus dem PlayMode-Lauf (Offsets und Bounds je Teil am Knochen,
alle innerhalb 0,45 × Körperhöhe); Sichtung aller 69 Zeilen-Kontaktstreifen plus
Vollbild-Nachprüfung aller Verdachtsfälle mit einem lokalen Vision-Modell
(LFM3-VL-2B). Vollbilder der Verdachtsfälle widerlegten die einzigen
Streifen-Meldungen („ohne Ausrüstung", „Helm clippt"): Helm sitzt auf dem Kopf,
Rüstungsplatten umschließen den Torso (Tiefe 0,88–0,93 m), Nichts schwebt.

| Gruppe | Bilder | Befund |
|---|---|---|
| nackt (je Gender: 4 Ansichten + Paperdoll) | 15 | unauffällig — Kopf ohne Helm, Rumpf zeigt die eigene leichte Kleidung des Modells, kein Schweben |
| Basis-Stufen cloth/leather/iron × magic/rare (je Gender 4 Ansichten, Eisen-Rare zusätzlich Paperdoll) | 114 | sichtbar und sitzend; Akzent färbt nach Rarität (Magic blau, Rare gold); keine Durchdringung erkennbar |
| 13 Unique-Sets (Rüstungs-/Helm-Uniques zippt mit Handschuh-/Stiefel-/Gürtel-Uniques), je Gender 4 Ansichten | 156 | eigene Blender-Meshes sitzen wie zuvor (Ziel B4 unverändert); kein Schweben, kein Clipping |
| schwerstes Set (Iron-Rare) je Gender × Build (slim/athletic/sturdy) | 9 | passt auf alle Körperbauten |
| Paperdoll nackt und Eisen-Rare, je Gender | 6 | getragene Teile sichtbar, Slots gefüllt, Abbauen räumt auf (PlayMode-Test) |

Plan-Task 4 (Sitzkorrekturen) entfiel: kein belegbarer Sitzfehler. Die Helm-Montage
bleibt bei dem bestehenden Versatz `(0, .47, 0)` und der Weitung `(1.85, 1, 1.85)`;
die Basis-Looks sind für genau diesen Rahmen gebaut (Kommentar in `HeroGearModels.Bases.cs`).

## Kontaktbögen und Shots

- `sheets/`: `sheet_bare`, `sheet_tiers`, `sheet_uniques`, `sheet_builds` — je Zeile
  Front/Back/Side/Spielkamera (bei Paperdoll-Zeilen plus Paperdoll) aller 255 Aufnahmen.
- `shots/`: Auswahl an Vollbildern (1280×720): nackt je Gender, jede Basis-Stufe,
  Eisen-Rare vorn/Seite/Paperdoll, Uniques je Boss-Familie, Builds.

## Nachweise

- EditMode `HeroGearVisualKeyTests` (5 Tests: jede Basis × Rarität hat ein bekanntes
  Modell, Rarität ändert nur den Key-Suffix, Uniques behalten ihr Modell, Leer-/Fremd-Slots
  ohne Key, Netz-Mirror-Schlüssel gleich lokal).
- PlayMode `HeroEquipmentAppearanceTests.EveryBodyBaseIsVisibleAtItsBoneAndClearsOnUnequip`:
  alle Basen × Raritäten und alle Rüstungs-/Helm-Uniques — Renderer vorhanden und aktiv,
  Bounds am Knochen, Ablegen entfernt das Modell.
- Volläufe: EditMode 945/945, PlayMode 569/569, beide ungefiltert bei `bd498fa`
  (`docs/test-runs.jsonl`); `unity-verify.py <worktree> --tests all` pass. Der erste Volllauf
  deckte auf, dass die neuen Objektnamen in `loc-allowlist.txt` gehören (dort jetzt gelistet,
  zusammen mit den bislang ungedeckten Patch-Diagnosezeilen aus `e33e278`).
