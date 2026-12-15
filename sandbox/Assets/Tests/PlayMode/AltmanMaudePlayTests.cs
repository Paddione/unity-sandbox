using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

/// <summary>A2/A3 boss Einbau (sloplike-act-four P3): Altman walks Akt II
/// three times without fighting (visits 2a/2b/2c in order, flags), then the
/// spawn intro transforms him into RAM Altman; Maude pleads (3d), transforms
/// at half HP (3e), barks once (3f), and defeat books the SI twist. Deaths
/// book the reveal/twist flags; quest mechanics stay untouched (no new boss
/// system, satire guard D2).</summary>
public class AltmanMaudePlayTests
{
    GameObject hero;

    [SetUp]
    public void Setup()
    {
        RunProfile.Reset();
        AltmanBossController.ResetRun();
        MaudeBossController.ResetRun();
        JensenBossController.ResetStatic();
        SessionComplete.ResetRun();
        EnemyHealth.ResetRun();
        hero = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        hero.name = DiabloNetworkPlayer.HeroName;
        hero.transform.position = new Vector3(0f, 1f, 40f);
        hero.AddComponent<DiabloProgression>();
        hero.AddComponent<Equipment>();
        hero.AddComponent<Inventory>();
        hero.AddComponent<Wallet>();
        hero.AddComponent<PlayerHealth>();
    }

    [TearDown]
    public void TearDown()
    {
        foreach (var k in Object.FindObjectsOfType<AltmanBossController>()) Object.DestroyImmediate(k.gameObject);
        foreach (var k in Object.FindObjectsOfType<MaudeBossController>()) Object.DestroyImmediate(k.gameObject);
        foreach (var s in Object.FindObjectsOfType<SessionComplete>()) if (s.gameObject != hero) Object.DestroyImmediate(s.gameObject);
        DiabloTestFixture.CleanupTestScene(hero);
        if (SaveService.HasSave()) SaveService.DeleteSave();
        AltmanBossController.ResetRun();
        MaudeBossController.ResetRun();
        SessionComplete.ResetRun();
        EnemyHealth.ResetRun();
        RunProfile.Reset();
    }

    static GameObject Altman(Vector3 at)
    {
        var go = new GameObject(AltmanBossController.BossName);
        go.tag = "Husk";
        go.transform.position = at;
        go.AddComponent<EnemyHealth>().SetTier(AltmanBossController.MaxHP, LootTier.Boss);
        go.AddComponent<AltmanBossController>();
        return go;
    }

    static GameObject Maude(Vector3 at)
    {
        var go = new GameObject(MaudeBossController.BossName);
        go.tag = "Husk";
        go.transform.position = at;
        go.AddComponent<EnemyHealth>().SetTier(MaudeBossController.MaxHP, LootTier.Boss);
        go.AddComponent<MaudeBossController>();
        return go;
    }

    [UnityTest]
    public IEnumerator Altman_Visits_BookFlags_InOrder_WithoutFighting()
    {
        var ctrl = Altman(new Vector3(0f, 0f, 30f)).GetComponent<AltmanBossController>();
        string[] keys = { "bark.altman.2a", "bark.altman.2b", "bark.altman.2c" };
        for (int i = 0; i < 3; i++)
        {
            Assert.IsTrue(ctrl.PlayVisit(), "visit " + (i + 1));
            Assert.AreEqual(i + 1, ctrl.VisitCount);
            Assert.AreEqual(keys[i], ctrl.VoicelineKey);
            Assert.IsTrue(RunProfile.Story.Flags.Contains(StoryFlags.AltmanVisits[i]));
            Assert.AreEqual(AltmanBossController.Phase.Human, ctrl.Current, "visits never fight");
        }
        Assert.IsFalse(ctrl.PlayVisit(), "only three visits");
        Assert.AreEqual(3, ctrl.VisitCount);
        yield break;
    }

