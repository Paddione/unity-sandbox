---
goal: sloplike-boss-uniques
health_goals: none
branch: feature/sloplike-boss-uniques
status: completed
---

# Plan: sloplike-boss-uniques

25 boss uniques, five per signature boss. Each one echoes its boss's
signature mechanic (SLOPLIKE.md "Boss-Signaturkämpfe"). Effects follow the
`GearUniqueEffects` pattern: every check reads the live `Equipment.Wears`,
authority split as there, and owner-side results go through `ApplyToOwner`.
No save migration: the first-kill guarantee uses story flags `bossunique.<boss>`
(saved with the story, precedent `bossspawn.<act>`). Uniques register in
`ItemDatabase.UniqueFactories`, so `IsKnownUniqueId` (co-op sanitizer) accepts them.

## Item design (D1, D4, D5, D7)

Affixes use the existing keys and are rolled to the bracket top by `RollUnique`.
Effect values live in `BalanceTable` (section `// sloplike-boss-uniques`).

### Geister-Pilot (`abbot`): bot grind, account switch
| Id | DE / EN | Slot (base) | Affixes | Effect |
|---|---|---|---|---|
| `afk-farmer` | AFK-Farmbogen / AFK Farmer | Weapon (ShortBow) | Damage, Crit | Bot cadence: every 3rd landed hit is a guaranteed crit. |
| `boosted-account` | Geboosteter Account / Boosted Account | Armor (LeatherVest) | MaxHP, Armor | Second account: a lethal hit leaves you at 1 HP instead, at most once every 90 s. |
| `pilot-visor` | Pilotenmaske / Pilot's Visor | Helmet (Hood) | Crit, MaxHP | AFK window: after 3 s without hitting anything, your next hit deals ×1.5. |
| `macro-gloves` | Makro-Handschuhe / Macro Gloves | Gloves (SilkWraps) | CooldownReduction, Crit | Grind macro: every kill cuts all skill cooldowns by 0.5 s. |
| `alt-tab-treads` | Alt-Tab-Treter / Alt-Tab Treads | Boots (WrappedSandals) | MoveSpeed, MaxHP | Decoy: 15 % chance that a directed hit lands on your decoy and deals no damage. |

### Musk (`musk`): tweet salvo with Mars ping, FSD drift
| Id | DE / EN | Slot (base) | Affixes | Effect |
|---|---|---|---|---|
| `mars-ping` | Mars-Ping / Mars Ping | Weapon (HeavyAxe) | Damage, FireDamage | Delay: 1.3 s after a hit, the target takes an echo of 50 % of that hit (echoes never echo). |
| `cybertruck-plating` | Cybertruck-Panzerung / Cybertruck Plating | Armor (Breastplate) | Armor, MaxHP | "Bulletproof" glass: while you move, hits from more than 3 m away deal 50 % less. |
| `timeline-crown` | Timeline-Krone / Timeline Crown | Helmet (Circlet) | CooldownReduction, FireDamage | Tweet salvo: every 8 s a tweet strikes the nearest enemy within 10 m for 4 damage. |
| `fsd-beta-boots` | FSD-Beta-Stiefel / FSD Beta Boots | Boots (LeatherBoots) | MoveSpeed, Armor | Autopilot: +35 % move speed while no enemy is within 6 m. Disengages near enemies. |
| `hyperloop-belt` | Hyperloop-Gurt / Hyperloop Belt | Belt (LeatherBelt) | FlaskHealing, MoveSpeed | Drinking the Stim Flask readies Proxy Blink, Ansturm and Ghost-Roll at once. |

### RAM Altman (`altman`): GPU hoarding, memory-stick pillars
| Id | DE / EN | Slot (base) | Affixes | Effect |
|---|---|---|---|---|
| `compute-censer` | Compute-Weihrauchfass / Compute Censer | Weapon (EmberCenser) | SkillRank, Damage | GPU hoard: each kill hoards a GPU (max 5, +4 % damage each). The hoard expires 10 s after the last kill. (changed 2026-12-15, see Abweichungen) |
| `memory-leak-vest` | Speicherleck-Weste / Memory Leak Vest | Armor (LeatherVest) | MaxHP, Thorns | Leak: enemies you kill leave a RAM puddle (3 m) that slows every enemy in it for 2 s. |
| `agi-soon-helm` | AGI-bald-Helm / AGI-Soon Helm | Helmet (Helm) | SkillRank, MaxHP | Hype: every skill cast adds 1 hype. At 10, the cast's cooldown resets at once and hype resets. |
| `scarcity-sash` | Knappheits-Schärpe / Scarcity Sash | Belt (StuddedGirdle) | MaxHP, FlaskHealing | Scarcity: while the Stim Flask recharges, you take 15 % less damage. |
| `orb-scanner-grips` | Iris-Scanner-Handschuhe / Orb Scanner Grips | Gloves (LeatherGloves) | Crit, Damage | Scan: elites and bosses you hit take 10 % more damage from every hero for 5 s. |

