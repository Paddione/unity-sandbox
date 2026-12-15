using System.Linq;
using NUnit.Framework;

/// <summary>
/// sloplike-hero-gear-display: every worn armour and helmet maps to a visible
/// model key, locally and for network mirrors.
/// </summary>
public sealed class HeroGearVisualKeyTests
{
    static readonly ItemSlot[] BodySlots = { ItemSlot.Armor, ItemSlot.Helmet };

    static ItemInstance Base(ItemSlot slot, string baseType, ItemRarity rarity) =>
        new ItemInstance { slot = slot, baseType = baseType, rarity = rarity };

    [Test]
    public void EveryBaseAndRarityHasAKnownModel()
    {
        foreach (var slot in BodySlots)
            foreach (var baseType in ItemDatabase.GetBaseTypes(slot))
                foreach (var rarity in new[] { ItemRarity.Magic, ItemRarity.Rare })
                {
                    string key = HeroGearModels.BodyVisualKey(Base(slot, baseType, rarity));
                    Assert.IsNotNull(key, $"{slot} {baseType} {rarity}");
                    Assert.IsTrue(HeroGearModels.IsKnown(key, slot), key);
                }
    }

    [Test]
    public void RarityChangesTheKeyButNotTheBase()
    {
        string magic = HeroGearModels.BodyVisualKey(Base(ItemSlot.Armor, "Breastplate", ItemRarity.Magic));
        string rare = HeroGearModels.BodyVisualKey(Base(ItemSlot.Armor, "Breastplate", ItemRarity.Rare));
        Assert.AreNotEqual(magic, rare);
        StringAssert.StartsWith("Breastplate", magic);
        StringAssert.StartsWith("Breastplate", rare);
    }

    [Test]
    public void UniquesKeepTheirOwnModel()
    {
        var uniques = ItemDatabase.UniqueIds.Select(ItemDatabase.CreateUnique)
            .Where(item => item.slot == ItemSlot.Armor || item.slot == ItemSlot.Helmet).ToList();
        Assert.IsNotEmpty(uniques);
        foreach (var item in uniques)
            Assert.AreEqual(item.uniqueId, HeroGearModels.BodyVisualKey(item), item.uniqueId);
    }

    [Test]
    public void EmptyAndForeignSlotsHaveNoKey()
    {
        Assert.IsNull(HeroGearModels.BodyVisualKey(null));
        Assert.IsNull(HeroGearModels.BodyVisualKey(new ItemInstance { slot = ItemSlot.Armor }));
        Assert.IsNull(HeroGearModels.BodyVisualKey(Base(ItemSlot.Gloves, "LeatherGloves", ItemRarity.Magic)));
    }

    [Test]
    public void NetworkMirrorKeyMatchesTheLocalKey()
    {
        foreach (var slot in BodySlots)
        {
            var items = ItemDatabase.GetBaseTypes(slot).Select(b => Base(slot, b, ItemRarity.Rare))
                .Concat(ItemDatabase.UniqueIds.Select(ItemDatabase.CreateUnique).Where(i => i.slot == slot));
            foreach (var item in items)
                Assert.AreEqual(HeroGearModels.BodyVisualKey(item),
                    DiabloNetworkPlayer.VisualId(item, slot).ToString(), item.uniqueId ?? item.baseType);
        }
    }
}
