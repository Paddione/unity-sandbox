using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

/// <summary>
/// sloplike-boss-signature-fights: two signatures per boss, no shared core
/// mechanic, every signature voiced, and the zone and debuff rules.
/// </summary>
public class BossSignatureCatalogTests
{
    static readonly string[] Bosses = { "Abbot", "Musk", "Altman", "Maude", "Jensen" };

    [Test]
    public void EveryBoss_HasTwoSignatures_OnePerSlot()
    {
        foreach (var boss in Bosses)
        {
            var slots = new List<int>();
            foreach (var e in BossSignatureCatalog.All) if (e.boss == boss) slots.Add(e.slot);
            CollectionAssert.AreEquivalent(new[] { 1, 2 }, slots, boss);
        }
        Assert.AreEqual(Bosses.Length * 2, BossSignatureCatalog.All.Length);
    }

    [Test]
    public void NoTwoBosses_ShareAMechanic()
    {
        var owner = new Dictionary<string, string>();
        foreach (var e in BossSignatureCatalog.All)
        {
            if (owner.TryGetValue(e.family, out var other))
                Assert.AreEqual(other, e.boss, $"{e.family} belongs to {other} and {e.boss}");
            owner[e.family] = e.boss;
        }
        Assert.AreEqual(BossSignatureCatalog.All.Length, owner.Count, "every signature is its own mechanic");
    }

    [Test]
    public void OnlyMusk_StillRams()
    {
        int rams = 0;
        foreach (var t in TelegraphCatalog.All)
            if (t.attack.Contains("ram") && !t.attack.Contains("ramp"))
            {
                rams++;
                StringAssert.Contains("Musk", t.file, t.attack);
            }
        Assert.AreEqual(2, rams, "robot and car ram");
    }

    [Test]
    public void EverySignature_IsVoicedAndLocalised()
    {
        foreach (var e in BossSignatureCatalog.All)
        {
            var bark = StoryBarks.Get(e.id);
            Assert.IsNotNull(bark, e.id);
            StringAssert.StartsWith(bark.speaker, e.boss.ToLowerInvariant(), e.id);
            Assert.IsTrue(Loc.Has(bark.Key), bark.Key);
        }
    }

    [Test]
    public void ZoneFootprints()
    {
        var ring = SignatureSpec.Ring(Vector3.zero, 3f, 1f, 1);
        Assert.IsTrue(ring.Contains(new Vector3(2.9f, 5f, 0f)), "height does not matter");
        Assert.IsFalse(ring.Contains(new Vector3(3.1f, 0f, 0f)));

        var cone = SignatureSpec.Cone(Vector3.zero, Vector3.forward, 8f, 30f, 1f, 1);
        Assert.IsTrue(cone.Contains(new Vector3(0f, 0f, 7f)));
        Assert.IsTrue(cone.Contains(Quaternion.Euler(0f, 25f, 0f) * Vector3.forward * 5f));
        Assert.IsFalse(cone.Contains(Quaternion.Euler(0f, 40f, 0f) * Vector3.forward * 5f));
        Assert.IsFalse(cone.Contains(new Vector3(0f, 0f, -2f)), "nothing behind the keynote");

        var wall = SignatureSpec.Wall(Vector3.zero, Vector3.forward, 9f, 1.8f, 1f, 1, SignatureEffect.SkillLock, 0.3f, 4f);
        Assert.IsTrue(wall.Contains(new Vector3(4f, 0f, 0.5f)), "the wall runs across the boss-hero line");
        Assert.IsFalse(wall.Contains(new Vector3(0f, 0f, 1.5f)), "step through it to get out");
        Assert.IsFalse(wall.Contains(new Vector3(5f, 0f, 0f)));
    }

    [Test]
    public void Debuffs_ExpireAndTheStrongestLockWins()
    {
        var go = new GameObject("DebuffHero");
        try
        {
            HeroDebuffs.Apply(go, SignatureEffect.Slow, 0.5f, 1f, 10f);
            HeroDebuffs.Apply(go, SignatureEffect.FlaskLock, 0f, 4f, 10f);
            HeroDebuffs.Apply(go, SignatureEffect.FlaskLock, 0f, 1f, 11f);
            var d = go.GetComponent<HeroDebuffs>();
            Assert.AreEqual(0.5f, d.MoveFactorAt(10.5f));
            Assert.AreEqual(1f, d.MoveFactorAt(11.1f));
            Assert.IsTrue(d.FlaskLockedAt(13.9f), "a short lock never cuts a long one");
            Assert.IsFalse(d.FlaskLockedAt(14.1f));
            Assert.IsFalse(d.SkillsLockedAt(10.5f));
        }
        finally
        {
            Object.DestroyImmediate(go);
        }
    }
}