### Maude (`maude`): "Bitte langsamer" fields, warning-shield walls
| Id | DE / EN | Slot (base) | Affixes | Effect |
|---|---|---|---|---|
| `constitution-lantern` | Verfassungs-Laterne / Constitutional Lantern | Weapon (Lantern) | SkillRank, MaxHP | Content warning: an enemy that hits you is flagged, its hits deal 30 % less for 4 s. (changed 2026-12-15) |
| `rlhf-robe` | RLHF-Robe / RLHF Robe | Armor (ClothTunic) | MaxHP, Armor | Feedback: every hit taken grants 2 % damage reduction for 8 s (stacks to 10). |
| `refusal-circlet` | Ablehnungs-Reif / Refusal Circlet | Helmet (Circlet) | MaxHP, CooldownReduction | Refusal: every 12 s the next hit on you is refused entirely. |
| `scaling-gauntlets` | Verantwortungs-Handschuhe / Responsible Scaling Gauntlets | Gloves (ChainGauntlets) | Damage, MaxHP | Cap: your hits deal at most 8 damage. The capped excess heals you. |
| `slow-down-sabatons` | Bitte-langsamer-Sabatons / Slow-Down Sabatons | Boots (IronSabatons) | Armor, MaxHP | Speed limit: enemies within 3 m of you move 30 % slower. |

### Jensen (`jensen`): keynote heat cone, "the more you buy" pulse
| Id | DE / EN | Slot (base) | Affixes | Effect |
|---|---|---|---|---|
| `keynote-blade` | Keynote-Klinge / Keynote Blade | Weapon (ShortSword) | Damage, FireDamage | Keynote: every 4th hit sends a 5 m, 60° heat cone for 4 damage. |
| `leather-jacket` | Die Lederjacke / The Leather Jacket | Armor (LeatherVest) | Armor, MaxHP | The more you buy: each hit taken charges +2 (max 30). Your next skill cast turns the charge into a shield for 4 s. (changed 2026-12-15) |
| `cuda-moat-crown` | CUDA-Graben-Krone / CUDA Moat Crown | Helmet (Helm) | MaxHP, Thorns | Moat: enemies within 2.5 m take 1 damage per second. |
| `buy-more-belt` | Mehr-kaufen-Gürtel / Buy-More Belt | Belt (RopeSash) | GoldFind, FlaskHealing | The more you save: every 50 gold you gain heals 6 HP. (changed 2026-12-15) |
| `tensor-core-gauntlets` | Tensor-Kern-Handschuhe / Tensor Core Gauntlets | Gloves (ChainGauntlets) | Damage, Crit | Rear GPUs: hits from behind the target deal +40 %. |

Each item also gets a lore line (`unique.lore.<key>`) in the boss's satire tone
and a tooltip line "Beute von <Boss>" / "Dropped by <Boss>".

## Drop rule (D2, D6)

- `BossUniqueDrops.Chance(firstKill, magicFindPct)`: first kill → 1. Otherwise
  `min(0.35 × (1 + MF/100), 0.75)`.
- `BossUniqueDrops.OnBossKilled(BossUniqueCatalog.Boss, Vector3 at)`, authority
  only (`Diablo.IsLocalAuthority() || Diablo.IsSolo()`): one roll per living hero
  (`PlayerHealth` heroes, each with their own `Equipment.MagicFindPct`). Each
  success spawns `RollUnique(CreateUnique(pick), ItemLevelRules.ForDrop(at, LootTier.Boss), affixTier)`
  via `LootDrop.SpawnItem` in a ring around `at`. The first kill sets flag `bossunique.<boss>`.
- Call sites: `BossController.OnBossDeath` (Geister-Pilot), `MuskBossController`,
  `AltmanBossController`, `MaudeBossController`, `JensenBossController.OnEnemyDeath`.
