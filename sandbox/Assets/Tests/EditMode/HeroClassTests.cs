using NUnit.Framework;
using Skill = DiabloSkills.Skill;

/// <summary>single-hero P1/P4: one hero instead of three classes; gear and variants are unbound.</summary>
public class HeroClassTests
{
    [Test]
    public void EveryIdResolvesToTheHero()
    {
        foreach (var id in new[] { "", null, "hero", ClassCatalog.FenwalkerId, ClassCatalog.LanternbearerId, ClassCatalog.RogueId, "unknown" })
            Assert.AreSame(ClassCatalog.Hero, ClassCatalog.Get(id), id ?? "null");
        CollectionAssert.AreEqual(new[] { ClassCatalog.Hero }, ClassCatalog.All);
    }

    [Test]
    public void LegacyClassesStayResolvableForTheMigration()
    {
        Assert.AreSame(ClassCatalog.Rogue, ClassCatalog.LegacyById(ClassCatalog.RogueId));
        Assert.IsNull(ClassCatalog.LegacyById("hero"));
    }

    [Test]
    public void HeroCanCastEverySkill()
    {
        foreach (Skill s in System.Enum.GetValues(typeof(Skill)))
            Assert.IsTrue(ClassCatalog.Hero.CanCast(s), s.ToString());
    }

    [Test]
    public void AnyGearPieceFitsTheHero_ConsumablesDoNot()
    {
        var rng = new System.Random(7);
        foreach (var legacy in ClassCatalog.LegacyClasses)
        {
            var weapon = ItemDatabase.UniqueWeaponForClass(legacy.id, rng);
            Assert.IsNotNull(weapon, legacy.id);
            Assert.IsTrue(Equipment.CanEquip(weapon, ClassCatalog.HeroId), weapon.baseType);
        }
        Assert.IsFalse(Equipment.CanEquip(null, ClassCatalog.HeroId));
    }

    [Test]
    public void WeaponDropsRollFromAllFormerPools()
    {
        var rng = new System.Random(3);
        var seen = new System.Collections.Generic.HashSet<string>();
        for (int i = 0; i < 200; i++) seen.Add(LootDrop.WeaponClassFor(ClassCatalog.HeroId, rng));
        Assert.AreEqual(3, seen.Count);
    }

    [Test]
    public void SkillVariantsBelongToTheSkillNotAClass()
    {
        Assert.AreEqual(2, SkillVariantCatalog.VariantIds(ClassCatalog.HeroId, Skill.Cleave).Length);
        Assert.AreEqual(2, SkillVariantCatalog.VariantIds(ClassCatalog.HeroId, Skill.SearingHalo).Length);
        Assert.AreEqual(2, SkillVariantCatalog.VariantIds(ClassCatalog.HeroId, Skill.QuickShot).Length);
        Assert.AreEqual(0, SkillVariantCatalog.VariantIds(ClassCatalog.HeroId, Skill.Wisps).Length);
    }

    [Test]
    public void SpellbookGateOpensOnceAndFlagsTheMoment()
    {
        RunProfile.SpellbookOpen = false;
        try
        {
            Assert.IsTrue(SpellbookGate.OnActOneComplete());
            Assert.IsTrue(RunProfile.SpellbookOpen);
            Assert.IsTrue(SpellbookGate.JustOpened);
            Assert.IsFalse(SpellbookGate.OnActOneComplete(), "second kill changes nothing");
            SpellbookGate.ConsumeJustOpened();
            Assert.IsFalse(SpellbookGate.JustOpened);
        }
        finally
        {
            RunProfile.SpellbookOpen = false;
        }
    }
}
