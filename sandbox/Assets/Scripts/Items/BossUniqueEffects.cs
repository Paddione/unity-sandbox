using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;
using B = BossUniqueCatalog;
using T = BalanceTable;

/// <summary>
/// sloplike-boss-uniques: effects of the 25 boss pieces. Same contract as
/// <see cref="GearUniqueEffects"/>: every check reads the live equipment, so
/// taking a piece off ends its effect at once; timed state lives on the
/// wearer's <see cref="BossUniqueState"/> and is never saved.
///
/// Authority split (co-op):
/// - outgoing hits, enemy damage and kills resolve where the combat runs
///   (solo or host, on the attacker's mirror for client intents); cooldown
///   cuts and heals reach a remote owner through
///   <see cref="GearUniqueEffects.ApplyToOwner"/>.
/// - incoming damage, shields, heals from gold and move speed resolve on the
///   owner, which writes its own HP (mirrors never take damage).
/// - skill casts run on the owner and on the host mirror alike (both stamp
///   the cooldown), so hype counts stay in step.
/// </summary>
public static class BossUniqueEffects
{
    /// <summary>Test seam: forces (true) or blocks (false) the alt-tab decoy roll.</summary>
    public static bool? ForceDecoy;
    /// <summary>Run counters for autoplay logs and tests.</summary>
    public static int Echoes, Cones, Tweets, Refusals, Decoys, SecondLives, MoatTicks;

    static BossUniqueEffects() => Wallet.Gained = OnGoldGained;

    /// <summary>Hook the gold-gain seam (idempotent; called when a hero state is created).</summary>
    public static void Install() => Wallet.Gained = OnGoldGained;

    /// <summary>True while an item effect deals its own damage (no echo of an echo, no cone from a cone).</summary>
    static bool applyingEffect;

    public static bool Wears(Equipment eq, string id) => GearUniqueEffects.Wears(eq, id);
    static bool Wears(GameObject hero, string id) => hero != null && Wears(hero.GetComponent<Equipment>(), id);

    /// <summary>Solo, host or dedicated server: this process applies combat results.</summary>
    public static bool CombatAuthority()
    {
        var nm = NetworkManager.Singleton;
        return nm == null || !nm.IsListening || nm.IsServer;
    }

    // ---- texts -------------------------------------------------------------------

    public static string EffectText(string uniqueId) =>
        B.IsBossUnique(uniqueId) ? Loc.T("unique.effect." + B.LocKey(uniqueId)) : "";

    public static string LoreText(string uniqueId) =>
        B.IsBossUnique(uniqueId) ? Loc.T("unique.lore." + B.LocKey(uniqueId)) : "";

    /// <summary>"Dropped by &lt;boss&gt;" line; empty for other items.</summary>
    public static string SourceText(string uniqueId) =>
        B.TryBossOf(uniqueId, out var boss) ? Loc.F("bossunique.source", Loc.T(B.BossNameKey(boss))) : "";

    // ---- outgoing hits (DiabloJuice.RollCrit) ---------------------------------------

    /// <summary>
    /// Before the crit roll: afk-farmer counts hits and forces every 3rd one
    /// critical, pilot-visor boosts the first hit after an idle window,
    /// compute-censer adds its hoarded GPUs.
    /// </summary>
    public static int BeforeCrit(Transform attacker, int damage, out bool forceCrit)
    {
        forceCrit = false;
        if (attacker == null) return damage;
        var eq = attacker.GetComponent<Equipment>();
        if (eq == null) return damage;
        var state = BossUniqueState.For(attacker.gameObject);
        float now = Time.time;
        float mul = 1f;
        if (Wears(eq, B.AfkFarmerId))
        {
            state.HitCount++;
            if (state.HitCount % T.AfkFarmerEvery == 0) forceCrit = true;
        }
        if (Wears(eq, B.PilotVisorId) && now - state.LastHitTime >= T.PilotVisorIdleSeconds) mul *= T.PilotVisorMul;
        if (Wears(eq, B.ComputeCenserId)) mul *= 1f + state.Gpus(now) * T.CenserPctPerGpu / 100f;
        state.LastHitTime = now;
        return mul == 1f ? damage : Mathf.Max(damage, Mathf.RoundToInt(damage * mul));
    }

