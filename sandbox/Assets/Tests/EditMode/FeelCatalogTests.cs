using System;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

/// <summary>
/// sloplike-feel-polish D2: every player-facing event answers on at least three of the channels
/// {VFX, sound, motion, UI, camera}, and its source fires it through <c>Feel.Fire</c>
/// (the guard works like <c>TelegraphCatalogTests</c>). Runtime proof per channel: FeelPlayTests.
/// </summary>
public class FeelCatalogTests
{
    [Test]
    public void EveryEvent_HasExactlyOneEntry()
    {
        var events = (FeelEvent[])Enum.GetValues(typeof(FeelEvent));
        Assert.AreEqual(12, events.Length, "Pickup, gold, rare drop, hit, enemy death, own damage, level up, quest, zone, waypoint, death, respawn");
        foreach (var e in events)
            Assert.AreEqual(1, FeelCatalog.All.Count(x => x.evt == e), e.ToString());
    }

    [Test]
    public void EveryEntry_AnswersOnAtLeastThreeChannels()
    {
        foreach (var entry in FeelCatalog.All)
        {
            int n = FeelCatalog.Channels.Count(c => (entry.channels & c) != 0);
            Assert.GreaterOrEqual(n, 3, $"{entry.evt}: {entry.channels}");
            Assert.IsNotEmpty(entry.recipe, entry.evt.ToString());
        }
    }

    [Test]
    public void EveryEntry_IsFiredFromItsSource()
    {
        foreach (var entry in FeelCatalog.All)
        {
            var path = Path.Combine(Application.dataPath, "Scripts", entry.file);
            Assert.IsTrue(File.Exists(path), entry.file);
            StringAssert.Contains($"Feel.Fire(FeelEvent.{entry.evt}", File.ReadAllText(path),
                $"{entry.file} must fire {entry.evt} through Feel");
        }
    }
}

/// <summary>sloplike-feel-polish D3/D4: bars glide 0.3 s OutCubic, damage leaves a chip trail.</summary>
public class BarGlideTests
{
    [Test]
    public void Damage_GlidesAndLeavesAChip()
    {
        var g = new BarGlide();
        g.Snap(1f);
        g.Tick(0.5f, 0.1f);
        float expected = 1f - 0.5f * (1f - Mathf.Pow(1f - 0.1f / BarGlide.GlideSeconds, 3f));
        Assert.AreEqual(expected, g.Shown, 1e-3f, "OutCubic glide");
        Assert.Greater(g.Shown, 0.5f);
        Assert.Less(g.Shown, 1f);
        Assert.AreEqual(1f, g.Chip, 1e-5f, "the chip holds the old value");
        g.Tick(0.5f, 0.25f);
        Assert.AreEqual(0.5f, g.Shown, 1e-5f, "glide done after 0.3 s");
        Assert.AreEqual(1f, g.Chip, 1e-5f, "chip still holding before 0.35 s");
        for (int i = 0; i < 20; i++) g.Tick(0.5f, 0.05f);
        Assert.AreEqual(0.5f, g.Chip, 1e-5f, "chip drained onto the bar");
    }

    [Test]
    public void Heal_GlidesUpWithoutAChip()
    {
        var g = new BarGlide();
        g.Snap(0.4f);
        g.Tick(0.9f, 0.1f);
        Assert.Greater(g.Shown, 0.4f);
        Assert.Less(g.Shown, 0.9f);
        Assert.AreEqual(g.Shown, g.Chip, 1e-5f);
    }

    [Test]
    public void Retarget_MidGlide_StartsFromTheShownValue()
    {
        var g = new BarGlide();
        g.Snap(1f);
        g.Tick(0.2f, 0.1f);
        float mid = g.Shown;
        g.Tick(0.6f, 0f);
        Assert.AreEqual(mid, g.Shown, 1e-5f, "no jump on a new target");
        g.Tick(0.6f, 0.3f);
        Assert.AreEqual(0.6f, g.Shown, 1e-5f);
    }
}

/// <summary>
/// sloplike-feel-polish (team autoplay): co-op clients only level up when the kill XP the server
/// shares passes the RPC cap; every tier in every zone must fit under it.
/// </summary>
public class CoopKillXpTests
{
    [Test]
    public void EveryKillXp_FitsTheShareCap()
    {
        foreach (LootTier tier in System.Enum.GetValues(typeof(LootTier)))
            for (int zone = 0; zone <= ActProgress.LastZone; zone++)
            {
                int xp = Mathf.RoundToInt(DiabloProgression.XpFor(tier) * BalanceTable.ZoneXpMul(zone));
                Assert.LessOrEqual(xp, DiabloProgression.MaxKillXp, $"{tier} in zone {zone}");
            }
    }
}
