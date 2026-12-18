using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

/// <summary>
/// In-engine cutscenes (diablo-cutscene-pipeline): boss introductions and
/// main-quest dialogue highlights. A static,
/// headless-callable state machine in the style of <see cref="ZoneGate"/>
/// (explicit time, <see cref="ResetRun"/> seam) plus a thin per-frame
/// <see cref="Tick"/> hook from <see cref="StoryDirector"/>.
///
/// Act bosses (sloplike-act-boss-gating, see <see cref="ActBossGate"/>) skip the
/// arena trigger: they appear once their act's other quests are done and the
/// spawn cutscene (<see cref="TryStartSpawnIntro"/>) cuts the camera to them.
/// Boss intro: hero enters the arena trigger once per run — letterbox bars +
/// boss name banner, camera dolly to a side framing, boss roar; movement and
/// hero attacks freeze, the boss holds (see <see cref="HoldBosses"/>), skip
/// (space/esc/click) or timeout releases everything and the fight starts.
/// Ability showcases (diablo-ability-showcases): the intro is extended to
/// 8–12 s and the boss demonstrates each phase-1 signature ability once as a
/// harmless presentation cast (telegraph/VFX only, never damage) without any
/// caption (players read it from the animation); at phase 2 a ~4 s showcase repeats the pattern for the
/// new abilities while the boss holds and the hero keeps full control.
/// Dialogue highlight: main-quest talks (see <see cref="StoryDirector.TryOpenTalk"/>)
/// play inside the same letterbox and auto-advance on the voice length; the
/// existing close path (and its booking) is untouched.
/// </summary>
public static class CutsceneDirector
{
    /// <summary>Boss intro hookup: anchor is the boss GameObject name in the scene.</summary>
    public struct BossIntro
    {
        public string id;
        public string anchorName;
        public float triggerRange;
        public string bannerKey;
        public float duration;
        /// <summary>Localized caption keys of the phase-1 abilities showcased in the intro.</summary>
        public string[] phaseOneAbilities;
        /// <summary>Localized caption keys of the phase-2 abilities showcased at the phase change.</summary>
        public string[] phaseTwoAbilities;
        /// <summary>Played-set id of the phase-2 showcase (once per run, ResetRun re-arms).</summary>
        public string phaseTwoId;
        public float phaseTwoDuration;
    }

    public static readonly BossIntro[] BossIntros =
    {
        new BossIntro { id = "intro.abbot", anchorName = BossController.BossName, triggerRange = 12f, bannerKey = "name.enemy.abbot", duration = 9f,
            phaseOneAbilities = new[] { "cutscene.ability.abbot.slam", "cutscene.ability.abbot.combo" },
            phaseTwoAbilities = new[] { "cutscene.ability.abbot.summon", "cutscene.ability.abbot.firefan" },
            phaseTwoId = "phase2.abbot", phaseTwoDuration = 4f },
        // sloplike-act-one-single-boss: Musk is the single Act-I boss; the car chase is his phase 2.
        new BossIntro { id = "intro.musk", anchorName = KilnLayout.ActBossName, triggerRange = 24f, bannerKey = "npc.musk.name", duration = 9f,
            phaseOneAbilities = new[] { "cutscene.ability.musk.ram" },
            phaseTwoAbilities = new[] { "cutscene.ability.musk.car" },
            phaseTwoId = "phase2.musk", phaseTwoDuration = 4f },
        new BossIntro { id = "intro.glasswright", anchorName = GlasswrightController.BossName, triggerRange = 16f, bannerKey = "name.enemy.glasswright", duration = 9f,
            phaseOneAbilities = new[] { "cutscene.ability.glasswright.lances" },
            phaseTwoAbilities = new[] { "cutscene.ability.glasswright.pillars", "cutscene.ability.glasswright.field" },
            phaseTwoId = "phase2.glasswright", phaseTwoDuration = 4f },
        // sloplike-act-boss-gating: Thewes gets the same spawn cutscene as the other act bosses.
        new BossIntro { id = "intro.thewes", anchorName = StoryIds.Thewes, triggerRange = 16f, bannerKey = "name.enemy.thewes", duration = 9f,
            phaseOneAbilities = new[] { "cutscene.ability.thewes.strike" },
            phaseTwoAbilities = new[] { "cutscene.ability.thewes.surge" },
            phaseTwoId = "phase2.thewes", phaseTwoDuration = 4f },
        // sloplike-act-four: Jensen in person (4a) becomes the Leather Leviathan; gated until h20.
        new BossIntro { id = "intro.jensen", anchorName = JensenBossController.BossName, triggerRange = 16f, bannerKey = "name.enemy.jensen", duration = 9f,
            phaseOneAbilities = new[] { "cutscene.ability.jensen.slam" },
            phaseTwoAbilities = new[] { "cutscene.ability.jensen.heat" },
            phaseTwoId = "phase2.jensen", phaseTwoDuration = 4f },
    };