    /// <summary>After the crit roll: scaling-gauntlets caps the hit and heals the excess.</summary>
    public static int CapOutgoing(Transform attacker, int damage)
    {
        if (attacker == null || damage <= T.ScalingCap) return damage;
        if (!Wears(attacker.gameObject, B.ScalingGauntletsId)) return damage;
        GearUniqueEffects.ApplyToOwner(attacker.gameObject, GearEffect.Heal, damage - T.ScalingCap);
        return T.ScalingCap;
    }

    // ---- enemy damage (EnemyHealth.TakeDamage, authority) -----------------------------

    /// <summary>Scales a hit on an enemy: orb-scanner mark (any hero) and tensor-core rear hits.</summary>
    public static int ShapeEnemyDamage(EnemyHealth target, Transform striker, int amount)
    {
        if (target == null || amount <= 0) return amount;
        float mul = 1f;
        var mark = target.GetComponent<BossUniqueEnemyMark>();
        if (mark != null && mark.Scanned) mul *= T.OrbScanMul;
        if (!applyingEffect && striker != null && Wears(striker.gameObject, B.TensorCoreGauntletsId)
            && IsBehind(target.transform, striker.position))
            mul *= T.TensorRearMul;
        return mul == 1f ? amount : Mathf.Max(amount, Mathf.RoundToInt(amount * mul));
    }

    /// <summary>True when <paramref name="from"/> lies behind the target's facing.</summary>
    public static bool IsBehind(Transform target, Vector3 from)
    {
        var to = from - target.position;
        to.y = 0f;
        if (to.sqrMagnitude < 0.0001f) return false;
        var fwd = target.forward;
        fwd.y = 0f;
        return Vector3.Dot(fwd.normalized, to.normalized) < -0.25f;
    }

    /// <summary>A hero's hit landed: mars-ping echo, keynote cone, orb-scanner mark.</summary>
    public static void OnEnemyDamaged(EnemyHealth target, Transform striker, int amount)
    {
        if (applyingEffect || target == null || striker == null || amount <= 0) return;
        var eq = striker.GetComponent<Equipment>();
        if (eq == null) return;
        if (Wears(eq, B.OrbScannerGripsId) && IsEliteOrBoss(target))
            BossUniqueEnemyMark.For(target.gameObject).Scan(T.OrbScanSeconds);
        if (Wears(eq, B.MarsPingId))
            BossUniqueState.For(striker.gameObject).QueueEcho(target, Mathf.Max(1, Mathf.RoundToInt(amount * T.MarsPingShare)));
        if (Wears(eq, B.KeynoteBladeId))
        {
            var state = BossUniqueState.For(striker.gameObject);
            state.KeynoteHits++;
            if (state.KeynoteHits % T.KeynoteEvery == 0)
            {
                var dir = target.transform.position - striker.position;
                KeynoteCone(striker.position, dir.sqrMagnitude > 0.0001f ? dir : striker.forward);
            }
        }
    }

    public static bool IsEliteOrBoss(EnemyHealth enemy) =>
        enemy != null && (enemy.tier == LootTier.Elite || enemy.tier == LootTier.Boss || enemy.tier == LootTier.ActBoss
            || ClassCombos.IsBossLike(enemy.gameObject) || enemy.GetComponent<EliteAffix>() != null);

    /// <summary>Damage dealt by an item effect itself (never echoes or counts as a hero hit).</summary>
    public static void EffectDamage(EnemyHealth enemy, int amount)
    {
        if (enemy == null || enemy.IsDead || amount <= 0) return;
        applyingEffect = true;
        try { enemy.TakeDamage(amount, false); }
        finally { applyingEffect = false; }
    }

    /// <summary>Keynote cone: every living husk within range and half angle takes the heat.</summary>
    public static int KeynoteCone(Vector3 from, Vector3 dir)
    {
        dir.y = 0f;
        dir.Normalize();
        int hits = 0;
        foreach (var enemy in LivingHusks())
        {
            var to = enemy.transform.position - from;
            to.y = 0f;
            if (to.magnitude > T.KeynoteRange) continue;
            if (to.sqrMagnitude > 0.0001f && Vector3.Angle(dir, to) > T.KeynoteHalfAngle) continue;
            EffectDamage(enemy, T.KeynoteDamage);
            hits++;
        }
        Cones++;
        if (Application.isPlaying) PresentationVfx.CleaveArc(from + dir * (T.KeynoteRange * 0.5f), T.KeynoteRange * 0.5f);
        return hits;
    }

