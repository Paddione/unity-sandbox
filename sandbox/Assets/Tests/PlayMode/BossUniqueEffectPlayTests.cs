using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using B = BossUniqueCatalog;
using T = BalanceTable;

/// <summary>
/// sloplike-boss-uniques criterion 3: every one of the 25 boss pieces works in
/// real frames, and the same hero without the piece shows no effect. Plus the
/// owner side of the host relay (cooldown cut) and a boss kill that drops a
/// pool piece on the floor (criterion 2).
/// </summary>
public class BossUniqueEffectPlayTests
{
    GameObject hero;
    Equipment eq;
    PlayerHealth hp;
    DiabloSkills skills;
    readonly List<GameObject> spawned = new List<GameObject>();

    [UnitySetUp]
    public IEnumerator SetUp()
    {
        RunProfile.Reset();
        EnemyHealth.ResetRun();
        DiabloSkills.ResetRun();
        BossUniqueEffects.ResetRun();
        BossUniqueDrops.ResetRun();
        DiabloJuice.ForceCrit = false;
        hero = new GameObject(DiabloNetworkPlayer.HeroName);
        hero.transform.position = new Vector3(300f, 0.05f, 0f);
        hero.AddComponent<CharacterController>();
        skills = hero.AddComponent<DiabloSkills>(); // before the controller, which adds one otherwise
        hero.AddComponent<DiabloClickController>().enabled = false;
        eq = hero.AddComponent<Equipment>();
        hero.AddComponent<Inventory>();
        hero.AddComponent<Wallet>();
        hero.AddComponent<DiabloProgression>();
        hp = hero.AddComponent<PlayerHealth>();
        hero.AddComponent<HealingFlask>();
        yield return null;
    }

    [UnityTearDown]
    public IEnumerator TearDown()
    {
        foreach (var go in GameObject.FindGameObjectsWithTag("Husk")) Object.Destroy(go);
        foreach (var go in spawned) if (go != null) Object.Destroy(go);
        spawned.Clear();
        foreach (var drop in LootDrop.Live.ToArray()) if (drop != null) Object.Destroy(drop.gameObject);
        if (hero != null) Object.Destroy(hero);
        DiabloJuice.ForceCrit = null;
        BossUniqueEffects.ResetRun();
        BossUniqueDrops.ResetRun();
        DiabloSkills.ResetRun();
        EnemyHealth.ResetRun();
        RunProfile.Reset();
        yield return null;
    }

    void Wear(string id) => eq.Equip(ItemDatabase.CreateUnique(id));

    void Strip(ItemSlot slot) => Assert.IsTrue(eq.UnequipTo(slot, hero.GetComponent<Inventory>()));

    EnemyHealth Husk(Vector3 offset, int maxHp = 100, LootTier tier = LootTier.Normal)
    {
        var go = new GameObject("BossUniqueHusk");
        go.tag = "Husk";
        go.transform.position = hero.transform.position + offset;
        var enemy = go.AddComponent<EnemyHealth>();
        enemy.SetTier(maxHp, tier);
        return enemy;
    }

    /// <summary>A hero hit: crit roll (books the striker for this frame), then the damage.</summary>
    int Hit(EnemyHealth target, int damage)
    {
        int dealt = DiabloJuice.RollCrit(hero.transform, damage, out bool crit);
        target.TakeDamage(dealt, crit);
        return dealt;
    }

    int Lost(EnemyHealth enemy) => enemy.maxHP - enemy.CurrentHP;

    void Hurt(float amount) => hp.TakeDamage(amount);

    // ---------------------------------------------------------------- Geister-Pilot

    [UnityTest]
    public IEnumerator AfkFarmer_EveryThirdHitIsACrit()
    {
        DiabloJuice.ForceCrit = null;
        Wear(B.AfkFarmerId);
        var flags = new List<bool>();
        for (int i = 0; i < 6; i++)
        {
            BossUniqueEffects.BeforeCrit(hero.transform, 5, out bool force);
            flags.Add(force);
        }
        CollectionAssert.AreEqual(new[] { false, false, true, false, false, true }, flags);
        DiabloJuice.RollCrit(hero.transform, 5, out _);
        DiabloJuice.RollCrit(hero.transform, 5, out _);
        DiabloJuice.RollCrit(hero.transform, 5, out bool third);
        Assert.IsTrue(third, "The cadence crit goes through the real crit roll.");
        Strip(ItemSlot.Weapon);
        for (int i = 0; i < 3; i++)
        {
            BossUniqueEffects.BeforeCrit(hero.transform, 5, out bool force);
            Assert.IsFalse(force, "Without the bow no forced crit.");
        }
        yield return null;
    }

