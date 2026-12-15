using System.Collections.Generic;

/// <summary>
/// sloplike-boss-uniques: five uniques per signature boss. Each piece echoes
/// its boss's signature mechanic (names, effects and lore in
/// <c>LocCatalog.BossUnique</c>, effects in <see cref="BossUniqueEffects"/>,
/// drops in <see cref="BossUniqueDrops"/>).
/// </summary>
public static class BossUniqueCatalog
{
    public enum Boss { GhostPilot = 0, Musk = 1, Altman = 2, Maude = 3, Jensen = 4 }

    // Geister-Pilot: bot grind, account switch.
    public const string AfkFarmerId = "afk-farmer";
    public const string BoostedAccountId = "boosted-account";
    public const string PilotVisorId = "pilot-visor";
    public const string MacroGlovesId = "macro-gloves";
    public const string AltTabTreadsId = "alt-tab-treads";
    // Musk: tweet salvo with Mars ping, FSD drift.
    public const string MarsPingId = "mars-ping";
    public const string CybertruckPlatingId = "cybertruck-plating";
    public const string TimelineCrownId = "timeline-crown";
    public const string FsdBetaBootsId = "fsd-beta-boots";
    public const string HyperloopBeltId = "hyperloop-belt";
    // RAM Altman: GPU hoarding, memory-stick pillars.
    public const string ComputeCenserId = "compute-censer";
    public const string MemoryLeakVestId = "memory-leak-vest";
    public const string AgiSoonHelmId = "agi-soon-helm";
    public const string ScarcitySashId = "scarcity-sash";
    public const string OrbScannerGripsId = "orb-scanner-grips";
    // Maude: "Bitte langsamer" fields, warning-shield walls.
    public const string ConstitutionLanternId = "constitution-lantern";
    public const string RlhfRobeId = "rlhf-robe";
    public const string RefusalCircletId = "refusal-circlet";
    public const string ScalingGauntletsId = "scaling-gauntlets";
    public const string SlowDownSabatonsId = "slow-down-sabatons";
    // Jensen: keynote heat cone, "the more you buy" pulse.
    public const string KeynoteBladeId = "keynote-blade";
    public const string LeatherJacketId = "leather-jacket";
    public const string CudaMoatCrownId = "cuda-moat-crown";
    public const string BuyMoreBeltId = "buy-more-belt";
    public const string TensorCoreGauntletsId = "tensor-core-gauntlets";

    public static readonly Boss[] Bosses = { Boss.GhostPilot, Boss.Musk, Boss.Altman, Boss.Maude, Boss.Jensen };

    static readonly string[][] Pools =
    {
        new[] { AfkFarmerId, BoostedAccountId, PilotVisorId, MacroGlovesId, AltTabTreadsId },
        new[] { MarsPingId, CybertruckPlatingId, TimelineCrownId, FsdBetaBootsId, HyperloopBeltId },
        new[] { ComputeCenserId, MemoryLeakVestId, AgiSoonHelmId, ScarcitySashId, OrbScannerGripsId },
        new[] { ConstitutionLanternId, RlhfRobeId, RefusalCircletId, ScalingGauntletsId, SlowDownSabatonsId },
        new[] { KeynoteBladeId, LeatherJacketId, CudaMoatCrownId, BuyMoreBeltId, TensorCoreGauntletsId },
    };

    /// <summary>
    /// Mechanic tag per item. The catalog test pins that no two items share
    /// one (D5), the boss-signature catalog test does the same for bosses.
    /// </summary>
    static readonly Dictionary<string, string> Mechanics = new Dictionary<string, string>(System.StringComparer.Ordinal)
    {
        [AfkFarmerId] = "every-nth-hit-crit",
        [BoostedAccountId] = "cheat-death",
        [PilotVisorId] = "idle-first-hit-bonus",
        [MacroGlovesId] = "kill-cuts-all-cooldowns",
        [AltTabTreadsId] = "decoy-dodge",
        [MarsPingId] = "delayed-echo",
        [CybertruckPlatingId] = "moving-ranged-reduction",
        [TimelineCrownId] = "periodic-auto-strike",
        [FsdBetaBootsId] = "out-of-combat-speed",
        [HyperloopBeltId] = "flask-resets-movement-skills",
        [ComputeCenserId] = "kill-stacking-damage",
        [MemoryLeakVestId] = "kill-slow-puddle",
        [AgiSoonHelmId] = "cast-counter-reset",
        [ScarcitySashId] = "flask-cooldown-damage-reduction",
        [OrbScannerGripsId] = "elite-vulnerability-mark",
        [ConstitutionLanternId] = "attacker-warning-mark",
        [RlhfRobeId] = "stacking-damage-reduction",
        [RefusalCircletId] = "periodic-full-block",
        [ScalingGauntletsId] = "damage-cap-overflow-heal",
        [SlowDownSabatonsId] = "slow-aura",
        [KeynoteBladeId] = "nth-hit-cone",
        [LeatherJacketId] = "hits-taken-charge-shield",
        [CudaMoatCrownId] = "damage-aura",
        [BuyMoreBeltId] = "gold-heal",
        [TensorCoreGauntletsId] = "rear-hit-bonus",
    };

    /// <summary>The five uniques of one boss, in slot order (weapon, armor, helmet, then limbs).</summary>
    public static IReadOnlyList<string> Pool(Boss boss) => Pools[(int)boss];

    /// <summary>All 25 boss uniques.</summary>
    public static IEnumerable<string> All
    {
        get
        {
            foreach (var pool in Pools)
                foreach (var id in pool) yield return id;
        }
    }

    public static bool IsBossUnique(string uniqueId) => uniqueId != null && Mechanics.ContainsKey(uniqueId);

    /// <summary>Boss that drops a unique; false for every other id.</summary>
    public static bool TryBossOf(string uniqueId, out Boss boss)
    {
        for (int i = 0; i < Pools.Length; i++)
            if (System.Array.IndexOf(Pools[i], uniqueId) >= 0)
            {
                boss = (Boss)i;
                return true;
            }
        boss = Boss.GhostPilot;
        return false;
    }

    public static string Mechanic(string uniqueId) =>
        uniqueId != null && Mechanics.TryGetValue(uniqueId, out var m) ? m : null;

    /// <summary>Story-flag / log key of a boss ("ghostpilot", "musk", …).</summary>
    public static string Key(Boss boss) => boss.ToString().ToLowerInvariant();

    /// <summary>Loc key of the boss name shown in the "Dropped by" line.</summary>
    public static string BossNameKey(Boss boss) => "bossunique.boss." + Key(boss);

    /// <summary>Loc key fragment of an item: dashes removed ("afk-farmer" → "afkfarmer").</summary>
    public static string LocKey(string uniqueId) => uniqueId.Replace("-", "");

    /// <summary>Baked icon name under MenuArt: "Unique_" + PascalCase id.</summary>
    public static string IconName(string uniqueId)
    {
        var sb = new System.Text.StringBuilder("Unique_");
        foreach (var part in uniqueId.Split('-'))
            if (part.Length > 0) sb.Append(char.ToUpperInvariant(part[0])).Append(part.Substring(1));
        return sb.ToString();
    }
}
