using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;

/// <summary>D2 combat-feel data contracts: audio clips, tuning constants,
/// knockback math, HP fractions, zone wiring.</summary>
public class DiabloD2FeelTests
{
    const string ZonePath = "Assets/Scenes/DiabloZone.unity";

    [TearDown]
    public void TearDown()
    {
        // Reset only: the synth GO persists for the session, destroying it
        // would orphan the static AudioSource.
        DiabloAudio.ResetRun();
        DiabloMelee.ResetRun();
        EnemyHealth.ResetRun();
    }

    [Test]
    public void AudioClips_AreValidMono22050()
    {
        var clips = new[]
        {
            DiabloAudio.SwingClip, DiabloAudio.HitClip, DiabloAudio.DeathClip,
            DiabloAudio.LootClip, DiabloAudio.UIClickClip, DiabloAudio.HurtClip,
            DiabloAudio.PlayerDeathClip,
        };
        foreach (var clip in clips)
        {
            Assert.IsNotNull(clip, "Every combat clip must be synthesized.");
            Assert.Greater(clip.samples, 0, $"Clip {clip.name} must hold samples.");
            Assert.AreEqual(22050, clip.frequency, $"Clip {clip.name} must be 22050 Hz.");
            Assert.AreEqual(1, clip.channels, $"Clip {clip.name} must be mono.");
        }
        DiabloAudio.ResetRun();
        Assert.AreEqual(0, DiabloAudio.soundedSwings);
        Assert.AreEqual(0, DiabloAudio.soundedHits);
        Assert.AreEqual(0, DiabloAudio.soundedDeaths);
    }

    [Test]
    public void TuningConstants_MatchPlan()
    {
        Assert.AreEqual(1.5f, DiabloMelee.KnockbackNormal);
        Assert.AreEqual(0.5f, DiabloMelee.KnockbackElite);
        Assert.AreEqual(0.5f, DiabloClickController.StrikeStep, "Legacy step constant stays (unused).");
        Assert.AreEqual(2f, DiabloMelee.LeapDistance, "LMB hops up to 2 m toward the cursor.");
        Assert.Less(DiabloMelee.LeapDuration, 0.5f, "Hop lands before the 0.5 s swing cooldown ends.");
        Assert.AreEqual(180f, DiabloMelee.SlamHalfAngle, "Landing slam is a full circle.");
        Assert.AreEqual(60f, DiabloMelee.ArcHalfAngle, "LMB cone is 120°.");
        Assert.AreEqual(3.2f, DiabloMelee.OutreachRange, "RMB outranges husk melee (2.0 m).");
        Assert.AreEqual(25f, DiabloMelee.OutreachHalfAngle, "Thrust cone is narrow.");
        Assert.AreEqual(1.2f, DiabloMelee.OutreachCooldown, "Thrust is slower than the swing.");
        Assert.AreEqual(60f, DiabloBlock.BlockHalfAngle, "Block covers the frontal arc.");
        Assert.AreEqual(0.5f, DiabloBlock.BlockMultiplier, "Block halves frontal damage.");
        Assert.AreEqual(2.0f, EnemyAttack.Range);
        Assert.AreEqual(0.4f, EnemyAttack.Windup);
        Assert.AreEqual(1.5f, EnemyAttack.Cooldown);
        Assert.AreEqual(8f, EnemyAttack.AggroRange);
        Assert.AreEqual(1.5f, EnemyAttack.ApproachSpeed);
        Assert.AreEqual(1.8f, EnemyAttack.StopDistance);
        Assert.AreEqual(12f, DiabloTargetBar.MaxRange);
        Assert.AreEqual(3f, DiabloTargetBar.FadeSeconds);
    }

    [Test]
    public void Knockback_DisplacesByTier()
    {
        var go = new GameObject("TestHusk");
        go.transform.position = new Vector3(0f, 0f, 2f);
        var hp = go.AddComponent<EnemyHealth>();
        Vector3 before = go.transform.position;
        hp.ApplyKnockback(new Vector3(0f, 0f, 0f), DiabloMelee.KnockbackNormal);
        Assert.AreEqual(1.5f, Vector3.Distance(before, go.transform.position), 0.01f,
            "Normal husk must fly 1.5 m.");
        before = go.transform.position;
        hp.SetTier(12, LootTier.Elite);
        hp.ApplyKnockback(new Vector3(0f, 0f, 0f), DiabloMelee.KnockbackElite);
        Assert.AreEqual(0.5f, Vector3.Distance(before, go.transform.position), 0.01f,
            "Elite must resist (0.5 m).");
        Object.DestroyImmediate(go);
    }

