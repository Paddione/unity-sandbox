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
    /// <summary>Melee of Jensen (Leather Leviathan), was 3.</summary>
    public const int JensenMelee = 8;

    // sloplike-boss-signature-fights: damage of the boss signatures (timings live in the controllers).
    /// <summary>Abbot AFK window (bot grind): damage taken multiplier.</summary>
    public const float AbbotAfkDamageMul = 1.5f;
    /// <summary>Musk tweet salvo, per card.</summary>
    public const int MuskTweetDamage = 3;
    /// <summary>Altman GPU hoard ring (plus the flask lock).</summary>
    public const int AltmanHoardDamage = 4; // 2 vanished in the Lanternbearer's mercy shield
    /// <summary>Altman melee bonus per standing memory-stick pillar.</summary>
    public const int AltmanPillarMeleeBonus = 1;
    public const int AltmanPillarHP = 16;
    /// <summary>Maude slow field on landing.</summary>
    public const int MaudeSlowDamage = 3;
    /// <summary>Maude safety wall on landing.</summary>
    public const int MaudeWallDamage = 4;
    /// <summary>Jensen keynote cone with all three back GPUs running.</summary>
    public const int JensenKeynoteDamage = 4;
    /// <summary>Jensen ramp pulse: base and cap (the-more-you-buy grows it by hits taken).</summary>
    public const int JensenRampBase = 2;
    public const int JensenRampCap = 9;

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
}