    [UnityTest]
    public IEnumerator BoostedAccount_LethalHitLeavesOneHp_OncePerCooldown()
    {
        Wear(B.BoostedAccountId);
        yield return null;
        hp.TakeDamage(9999f);
        Assert.AreEqual(1f, hp.CurrentHP, 0.001f, "The second account saves the hero.");
        Assert.AreEqual(1, BossUniqueEffects.SecondLives);
        hp.TakeDamage(9999f);
        Assert.AreEqual(0f, hp.CurrentHP, 0.001f, "Only once per cooldown.");

        hp.Heal(hp.MaxHP);
        BossUniqueState.For(hero).NextSecondLife = float.NegativeInfinity;
        Strip(ItemSlot.Armor);
        hp.TakeDamage(9999f);
        Assert.AreEqual(0f, hp.CurrentHP, 0.001f, "Without the vest the hit kills.");
    }

    [UnityTest]
    public IEnumerator PilotVisor_FirstHitAfterIdleDealsMore()
    {
        Wear(B.PilotVisorId);
        Assert.AreEqual(15, BossUniqueEffects.BeforeCrit(hero.transform, 10, out _), "Idle hero: ×1.5.");
        Assert.AreEqual(10, BossUniqueEffects.BeforeCrit(hero.transform, 10, out _), "Right after a hit: no bonus.");
        yield return DiabloTestFixture.WaitSeconds(T.PilotVisorIdleSeconds + 0.1f);
        Assert.AreEqual(15, BossUniqueEffects.BeforeCrit(hero.transform, 10, out _), "The AFK window opened again.");
        Strip(ItemSlot.Helmet);
        yield return DiabloTestFixture.WaitSeconds(T.PilotVisorIdleSeconds + 0.1f);
        Assert.AreEqual(10, BossUniqueEffects.BeforeCrit(hero.transform, 10, out _));
    }

    [UnityTest]
    public IEnumerator MacroGloves_KillCutsAllCooldowns()
    {
        Assert.IsTrue(skills.CastToward(DiabloSkills.Skill.SeismicSlam, Vector3.forward));
        float before = skills.CooldownLeft(DiabloSkills.Skill.SeismicSlam);
        Assert.Greater(before, 1f);
        Hit(Husk(new Vector3(0f, 0f, 30f), 1), 5);
        Assert.AreEqual(before, skills.CooldownLeft(DiabloSkills.Skill.SeismicSlam), 0.05f, "Without gloves a kill changes nothing.");

        Wear(B.MacroGlovesId);
        before = skills.CooldownLeft(DiabloSkills.Skill.SeismicSlam);
        Hit(Husk(new Vector3(0f, 0f, 30f), 1), 5);
        Assert.AreEqual(before - T.MacroCooldownCut, skills.CooldownLeft(DiabloSkills.Skill.SeismicSlam), 0.05f);
        yield return null;
    }

    [UnityTest]
    public IEnumerator AltTabTreads_DecoyEatsDirectedHits()
    {
        BossUniqueEffects.ForceDecoy = true;
        Wear(B.AltTabTreadsId);
        yield return null;
        float full = hp.CurrentHP;
        hp.TakeDamage(5f, hero.transform.position + Vector3.forward);
        Assert.AreEqual(full, hp.CurrentHP, 0.001f, "The alt account took the hit.");
        Assert.AreEqual(1, BossUniqueEffects.Decoys);
        hp.TakeDamage(5f);
        Assert.AreEqual(full - 5f, hp.CurrentHP, 0.001f, "Undirected damage never hits the decoy.");
        Strip(ItemSlot.Boots);
        hp.TakeDamage(5f, hero.transform.position + Vector3.forward);
        Assert.AreEqual(full - 10f, hp.CurrentHP, 0.001f, "Without the treads no decoy.");
    }

