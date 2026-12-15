using UnityEngine;

/// <summary>
/// Act-I Musk fight (sloplike-act-one-musk-fight D1): human form in the spawn
/// intro with voiceline 1d, transform into the car-robot with 1e, first hit or
/// collision transforms into the e-car with 1f plus the flight tweet (1g/1h),
/// then an arena chase: the car rams with warn lines until 0 HP, then the
/// victory tweet (1i) and the Act-I completion like before. Ram attacks reuse
/// the Telegraph pattern (warn line, then charge); damage runs through
/// <see cref="EnemyHealth"/>; no new boss system. The 1e gesture is fist-up
/// with back glow (<see cref="FistUp"/>, <see cref="BackGlowOn"/>): never a
/// raised-arm salute (D5). Models: human v3, robot v2, car v1 as
/// <see cref="BossForms"/> groups (human, monster = robot, car); every phase
/// change shows the matching group.
/// </summary>
public sealed class MuskBossController : MonoBehaviour, IEnemyDeathHook
{
    public const int MaxHP = 560; // sloplike-balance-progression: was 320; 640 outlasted the Kindled phase budget
    public const string BossName = "Musk";
    public const float AggroRange = 18f;
    public const float RobotTelegraph = 0.7f;
    public const float RobotChargeSpeed = 14f;
    public const float CarTelegraph = 0.5f;
    public const float CarChargeSpeed = 18f;
    public const float ChargeLength = 9f;
    public const float HitRadius = 1.5f;
    public const int RamDamage = 5;
    public const float RamRecover = 1.2f;
    public const float IntroToRobot = 2f;
    // sloplike-boss-signature-fights, phases per the story-throughline boss
    // profile: phase 1 (above PhaseTwoFraction) tweet salvos land after a Mars
    // ping while the car rams straight; phase 2 (at or below) the FSD ram
    // disengages after FsdCutoff of the lane and drifts off it, no more posts.
    public const float PhaseTwoFraction = 0.6f;
    public const float FsdCutoff = 0.6f;
    public const float FsdDriftDegrees = 35f;
    public const float FsdDriftSpeedMul = 0.55f;
    public const float TweetInterval = 4.5f;
    public const float MarsPing = 1.3f;
    public const float TweetRadius = 1.5f;
    public const float TweetSpread = 2.4f;
    public const int TweetsPerSalvo = 3;

    public enum Phase { Human, Robot, Car, Dead }
    enum RamState { Idle, Telegraph, Charge, Recover }

    public Phase Current { get; private set; } = Phase.Human;
    /// <summary>1e gesture: fist up like the rocket launch (D5: no salute).</summary>
    public bool FistUp { get; private set; }
    /// <summary>1e effect: back glow fires before the ram.</summary>
    public bool BackGlowOn { get; private set; }
    /// <summary>Catalog key of the current voiceline (test seam: 1d/1e/1f).</summary>
    public string VoicelineKey { get; private set; } = "musk.line.1d";
    /// <summary>Resolved current voiceline in the active language.</summary>
    public string VoicelineText => Loc.T(VoicelineKey);
    /// <summary>Warn line currently drawn (test seam: chase rams).</summary>
    public bool TelegraphVisible => line != null && line.gameObject.activeSelf;

    public static int Kills;
    public static int RobotEntries;
    public static int CarEntries;
    public static int Rams;
    public static int HeroHits;
    public static int FsdDisengages;
    public static int TweetSalvos;

    RamState ram;
    bool fsdOff;
    float hpFraction = 1f;
    float lastTweet = float.NegativeInfinity;
    readonly System.Collections.Generic.HashSet<string> said = new System.Collections.Generic.HashSet<string>();
    /// <summary>True while the current ram drifts with FSD off (test seam).</summary>
    public bool FsdOff => fsdOff;
    /// <summary>Phase 2 of the fight: FSD rams instead of tweet salvos.</summary>
    public bool PhaseTwo => hpFraction <= PhaseTwoFraction;
    float stateSince;
    float introSince = float.NegativeInfinity;
    bool introPlayed;
    Vector3 ramDir;
    float rammed;
    bool hitThisRam;
    bool carFromHit;
    Transform line;

    void Update()
    {
        if (Current == Phase.Dead) return;
        if (CutsceneDirector.HoldBosses) return;
        var hp = GetComponent<EnemyHealth>();
        if (hp == null) return;
        // First hit anywhere in robot form: transform and flee (D4 1f).
        if (Current == Phase.Robot && hp.CurrentHP < hp.maxHP) TransformToCar(true);
        // sloplike-act-one-single-boss: the fight opens when the hero comes in range
        // (ActBossGate wakes Musk and plays intro.musk first).
        if (Current == Phase.Human && !introPlayed && HeroInRange(HeroLocator.Solo())) PlaySpawnIntro();
        if (Current == Phase.Human && introPlayed && Time.time - introSince >= IntroToRobot)
            TransformToRobot();
        hpFraction = hp.HPFraction();
        if (Current == Phase.Robot || Current == Phase.Car) TickRam(Time.time, Time.deltaTime, HeroLocator.Solo());
        if ((Current == Phase.Robot || Current == Phase.Car) && BossSignatureRelay.Authority(gameObject))
            TickTweets(Time.time, hpFraction, SignatureTargets.Nearest(transform.position));
    }

