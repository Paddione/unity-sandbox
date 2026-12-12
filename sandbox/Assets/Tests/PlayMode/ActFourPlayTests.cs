using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

/// <summary>
/// sloplike-act-four integration tests (P9): Act III -> Act IV reachable
/// through the H13 decision (live EntryOpen rule, zone-5 unlock via
/// ActBossGate.Tick), Jensen transform 4b at 50 % exactly once, heat/fan
/// glow per hit, defeat pointe flag 4d "Still Indians", completion, and the
/// act-4 boss gate (h20 releases Jensen exactly once).
/// </summary>
// quest:h20 quest:h21
public class ActFourPlayTests
{
    GameObject hero;
    GameObject jensen;

    [SetUp]
    public void Setup()
    {
        RunProfile.Reset();
        ActFourZone.ResetPlaza();
        JensenBossController.ResetStatic();
        hero = new GameObject(DiabloNetworkPlayer.HeroName);
        hero.transform.position = new Vector3(900f, 1f, 40f);
        jensen = new GameObject(JensenBossController.BossName);
        jensen.transform.position = ActFourZone.JensenPos;
        jensen.AddComponent<JensenBossController>();
    }

    [TearDown]
    public void TearDown()
    {
        if (jensen != null) Object.DestroyImmediate(jensen);
        if (hero != null) Object.DestroyImmediate(hero);
        foreach (var s in Object.FindObjectsOfType<SessionComplete>()) Object.DestroyImmediate(s.gameObject);
        if (SaveService.HasSave()) SaveService.DeleteSave();
        JensenBossController.ResetStatic();
        SessionComplete.ResetRun();
        RunProfile.Reset();
        ActFourZone.ResetPlaza();
    }

    static bool H13Decided() => RunProfile.Finale.Decision != ActProgressAkt3.NoDecision;

    /// <summary>Full Act III chain, then the scaffold entry rule opens Act IV.</summary>
    static void DriveToH13Decision(bool shatter)
    {
        Assert.IsTrue(RunProfile.Act.Unlock(ActProgress.Kiln));
        Assert.IsTrue(RunProfile.Act.CompleteAct());
        Assert.IsTrue(RunProfile.Act.DefeatZoneBoss());
        Assert.IsTrue(RunProfile.Finale.OpenMoortor(RunProfile.Act));
        Assert.IsTrue(RunProfile.Finale.DefeatFinalBoss());
        Assert.IsTrue(RunProfile.Finale.Decide(shatter));
    }

    [UnityTest]
    public IEnumerator ActIII_To_ActIV_Reachable()
    {
        Assert.IsFalse(ActFourZone.EntryOpen(H13Decided(), RunProfile.Finale.MoortorOpen),
            "no H13 decision, no Act IV (scaffold gate stays shut)");
        DriveToH13Decision(true);
        Assert.IsTrue(RunProfile.Finale.MoortorOpen);
        Assert.IsTrue(H13Decided());
        Assert.IsTrue(ActFourZone.EntryOpen(H13Decided(), RunProfile.Finale.MoortorOpen),
            "H13 decided + Moortor open -> Act IV reachable");
        yield break;
    }

    [UnityTest]
    public IEnumerator Jensen_Transform_AtHalfHP_ExactlyOnce()
    {
        var boss = jensen.GetComponent<JensenBossController>();
        Assert.IsNotNull(boss);
        boss.NoteHit(); boss.NoteHit(); boss.NoteHit();
        Assert.AreEqual(3, boss.HeatGlow, "heat/fan glow rises per landed hit");
        Assert.IsFalse(boss.CheckTransform(0.6f), "human while above half HP");
        Assert.IsFalse(boss.Transformed);
        Assert.IsTrue(boss.CheckTransform(0.5f), "4b: the jacket stays on, the gloves come off");
        Assert.IsTrue(boss.Transformed);
        Assert.AreEqual(1, boss.TransformEntries);
        Assert.IsFalse(boss.CheckTransform(0.2f), "transform fires exactly once");
        Assert.AreEqual(1, boss.TransformEntries);
        yield break;
    }