    // ---------------------------------------------------------------- Musk

    [UnityTest]
    public IEnumerator MarsPing_HitEchoesAfterTheDelay()
    {
        Wear(B.MarsPingId);
        var target = Husk(new Vector3(0f, 0f, 2f));
        Hit(target, 10);
        Assert.AreEqual(10, Lost(target));
        yield return DiabloTestFixture.WaitSeconds(T.MarsPingDelay * 0.5f);
        Assert.AreEqual(10, Lost(target), "No echo before the ping.");
        yield return DiabloTestFixture.WaitSeconds(T.MarsPingDelay * 0.5f + 0.25f);
        Assert.AreEqual(15, Lost(target), "50 % echo after 1.3 s.");
        Assert.AreEqual(1, BossUniqueEffects.Echoes, "The echo never echoes.");

        Strip(ItemSlot.Weapon);
        Hit(target, 10);
        yield return DiabloTestFixture.WaitSeconds(T.MarsPingDelay + 0.25f);
        Assert.AreEqual(25, Lost(target));
    }

    [UnityTest]
    public IEnumerator CybertruckPlating_MovingCutsRangedHits()
    {
        Wear(B.CybertruckPlatingId);
        yield return null;
        var far = hero.transform.position + Vector3.forward * 6f;
        var near = hero.transform.position + Vector3.forward * 1.5f;
        hero.transform.position += Vector3.right * 0.2f;
        Assert.AreEqual(5f, BossUniqueEffects.ShapeIncoming(hp, 10f, far + Vector3.right * 0.2f), 0.001f, "Moving, far: halved.");
        hero.transform.position += Vector3.right * 0.2f;
        Assert.AreEqual(10f, BossUniqueEffects.ShapeIncoming(hp, 10f, near), 0.001f, "Close hits pass.");
        yield return DiabloTestFixture.WaitSeconds(0.3f);
        Assert.AreEqual(10f, BossUniqueEffects.ShapeIncoming(hp, 10f, far), 0.001f, "Standing still: full damage.");
        Strip(ItemSlot.Armor);
        hero.transform.position += Vector3.right * 0.2f;
        Assert.AreEqual(10f, BossUniqueEffects.ShapeIncoming(hp, 10f, far), 0.001f);
    }

    [UnityTest]
    public IEnumerator TimelineCrown_TweetStrikesTheNearestEnemy()
    {
        var near = Husk(new Vector3(0f, 0f, 4f));
        var far = Husk(new Vector3(0f, 0f, 8f));
        var state = BossUniqueState.For(hero);
        state.NextTweet = Time.time;
        yield return null;
        yield return null;
        Assert.AreEqual(0, Lost(near), "No crown, no tweet.");
        Wear(B.TimelineCrownId);
        state.NextTweet = Time.time;
        yield return null;
        yield return null;
        Assert.AreEqual(T.TimelineDamage, Lost(near));
        Assert.AreEqual(0, Lost(far));
        Assert.AreEqual(1, BossUniqueEffects.Tweets);
        Assert.Greater(state.NextTweet, Time.time + T.TimelineInterval - 0.5f, "Next tweet in 8 s.");
    }

    [UnityTest]
    public IEnumerator FsdBetaBoots_AutopilotOnlyOnAClearRoad()
    {
        var controller = hero.GetComponent<DiabloClickController>();
        float baseWalk = controller.walkSpeed;
        var state = BossUniqueState.For(hero);
        state.RefreshAutopilot();
        yield return null;
        Assert.AreEqual(baseWalk, controller.walkSpeed, 0.001f, "No boots, no autopilot.");
        Wear(B.FsdBetaBootsId);
        state.RefreshAutopilot();
        yield return null;
        Assert.AreEqual(baseWalk * T.FsdSpeedFactor, controller.walkSpeed, 0.001f, "Clear road: +35 %.");
        Husk(new Vector3(0f, 0f, 3f));
        state.RefreshAutopilot();
        yield return null;
        Assert.AreEqual(baseWalk, controller.walkSpeed, 0.001f, "Disengages near an enemy.");
    }