    /// <summary>Tweet salvo step (headless-callable), phase 1 only: three cards land after the Mars ping.</summary>
    public bool TickTweets(float now, float hpFraction, Transform hero)
    {
        if (Current != Phase.Robot && Current != Phase.Car) return false;
        if (hpFraction <= PhaseTwoFraction || hero == null) return false;
        if (KilnLayout.PlazaSafe(hero.position)) return false;
        var flat = hero.position - transform.position;
        flat.y = 0f;
        if (flat.magnitude > AggroRange || now - lastTweet < TweetInterval) return false;
        lastTweet = now;
        TweetSalvos++;
        var across = Vector3.Cross(Vector3.up, SignatureSpec.Flat(flat));
        for (int i = 0; i < TweetsPerSalvo; i++)
        {
            float off = (i - (TweetsPerSalvo - 1) * 0.5f) * TweetSpread;
            var at = hero.position + across * off;
            at.y = transform.position.y;
            BossSignatureRelay.Cast(gameObject,
                SignatureSpec.Ring(at, TweetRadius, MarsPing, BalanceTable.MuskTweetDamage));
        }
        BossSignatureCatalog.Announce(said, "musk.tweets");
        return true;
    }

    /// <summary>Spawn intro: human form with voiceline 1d; robot follows.</summary>
    public void PlaySpawnIntro()
    {
        if (introPlayed || Current != Phase.Human) return;
        introPlayed = true;
        introSince = Time.time;
        VoicelineKey = "musk.line.1d";
    }

    /// <summary>Transform into the car-robot: voiceline 1e, fist up, back glow.</summary>
    public void TransformToRobot()
    {
        if (Current != Phase.Human) return;
        Current = Phase.Robot;
        RobotEntries++;
        FistUp = true;
        BackGlowOn = true;
        VoicelineKey = "musk.line.1e";
        ShowForm(BossForms.Form.Monster);
        EnterRam(RamState.Idle, Time.time);
        Debug.Log("[Musk] transformed to robot.");
    }

    /// <summary>Hero contact during a robot ram: damage plus transform (D4 1f).</summary>
    public void NotifyHeroContact(Transform hero)
    {
        if (Current != Phase.Robot) return;
        DamageHero(hero);
        TransformToCar(false);
    }

    /// <summary>Transform into the e-car and flee: voiceline 1f, flight tweet.</summary>
    public void TransformToCar(bool fromHit)
    {
        if (Current != Phase.Robot) return;
        Current = Phase.Car;
        CarEntries++;
        carFromHit = fromHit;
        FistUp = false;
        VoicelineKey = "musk.line.1f";
        ShowForm(BossForms.Form.Car);
        MuskTweetCard.ShowFlightTweet();
        CutsceneDirector.TryStartPhaseTwoShowcase("intro.musk", Time.time);
        EnterRam(RamState.Idle, Time.time);
        Debug.Log("[Musk] transformed to car.");
    }

    bool HeroInRange(Transform hero)
    {
        if (hero == null || KilnLayout.PlazaSafe(hero.position)) return false; // fair-fights arrival plaza
        var flat = hero.position - transform.position;
        flat.y = 0f;
        return flat.magnitude <= AggroRange;
    }

    /// <summary>Test seam: was the car form reached by a hit (vs collision).</summary>
    public bool CarFromHit => carFromHit;

    /// <summary>State step with explicit time and HP fraction (headless-callable).</summary>
    public void TickRam(float now, float dt, Transform hero, float hpFraction)
    {
        this.hpFraction = hpFraction;
        TickRam(now, dt, hero);
    }

