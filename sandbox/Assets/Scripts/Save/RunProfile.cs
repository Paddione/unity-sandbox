/// <summary>
/// Runtime holder for save fields that do not live on the hero
/// (replayability S1, save v2): difficulty, its unlock, the layout seed of the
/// current run and the stash. <see cref="SaveService.CaptureState"/> reads it,
/// <see cref="SaveService.ApplyState"/> fills it, so autosaves never drop
/// these fields. Local per client like the rest of the save. Skill variant
/// picks (skill-variants S1, save v7) ride along the same way: switching a
/// variant never touches points or ranks.
/// </summary>
public static class RunProfile
{
    public const string Normal = "Normal";
    public const string Kindled = "Kindled";

    public static string Difficulty = Normal;
    /// <summary>Sector terminal open (sloplike-sector-runs, save v19); survives new campaigns.</summary>
    public static bool SectorUnlocked;
    /// <summary>Best cleared sector tier (save v19); 0 = none.</summary>
    public static int SectorBest;
    public static bool DifficultyUnlocked;
    public static int RunSeed = NewSeed();
    public static Stash Stash = new Stash();
    /// <summary>Playable class (second-class S1, save v3).</summary>
    public static string ClassId = ClassCatalog.HeroId;
    /// <summary>Schmiede-Material (smithing S1, save v6).</summary>
    public static int SmithingMaterial;
    /// <summary>Skill variant picks by "classId:Skill" (skill-variants S1, save v7).</summary>
    public static System.Collections.Generic.Dictionary<string, string> SkillVariants =
        new System.Collections.Generic.Dictionary<string, string>();

    public static ClassDefinition Class => ClassCatalog.Get(ClassId);
    /// <summary>Act I progression (act-one S1, save v4).</summary>
    public static ActProgress Act = new ActProgress();
    /// <summary>Kindled-finale claim (S2, save v9): pending class + one-time grant.</summary>
    public static bool KindledRewardPending;
    public static string KindledRewardClass = "";
    public static bool KindledRewardGranted;

    /// <summary>Risk-shrine choice (risk-shrines S1, save v8).</summary>
    public static RiskShrineProgress RiskShrine = new RiskShrineProgress();

    /// <summary>Story quest progress (sloplike-deutsch-story S4, save v13).</summary>
    public static StoryState Story = new StoryState();
    /// <summary>Akt III finale run-through (sloplike-akt3-finale S3): Moortor,
    /// final boss, H13 decision. Persists via the generic story lists (v16 stays).</summary>
    public static ActProgressAkt3 Finale = new ActProgressAkt3();

    /// <summary>Hero look + name (character-creation, save v14). Separate from the account name.</summary>
    public static HeroProfile Hero = HeroProfile.CreateDefault(new System.Random());

    /// <summary>Two action bars (single-hero P2): which skill sits on which key.</summary>
    public static HeroLoadout Loadout = HeroLoadout.Default();

    /// <summary>Spellbook gate (single-hero P5): ladder skills unlock only after the Act I boss.</summary>
    public static bool SpellbookOpen;

    /// <summary>Former class-kit skills a migrated hero keeps unlocked (single-hero P3).</summary>
    public static System.Collections.Generic.HashSet<int> Grandfathered = new System.Collections.Generic.HashSet<int>();

    public static void SetGrandfathered(int[] ids)
    {
        Grandfathered = new System.Collections.Generic.HashSet<int>();
        if (ids == null) return;
        foreach (var id in ids)
            if (System.Enum.IsDefined(typeof(DiabloSkills.Skill), id)) Grandfathered.Add(id);
    }

    public static int[] GrandfatheredArray()
    {
        var a = new int[Grandfathered.Count];
        Grandfathered.CopyTo(a);
        System.Array.Sort(a);
        return a;
    }

