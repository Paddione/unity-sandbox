using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Sector runs (sloplike-sector-runs): pure rules for the repeatable endgame
/// after the Jensen kill. Unlock, tier range, scaling, waves, arena choice and
/// the reward-chest rolls live here so EditMode tests pin them without a scene.
/// </summary>
public static class SectorRules
{
    /// <summary>Quest whose kill objective (Jensen) opens the sector terminal.</summary>
    public const string UnlockQuest = "h21";
    /// <summary>Run time limit in seconds (D3).</summary>
    public const float TimeLimit = 240f;
    /// <summary>Highest selectable tier, a safety cap for the scaling formulas.</summary>
    public const int MaxTier = 30;
    public const int BaseHP = 26;
    public const int BaseDamage = 4;
    public const float EliteHpMul = 2.2f;
    public const float WardenHpMul = 4f;
    public static readonly int[] WaveSizes = { 6, 8, 10 };
    /// <summary>Zone enemies within this radius of the arena centre leave when a run starts.</summary>
    public const float SealRadius = 20f;

    /// <summary>Behaviour roles cycled through a wave; four kinds so every wave holds at least three.</summary>
    public enum Kind { Melee, Leap, Support, Summoner }

    /// <summary>Arenas: the open boss floors of the cleared combat zones (D3).</summary>
    public static readonly Vector3[] Arenas =
    {
        KilnLayout.ActBossPos,
        BarrensLayout.GlasswrightPos,
        ActFourZone.JensenPos,
    };

    /// <summary>Terminal open: the sticky profile flag or the Jensen kill in the current story.</summary>
    public static bool Unlocked(bool profileFlag, int unlockQuestStatus) =>
        profileFlag || unlockQuestStatus >= StoryStatus.Ready;

    /// <summary>Selectable tiers: 1 up to the best cleared tier + 1 (capped).</summary>
    public static int HighestSelectable(int best) => Mathf.Clamp(best + 1, 1, MaxTier);

    public static bool CanStart(int tier, int best) => tier >= 1 && tier <= HighestSelectable(best);

    public static float HpScale(int tier) => 1f + 0.25f * (Mathf.Max(1, tier) - 1);
    public static float DamageScale(int tier) => 1f + 0.15f * (Mathf.Max(1, tier) - 1);

    public static int EnemyHP(int tier, float mul = 1f) => Mathf.Max(1, Mathf.RoundToInt(BaseHP * mul * HpScale(tier)));
    public static int EnemyDamage(int tier, int bonus = 0) => Mathf.Max(1, Mathf.RoundToInt((BaseDamage + bonus) * DamageScale(tier)));

    /// <summary>Arena index (sloplike-run-review-polish K1): the profile seed picks the first floor,
    /// every further run start moves on by one. Independent of the tier, so a direct ascent and a
    /// repeated tier both visit all three floors; the loot seed stays separate.</summary>
    public static int ArenaIndex(int profileSeed, int startIndex)
    {
        long n = Arenas.Length;
        return (int)((((long)profileSeed + startIndex) % n + n) % n);
    }

    /// <summary>Hero arrives 7 m north of the arena centre.</summary>
    public static Vector3 ArrivalFor(int arena) => Arenas[arena] + new Vector3(0f, 1f, 7f);

    /// <summary>Kinds of one wave, cycled so each wave holds all four (sizes are at least 6).</summary>
    public static List<Kind> WaveKinds(int wave)
    {
        int n = WaveSizes[Mathf.Clamp(wave, 0, WaveSizes.Length - 1)];
        var list = new List<Kind>(n);
        for (int i = 0; i < n; i++) list.Add((Kind)((i + wave) % 4));
        return list;
    }

    /// <summary>Spawn spot i of n on a ring of 8 m around the arena centre.</summary>
    public static Vector3 SpawnSpot(Vector3 centre, int i, int n)
    {
        float a = (i + 0.5f) / Mathf.Max(1, n) * Mathf.PI * 2f;
        return centre + new Vector3(Mathf.Cos(a) * 8f, 0.05f, Mathf.Sin(a) * 8f);
    }

    /// <summary>Number of items in the reward chest (D4).</summary>
    public static int ChestItems(int tier) => 2 + Mathf.Max(1, tier) / 3;

    /// <summary>Item level of the chest items (D4).</summary>
    public static int ChestItemLevel(int tier) => ItemLevelRules.BarrensLevel + 2 + Mathf.Max(1, tier);

    /// <summary>Unique chance per chest item, 10 % + 4 % per tier, capped at 50 %.</summary>
    public static float UniqueChance(int tier) => Mathf.Min(0.5f, 0.10f + 0.04f * Mathf.Max(1, tier));

    /// <summary>Deterministic chest rolls: at least Rare, Unique by <see cref="UniqueChance"/>.</summary>
    public static List<ItemInstance> RollChest(int tier, int seed)
    {
        var rng = new System.Random(seed ^ (tier * 7919) ^ 0x5ec7);
        int level = ChestItemLevel(tier);
        var items = new List<ItemInstance>();
        for (int i = 0; i < ChestItems(tier); i++)
        {
            var roll = new LootRoll
            {
                drops = true,
                rarity = rng.NextDouble() < UniqueChance(tier) ? ItemRarity.Unique : ItemRarity.Rare,
                slot = LootTable.PickSlot(rng),
                affixTier = DifficultyProfile.Current.affixTier,
            };
            var item = LootDrop.BuildItem(roll, rng, level);
            if (item != null) items.Add(item);
        }
        return items;
    }
}