- Sector runs: `SectorCache` adds one boss-unique roll at `RepeatChance`. The pool
  comes from the arena: Kiln → Musk or Geister-Pilot (50/50), Barrens → Altman
  or Maude (50/50), Crucible → Jensen.
- `SessionComplete.BestDrop` shows the boss unique name when one dropped.

## Hooks (new, all one-liners into `BossUniqueEffects`)

| Call site | Hook |
|---|---|
| `DiabloJuice.RollCrit` | `ForceCritFor(attacker)` (afk-farmer), `ShapeOutgoing(attacker, damage)` (pilot-visor, compute-censer, scaling-gauntlets) |
| `EnemyHealth.TakeDamage` (authority, before apply) | `ShapeEnemyDamage(target, striker, amount)` (orb-scanner mark, tensor-core rear hit) and `OnEnemyDamaged(target, striker, amount)` (mars-ping echo, keynote count, constitution mark, orb mark) |
| `GearUniqueEffects.OnKill` | `BossUniqueEffects.OnKill(killer, at)` (macro-gloves, compute-censer, memory-leak-vest) |
| `PlayerHealth` incoming (both overloads, after `ShapeIncoming`) | `ShapeIncoming(health, amount, fromPos, attacker)` (boosted-account, alt-tab, cybertruck, scarcity, rlhf, refusal, constitution debuff on attacker) and `OnDamaged` (leather-jacket charge, rlhf stacks, compute-censer loss) |
| `DiabloSkills` cast start (central cooldown stamp) | `OnSkillCast(hero, skill)` (agi-soon, leather-jacket release) |
| `HealingFlask` drink | `OnFlaskDrunk` (hyperloop-belt) and `FlaskCooldownCut` (buy-more-belt via `Wallet` gain hook) |
| `BossUniqueState : MonoBehaviour` (per hero, like `GearEffectState`) | timers and auras: timeline-crown, fsd-beta-boots, slow-down-sabatons, cuda-moat-crown, mars-ping echo queue |

Move-speed effects (fsd-beta-boots) go through one combined speed factor in
`GearEffectState`, so ghostwalk haste and autopilot never overwrite each other's `walkSpeed`.

## File Structure

| File | Change |
|---|---|
| `sandbox/Assets/Scripts/Items/BossUniqueCatalog.cs` | new: `enum Boss`, 25 ids, `Pool(boss)`, `BossOf(id)`, `All` |
| `sandbox/Assets/Scripts/Items/ItemDatabase.BossUniques.cs` | new partial: 25 factories merged into `UniqueFactories` (class becomes `partial`) |
| `sandbox/Assets/Scripts/Items/BossUniqueEffects.cs` | new: effects, `BossUniqueState`, `EffectText`, `LoreText`, `SourceText` |
| `sandbox/Assets/Scripts/Loot/BossUniqueDrops.cs` | new: chance, rolls, spawn, flags |
| `sandbox/Assets/Scripts/Balance/BalanceTable.cs` | tuning section |
| `sandbox/Assets/Scripts/Items/BuildUniqueEffects.cs` | `EffectText` falls through to `BossUniqueEffects.EffectText` |
| `sandbox/Assets/Scripts/Items/ItemTooltip.cs`, `Items/ItemDetailsView.cs` | lore line + source line for boss uniques |
| `sandbox/Assets/Scripts/DiabloJuice.cs`, `EnemyHealth.cs`, `PlayerHealth.cs`, `DiabloSkills.cs`, `Items/HealingFlask.cs`, `Items/GearUniqueEffects.cs`, `Wallet`/gold gain site | hook one-liners |
| `sandbox/Assets/Scripts/Enemies/BossController.cs`, `Bosses/{Musk,Altman,Maude,Jensen}BossController.cs`, `Endgame/SectorCache.cs` | drop call |
| `sandbox/Assets/Scripts/DiabloMenuArt.cs` | boss uniques resolve `MenuArt/Unique_<Pascal>` before the base icon |
| `sandbox/Assets/Scripts/Localization/LocCatalog.BossUnique.cs` (+ registration in `LocCatalog.cs`) | names, effects, lore, source, DE + EN |
| `sandbox/Assets/Scripts/DiabloShotCheck.BossUniques.cs` | `-boss-unique-shots`: tooltip per boss + floor drop after a forced boss kill |
| `art-src/industrial-gear/equipment.py` | `Unique_*` icon compositions in boss palettes, CLI filter so only named icons re-render |
| `sandbox/Assets/AddressableAssets/MenuArt/Unique_*.png` (+ `.meta`) | 25 icons, imported as sprites (`MenuArtImporter.ImportAsSprites`) |
| `sandbox/Assets/Tests/EditMode/BossUniqueCatalogTests.cs` | criterion 1 + icon resolution (criterion 4) |
| `sandbox/Assets/Tests/EditMode/BossUniqueDropTests.cs` | criterion 2 (chance, first kill, MF, per-hero count, sector pool) |
| `sandbox/Assets/Tests/EditMode/BossUniqueEffectTests.cs`, `sandbox/Assets/Tests/PlayMode/BossUniqueEffectPlayTests.cs` | criterion 3, one case per item (with/without piece) + client relay |
| `sandbox/Assets/Tests/PlayMode/BossUniqueDropPlayTests.cs` | a boss kill spawns a pool item on the floor |
| `docs/sloplike/boss-uniques/` | icons sheet, shots, README |