    /// <summary>True while a boss intro runs: the three boss brains hold still (no aggro, no attacks).</summary>
    public static bool HoldBosses => CombatLocked || phaseTwoMode;
    public static bool CombatLocked => OwnsCamera || DiabloNetworkPlayer.GroupIntroHeld || ActBossGate.IntroPending;
    static bool groupPlayback;
    /// <summary>True while any sequence (boss intro or highlighted dialogue) runs.</summary>
    public static bool Active { get; private set; }
    /// <summary>True while a boss intro drives the camera (gameplay cameras must not overwrite it).</summary>
    public static bool OwnsCamera => Active && dialogUi == null && !phaseTwoMode;
    /// <summary>True while the running intro is an act-boss spawn cutscene (remote cut to the arena).</summary>
    public static bool SpawnMode { get; private set; }
    /// <summary>Sequence id, or "" when idle.</summary>
    public static string ActiveId { get; private set; } = "";
    /// <summary>Starts, skips and natural completions this run (test seams).</summary>
    public static int Starts, Skips, Completes;
    /// <summary>Harmless showcase casts fired this run (test seam).</summary>
    public static int ShowcaseCasts;
    /// <summary>Caption key of the most recent showcase cast, or "" (test seam).</summary>
    public static string CurrentAbilityKey { get; private set; } = "";
    static readonly Dictionary<string, int> showcaseCounts = new Dictionary<string, int>();
    static readonly HashSet<string> played = new HashSet<string>();
    static bool phaseTwoMode;
    static int showcaseStep;

    /// <summary>Showcase casts of one ability caption key this run.</summary>
    public static int ShowcaseCastCount(string key) =>
        key != null && showcaseCounts.TryGetValue(key, out var n) ? n : 0;

    // sloplike-boss-intro-spektakel: cut points, riser lead and freeze of a full intro.
    /// <summary>Second and third camera cut of a full intro (seconds after start).</summary>
    // The third cut follows the spawn transform (BossForms.transformAt 0.45 → 4.05 s, puff 0.35 s),
    // so the close-up shows the monster form instead of the transform flash.
    public const float CutTwoAt = 1.8f, CutThreeAt = 4.4f;
    /// <summary>Freeze frame with the slamming title card when the intro has no spoken line
    /// (and the earliest freeze when it has one).</summary>
    public const float SlamAt = 5.4f;
    /// <summary>Freeze of the running full intro: the spoken intro line ends exactly here.
    /// Lines longer than <see cref="SlamAt"/> push the slam back, shorter ones start late.
    /// Timed on the German clip in every language, so co-op clients wait the same time.</summary>
    public static float SlamTime { get; private set; } = SlamAt;
    /// <summary>Scale of the running full intro's beats (<see cref="SlamTime"/> / <see cref="SlamAt"/>).</summary>
    public static float Pace => SlamTime / SlamAt;
    /// <summary>Second and third cut of the running full intro.</summary>
    public static float CutTwoTime => CutTwoAt * Pace;
    public static float CutThreeTime => CutThreeAt * Pace;
    /// <summary>Length of the running sequence: the title card holds as long after the slam
    /// as in the base 9 s intro.</summary>
    public static float RunDuration { get; private set; }
    /// <summary>Spoken intro line of the running full intro ("" when none) and its start.</summary>
    public static string IntroLineKey { get; private set; } = "";
    public static float IntroLineStart { get; private set; }
    /// <summary>Slam time for an intro line of <paramref name="lineSeconds"/>.</summary>
    public static float SlamFor(float lineSeconds) => Mathf.Max(SlamAt, lineSeconds);
    /// <summary>Length of the rendered German clip of <paramref name="key"/>, 0 when none.</summary>
    public static float LineSeconds(string key)
    {
        var clip = StoryVoice.Clip(key);
        return clip != null ? clip.length : 0f;
    }
    static bool lineStarted;
    static string bannerName = "", bannerQuote = "";
    /// <summary>The riser clip peaks ~1.3 s after its start and cuts into the slam.</summary>
    public const float RiserLead = 1.3f;
    /// <summary>Camera shot of the running full intro (0 wide, 1 action, 2 close), -1 when none.</summary>
    public static int CurrentShot { get; private set; } = -1;
    /// <summary>True while the boss is frozen under the title card.</summary>
    public static bool Frozen { get; private set; }
    static int shotStep;
    static bool risered, slammed;
    static readonly List<Animator> frozenAnimators = new List<Animator>();
    static readonly List<float> frozenSpeeds = new List<float>();
    static Vector3 shakeOffset;

    static float t0;
    static float lineStart;
    static float lineWindow = 2f;
    static bool roared;
    static BossIntroTimeline timeline;
    /// <summary>Boss whose human form waits for its spawn transform (sloplike-hero-boss-redesign D8).</summary>
    static BossForms introForms;
    static Camera ownedCamera;
    static bool movementEnabled, meleeEnabled;
    static bool introVoice;
    static Vector3 camPos;
    static Quaternion camRot;
    static ThirdPersonController frozenTpc;
    static DiabloMelee frozenMelee;
    static StoryDialogUI dialogUi;
    static GameObject letterbox;
    static Text bannerText;