    [Test]
    public void Leap_LengthClampsToCursorAndArcPeaksMidway()
    {
        Assert.AreEqual(2f, DiabloMelee.LeapLength(Vector3.zero, new Vector3(0f, 5f, 10f)), 0.0001f);
        Assert.AreEqual(1f, DiabloMelee.LeapLength(Vector3.zero, new Vector3(0.6f, -3f, 0.8f)), 0.0001f);
        Assert.AreEqual(0f, DiabloMelee.LeapArc(0f), 0.0001f);
        Assert.AreEqual(0f, DiabloMelee.LeapArc(1f), 0.0001f);
        Assert.AreEqual(DiabloMelee.LeapHeight, DiabloMelee.LeapArc(0.5f), 0.0001f);
    }

    [Test]
    public void HPFraction_Clamps()
    {
        var go = new GameObject("TestHusk");
        var hp = go.AddComponent<EnemyHealth>();
        hp.SetTier(3, LootTier.Normal); // explicit init (Awake is play-mode only)
        Assert.AreEqual(1f, hp.HPFraction(), 0.001f);
        hp.TakeDamage(1);
        Assert.AreEqual(2f / 3f, hp.HPFraction(), 0.001f);
        Object.DestroyImmediate(go);
    }

    [Test]
    public void AshenFenScene_ArmsHusksAndBar()
    {
        var scene = EditorSceneManager.OpenScene(ZonePath, OpenSceneMode.Single);
        Assert.IsTrue(scene.IsValid(), "DiabloZone.unity must open cleanly.");

        var husks = GameObject.FindGameObjectsWithTag("Husk");
        Assert.GreaterOrEqual(husks.Length, 10, "Ashen Fen must spread 10+ husks.");
        foreach (var husk in husks)
        {
            // act-one S3: Ash Lancers are armed with their own charge instead of melee.
            if (husk.GetComponent<AshLancer>() != null) continue;
            // act-two-opening S2: Dune Augurs are pure casters (RangedCaster + shard field).
            if (husk.GetComponent<DuneAugur>() != null) continue;
            if (EnemyRoles.Recast(husk.gameObject)) continue; // sloplike-enemy-variety: own brain
            if (husk.TryGetComponent<IndustrialRobot>(out var robot))
            {
                Assert.IsTrue(robot.enabled, husk.name);
                continue;
            }
            var atk = husk.GetComponent<EnemyAttack>();
            Assert.IsNotNull(atk, $"Husk '{husk.name}' needs EnemyAttack.");
            var tier = husk.GetComponent<EnemyHealth>().tier;
            bool boss = tier == LootTier.Boss || tier == LootTier.ActBoss;
            int expectedDamage = tier == LootTier.Normal ? 1 : (boss ? 3 : 2);
            // sloplike-balance-progression: tuned Barrens and late-boss melee (BalanceTable).
            if (husk.name.StartsWith(BarrensLayout.ShardbackPrefix)) expectedDamage = BalanceTable.ShardbackDamage;
            else if (husk.name.StartsWith(BarrensLayout.ElitePrefix)) expectedDamage = BalanceTable.ShardbackEliteDamage;
            else if (husk.name == GlasswrightController.BossName || husk.name == StoryIds.Thewes) expectedDamage = BalanceTable.LateBossMelee;
            else if (husk.name == JensenBossController.BossName) expectedDamage = BalanceTable.JensenMelee;
            Assert.AreEqual(expectedDamage, atk.damage,
                $"Husk '{husk.name}' damage must follow its tier.");
        }

        var bar = GameObject.Find("DTargetBar");
        Assert.IsNotNull(bar, "Zone needs the D2 target bar.");
        Assert.IsNotNull(bar.GetComponent<DiabloTargetBar>());

        var sword = GameObject.Find("StarterSword");
        Assert.IsNotNull(sword, "Starter sword prop must survive the rebuild.");
    }
}
