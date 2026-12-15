using UnityEngine;

/// <summary>
/// A3 Maude (sloplike-hero-boss-redesign D7/D8/D14, sloplike-story-rewrite
/// D6): Dario's human form begs the hero to slow down (3d), then transforms
/// at half HP into Maude — a sad purple spark-creature keeping his glasses
/// and holding a snail warning sign — and fights with her signatures: please-slower fields, then safety-report
/// walls that refuse skills (sloplike-boss-signature-fights, 3e). The combat bark (3f) fires once per run. Defeat books the
/// <see cref="StoryFlags.AmodeiSiTwist"/> (D6 context: the world should have
/// chased SI, not AI). Damage runs through <see cref="EnemyHealth"/>; no new
/// boss system. Satire guard D2 applies (no invented claims about the person).
/// </summary>
public sealed class MaudeBossController : MonoBehaviour, IEnemyDeathHook, IBossFormListener
{
    public const string BossName = "Maude";
    public const int MaxHP = BalanceTable.ThewesHP;
    public const float PhaseTwoFraction = 0.5f;
    public const float AggroRange = 16f;
    public const float IntroToMaude = 2f;
    // sloplike-boss-signature-fights: above WallFraction "please slower" fields
    // slow the hero; below it walls of safety-report pages refuse skills.
    // The ram stays Musk's alone (Goal D3).
    public const float SlowInterval = 4f;
    public const float SlowWindup = 0.8f;
    public const float SlowRadius = 3f;
    public const float SlowLinger = 4f;
    public const float SlowFactor = 0.5f;
    public const float WallFraction = 0.5f;
    public const float WallInterval = 5f;
    public const float WallWindup = 0.9f;
    public const float WallLength = 9f;
    public const float WallThickness = 2.6f;
    /// <summary>The wall rises this far from the hero toward Maude: between them, where melee stands.</summary>
    public const float WallLead = 1f;
    public const float WallLinger = 4f;

    public enum Phase { Human, Beast, Dead }

    public Phase Current { get; private set; } = Phase.Human;
    /// <summary>True once the 3e transform fired (sad purple spark form).</summary>
    public bool Transformed { get; private set; }
    /// <summary>Transform announcements this run (test seam: exactly once).</summary>
    public static int BeastEntries;
    public static int Kills;
    /// <summary>Catalog key of the current voiceline (test seam).</summary>
    public string VoicelineKey { get; private set; } = "bark.maude.3d";
    /// <summary>Resolved current voiceline in the active language.</summary>
    public string VoicelineText => Loc.T(VoicelineKey);

    float introSince = float.NegativeInfinity;
    bool introPlayed;
    bool combatBarkSaid;
    float lastField = float.NegativeInfinity;
    float lastWall = float.NegativeInfinity;
    readonly System.Collections.Generic.HashSet<string> said = new System.Collections.Generic.HashSet<string>();
    /// <summary>Slow fields cast this run (test seam).</summary>
    public static int SlowFields;
    /// <summary>Safety walls cast this run (test seam).</summary>
    public static int Walls;

    /// <summary>sloplike-boss-fixes F3: a boss whose spawn intro already played (earlier
    /// session) loads in the monster form and fights at once.</summary>
    void Start()
    {
        var health = GetComponent<EnemyHealth>();
        if (health != null) health.EnsureBaseMaxHP(MaxHP);
        var forms = GetComponent<BossForms>();
        if (forms != null && forms.Current == BossForms.Form.Monster) TransformToBeast();
    }

    /// <summary>The spawn intro transformed the human form (<see cref="BossForms"/>).</summary>
    public void OnBossTransformed() => TransformToBeast();

    void ShowMonster()
    {
        var forms = GetComponent<BossForms>();
        if (forms != null && forms.Current != BossForms.Form.Monster) forms.Show(BossForms.Form.Monster);
    }

    void Update()
    {
        if (Current == Phase.Dead) return;
        if (CutsceneDirector.HoldBosses) return;
        var hp = GetComponent<EnemyHealth>();
        if (Current == Phase.Human && introPlayed && Time.time - introSince >= IntroToMaude)
            TransformToBeast();
        else if (Current == Phase.Human && hp != null && hp.HPFraction() <= PhaseTwoFraction)
            TransformToBeast();
        if (Current == Phase.Beast)
        {
            if (!combatBarkSaid) SayCombatBark();
            if (BossSignatureRelay.Authority(gameObject))
                TickSignatures(Time.time, hp != null ? hp.HPFraction() : 1f,
                    SignatureTargets.Nearest(transform.position));
        }
    }

    /// <summary>Spawn intro: the human form pleads to slow down (3d).</summary>
    public void PlaySpawnIntro()
    {
        if (introPlayed || Current != Phase.Human) return;
        introPlayed = true;
        introSince = Time.time;
        VoicelineKey = "bark.maude.3d";
        StoryBarks.Say(VoicelineKey);
    }

    /// <summary>Transform into Maude at half HP, exactly once (3e).</summary>
    public void TransformToBeast()
    {
        if (Current != Phase.Human) return;
        Current = Phase.Beast;
        Transformed = true;
        ShowMonster();
        BeastEntries++;
        VoicelineKey = "bark.maude.3e";
        StoryBarks.Say(VoicelineKey);
        Debug.Log("[Maude] transformed to the sad spark.");
    }

    /// <summary>Combat bark (3f): slow down, let SI figure it out. Once per run.</summary>
    public bool SayCombatBark()
    {
        if (combatBarkSaid || Current != Phase.Beast) return false;
        combatBarkSaid = true;
        VoicelineKey = "bark.maude.3f";
        StoryBarks.Say(VoicelineKey);
        return true;
    }

    /// <summary>Signature step (headless-callable): slow fields above half HP, safety walls below.</summary>
    public bool TickSignatures(float now, float hpFraction, Transform hero)
    {
        if (Current != Phase.Beast || hero == null) return false;
        var flat = hero.position - transform.position;
        flat.y = 0f;
        if (flat.magnitude > AggroRange) return false;
        var at = hero.position;
        at.y = transform.position.y;
        if (hpFraction > WallFraction)
        {
            if (now - lastField < SlowInterval) return false;
            lastField = now;
            SlowFields++;
            BossSignatureRelay.Cast(gameObject, SignatureSpec.Ring(at, SlowRadius, SlowWindup,
                BalanceTable.MaudeSlowDamage, SignatureEffect.Slow, SlowFactor, SlowLinger));
            BossSignatureCatalog.Announce(said, "maude.slow");
            return true;
        }
        if (now - lastWall < WallInterval) return false;
        lastWall = now;
        Walls++;
        var wallAt = at - flat.normalized * Mathf.Min(WallLead, flat.magnitude * 0.5f);
        BossSignatureRelay.Cast(gameObject, SignatureSpec.Wall(wallAt, flat, WallLength, WallThickness, WallWindup,
            BalanceTable.MaudeWallDamage, SignatureEffect.SkillLock, 0.3f, WallLinger));
        BossSignatureCatalog.Announce(said, "maude.wall");
        return true;
    }

    public void OnEnemyDeath()
    {
        if (Current == Phase.Dead) return;
        Current = Phase.Dead;
        Kills++;
        BossUniqueDrops.OnBossKilled(BossUniqueCatalog.Boss.Maude, transform.position);
        if (RunProfile.Story != null) RunProfile.Story.Flags.Add(StoryFlags.AmodeiSiTwist);
        Debug.Log("[Maude] slain, SI twist booked.");
    }

    public static void ResetRun()
    {
        BeastEntries = 0;
        SlowFields = 0;
        Walls = 0;
        Kills = 0;
    }
}
