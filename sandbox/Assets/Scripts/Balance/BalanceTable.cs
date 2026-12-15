/// <summary>
/// sloplike-balance-progression: central tuning knobs that are not owned by a single
/// enemy or boss. Values come from the mortal autoplay measurements judged by
/// scripts/balance_check.py against docs/sloplike/balance-targets.json.
/// </summary>
public static class BalanceTable
{
    /// <summary>Glass Barrens Shardbacks (were 14 HP / 1 dmg and fell to a level-7 hero in one swing).</summary>
    public const int ShardbackHP = 28;
    public const int ShardbackDamage = 4;
    public const int ShardbackEliteHP = 50;
    public const int ShardbackEliteDamage = 6;
    /// <summary>Melee of the Glasswright fight (RAM Altman) and Thewes (Maude), was 3.</summary>
    public const int LateBossMelee = 5;
    /// <summary>
    /// Thewes (Amodei/Maude, boss4), was the Glasswright's 420. sloplike-run-review-polish K5:
    /// the level-8 hero ended the fight in 12 s with five attacks aimed at him; the finale
    /// asked fewer decisions than the zones before it.
    /// </summary>
    public const int ThewesHP = 660;
    /// <summary>Jensen (boss5), was 600 (11-s fight, same finding).</summary>
    public const int JensenHP = 850;
    /// <summary>Melee of Jensen (Leather Leviathan), was 3.</summary>
    public const int JensenMelee = 8;

    // sloplike-boss-signature-fights: damage of the boss signatures (timings live in the controllers).
    /// <summary>Abbot AFK window (bot grind): damage taken multiplier.</summary>
    public const float AbbotAfkDamageMul = 1.5f;
    /// <summary>Musk tweet salvo, per card.</summary>
    public const int MuskTweetDamage = 3;
    /// <summary>Altman GPU hoard ring (plus the flask lock).</summary>
    public const int AltmanHoardDamage = 9; // smaller hits vanished in the hero's shields
    /// <summary>Altman melee bonus per standing memory-stick pillar.</summary>
    public const int AltmanPillarMeleeBonus = 1;
    public const int AltmanPillarHP = 16;
    /// <summary>Maude slow field on landing.</summary>
    public const int MaudeSlowDamage = 12; // was 8: boss4 sat at 0.16 HP/min on Normal (run-review K5, 2026-12-15); 10 left seed 0 at 0.247
    /// <summary>Maude safety wall on landing.</summary>
    public const int MaudeWallDamage = 12; // was 10
    /// <summary>Jensen keynote cone with all three back GPUs running.</summary>
    public const int JensenKeynoteDamage = 9; // 4 left boss5 under the Normal band (0.08 HP/min, 2026-12-14); 7 → 9 for K5
    /// <summary>Jensen ramp pulse: base and cap (the-more-you-buy grows it by hits taken).</summary>
    public const int JensenRampBase = 5; // was 3
    public const int JensenRampCap = 12;

    /// <summary>
    /// Kill XP multiplier by zone (<see cref="ActProgress"/> index). Before this the hero
    /// stalled at level 6 from the Kiln onward; deeper zones now pay more per kill.
    /// </summary>
    public static float ZoneXpMul(int zone)
    {
        switch (zone)
        {
            case ActProgress.Kiln: return 1.25f;
            case ActProgress.Barrens: return 2.5f;
            case ActProgress.Crucible: return 3f;
            default: return 1f; // Lantern Hold/Fen, Ossuary, unknown
        }
    }

    // sloplike-boss-uniques: effect values of the 25 boss pieces (BossUniqueEffects).
    // Geister-Pilot
    public const int AfkFarmerEvery = 3;
    public const float BoostedAccountCooldown = 90f;
    public const float PilotVisorIdleSeconds = 3f;
    public const float PilotVisorMul = 1.5f;
    public const float MacroCooldownCut = 0.5f;
    public const float AltTabDodgeChance = 0.15f;
    // Musk
    public const float MarsPingDelay = 1.3f;
    public const float MarsPingShare = 0.5f;
    public const float CybertruckRange = 3f;
    public const float CybertruckMul = 0.5f;
    public const float TimelineInterval = 8f;
    public const float TimelineRange = 10f;
    public const int TimelineDamage = 4;
    public const float FsdSpeedFactor = 1.35f;
    public const float FsdClearRadius = 6f;
    // RAM Altman
    public const int CenserMaxGpus = 5;
    public const float CenserPctPerGpu = 4f;
    public const float CenserHoldSeconds = 10f;
    public const float MemoryLeakRadius = 3f;
    public const float MemoryLeakSlowSeconds = 2f;
    public const int AgiHypeMax = 10;
    public const float ScarcityMul = 0.85f;
    public const float OrbScanMul = 1.1f;
    public const float OrbScanSeconds = 5f;
    // Maude
    public const float ConstitutionMul = 0.7f;
    public const float ConstitutionSeconds = 4f;
    public const float RlhfPctPerStack = 2f;
    public const int RlhfMaxStacks = 10;
    public const float RlhfSeconds = 8f;
    public const float RefusalInterval = 12f;
    public const int ScalingCap = 8;
    public const float SlowDownRadius = 3f;
    // Jensen
    public const int KeynoteEvery = 4;
    public const float KeynoteRange = 5f;
    public const float KeynoteHalfAngle = 30f;
    public const int KeynoteDamage = 4;
    public const float JacketChargePerHit = 2f;
    public const float JacketMaxCharge = 30f;
    public const float JacketShieldSeconds = 4f;
    public const float CudaMoatRadius = 2.5f;
    public const int CudaMoatDamage = 1;
    public const int BuyMoreGoldStep = 50;
    public const float BuyMoreHeal = 6f;
    public const float TensorRearMul = 1.4f;
}
