using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

/// <summary>
/// sloplike-act-four scaffold tests (P9): Act III -> Act IV reachable
/// (flag-driven stub), Jensen transform 4b at 50 % exactly once, heat/fan
/// glow per hit, defeat pointe flag 4d "Still Indians", and completion.
/// Gate integration (ActProgress zone 5, ActBossGate act-4 entry,
/// StoryDirector h20/h21) is a TODO after P3/P4 land; these tests drive the
/// scaffold with flags so they pass now and pin the contract for later.
/// </summary>
public class ActFourPlayTests
{
    GameObject hero;
    GameObject jensen;

    [SetUp]
    public void Setup()
    {
        RunProfile.Reset();
        ActFourZone.ResetPlaza();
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
    public IEnumerator Jensen_Gate_Stays_Locked_Until_Zone5_Integration()
    {
        // TODO(integration, after P3/P4): ActProgress must know zone 5, then
        // this gate opens on EntryOpen. Until then it stays Locked — the
        // scaffold must not teleport anyone into an unwired zone.
        var go = new GameObject("JensenGateScaffold");
        try
        {
            var gate = go.AddComponent<ZoneGate>();
            gate.targetZone = ActFourZone.ActFour;
            gate.destination = ActFourZone.JensenArrival;
            Assert.IsTrue(gate.Locked, "zone 5 unknown to ActProgress: gate stays shut");
        }
        finally
        {
            Object.DestroyImmediate(go);
        }
        yield break;
    }
}
