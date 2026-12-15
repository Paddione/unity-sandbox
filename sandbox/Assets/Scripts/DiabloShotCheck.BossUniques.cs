using System.Collections;
using UnityEngine;

/// <summary>
/// Shotcheck part (sloplike-boss-uniques): per signature boss the five pieces
/// in the bag, each tooltip (effect, lore, source), the worn set front and
/// back, and finally a boss kill dropping a pool piece on the floor
/// (-boss-unique-shots).
/// </summary>
public sealed partial class DiabloShotCheck
{
    const string BossUniqueFlag = "-boss-unique-shots";

    IEnumerator BossUniqueShots(DiabloClickController hero, Vector3 towardCamera)
    {
        var go = hero.gameObject;
        var equipment = go.GetComponent<Equipment>();
        var inventory = go.GetComponent<Inventory>();
        var invUi = go.GetComponent<DiabloInventoryUI>() ?? go.AddComponent<DiabloInventoryUI>();
        float distance = hero.distance;
        float pitch = hero.pitch;
        BossUniqueDrops.ResetRun();

        foreach (var boss in BossUniqueCatalog.Bosses)
        {
            string key = BossUniqueCatalog.Key(boss);
            int firstSlot = inventory.Count;
            foreach (var id in BossUniqueCatalog.Pool(boss)) inventory.Add(ItemDatabase.CreateUnique(id));
            invUi.SetOpen(true);
            invUi.Refresh();
            yield return Wait(.4f);
            yield return Shot($"bossunique_{key}_bag");
            for (int i = 0; i < 5; i++)
            {
                var item = inventory.Get(firstSlot + i);
                yield return CompareShot(go, "InventoryCanvas", item, $"bossunique_{key}_{item.uniqueId}_tip", $"BagButton{firstSlot + i}");
            }
            invUi.SetOpen(false);
            while (inventory.Count > firstSlot) inventory.RemoveAt(inventory.Count - 1);

            hero.distance = 5f;
            hero.pitch = 30f;
            foreach (var id in BossUniqueCatalog.Pool(boss)) equipment.Equip(ItemDatabase.CreateUnique(id));
            Face(hero, towardCamera);
            yield return Wait(.4f);
            yield return Shot($"bossunique_{key}_worn_front");
            Face(hero, -towardCamera);
            yield return Wait(.3f);
            yield return Shot($"bossunique_{key}_worn_back");
            foreach (var slot in Equipment.GearSlots) equipment.SetSlot(slot, null);
            hero.distance = distance;
            hero.pitch = pitch;
        }

        // A first kill: one guaranteed piece per hero lands next to the boss.
        Face(hero, towardCamera);
        var drops = BossUniqueDrops.OnBossKilled(BossUniqueCatalog.Boss.Jensen, go.transform.position + towardCamera * 2.2f);
        yield return Wait(.8f);
        yield return Shot("bossunique_floor_drop");
        string firstId = drops.Count > 0 ? drops[0].uniqueId : "-";
        Log($"[BossUnique] floor drop: {drops.Count} piece(s), first {firstId}");
        foreach (var drop in LootDrop.Live.ToArray())
            if (drop != null && drop.item != null && BossUniqueCatalog.IsBossUnique(drop.item.uniqueId))
                Destroy(drop.gameObject);
        BossUniqueDrops.ResetRun();
    }
}
