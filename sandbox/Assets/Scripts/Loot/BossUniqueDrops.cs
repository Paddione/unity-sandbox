using System.Collections.Generic;
using UnityEngine;
using Boss = BossUniqueCatalog.Boss;

/// <summary>
/// sloplike-boss-uniques drop rule (D2/D6): the first kill of a boss in a run
/// drops a piece of its pool for every living hero, later kills roll
/// <see cref="RepeatChance"/> per hero, scaled by that hero's Magic Find.
/// The first-kill mark is a story flag (<c>bossunique.&lt;boss&gt;</c>, saved with
/// the story, no new save field). Sector caches roll the pool of their floor.
/// Authority only: solo, host or dedicated server spawn the drops.
/// </summary>
public static class BossUniqueDrops
{
    public const float RepeatChance = 0.35f;
    public const float MaxChance = 0.75f;

    /// <summary>Run counters (autoplay log, tests).</summary>
    public static int Drops, FirstKillDrops, SectorDrops;
    public static string LastDropId = "";
    /// <summary>"boss:id:first" per drop in this process (autoplay evidence); kept across run resets.</summary>
    public static readonly List<string> DropLog = new List<string>();

    public static string Flag(Boss boss) => "bossunique." + BossUniqueCatalog.Key(boss);

    /// <summary>Drop chance of one hero's roll.</summary>
    public static float Chance(bool firstKill, float magicFindPct) =>
        firstKill ? 1f : Mathf.Min(MaxChance, RepeatChance * (1f + Mathf.Max(0f, magicFindPct) / 100f));

    public static string Pick(Boss boss, System.Random rng)
    {
        var pool = BossUniqueCatalog.Pool(boss);
        return pool[rng.Next(pool.Count)];
    }

    public static ItemInstance Create(string uniqueId, int itemLevel) =>
        ItemDatabase.RollUnique(ItemDatabase.CreateUnique(uniqueId), itemLevel, DifficultyProfile.Current.affixTier);

    /// <summary>One roll per hero (their Magic Find each); the drops of one boss kill.</summary>
    public static List<ItemInstance> RollKill(Boss boss, bool firstKill, IList<float> heroMagicFinds, int itemLevel, System.Random rng)
    {
        var items = new List<ItemInstance>();
        foreach (float mf in heroMagicFinds)
            if (rng.NextDouble() < Chance(firstKill, mf))
                items.Add(Create(Pick(boss, rng), itemLevel));
        return items;
    }

    /// <summary>Magic Find of every living hero (companions excluded); one zero entry when none is found.</summary>
    public static List<float> HeroMagicFinds()
    {
        var list = new List<float>();
        foreach (var hp in Object.FindObjectsByType<PlayerHealth>(FindObjectsSortMode.InstanceID))
        {
            if (hp == null || hp.CurrentHP <= 0f || hp.GetComponent<PartyCompanion>() != null) continue;
            var eq = hp.GetComponent<Equipment>();
            list.Add(eq != null ? eq.MagicFindPct() : 0f);
        }
        if (list.Count == 0) list.Add(Equipment.LocalMagicFind());
        return list;
    }

    /// <summary>Boss death hook: roll, spawn in a ring around the corpse, book the first kill.</summary>
    public static List<ItemInstance> OnBossKilled(Boss boss, Vector3 at, System.Random rng = null)
    {
        var dropped = new List<ItemInstance>();
        if (!BossUniqueEffects.CombatAuthority()) return dropped;
        rng ??= new System.Random();
        var story = RunProfile.Story;
        bool first = story == null || !story.Flags.Contains(Flag(boss));
        int level = ItemLevelRules.ForDrop(at, LootTier.Boss);
        dropped = RollKill(boss, first, HeroMagicFinds(), level, rng);
        if (story != null) story.Flags.Add(Flag(boss));
        bool networked = Diablo.NetcodeListening();
        for (int i = 0; i < dropped.Count; i++)
        {
            float a = Mathf.PI * 2f * i / Mathf.Max(1, dropped.Count) + 0.6f;
            var pos = at + new Vector3(Mathf.Cos(a) * 1.8f, 0.8f, Mathf.Sin(a) * 1.8f);
            if (Application.isPlaying) LootDrop.SpawnItem(pos, dropped[i], networked);
            Drops++;
            if (first) FirstKillDrops++;
            LastDropId = dropped[i].uniqueId;
            DropLog.Add($"{BossUniqueCatalog.Key(boss)}:{dropped[i].uniqueId}:{(first ? 1 : 0)}");
            Debug.Log($"[BossUnique] dropped {dropped[i].uniqueId} boss={BossUniqueCatalog.Key(boss)} ilvl={level} first={first}");
        }
        if (dropped.Count > 0) SessionComplete.BestDrop = LootDrop.PrettyName(dropped[0].uniqueId);
        else Debug.Log($"[BossUnique] no drop boss={BossUniqueCatalog.Key(boss)} first={first}");
        return dropped;
    }

    /// <summary>Pool of a sector floor: Kiln Musk or Geister-Pilot, Barrens Altman or Maude, Crucible Jensen.</summary>
    public static Boss SectorBoss(int arena, System.Random rng)
    {
        bool alt = rng.NextDouble() < 0.5;
        switch (arena)
        {
            case 0: return alt ? Boss.GhostPilot : Boss.Musk;
            case 1: return alt ? Boss.Maude : Boss.Altman;
            default: return Boss.Jensen;
        }
    }

    /// <summary>One sector-cache roll at the repeat chance; null when nothing drops.</summary>
    public static ItemInstance RollSectorPiece(int arena, int itemLevel, float magicFindPct, System.Random rng)
    {
        var boss = SectorBoss(arena, rng);
        if (rng.NextDouble() >= Chance(false, magicFindPct)) return null;
        SectorDrops++;
        var item = Create(Pick(boss, rng), itemLevel);
        Debug.Log($"[BossUnique] sector piece {item.uniqueId} boss={BossUniqueCatalog.Key(boss)} ilvl={itemLevel}");
        return item;
    }

    public static void ResetRun()
    {
        Drops = FirstKillDrops = SectorDrops = 0;
        LastDropId = "";
    }
}
