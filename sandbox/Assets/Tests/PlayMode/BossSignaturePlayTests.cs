using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

/// <summary>
/// sloplike-boss-signature-fights: the ten boss signatures, two per boss,
/// driven through their headless seams and resolved against a real hero
/// (damage through PlayerHealth, debuffs read by flask and movement).
/// </summary>
public class BossSignaturePlayTests
{
    GameObject hero;

    [SetUp]
    public void Setup()
    {
        RunProfile.Reset();
        BossController.ResetRun();
        MuskBossController.ResetRun();
        AltmanBossController.ResetRun();
        MaudeBossController.ResetRun();
        JensenBossController.ResetStatic();
        SignatureZone.ResetRun();
        HeroDebuffs.ResetRun();
        AccountDecoy.ResetRun();
        StoryBarks.ResetForTests();
        EnemyHealth.ResetRun();
        hero = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        hero.name = DiabloNetworkPlayer.HeroName;
        hero.transform.position = new Vector3(0f, 0f, 6f);
        hero.AddComponent<DiabloProgression>();
        hero.AddComponent<Equipment>();
        hero.AddComponent<Inventory>();
        hero.AddComponent<Wallet>();
        hero.AddComponent<PlayerHealth>();
    }

    [TearDown]
    public void TearDown()
    {
        foreach (var z in Object.FindObjectsOfType<SignatureZone>()) Object.DestroyImmediate(z.gameObject);
        foreach (var d in Object.FindObjectsOfType<AccountDecoy>()) Object.DestroyImmediate(d.gameObject);
        foreach (var e in Object.FindObjectsOfType<EnemyHealth>()) Object.DestroyImmediate(e.gameObject);
        DiabloTestFixture.CleanupTestScene(hero);
        if (SaveService.HasSave()) SaveService.DeleteSave();
        SignatureZone.ResetRun();
        HeroDebuffs.ResetRun();
        StoryBarks.ResetForTests();
        EnemyHealth.ResetRun();
        RunProfile.Reset();
    }

    static GameObject Boss(string name, int hp)
    {
        var go = new GameObject(name);
        go.tag = "Husk";
        go.transform.position = Vector3.zero;
        go.AddComponent<EnemyHealth>().SetTier(hp, LootTier.Boss);
        return go;
    }

    static SignatureZone[] Zones() => Object.FindObjectsOfType<SignatureZone>();

    float HeroHP() => hero.GetComponent<PlayerHealth>().CurrentHP;

    [UnityTest]
    public IEnumerator Abbot_BotGrind_ThirdSlamOpensAfkWindow_HitsLandHarder()
    {
        var abbot = Boss(BossController.BossName, BossController.BossMaxHP).AddComponent<BossController>();
        float now = Time.time;
        Assert.IsFalse(abbot.CountGrindSlam(now));
        Assert.IsFalse(abbot.CountGrindSlam(now));
        Assert.AreEqual(10, abbot.Filter(10, Vector3.zero), "no bonus outside the bot break");
        Assert.IsTrue(abbot.CountGrindSlam(now), "third slam ends the rotation");
        Assert.AreEqual(1, BossController.AfkWindows);
        Assert.IsTrue(abbot.Afk(Time.time));
        Assert.AreEqual(15, abbot.Filter(10, Vector3.zero));
        Assert.IsFalse(abbot.Afk(now + BossController.AfkSeconds + 0.01f));
        yield break;
    }

    [UnityTest]
    public IEnumerator Abbot_AccountSwap_TeleportsAndLeavesTwoDecoys()
    {
        var abbot = Boss(BossController.BossName, BossController.BossMaxHP).AddComponent<BossController>();
        abbot.EnterPhaseTwo();
        var before = abbot.transform.position;
        float now = Time.time;
        Assert.IsTrue(abbot.TickSwap(now, hero.transform));
        Assert.AreEqual(1, BossController.Swaps);
        Assert.AreEqual(2, AccountDecoy.Shown);
        Assert.AreEqual(BossController.SwapRadius, Vector3.Distance(before, abbot.transform.position), 0.01f);
        Assert.IsFalse(abbot.TickSwap(now + 1f, hero.transform), "one switch per interval");
        Assert.IsTrue(abbot.TickSwap(now + BossController.SwapInterval + 0.01f, hero.transform)); // float slack at large Time.time
        yield break;
    }

    [UnityTest]
    public IEnumerator Musk_PhaseOne_TweetSalvo_LandsAfterMarsPing()
    {
        var musk = Boss(MuskBossController.BossName, MuskBossController.MaxHP).AddComponent<MuskBossController>();
        musk.TransformToRobot();
        musk.TransformToCar(true);
        float now = Time.time;
        Assert.IsFalse(musk.TickTweets(now, 0.5f, hero.transform), "phase 2 posts no more tweets");
        Assert.IsTrue(musk.TickTweets(now, 0.9f, hero.transform));
        Assert.AreEqual(MuskBossController.TweetsPerSalvo, Zones().Length);
        float hp = HeroHP();
        foreach (var z in Zones()) Assert.IsFalse(z.Tick(now + MuskBossController.MarsPing - 0.05f, hero.transform));
        Assert.AreEqual(hp, HeroHP(), "nothing lands before the ping");
        foreach (var z in Zones()) z.Tick(now + MuskBossController.MarsPing + 0.01f, hero.transform);
        Assert.Less(HeroHP(), hp, "the middle card lands on the hero");
        Assert.AreEqual(1, SignatureZone.HeroHits);
        yield break;
    }

