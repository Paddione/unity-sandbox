using NUnit.Framework;
using Skill = DiabloSkills.Skill;

/// <summary>single-hero P3: v17 class saves become hero saves without losing anything.</summary>
public class SaveMigrationV18Tests
{
    static SaveGame Migrate(string json)
    {
        var outcome = SaveMigrations.Migrate(json, out var save, out int from);
        Assert.AreEqual(SaveMigrations.Outcome.Migrated, outcome);
        Assert.AreEqual(17, from);
        Assert.AreEqual(SaveGame.CurrentVersion, save.v); // the chain continues past v18 (v19: sector runs)
        return save;
    }

    [Test]
    public void RogueSave_KitMovesToBottomBar_StaysUnlocked_VariantRekeyed()
    {
        var save = Migrate("{\"v\":17,\"level\":9,\"classId\":\"rogue\",\"actOneComplete\":true," +
            "\"skillVariants\":[{\"classId\":\"rogue\",\"skill\":\"QuickShot\",\"variant\":\"" + SkillVariantCatalog.QuickFanId + "\"}," +
            "{\"classId\":\"fenwalker\",\"skill\":\"Cleave\",\"variant\":\"" + SkillVariantCatalog.CleaveFrontalId + "\"}]}");
        Assert.AreEqual(ClassCatalog.HeroId, save.classId);
        Assert.IsTrue(save.spellbookOpen);
        var bars = HeroLoadout.FromArray(save.loadout);
        for (int i = 0; i < 6; i++) Assert.AreEqual(ClassCatalog.Rogue.skills[i], bars.Get(i), "slot " + i);
        Assert.IsNull(bars.Get(6));
        CollectionAssert.AreEquivalent(System.Array.ConvertAll(ClassCatalog.Rogue.skills, s => (int)s), save.grandfathered);
        Assert.AreEqual(1, save.skillVariants.Count, "only the hero's own former class variant survives");
        Assert.AreEqual(ClassCatalog.HeroId, save.skillVariants[0].classId);
        Assert.AreEqual("QuickShot", save.skillVariants[0].skill);
        Assert.AreEqual(SkillVariantCatalog.QuickFanId, save.skillVariants[0].variant);
    }

    [Test]
    public void FenwalkerBeforeActOne_SpellbookStaysClosed()
    {
        var save = Migrate("{\"v\":17,\"level\":3,\"classId\":\"fenwalker\",\"actOneComplete\":false}");
        Assert.IsFalse(save.spellbookOpen);
        Assert.AreEqual(Skill.Cleave, HeroLoadout.FromArray(save.loadout).Get(0));
    }

    [Test]
    public void UnknownClass_FallsBackToTheFenwalkerKit()
    {
        var save = Migrate("{\"v\":17,\"level\":1,\"classId\":\"bard\"}");
        Assert.AreEqual(ClassCatalog.Fenwalker.skills[1], HeroLoadout.FromArray(save.loadout).Get(1));
    }

    [Test]
    public void GrandfatheredSkillsAreUsableBelowTheirLadderLevel()
    {
        RunProfile.SetGrandfathered(new[] { (int)Skill.RenewingCircle });
        try
        {
            RunProfile.SpellbookOpen = false;
            Assert.IsTrue(RunProfile.CanUse(Skill.RenewingCircle, 1));
            Assert.IsFalse(RunProfile.CanUse(Skill.PowderKeg, 1));
            Assert.IsTrue(RunProfile.CanUse(Skill.Fireball, 1));
        }
        finally
        {
            RunProfile.SetGrandfathered(null);
        }
    }
}
