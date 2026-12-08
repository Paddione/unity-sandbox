using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

/// <summary>
/// sloplike-enemy-variety, criterion 2: core behaviour of the new roles
/// (Springer, Flickerin, Rufer) and the elite affixes, solo authority.
/// </summary>
public class EnemyVarietyPlayTests
{
    GameObject hero;
    readonly System.Collections.Generic.List<GameObject> spawned = new System.Collections.Generic.List<GameObject>();

    [SetUp]
    public void Setup()
    {
        RunProfile.Reset();
        EnemyHealth.ResetRun();
        AttackTelegraph.ResetRun();
        Leaper.ResetRun();
        Mender.ResetRun();
        Summoner.ResetRun();
        EliteAffix.ResetRun();
        PlayerHealth.EvadedHits = 0;
        hero = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        hero.name = DiabloNetworkPlayer.HeroName;
        hero.transform.position = new Vector3(0f, 1f, 0f);
        hero.AddComponent<CharacterController>();
        hero.AddComponent<PlayerHealth>();
    }

    [TearDown]
    public void TearDown()
    {
        foreach (var g in spawned) if (g != null) Object.DestroyImmediate(g);
        spawned.Clear();
        foreach (var e in Object.FindObjectsByType<EnemyHealth>(FindObjectsSortMode.None))
            if (e.name.StartsWith(Summoner.MinionPrefix)) Object.DestroyImmediate(e.gameObject);
        foreach (var b in Object.FindObjectsByType<AffixBlast>(FindObjectsSortMode.None)) Object.DestroyImmediate(b.gameObject);
        DiabloTestFixture.CleanupTestScene(hero);
        AttackTelegraph.ResetRun();
        EnemyHealth.ResetRun();
        PlayerHealth.EvadedHits = 0;
        RunProfile.Reset();
    }