    /// <summary>Text on the letterbox banner, or "" when hidden (test seam: never an ability caption).</summary>
    public static string BannerText => bannerText != null && bannerText.enabled ? bannerText.text : "";

    /// <summary>Ids already played this run.</summary>
    public static bool HasPlayed(string id) => !string.IsNullOrEmpty(id) && played.Contains(id);

    /// <summary>Reset run state (scene load / headless tests).</summary>
    public static void ResetRun()
    {
        RestoreControl();
        if (letterbox != null) Object.DestroyImmediate(letterbox);
        letterbox = null;
        bannerText = null;
        Active = false;
        ActiveId = "";
        groupPlayback = false;
        dialogUi = null;
        Starts = 0;
        Skips = 0;
        Completes = 0;
        ShowcaseCasts = 0;
        CurrentAbilityKey = "";
        showcaseCounts.Clear();
        phaseTwoMode = false;
        SpawnMode = false;
        showcaseStep = 0;
        played.Clear();
        introForms = null;
        SlamTime = SlamAt;
        RunDuration = 0f;
        IntroLineKey = "";
        IntroLineStart = 0f;
        Unfreeze();
        BossTitleCard.ResetRun();
        CurrentShot = -1;
    }

    /// <summary>Per-frame hook (called from StoryDirector). Never throws into the caller.</summary>
    public static void Tick(float now)
    {
        try { TickInner(now); }
        catch (System.Exception e) { Debug.LogWarning($"[Cutscene] tick failed: {e.Message}"); }
    }

    static void TickInner(float now)
    {
        if (Active)
        {
            if (dialogUi != null) TickDialog(now);
            else TickBossIntro(now);
            return;
        }
        if (!Diablo.IsLocalAuthority() || DiabloNetworkPlayer.GroupIntroHeld) return;
        PollArenaIntros(now);
    }

    internal static void PollArenaIntros(float now)
    {
        if (Active || DiabloNetworkPlayer.GroupIntroHeld) return;
        var hero = HeroLocator.Solo();
        foreach (var intro in BossIntros)
        {
            // Act bosses introduce themselves on spawn (ActBossGate), never on arena entry.
            if (HasPlayed(intro.id) || ActBossGate.IsGated(intro.id)) continue;
            var anchor = GameObject.Find(intro.anchorName);
            if (anchor == null || !BossAlive(anchor)) continue;
            bool inRange = NearArena(hero, anchor.transform, intro.triggerRange);
            if (!inRange && Diablo.NetcodeListening())
                foreach (var player in DiabloNetworkPlayer.Live)
                    if (player && NearArena(player.transform, anchor.transform, intro.triggerRange)) { inRange = true; break; }
            if (inRange) TryStartBossIntro(intro.id, now);
        }
    }

    static bool NearArena(Transform hero, Transform boss, float range)
    {
        if (!hero) return false;
        var d = boss.position - hero.position;
        d.y = 0f;
        return d.sqrMagnitude <= range * range;
    }

    static bool BossAlive(GameObject anchor)
    {
        var hp = anchor.GetComponent<EnemyHealth>();
        return hp == null || hp.HPFraction() > 0f;
    }

    /// <summary>Headless-callable boss intro start. False when busy, unknown id or already played.</summary>
    public static bool TryStartBossIntro(string id, float now)
    {
        if (Active) return false;
        int idx = IndexOf(id);
        if (idx < 0 || HasPlayed(id)) return false;
        var intro = BossIntros[idx];
        var anchor = GameObject.Find(intro.anchorName);
        if (anchor == null || !BossAlive(anchor)) return false;
        var hero = HeroLocator.Solo();
        if (Diablo.NetcodeListening()) return DiabloNetworkPlayer.BeginGroupIntro(idx);
        if (hero == null) return false;
        StartSequence(intro, id, anchor, hero, now, phaseTwo: false);
        return true;
    }

    /// <summary>
    /// sloplike-act-boss-gating: spawn cutscene of an act boss. Cuts the
    /// camera to the boss wherever the hero stands (gameplay angle, closer),
    /// shows each phase-1 ability as a harmless cast without any caption and
    /// returns to the hero. False when busy, unknown id, already played or the
    /// boss is missing/dead.
    /// </summary>
    public static bool TryStartSpawnIntro(string id, float now)
    {
        if (Active) return false;
        int idx = IndexOf(id);
        if (idx < 0 || HasPlayed(id)) return false;
        var intro = BossIntros[idx];
        var anchor = GameObject.Find(intro.anchorName);
        if (anchor == null || !BossAlive(anchor)) return false;
        var hero = HeroLocator.Solo();
        if (Diablo.NetcodeListening()) return DiabloNetworkPlayer.BeginGroupIntro(idx);
        SpawnMode = true;
        StartSequence(intro, id, anchor, hero, now, phaseTwo: false);
        return true;
    }