    /// <summary>May the local hero cast this skill (unlock ladder or migrated kit)?</summary>
    public static bool CanUse(DiabloSkills.Skill skill, int heroLevel) =>
        Grandfathered.Contains((int)skill) || SkillUnlocks.IsUnlocked(skill, heroLevel, SpellbookOpen);

    /// <summary>Fresh-run defaults (New Game, headless tests).</summary>
    public static void Reset()
    {
        Difficulty = Normal;
        DifficultyUnlocked = false;
        SectorUnlocked = false;
        SectorBest = 0;
        RunSeed = NewSeed();
        Stash = new Stash();
        ClassId = ClassCatalog.HeroId;
        SkillVariants = new System.Collections.Generic.Dictionary<string, string>();
        Act = new ActProgress();
        KilnLayout.ResetPlaza(); // fair-fights: fresh run re-arms arrival safety
        BarrensLayout.ResetPlaza();
        ContractProgress.Reset();
        Story = new StoryState();
        Loadout = HeroLoadout.Default();
        SpellbookOpen = false;
        PartyRoster.LeaderRoleOverride = null;
        Grandfathered = new System.Collections.Generic.HashSet<int>();
        Finale = new ActProgressAkt3();
        StoryDirector.ResetFinaleForTests();
        ActBossGate.ResetRun();
        BossUniqueDrops.ResetRun(); // first-kill flags live in Story and reset with it
        BossUniqueEffects.ResetRun();
        SmithingMaterial = 0;
        RiskShrine.Reset();
        KindledRewardPending = false;
        KindledRewardClass = "";
        KindledRewardGranted = false;
        Hero = HeroProfile.CreateDefault(new System.Random());
    }

    /// <summary>
    /// sloplike-team-autoplay K3: a new run on <paramref name="difficulty"/> restarts the
    /// campaign (acts, story, finale, contracts, risk shrine, fresh layout seed) and keeps the
    /// hero: class, level, gear, stash, smithing material, skill variants, Kindled unlock and
    /// the Kindled-finale claim. Returns the active difficulty (Kindled only while unlocked).
    /// </summary>
    public static string StartCampaign(string difficulty)
    {
        string active = DifficultyProfile.Select(difficulty);
        RunSeed = NewSeed();
        Act = new ActProgress();
        KilnLayout.ResetPlaza();
        BarrensLayout.ResetPlaza();
        ContractProgress.Reset();
        Story = new StoryState();
        Finale = new ActProgressAkt3();
        StoryDirector.ResetFinaleForTests();
        ActBossGate.ResetRun();
        BossUniqueDrops.ResetRun(); // first-kill flags live in Story and reset with it
        BossUniqueEffects.ResetRun();
        RiskShrine.Reset();
        UnityEngine.Debug.Log($"[Difficulty] new campaign on {active} (hero kept).");
        return active;
    }

    static string VariantKey(string classId, DiabloSkills.Skill skill) => classId + ":" + skill;

    /// <summary>Active variant: stored pick when known, else the legacy default.</summary>
    public static string GetSkillVariant(string classId, DiabloSkills.Skill skill)
    {
        SkillVariants.TryGetValue(VariantKey(classId, skill), out string stored);
        return SkillVariantCatalog.Resolve(classId, skill, stored);
    }

    /// <summary>
    /// Store a variant pick. True when the id is known and the switch happens
    /// solo inside the Lantern Hold; points and ranks stay untouched.
    /// </summary>
    public static bool TrySetSkillVariant(string classId, DiabloSkills.Skill skill,
        string variantId, UnityEngine.Vector3 heroPos, bool solo)
    {
        if (!SkillVariantCatalog.IsKnownVariant(classId, skill, variantId)) return false;
        if (!SkillVariantCatalog.CanChangeAt(heroPos, solo)) return false;
        SkillVariants[VariantKey(classId, skill)] = variantId;
        return true;
    }

    /// <summary>Non-negative seed from the system clock-based RNG.</summary>
    public static int NewSeed() => new System.Random().Next(0, int.MaxValue);
}