    [UnityTest]
    public IEnumerator Altman_SpawnIntro_TransformsToRam_ExactlyOnce()
    {
        var go = Altman(new Vector3(0f, 0f, 30f));
        var ctrl = go.GetComponent<AltmanBossController>();
        ctrl.PlayVisit(); ctrl.PlayVisit(); ctrl.PlayVisit();
        ctrl.PlaySpawnIntro();
        ctrl.TransformToRam();
        Assert.AreEqual(AltmanBossController.Phase.Ram, ctrl.Current);
        Assert.AreEqual(1, AltmanBossController.RamEntries);
        ctrl.TransformToRam();
        Assert.AreEqual(1, AltmanBossController.RamEntries, "transform fires exactly once");
        DiabloTestFixture.TeleportHero(hero, new Vector3(0f, 1f, 32f));
        // sloplike-boss-signature-fights D3: no ram any more, the RAM form hoards GPUs.
        ctrl.TickSignatures(Time.time, 1f, hero.transform);
        Assert.AreEqual(1, AltmanBossController.Hoards);
        Assert.AreEqual(SignatureEffect.FlaskLock, SignatureZone.Last.effect);
        yield break;
    }

    [UnityTest]
    public IEnumerator Altman_Death_Books_Reveal()
    {
        var go = Altman(new Vector3(0f, 0f, 30f));
        var ctrl = go.GetComponent<AltmanBossController>();
        ctrl.PlaySpawnIntro();
        ctrl.TransformToRam();
        go.GetComponent<EnemyHealth>().TakeDamage(AltmanBossController.MaxHP);
        yield return null;
        Assert.AreEqual(1, AltmanBossController.Kills);
        Assert.IsTrue(RunProfile.Story.Flags.Contains(StoryFlags.ActuallyIndians));
        yield break;
    }

    [UnityTest]
    public IEnumerator Maude_SpawnIntro_Transform_AtHalfHP()
    {
        var go = Maude(new Vector3(0f, 0f, 30f));
        var ctrl = go.GetComponent<MaudeBossController>();
        ctrl.PlaySpawnIntro();
        Assert.AreEqual("bark.maude.3d", ctrl.VoicelineKey);
        Assert.IsTrue(Loc.Has("bark.maude.3d"));
        go.GetComponent<EnemyHealth>().TakeDamage(MaudeBossController.MaxHP / 2 + 10);
        yield return null;
        yield return null;
        Assert.AreEqual(MaudeBossController.Phase.Beast, ctrl.Current);
        Assert.AreEqual(1, MaudeBossController.BeastEntries);
        Assert.AreEqual("bark.maude.3f", ctrl.VoicelineKey, "combat bark follows the transform");
        ctrl.TransformToBeast();
        Assert.AreEqual(1, MaudeBossController.BeastEntries, "transform fires exactly once");
        yield break;
    }

    [UnityTest]
    public IEnumerator Maude_Death_Books_SiTwist()
    {
        var go = Maude(new Vector3(0f, 0f, 30f));
        var ctrl = go.GetComponent<MaudeBossController>();
        ctrl.PlaySpawnIntro();
        ctrl.TransformToBeast();
        Assert.IsTrue(ctrl.SayCombatBark(), "combat bark fires once");
        Assert.IsFalse(ctrl.SayCombatBark(), "bark said exactly once");
        go.GetComponent<EnemyHealth>().TakeDamage(MaudeBossController.MaxHP);
        yield return null;
        Assert.AreEqual(1, MaudeBossController.Kills);
        Assert.IsTrue(RunProfile.Story.Flags.Contains(StoryFlags.AmodeiSiTwist));
        yield break;
    }

    /// <summary>sloplike-run-review-polish K5: a scene boss built with older HP takes the table value.</summary>
    [UnityTest]
    public IEnumerator SceneBoss_TakesTheBalanceTableHP_WhenUntouched()
    {
        var go = new GameObject(MaudeBossController.BossName);
        go.tag = "Husk";
        go.transform.position = new Vector3(0f, 0f, 40f);
        go.SetActive(false);
        var hp = go.AddComponent<EnemyHealth>();
        hp.SetTier(420, LootTier.Boss); // the versioned scene still carries the Glasswright's HP
        go.AddComponent<MaudeBossController>();
        go.SetActive(true);
        yield return null;
        Assert.AreEqual(BalanceTable.ThewesHP, hp.BaseMaxHP);
        Assert.AreEqual(hp.maxHP, hp.CurrentHP, "starts at full HP");
        hp.TakeDamage(10);
        Assert.IsFalse(hp.EnsureBaseMaxHP(BalanceTable.ThewesHP + 1), "a hurt boss keeps its HP");
        Object.Destroy(go);
    }
}
