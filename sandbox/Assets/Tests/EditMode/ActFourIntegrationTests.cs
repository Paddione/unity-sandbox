using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

/// <summary>
/// sloplike-act-four integration: the Crucible is a real zone (bounds, map
/// index, waypoint, gate mouth reachable in the Barrens), the CEO boss lines
/// are registered barks (they were silently dropped before), Jensen has a
/// spawn intro, and the Altman visits 2a-2c fire in order.
/// </summary>
public class ActFourIntegrationTests
{
    [Test]
    public void Crucible_IsAZoneWithMapIndexAndShrine()
    {
        var p = ActFourZone.ZoneOffset + new Vector3(3f, 0f, -5f);
        Assert.AreEqual(StoryIds.ZoneCrucible, WorldBounds.ZoneAt(p).name, "h20 books Enter(Crucible) on this name");
        Assert.AreEqual(ActProgress.Crucible, ZoneMap.IndexAt(p));
        Assert.AreEqual(ActProgress.Crucible, ZoneMap.NextHop(ActProgress.Barrens, ActProgress.Crucible));
        Assert.IsTrue(WorldBounds.IsWalkable(ActFourZone.JensenArrival));
        Assert.IsTrue(WorldBounds.IsWalkable(ActFourZone.JensenPos));
        var last = KilnLayout.Shrines[KilnLayout.Shrines.Length - 1];
        Assert.AreEqual(ActFourZone.ShrineId, last.id);
        Assert.AreEqual(ActProgress.Crucible, last.zone);
        Assert.AreEqual(StoryIds.ZoneBarrens, KilnLayout.Shrines[4].id, "Barrens shrine keeps index 4");
    }

    [Test]
    public void CrucibleMouth_StandsInTheBarrens_ReturnLandsBesideIt()
    {
        Assert.AreEqual(ActProgress.Barrens, ZoneMap.IndexAt(ActFourZone.JensenGatePos), "the hero walks to the mouth");
        Assert.IsTrue(WorldBounds.IsWalkable(ActFourZone.JensenGatePos));
        Assert.AreEqual(ActProgress.Barrens, ZoneMap.IndexAt(ActFourZone.MoortorReturnArrival));
        var d = ActFourZone.MoortorReturnArrival - ActFourZone.JensenGatePos;
        d.y = 0f;
        Assert.Greater(d.magnitude, 2.5f, "return arrival clears the mouth trigger (no bounce)");
    }

    [Test]
    public void BossLines_AreRegisteredBarks()
    {
        foreach (var key in new[]
                 {
                     "bark.altman.2a", "bark.altman.2b", "bark.altman.2c", "bark.altman.reveal",
                     "bark.maude.3d", "bark.maude.3e", "bark.maude.3f",
                     JensenBossController.IntroTransform, JensenBossController.BarkCombat, JensenBossController.PointeDefeat,
                 })
        {
            var b = StoryBarks.Get(key);
            Assert.IsNotNull(b, key);
            Assert.AreEqual(key, b.Key, key);
            Assert.IsTrue(Loc.Has(b.Key), key);
        }
    }

    [Test]
    public void Jensen_HasAGatedSpawnIntro()
    {
        int idx = -1;
        for (int i = 0; i < CutsceneDirector.BossIntros.Length; i++)
            if (CutsceneDirector.BossIntros[i].id == "intro.jensen") idx = i;
        Assert.GreaterOrEqual(idx, 0);
        Assert.AreEqual(JensenBossController.BossName, CutsceneDirector.BossIntros[idx].anchorName);
        Assert.IsTrue(Loc.Has(CutsceneDirector.BossIntros[idx].bannerKey));
    }