    [UnityTest]
    public IEnumerator Musk_PhaseOne_CarRamsStraight()
    {
        var musk = Boss(MuskBossController.BossName, MuskBossController.MaxHP).AddComponent<MuskBossController>();
        musk.TransformToRobot();
        musk.TransformToCar(true);
        hero.transform.position = new Vector3(0f, 0f, 10f);
        float now = Time.time;
        musk.TickRam(now, 0.02f, hero.transform, 0.9f);
        musk.TickRam(now + MuskBossController.CarTelegraph + 0.01f, 0.02f, hero.transform, 0.9f);
        hero.transform.position = new Vector3(40f, 0f, 40f);
        for (int i = 0; i < 200; i++) musk.TickRam(now + 1f + i * 0.02f, 0.02f, hero.transform, 0.9f);
        Assert.IsFalse(musk.FsdOff);
        Assert.AreEqual(0, MuskBossController.FsdDisengages, "FSD only takes over in phase 2");
        Assert.Less(Mathf.Abs(musk.transform.position.x), 0.01f, "the ram holds its lane");
        yield break;
    }

    [UnityTest]
    public IEnumerator Musk_PhaseTwo_FsdRam_DisengagesAndDriftsOffTheLane()
    {
        var musk = Boss(MuskBossController.BossName, MuskBossController.MaxHP).AddComponent<MuskBossController>();
        musk.TransformToRobot();
        musk.TransformToCar(true);
        hero.transform.position = new Vector3(0f, 0f, 10f);
        float now = Time.time;
        musk.TickRam(now, 0.02f, hero.transform, 0.5f);
        Assert.IsTrue(musk.PhaseTwo);
        musk.TickRam(now + MuskBossController.CarTelegraph + 0.01f, 0.02f, hero.transform);
        hero.transform.position = new Vector3(40f, 0f, 40f); // out of the lane: no contact
        for (int i = 0; i < 200 && !musk.FsdOff; i++)
            musk.TickRam(now + 1f + i * 0.02f, 0.02f, hero.transform);
        Assert.IsTrue(musk.FsdOff);
        Assert.AreEqual(1, MuskBossController.FsdDisengages);
        for (int i = 0; i < 200; i++) musk.TickRam(now + 5f + i * 0.02f, 0.02f, hero.transform);
        Assert.Greater(Mathf.Abs(musk.transform.position.x), 0.5f, "the car drifted off the promised lane");
        yield break;
    }

    [UnityTest]
    public IEnumerator Altman_GpuHoard_LocksTheFlask()
    {
        var altman = Boss(AltmanBossController.BossName, AltmanBossController.MaxHP).AddComponent<AltmanBossController>();
        altman.TransformToRam();
        float now = Time.time;
        altman.TickSignatures(now, 1f, hero.transform);
        Assert.AreEqual(1, AltmanBossController.Hoards);
        var zone = Zones()[0];
        Assert.IsTrue(zone.Tick(now + AltmanBossController.HoardWindup + 0.01f, hero.transform));
        Assert.IsTrue(HeroDebuffs.FlaskLocked(hero));
        Assert.IsFalse(HealingFlask.For(hero).TryDrink(), "the GPUs are hoarded, the flask stays shut");
        Assert.AreEqual(1, HeroDebuffs.FlaskRefused);
        yield break;
    }

    [UnityTest]
    public IEnumerator Altman_MemoryPillars_GrowHim_AndShrinkWhenBroken()
    {
        var go = Boss(AltmanBossController.BossName, AltmanBossController.MaxHP);
        var attack = go.AddComponent<EnemyAttack>();
        attack.damage = BalanceTable.LateBossMelee;
        var altman = go.AddComponent<AltmanBossController>();
        altman.TransformToRam();
        altman.TickSignatures(Time.time, 0.4f, null);
        Assert.AreEqual(1, AltmanBossController.PillarRaises);
        Assert.AreEqual(AltmanBossController.PillarCount, altman.LivePillars);
        Assert.AreEqual(1f + 3 * AltmanBossController.GrowthPerPillar, go.transform.localScale.x, 0.001f);
        Assert.AreEqual(BalanceTable.LateBossMelee + 3 * BalanceTable.AltmanPillarMeleeBonus, attack.damage);
        var pillar = GameObject.Find(AltmanBossController.PillarPrefix + "0").GetComponent<EnemyHealth>();
        pillar.TakeDamage(BalanceTable.AltmanPillarHP);
        yield return null;
        altman.TickSignatures(Time.time, 0.4f, null);
        Assert.AreEqual(2, altman.LivePillars);
        Assert.AreEqual(1f + 2 * AltmanBossController.GrowthPerPillar, go.transform.localScale.x, 0.001f);
        Assert.AreEqual(BalanceTable.LateBossMelee + 2 * BalanceTable.AltmanPillarMeleeBonus, attack.damage);
    }

