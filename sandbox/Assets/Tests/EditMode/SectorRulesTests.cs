using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

/// <summary>
/// sloplike-sector-runs: unlock, tier range, scaling (D4), waves (D5),
/// deterministic chest rolls and the v19 save fields.
/// </summary>
public sealed class SectorRulesTests
{
    [SetUp]
    public void SetUp() => RunProfile.Reset();

    [TearDown]
    public void TearDown() => RunProfile.Reset();

    [Test]
    public void Unlock_NeedsJensenKillOrStickyFlag()
    {
        Assert.IsFalse(SectorRules.Unlocked(false, StoryStatus.Locked));
        Assert.IsFalse(SectorRules.Unlocked(false, StoryStatus.Active));
        Assert.IsTrue(SectorRules.Unlocked(false, StoryStatus.Ready), "kill objective done");
        Assert.IsTrue(SectorRules.Unlocked(false, StoryStatus.Done));
        Assert.IsTrue(SectorRules.Unlocked(true, StoryStatus.Locked), "a new campaign keeps the terminal open");
    }

    [Test]
    public void Tiers_RangeFromOneToBestPlusOne()
    {
        Assert.AreEqual(1, SectorRules.HighestSelectable(0));
        Assert.AreEqual(5, SectorRules.HighestSelectable(4));
        Assert.AreEqual(SectorRules.MaxTier, SectorRules.HighestSelectable(999));
        Assert.IsTrue(SectorRules.CanStart(1, 0));
        Assert.IsFalse(SectorRules.CanStart(2, 0));
        Assert.IsFalse(SectorRules.CanStart(0, 3));
        Assert.IsTrue(SectorRules.CanStart(4, 3));
    }

    [Test]
    public void Scaling_FollowsD4()
    {
        Assert.AreEqual(1f, SectorRules.HpScale(1), 1e-5f);
        Assert.AreEqual(2f, SectorRules.HpScale(5), 1e-5f);
        Assert.AreEqual(1.6f, SectorRules.DamageScale(5), 1e-5f);
        Assert.AreEqual(SectorRules.BaseHP, SectorRules.EnemyHP(1));
        Assert.AreEqual(SectorRules.BaseHP * 2, SectorRules.EnemyHP(5));
        Assert.Greater(SectorRules.EnemyDamage(10), SectorRules.EnemyDamage(1));
    }

    [Test]
    public void Waves_HaveSixEightTenEnemiesAndAtLeastThreeRoles()
    {
        CollectionAssert.AreEqual(new[] { 6, 8, 10 }, SectorRules.WaveSizes);
        for (int w = 0; w < SectorRules.WaveSizes.Length; w++)
        {
            var kinds = SectorRules.WaveKinds(w);
            Assert.AreEqual(SectorRules.WaveSizes[w], kinds.Count);
            Assert.GreaterOrEqual(kinds.Distinct().Count(), 3, $"wave {w}");
        }
    }

    [Test]
    public void Arena_StartsAtTheProfileSeedAndAdvancesPerStart()
    {
        for (int profile = -4; profile <= 4; profile++)
        {
            var seen = new HashSet<int>();
            for (int start = 0; start < SectorRules.Arenas.Length; start++)
                seen.Add(SectorRules.ArenaIndex(profile, start));
            Assert.AreEqual(SectorRules.Arenas.Length, seen.Count, $"profile {profile}");
        }
        Assert.AreEqual(SectorRules.ArenaIndex(7, 0), SectorRules.ArenaIndex(7, SectorRules.Arenas.Length));
        Assert.That(SectorRules.ArenaIndex(int.MinValue, 1), Is.InRange(0, SectorRules.Arenas.Length - 1));
    }

    [Test]
    public void Chest_CountLevelRarityAndDeterminism()
    {
        Assert.AreEqual(2, SectorRules.ChestItems(1));
        Assert.AreEqual(3, SectorRules.ChestItems(3));
        Assert.AreEqual(ItemLevelRules.BarrensLevel + 3, SectorRules.ChestItemLevel(1));
        Assert.AreEqual(0.14f, SectorRules.UniqueChance(1), 1e-5f);
        Assert.AreEqual(0.5f, SectorRules.UniqueChance(20), 1e-5f);

        var a = SectorRules.RollChest(6, 4242);
        var b = SectorRules.RollChest(6, 4242);
        Assert.AreEqual(SectorRules.ChestItems(6), a.Count);
        for (int i = 0; i < a.Count; i++)
        {
            Assert.AreNotEqual(ItemRarity.Magic, a[i].rarity, "at least rare");
            Assert.AreEqual(b[i].rarity, a[i].rarity);
            Assert.AreEqual(b[i].slot, a[i].slot);
            Assert.AreEqual(b[i].baseType, a[i].baseType);
        }
    }

    [Test]
    public void Chest_HighTiersRollUniquesMoreOften()
    {
        int low = 0, high = 0;
        for (int s = 0; s < 200; s++)
        {
            low += SectorRules.RollChest(1, s).Count(i => i.rarity == ItemRarity.Unique);
            high += SectorRules.RollChest(10, s).Count(i => i.rarity == ItemRarity.Unique) * 2 / 5; // same item count as tier 1
        }
        Assert.Greater(high, low);
    }

    [Test]
    public void Save_V18MigratesToNoSectorProgress_V19RoundTripKeepsIt()
    {
        var v18 = new SaveGame { v = 18 };
        string json = JsonUtility.ToJson(v18);
        Assert.AreEqual(SaveMigrations.Outcome.Migrated, SaveMigrations.Migrate(json, out var migrated, out int from));
        Assert.AreEqual(18, from);
        Assert.AreEqual(19, migrated.v);
        Assert.IsFalse(migrated.sectorUnlocked);
        Assert.AreEqual(0, migrated.sectorBest);

        var hero = new GameObject("SectorSaveHero");
        try
        {
            RunProfile.SectorUnlocked = true;
            RunProfile.SectorBest = 7;
            var save = SaveService.CaptureState(hero);
            Assert.IsTrue(save.sectorUnlocked);
            Assert.AreEqual(7, save.sectorBest);
            var back = JsonUtility.FromJson<SaveGame>(JsonUtility.ToJson(save));
            RunProfile.Reset();
            Assert.AreEqual(0, RunProfile.SectorBest);
            SaveService.ApplyState(hero, back);
            Assert.IsTrue(RunProfile.SectorUnlocked);
            Assert.AreEqual(7, RunProfile.SectorBest);
        }
        finally
        {
            Object.DestroyImmediate(hero);
        }
    }

    [Test]
    public void NewCampaign_KeepsSectorProgress()
    {
        RunProfile.SectorUnlocked = true;
        RunProfile.SectorBest = 3;
        RunProfile.StartCampaign(RunProfile.Normal);
        Assert.IsTrue(RunProfile.SectorUnlocked);
        Assert.AreEqual(3, RunProfile.SectorBest);
    }
}
