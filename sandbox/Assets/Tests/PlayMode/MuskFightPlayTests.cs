using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

/// <summary>sloplike-act-one-musk-fight: Musk phase sequence (human intro with
/// voiceline, robot transform with ram, collision/hit to car with flight
/// tweet, chase rams to 0 HP with victory tweet and Act-I completion).</summary>
public class MuskFightPlayTests
{
    GameObject hero;

    [SetUp]
    public void Setup()
    {
        RunProfile.Reset();
        CutsceneDirector.ResetRun();
        MuskBossController.ResetRun();
        MuskTweetCard.ResetRun();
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
        foreach (var k in Object.FindObjectsOfType<MuskBossController>()) Object.DestroyImmediate(k.gameObject);
        foreach (var s in Object.FindObjectsOfType<SessionComplete>()) if (s.gameObject != hero) Object.DestroyImmediate(s.gameObject);
        DiabloTestFixture.CleanupTestScene(hero);
        if (SaveService.HasSave()) SaveService.DeleteSave();
        MuskBossController.ResetRun();
        MuskTweetCard.ResetRun();
        SessionComplete.ResetRun();
        CutsceneDirector.ResetRun();
        RunProfile.Reset();
    }

    GameObject Musk(Vector3 at)
    {
        // sloplike-act-one-single-boss: Musk is the Act-I gate boss; release him
        // (Act I's other quests done, spawn cutscene already played).
        var parts = new System.Collections.Generic.List<string>();
        foreach (var id in ActBossGate.RequiredQuests(1)) parts.Add(id + ":" + StoryStatus.Done + ":");
        RunProfile.Story.Merge(string.Join(";", parts));
        RunProfile.Story.Flags.Add(ActBossGate.SpawnFlag(1));
        var go = new GameObject(MuskBossController.BossName);
        go.tag = "Husk";
        go.transform.position = at;
        go.AddComponent<EnemyHealth>().SetTier(MuskBossController.MaxHP, LootTier.ActBoss);
        go.AddComponent<MuskBossController>();
        return go;
    }

    [UnityTest]
    public IEnumerator PhaseSequence_HumanIntro_ToRobot_ToCar()
    {
        var go = Musk(new Vector3(0f, 0f, 30f));
        var ctrl = go.GetComponent<MuskBossController>();
        var health = go.GetComponent<EnemyHealth>();
        Assert.AreEqual(MuskBossController.Phase.Human, ctrl.Current);
        ctrl.PlaySpawnIntro();
        Assert.AreEqual("musk.line.1d", ctrl.VoicelineKey);
        Assert.IsTrue(Loc.Has("musk.line.1d"));
        yield return null;
        ctrl.TransformToRobot();
        Assert.AreEqual(MuskBossController.Phase.Robot, ctrl.Current);
        Assert.AreEqual("musk.line.1e", ctrl.VoicelineKey);
        Assert.IsTrue(ctrl.FistUp, "1e gesture is fist-up");
        Assert.IsTrue(ctrl.BackGlowOn, "1e fires the back glow");
        // First hit anywhere in robot form: car transform plus flight tweet.
        health.TakeDamage(10);
        yield return null;
        yield return null;
        Assert.AreEqual(MuskBossController.Phase.Car, ctrl.Current);
        Assert.IsTrue(ctrl.CarFromHit);
        Assert.AreEqual("musk.line.1f", ctrl.VoicelineKey);
        Assert.AreEqual(1, MuskTweetCard.FlightShown);
        Assert.IsTrue(MuskTweetCard.FlightVisible);
        Assert.AreEqual(Loc.T("musk.tweet.flight"), MuskTweetCard.LastFlightText);
    }

    [UnityTest]
    public IEnumerator CollisionInRobot_DealsRam_TransformsToCar()
    {
        var go = Musk(new Vector3(0f, 0f, 30f));
        var ctrl = go.GetComponent<MuskBossController>();
        ctrl.PlaySpawnIntro();
        ctrl.TransformToRobot();
        DiabloTestFixture.TeleportHero(hero, new Vector3(0f, 1f, 30f));
        yield return null;
        ctrl.NotifyHeroContact(hero.transform);
        Assert.AreEqual(MuskBossController.Phase.Car, ctrl.Current);
        Assert.IsFalse(ctrl.CarFromHit, "contact path, not ranged hit");
        Assert.AreEqual("musk.line.1f", ctrl.VoicelineKey);
        Assert.AreEqual(1, MuskTweetCard.FlightShown);
        var replies = MuskTweetCard.FlightRetweets();
        Assert.AreEqual(3, replies.Length);
        Assert.AreNotEqual("X", MuskTweetCard.LogoGlyph, "own mark, no real X logo");
    }

    [UnityTest]
    public IEnumerator ChaseRams_Telemetry_ThenDeathCompletesActOne()
    {
        RunProfile.Act.Unlock(ActProgress.Kiln);
        var go = Musk(new Vector3(0f, 0f, 30f));
        var ctrl = go.GetComponent<MuskBossController>();
        ctrl.PlaySpawnIntro();
        ctrl.TransformToRobot();
        ctrl.TransformToCar(true);
        DiabloTestFixture.TeleportHero(hero, new Vector3(0f, 1f, 28f));
        // Chase: telegraph warns, then the car rams.
        ctrl.TickRam(Time.time, Time.deltaTime, hero.transform);
        yield return null;
        go.GetComponent<EnemyHealth>().TakeDamage(MuskBossController.MaxHP);
        yield return null;
        Assert.AreEqual(1, MuskBossController.Kills);
        Assert.AreEqual(1, MuskTweetCard.VictoryShown);
        Assert.IsTrue(MuskTweetCard.VictoryVisible);
        Assert.IsFalse(MuskTweetCard.FlightVisible, "victory dismisses the flight card");
        Assert.AreEqual(Loc.T("musk.tweet.victory"), MuskTweetCard.LastVictoryText);
        Assert.IsTrue(RunProfile.Act.ActOneComplete);
        Assert.IsTrue(SessionComplete.ActOneMode);
    }

    [UnityTest]
    public IEnumerator Catalog_MuskLines_DE_EN_Present()
    {
        Loc.Language = Loc.German;
        Assert.IsTrue(Loc.T("musk.line.1d").Length > 0);
        Assert.IsTrue(Loc.T("musk.tweet.reply.2").Length > 0);
        Loc.Language = Loc.English;
        Assert.IsTrue(Loc.T("musk.line.1d").Length > 0);
        Assert.IsTrue(Loc.T("musk.tweet.victory").Length > 0);
        Loc.Language = Loc.German;
        yield return null;
    }
}