    internal static void GroupWatched(string id)
    {
        played.Add(id); // Dedicated authority has no local presentation.
        ActBossGate.MarkWatched(id);
    }

    public static void PlayGroupIntro(int index, float now)
    {
        if (Active || index < 0 || index >= BossIntros.Length) return;
        var intro = BossIntros[index];
        var boss = GameObject.Find(intro.anchorName);
        var hero = HeroLocator.Solo();
        if (!boss || !hero) return; // Local scene synchronization can arrive after the ticket.
        groupPlayback = true;
        SpawnMode = ActBossGate.IsGated(intro.id);
        StartSequence(intro, intro.id, boss, hero, now, false);
    }

    // Fit the currently visible form inside the letterbox. Bounds change substantially
    // when the human speaker transforms, so fit again for the second shot.
    internal static void FrameShot(Camera lens, Transform shot, Transform actor, Bounds bounds,
        bool action, float progress, out float orthoSize) =>
        FrameShot(lens, shot, actor, bounds, action ? 1 : 0, progress, out orthoSize);

    /// <summary>Shot 0 wide side framing, 1 high action angle, 2 low close-up on the upper body.</summary>
    internal static void FrameShot(Camera lens, Transform shot, Transform actor, Bounds bounds,
        int shotIndex, float progress, out float orthoSize)
    {
        bool action = shotIndex == 1;
        var facing = Vector3.ProjectOnPlane(actor.forward, Vector3.up).normalized;
        if (facing == Vector3.zero) facing = Vector3.forward;
        float yaw = shotIndex == 2 ? 6f : action ? 32f : -18f;
        float rise = shotIndex == 2 ? 0.12f : action ? 0.60f : 0.32f;
        var direction = Quaternion.AngleAxis(yaw, Vector3.up) * facing;
        var offset = (direction + Vector3.up * rise).normalized;
        if (action) bounds.Encapsulate(actor.position + facing * 3f);
        if (shotIndex == 2)
        {
            // Close-up: head and shoulders, the upper 55 % of the visible form.
            var min = bounds.min;
            min.y = Mathf.Lerp(bounds.min.y, bounds.max.y, 0.45f);
            bounds.SetMinMax(min, bounds.max);
        }
        var focus = bounds.center;
        var rotation = Quaternion.LookRotation(-offset);
        var inv = Quaternion.Inverse(rotation);
        float slope = Mathf.Tan(lens.fieldOfView * Mathf.Deg2Rad * 0.5f);
        float distance = 3.5f;
        orthoSize = 1.6f;
        for (int i = 0; i < 8; ++i)
        {
            var ext = bounds.extents;
            var corner = inv * new Vector3((i & 1) == 0 ? -ext.x : ext.x,
                (i & 2) == 0 ? -ext.y : ext.y, (i & 4) == 0 ? -ext.z : ext.z);
            float fit = Mathf.Max(Mathf.Abs(corner.y) / 0.63f,
                Mathf.Abs(corner.x) / (0.82f * Mathf.Max(0.1f, lens.aspect)));
            distance = Mathf.Max(distance, fit / Mathf.Max(0.01f, slope) - corner.z, lens.nearClipPlane + 0.3f - corner.z);
            orthoSize = Mathf.Max(orthoSize, fit);
        }
        var push = shotIndex == 2
            ? Mathf.Lerp(1.05f, 0.92f, Mathf.SmoothStep(0f, 1f, progress))
            : Mathf.Lerp(1.13f, 1f, Mathf.SmoothStep(0f, 1f, progress));
        orthoSize *= push;
        var position = focus + offset * distance * push;
        if (shotIndex == 2)
        {
            // Close-up keeps the boss in the right third: the title card fills the left.
            float halfWidth = (lens.orthographic ? orthoSize : distance * push * slope) * Mathf.Max(0.1f, lens.aspect);
            position -= rotation * Vector3.right * (halfWidth * 0.38f);
        }
        shot.SetPositionAndRotation(position, rotation);
    }

    internal static Bounds VisibleBounds(Transform actor, Renderer[] renderers)
    {
        Bounds bounds = default;
        bool found = false;
        foreach (var r in renderers)
        {
            if (!r || !r.enabled || !r.gameObject.activeInHierarchy ||
                (!(r is SkinnedMeshRenderer) && !(r is MeshRenderer))) continue;
            if (found) bounds.Encapsulate(r.bounds);
            else { bounds = r.bounds; found = true; }
        }
        return found ? bounds : new Bounds(actor.position + Vector3.up * 1.2f, new Vector3(1.6f, 2.4f, 1.6f));
    }

    static Renderer[] actorRenderers;
    static float savedOrtho;
    static void FrameActor(Transform actor, bool action, float progress) => FrameActor(actor, action ? 1 : 0, progress);

    static void FrameActor(Transform actor, int shot, float progress)
    {
        FrameShot(ownedCamera, ownedCamera.transform, actor, VisibleBounds(actor, actorRenderers), shot, progress, out var size);
        if (ownedCamera.orthographic) ownedCamera.orthographicSize = size;
    }