    /// <summary>
    /// Living husks (tag "Husk" with a living <see cref="EnemyHealth"/>). A fresh
    /// list per call: effect damage can kill, and kill effects scan again.
    /// </summary>
    public static List<EnemyHealth> LivingHusks()
    {
        var huskBuffer = new List<EnemyHealth>();
        foreach (var husk in GameObject.FindGameObjectsWithTag("Husk"))
        {
            if (husk == null) continue;
            var enemy = husk.GetComponent<EnemyHealth>();
            if (enemy != null && !enemy.IsDead) huskBuffer.Add(enemy);
        }
        return huskBuffer;
    }

    static float FlatDistance(Vector3 a, Vector3 b)
    {
        var d = a - b;
        d.y = 0f;
        return d.magnitude;
    }

    // ---- kills (GearUniqueEffects.OnKill) ---------------------------------------------

    public static void OnKill(Transform killer, Vector3 at)
    {
        if (killer == null) return;
        var hero = killer.gameObject;
        var eq = hero.GetComponent<Equipment>();
        if (eq == null) return;
        if (Wears(eq, B.MacroGlovesId))
            GearUniqueEffects.ApplyToOwner(hero, GearEffect.CooldownCut, T.MacroCooldownCut);
        if (Wears(eq, B.ComputeCenserId))
            BossUniqueState.For(hero).HoardGpu(Time.time);
        if (Wears(eq, B.MemoryLeakVestId)) MemoryLeak(at);
    }

    /// <summary>Memory leak: every living husk within the puddle is slowed (mired).</summary>
    public static int MemoryLeak(Vector3 at)
    {
        int hits = 0;
        foreach (var enemy in LivingHusks())
        {
            if (FlatDistance(enemy.transform.position, at) > T.MemoryLeakRadius) continue;
            EnemyStatus.Mire(enemy.gameObject, T.MemoryLeakSlowSeconds);
            hits++;
        }
        return hits;
    }

    // ---- incoming damage (owner, PlayerHealth) ---------------------------------------

    /// <summary>
    /// Shape a hit on the wearer after the gear-slot pieces and before shields.
    /// <paramref name="fromPos"/> is null for undirected damage.
    /// </summary>
    public static float ShapeIncoming(PlayerHealth health, float amount, Vector3? fromPos)
    {
        if (health == null || amount <= 0f) return amount;
        var eq = health.GetComponent<Equipment>();
        if (eq == null) return amount;
        var hero = health.gameObject;
        var state = BossUniqueState.For(hero);
        float now = Time.time;
        if (Wears(eq, B.RefusalCircletId) && now >= state.NextRefusal)
        {
            state.NextRefusal = now + T.RefusalInterval;
            Refusals++;
            Say(hero, "bossunique.juice.refused");
            return 0f;
        }
        if (fromPos.HasValue && Wears(eq, B.AltTabTreadsId) && RollDecoy())
        {
            Decoys++;
            Say(hero, "bossunique.juice.decoy");
            return 0f;
        }
        if (fromPos.HasValue && Wears(eq, B.ConstitutionLanternId) && state.IsWarned(fromPos.Value, now))
            amount *= T.ConstitutionMul;
        if (fromPos.HasValue && Wears(eq, B.CybertruckPlatingId)
            && FlatDistance(fromPos.Value, hero.transform.position) > T.CybertruckRange
            && GearEffectState.For(hero).StillFor < 0.1f)
            amount *= T.CybertruckMul;
        if (Wears(eq, B.ScarcitySashId))
        {
            var flask = hero.GetComponent<HealingFlask>();
            if (flask != null && !flask.IsFull) amount *= T.ScarcityMul;
        }
        if (Wears(eq, B.RlhfRobeId))
            amount *= 1f - state.RlhfStacks(now) * T.RlhfPctPerStack / 100f;
        if (Wears(eq, B.BoostedAccountId) && amount >= health.CurrentHP + health.ShieldAmount
            && health.CurrentHP > 1f && now >= state.NextSecondLife)
        {
            state.NextSecondLife = now + T.BoostedAccountCooldown;
            SecondLives++;
            Say(hero, "bossunique.juice.secondlife");
            amount = Mathf.Max(0f, health.CurrentHP + health.ShieldAmount - 1f);
        }
        return amount;
    }

