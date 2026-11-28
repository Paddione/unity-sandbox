using NUnit.Framework;
using Skill = DiabloSkills.Skill;

/// <summary>single-hero P1: the 12-slot loadout (two action bars).</summary>
public class HeroLoadoutTests
{
    [Test]
    public void HasTwelveSlotsWithKeys()
    {
        Assert.AreEqual(12, HeroLoadout.SlotCount);
        Assert.AreEqual(12, HeroLoadout.Keys.Length);
        Assert.AreEqual("Q", HeroLoadout.Keys[0]);
        Assert.AreEqual("1", HeroLoadout.Keys[6]);
    }

    [Test]
    public void DefaultLoadoutHoldsTheStartSkills()
    {
        var l = HeroLoadout.Default();
        foreach (var s in SkillUnlocks.StartSkills)
            Assert.GreaterOrEqual(l.IndexOf(s), 0, s.ToString());
    }

    [Test]
    public void SetClearAndSwap()
    {
        var l = new HeroLoadout();
        Assert.IsNull(l.Get(0));
        l.Set(0, Skill.Cleave);
        l.Set(7, Skill.Wisps);
        Assert.AreEqual(Skill.Cleave, l.Get(0));
        l.Swap(0, 7);
        Assert.AreEqual(Skill.Wisps, l.Get(0));
        Assert.AreEqual(Skill.Cleave, l.Get(7));
        l.Clear(7);
        Assert.IsNull(l.Get(7));
    }

    [Test]
    public void SettingASkillThatSitsElsewhereMovesIt()
    {
        var l = new HeroLoadout();
        l.Set(2, Skill.Fireball);
        l.Set(5, Skill.Fireball);
        Assert.IsNull(l.Get(2));
        Assert.AreEqual(Skill.Fireball, l.Get(5));
    }

    [Test]
    public void OutOfRangeSlotsAreIgnored()
    {
        var l = new HeroLoadout();
        l.Set(-1, Skill.Cleave);
        l.Set(12, Skill.Cleave);
        Assert.AreEqual(-1, l.IndexOf(Skill.Cleave));
        Assert.IsNull(l.Get(99));
    }

    [Test]
    public void RoundTripsThroughIntArrayAndSanitisesBadData()
    {
        var l = new HeroLoadout();
        l.Set(0, Skill.QuickShot);
        l.Set(11, Skill.PowderKeg);
        var copy = HeroLoadout.FromArray(l.ToArray());
        Assert.AreEqual(Skill.QuickShot, copy.Get(0));
        Assert.AreEqual(Skill.PowderKeg, copy.Get(11));

        var bad = HeroLoadout.FromArray(new[] { 999, 2, 2 });
        Assert.IsNull(bad.Get(0));
        Assert.AreEqual(-1, bad.IndexOf(Skill.Fireball));
        Assert.AreEqual(1, System.Array.FindAll(bad.ToArray(), v => v == (int)Skill.Cleave).Length);
        Assert.AreEqual(12, HeroLoadout.FromArray(null).ToArray().Length);
    }
}