    /// <summary>Headless-callable phase-2 showcase, called from each boss's EnterPhaseTwo.
    /// False when busy, unknown intro id or already played this run. The boss holds
    /// (HoldBosses) but the hero keeps full control and the camera stays put.</summary>
    public static bool TryStartPhaseTwoShowcase(string introId, float now)
    {
        if (Active) return false;
        int idx = IndexOf(introId);
        if (idx < 0) return false;
        var intro = BossIntros[idx];
        if (string.IsNullOrEmpty(intro.phaseTwoId) || HasPlayed(intro.phaseTwoId)) return false;
        var anchor = GameObject.Find(intro.anchorName);
        if (anchor == null || !BossAlive(anchor)) return false;
        var hero = HeroLocator.Solo();
        if (hero == null) return false;
        StartSequence(intro, intro.phaseTwoId, anchor, hero, now, phaseTwo: true);
        return true;
    }

    static void StartSequence(BossIntro intro, string sequenceId, GameObject anchor, Transform hero, float now, bool phaseTwo)
    {
        Active = true;
        ActiveId = sequenceId;
        Starts++;
        played.Add(sequenceId);
        t0 = now;
        roared = phaseTwo; // phase-2 entry already roared in EnterPhaseTwo
        phaseTwoMode = phaseTwo;
        showcaseStep = 0;
        CurrentAbilityKey = "";
        shotStep = 0;
        risered = slammed = false;
        CurrentShot = phaseTwo ? -1 : 0;
        shakeOffset = Vector3.zero;
        int bossIdx = IndexOf(intro.id);
        if (phaseTwo)
        {
            BossTitleCard.ShowMini(bossIdx, now);
            try { DiabloAudio.PlayTitleSlam(); } catch { }
        }
        else
        {
            BossTitleCard.Hide();
            try { DiabloAudio.PlayIntroWhoosh(); } catch { }
        }
        if (!phaseTwo)
        {
            if (hero != null)
            {
                frozenTpc = hero.GetComponent<ThirdPersonController>();
                if (frozenTpc != null) { movementEnabled = frozenTpc.enabled; frozenTpc.enabled = false; }
                frozenMelee = hero.GetComponent<DiabloMelee>();
                if (frozenMelee != null) { meleeEnabled = frozenMelee.enabled; frozenMelee.enabled = false; }
            }
            var cam = Camera.main;
            if (cam != null)
            {
                ownedCamera = cam;
                camPos = cam.transform.position;
                camRot = cam.transform.rotation;
                savedOrtho = cam.orthographicSize;
                ClearBossSightline(anchor.transform);
                actorRenderers = anchor.GetComponentsInChildren<Renderer>(true);
                FrameActor(anchor.transform, false, 0f);
                if (!SpawnMode && sequenceId == "intro.abbot" && Application.isPlaying && !Application.isBatchMode)
                    timeline = BossIntroTimeline.StartIntro(cam, anchor.transform, hero.position);
            }
        }
        bannerName = Loc.T(intro.bannerKey);
        bannerQuote = "";
        IntroLineKey = "";
        introForms = null;
        if (!phaseTwo && sequenceId == "intro.abbot")
        {
            IntroLineKey = BossIntroTimeline.VoiceKey;
            introVoice = !timeline; // the timeline's own audio track speaks it otherwise
        }
        if (!phaseTwo && SpawnMode)
        {
            // D8: the human form appears, says its line, then transforms (TickBossIntro).
            var forms = anchor.GetComponent<BossForms>();
            if (forms != null && forms.Has(BossForms.Form.Human) && !string.IsNullOrEmpty(forms.spawnLineKey))
            {
                introForms = forms;
                forms.BeginIntro();
                IntroLineKey = forms.spawnLineKey;
                string speaker = string.IsNullOrEmpty(forms.speakerKey) ? "" : Loc.T(forms.speakerKey) + ": ";
                bannerQuote = speaker + "„" + Loc.T(forms.spawnLineKey) + "“";
            }
        }
        // The spoken line ends exactly on the title-card slam: long lines push the slam back,
        // short ones start late. The title card then holds as long as in the base intro.
        float line = phaseTwo ? 0f : LineSeconds(IntroLineKey);
        SlamTime = phaseTwo ? SlamAt : SlamFor(line);
        // The timeline speaks from 0 and cannot start late.
        IntroLineStart = timeline ? 0f : SlamTime - line;
        RunDuration = phaseTwo ? intro.phaseTwoDuration : intro.duration + (SlamTime - SlamAt);
        lineStarted = string.IsNullOrEmpty(IntroLineKey) || timeline;
        ShowLetterbox(bannerName);
        TickIntroLine(now);
    }

    /// <summary>Starts the intro line when due; its quote stays in the banner until the slam.</summary>
    static void TickIntroLine(float now)
    {
        if (lineStarted || now - t0 < IntroLineStart) return;
        lineStarted = true;
        StoryVoice.Play(IntroLineKey);
        if (!string.IsNullOrEmpty(bannerQuote)) ShowLetterbox(bannerName + "\n" + bannerQuote);
    }

