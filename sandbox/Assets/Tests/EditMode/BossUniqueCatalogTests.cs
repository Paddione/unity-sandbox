using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using B = BossUniqueCatalog;

/// <summary>
/// sloplike-boss-uniques criterion 1 and 4: five themed uniques per signature
/// boss, each a real catalog unique with its own mechanic, texts in both
/// languages, worn model and baked icon.
/// </summary>
public class BossUniqueCatalogTests
{
    [Test]
    public void FiveBosses_FiveUniquesEach_NoDuplicates()
    {
        Assert.AreEqual(5, B.Bosses.Length);
        var all = new List<string>();
        foreach (var boss in B.Bosses)
        {
            Assert.AreEqual(5, B.Pool(boss).Count, boss.ToString());
            all.AddRange(B.Pool(boss));
            foreach (var id in B.Pool(boss))
            {
                Assert.IsTrue(B.TryBossOf(id, out var owner), id);
                Assert.AreEqual(boss, owner, id);
            }
        }
        Assert.AreEqual(25, all.Count);
        Assert.AreEqual(25, all.Distinct().Count(), "No piece belongs to two bosses.");
        CollectionAssert.AreEquivalent(all, B.All.ToList());
    }

    [Test]
    public void EveryPiece_IsACatalogUnique_WithWeaponArmorHelmetAndTwoLimbs()
    {
        var limbSlots = new[] { ItemSlot.Gloves, ItemSlot.Boots, ItemSlot.Belt };
        foreach (var boss in B.Bosses)
        {
            var slots = new List<ItemSlot>();
            foreach (var id in B.Pool(boss))
            {
                Assert.IsTrue(ItemDatabase.IsKnownUniqueId(id), id + " passes the co-op sanitizer.");
                CollectionAssert.Contains(ItemDatabase.UniqueIds.ToList(), id);
                var item = ItemDatabase.CreateUnique(id);
                Assert.AreEqual(id, item.uniqueId);
                Assert.AreEqual(ItemRarity.Unique, item.rarity);
                Assert.GreaterOrEqual(item.affixes.Count, 2, id);
                Assert.IsTrue(Equipment.CanEquip(item, RunProfile.ClassId), id + " is wearable.");
                slots.Add(item.slot);
            }
            CollectionAssert.Contains(slots, ItemSlot.Weapon, boss.ToString());
            CollectionAssert.Contains(slots, ItemSlot.Armor, boss.ToString());
            CollectionAssert.Contains(slots, ItemSlot.Helmet, boss.ToString());
            Assert.AreEqual(2, slots.Count(limbSlots.Contains), boss + " has two limb pieces.");
        }
    }

    [Test]
    public void NoTwoPieces_ShareAMechanic()
    {
        var mechanics = B.All.Select(B.Mechanic).ToList();
        CollectionAssert.AllItemsAreNotNull(mechanics);
        Assert.AreEqual(25, mechanics.Distinct().Count(), string.Join(", ", mechanics));
    }

    [Test]
    public void Texts_NameEffectLoreAndSource_ExistInGermanAndEnglish()
    {
        var entries = LocCatalog.All().ToDictionary(e => e.key, e => e, System.StringComparer.Ordinal);
        foreach (var id in B.All)
        {
            foreach (var key in new[]
            {
                LootDrop.ItemNameKey(id),
                "unique.effect." + B.LocKey(id),
                "unique.lore." + B.LocKey(id),
            })
            {
                Assert.IsTrue(entries.TryGetValue(key, out var e), key);
                Assert.IsFalse(string.IsNullOrWhiteSpace(e.de), key + " de");
                Assert.IsFalse(string.IsNullOrWhiteSpace(e.en), key + " en");
                Assert.AreNotEqual(e.de, e.key);
            }
            Assert.IsNotEmpty(BuildUniqueEffects.EffectText(id), id + " shows its effect in the tooltip.");
            Assert.IsNotEmpty(BossUniqueEffects.LoreText(id));
            StringAssert.Contains(Loc.T(B.BossNameKey(B.TryBossOf(id, out var boss) ? boss : default)), BossUniqueEffects.SourceText(id));
            Assert.AreNotEqual(id, LootDrop.PrettyName(id), id + " has a catalog name.");
        }
        foreach (var boss in B.Bosses) Assert.IsTrue(entries.ContainsKey(B.BossNameKey(boss)), boss.ToString());
    }

    [Test]
    public void OtherUniques_HaveNoLoreOrSourceLine()
    {
        Assert.IsEmpty(BossUniqueEffects.LoreText(ItemDatabase.FenWrapId));
        Assert.IsEmpty(BossUniqueEffects.SourceText(ItemDatabase.LancerWardId));
        Assert.IsEmpty(BossUniqueEffects.EffectText("Seer's Circlet"));
    }

    [Test]
    public void EveryPiece_HasAWornModel()
    {
        foreach (var id in B.All)
        {
            var item = ItemDatabase.CreateUnique(id);
            Assert.IsTrue(HeroGearModels.IsKnown(id, item.slot), id + " has a model.");
            if (HeroGearModels.IsLimbSlot(item.slot))
                Assert.IsTrue(HeroGearModels.IsKnownLimb(id, item.slot), id + " has a worn limb look.");
        }
        CollectionAssert.AreEquivalent(ItemDatabase.UniqueIds.ToList(), HeroGearModels.Ids.ToList(),
            "Hero art covers the whole unique catalog.");
    }

    [Test]
    public void EveryPiece_ResolvesItsOwnBakedIcon()
    {
        var seen = new HashSet<Sprite>();
        foreach (var id in B.All)
        {
            string path = "Assets/AddressableAssets/MenuArt/" + B.IconName(id) + ".png";
            var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(path);
            Assert.IsNotNull(sprite, path + " is imported as a sprite.");
            Assert.AreEqual(256, sprite.texture.width, path);
            var resolved = DiabloMenuArt.BossUniqueIcon(ItemDatabase.CreateUnique(id));
            Assert.IsNotNull(resolved, id + " resolves through Addressables, no glyph fallback.");
            Assert.AreEqual(B.IconName(id), resolved.name);
            Assert.IsTrue(seen.Add(resolved), id + " has its own icon.");
            Assert.AreSame(resolved, DiabloMenuArt.BagIcon(ItemDatabase.CreateUnique(id)), id + " shows it in bag and paperdoll.");
        }
        Assert.IsNull(DiabloMenuArt.BossUniqueIcon(ItemDatabase.CreateUnique(ItemDatabase.FenWrapId)));
    }
}