    static bool RollDecoy() => ForceDecoy ?? Random.value < T.AltTabDodgeChance;

    /// <summary>After a hit landed on the wearer: rlhf stack, jacket charge, constitution flag.</summary>
    public static void OnDamaged(PlayerHealth health, float landed, Vector3? fromPos)
    {
        if (health == null || landed <= 0f) return;
        var eq = health.GetComponent<Equipment>();
        if (eq == null) return;
        var state = BossUniqueState.For(health.gameObject);
        float now = Time.time;
        if (Wears(eq, B.RlhfRobeId)) state.AddRlhfStack(now);
        if (Wears(eq, B.LeatherJacketId))
            state.JacketCharge = Mathf.Min(T.JacketMaxCharge, state.JacketCharge + T.JacketChargePerHit);
        if (fromPos.HasValue && Wears(eq, B.ConstitutionLanternId)) state.Warn(fromPos.Value, now);
    }

    // ---- skill casts (DiabloSkills.CastToward, owner and host mirror) -------------------

    public static void OnSkillCast(DiabloSkills skills, DiabloSkills.Skill skill)
    {
        if (skills == null) return;
        var hero = skills.gameObject;
        var eq = hero.GetComponent<Equipment>();
        if (eq == null) return;
        var state = BossUniqueState.For(hero);
        if (Wears(eq, B.AgiSoonHelmId))
        {
            state.Hype++;
            if (state.Hype >= T.AgiHypeMax)
            {
                state.Hype = 0;
                state.HypeResets++;
                skills.ReduceCooldown(skill, skills.EffectiveCooldown(skill));
                Say(hero, "bossunique.juice.agi");
            }
        }
        if (Wears(eq, B.LeatherJacketId) && state.JacketCharge > 0f)
        {
            var health = hero.GetComponent<PlayerHealth>();
            if (health != null && !health.IsMirror)
            {
                health.GrantShield(state.JacketCharge, T.JacketShieldSeconds);
                state.JacketCharge = 0f;
            }
        }
    }

    // ---- flask and gold ---------------------------------------------------------------

    static readonly DiabloSkills.Skill[] MovementSkills =
        { DiabloSkills.Skill.VeilStep, DiabloSkills.Skill.BogCharge, DiabloSkills.Skill.ShadowRoll };

    /// <summary>Hyperloop: a drink readies the movement skills (host mirror and owner both call this).</summary>
    public static void OnFlaskDrunk(GameObject hero)
    {
        if (!Wears(hero, B.HyperloopBeltId)) return;
        var skills = hero.GetComponent<DiabloSkills>();
        if (skills == null) return;
        foreach (var s in MovementSkills) skills.ReduceCooldown(s, skills.EffectiveCooldown(s));
    }

    /// <summary>Buy-more belt: every full step of gold gained heals the owner.</summary>
    public static void OnGoldGained(GameObject hero, int amount)
    {
        if (hero == null || amount <= 0 || !Wears(hero, B.BuyMoreBeltId)) return;
        var health = hero.GetComponent<PlayerHealth>();
        if (health == null || health.IsMirror) return;
        var state = BossUniqueState.For(hero);
        state.GoldTowardHeal += amount;
        while (state.GoldTowardHeal >= T.BuyMoreGoldStep)
        {
            state.GoldTowardHeal -= T.BuyMoreGoldStep;
            health.Heal(T.BuyMoreHeal);
        }
    }

    // ---- timed effects (BossUniqueState.Update) ----------------------------------------

    /// <summary>Timeline crown: strike the nearest living husk in range. Returns the target or null.</summary>
    public static EnemyHealth Tweet(Vector3 from)
    {
        EnemyHealth best = null;
        float bestD = T.TimelineRange;
        foreach (var enemy in LivingHusks())
        {
            float d = FlatDistance(enemy.transform.position, from);
            if (d > bestD) continue;
            bestD = d;
            best = enemy;
        }
        if (best == null) return null;
        Tweets++;
        if (Application.isPlaying)
            DiabloJuice.ShowText(best.transform.position + Vector3.up * 2.2f, Loc.T("bossunique.juice.tweet"), DiabloPalette.Rarity(ItemRarity.Unique), 0.8f);
        EffectDamage(best, T.TimelineDamage);
        return best;
    }