    [UnityTest]
    public IEnumerator Jensen_Defeat_Books_StillIndians_Pointe()
    {
        var boss = jensen.GetComponent<JensenBossController>();
        Assert.IsTrue(boss.CheckTransform(0.4f));
        Assert.IsTrue(boss.NoteDefeat(), "4d pointe books once");
        Assert.IsTrue(boss.PointeShown);
        Assert.IsFalse(boss.NoteDefeat(), "pointe books exactly once");
        Assert.AreEqual("act4.pointe.stillindians", JensenBossController.PointeFlag,
            "no new persisted field: the pointe rides a story flag");
        string de = null, en = null;
        foreach (var e in LocCatalog.ActFourLines())
            if (e.key == JensenBossController.PointeDefeat) { de = e.de; en = e.en; }
        Assert.IsNotNull(de, "4d DE line present verbatim");
        Assert.IsNotNull(en, "4d EN line present verbatim");
        StringAssert.Contains("Still Indians", de);
        StringAssert.Contains("Still Indians", en);
        StringAssert.Contains("Zeitung", de, "D5: Zeitungs-Anspielung, no invented details");
        yield break;
    }

    [UnityTest]
    public IEnumerator ActIV_Complete_EndToEnd()
    {
        DriveToH13Decision(false);
        Assert.IsTrue(ActFourZone.EntryOpen(H13Decided(), RunProfile.Finale.MoortorOpen));
        var boss = jensen.GetComponent<JensenBossController>();
        Assert.IsTrue(boss.CheckTransform(0.5f));
        Assert.IsTrue(boss.NoteDefeat());
        Assert.IsTrue(boss.PointeShown, "game ends with the new pointe after Jensen falls");
        Assert.AreEqual(ActProgressAkt3.Hold, RunProfile.Finale.Decision);
        yield break;
    }

    [UnityTest]
    public IEnumerator ActFour_Lines_Verbatim_4a_To_4d()
    {
        string T(string key, bool german)
        {
            foreach (var e in LocCatalog.ActFourLines())
                if (e.key == key) return german ? e.de : e.en;
            return null;
        }
        Assert.AreEqual("Je mehr ihr kauft, desto mehr spart ihr. Leider nicht euer Leben.", T("intro.jensen.4a", true));
        Assert.AreEqual("The more you buy, the more you save. Not your lives, though.", T("intro.jensen.4a", false));
        Assert.AreEqual("Die Jacke bleibt an. Die Handschuhe ziehe ich aus.", T("intro.jensen.4b", true));
        Assert.AreEqual("The jacket stays on. The gloves come off.", T("intro.jensen.4b", false));
        Assert.AreEqual("Jedes Pixel dieser Welt läuft auf meinem Silizium.", T("boss.jensen.4c", true));
        Assert.AreEqual("Every pixel in this world runs on my silicon.", T("boss.jensen.4c", false));
        StringAssert.StartsWith("Du willst ‘Superintelligenz’?", T("pointe.jensen.4d", true));
        StringAssert.StartsWith("You want 'superintelligence'?", T("pointe.jensen.4d", false));
        yield break;
    }

    [UnityTest]
    public IEnumerator Jensen_Gate_Opens_After_H13_Decision()
    {
        // Integrated: the Crucible gate rides ActProgress zone 5, opened by
        // the H13 decision (TryUnlockCrucible via ActBossGate.Tick).
        var go = new GameObject("JensenGateIntegrated");
        try
        {
            var gate = go.AddComponent<ZoneGate>();
            gate.targetZone = ActFourZone.ActFour;
            gate.destination = ActFourZone.JensenArrival;
            Assert.IsTrue(gate.Locked, "no H13 decision, no Act IV");
            Assert.IsFalse(ActFourZone.EntryOpen(), "live rule: shut before the decision");
            DriveToH13Decision(true);
            ActBossGate.Tick(1f);
            Assert.IsTrue(RunProfile.Act.IsUnlocked(ActFourZone.ActFour), "H13 opens the Crucible");
            Assert.IsTrue(ActFourZone.EntryOpen(), "live rule: open after the decision");
            Assert.IsFalse(gate.Locked, "H13 decided + Moortor open -> crucible gate opens");
        }
        finally
        {
            Object.DestroyImmediate(go);
        }
        yield break;
    }