    /// <summary>State step with explicit time (headless-callable), HP fraction from the last frame.</summary>
    public void TickRam(float now, float dt, Transform hero)
    {
        if (Current != Phase.Robot && Current != Phase.Car) return;
        float telegraph = Current == Phase.Car ? CarTelegraph : RobotTelegraph;
        float speed = Current == Phase.Car ? CarChargeSpeed : RobotChargeSpeed;
        switch (ram)
        {
            case RamState.Idle:
                if (hero == null || KilnLayout.PlazaSafe(hero.position)) return;
                var flat = hero.position - transform.position;
                flat.y = 0f;
                if (flat.magnitude > AggroRange) return;
                if (flat.sqrMagnitude > 0.0001f) transform.rotation = Quaternion.LookRotation(flat);
                EnterRam(RamState.Telegraph, now);
                ramDir = flat.sqrMagnitude > 0.0001f ? flat.normalized : transform.forward;
                ShowLine(true, TelegraphWidth());
                break;
            case RamState.Telegraph:
                if (now - stateSince >= telegraph)
                {
                    EnterRam(RamState.Charge, now);
                    rammed = 0f;
                    hitThisRam = false;
                    fsdOff = false;
                    Rams++;
                    ShowLine(false, 0f);
                }
                break;
            case RamState.Charge:
                if (Current == Phase.Car && PhaseTwo && !fsdOff && rammed >= ChargeLength * FsdCutoff)
                {
                    // FSD disengages short of the target: the car drifts off the promised lane.
                    fsdOff = true;
                    FsdDisengages++;
                    float side = FsdDisengages % 2 == 0 ? FsdDriftDegrees : -FsdDriftDegrees;
                    ramDir = Quaternion.Euler(0f, side, 0f) * ramDir;
                    if (BossSignatureRelay.Authority(gameObject)) BossSignatureCatalog.Announce(said, "musk.fsd");
                }
                float step = Mathf.Min(speed * (fsdOff ? FsdDriftSpeedMul : 1f) * dt, ChargeLength - rammed);
                transform.position += ramDir * step;
                rammed += step;
                if (!hitThisRam && hero != null && Diablo.IsLocalAuthority())
                {
                    var d = hero.position - transform.position;
                    d.y = 0f;
                    if (d.magnitude <= HitRadius)
                    {
                        hitThisRam = true;
                        if (Current == Phase.Robot) NotifyHeroContact(hero);
                        else DamageHero(hero);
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

    void ShowForm(BossForms.Form f)
    {
        var forms = GetComponent<BossForms>();
        if (forms != null) forms.Show(f);
    }

    void EnterRam(RamState s, float now)
    {
        ram = s;
        stateSince = now;
    }

    static readonly Color RamLaneColor = new Color(1f, 0.4f, 0.1f);
    static readonly Color FsdLaneColor = new Color(0.25f, 0.7f, 1f);

    float TelegraphWidth() => Current == Phase.Car ? 0.35f : 0.2f;

    void ShowLine(bool on, float width)
    {
        if (!Application.isPlaying) return;
        if (on && line == null)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = "MuskRamTelegraph";
            Destroy(go.GetComponent<Collider>());
            var r = go.GetComponent<Renderer>();
            var shader = Shader.Find("Universal Render Pipeline/Lit");
            if (r != null && shader != null)
            {
                var m = new Material(shader) { color = new Color(1f, 0.4f, 0.1f) };
                m.EnableKeyword("_EMISSION");
                m.SetColor("_EmissionColor", new Color(1f, 0.35f, 0.08f) * 1.5f);
                r.sharedMaterial = m;
            }
            line = go.transform;
        }
        if (line == null) return;
        line.gameObject.SetActive(on);
        if (on)
        {
            // Phase 2 paints the lane in autopilot blue: FSD promises the whole lane and drops out.
            var lr = line.GetComponent<Renderer>();
            if (lr != null && lr.sharedMaterial != null)
            {
                var c = PhaseTwo ? FsdLaneColor : RamLaneColor;
                lr.sharedMaterial.color = c;
                lr.sharedMaterial.SetColor("_EmissionColor", c * 1.5f);
            }
            line.position = transform.position + ramDir * (ChargeLength * 0.5f) + Vector3.up * 0.05f;
            line.rotation = Quaternion.LookRotation(ramDir);
            line.localScale = new Vector3(width, 0.02f, ChargeLength);
        }
    }

    void OnDestroy()
    {
        if (line != null) Destroy(line.gameObject);
    }

    public void OnEnemyDeath()
    {
        if (Current == Phase.Dead) return;
        Current = Phase.Dead;
        Kills++;
        BossUniqueDrops.OnBossKilled(BossUniqueCatalog.Boss.Musk, transform.position);
        MuskTweetCard.ShowVictoryTweet();
        var hero = GameObject.Find(DiabloNetworkPlayer.HeroName);
        bool completed = RunProfile.Act.CompleteAct();
        if (RunProfile.Act.ActOneComplete) SpellbookGate.OnActOneComplete();
        Debug.Log("[Musk] slain.");
        if (completed && hero != null && Diablo.IsLocalAuthority())
        {
            try { KindledFinaleReward.OnActOneBossKill(hero); }
            catch (System.Exception e) { Debug.LogWarning($"[Musk] reward failed: {e.Message}"); }
            SaveService.SaveNow(hero);
        }
        var relay = DiabloNetworkPlayer.HostRelay();
        if (relay != null) relay.BroadcastActBossKill();
        SessionComplete.ShowActComplete(hero);
    }

    public static void ResetRun()
    {
        Kills = 0;
        RobotEntries = 0;
        CarEntries = 0;
        Rams = 0;
        HeroHits = 0;
        FsdDisengages = 0;
        TweetSalvos = 0;
    }
}
