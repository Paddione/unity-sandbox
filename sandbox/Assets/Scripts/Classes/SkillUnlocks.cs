using Skill = DiabloSkills.Skill;

/// <summary>
/// Skill unlock rule of the single hero (single-hero P1, goal
/// sloplike-protagonist-evolution D2/D3). Four start skills are always
/// available; every other skill sits on a fixed ladder from level 2 to the
/// level cap and only counts once the spellbook is open (opened by the
/// Act I boss kill). The ladder alternates the former class roles so every
/// few levels bring melee, ranged and support options.
/// </summary>
public static class SkillUnlocks
{
    public static readonly Skill[] StartSkills = { Skill.Fireball, Skill.Arrow, Skill.Cleave, Skill.QuickShot };

    public static readonly Skill[] Ladder =
    {
        Skill.MireHook, Skill.LanternBolt, Skill.BladeFlurry, Skill.SeismicSlam,
        Skill.Wisps, Skill.SmokePot, Skill.BogCharge, Skill.MendingLight,
        Skill.ShadowRoll, Skill.SearingHalo, Skill.VenomVial, Skill.MireGround,
        Skill.VeilStep, Skill.PowderKeg, Skill.IronVow, Skill.RenewingCircle,
    };

    const int FirstLadderLevel = 2;

    public static bool IsStartSkill(Skill skill) => System.Array.IndexOf(StartSkills, skill) >= 0;

    /// <summary>Hero level at which the skill unlocks (1 for start skills).</summary>
    public static int UnlockLevel(Skill skill)
    {
        if (IsStartSkill(skill)) return 1;
        int i = System.Array.IndexOf(Ladder, skill);
        if (i < 0) return int.MaxValue;
        int span = DiabloProgression.MaxLevel - FirstLadderLevel;
        return FirstLadderLevel + i * span / (Ladder.Length - 1);
    }

    public static bool IsUnlocked(Skill skill, int heroLevel, bool spellbookOpen)
    {
        if (IsStartSkill(skill)) return true;
        return spellbookOpen && heroLevel >= UnlockLevel(skill);
    }

    public static int UnlockedCount(int heroLevel, bool spellbookOpen)
    {
        int n = StartSkills.Length;
        foreach (var s in Ladder)
            if (IsUnlocked(s, heroLevel, spellbookOpen)) n++;
        return n;
    }
}