    /// <summary>CUDA moat: one damage tick on every living husk close by.</summary>
    public static int MoatTick(Vector3 at)
    {
        int hits = 0;
        foreach (var enemy in LivingHusks())
        {
            if (FlatDistance(enemy.transform.position, at) > T.CudaMoatRadius) continue;
            EffectDamage(enemy, T.CudaMoatDamage);
            hits++;
        }
        if (hits > 0) MoatTicks++;
        return hits;
    }

    /// <summary>Slow-down sabatons: keep every husk close by mired for a moment.</summary>
    public static int SlowAura(Vector3 at, float seconds)
    {
        int hits = 0;
        foreach (var enemy in LivingHusks())
        {
            if (FlatDistance(enemy.transform.position, at) > T.SlowDownRadius) continue;
            EnemyStatus.Mire(enemy.gameObject, seconds);
            hits++;
        }
        return hits;
    }

    /// <summary>FSD autopilot: no living husk within the clear radius.</summary>
    public static bool RoadClear(Vector3 at)
    {
        foreach (var enemy in LivingHusks())
            if (FlatDistance(enemy.transform.position, at) <= T.FsdClearRadius) return false;
        return true;
    }

    /// <summary>Mars ping: apply a queued echo (target may have died meanwhile).</summary>
    public static void ApplyEcho(EnemyHealth target, int amount)
    {
        if (target == null || target.IsDead) return;
        Echoes++;
        EffectDamage(target, amount);
    }

    static void Say(GameObject hero, string key)
    {
        if (!Application.isPlaying || hero == null) return;
        DiabloJuice.ShowText(hero.transform.position + Vector3.up * 2.2f, Loc.T(key), DiabloPalette.Rarity(ItemRarity.Unique), 0.9f);
    }

    public static void ResetRun()
    {
        Echoes = Cones = Tweets = Refusals = Decoys = SecondLives = MoatTicks = 0;
        ForceDecoy = null;
        applyingEffect = false;
    }
}

/// <summary>Orb-scanner mark on an enemy: every hero's hits deal more while it lasts.</summary>
public sealed class BossUniqueEnemyMark : MonoBehaviour
{
    float scannedUntil = float.NegativeInfinity;

    public bool Scanned => Time.time < scannedUntil;

    public static BossUniqueEnemyMark For(GameObject enemy)
    {
        var mark = enemy.GetComponent<BossUniqueEnemyMark>();
        return mark != null ? mark : enemy.AddComponent<BossUniqueEnemyMark>();
    }

    public void Scan(float seconds) => scannedUntil = Mathf.Max(scannedUntil, Time.time + seconds);
}

/// <summary>
/// Per-wearer runtime state of the boss pieces: hit counters, hoarded GPUs,
/// hype, jacket charge, rlhf stacks, timers and the echo queue. Dies with the
/// hero, so a reload starts clean.
/// </summary>
public sealed class BossUniqueState : MonoBehaviour
{
    public int HitCount;
    public float LastHitTime = float.NegativeInfinity;
    public int KeynoteHits;
    public int Hype;
    public int HypeResets;
    public float JacketCharge;
    public int GoldTowardHeal;
    public float NextRefusal = float.NegativeInfinity;
    public float NextSecondLife = float.NegativeInfinity;
    public float NextTweet;
    float nextMoatTick;
    float nextAuraCheck;
    int gpus;
    float lastGpuKill = float.NegativeInfinity;
    readonly List<float> rlhf = new List<float>();
    readonly List<(Vector3 at, float until)> warned = new List<(Vector3, float)>();
    readonly List<(EnemyHealth target, int amount, float at)> echoes = new List<(EnemyHealth, int, float)>();

    /// <summary>True while the FSD autopilot boosts move speed (read by <see cref="GearEffectState"/>).</summary>
    public bool Autopilot { get; private set; }

    public static BossUniqueState For(GameObject hero)
    {
        var state = hero.GetComponent<BossUniqueState>();
        if (state != null) return state;
        state = hero.AddComponent<BossUniqueState>();
        BossUniqueEffects.Install();
        state.NextTweet = Time.time + BalanceTable.TimelineInterval;
        return state;
    }

