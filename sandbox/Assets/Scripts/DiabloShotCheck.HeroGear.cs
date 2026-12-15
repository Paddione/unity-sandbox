using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

/// <summary>
/// Shotcheck part (sloplike-hero-gear-display): the hero bare and in every
/// worn look, per gender. Base tiers (cloth/leather/iron sets) in magic and
/// rare, every armour/helmet unique zipped with limb uniques into sets, each
/// front, back and side close-up plus game camera; paperdoll bare and armed;
/// the heaviest set over all builds (-hero-gear-shots).
/// </summary>
public sealed partial class DiabloShotCheck
{
    const string HeroGearFlag = "-hero-gear-shots";

    static readonly string[][] BaseTiers =
    {
        new[] { "ClothTunic", "Hood", "SilkWraps", "WrappedSandals", "RopeSash" },
        new[] { "LeatherVest", "Circlet", "LeatherGloves", "LeatherBoots", "LeatherBelt" },
        new[] { "Breastplate", "Helm", "ChainGauntlets", "IronSabatons", "StuddedGirdle" },
    };

    static readonly ItemSlot[] WornSlots =
        { ItemSlot.Armor, ItemSlot.Helmet, ItemSlot.Gloves, ItemSlot.Boots, ItemSlot.Belt };

    IEnumerator HeroGearShots(DiabloClickController hero, Vector3 towardCamera)
    {
        var equipment = hero.GetComponent<Equipment>();
        var appearance = hero.GetComponent<ClassAppearance>();
        var invUi = hero.GetComponent<DiabloInventoryUI>() ?? hero.gameObject.AddComponent<DiabloInventoryUI>();
        float distance = hero.distance;
        float pitch = hero.pitch;
        var heroLook = appearance.AppliedProfile;
        var side = Quaternion.Euler(0f, 90f, 0f) * towardCamera;

        var bySlot = WornSlots.ToDictionary(s => s, s => ItemDatabase.UniqueIds.Select(ItemDatabase.CreateUnique)
            .Where(i => i.slot == s).ToList());
        int setCount = Mathf.Max(bySlot[ItemSlot.Armor].Count, bySlot[ItemSlot.Helmet].Count);
        var uniqueSets = new List<List<ItemInstance>>();
        for (int i = 0; i < setCount; i++)
            uniqueSets.Add(WornSlots.Where(s => bySlot[s].Count > 0)
                .Select(s => bySlot[s][i % bySlot[s].Count]).ToList());

        foreach (HeroGender gender in System.Enum.GetValues(typeof(HeroGender)))
        {
            var look = heroLook;
            look.gender = (int)gender;
            look.build = (int)HeroBuild.Athletic;
            appearance.Apply(ClassCatalog.Hero, look);
            string g = gender.ToString().ToLowerInvariant();
            Clear(equipment);
            yield return Views(hero, towardCamera, side, distance, pitch, $"gear_{g}_bare");
            yield return Paperdoll(hero, invUi, towardCamera, $"gear_{g}_bare_paperdoll");

            for (int tier = 0; tier < BaseTiers.Length; tier++)
                foreach (var rarity in new[] { ItemRarity.Magic, ItemRarity.Rare })
                {
                    WearBaseTier(equipment, tier, rarity);
                    string name = $"gear_{g}_{BaseTiers[tier][0].ToLowerInvariant()}_{rarity.ToString().ToLowerInvariant()}";
                    yield return Views(hero, towardCamera, side, distance, pitch, name);
                    if (tier == BaseTiers.Length - 1 && rarity == ItemRarity.Rare)
                        yield return Paperdoll(hero, invUi, towardCamera, name + "_paperdoll");
                }

            for (int i = 0; i < uniqueSets.Count; i++)
            {
                Clear(equipment);
                foreach (var item in uniqueSets[i]) equipment.Equip(item);
                Log($"[HeroGear] set {i}: {string.Join(", ", uniqueSets[i].Select(u => u.uniqueId))}");
                yield return Views(hero, towardCamera, side, distance, pitch, $"gear_{g}_unique{i:00}");
            }
        }

        // Builds scale bones: the heaviest set has to fit slim and sturdy bodies too.
        foreach (HeroGender gender in System.Enum.GetValues(typeof(HeroGender)))
            foreach (HeroBuild build in System.Enum.GetValues(typeof(HeroBuild)))
            {
                var look = heroLook;
                look.gender = (int)gender;
                look.build = (int)build;
                appearance.Apply(ClassCatalog.Hero, look);
                WearBaseTier(equipment, BaseTiers.Length - 1, ItemRarity.Rare);
                hero.distance = 5f;
                hero.pitch = 30f;
                Face(hero, towardCamera);
                yield return Wait(.4f);
                yield return Shot($"gear_build_{gender.ToString().ToLowerInvariant()}_{build.ToString().ToLowerInvariant()}");
            }

        Clear(equipment);
        appearance.Apply(ClassCatalog.Hero, heroLook);
        hero.distance = distance;
        hero.pitch = pitch;
    }

    static void WearBaseTier(Equipment equipment, int tier, ItemRarity rarity)
    {
        Clear(equipment);
        for (int s = 0; s < WornSlots.Length; s++)
            equipment.Equip(new ItemInstance { slot = WornSlots[s], baseType = BaseTiers[tier][s], rarity = rarity });
    }

    static void Clear(Equipment equipment)
    {
        foreach (var slot in Equipment.GearSlots) equipment.SetSlot(slot, null);
    }

    IEnumerator Views(DiabloClickController hero, Vector3 front, Vector3 side, float gameDistance, float gamePitch, string name)
    {
        hero.distance = 5f;
        hero.pitch = 30f;
        Face(hero, front);
        yield return Wait(.4f);
        yield return Shot(name + "_front");
        Face(hero, -front);
        yield return Wait(.3f);
        yield return Shot(name + "_back");
        Face(hero, side);
        yield return Wait(.3f);
        yield return Shot(name + "_side");
        hero.distance = gameDistance;
        hero.pitch = gamePitch;
        Face(hero, Quaternion.Euler(0f, -45f, 0f) * front);
        yield return Wait(.3f);
        yield return Shot(name + "_game");
    }

    IEnumerator Paperdoll(DiabloClickController hero, DiabloInventoryUI ui, Vector3 front, string name)
    {
        Face(hero, front);
        ui.SetOpen(true);
        ui.Refresh();
        yield return Wait(.5f);
        yield return Shot(name);
        ui.SetOpen(false);
    }
}