    [UnityTest]
    public IEnumerator HyperloopBelt_FlaskReadiesMovementSkills()
    {
        Assert.IsTrue(skills.CastToward(DiabloSkills.Skill.VeilStep, Vector3.forward));
        Assert.Greater(skills.CooldownLeft(DiabloSkills.Skill.VeilStep), 0f);
        Hurt(5f);
        Assert.IsTrue(HealingFlask.For(hero).TryDrink());
        Assert.Greater(skills.CooldownLeft(DiabloSkills.Skill.VeilStep), 0f, "Without the belt the blink stays on cooldown.");

        Wear(B.HyperloopBeltId);
        HealingFlask.For(hero).ApplyState(1, 0f);
        Assert.IsTrue(HealingFlask.For(hero).TryDrink());
        Assert.AreEqual(0f, skills.CooldownLeft(DiabloSkills.Skill.VeilStep), 0.001f);
        yield return null;
    }

    // ---------------------------------------------------------------- RAM Altman

    [UnityTest]
    public IEnumerator ComputeCenser_KillsHoardGpusThatExpire()
    {
        Wear(B.ComputeCenserId);
        Assert.AreEqual(100, BossUniqueEffects.BeforeCrit(hero.transform, 100, out _));
        Hit(Husk(new Vector3(0f, 0f, 2f), 1), 5);
        Hit(Husk(new Vector3(0f, 0f, 2f), 1), 5);
        var state = BossUniqueState.For(hero);
        Assert.AreEqual(2, state.Gpus(Time.time));
        Assert.AreEqual(108, BossUniqueEffects.BeforeCrit(hero.transform, 100, out _), "+4 % per hoarded GPU.");
        Assert.AreEqual(0, state.Gpus(Time.time + T.CenserHoldSeconds + 0.1f), "GPUs expire without kills.");
        Strip(ItemSlot.Weapon);
        Assert.AreEqual(100, BossUniqueEffects.BeforeCrit(hero.transform, 100, out _));
        yield return null;
    }

    [UnityTest]
    public IEnumerator MemoryLeakVest_KillLeavesASlowingPuddle()
    {
        var victim = Husk(new Vector3(0f, 0f, 2f), 1);
        var neighbour = Husk(new Vector3(1.5f, 0f, 2f));
        Hit(victim, 5);
        Assert.IsFalse(EnemyStatus.IsMired(neighbour.gameObject), "No vest, no leak.");
        Wear(B.MemoryLeakVestId);
        var second = Husk(new Vector3(0f, 0f, 2.5f), 1);
        var outside = Husk(new Vector3(0f, 0f, 8f));
        Hit(second, 5);
        Assert.IsTrue(EnemyStatus.IsMired(neighbour.gameObject));
        Assert.IsFalse(EnemyStatus.IsMired(outside.gameObject));
        yield return DiabloTestFixture.WaitSeconds(T.MemoryLeakSlowSeconds + 0.1f);
        Assert.IsFalse(EnemyStatus.IsMired(neighbour.gameObject), "The puddle dries after 2 s.");
    }

    [UnityTest]
    public IEnumerator AgiSoonHelm_TenthCastIsReadyAtOnce()
    {
        var state = BossUniqueState.For(hero);
        state.Hype = T.AgiHypeMax - 1;
        Assert.IsTrue(skills.CastToward(DiabloSkills.Skill.SeismicSlam, Vector3.forward));
        Assert.Greater(skills.CooldownLeft(DiabloSkills.Skill.SeismicSlam), 0f, "No helm, no hype.");
        Wear(B.AgiSoonHelmId);
        state.Hype = T.AgiHypeMax - 1;
        Assert.IsTrue(skills.CastToward(DiabloSkills.Skill.MireGround, Vector3.forward));
        Assert.AreEqual(0f, skills.CooldownLeft(DiabloSkills.Skill.MireGround), 0.001f, "AGI reached: ready again.");
        Assert.AreEqual(0, state.Hype);
        Assert.AreEqual(1, state.HypeResets);
        Assert.IsTrue(skills.CastToward(DiabloSkills.Skill.MireGround, Vector3.forward));
        Assert.AreEqual(1, state.Hype);
        Assert.Greater(skills.CooldownLeft(DiabloSkills.Skill.MireGround), 0f);
        yield return null;
    }

