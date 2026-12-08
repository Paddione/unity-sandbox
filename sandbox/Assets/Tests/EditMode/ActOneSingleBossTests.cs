using System.Collections.Generic;
using NUnit.Framework;

/// <summary>
/// sloplike-act-one-single-boss: Musk is the single Act-I boss. The
/// Kilnmother body is gone; gate, kill target and h4 objective point at Musk,
/// and pre-change saves (h4 open, h4 done) load without a migration.
/// </summary>
public class ActOneSingleBossTests
{
    [SetUp]
    public void Setup() => RunProfile.Reset();

    [TearDown]
    public void TearDown() => RunProfile.Reset();

    [Test]
    public void ActOneGateBoss_IsMusk()
    {
        var boss = ActBossGate.Bosses[0];
        Assert.AreEqual(1, boss.act);
        Assert.AreEqual("h4", boss.quest);
        Assert.AreEqual(MuskBossController.BossName, boss.anchorName);
        Assert.AreEqual(StoryIds.Musk, boss.killTarget);
        Assert.AreEqual("intro.musk", boss.introId);
        Assert.AreEqual(MuskBossController.BossName, KilnLayout.ActBossName);
    }

    [Test]
    public void H4Objective_KillsMusk()
    {
        var h4 = StoryCatalog.Get("h4");
        Assert.AreEqual(1, h4.objectives.Length);
        Assert.AreEqual(StoryObjectiveType.Kill, h4.objectives[0].type);
        Assert.AreEqual(StoryIds.Musk, h4.objectives[0].target);
    }

    [Test]
    public void LegacyKilnmotherName_MapsToMusk()
    {
        Assert.AreEqual(StoryIds.Musk, StoryIds.KillTarget("The Kilnmother"));
        Assert.AreEqual(StoryIds.Musk, StoryIds.KillTarget("Musk(Clone)"));
    }

    static List<StoryQuestEntry> SaveWithH4(int status, int count)
    {
        var s = new StoryState();
        var list = s.ToSave();
        foreach (var e in list)
        {
            if (e.id == "h1" || e.id == "h2" || e.id == "h3") { e.status = StoryStatus.Done; for (int i = 0; i < e.counts.Length; i++) e.counts[i] = 99; }
            if (e.id == "h4") { e.status = status; e.counts[0] = count; }
        }
        return list;
    }

    [Test]
    public void OldSave_H4Open_CompletesOnMuskKill()
    {
        RunProfile.Act.Unlock(ActProgress.Kiln);
        var s = StoryState.FromSave(SaveWithH4(StoryStatus.Active, 0), null);
        s.Refresh(RunProfile.Act);
        Assert.AreEqual(StoryStatus.Active, s.Status("h4"), "open h4 stays open after load");
        Assert.IsTrue(s.Apply(StoryObjectiveType.Kill, StoryIds.KillTarget(MuskBossController.BossName)));
        Assert.GreaterOrEqual(s.Status("h4"), StoryStatus.Ready, "the Musk kill completes h4");
    }

    [Test]
    public void OldSave_KilnmotherSlain_StaysDoneAndActOneComplete()
    {
        RunProfile.Act.Unlock(ActProgress.Kiln);
        RunProfile.Act.CompleteAct();
        var s = StoryState.FromSave(SaveWithH4(StoryStatus.Done, 1), null);
        s.Refresh(RunProfile.Act);
        Assert.AreEqual(StoryStatus.Done, s.Status("h4"));
        Assert.IsTrue(RunProfile.Act.ActOneComplete);
        Assert.IsTrue(RunProfile.Act.IsUnlocked(ActProgress.Barrens));
        Assert.IsFalse(s.Apply(StoryObjectiveType.Kill, StoryIds.Musk), "a done h4 counts nothing more");
    }

    [Test]
    public void OldSave_H4NeverStarted_CatchesUpWhenActOneIsComplete()
    {
        RunProfile.Act.Unlock(ActProgress.Kiln);
        RunProfile.Act.CompleteAct();
        var s = StoryState.FromSave(SaveWithH4(StoryStatus.Locked, 0), null);
        s.Refresh(RunProfile.Act);
        Assert.AreEqual(StoryStatus.Done, s.Status("h4"));
    }

    [Test]
    public void CutsceneIntro_ExistsForMusk()
    {
        bool found = false;
        foreach (var intro in CutsceneDirector.BossIntros)
        {
            Assert.AreNotEqual("intro.kilnmother", intro.id);
            if (intro.id == "intro.musk") { found = true; Assert.AreEqual(KilnLayout.ActBossName, intro.anchorName); }
        }
        Assert.IsTrue(found);
    }
}
