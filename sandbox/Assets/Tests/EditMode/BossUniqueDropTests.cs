using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using B = BossUniqueCatalog;

/// <summary>
/// sloplike-boss-uniques criterion 2: first kill guaranteed, later kills at
/// 35 % per hero (Magic Find scales, capped), every drop from the boss's
/// own pool at boss item level, sector floors map to their boss pools.
/// </summary>
public class BossUniqueDropTests
{
    readonly List<GameObject> spawned = new List<GameObject>();

    [SetUp]
    public void SetUp()
    {
        RunProfile.Reset();
        BossUniqueDrops.ResetRun();
    }

    [TearDown]
    public void TearDown()
    {
        foreach (var go in spawned) if (go != null) Object.DestroyImmediate(go);
        spawned.Clear();
        BossUniqueDrops.ResetRun();
        RunProfile.Reset();
    }

    GameObject Hero(string name, float magicFind = 0f)
    {
        var go = new GameObject(name);
        var eq = go.AddComponent<Equipment>();
        go.AddComponent<PlayerHealth>().Refresh();
        if (magicFind > 0f)
            eq.Equip(new ItemInstance
            {
                slot = ItemSlot.Helmet, rarity = ItemRarity.Rare, baseType = "Hood", itemLevel = 1, affixTier = 1,
                affixes = new List<Affix> { new Affix(AffixLibrary.MagicFind, magicFind) },
                instanceId = System.Guid.NewGuid().ToString("N"),
            });
        spawned.Add(go);
        return go;
    }

    [Test]
    public void Chance_FirstKillIsCertain_RepeatIs35Percent_MagicFindScalesAndCaps()
    {
        Assert.AreEqual(1f, BossUniqueDrops.Chance(true, 0f));
        Assert.AreEqual(0.35f, BossUniqueDrops.Chance(false, 0f), 1e-5f);
        Assert.AreEqual(0.35f * 1.5f, BossUniqueDrops.Chance(false, 50f), 1e-5f);
        Assert.AreEqual(BossUniqueDrops.MaxChance, BossUniqueDrops.Chance(false, 500f), 1e-5f);
    }

    [Test]
    public void RepeatKills_Over10000SeededRolls_LandAt35PercentWithin2()
    {
        var rng = new System.Random(20261215);
        int drops = 0;
        for (int i = 0; i < 10000; i++)
            drops += BossUniqueDrops.RollKill(B.Boss.Musk, false, new[] { 0f }, 12, rng).Count;
        Assert.AreEqual(0.35, drops / 10000.0, 0.02, $"{drops} drops");
    }

    [Test]
    public void FirstKill_EveryHeroGetsAPieceFromTheBossPool()
    {
        foreach (var boss in B.Bosses)
        {
            var items = BossUniqueDrops.RollKill(boss, true, new[] { 0f, 0f, 0f }, 14, new System.Random(1));
            Assert.AreEqual(3, items.Count, boss + ": one guaranteed roll per hero.");
            foreach (var item in items)
            {
                CollectionAssert.Contains(B.Pool(boss).ToList(), item.uniqueId);
                Assert.AreEqual(14, item.itemLevel);
                Assert.AreEqual(ItemRarity.Unique, item.rarity);
                Assert.IsFalse(string.IsNullOrEmpty(item.instanceId));
            }
        }
    }

    [Test]
    public void EveryPoolPiece_CanDrop()
    {
        var rng = new System.Random(7);
        foreach (var boss in B.Bosses)
        {
            var seen = new HashSet<string>();
            for (int i = 0; i < 200; i++) seen.Add(BossUniqueDrops.Pick(boss, rng));
            CollectionAssert.AreEquivalent(B.Pool(boss).ToList(), seen.ToList(), boss.ToString());
        }
    }

    [Test]
    public void BossKill_FirstKillBooksTheFlag_PerHeroRolls_SecondKillRollsAtRepeatChance()
    {
        Hero("BossDropHeroA");
        Hero("BossDropHeroB", 100f);
        var mfs = BossUniqueDrops.HeroMagicFinds();
        Assert.AreEqual(2, mfs.Count);
        CollectionAssert.Contains(mfs, 100f);

        Assert.IsFalse(RunProfile.Story.Flags.Contains(BossUniqueDrops.Flag(B.Boss.Altman)));
        var first = BossUniqueDrops.OnBossKilled(B.Boss.Altman, new Vector3(0f, 0f, 0f), new System.Random(3));
        Assert.AreEqual(2, first.Count, "First kill: a piece per hero.");
        Assert.AreEqual(2, BossUniqueDrops.FirstKillDrops);
        Assert.IsTrue(RunProfile.Story.Flags.Contains(BossUniqueDrops.Flag(B.Boss.Altman)), "The first kill is booked in the story.");
        StringAssert.Contains(LootDrop.PrettyName(first[0].uniqueId), SessionComplete.BestDrop);

        int later = 0;
        var rng = new System.Random(11);
        for (int i = 0; i < 400; i++) later += BossUniqueDrops.OnBossKilled(B.Boss.Altman, Vector3.zero, rng).Count;
        // Hero A rolls 35 %, hero B (100 % MF) 70 %: 1.05 drops per kill on average.
        Assert.AreEqual(1.05, later / 400.0, 0.12);
        Assert.AreEqual(2, BossUniqueDrops.FirstKillDrops, "Only the first kill was guaranteed.");
    }

    [Test]
    public void FirstKillGuarantee_IsPerBoss()
    {
        Hero("PerBossHero");
        BossUniqueDrops.OnBossKilled(B.Boss.Musk, Vector3.zero, new System.Random(1));
        var jensen = BossUniqueDrops.OnBossKilled(B.Boss.Jensen, Vector3.zero, new System.Random(1));
        Assert.AreEqual(1, jensen.Count, "Musk's kill does not use up Jensen's guarantee.");
        CollectionAssert.Contains(B.Pool(B.Boss.Jensen).ToList(), jensen[0].uniqueId);
    }

    [Test]
    public void SectorFloors_MapToTheirBossPools()
    {
        var rng = new System.Random(5);
        var kiln = new HashSet<B.Boss>();
        var barrens = new HashSet<B.Boss>();
        var crucible = new HashSet<B.Boss>();
        for (int i = 0; i < 100; i++)
        {
            kiln.Add(BossUniqueDrops.SectorBoss(0, rng));
            barrens.Add(BossUniqueDrops.SectorBoss(1, rng));
            crucible.Add(BossUniqueDrops.SectorBoss(2, rng));
        }
        CollectionAssert.AreEquivalent(new[] { B.Boss.Musk, B.Boss.GhostPilot }, kiln);
        CollectionAssert.AreEquivalent(new[] { B.Boss.Altman, B.Boss.Maude }, barrens);
        CollectionAssert.AreEquivalent(new[] { B.Boss.Jensen }, crucible);

        int pieces = 0;
        for (int i = 0; i < 4000; i++)
        {
            var piece = BossUniqueDrops.RollSectorPiece(2, 20, 0f, rng);
            if (piece == null) continue;
            pieces++;
            CollectionAssert.Contains(B.Pool(B.Boss.Jensen).ToList(), piece.uniqueId);
            Assert.AreEqual(20, piece.itemLevel);
        }
        Assert.AreEqual(0.35, pieces / 4000.0, 0.03);
    }
}