    [Test]
    public void H13Choice_DueAfterHomecoming_BookingOpensTheCrucible()
    {
        RunProfile.Reset();
        try
        {
            RunProfile.Act = ActProgress.FromSave(ActProgress.Barrens, true, true, null);
            Assert.IsFalse(H13ChoiceUI.Due(), "not before Thewes");
            Assert.IsTrue(RunProfile.Finale.OpenMoortor(RunProfile.Act));
            Assert.IsTrue(RunProfile.Finale.DefeatFinalBoss());
            Assert.IsFalse(H13ChoiceUI.Due(), "not before the homecoming talk");
            RunProfile.Story.Merge("h13:" + StoryStatus.Done + ":");
            Assert.IsTrue(H13ChoiceUI.Due());
            Assert.IsTrue(H13ChoiceUI.Choose(true));
            Assert.AreEqual(ActProgressAkt3.Shatter, RunProfile.Finale.Decision);
            Assert.IsTrue(RunProfile.Story.Flags.Contains("h13.shatter"), "outcome rides the story flags (save)");
            Assert.IsFalse(H13ChoiceUI.Due(), "once");
            Assert.IsFalse(H13ChoiceUI.Choose(false));
            ActBossGate.Tick(0f);
            Assert.IsTrue(RunProfile.Act.IsUnlocked(ActProgress.Crucible), "the decision opens Act IV");
        }
        finally
        {
            RunProfile.Reset();
        }
    }

    [Test]
    public void H13Choice_ForwardedFromAClient_BooksOnTheServer()
    {
        RunProfile.Reset();
        try
        {
            RunProfile.Act = ActProgress.FromSave(ActProgress.Barrens, true, true, null);
            RunProfile.Finale.OpenMoortor(RunProfile.Act);
            RunProfile.Finale.DefeatFinalBoss();
            RunProfile.Story.Merge("h13:" + StoryStatus.Done + ":");
            Assert.IsFalse(StoryDirector.BookForwarded(StoryDirector.StoryEventDecide, "maybe"), "only shatter/hold");
            Assert.AreEqual(ActProgressAkt3.NoDecision, RunProfile.Finale.Decision);
            Assert.IsTrue(StoryDirector.BookForwarded(StoryDirector.StoryEventDecide, StoryDirector.DecideHold));
            Assert.AreEqual(ActProgressAkt3.Hold, RunProfile.Finale.Decision);
            Assert.IsTrue(RunProfile.Story.Flags.Contains("h13.hold"));
            Assert.IsFalse(StoryDirector.BookForwarded(StoryDirector.StoryEventDecide, StoryDirector.DecideShatter), "once");
            StoryDirector.ServerTick(0f);
            ActBossGate.Tick(0f);
            Assert.IsTrue(RunProfile.Act.IsUnlocked(ActProgress.Crucible), "the server opens Act IV");
            H13ChoiceUI.CloseIfStale();
            Assert.IsFalse(H13ChoiceUI.AnyOpen);
        }
        finally
        {
            RunProfile.Reset();
        }
    }

    [Test]
    public void AltmanVisits_FireInOrder()
    {
        var flags = new HashSet<string>();
        Assert.AreEqual(-1, AltmanVisitor.Due(false, false, false, flags), "not before the Barrens");
        Assert.AreEqual(0, AltmanVisitor.Due(true, false, false, flags), "2a after entering");
        flags.Add(StoryFlags.AltmanVisit1);
        Assert.AreEqual(-1, AltmanVisitor.Due(true, false, false, flags));
        Assert.AreEqual(1, AltmanVisitor.Due(true, true, false, flags), "2b after the augurs");
        flags.Add(StoryFlags.AltmanVisit2);
        Assert.AreEqual(-1, AltmanVisitor.Due(true, true, false, flags), "2c waits for the boss gate");
        Assert.AreEqual(2, AltmanVisitor.Due(true, true, true, flags));
        flags.Add(StoryFlags.AltmanVisit3);
        Assert.AreEqual(-1, AltmanVisitor.Due(true, true, true, flags), "gone after 2c");
        Assert.AreEqual(0, AltmanVisitor.Due(true, true, true, new HashSet<string> { StoryFlags.AltmanVisit2 }),
            "a missed earlier visit still comes first");
    }
}
