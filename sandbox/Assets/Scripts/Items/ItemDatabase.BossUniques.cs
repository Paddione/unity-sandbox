using System.Collections.Generic;
using B = BossUniqueCatalog;

/// <summary>
/// sloplike-boss-uniques: the 25 boss pieces join <see cref="UniqueFactories"/>,
/// so the co-op sanitizer (<see cref="IsKnownUniqueId"/>), the hero art
/// coverage and every catalog consumer see them like any other unique.
/// Freely wearable (no class lock beyond the weapon base).
/// </summary>
public static partial class ItemDatabase
{
    static ItemDatabase()
    {
        foreach (var kv in BossUniqueFactories) UniqueFactories[kv.Key] = kv.Value;
    }

    static System.Func<ItemInstance> Boss(string id, ItemSlot slot, string baseType, string a, float av, string b, float bv) =>
        () => new ItemInstance
        {
            slot = slot,
            rarity = ItemRarity.Unique,
            baseType = baseType,
            uniqueId = id,
            affixes = new List<Affix> { new Affix(a, av), new Affix(b, bv) },
        };

    static readonly Dictionary<string, System.Func<ItemInstance>> BossUniqueFactories =
        new Dictionary<string, System.Func<ItemInstance>>(System.StringComparer.Ordinal)
        {
            // Geister-Pilot
            [B.AfkFarmerId] = Boss(B.AfkFarmerId, ItemSlot.Weapon, "ShortBow", AffixLibrary.Damage, 5f, AffixLibrary.Crit, 8f),
            [B.BoostedAccountId] = Boss(B.BoostedAccountId, ItemSlot.Armor, "LeatherVest", AffixLibrary.MaxHP, 20f, AffixLibrary.Armor, 3f),
            [B.PilotVisorId] = Boss(B.PilotVisorId, ItemSlot.Helmet, "Hood", AffixLibrary.Crit, 8f, AffixLibrary.MaxHP, 15f),
            [B.MacroGlovesId] = Boss(B.MacroGlovesId, ItemSlot.Gloves, "SilkWraps", AffixLibrary.CooldownReduction, 8f, AffixLibrary.Crit, 6f),
            [B.AltTabTreadsId] = Boss(B.AltTabTreadsId, ItemSlot.Boots, "WrappedSandals", AffixLibrary.MoveSpeed, 0.3f, AffixLibrary.MaxHP, 15f),
            // Musk
            [B.MarsPingId] = Boss(B.MarsPingId, ItemSlot.Weapon, "HeavyAxe", AffixLibrary.Damage, 6f, AffixLibrary.FireDamage, 3f),
            [B.CybertruckPlatingId] = Boss(B.CybertruckPlatingId, ItemSlot.Armor, "Breastplate", AffixLibrary.Armor, 4f, AffixLibrary.MaxHP, 20f),
            [B.TimelineCrownId] = Boss(B.TimelineCrownId, ItemSlot.Helmet, "Circlet", AffixLibrary.CooldownReduction, 8f, AffixLibrary.FireDamage, 3f),
            [B.FsdBetaBootsId] = Boss(B.FsdBetaBootsId, ItemSlot.Boots, "LeatherBoots", AffixLibrary.MoveSpeed, 0.3f, AffixLibrary.Armor, 3f),
            [B.HyperloopBeltId] = Boss(B.HyperloopBeltId, ItemSlot.Belt, "LeatherBelt", AffixLibrary.FlaskHealing, 15f, AffixLibrary.MoveSpeed, 0.3f),
            // RAM Altman
            [B.ComputeCenserId] = Boss(B.ComputeCenserId, ItemSlot.Weapon, "EmberCenser", AffixLibrary.SkillRank, 1f, AffixLibrary.Damage, 5f),
            [B.MemoryLeakVestId] = Boss(B.MemoryLeakVestId, ItemSlot.Armor, "LeatherVest", AffixLibrary.MaxHP, 15f, AffixLibrary.Thorns, 2f),
            [B.AgiSoonHelmId] = Boss(B.AgiSoonHelmId, ItemSlot.Helmet, "Helm", AffixLibrary.SkillRank, 1f, AffixLibrary.MaxHP, 15f),
            [B.ScarcitySashId] = Boss(B.ScarcitySashId, ItemSlot.Belt, "StuddedGirdle", AffixLibrary.MaxHP, 20f, AffixLibrary.FlaskHealing, 15f),
            [B.OrbScannerGripsId] = Boss(B.OrbScannerGripsId, ItemSlot.Gloves, "LeatherGloves", AffixLibrary.Crit, 8f, AffixLibrary.Damage, 4f),
            // Maude
            [B.ConstitutionLanternId] = Boss(B.ConstitutionLanternId, ItemSlot.Weapon, "Lantern", AffixLibrary.SkillRank, 1f, AffixLibrary.MaxHP, 10f),
            [B.RlhfRobeId] = Boss(B.RlhfRobeId, ItemSlot.Armor, "ClothTunic", AffixLibrary.MaxHP, 20f, AffixLibrary.Armor, 3f),
            [B.RefusalCircletId] = Boss(B.RefusalCircletId, ItemSlot.Helmet, "Circlet", AffixLibrary.MaxHP, 15f, AffixLibrary.CooldownReduction, 8f),
            [B.ScalingGauntletsId] = Boss(B.ScalingGauntletsId, ItemSlot.Gloves, "ChainGauntlets", AffixLibrary.Damage, 4f, AffixLibrary.MaxHP, 15f),
            [B.SlowDownSabatonsId] = Boss(B.SlowDownSabatonsId, ItemSlot.Boots, "IronSabatons", AffixLibrary.Armor, 3f, AffixLibrary.MaxHP, 20f),
            // Jensen
            [B.KeynoteBladeId] = Boss(B.KeynoteBladeId, ItemSlot.Weapon, "ShortSword", AffixLibrary.Damage, 6f, AffixLibrary.FireDamage, 3f),
            [B.LeatherJacketId] = Boss(B.LeatherJacketId, ItemSlot.Armor, "LeatherVest", AffixLibrary.Armor, 4f, AffixLibrary.MaxHP, 20f),
            [B.CudaMoatCrownId] = Boss(B.CudaMoatCrownId, ItemSlot.Helmet, "Helm", AffixLibrary.MaxHP, 20f, AffixLibrary.Thorns, 2f),
            [B.BuyMoreBeltId] = Boss(B.BuyMoreBeltId, ItemSlot.Belt, "RopeSash", AffixLibrary.GoldFind, 30f, AffixLibrary.FlaskHealing, 15f),
            [B.TensorCoreGauntletsId] = Boss(B.TensorCoreGauntletsId, ItemSlot.Gloves, "ChainGauntlets", AffixLibrary.Damage, 5f, AffixLibrary.Crit, 6f),
        };
}
