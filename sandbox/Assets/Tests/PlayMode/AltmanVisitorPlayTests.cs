using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

/// <summary>
/// sloplike-story-rewrite K4: in the Barrens the human Altman appears three
/// times without fighting (2a after h6, 2b after h7, 2c at the boss gate),
/// books each visit flag once, stands visible in front of the hero and leaves.
/// </summary>
public class AltmanVisitorPlayTests
{
    GameObject hero;
    GameObject visitor;

    [SetUp]
    public void Setup()
    {
        RunProfile.Reset();
        AltmanVisitor.ResetRun();
        StoryBarks.ResetForTests();
        hero = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        hero.name = DiabloNetworkPlayer.HeroName;
        hero.transform.position = BarrensLayout.BarrensOffset + new Vector3(0f, 1f, 5f);
        hero.AddComponent<DiabloProgression>();
        hero.AddComponent<Equipment>();
        hero.AddComponent<Inventory>();
        hero.AddComponent<Wallet>();
        hero.AddComponent<PlayerHealth>(); // HeroLocator.Solo needs it
        visitor = GameObject.CreatePrimitive(PrimitiveType.Cube);
        Object.DestroyImmediate(visitor.GetComponent<Collider>());
        visitor.name = AltmanVisitor.ObjectName;
        visitor.AddComponent<AltmanVisitor>();
    }

    [TearDown]
    public void TearDown()
    {
        Object.DestroyImmediate(visitor);
        DiabloTestFixture.CleanupTestScene(hero);
        AltmanVisitor.ResetRun();
        RunProfile.Reset();
    }

    static void Done(params string[] ids)
    {
        var parts = new System.Collections.Generic.List<string>();
        foreach (var q in ids) parts.Add(q + ":" + StoryStatus.Done + ":");
        RunProfile.Story.Merge(string.Join(";", parts));
    }

    [UnityTest]
    public IEnumerator ThreeVisits_InOrder_EachOnce()
    {
        var v = visitor.GetComponent<AltmanVisitor>();
        var r = visitor.GetComponent<Renderer>();
        yield return new WaitForSeconds(0.7f);
        Assert.IsFalse(v.Visible, "no visit before h6");
        Assert.IsFalse(r.enabled);

        Done("h6");
        yield return new WaitForSeconds(0.7f);
        Assert.IsTrue(v.Visible, "2a");
        Assert.IsTrue(r.enabled);
        Assert.AreEqual(0, v.Current);
        Assert.IsTrue(RunProfile.Story.Flags.Contains(StoryFlags.AltmanVisit1));
        var d = visitor.transform.position - hero.transform.position;
        d.y = 0f;
        Assert.Less(d.magnitude, AltmanVisitor.AheadMeters + 0.5f, "stands in front of the hero");
        v.Hide();
        yield return new WaitForSeconds(0.7f);
        Assert.IsFalse(v.Visible, "2a never repeats");

        Done("h7");
        yield return new WaitForSeconds(0.7f);
        Assert.AreEqual(1, v.Current, "2b");
        v.Hide();

        foreach (var q in ActBossGate.RequiredQuests(2)) Done(q);
        yield return new WaitForSeconds(0.7f);
        Assert.AreEqual(2, v.Current, "2c");
        v.Hide();
        yield return new WaitForSeconds(0.7f);
        Assert.IsFalse(v.Visible, "gone after 2c");
        Assert.AreEqual(3, AltmanVisitor.Appearances);
        foreach (var f in StoryFlags.AltmanVisits) Assert.IsTrue(RunProfile.Story.Flags.Contains(f), f);
    }

    [UnityTest]
    public IEnumerator OutsideTheBarrens_NoVisit()
    {
        hero.transform.position = new Vector3(0f, 1f, 5f);
        Done("h6");
        yield return new WaitForSeconds(0.7f);
        Assert.IsFalse(visitor.GetComponent<AltmanVisitor>().Visible);
    }
}
