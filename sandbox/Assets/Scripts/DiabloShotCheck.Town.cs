using System.Collections;
using UnityEngine;

/// <summary>
/// Shotcheck part: every town panel once (-town-shots, sloplike-ui-stadt):
/// vendor, smith, stash, contract board (offers and active), waypoint and
/// overclock terminal. Uses only API that existed before the redesign (plus
/// reflection for the selection pose), so the same sequence shoots the
/// before and after builds.
/// </summary>
public sealed partial class DiabloShotCheck
{
    const string TownFlag = "-town-shots";

    static ItemInstance TownRoll(int seed, ItemRarity rarity)
    {
        var rng = new System.Random(seed);
        var roll = new LootRoll { drops = true, rarity = rarity, slot = LootTable.PickSlot(rng), affixTier = 1 };
        return LootDrop.BuildItem(roll, rng, ItemLevelRules.BarrensLevel);
    }

    IEnumerator TownPanelShots(DiabloClickController hero)
    {
        var go = hero.gameObject;
        var wallet = go.GetComponent<Wallet>();
        if (wallet != null && wallet.Gold < 1284) wallet.Add(1284 - wallet.Gold);
        var bag = go.GetComponent<Inventory>();
        if (bag != null && bag.Count < 6)
        {
            bag.Add(ItemDatabase.CreateUnique("Emberbrand Blade"));
            bag.Add(ItemDatabase.CreateUnique("Cryptwarden Plate"));
            for (int i = 0; i < 4; i++)
                bag.Add(TownRoll(70 + i, i % 2 == 0 ? ItemRarity.Rare : ItemRarity.Magic));
        }
        if (RunProfile.Stash.Count < 10)
            for (int i = 0; i < 12; i++)
                RunProfile.Stash.Add(TownRoll(300 + i, (ItemRarity)(i % 3)));
        RunProfile.SmithingMaterial = Mathf.Max(RunProfile.SmithingMaterial, 7);

        var vendor = go.GetComponent<DiabloVendorUI>() ?? go.AddComponent<DiabloVendorUI>();
        vendor.SetOpen(true);
        yield return Wait(0.5f);
        yield return Shot("town_vendor");
        var select = vendor.GetType().GetMethod("SelectOffer");
        if (select != null)
        {
            select.Invoke(vendor, new object[] { 0 });
            yield return Wait(0.3f);
            yield return Shot("town_vendor_selected");
        }
        vendor.SetOpen(false);
        yield return Wait(0.2f);

        var smith = go.GetComponent<DiabloSmithUI>() ?? go.AddComponent<DiabloSmithUI>();
        smith.SetOpen(true);
        int pick = -1;
        for (int i = 0; bag != null && i < bag.Count; i++)
            if (bag.Get(i).rarity == ItemRarity.Rare && bag.Get(i).affixes != null && bag.Get(i).affixes.Count > 1) { pick = i; break; }
        if (pick >= 0)
        {
            smith.SelectBag(pick);
            smith.SelectAffix(1);
            foreach (var key in SmithingService.ReplacementCandidates(bag.Get(pick))) { smith.SelectReplacement(key); break; }
        }
        yield return Wait(0.5f);
        yield return Shot("town_smith");
        smith.SetOpen(false);
        yield return Wait(0.2f);

        var stash = go.GetComponent<DiabloStashUI>() ?? go.AddComponent<DiabloStashUI>();
        stash.SetOpen(true);
        yield return Wait(0.5f);
        yield return Shot("town_stash");
        stash.SetOpen(false);
        yield return Wait(0.2f);

        ContractProgress.Reset();
        var board = go.GetComponent<DiabloContractUI>() ?? go.AddComponent<DiabloContractUI>();
        board.SetOpen(true);
        yield return Wait(0.5f);
        yield return Shot("town_contracts");
        board.AcceptOffer(0);
        yield return Wait(0.3f);
        yield return Shot("town_contracts_active");
        board.SetOpen(false);
        DiabloClickController.ExternalDrive = false;
        yield return Wait(0.2f);

        var wp = go.GetComponent<DiabloWaypointUI>() ?? go.AddComponent<DiabloWaypointUI>();
        wp.SetOpen(true);
        yield return Wait(0.5f);
        yield return Shot("town_waypoint");
        wp.SetOpen(false);
        yield return Wait(0.2f);

        var shrineGo = GameObject.Find(RiskShrine.ShrineObjectName);
        if (shrineGo != null)
        {
            ZoneTravel.TeleportHero(go, shrineGo.transform.position + new Vector3(0f, 0.1f, -2.5f));
            yield return Wait(1.0f);
        }
        var shrine = go.GetComponent<DiabloRiskShrineUI>() ?? go.AddComponent<DiabloRiskShrineUI>();
        shrine.SetOpen(true);
        yield return Wait(0.5f);
        yield return Shot("town_shrine");
        shrine.SetOpen(false);
        Log($"TOWN panels shot shrine={(shrineGo != null)} smithPick={pick} contract={ContractProgress.HasContract}");
    }
}
