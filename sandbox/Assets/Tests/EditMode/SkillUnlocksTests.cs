using NUnit.Framework;
using Skill = DiabloSkills.Skill;

/// <summary>single-hero P1: skill unlock rule (start skills, spellbook gate, level ladder).</summary>
public class SkillUnlocksTests
{
    [Test]
    public void StartSkillsAreUnlockedBeforeTheSpellbookOpens()
    {
        foreach (var s in SkillUnlocks.StartSkills)
            Assert.IsTrue(SkillUnlocks.IsUnlocked(s, 1, false), s.ToString());
    }

    [Test]
    public void LadderSkillsStayLockedWhileTheSpellbookIsClosed()
    {
        foreach (var s in SkillUnlocks.Ladder)
            Assert.IsFalse(SkillUnlocks.IsUnlocked(s, DiabloProgression.MaxLevel, false), s.ToString());
    }

    [Test]
    public void LadderCoversEveryNonStartSkillExactlyOnce()
    {
        int total = System.Enum.GetValues(typeof(Skill)).Length;
        Assert.AreEqual(total, SkillUnlocks.StartSkills.Length + SkillUnlocks.Ladder.Length);
        var seen = new System.Collections.Generic.HashSet<Skill>(SkillUnlocks.StartSkills);
        foreach (var s in SkillUnlocks.Ladder) Assert.IsTrue(seen.Add(s), "duplicate " + s);
    }

    [Test]
    public void LadderUnlocksFromLevelTwoToTheLevelCap()
    {
        Assert.AreEqual(2, SkillUnlocks.UnlockLevel(SkillUnlocks.Ladder[0]));
        Assert.AreEqual(DiabloProgression.MaxLevel, SkillUnlocks.UnlockLevel(SkillUnlocks.Ladder[SkillUnlocks.Ladder.Length - 1]));
        for (int i = 1; i < SkillUnlocks.Ladder.Length; i++)
            Assert.GreaterOrEqual(SkillUnlocks.UnlockLevel(SkillUnlocks.Ladder[i]), SkillUnlocks.UnlockLevel(SkillUnlocks.Ladder[i - 1]));
    }

    [Test]
    public void OpenSpellbookUnlocksLadderSkillsUpToTheHeroLevel()
    {
        var first = SkillUnlocks.Ladder[0];
        var last = SkillUnlocks.Ladder[SkillUnlocks.Ladder.Length - 1];
        Assert.IsTrue(SkillUnlocks.IsUnlocked(first, 2, true));
        Assert.IsFalse(SkillUnlocks.IsUnlocked(first, 1, true));
        Assert.IsFalse(SkillUnlocks.IsUnlocked(last, DiabloProgression.MaxLevel - 1, true));
        Assert.IsTrue(SkillUnlocks.IsUnlocked(last, DiabloProgression.MaxLevel, true));
    }

    [Test]
    public void UnlockedCountGrowsWithLevel()
    {
        Assert.AreEqual(SkillUnlocks.StartSkills.Length, SkillUnlocks.UnlockedCount(30, false));
        Assert.AreEqual(SkillUnlocks.StartSkills.Length + SkillUnlocks.Ladder.Length, SkillUnlocks.UnlockedCount(30, true));
    }
}
