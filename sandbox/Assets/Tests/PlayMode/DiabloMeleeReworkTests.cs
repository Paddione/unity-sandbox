using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UI;

/// <summary>Sloplike melee rework (LMB leap slam, RMB outreach
/// thrust, Shift block + reflect, visible target bar).</summary>
public class DiabloMeleeReworkTests
{
    GameObject player;
    DiabloClickController controller;
    DiabloMelee melee;
    DiabloBlock block;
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
        DiabloProjectile.ResetRun();

        player = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        player.name = "Player";
        player.transform.position = new Vector3(0f, 1.05f, 0f);
        player.AddComponent<CharacterController>();
        controller = player.AddComponent<DiabloClickController>();
        melee = player.AddComponent<DiabloMelee>();
        melee.cooldown = 0f;
        block = player.GetComponent<DiabloBlock>();
        equipment = player.AddComponent<Equipment>();
        equipment.Equip(ItemDatabase.CreateStarterSword());
        health = player.AddComponent<PlayerHealth>();
    }

    [TearDown]
    public void TearDown()
    {
        foreach (var loot in GameObject.FindObjectsByType<LootDrop>(FindObjectsSortMode.None))
            if (loot != null) Object.DestroyImmediate(loot.gameObject);
        foreach (var orb in GameObject.FindObjectsByType<ToyTrigger>(FindObjectsSortMode.None))
            if (orb.gameObject.name.StartsWith("DiabloOrb_"))
                Object.DestroyImmediate(orb.gameObject);
        foreach (var husk in GameObject.FindGameObjectsWithTag("Husk"))
            Object.DestroyImmediate(husk);
        foreach (var proj in GameObject.FindObjectsByType<DiabloProjectile>(FindObjectsSortMode.None))
            if (proj != null) Object.DestroyImmediate(proj.gameObject);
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
        DiabloProjectile.ResetRun();
    }

    static GameObject SpawnHusk(Vector3 pos, int hp = 6, LootTier tier = LootTier.Normal)
    {
        var husk = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        husk.name = "TestHusk";
        husk.tag = "Husk";
        husk.transform.position = pos;
        husk.AddComponent<EnemyHealth>().SetTier(hp, tier);
        return husk;
    }

    [UnityTest]
    public IEnumerator LeapSlam_HopsTowardCursorOnAnArc()
    {
        controller.SetAimPoint(new Vector3(3f, 0f, 3f));
        Vector3 before = player.transform.position;
        Assert.IsFalse(controller.Strike(), "No husk: the hop still happens, the slam whiffs.");
        Assert.IsTrue(controller.IsLeaping);
        float peak = 0f;
        float realDeadline = Time.realtimeSinceStartup + 5f;
        while (controller.IsLeaping && Time.realtimeSinceStartup < realDeadline)
        {
            yield return null;
            peak = Mathf.Max(peak, player.transform.position.y - before.y);
        }
        Assert.IsFalse(controller.IsLeaping, "Hop must land within its airtime.");
        Vector3 hop = Vector3.ProjectOnPlane(player.transform.position - before, Vector3.up);
        Assert.AreEqual(DiabloMelee.LeapDistance, hop.magnitude, 0.15f, "Hop covers the 2 m leap.");
        Assert.Greater(Vector3.Dot(hop.normalized, new Vector3(1f, 0f, 1f).normalized), 0.99f,
            "Hop follows the cursor direction.");
        Assert.Greater(peak, 0.1f, "Hop leaves the ground on an arc.");
    }

    [UnityTest]
    public IEnumerator LeapSlam_ShortCursorClampsHop()
    {
        controller.SetAimPoint(new Vector3(0f, 0f, 0.8f));
        Vector3 before = player.transform.position;
        controller.Strike();
        yield return DiabloTestFixture.WaitLanding(controller);
        Vector3 hop = Vector3.ProjectOnPlane(player.transform.position - before, Vector3.up);
        Assert.AreEqual(0.8f, hop.magnitude, 0.1f, "Hop never overshoots the cursor.");
    }

    [UnityTest]
    public IEnumerator LeapSlam_HitsEveryHuskAroundLandingPoint()
    {
        // Landing at z = 2: husks ahead, beside and behind the landing point.
        controller.SetAimPoint(new Vector3(0f, 0f, 10f));
        var ahead = SpawnHusk(new Vector3(0f, 1f, 3.8f));
        var side = SpawnHusk(new Vector3(1.8f, 1f, 2f));
        var behind = SpawnHusk(new Vector3(0f, 1f, 0.3f));                // 1.7 m behind the landing point
        var outside = SpawnHusk(new Vector3(0f, 1f, 5f));               // 3 m past it
        foreach (var h in new[] { ahead, side, behind, outside })
            h.GetComponent<Collider>().enabled = false; // keep the hop path clear
        Assert.IsTrue(controller.Strike(), "Husks inside the landing circle: predicted hit.");
        Assert.AreEqual(1f, ahead.GetComponent<EnemyHealth>().HPFraction(), 0.001f,
            "Damage waits for the landing.");
        yield return DiabloTestFixture.WaitLanding(controller);
        Assert.AreEqual(0.5f, ahead.GetComponent<EnemyHealth>().HPFraction(), 0.01f, "Husk ahead is hit.");
        Assert.AreEqual(0.5f, side.GetComponent<EnemyHealth>().HPFraction(), 0.01f, "Husk beside is hit.");
        Assert.AreEqual(0.5f, behind.GetComponent<EnemyHealth>().HPFraction(), 0.01f,
            "Husk behind the landing point is hit (full circle).");
        Assert.AreEqual(1f, outside.GetComponent<EnemyHealth>().HPFraction(), 0.001f,
            "Husk outside the 2.2 m circle is spared.");
        Assert.AreEqual(DiabloMelee.SlamHalfAngle, MeleeConeVfx.LastConeHalfAngle, 0.0001f,
            "Landing paints the full slam circle.");
        Assert.IsTrue(MeleeConeVfx.LastConeLanded);
    }

    [UnityTest]
    public IEnumerator LeapSlam_KnocksHusksAwayFromLandingPoint()
    {
        controller.SetAimPoint(new Vector3(0f, 0f, 10f));
        var normal = SpawnHusk(new Vector3(1f, 1f, 2f), 30);
        var elite = SpawnHusk(new Vector3(-1f, 1f, 2f), 30, LootTier.Elite);
        normal.GetComponent<Collider>().enabled = false;
        elite.GetComponent<Collider>().enabled = false;
        Vector3 n0 = normal.transform.position, e0 = elite.transform.position;
        controller.Strike();
        yield return DiabloTestFixture.WaitLanding(controller);
        Vector3 land = player.transform.position;
        Assert.AreEqual(DiabloMelee.KnockbackNormal, Vector3.Distance(n0, normal.transform.position), 0.05f,
            "Normal husk flies 1.5 m.");
        Assert.AreEqual(DiabloMelee.KnockbackElite, Vector3.Distance(e0, elite.transform.position), 0.05f,
            "Elite husk slides 0.5 m.");
        Vector3 nDir = Vector3.ProjectOnPlane(normal.transform.position - n0, Vector3.up).normalized;
        Vector3 away = Vector3.ProjectOnPlane(n0 - land, Vector3.up).normalized;
        Assert.Greater(Vector3.Dot(nDir, away), 0.95f, "Knockback points radially away from the landing point.");
        Assert.Less(Vector3.Dot(Vector3.ProjectOnPlane(elite.transform.position - e0, Vector3.up).normalized,
            Vector3.right), -0.9f, "Elite on the left is pushed left.");
    }

    [UnityTest]
    public IEnumerator LeapSlam_BlockedWhileBlocking()
    {
        controller.SetAimPoint(new Vector3(0f, 0f, 10f));
        block.Held = true;
        Vector3 before = player.transform.position;
        Assert.IsFalse(controller.Strike(), "Blocking locks the swing.");
        Assert.IsFalse(controller.IsLeaping, "Blocking hero never hops.");
        yield return null;
        var drift = Vector3.ProjectOnPlane(player.transform.position - before, Vector3.up);
        Assert.AreEqual(0f, drift.magnitude, 0.001f);
    }

    [UnityTest]
    public IEnumerator Thrust_OutreachesHuskMelee()
    {
        var husk = SpawnHusk(new Vector3(0f, 1f, 3f));
        controller.SetAimPoint(new Vector3(0f, 0f, 10f));
        Vector3 before = player.transform.position;
        Assert.IsTrue(controller.Thrust(), "Thrust must reach 3 m.");
        yield return null;
        Assert.Less(husk.GetComponent<EnemyHealth>().HPFraction(), 1f,
            "Thrust damages past husk melee range (2.0 m).");
        // The fixture has no floor, so the controller can fall during the yielded frame.
        var displacement = Vector3.ProjectOnPlane(player.transform.position - before, Vector3.up);
        Assert.AreEqual(0f, displacement.magnitude, 0.001f, "Thrust must not advance the hero.");
        Object.DestroyImmediate(husk);
    }

    [Test]
    public void Block_HalvesFrontalDamage_FullFromBehind()
    {
        controller.SetAimPoint(new Vector3(0f, 0f, 10f));
        block.Held = true;
        float max = health.MaxHP;
        Assert.GreaterOrEqual(max, 8f, "Precondition: hero must take two 4-dmg hits.");
        health.TakeDamage(4f, player.transform.position + new Vector3(0f, 0f, 2f));
        Assert.AreEqual(max - 2f, health.CurrentHP, 0.001f, "Frontal hit is halved.");
        health.TakeDamage(4f, player.transform.position + new Vector3(0f, 0f, -2f));
        Assert.AreEqual(max - 6f, health.CurrentHP, 0.001f, "Hit from behind lands full.");
    }

    [Test]
    public void Block_ReleasedTakesFullDamage()
    {
        controller.SetAimPoint(new Vector3(0f, 0f, 10f));
        block.Held = false;
        float max = health.MaxHP;
        health.TakeDamage(4f, player.transform.position + new Vector3(0f, 0f, 2f));
        Assert.AreEqual(max - 4f, health.CurrentHP, 0.001f, "Released block takes full damage.");
    }

    [UnityTest]
    public IEnumerator Block_ReflectsHostileProjectile()
    {
        controller.SetAimPoint(new Vector3(0f, 0f, -10f));
        block.Held = true;
        var husk = SpawnHusk(new Vector3(0f, 1f, -8f));
        float hpBefore = health.CurrentHP;
        var p = DiabloProjectile.Spawn(DiabloSkills.Skill.Fireball, new Vector3(0f, 1.2f, -4f),
            Vector3.forward, null, RangedCaster.ShotDamage, 12f, 20f, 0f, hostile: true);
        int guard = 0;
        while (p != null && p.hostile && guard++ < 200) p.Step(0.02f);
        Assert.IsNotNull(p, "Projectile survives the block (reflected, not impacted).");
        Assert.IsFalse(p.hostile, "Blocked projectile turns friendly.");
        Assert.AreEqual(0, DiabloProjectile.HeroHits, "Blocked projectile never hits the hero.");
        Assert.AreEqual(hpBefore, health.CurrentHP, 0.001f, "Hero takes no damage on reflect.");
        for (int i = 0; i < 400 && p != null; i++) p.Step(0.02f);
        Assert.Less(husk.GetComponent<EnemyHealth>().HPFraction(), 1f,
            "Reflected projectile damages the husk it flies back into.");
        yield return null;
    }

    [UnityTest]
    public IEnumerator TargetBar_HasSpriteAndMirrorsDamage()
    {
        var barGo = new GameObject("DTargetBar");
        var bar = barGo.AddComponent<DiabloTargetBar>();
        var fillImg = GameObject.Find("BarFill").GetComponent<Image>();
        Assert.IsNotNull(fillImg.sprite, "Bar fill needs a sprite or fillAmount never renders.");
        var husk = SpawnHusk(new Vector3(0f, 1f, 1.5f));
        controller.SetAimPoint(new Vector3(0f, 0f, 10f));
        Assert.IsTrue(controller.Strike(), "Strike must hit (3 of 6 HP).");
        yield return DiabloTestFixture.WaitLanding(controller);
        yield return null;
        Assert.AreEqual(0.5f, husk.GetComponent<EnemyHealth>().HPFraction(), 0.01f);
        Assert.AreEqual(0.5f, bar.TestFillAmount, 0.01f, "Bar mirrors husk HP.");
        Assert.AreEqual(bar.TestFillAmount, fillImg.fillAmount, 0.001f);
        Object.DestroyImmediate(husk);
    }
}