    [UnityTest]
    public IEnumerator ScarcitySash_LessDamageWhileTheFlaskRecharges()
    {
        Wear(B.ScarcitySashId);
        yield return null;
        Assert.AreEqual(10f, BossUniqueEffects.ShapeIncoming(hp, 10f, null), 0.001f, "Full flask: no reduction.");
        Hurt(5f);
        Assert.IsTrue(HealingFlask.For(hero).TryDrink());
        Assert.AreEqual(10f * T.ScarcityMul, BossUniqueEffects.ShapeIncoming(hp, 10f, null), 0.001f);
        Strip(ItemSlot.Belt);
        Assert.AreEqual(10f, BossUniqueEffects.ShapeIncoming(hp, 10f, null), 0.001f);
    }

    [UnityTest]
    public IEnumerator OrbScannerGrips_ScannedElitesTakeMoreFromEveryone()
    {
        var elite = Husk(new Vector3(0f, 0f, 2f), 200, LootTier.Elite);
        var normal = Husk(new Vector3(1f, 0f, 2f), 200);
        Hit(elite, 10);
        Assert.AreEqual(10, BossUniqueEffects.ShapeEnemyDamage(elite, null, 10), "No grips, no scan.");
        Wear(B.OrbScannerGripsId);
        Hit(elite, 10);
        Hit(normal, 10);
        Assert.AreEqual(11, BossUniqueEffects.ShapeEnemyDamage(elite, null, 10), "Any hero's hit on the scanned elite: +10 %.");
        Assert.AreEqual(10, BossUniqueEffects.ShapeEnemyDamage(normal, null, 10), "Normal husks are never scanned.");
        yield return DiabloTestFixture.WaitSeconds(T.OrbScanSeconds + 0.1f);
        Assert.AreEqual(10, BossUniqueEffects.ShapeEnemyDamage(elite, null, 10), "The scan expires.");
    }

    // ---------------------------------------------------------------- Maude

    [UnityTest]
    public IEnumerator ConstitutionLantern_FlaggedAttackersHitSofter()
    {
        var attacker = Husk(new Vector3(0f, 0f, 1.2f));
        var from = attacker.transform.position;
        float full = hp.CurrentHP;
        hp.TakeDamage(10f, from);
        hp.TakeDamage(10f, from);
        Assert.AreEqual(full - 20f, hp.CurrentHP, 0.001f, "No lantern: every hit lands fully.");
        Wear(B.ConstitutionLanternId);
        hp.Heal(hp.MaxHP);
        full = hp.CurrentHP;
        hp.TakeDamage(10f, from);
        Assert.AreEqual(full - 10f, hp.CurrentHP, 0.001f, "The first hit flags the attacker.");
        hp.TakeDamage(10f, from);
        Assert.AreEqual(full - 10f - 10f * T.ConstitutionMul, hp.CurrentHP, 0.001f, "Flagged: 30 % less.");
        yield return null;
    }

    [UnityTest]
    public IEnumerator RlhfRobe_EveryHitStacksDamageReduction()
    {
        Assert.AreEqual(10f, BossUniqueEffects.ShapeIncoming(hp, 10f, null), 0.001f);
        Wear(B.RlhfRobeId);
        yield return null;
        for (int i = 0; i < 12; i++) hp.TakeDamage(0.5f);
        var state = BossUniqueState.For(hero);
        Assert.AreEqual(T.RlhfMaxStacks, state.RlhfStacks(Time.time), "Stacks cap at 10.");
        Assert.AreEqual(10f * (1f - T.RlhfMaxStacks * T.RlhfPctPerStack / 100f),
            BossUniqueEffects.ShapeIncoming(hp, 10f, null), 0.001f);
        Assert.AreEqual(0, state.RlhfStacks(Time.time + T.RlhfSeconds + 0.1f), "Stacks fade after 8 s.");
    }

    [UnityTest]
    public IEnumerator RefusalCirclet_RefusesOneHitPerInterval()
    {
        Wear(B.RefusalCircletId);
        yield return null;
        float full = hp.CurrentHP;
        hp.TakeDamage(10f);
        Assert.AreEqual(full, hp.CurrentHP, 0.001f, "Refused.");
        hp.TakeDamage(10f);
        Assert.AreEqual(full - 10f, hp.CurrentHP, 0.001f, "Only one refusal per 12 s.");
        Assert.AreEqual(1, BossUniqueEffects.Refusals);
        BossUniqueState.For(hero).NextRefusal = Time.time;
        Strip(ItemSlot.Helmet);
        hp.TakeDamage(10f);
        Assert.AreEqual(full - 20f, hp.CurrentHP, 0.001f, "Without the circlet nothing is refused.");
    }

