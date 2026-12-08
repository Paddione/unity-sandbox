using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

/// <summary>
/// sloplike-combat-feel: husk wind-ups paint a filling ground ring, enemy
/// hits pause the struck enemy (solo/host and the client mirror path), and
/// a dash's I-frames swallow a hit with "Ausgewichen" instead of hurt feedback.
/// </summary>
public class CombatFeelPlayTests
{
    GameObject hero;
    GameObject enemy;

    [SetUp]
    public void Setup()
    {
        DiabloJuice.ForceCrit = false;
        RunProfile.Reset();
        EnemyHealth.ResetRun();
        AttackTelegraph.ResetRun();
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
        if (enemy != null) Object.DestroyImmediate(enemy);
        DiabloTestFixture.CleanupTestScene(hero);
        AttackTelegraph.ResetRun();
        EnemyHealth.ResetRun();
        PlayerHealth.EvadedHits = 0;
        RunProfile.Reset();
    }

    GameObject Husk(Vector3 at)
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        go.name = "Husk_test";
        go.tag = "Husk";
        go.transform.position = at;
        go.AddComponent<EnemyHealth>().SetTier(20, LootTier.Normal);
        go.AddComponent<EnemyAttack>().damage = 1;
        return go;
    }

    [UnityTest]
    public IEnumerator HuskWindup_PaintsAFillingRingForTheWholeWindup()
    {
        enemy = Husk(new Vector3(1.5f, 1f, 0f));
        yield return DiabloTestFixture.WaitSeconds(0.15f);
        Assert.GreaterOrEqual(AttackTelegraph.RingsShown, 1, "wind-up shows a ring");
        Assert.AreEqual(EnemyAttack.Windup, AttackTelegraph.LastDuration, 0.0001f, "ring lasts the wind-up");
        Assert.AreEqual(EnemyAttack.Range, AttackTelegraph.LastRadius, 0.0001f, "ring shows the reach");
        Assert.Greater(AttackTelegraph.ActiveMarkers, 0, "marker is on screen");
        yield return DiabloTestFixture.WaitSeconds(EnemyAttack.Windup + 0.2f);
        Assert.Less(hero.GetComponent<PlayerHealth>().CurrentHP, hero.GetComponent<PlayerHealth>().MaxHP, "the telegraphed strike lands");
    }

    [UnityTest]
    public IEnumerator EnemyHit_PausesAndPunchesOnlyTheStruckEnemy()
    {
        enemy = Husk(new Vector3(30f, 1f, 0f));
        var health = enemy.GetComponent<EnemyHealth>();
        var scale = enemy.transform.localScale;
        health.TakeDamage(1);
        Assert.AreEqual(1, EnemyHealth.HitReactions);
        Assert.IsTrue(health.InHitPause);
        Assert.Greater(enemy.transform.localScale.x, scale.x, "scale punch");
        Assert.AreEqual(1f, Time.timeScale, "no global time stop (co-op safe)");
        yield return DiabloTestFixture.WaitSeconds(EnemyHealth.HitPauseSeconds + 0.1f);
        Assert.IsFalse(health.InHitPause);
        Assert.AreEqual(scale, enemy.transform.localScale, "scale restored");
    }

    [UnityTest]
    public IEnumerator ClientMirror_PlaysTheSameHitReaction()
    {
        enemy = Husk(new Vector3(30f, 1f, 0f));
        var health = enemy.GetComponent<EnemyHealth>();
        // The NetHP mirror path a co-op client runs when the host applies damage.
        var mirror = typeof(EnemyHealth).GetMethod("OnNetHPChanged",
            System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
        Assert.IsNotNull(mirror);
        mirror.Invoke(health, new object[] { 20, 15 });
        Assert.AreEqual(1, EnemyHealth.HitReactions, "client sees the hit reaction");
        Assert.IsTrue(health.InHitPause);
        yield return DiabloTestFixture.WaitSeconds(EnemyHealth.HitPauseSeconds + 0.1f);
        Assert.IsFalse(health.InHitPause);
    }

    [UnityTest]
    public IEnumerator DashIFrames_SwallowAHitThenExpire()
    {
        var hp = hero.GetComponent<PlayerHealth>();
        float full = hp.CurrentHP;
        hp.EvadeFor(PlayerHealth.DodgeIFrames);
        Assert.IsTrue(hp.Evading);
        hp.TakeDamage(5f, hero.transform.position + Vector3.forward);
        Assert.AreEqual(full, hp.CurrentHP, 0.001f, "evaded");
        Assert.AreEqual(1, PlayerHealth.EvadedHits);
        Assert.IsTrue(PlayerHealth.EvadedThisFrame);
        yield return DiabloTestFixture.WaitSeconds(PlayerHealth.DodgeIFrames + 0.1f);
        Assert.IsFalse(hp.Evading);
        hp.TakeDamage(5f);
        Assert.Less(hp.CurrentHP, full, "lands after the window");
    }

    [UnityTest]
    public IEnumerator HuskStrike_DuringADash_IsEvaded()
    {
        var hp = hero.GetComponent<PlayerHealth>();
        float full = hp.CurrentHP;
        enemy = Husk(new Vector3(1.5f, 1f, 0f));
        yield return DiabloTestFixture.WaitSeconds(0.1f); // wind-up running
        hp.EvadeFor(EnemyAttack.Windup + 0.2f);
        yield return DiabloTestFixture.WaitSeconds(EnemyAttack.Windup + 0.1f);
        Assert.AreEqual(full, hp.CurrentHP, 0.001f, "the swing passes through the dash");
        Assert.GreaterOrEqual(PlayerHealth.EvadedHits, 1);
    }
}
