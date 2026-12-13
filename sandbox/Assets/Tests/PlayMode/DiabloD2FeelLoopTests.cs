using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

/// <summary>D2 combat feel end-to-end (headless): knockback, retaliation,
/// death-respawn, target bar, step-in, sounded swings.</summary>
public class DiabloD2FeelLoopTests
{
    GameObject player;
    DiabloClickController controller;
    DiabloMelee melee;
    Equipment equipment;
    PlayerHealth health;

    [SetUp]
    public void Setup()
    {
        DiabloJuice.ForceCrit = false; // exact-damage asserts: no random crits
        ToyTrigger.ResetRun();
        EnemyHealth.ResetRun();
        DiabloMelee.ResetRun();
        DiabloAudio.ResetRun();

        player = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        player.name = "Player";
        player.transform.position = new Vector3(0f, 1.05f, 0f);
        player.AddComponent<CharacterController>();
        controller = player.AddComponent<DiabloClickController>();
        melee = player.AddComponent<DiabloMelee>();
        melee.cooldown = 0f;
        equipment = player.AddComponent<Equipment>();
        equipment.Equip(ItemDatabase.CreateStarterSword());
        health = player.AddComponent<PlayerHealth>();
    }

    [TearDown]
    public void TearDown()
    {
        foreach (var loot in GameObject.FindObjectsOfType<LootDrop>())
            if (loot != null) Object.DestroyImmediate(loot.gameObject);
        foreach (var orb in GameObject.FindObjectsOfType<ToyTrigger>())
            if (orb.gameObject.name.StartsWith("DiabloOrb_"))
                Object.DestroyImmediate(orb.gameObject);
        foreach (var husk in GameObject.FindGameObjectsWithTag("Husk"))
            Object.DestroyImmediate(husk);
        var bar = GameObject.Find("DTargetBar");
        if (bar != null) Object.DestroyImmediate(bar);
        if (player != null) Object.DestroyImmediate(player);
        var globeGo = GameObject.Find("DLifeGlobe");
        if (globeGo != null) Object.DestroyImmediate(globeGo);
        PlayerHealth.LastDeathTime = float.NegativeInfinity;
        ToyTrigger.ResetRun();
        EnemyHealth.ResetRun();
        DiabloMelee.ResetRun();
        DiabloAudio.ResetRun();
    }

    static GameObject SpawnHusk(Vector3 pos, int hp = 3, LootTier tier = LootTier.Normal)
    {
        var husk = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        husk.name = "TestHusk";
        husk.tag = "Husk";
        husk.transform.position = pos;
        husk.AddComponent<EnemyHealth>().SetTier(hp, tier);
        return husk;
    }

    [UnityTest]
    public IEnumerator Strike_KnocksBackEliteAndSounds()
    {
        var husk = SpawnHusk(new Vector3(0f, 1f, 1.5f), 15, LootTier.Elite);
        Vector3 before = husk.transform.position;
        controller.SetAimPoint(new Vector3(0f, 0f, 10f));
        Assert.IsTrue(controller.Strike(), "Strike into the arc must hit.");
        yield return DiabloTestFixture.WaitLanding(controller);
        Assert.IsTrue(husk != null, "Elite (15 HP) must survive one starter strike.");
        Assert.AreEqual(DiabloMelee.KnockbackElite,
            Vector3.Distance(before, husk.transform.position), 0.05f,
            "Hit must shove the elite 0.5 m.");
        Assert.Greater(DiabloAudio.soundedSwings, 0, "Swing must whoosh.");
        Assert.Greater(DiabloAudio.soundedHits, 0, "Hit must thump.");
        Assert.AreSame(husk, DiabloMelee.LastStruck, "Last struck must be the hit husk.");
    }

    [UnityTest]
    public IEnumerator Kill_SoundsDeath()
    {
        var husk = SpawnHusk(new Vector3(0f, 1f, 1.5f));
        controller.SetAimPoint(new Vector3(0f, 0f, 10f));
        Assert.IsTrue(controller.Strike(), "Strike into the arc must hit.");
        yield return DiabloTestFixture.WaitLanding(controller);
        Assert.IsTrue(husk == null, "Starter strike (3 dmg) must kill the 3 HP husk.");
        Assert.Greater(DiabloAudio.soundedDeaths, 0, "Kill must rattle.");
    }

    [UnityTest]
    public IEnumerator Retaliation_HurtsHero()
    {
        var husk = SpawnHusk(new Vector3(0f, 1f, 1.2f));
        husk.AddComponent<EnemyAttack>(); // default damage 1
        float maxHP = health.MaxHP;
        Assert.AreEqual(maxHP, health.CurrentHP);
        float waited = 0f;
        while (health.CurrentHP >= maxHP && waited < 4f)
        {
            yield return null;
            waited += Time.deltaTime;
        }
        Assert.Less(health.CurrentHP, maxHP, "Husk must strike back inside its range.");
    }

