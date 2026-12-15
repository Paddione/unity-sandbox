using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

public sealed class HeroEquipmentAppearanceTests
{
    GameObject hero;
    GameObject altModel;

    [UnityTest]
    public IEnumerator CatalogModelsReplaceEachOtherAndRestoreStarterArmor()
    {
        var source = Res.Get<HeroArtSource>("SloplikeHeroArt");
        Assert.IsNotNull(source);
        hero = Object.Instantiate(source.LightClothing);
        var equipment = hero.AddComponent<Equipment>();
        var inventory = hero.AddComponent<Inventory>();
        var appearance = hero.AddComponent<ClassAppearance>();
        appearance.lanternbearerModel = source.LightClothing; // any rig-compatible model stands in for the Mage
        appearance.normaloBoyModel = source.LightClothing; // Eigner-Go 3f05401: the hero wears own Normalo models
        appearance.normaloGirlModel = source.LightClothing;
        // A second, distinct asset for the (female) Rogue: Mage -> Rogue is a direct skin-to-skin switch.
        altModel = Object.Instantiate(source.LightClothing);
        altModel.SetActive(false);
        appearance.rogueHoodedModel = altModel;
        appearance.rogueModel = altModel; // the default profile is male: his Rogue body path needs the stand-in too
        yield return null;

        foreach (var cls in ClassCatalog.All)
        {
            appearance.Apply(cls);
            yield return null;
            Assert.AreEqual(cls.id, appearance.AppliedClassId);
            // Only the tank wears the brass starter guard; no shared outfit hides the class body.
            Assert.AreEqual(cls.id == ClassCatalog.FenwalkerId, Active("Yellow starter armor"), cls.id);
            Assert.IsFalse(Active("Light clothing"), cls.id);
            // Gear never hides the class body: the Lanternbearer's mapped skin stands with gear active.
            bool skinned = cls.id != ClassCatalog.FenwalkerId;
            Assert.AreEqual(skinned, Active(ClassAppearance.SkinRootName), cls.id);
            if (skinned)
                Assert.Greater(hero.transform.Find(ClassAppearance.SkinRootName).childCount, 0,
                    $"{cls.id}: the new skin maps in the same Apply although the old one is still being destroyed");
        }
        appearance.Apply(ClassCatalog.Fenwalker);
        yield return null;

        foreach (var slot in new[] { ItemSlot.Armor, ItemSlot.Helmet, ItemSlot.Weapon })
        {
            string previous = null;
            var candidates = ItemDatabase.UniqueIds.Select(ItemDatabase.CreateUnique).Where(item => item.slot == slot);
            foreach (var item in candidates)
            {
                equipment.Equip(item);
                yield return null;
                Assert.IsTrue(Active(item.uniqueId), item.uniqueId);
                if (previous != null) Assert.IsFalse(Active(previous), previous);
                if (slot == ItemSlot.Armor) Assert.IsFalse(Active("Yellow starter armor"));
                previous = item.uniqueId;
            }
            Assert.IsTrue(equipment.UnequipTo(slot, inventory));
            yield return null;
            Assert.IsFalse(Active(previous));
            Assert.IsTrue(Active("Yellow starter armor"));
        }
    }

    /// <summary>sloplike-hero-gear-display: every armour/helmet base and rarity is worn visibly at its bone.</summary>
    [UnityTest]
    public IEnumerator EveryBodyBaseIsVisibleAtItsBoneAndClearsOnUnequip()
    {
        var source = Res.Get<HeroArtSource>("SloplikeHeroArt");
        Assert.IsNotNull(source);
        hero = Object.Instantiate(source.LightClothing);
        var equipment = hero.AddComponent<Equipment>();
        hero.AddComponent<Inventory>();
        var appearance = hero.AddComponent<ClassAppearance>();
        // Measure on the neutral profile: Start would apply whatever RunProfile.Hero an earlier test left behind.
        appearance.autoApply = false;
        appearance.normaloBoyModel = source.LightClothing;
        appearance.normaloGirlModel = source.LightClothing;
        yield return null;
        appearance.Apply(ClassCatalog.Hero);
        yield return null;

        var skins = hero.GetComponentsInChildren<SkinnedMeshRenderer>();
        var body = skins[0].bounds;
        foreach (var skin in skins) body.Encapsulate(skin.bounds);
        var bones = hero.GetComponentsInChildren<Transform>(true).GroupBy(t => t.name)
            .ToDictionary(g => g.Key, g => g.First());
        foreach (var slot in new[] { ItemSlot.Armor, ItemSlot.Helmet })
        {
            var bone = bones[slot == ItemSlot.Armor ? "chest" : "head"];
            var items = ItemDatabase.GetBaseTypes(slot)
                .SelectMany(b => new[] { ItemRarity.Magic, ItemRarity.Rare }
                    .Select(r => new ItemInstance { slot = slot, baseType = b, rarity = r }))
                .Concat(ItemDatabase.UniqueIds.Select(ItemDatabase.CreateUnique).Where(i => i.slot == slot));
            foreach (var item in items)
            {
                string key = HeroGearModels.BodyVisualKey(item);
                Assert.IsNotNull(key, $"{slot} {item.baseType} {item.rarity}");
                equipment.Equip(item);
                yield return null;
                var model = hero.GetComponentsInChildren<Transform>().FirstOrDefault(t => t.name == key);
                Assert.IsNotNull(model, key);
                var renderers = model.GetComponentsInChildren<Renderer>().Where(r => r.enabled).ToArray();
                Assert.IsNotEmpty(renderers, key);
                var bounds = renderers[0].bounds;
                foreach (var r in renderers) bounds.Encapsulate(r.bounds);
                var local = hero.transform.InverseTransformPoint(bounds.center) - hero.transform.InverseTransformPoint(bone.position);
                // Rig-relative sanity bound: worn art stays on the upper body, real fit is judged in the shots.
                Assert.Less(local.magnitude, .45f * body.size.y, $"{key} floats away from {bone.name}: {local}");
                equipment.SetSlot(slot, null); // the bag would overflow after ~20 pieces
                yield return null;
                Assert.IsNull(hero.GetComponentsInChildren<Transform>().FirstOrDefault(t => t.name == key), key);
            }
        }
    }

    bool Active(string objectName) => hero.GetComponentsInChildren<Transform>()
        .Any(child => child.name == objectName);

    [UnityTearDown]
    public IEnumerator Cleanup()
    {
        if (hero != null) Object.Destroy(hero);
        if (altModel != null) Object.Destroy(altModel);
        yield return null;
    }
}