    [UnityTest]
    public IEnumerator Maude_SlowField_SlowsWhileTheHeroStandsInIt()
    {
        var maude = Boss(MaudeBossController.BossName, MaudeBossController.MaxHP).AddComponent<MaudeBossController>();
        maude.TransformToBeast();
        float now = Time.time;
        Assert.IsTrue(maude.TickSignatures(now, 0.9f, hero.transform));
        Assert.AreEqual(1, MaudeBossController.SlowFields);
        Assert.AreEqual(SignatureEffect.Slow, SignatureZone.Last.effect);
        var zone = Zones()[0];
        zone.Tick(now + MaudeBossController.SlowWindup + 0.01f, hero.transform);
        Assert.AreEqual(MaudeBossController.SlowFactor, HeroDebuffs.MoveFactor(hero), 0.001f);
        Assert.IsFalse(maude.TickSignatures(now + 1f, 0.9f, hero.transform), "one field per interval");
        yield break;
    }

    [UnityTest]
    public IEnumerator Maude_SafetyWall_BelowHalf_RefusesSkills()
    {
        var maude = Boss(MaudeBossController.BossName, MaudeBossController.MaxHP).AddComponent<MaudeBossController>();
        maude.TransformToBeast();
        float now = Time.time;
        Assert.IsTrue(maude.TickSignatures(now, 0.4f, hero.transform));
        Assert.AreEqual(1, MaudeBossController.Walls);
        Assert.AreEqual(SignatureShape.Wall, SignatureZone.Last.shape);
        Assert.AreEqual(0, MaudeBossController.SlowFields, "below half the fields give way to walls");
        Zones()[0].Tick(now + MaudeBossController.WallWindup + 0.01f, hero.transform);
        Assert.IsTrue(HeroDebuffs.SkillsLocked(hero));
        yield break;
    }

    [UnityTest]
    public IEnumerator Jensen_KeynoteCone_WeakensWithEveryPoppedBackGpu()
    {
        var jensen = Boss(JensenBossController.BossName, JensenBossController.MaxHP).AddComponent<JensenBossController>();
        float now = Time.time;
        Assert.AreEqual(BalanceTable.JensenKeynoteDamage, jensen.KeynoteDamage);
        Assert.IsTrue(jensen.TickSignatures(now, hero.transform));
        Assert.AreEqual(SignatureShape.Cone, SignatureZone.Last.shape);
        var behind = jensen.transform.position - jensen.transform.forward * 2f;
        for (int i = 0; i < JensenBossController.BackHitsPerGpu; i++) jensen.Filter(5, behind);
        Assert.AreEqual(2, jensen.GpusLeft);
        Assert.AreEqual(Mathf.CeilToInt(BalanceTable.JensenKeynoteDamage * 2f / JensenBossController.GpuCount), jensen.KeynoteDamage);
        Assert.Less(jensen.KeynoteDamage, BalanceTable.JensenKeynoteDamage, "one GPU down, a weaker keynote");
        jensen.Filter(5, jensen.transform.position + jensen.transform.forward * 2f);
        Assert.AreEqual(2, jensen.GpusLeft, "frontal hits leave the GPUs running");
        for (int i = 0; i < 2 * JensenBossController.BackHitsPerGpu; i++) jensen.Filter(5, behind);
        Assert.AreEqual(0, jensen.GpusLeft);
        Assert.IsFalse(jensen.TickSignatures(now + JensenBossController.KeynoteInterval + 0.01f, hero.transform),
            "no GPUs, no keynote");
        yield break;
    }

    [UnityTest]
    public IEnumerator Jensen_RampPulse_GrowsWithHitsTaken_AndCoolsDown()
    {
        var jensen = Boss(JensenBossController.BossName, JensenBossController.MaxHP).AddComponent<JensenBossController>();
        Assert.IsTrue(jensen.CheckTransform(0.4f));
        for (int i = 0; i < 12; i++) jensen.Filter(5, jensen.transform.position + Vector3.forward);
        Assert.AreEqual(BalanceTable.JensenRampBase + 12 / JensenBossController.RampHitsPerPoint, jensen.RampDamage);
        float now = Time.time;
        float hp = HeroHP();
        Assert.IsTrue(jensen.TickSignatures(now, hero.transform));
        Assert.AreEqual(1, JensenBossController.RampPulses);
        Assert.AreEqual(0, jensen.HeatGlow, "bought, shipped, cooled down");
        hero.transform.position = new Vector3(0f, 0f, 2f);
        Zones()[0].Tick(now + JensenBossController.RampWindup + 0.01f, hero.transform);
        Assert.Less(HeroHP(), hp);
        for (int i = 0; i < 200; i++) jensen.Filter(5, jensen.transform.position + Vector3.forward);
        Assert.AreEqual(BalanceTable.JensenRampCap, jensen.RampDamage, "the ramp is capped");
        yield break;
    }
}
