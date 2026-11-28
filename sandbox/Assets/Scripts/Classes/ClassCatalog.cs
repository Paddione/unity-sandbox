using UnityEngine;

/// <summary>
/// Single hero (single-hero P1, goal sloplike-protagonist-evolution D1): the
/// class system is gone. <see cref="Get"/> returns <see cref="Hero"/> for every
/// id; Fenwalker, Lanternbearer and Rogue stay as legacy definitions for the
/// save migration and old references. Which skills sit on which key comes from
/// <see cref="HeroLoadout"/>, which skills may be cast from
/// <see cref="SkillUnlocks"/>.
///
/// Former notes: the playable classes (cinderreach-second-class). Fenwalker is the fallback
/// for missing or unknown ids. Since class-kits-parity every class carries six
/// own skills on Q/E/R/Space/F/G; Fireball and Arrow stay castable through the
/// API (<see cref="ClassDefinition.BaseSkills"/>) but sit in no kit, and save
/// ranks on skills outside the kit are refunded on load
/// (<see cref="CharacterSheet.RefundForeignRanks"/>).
/// </summary>
public static class ClassCatalog
{
    public const string FenwalkerId = "fenwalker";
    public const string LanternbearerId = "lanternbearer";
    public const string RogueId = "rogue";
    public const string HeroId = "hero";

    /// <summary>All non-base skills are the hero's kit, so every combo and specialty scaling applies to everyone.</summary>
    public static readonly ClassDefinition Hero = new ClassDefinition(
        HeroId,
        AllKitSkills(),
        HeroLoadout.Keys,
        1.25f, 1.25f, "Adventurers/Characters/Rogue.fbx",
        ClassDefinition.PartyRole.Dps, 1.25f, 2, 2, 1);

    static DiabloSkills.Skill[] AllKitSkills()
    {
        var list = new System.Collections.Generic.List<DiabloSkills.Skill>();
        foreach (DiabloSkills.Skill s in System.Enum.GetValues(typeof(DiabloSkills.Skill)))
            if (!ClassDefinition.IsBaseSkill(s)) list.Add(s);
        return list.ToArray();
    }

    public static readonly ClassDefinition Fenwalker = new ClassDefinition(
        FenwalkerId,
        new[] { DiabloSkills.Skill.Cleave, DiabloSkills.Skill.MireHook, DiabloSkills.Skill.SeismicSlam, DiabloSkills.Skill.BogCharge, DiabloSkills.Skill.MireGround, DiabloSkills.Skill.IronVow },
        new[] { "Q", "E", "R", "Space", "F", "G" },
        1f, 1f, "Adventurers/Characters/Knight.fbx",
        ClassDefinition.PartyRole.Tank, 1f, 2, 2, 1);

    public static readonly ClassDefinition Lanternbearer = new ClassDefinition(
        LanternbearerId,
        new[] { DiabloSkills.Skill.LanternBolt, DiabloSkills.Skill.Wisps, DiabloSkills.Skill.SearingHalo, DiabloSkills.Skill.VeilStep, DiabloSkills.Skill.MendingLight, DiabloSkills.Skill.RenewingCircle },
        new[] { "Q", "E", "R", "Space", "F", "G" },
        1.5f, 0.5f, "Adventurers/Characters/Mage.fbx",
        ClassDefinition.PartyRole.Healer, 1.5f, 1, 1, 3);

    /// <summary>Rogue (party-roles S1/S3, class-kits-parity): ranged/melee DPS built on venom, smoke and powder.</summary>
    public static readonly ClassDefinition Rogue = new ClassDefinition(
        RogueId,
        new[] { DiabloSkills.Skill.QuickShot, DiabloSkills.Skill.BladeFlurry, DiabloSkills.Skill.SmokePot, DiabloSkills.Skill.ShadowRoll, DiabloSkills.Skill.VenomVial, DiabloSkills.Skill.PowderKeg },
        new[] { "Q", "E", "R", "Space", "F", "G" },
        1.5f, 1.5f, "Adventurers/Characters/Rogue.fbx",
        ClassDefinition.PartyRole.Dps, 1.5f, 2, 1, 2);

    /// <summary>Former classes, kept for the v17→v18 migration (old kits map onto the bars).</summary>
    public static readonly ClassDefinition[] LegacyClasses = { Fenwalker, Lanternbearer, Rogue };

    public static readonly ClassDefinition[] All = { Hero };

    /// <summary>Always the hero; legacy class ids resolve to it as well.</summary>
    public static ClassDefinition Get(string id) => Hero;

    /// <summary>
    /// AI companions keep the former role classes (Tank/Healer/DPS kits); only
    /// the player hero is classless. Unknown ids fall back to the Fenwalker.
    /// </summary>
    public static ClassDefinition Companion(string id) => LegacyById(id) ?? Fenwalker;

    /// <summary>Legacy class by id (migration and companions); null for unknown ids.</summary>
    public static ClassDefinition LegacyById(string id)
    {
        foreach (var c in LegacyClasses)
            if (c.id == id) return c;
        return null;
    }
}
