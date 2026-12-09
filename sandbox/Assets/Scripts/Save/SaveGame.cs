using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Serializable session snapshot (S2 persist). Solo-local JSON via
/// <see cref="SaveService"/>: level/XP, S4-forward-compat point fields
/// (unused until the CharacterSheet stage), equipment, bag, gold and the
/// furthest zone reached (consumed by the S5 gate).
/// </summary>
[System.Serializable]
public sealed class SaveGame
{
    public const int CurrentVersion = 19;

    public int v = CurrentVersion;
    public int level = 1;
    public int xp;

    // S4 points: unspent pools + allocations (filled by CharacterSheet stage).
    public int freeAttributePoints;
    public int freeSkillPoints;
    public int strength;
    public int vitality;
    public int focus;
    public List<SkillRankEntry> skillRanks = new List<SkillRankEntry>();

    public ItemInstance equipmentArmor;
    public ItemInstance equipmentWeapon;
    public ItemInstance equipmentHelmet;
    public List<ItemInstance> bag = new List<ItemInstance>();
    public int gold;
    public int zoneReached = 1;

    // v2 (replayability S1): run profile, see RunProfile / SaveMigrations.
    public bool difficultyUnlocked;
    public string difficulty = RunProfile.Normal;
    public int runSeed;
    public List<ItemInstance> stash = new List<ItemInstance>();

    // v3 (second-class S1): playable class, see ClassCatalog.
    public string classId = ClassCatalog.HeroId;

    // v4 (act-one S1): act progression, see ActProgress.
    public int highestUnlockedZone = ActProgress.Ossuary;
    public bool actOneComplete;

    /// <summary>single-hero (v18): the two action bars, 12 skill ids, -1 = empty.</summary>
    public int[] loadout;

    /// <summary>single-hero (v18): spellbook opened by the Act I boss kill.</summary>
    public bool spellbookOpen;

    /// <summary>single-hero (v18): former class-kit skills kept unlocked for migrated heroes.</summary>
    public int[] grandfathered;
    public List<string> waypoints = new List<string>();

    // v5 (zone-contracts S1): frozen run contract, see ContractProgress.
    public ContractSnapshot contract = new ContractSnapshot();

    // v6 (smithing S1): reforge material.
    public int smithingMaterial;

    // v17 (sloplike-bag-quest-upgrades): bag slots earned from bag quests (20..100).
    public int bagSlots = Inventory.Capacity;

    // v7 (skill-variants S1): variant picks by class+skill.
    public List<SkillVariantEntry> skillVariants = new List<SkillVariantEntry>();

    // v8 (risk-shrines S1): one-shot shrine choice; older saves start Unchosen (0).
    public int riskShrineState;
    public ItemInstance riskReward;

    // v9 (kindled-finale S2): first-Kindled-victory claim, no retroactive grants.
    public bool kindledRewardPending;
    public string kindledRewardClass = "";
    public bool kindledRewardGranted;

    // v11 (act-two-opening S1): Glass Barrens zone boss; the zone itself rides on highestUnlockedZone.
    public bool actTwoBossDefeated;

    // v13 (sloplike-deutsch-story S4): story quest state, see StoryState.
    public List<StoryQuestEntry> storyQuests = new List<StoryQuestEntry>();
    public List<string> storyFlags = new List<string>();

    // v14 (character-creation): hero look + name, see HeroProfile. Separate from the account name.
    public string heroName = "";
    public int heroGender;
    public int heroHairStyle;
    public int heroHairColor;
    public int heroBuild = (int)HeroBuild.Athletic;

    // v15 (gear-slots): three new gear slots, the unique pity counter, and the
    // vendor potion retired for the flask (old potions refunded in gold).
    public ItemInstance equipmentGloves;
    public ItemInstance equipmentBoots;
    public ItemInstance equipmentBelt;
    public int uniquePity;

    // v19 (sloplike-sector-runs): endgame unlock (sticky over new campaigns) and best cleared tier.
    public bool sectorUnlocked;
    public int sectorBest;
}

/// <summary>Frozen board contract (zone-contracts S1, save v5): the accepted
/// offer plus its Active/Complete/Claimed status. Empty when the run holds no
/// contract; the active target position survives reloads verbatim.</summary>
[System.Serializable]
public sealed class ContractSnapshot
{
    public bool hasContract;
    public string offerId = string.Empty;
    public int type;
    public int zone = ActProgress.Town;
    public Vector3 position;
    public int gold;
    public string targetName = string.Empty;
    public int status;
}

/// <summary>One skill variant pick (class + skill key, stable variant id).</summary>
[System.Serializable]
public sealed class SkillVariantEntry
{
    public string classId;
    public string skill;
    public string variant;
}

/// <summary>One skill's rank (string key: JsonUtility has no dictionaries).</summary>
[System.Serializable]
public sealed class SkillRankEntry
{
    public string skill;
    public int rank;
}