    static void TickBossIntro(float now)
    {
        int idx = IndexOfBoss(ActiveId);
        if (idx < 0) { End(false); return; }
        var intro = BossIntros[idx];
        var anchor = GameObject.Find(intro.anchorName);
        var hero = HeroLocator.Solo();
        if (anchor == null || (hero == null && !SpawnMode)) { End(false); return; }
        if (!roared)
        {
            roared = true;
            try { DiabloAudio.PlayBossRoar(); } catch { }
        }
        if (!phaseTwoMode)
        {
            TickIntroLine(now);
            TickSpectacle(anchor, now);
        }
        else BossTitleCard.Tick(now);
        // Spawn mode: casts aim at a point in front of the boss so they stay on screen.
        var bossPos = anchor.transform.position;
        var aim = SpawnMode || hero == null ? bossPos + anchor.transform.forward * 5f : hero.position;
        TickShowcaseSteps(intro, bossPos, aim, now);
        float duration = RunDuration;
        // The transform keeps its place relative to the cuts (4.05 s of a 5.4 s slam).
        if (introForms != null && now - t0 >= intro.duration * introForms.transformAt * Pace)
        {
            introForms.TransformToMonster();
            introForms = null;
        }
        bool skip = phaseTwoMode && SkipPressed();
        if (skip || now - t0 >= duration)
        {
            if (groupPlayback) DiabloNetworkPlayer.WatchedGroupIntro();
            else if (SpawnMode) ActBossGate.MarkWatched(intro.id);
            End(skip);
        }
    }

    /// <summary>Fire each due showcase cast once: harmless presentation at the boss, no caption
    /// (players read the ability from the animation; the banner keeps the boss name).</summary>
    static void TickShowcaseSteps(BossIntro intro, Vector3 bossPos, Vector3 heroPos, float now)
    {
        var abilities = phaseTwoMode ? intro.phaseTwoAbilities : intro.phaseOneAbilities;
        if (abilities == null) return;
        float duration = phaseTwoMode ? intro.phaseTwoDuration : SlamTime;
        while (showcaseStep < abilities.Length)
        {
            float at = duration * (showcaseStep + 1) / (abilities.Length + 1);
            if (now - t0 < at) break;
            string key = abilities[showcaseStep++];
            CurrentAbilityKey = key;
            ShowcaseCasts++;
            showcaseCounts[key] = ShowcaseCastCount(key) + 1;
            PlayShowcaseVisual(key, bossPos, heroPos);
        }
    }

    /// <summary>Harmless demo cast: the fight's own telegraph/VFX presentation, never damage,
    /// never a lasting add, field or projectile. Glasswright lances fire away from the hero.</summary>
    static void PlayShowcaseVisual(string key, Vector3 bossPos, Vector3 heroPos)
    {
        try
        {
            switch (key)
            {
                case "cutscene.ability.abbot.slam":
                    PresentationVfx.BossTelegraph(bossPos, BossController.SlamRadius);
                    break;
                case "cutscene.ability.abbot.combo":
                    PresentationVfx.CleaveArc(bossPos, 2.2f);
                    break;
                case "cutscene.ability.musk.ram":
                case "cutscene.ability.musk.car":
                    PresentationVfx.BossTelegraph(bossPos, MuskBossController.HitRadius * 2f);
                    PresentationVfx.CleaveArc(bossPos, 3f);
                    break;
                case "cutscene.ability.glasswright.lances":
                    {
                        var away = bossPos - heroPos;
                        away.y = 0f;
                        if (away.sqrMagnitude < 0.01f) away = Vector3.forward;
                        away.Normalize();
                        for (int i = -1; i <= 1; i++)
                            ShardLance.Spawn(bossPos, Quaternion.Euler(0f, i * GlasswrightController.LanceFanDegrees, 0f) * away, visualOnly: true);
                        break;
                    }
                case "cutscene.ability.thewes.strike":
                    PresentationVfx.CleaveArc(bossPos, 2.6f);
                    PresentationVfx.BossTelegraph(bossPos, 2.2f);
                    break;
                case "cutscene.ability.glasswright.field":
                    PresentationVfx.BossTelegraph(heroPos, 2f);
                    break;
                default: // summons, fire fan, pillars: eruption at the boss (real adds/pillars already stand)
                    PresentationVfx.PhaseTwoBurst(bossPos);
                    if (key == "cutscene.ability.abbot.firefan")
                        PresentationVfx.FireballTrail(bossPos + Vector3.up * 1.4f);
                    break;
            }
        }
        catch { }
    }