    GameObject Body(string name, Vector3 at, int hp, LootTier tier = LootTier.Normal)
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        go.name = name;
        go.tag = "Husk";
        go.transform.position = at;
        go.AddComponent<EnemyHealth>().SetTier(hp, tier);
        spawned.Add(go);
        return go;
    }

    [UnityTest]
    public IEnumerator Leaper_MarksTheLandingThenLandsOnTheHero()
    {
        var hp = hero.GetComponent<PlayerHealth>();
        float full = hp.CurrentHP;
        var leaper = Body("Husk_leap", new Vector3(6f, 1f, 0f), 10).AddComponent<Leaper>();
        yield return DiabloTestFixture.WaitSeconds(0.2f);
        Assert.AreEqual(Leaper.State.Telegraph, leaper.Current);
        Assert.AreEqual(Leaper.LandRadius, AttackTelegraph.LastRadius, 0.001f, "landing ring shows the blast");
        Assert.AreEqual(Leaper.Telegraph, AttackTelegraph.LastDuration, 0.001f);
        yield return DiabloTestFixture.WaitSeconds(Leaper.Telegraph + Leaper.Airtime + 0.1f);
        Assert.AreEqual(1, Leaper.Leaps);
        var d = leaper.transform.position - hero.transform.position;
        d.y = 0f;
        Assert.Less(d.magnitude, 0.5f, "landed on the marked spot");
        Assert.Less(hp.CurrentHP, full, "the landing hits");
        Assert.AreEqual(1, Leaper.HeroHits);
    }

    [UnityTest]
    public IEnumerator Leaper_LandingIsEvadedByADash()
    {
        var hp = hero.GetComponent<PlayerHealth>();
        float full = hp.CurrentHP;
        Body("Husk_leap", new Vector3(6f, 1f, 0f), 10).AddComponent<Leaper>();
        yield return DiabloTestFixture.WaitSeconds(0.2f);
        hp.EvadeFor(Leaper.Telegraph + Leaper.Airtime + 0.3f);
        yield return DiabloTestFixture.WaitSeconds(Leaper.Telegraph + Leaper.Airtime + 0.1f);
        Assert.AreEqual(full, hp.CurrentHP, 0.001f);
        Assert.AreEqual(0, Leaper.HeroHits);
    }

    [UnityTest]
    public IEnumerator Mender_HealsTheMostWoundedAlly()
    {
        var hurt = Body("Husk_hurt", new Vector3(8f, 1f, 3f), 20);
        var health = hurt.GetComponent<EnemyHealth>();
        health.TakeDamage(12);
        var light = Body("Husk_light", new Vector3(8f, 1f, -3f), 20);
        light.GetComponent<EnemyHealth>().TakeDamage(2);
        var mender = Body("Husk_mend", new Vector3(8.5f, 1f, 0f), 10).AddComponent<Mender>();
        yield return DiabloTestFixture.WaitSeconds(0.1f);
        Assert.IsTrue(mender.Channeling);
        Assert.AreSame(health, mender.Patient, "most wounded first");
        Assert.AreEqual(AttackTelegraph.Tint.Mend, AttackTelegraph.LastTint);
        yield return DiabloTestFixture.WaitSeconds(Mender.Channel + 0.1f);
        Assert.AreEqual(1, Mender.Heals);
        Assert.AreEqual(8 + Mathf.RoundToInt(20 * Mender.HealFraction), health.CurrentHP);
    }

    [UnityTest]
    public IEnumerator Summoner_RaisesMinionsThatCrumbleWithIt()
    {
        var caller = Body("Husk_call", new Vector3(8f, 1f, 0f), 10);
        var summoner = caller.AddComponent<Summoner>();
        yield return DiabloTestFixture.WaitSeconds(0.1f);
        Assert.IsTrue(summoner.Calling);
        Assert.AreEqual(AttackTelegraph.Tint.Summon, AttackTelegraph.LastTint);
        yield return DiabloTestFixture.WaitSeconds(Summoner.Telegraph + 0.1f);
        Assert.AreEqual(1, Summoner.Summons);
        Assert.AreEqual(1, summoner.LiveMinions);
        var minion = GameObject.Find(Summoner.MinionPrefix + "1");
        Assert.IsNotNull(minion);
        Assert.IsNotNull(minion.GetComponent<EnemyAttack>(), "minions fight like husks");
        caller.GetComponent<EnemyHealth>().TakeDamage(100);
        yield return null;
        Assert.IsTrue(minion == null || minion.GetComponent<EnemyHealth>().IsDead, "minion crumbles with its caller");
    }

    [UnityTest]
    public IEnumerator Affixes_ArmorBlastAndSpeed()
    {
        var armored = Body("Husk_armor", new Vector3(30f, 1f, 0f), 30, LootTier.Elite);
        armored.AddComponent<EliteAffix>().kind = EliteAffix.Kind.Armored;
        armored.GetComponent<EnemyHealth>().TakeDamage(5, false, Vector3.zero);
        Assert.AreEqual(27, armored.GetComponent<EnemyHealth>().CurrentHP, "armor keeps 60 %");

        var swift = Body("Husk_swift", new Vector3(30f, 1f, 6f), 10, LootTier.Elite);
        swift.AddComponent<EnemyAttack>();
        swift.AddComponent<EliteAffix>().kind = EliteAffix.Kind.Swift;
        yield return null;
        Assert.AreEqual(EliteAffix.SwiftSpeed, swift.GetComponent<EnemyAttack>().speedScale, 0.001f);

        var hp = hero.GetComponent<PlayerHealth>();
        float full = hp.CurrentHP;
        var volatileElite = Body("Husk_volatile", new Vector3(1.5f, 1f, 0f), 3, LootTier.Elite);
        volatileElite.AddComponent<EliteAffix>().kind = EliteAffix.Kind.Volatile;
        volatileElite.GetComponent<EnemyHealth>().TakeDamage(10);
        Assert.AreEqual(1, EliteAffix.Blasts);
        Assert.AreEqual(EliteAffix.BlastRadius, AttackTelegraph.LastRadius, 0.001f, "blast is telegraphed");
        Assert.AreEqual(full, hp.CurrentHP, 0.001f, "not before the ring fills");
        yield return DiabloTestFixture.WaitSeconds(EliteAffix.BlastDelay + 0.15f);
        Assert.Less(hp.CurrentHP, full, "blast lands");
        Assert.AreEqual(1, EliteAffix.BlastHits);
    }
}