    [UnityTest]
    public IEnumerator Approach_ClosesDistanceAndStops()
    {
        var huskObj = SpawnHusk(new Vector3(0f, 1f, 6f));
        huskObj.AddComponent<EnemyAttack>();
        float waited = 0f;
        while (Planar(player.transform.position, huskObj.transform.position) > 5f && waited < 8f)
        {
            yield return null;
            waited += Time.deltaTime;
        }
        float closed = Planar(player.transform.position, huskObj.transform.position);
        Assert.Less(closed, 5f, "Husk must shuffle toward the hero.");
        waited = 0f;
        while (waited < 4f)
        {
            yield return null;
            waited += Time.deltaTime;
        }
        float held = Planar(player.transform.position, huskObj.transform.position);
        Assert.GreaterOrEqual(held, 1f, "Husk must stop at striking distance, not overlap the hero.");
    }

    static float Planar(Vector3 a, Vector3 b)
    {
        var d = a - b;
        d.y = 0f;
        return d.magnitude;
    }

    [UnityTest]
    public IEnumerator Death_RespawnsAtCamp()
    {
        var husk = SpawnHusk(new Vector3(0f, 1f, 1.2f), 15, LootTier.Elite);
        var atk = husk.AddComponent<EnemyAttack>();
        atk.damage = 2;
        health.TakeDamage(health.MaxHP - 2f); // one strike from death
        float waited = 0f;
        bool respawned = false;
        while (waited < 12f && !respawned)
        {
            yield return null;
            waited += Time.deltaTime;
            respawned = health.CurrentHP >= health.MaxHP
                && Vector3.Distance(player.transform.position, new Vector3(0f, 0.1f, 11f)) < 0.6f;
        }
        Assert.IsTrue(respawned, "Death must respawn the hero at the camp with full HP.");
    }

    [UnityTest]
    public IEnumerator LifeGlobe_DrainsAndAnnouncesDeath()
    {
        yield return null;
        var globe = DiabloLifeGlobe.Instance;
        Assert.IsNotNull(globe, "First hero must bring up the life globe.");
        Assert.AreEqual(1f, globe.TestFillAmount, 0.001f, "Full HP fills the globe.");
        health.TakeDamage(health.MaxHP * 0.5f);
        yield return new WaitForSecondsRealtime(BarGlide.GlideSeconds + 0.1f); // the globe glides (sloplike-feel-polish)
        Assert.AreEqual(0.5f, globe.TestFillAmount, 0.001f, "Globe drains with HP.");
        Assert.IsFalse(globe.TestDeathNoticeShown);
        health.DieAndRespawn();
        yield return new WaitForSecondsRealtime(BarGlide.GlideSeconds + 0.1f);
        Assert.IsTrue(globe.TestDeathNoticeShown, "Respawn must say the hero died.");
        Assert.AreEqual(1f, globe.TestFillAmount, 0.001f, "Respawn refills the globe.");
    }

    [Test]
    public void HeroSurvivesSeveralHuskStrikes()
    {
        Assert.GreaterOrEqual(health.MaxHP / 2f, 5f,
            "Base hero must take at least 5 elite strikes (was 3 HP: died in 2-3 hits).");
    }

    [UnityTest]
    public IEnumerator TargetBar_ShowsStruckHusk()
    {
        var barGo = new GameObject("DTargetBar");
        var bar = barGo.AddComponent<DiabloTargetBar>();
        var husk = SpawnHusk(new Vector3(0f, 1f, 1.5f), 6, LootTier.Normal);
        controller.SetAimPoint(new Vector3(0f, 0f, 10f));
        Assert.IsTrue(controller.Strike(), "Strike must hit (3 of 6 HP).");
        yield return DiabloTestFixture.WaitLanding(controller);
        yield return null;
        Assert.AreEqual(0.5f, husk.GetComponent<EnemyHealth>().HPFraction(), 0.01f);
        Assert.AreEqual(0.5f, bar.TestFillAmount, 0.01f, "Bar must mirror husk HP.");
        Object.DestroyImmediate(husk);
    }

    [UnityTest]
    public IEnumerator Strike_HopsTowardCursorEvenOnWhiff()
    {
        controller.SetAimPoint(new Vector3(0f, 0f, 10f));
        Vector3 before = player.transform.position;
        Assert.IsFalse(controller.Strike(), "Empty landing circle must whiff.");
        yield return DiabloTestFixture.WaitLanding(controller);
        var hop = Vector3.ProjectOnPlane(player.transform.position - before, Vector3.up);
        Assert.AreEqual(DiabloMelee.LeapDistance, hop.magnitude, 0.15f,
            "Leap slam: every swing hops toward the cursor, whiffs included.");
        Assert.Greater(hop.z, 0f, "Hop goes toward the cursor.");
    }
}