    /// <summary>Full intro beats: three cuts with whooshes, riser, then the freeze frame
    /// with the slamming title card, stinger and camera shake (P3 of the plan).</summary>
    static void TickSpectacle(GameObject anchor, float now)
    {
        float elapsed = now - t0;
        int shot = elapsed >= CutThreeTime ? 2 : elapsed >= CutTwoTime ? 1 : 0;
        if (Frozen) shot = 2;
        while (shotStep < shot)
        {
            shotStep++;
            try { DiabloAudio.PlayIntroWhoosh(); } catch { }
        }
        CurrentShot = shot;
        if (!risered && elapsed >= SlamTime - RiserLead)
        {
            risered = true;
            try { DiabloAudio.PlayIntroRiser(); } catch { }
        }
        if (!slammed && elapsed >= SlamTime)
        {
            slammed = true;
            Freeze(anchor);
            BossTitleCard.ShowFull(IndexOfBoss(ActiveId), t0 + SlamTime);
            // The line has just ended: its quote leaves with it, the painted name takes over.
            ShowLetterbox(bannerName);
            try { DiabloAudio.PlayTitleSlam(); } catch { }
            try { DiabloAudio.PlayTitleStinger(); } catch { }
        }
        BossTitleCard.Tick(now);
        if (timeline || !ownedCamera) return;
        float start = shot == 0 ? 0f : shot == 1 ? CutTwoTime : CutThreeTime;
        float end = shot == 0 ? CutTwoTime : shot == 1 ? CutThreeTime : SlamTime;
        float progress = Frozen ? 1f : (elapsed - start) / (end - start);
        FrameActor(anchor.transform, shot, progress);
        // Shake on the slam, decaying over 0.4 s.
        float since = elapsed - SlamTime;
        if (Frozen && since < 0.4f)
        {
            float amp = (1f - since / 0.4f) * 0.18f;
            shakeOffset = new Vector3(Mathf.Sin(now * 91f), Mathf.Sin(now * 77f + 1.3f), 0f) * amp;
            ownedCamera.transform.position += ownedCamera.transform.rotation * shakeOffset;
        }
    }

    /// <summary>Freeze frame: the boss's animators stop until the intro ends.</summary>
    static void Freeze(GameObject anchor)
    {
        if (Frozen || anchor == null) return;
        Frozen = true;
        foreach (var animator in anchor.GetComponentsInChildren<Animator>(true))
        {
            if (!animator) continue;
            frozenAnimators.Add(animator);
            frozenSpeeds.Add(animator.speed);
            animator.speed = 0f;
        }
    }

    static void Unfreeze()
    {
        for (int i = 0; i < frozenAnimators.Count; i++)
            if (frozenAnimators[i]) frozenAnimators[i].speed = frozenSpeeds[i];
        frozenAnimators.Clear();
        frozenSpeeds.Clear();
        Frozen = false;
    }

    static int IndexOfBoss(string sequenceId)
    {
        int idx = IndexOf(sequenceId);
        if (idx >= 0) return idx;
        for (int i = 0; i < BossIntros.Length; i++)
            if (BossIntros[i].phaseTwoId == sequenceId) return i;
        return -1;
    }

    /// <summary>Headless-callable dialogue highlight: letterbox + auto-advance on voice length.</summary>
    public static bool PlayDialog(StoryDialogUI ui, string npc)
    {
        if (Active || ui == null || !ui.IsOpen) return false;
        Active = true;
        ActiveId = "dialog." + (npc ?? "?");
        dialogUi = ui;
        Starts++;
        lineStart = Time.unscaledTime;
        lineWindow = Mathf.Max(1.2f, ui.LastLineDuration + 0.6f);
        ShowLetterbox("");
        return true;
    }

    static void TickDialog(float now)
    {
        var ui = dialogUi;
        if (ui == null || !ui.IsOpen) { End(false); return; }
        if (SkipPressed())
        {
            ui.SetOpen(false);
            End(true);
            return;
        }
        if (now - lineStart >= lineWindow)
        {
            int before = ui.LineIndex;
            ui.Advance();
            if (!ui.IsOpen) { End(false); return; }
            if (ui.LineIndex != before)
            {
                lineStart = now;
                lineWindow = Mathf.Max(1.2f, ui.LastLineDuration + 0.6f);
            }
            else { lineStart = now; }
        }
    }

    static bool SkipPressed()
    {
        var kb = Keyboard.current;
        if (kb != null && (kb.spaceKey.wasPressedThisFrame || kb.escapeKey.wasPressedThisFrame))
            return true;
        var mouse = Mouse.current;
        return mouse != null && mouse.leftButton.wasPressedThisFrame;
    }

    /// <summary>Skip the running sequence (headless-callable). False when idle.</summary>
    public static bool Skip()
    {
        if (!Active || OwnsCamera) return false;
        if (dialogUi != null) dialogUi.SetOpen(false);
        End(true);
        return true;
    }

    static void End(bool skipped)
    {
        if (skipped) Skips++;
        else Completes++;
        // Skip or cut short: the fight still only sees the monster form.
        if (introForms != null) introForms.TransformToMonster();
        introForms = null;
        Unfreeze();
        BossTitleCard.Hide();
        CurrentShot = -1;
        RestoreControl();
        HideLetterbox();
        Active = false;
        ActiveId = "";
        groupPlayback = false;
        phaseTwoMode = false;
        SpawnMode = false;
        dialogUi = null;
    }