    // ---- compute censer
    public void HoardGpu(float now)
    {
        if (now - lastGpuKill > BalanceTable.CenserHoldSeconds) gpus = 0;
        gpus = Mathf.Min(BalanceTable.CenserMaxGpus, gpus + 1);
        lastGpuKill = now;
    }

    public int Gpus(float now) => now - lastGpuKill > BalanceTable.CenserHoldSeconds ? 0 : gpus;

    // ---- rlhf robe
    public void AddRlhfStack(float now)
    {
        rlhf.RemoveAll(t => t <= now);
        if (rlhf.Count >= BalanceTable.RlhfMaxStacks) rlhf.RemoveAt(0);
        rlhf.Add(now + BalanceTable.RlhfSeconds);
    }

    public int RlhfStacks(float now)
    {
        int n = 0;
        foreach (var t in rlhf) if (t > now) n++;
        return n;
    }

    // ---- constitution lantern: flagged attackers (by the position they strike from)
    const float WarnMatchRadius = 0.75f;

    public void Warn(Vector3 from, float now)
    {
        warned.RemoveAll(w => w.until <= now);
        var husk = NearestHusk(from);
        var at = husk != null ? husk.transform.position : from;
        warned.Add((at, now + BalanceTable.ConstitutionSeconds));
    }

    public bool IsWarned(Vector3 from, float now)
    {
        foreach (var w in warned)
        {
            if (w.until <= now) continue;
            var d = w.at - from;
            d.y = 0f;
            if (d.magnitude <= WarnMatchRadius + 1.5f) return true;
        }
        return false;
    }

    static GameObject NearestHusk(Vector3 pos)
    {
        GameObject best = null;
        float bestD = WarnMatchRadius;
        foreach (var enemy in BossUniqueEffects.LivingHusks())
        {
            var d = enemy.transform.position - pos;
            d.y = 0f;
            if (d.magnitude > bestD) continue;
            bestD = d.magnitude;
            best = enemy.gameObject;
        }
        return best;
    }

    // ---- mars ping
    public void QueueEcho(EnemyHealth target, int amount) =>
        echoes.Add((target, amount, Time.time + BalanceTable.MarsPingDelay));

    public int PendingEchoes => echoes.Count;

    /// <summary>Apply due echoes (also called by tests with a fixed clock).</summary>
    public void FlushEchoes(float now)
    {
        for (int i = echoes.Count - 1; i >= 0; i--)
        {
            if (echoes[i].at > now) continue;
            var e = echoes[i];
            echoes.RemoveAt(i);
            BossUniqueEffects.ApplyEcho(e.target, e.amount);
        }
    }

    void Update()
    {
        var eq = GetComponent<Equipment>();
        if (eq == null) return;
        float now = Time.time;
        var pos = transform.position;
        bool authority = BossUniqueEffects.CombatAuthority();
        if (echoes.Count > 0)
        {
            if (authority) FlushEchoes(now);
            else echoes.Clear();
        }
        if (authority && BossUniqueEffects.Wears(eq, BossUniqueCatalog.TimelineCrownId) && now >= NextTweet)
        {
            NextTweet = now + BalanceTable.TimelineInterval;
            BossUniqueEffects.Tweet(pos);
        }
        if (authority && BossUniqueEffects.Wears(eq, BossUniqueCatalog.CudaMoatCrownId) && now >= nextMoatTick)
        {
            nextMoatTick = now + 1f;
            BossUniqueEffects.MoatTick(pos);
        }
        if (now >= nextAuraCheck)
        {
            nextAuraCheck = now + 0.25f;
            // Enemy movement runs on every peer, so the slow applies wherever the wearer is simulated.
            if (BossUniqueEffects.Wears(eq, BossUniqueCatalog.SlowDownSabatonsId))
                BossUniqueEffects.SlowAura(pos, 0.4f);
            var health = GetComponent<PlayerHealth>();
            Autopilot = BossUniqueEffects.Wears(eq, BossUniqueCatalog.FsdBetaBootsId)
                && (health == null || !health.IsMirror) && BossUniqueEffects.RoadClear(pos);
        }
        else if (Autopilot && !BossUniqueEffects.Wears(eq, BossUniqueCatalog.FsdBetaBootsId))
            Autopilot = false;
    }

    /// <summary>Re-evaluate the autopilot now (tests).</summary>
    public void RefreshAutopilot()
    {
        nextAuraCheck = 0f;
        Update();
    }
}