    [UnityTest]
    public IEnumerator ScalingGauntlets_CapHitsAndHealTheExcess()
    {
        Hurt(30f);
        float hurt = hp.CurrentHP;
        Assert.AreEqual(20, DiabloJuice.RollCrit(hero.transform, 20, out _), "No gauntlets: no cap.");
        Wear(B.ScalingGauntletsId);
        Assert.AreEqual(T.ScalingCap, DiabloJuice.RollCrit(hero.transform, 20, out _));
        Assert.AreEqual(hurt + 20 - T.ScalingCap, hp.CurrentHP, 0.001f, "The excess heals the striker.");
        Assert.AreEqual(5, DiabloJuice.RollCrit(hero.transform, 5, out _), "Small hits pass.");
        yield return null;
    }

    [UnityTest]
    public IEnumerator SlowDownSabatons_SlowEnemiesClose()
    {
        var close = Husk(new Vector3(0f, 0f, 2f));
        var far = Husk(new Vector3(0f, 0f, 6f));
        yield return DiabloTestFixture.WaitSeconds(0.35f);
        Assert.IsFalse(EnemyStatus.IsMired(close.gameObject), "No sabatons, no limit.");
        Wear(B.SlowDownSabatonsId);
        yield return DiabloTestFixture.WaitSeconds(0.35f);
        Assert.IsTrue(EnemyStatus.IsMired(close.gameObject));
        Assert.IsFalse(EnemyStatus.IsMired(far.gameObject));
        Assert.AreEqual(ClassCombos.MiredMoveFactor, EnemyStatus.MoveFactor(close.gameObject), 0.001f, "Half speed.");
    }

    // ---------------------------------------------------------------- Jensen

    [UnityTest]
    public IEnumerator KeynoteBlade_EveryFourthHitSendsAHeatCone()
    {
        var target = Husk(new Vector3(0f, 0f, 2f), 200);
        var inCone = Husk(new Vector3(0.5f, 0f, 3.5f), 200);
        var behind = Husk(new Vector3(0f, 0f, -2f), 200);
        for (int i = 0; i < 4; i++) Hit(target, 1);
        Assert.AreEqual(0, Lost(inCone), "No blade, no cone.");
        Wear(B.KeynoteBladeId);
        for (int i = 0; i < 3; i++) Hit(target, 1);
        Assert.AreEqual(0, Lost(inCone));
        Hit(target, 1);
        Assert.AreEqual(T.KeynoteDamage, Lost(inCone), "4th hit: the cone burns everything in front.");
        Assert.AreEqual(0, Lost(behind));
        Assert.AreEqual(1, BossUniqueEffects.Cones);
        yield return null;
    }

    [UnityTest]
    public IEnumerator LeatherJacket_HitsChargeAShieldForTheNextSkill()
    {
        hp.TakeDamage(1f);
        Assert.IsTrue(skills.CastToward(DiabloSkills.Skill.SeismicSlam, Vector3.forward));
        Assert.AreEqual(0f, hp.ShieldAmount, 0.001f, "No jacket, no charge.");
        Wear(B.LeatherJacketId);
        hp.TakeDamage(1f);
        hp.TakeDamage(1f);
        var state = BossUniqueState.For(hero);
        Assert.AreEqual(2f * T.JacketChargePerHit, state.JacketCharge, 0.001f);
        Assert.IsTrue(skills.CastToward(DiabloSkills.Skill.MireGround, Vector3.forward));
        Assert.AreEqual(2f * T.JacketChargePerHit, hp.ShieldAmount, 0.001f, "The cast turns the charge into a shield.");
        Assert.AreEqual(0f, state.JacketCharge);
        yield return null;
    }

