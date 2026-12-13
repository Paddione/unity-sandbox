using UnityEngine;

/// <summary>
/// A2 Altman (sloplike-hero-boss-redesign D7/D8/D13, sloplike-story-rewrite
/// D4/D5): the human Speicherbaron walks through Akt II three times without
/// fighting (<see cref="StoryFlags.AltmanVisits"/>, barks 2a-2c), then the
/// spawn intro transforms him into RAM Altman (DIMMs for horns, sweater wool
/// for fleece) and the Ram phase fights with telegraphed charges. Defeat
/// books the <see cref="StoryFlags.ActuallyIndians"/> reveal (D5: Altman
/// speaks it himself). Damage runs through <see cref="EnemyHealth"/> (the
/// kill itself is booked there); no new boss system. Satire guard D2: the
/// reveal targets firms selling human click-work as AI; the workers appear
/// as normal, competent people, no accent jokes, no ethnic stereotypes.
/// </summary>
public sealed class AltmanBossController : MonoBehaviour, IEnemyDeathHook, IBossFormListener
{
    public const string BossName = "Altman";
    public const int MaxHP = 380;
    public const float AggroRange = 16f;
    public const float RamTelegraph = 0.6f;
    public const float RamChargeSpeed = 15f;
    public const float ChargeLength = 8f;
    public const float HitRadius = 1.5f;
    public const int RamDamage = 5;
    public const float RamRecover = 1.1f;
    public const float IntroToRam = 2f;

    public enum Phase { Human, Ram, Dead }
    enum RamState { Idle, Telegraph, Charge, Recover }

    public Phase Current { get; private set; } = Phase.Human;
    /// <summary>No-fight visits so far (test seam: 2a/2b/2c in order).</summary>
    public int VisitCount { get; private set; }
    /// <summary>Catalog key of the current voiceline (test seam).</summary>
    public string VoicelineKey { get; private set; } = "bark.altman.2a";
    /// <summary>Resolved current voiceline in the active language.</summary>
    public string VoicelineText => Loc.T(VoicelineKey);
    /// <summary>Transform announcements this run (test seam: exactly once).</summary>
    public static int RamEntries;
    /// <summary>Ram charges this run (test seam).</summary>
    public static int Rams;
    /// <summary>Hero hits landed by ram charges (test seam).</summary>
    public static int HeroHits;
    public static int Kills;

    RamState ram;
    float stateSince;
    float introSince = float.NegativeInfinity;
    bool introPlayed;
    Vector3 ramDir;
    float rammed;
    bool hitThisRam;

    /// <summary>sloplike-boss-fixes F3: a boss whose spawn intro already played (earlier
    /// session) loads in the monster form and fights at once.</summary>
    void Start()
    {
        var forms = GetComponent<BossForms>();
        if (forms != null && forms.Current == BossForms.Form.Monster) TransformToRam();
    }

    /// <summary>The spawn intro transformed the human form (<see cref="BossForms"/>).</summary>
    public void OnBossTransformed() => TransformToRam();

    void ShowMonster()
    {
        var forms = GetComponent<BossForms>();
        if (forms != null && forms.Current != BossForms.Form.Monster) forms.Show(BossForms.Form.Monster);
    }

    void Update()
    {
        if (Current == Phase.Dead) return;
        if (CutsceneDirector.HoldBosses) return;
        if (Current == Phase.Human && introPlayed && Time.time - introSince >= IntroToRam)
            TransformToRam();
        if (Current == Phase.Ram) TickRam(Time.time, Time.deltaTime, HeroLocator.Solo());
    }

    /// <summary>
    /// One of the three no-fight walk-throughs (D4): books the next visit
    /// flag in order and plays its bark. True while a visit fired.
    /// </summary>
    public bool PlayVisit()
    {
        if (Current != Phase.Human || VisitCount >= StoryFlags.AltmanVisits.Length) return false;
        string flag = StoryFlags.AltmanVisits[VisitCount];
        if (RunProfile.Story != null) RunProfile.Story.Flags.Add(flag);
        VoicelineKey = VisitKey(VisitCount);
        VisitCount++;
        StoryBarks.Say(VoicelineKey);
        return true;
    }

    static string VisitKey(int i)
    {
        switch (i)
        {
            case 0: return "bark.altman.2a";
            case 1: return "bark.altman.2b";
            default: return "bark.altman.2c";
        }
    }

    /// <summary>Spawn intro: the human Speicherbaron appears (D8).</summary>
    public void PlaySpawnIntro()
    {
        if (introPlayed || Current != Phase.Human) return;
        introPlayed = true;
        introSince = Time.time;
        VoicelineKey = VisitCount > 0 ? VisitKey(VisitCount - 1) : "bark.altman.2a";
    }

    /// <summary>Transform into RAM Altman (D13: DIMM horns, wool fleece).</summary>
    public void TransformToRam()
    {
        if (Current != Phase.Human) return;
        Current = Phase.Ram;
        RamEntries++;
        ShowMonster();
        EnterRam(RamState.Idle, Time.time);
        Debug.Log("[Altman] transformed to RAM.");
    }

    /// <summary>State step with explicit time (headless-callable).</summary>
    public void TickRam(float now, float dt, Transform hero)
    {
        if (Current != Phase.Ram) return;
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
        if (RunProfile.Story != null) RunProfile.Story.Flags.Add(StoryFlags.ActuallyIndians);
        StoryBarks.Say("bark.altman.reveal");
        Debug.Log("[Altman] slain, reveal booked.");
    }

    public static void ResetRun()
    {
        RamEntries = 0;
        Rams = 0;
        HeroHits = 0;
        Kills = 0;
    }
}