    [UnityTest]
    public IEnumerator ActIV_BossGate_Releases_Jensen_After_H20_And_H23()
    // quest:h23
    {
        // Act-4 gate entry: h20 is Jensen's only required quest; once Done,
        // Jensen wakes in the scene exactly once. The fixture Jensen belongs
        // to the other tests, so this one swaps in its own anchor.
        DriveToH13Decision(false);
        ActBossGate.Tick(1f);
        CollectionAssert.AreEquivalent(new[] { "h20", "h23" }, ActBossGate.RequiredQuests(4));
        Assert.IsFalse(ActBossGate.Ready(RunProfile.Story, 4));
        Object.DestroyImmediate(jensen);
        jensen = null;
        var boss = new GameObject(JensenBossController.BossName);
        try
        {
            boss.AddComponent<JensenBossController>();
            ActBossGate.Tick(1.5f);
            Assert.IsFalse(boss.activeSelf, "h20 open: Jensen stays dormant");
            Assert.AreEqual(0, ActBossGate.Spawns[3]);
            RunProfile.Story.Merge("h13:" + StoryStatus.Done + ":");
            StoryDirector.BookEnter(StoryIds.ZoneCrucible);
            StoryDirector.BookEnter(StoryIds.ZoneCrucible);
            Assert.AreEqual(StoryStatus.Done, RunProfile.Story.Status("h20"), "h20 completes on crucible entry");
            // sloplike-story-throughline: h23 (allocation slips) also gates Jensen.
            Assert.AreEqual(StoryStatus.Active, RunProfile.Story.Status("h23"), "h23 starts by itself after h13");
            Assert.IsFalse(ActBossGate.Ready(RunProfile.Story, 4), "h23 open -> Jensen still dormant");
            ActBossGate.Tick(1.8f);
            Assert.IsFalse(boss.activeSelf);
            for (int i = 0; i < 3; i++) Assert.IsTrue(StoryDirector.BookCollect(StoryIds.Allokation));
            Assert.AreEqual(StoryStatus.Done, RunProfile.Story.Status("h23"), "three slips finish h23 without a turn-in");
            Assert.IsTrue(ActBossGate.Ready(RunProfile.Story, 4), "h20 + h23 done -> Jensen released");
            ActBossGate.Tick(2f);
            Assert.IsTrue(boss.activeSelf);
            Assert.AreEqual(1, ActBossGate.Spawns[3]);
            ActBossGate.Tick(3f);
            Assert.AreEqual(1, ActBossGate.Spawns[3], "wakes exactly once");
        }
        finally
        {
            Object.DestroyImmediate(boss);
        }
        yield break;
    }

    [UnityTest]
    public IEnumerator Jensen_Death_Books_Pointe_Saves_And_Shows_Complete()
    {
        var go = new GameObject(JensenBossController.BossName);
        try
        {
            go.AddComponent<EnemyHealth>().SetTier(JensenBossController.MaxHP, LootTier.Boss);
            var boss = go.AddComponent<JensenBossController>();
            boss.PlaySpawnIntro();
            Assert.AreEqual(JensenBossController.IntroHuman, boss.VoicelineKey);
            go.GetComponent<EnemyHealth>().TakeDamage(JensenBossController.MaxHP);
            yield return null;
            Assert.AreEqual(1, JensenBossController.Kills);
            Assert.IsTrue(boss.PointeShown);
            Assert.IsTrue(RunProfile.Story.Flags.Contains(JensenBossController.PointeFlag));
            Assert.Greater(SessionComplete.Shown, 0, "final screen shows after Jensen falls");
        }
        finally
        {
            Object.DestroyImmediate(go);
        }
        yield break;
    }
}