    [UnityTest]
    public IEnumerator CudaMoatCrown_BurnsEnemiesClose()
    {
        var close = Husk(new Vector3(0f, 0f, 2f));
        var far = Husk(new Vector3(0f, 0f, 5f));
        yield return DiabloTestFixture.WaitSeconds(1.2f);
        Assert.AreEqual(0, Lost(close), "No crown, no moat.");
        Wear(B.CudaMoatCrownId);
        yield return DiabloTestFixture.WaitSeconds(1.2f);
        Assert.GreaterOrEqual(Lost(close), T.CudaMoatDamage);
        Assert.AreEqual(0, Lost(far));
    }

    [UnityTest]
    public IEnumerator BuyMoreBelt_GoldGainedHeals()
    {
        var wallet = hero.GetComponent<Wallet>();
        Hurt(30f);
        float hurt = hp.CurrentHP;
        wallet.Add(60);
        Assert.AreEqual(hurt, hp.CurrentHP, 0.001f, "No belt: gold is just gold.");
        Wear(B.BuyMoreBeltId);
        wallet.Add(30);
        Assert.AreEqual(hurt, hp.CurrentHP, 0.001f);
        wallet.Add(20);
        Assert.AreEqual(hurt + T.BuyMoreHeal, hp.CurrentHP, 0.001f, "50 gold saved: healed.");
        wallet.Add(100);
        Assert.AreEqual(hurt + 3f * T.BuyMoreHeal, hp.CurrentHP, 0.001f);
        yield return null;
    }

    [UnityTest]
    public IEnumerator TensorCoreGauntlets_RearHitsDealMore()
    {
        var target = Husk(new Vector3(0f, 0f, 2f), 200);
        target.transform.rotation = Quaternion.LookRotation(Vector3.forward); // faces away from the hero
        Assert.AreEqual(10, BossUniqueEffects.ShapeEnemyDamage(target, hero.transform, 10), "No gauntlets: no bonus.");
        Wear(B.TensorCoreGauntletsId);
        Assert.AreEqual(14, BossUniqueEffects.ShapeEnemyDamage(target, hero.transform, 10), "From behind: +40 %.");
        target.transform.rotation = Quaternion.LookRotation(Vector3.back); // faces the hero
        Assert.AreEqual(10, BossUniqueEffects.ShapeEnemyDamage(target, hero.transform, 10), "From the front: no bonus.");
        yield return null;
    }

    // ---------------------------------------------------------------- co-op relay and drops

    [UnityTest]
    public IEnumerator HostRelay_CooldownCutReachesTheOwner()
    {
        Assert.IsTrue(skills.CastToward(DiabloSkills.Skill.SeismicSlam, Vector3.forward));
        float before = skills.CooldownLeft(DiabloSkills.Skill.SeismicSlam);
        Assert.IsTrue(GearUniqueEffects.TryApplyRelayed(hero, (int)GearEffect.CooldownCut, T.MacroCooldownCut),
            "The owner accepts the relayed cooldown cut.");
        Assert.AreEqual(before - T.MacroCooldownCut, skills.CooldownLeft(DiabloSkills.Skill.SeismicSlam), 0.05f);
        Assert.IsFalse(GearUniqueEffects.TryApplyRelayed(hero, 99, 1f), "Unknown effects are rejected.");
        Assert.IsFalse(GearUniqueEffects.TryApplyRelayed(hero, (int)GearEffect.CooldownCut, -1f), "Negative values are rejected.");
        yield return null;
    }

    [UnityTest]
    public IEnumerator BossKill_DropsAPoolPieceOnTheFloor()
    {
        var at = hero.transform.position + new Vector3(0f, 0f, 4f);
        var drops = BossUniqueDrops.OnBossKilled(B.Boss.Jensen, at);
        Assert.AreEqual(1, drops.Count, "First kill: one piece for the one hero.");
        yield return null;
        var floor = LootDrop.Live.Find(d => d != null && d.item != null && d.item.uniqueId == drops[0].uniqueId);
        Assert.IsNotNull(floor, "The piece lies on the floor as a loot drop.");
        CollectionAssert.Contains(new List<string>(B.Pool(B.Boss.Jensen)), floor.item.uniqueId);
        Assert.Less(Vector3.Distance(floor.transform.position, at), 3f);
        LootDrop.CollectInto(hero, floor.item);
        Assert.AreEqual(1, hero.GetComponent<Inventory>().Count, "The piece can be picked up.");
    }
}
