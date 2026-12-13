using UnityEngine;

/// <summary>
/// A3 Maude (sloplike-hero-boss-redesign D7/D8/D14, sloplike-story-rewrite
/// D6): Dario's human form begs the hero to slow down (3d), then transforms
/// at half HP into Maude — a sad purple spark-creature keeping his glasses
/// and holding a snail warning sign — and fights on with telegraphed charges
/// (3e). The combat bark (3f) fires once per run. Defeat books the
/// <see cref="StoryFlags.AmodeiSiTwist"/> (D6 context: the world should have
/// chased SI, not AI). Damage runs through <see cref="EnemyHealth"/>; no new
/// boss system. Satire guard D2 applies (no invented claims about the person).
/// </summary>
public sealed class MaudeBossController : MonoBehaviour, IEnemyDeathHook, IBossFormListener
{
    public const string BossName = "Maude";
    public const int MaxHP = 460;
    public const float PhaseTwoFraction = 0.5f;
    public const float AggroRange = 16f;
    public const float RamTelegraph = 0.6f;
    public const float RamChargeSpeed = 15f;
    public const float ChargeLength = 8f;
    public const float HitRadius = 1.5f;
    public const int RamDamage = 5;
    public const float RamRecover = 1.1f;
    public const float IntroToMaude = 2f;

    public enum Phase { Human, Beast, Dead }
    enum RamState { Idle, Telegraph, Charge, Recover }

    public Phase Current { get; private set; } = Phase.Human;
    /// <summary>True once the 3e transform fired (sad purple spark form).</summary>
    public bool Transformed { get; private set; }
    /// <summary>Transform announcements this run (test seam: exactly once).</summary>
    public static int BeastEntries;
    /// <summary>Ram charges this run (test seam).</summary>
    public static int Rams;
    /// <summary>Hero hits landed by ram charges (test seam).</summary>
    public static int HeroHits;
    public static int Kills;
    /// <summary>Catalog key of the current voiceline (test seam).</summary>
    public string VoicelineKey { get; private set; } = "bark.maude.3d";
    /// <summary>Resolved current voiceline in the active language.</summary>
    public string VoicelineText => Loc.T(VoicelineKey);

    RamState ram;
    float stateSince;
    float introSince = float.NegativeInfinity;
    bool introPlayed;
    bool combatBarkSaid;
    Vector3 ramDir;
    float rammed;
    bool hitThisRam;

    /// <summary>sloplike-boss-fixes F3: a boss whose spawn intro already played (earlier
    /// session) loads in the monster form and fights at once.</summary>
    void Start()
    {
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
            TickRam(Time.time, Time.deltaTime, HeroLocator.Solo());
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
        EnterRam(RamState.Idle, Time.time);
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

    /// <summary>State step with explicit time (headless-callable).</summary>
    public void TickRam(float now, float dt, Transform hero)
    {
        if (Current != Phase.Beast) return;
        switch (ram)
        {
            case RamState.Idle:
                if (hero == null) return;
                var flat = hero.position - transform.position;
                flat.y = 0f;
                if (flat.magnitude > AggroRange) return;
                if (flat.sqrMagnitude > 0.0001f) transform.rotation = Quaternion.LookRotation(flat);
                EnterRam(RamState.Telegraph, now);
                ramDir = flat.sqrMagnitude > 0.0001f ? flat.normalized : transform.forward;
                // sloplike-combat-feel: the charge lane fills over the telegraph.
                AttackTelegraph.Line(transform.position, ramDir, ChargeLength, HitRadius * 2f, RamTelegraph);
                break;
            case RamState.Telegraph:
                if (now - stateSince >= RamTelegraph)
                {
                    EnterRam(RamState.Charge, now);
                    rammed = 0f;
                    hitThisRam = false;
                    Rams++;
                }
                break;
            case RamState.Charge:
                float step = Mathf.Min(RamChargeSpeed * dt, ChargeLength - rammed);
                transform.position += ramDir * step;
                rammed += step;
                if (!hitThisRam && hero != null && Diablo.IsLocalAuthority())
                {
                    var d = hero.position - transform.position;
                    d.y = 0f;
                    if (d.magnitude <= HitRadius)
                    {
                        hitThisRam = true;
                        DamageHero(hero);
                    }
                }
                if (rammed >= ChargeLength - 0.001f) EnterRam(RamState.Recover, now);
                break;
            case RamState.Recover:
                if (now - stateSince >= RamRecover) EnterRam(RamState.Idle, now);
                break;
        }
    }

    void DamageHero(Transform hero)
    {
        if (hero == null) return;
        HeroHits++;
        int dmg = DifficultyProfile.Current.ScaleDamage(RamDamage);
        var hp = hero.GetComponent<PlayerHealth>();
        if (hp != null) hp.TakeDamage(dmg, transform.position);
        Feel.Fire(FeelEvent.PlayerHurt, hero.position, null, dmg);
    }

    void EnterRam(RamState s, float now)
    {
        ram = s;
        stateSince = now;
    }

    public void OnEnemyDeath()
    {
        if (Current == Phase.Dead) return;
        Current = Phase.Dead;
        Kills++;
        if (RunProfile.Story != null) RunProfile.Story.Flags.Add(StoryFlags.AmodeiSiTwist);
        Debug.Log("[Maude] slain, SI twist booked.");
    }

    public static void ResetRun()
    {
        BeastEntries = 0;
        Rams = 0;
        HeroHits = 0;
        Kills = 0;
    }
}