    static readonly List<Renderer> hiddenCast = new List<Renderer>();
    static readonly List<Canvas> hiddenHud = new List<Canvas>();

    static void ClearBossSightline(Transform boss)
    {
        foreach (var enemy in Object.FindObjectsByType<EnemyHealth>(FindObjectsSortMode.None))
        {
            if (enemy.transform == boss || (enemy.transform.position - boss.position).sqrMagnitude > 900f) continue;
            foreach (var renderer in enemy.GetComponentsInChildren<Renderer>(true))
                HideFromIntro(renderer, boss);
        }
        foreach (var label in Object.FindObjectsByType<TextMesh>(FindObjectsSortMode.None))
            HideFromIntro(label.GetComponent<Renderer>(), boss);
        foreach (var canvas in Object.FindObjectsByType<Canvas>(FindObjectsSortMode.None))
        {
            if (!canvas.enabled) continue;
            switch (canvas.name)
            {
                case "SkillBarCanvas": case "LifeGlobeCanvas": case "TargetBarCanvas":
                case "MinimapCanvas": case "PartyFramesCanvas": case "StoryCanvas":
                    hiddenHud.Add(canvas);
                    canvas.gameObject.SetActive(false);
                    break;
            }
        }
    }

    static void HideFromIntro(Renderer renderer, Transform boss)
    {
        if (!renderer || renderer.forceRenderingOff || renderer.transform.IsChildOf(boss)) return;
        renderer.forceRenderingOff = true;
        hiddenCast.Add(renderer);
    }

    static void RestoreControl()
    {
        foreach (var renderer in hiddenCast)
            if (renderer) renderer.forceRenderingOff = false;
        hiddenCast.Clear();
        foreach (var canvas in hiddenHud)
            if (canvas) canvas.gameObject.SetActive(true);
        hiddenHud.Clear();
        if (introVoice && StoryVoice.lastKey == BossIntroTimeline.VoiceKey) StoryVoice.Stop();
        introVoice = false;
        if (timeline) timeline.Release();
        timeline = null;
        if (ownedCamera)
        {
            ownedCamera.transform.SetPositionAndRotation(camPos, camRot);
            ownedCamera.orthographicSize = savedOrtho;
        }
        actorRenderers = null;
        ownedCamera = null;
        if (frozenTpc != null)
        {
            try { frozenTpc.enabled = movementEnabled; } catch { }
            frozenTpc = null;
        }
        if (frozenMelee != null)
        {
            try { frozenMelee.enabled = meleeEnabled; } catch { }
            frozenMelee = null;
        }
    }

    static int IndexOf(string id)
    {
        for (int i = 0; i < BossIntros.Length; i++)
            if (BossIntros[i].id == id) return i;
        return -1;
    }

    static void ShowLetterbox(string banner)
    {
        EnsureLetterbox();
        if (bannerText != null)
        {
            bannerText.text = banner ?? "";
            bannerText.enabled = !string.IsNullOrEmpty(banner);
        }
        if (letterbox != null) letterbox.SetActive(true);
    }

    static void HideLetterbox()
    {
        if (letterbox != null) letterbox.SetActive(false);
    }

    static void EnsureLetterbox()
    {
        if (letterbox != null) return;
        letterbox = new GameObject("CutsceneLetterbox");
        var canvas = letterbox.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 40;
        letterbox.SetActive(false);
        AddBar("TopBar", 1f, 1f);
        AddBar("BottomBar", 0f, 0f);
        bannerText = DiabloUIFactory.MakeText(letterbox.transform, "CutsceneBanner", "", 34,
            DiabloPalette.GoldBright, TextAnchor.MiddleCenter);
        var rt = bannerText.rectTransform;
        // Inside the bottom bar: the camera centres the boss, a mid-screen banner would cover it.
        rt.anchorMin = new Vector2(0f, 0f); rt.anchorMax = new Vector2(1f, 0.13f);
        rt.offsetMin = new Vector2(16f, 4f); rt.offsetMax = new Vector2(-16f, -4f);
        bannerText.resizeTextForBestFit = true;
        bannerText.resizeTextMinSize = 10;
        bannerText.resizeTextMaxSize = 34;
        bannerText.horizontalOverflow = HorizontalWrapMode.Wrap;
        bannerText.verticalOverflow = VerticalWrapMode.Truncate;
        bannerText.enabled = false;
    }

    static void AddBar(string name, float anchorY, float pivotY)
    {
        var go = new GameObject(name);
        go.transform.SetParent(letterbox.transform, false);
        var img = go.AddComponent<Image>();
        img.color = Color.black;
        img.raycastTarget = false;
        var rt = go.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0f, anchorY == 1f ? 0.87f : 0f); rt.anchorMax = new Vector2(1f, anchorY == 1f ? 1f : 0.13f);
        rt.pivot = new Vector2(0.5f, pivotY);
        rt.sizeDelta = Vector2.zero;
    }
}