## Tasks

1. RED: `BossUniqueCatalogTests` and `BossUniqueDropTests` fail (types missing). Commit as `test(red): …`.
2. Catalog + factories + loc (names, effects, lore, source). `ItemDatabase` becomes `partial`. Catalog tests green: `PLATFORMS=EditMode TEST_FILTER=BossUniqueCatalogTests bash scripts/run-unity-tests.sh`.
3. Drop rule + call sites + sector cache + `SessionComplete.BestDrop`. `BossUniqueDropTests` green; the PlayMode drop test spawns a pool item.
4. Effects: `BossUniqueEffects`, `BossUniqueState`, hooks, BalanceTable section. Per boss, one EditMode/PlayMode case per item (with/without piece). Filtered runs per boss, then all `BossUniqueEffect*` green.
5. Art: extend `equipment.py` (`Unique_*` names, CLI filter `-- Unique_`), render 25 icons with `blender -b -P art-src/industrial-gear/equipment.py -- Unique_`, then `MenuArtImporter.ImportAsSprites` (batchmode) and `AddressablesSetup.Ensure`. Icon resolution test green. Contact sheet `docs/sloplike/boss-uniques/icons-sheet.png` via a PIL montage.
6. Tooltip lore/source lines. `DiabloShotCheck.BossUniques` shots. Windows stage via WIP (`Games\sloplike-wip`), shots into `docs/sloplike/boss-uniques/`.
7. Autoplay `-seed 0` Exit 0 to `boss5` (boss drops must not break the phases). Add the boss-unique count to the log line `[BossUnique] dropped <id> boss=<boss>`.
8. Docs: `SLOPLIKE.md` section, README under `docs/sloplike/boss-uniques/`, goal progress with evidence.
9. Verify: `python3 ~/scripts/unity-verify.py <worktree> --tests all` (Exit 0, unfiltered full run logged to `docs/test-runs.jsonl`), `python3 -m pytest scripts -q`, `python3 scripts/check-meta.py`. Build metric line if R2 paths changed. Then `python3 ~/scripts/agent-workspace.py land`.

## Abweichungen bei der Umsetzung (2026-12-15)

- Koop-Autorität: Gegner-Schaden gilt nur auf dem Host, eingehender Heldenschaden nur beim Besitzer. Vier Entwürfe hätten beide Seiten gebraucht und wurden auf eine Seite gelegt: `leather-jacket` (Schild statt Schadensring), `buy-more-belt` (Heilung statt Flask-Cooldown), `constitution-lantern` (Markierung des Angreifers beim Besitzer), `compute-censer` (Verfall nach 10 s statt Verlust bei Treffer).
- Wirkungstests heißen `BossUniqueEffectPlayTests` (PlayMode, echte Frames) statt `BossUniqueEffectTests`.
- `SloplikeHeroArt.Verify` und `HeroEquipmentAppearanceTests` verlangen je Unique ein eigenes Heldenmodell. Deshalb gibt es 25 prozedurale Modelle (`HeroGearModels.BossUniques.cs`, Limb-`Accent`), abweichend von D3.
- Gold-Hook: `Foundation/Wallet` darf keinen Spielcode referenzieren, daher `Wallet.Gained` als Delegate.
