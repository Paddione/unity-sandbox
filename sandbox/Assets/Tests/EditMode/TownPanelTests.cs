using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.UI;

/// <summary>sloplike-ui-stadt: filter chips, vendor select+buy, stash filter, smith salvage button, contract abandon.</summary>
public class TownPanelTests
{
    GameObject hero;

    [SetUp]
    public void Setup()
    {
        RunProfile.Reset();
        ContractProgress.Reset();
        Wallet.ResetRun();
        hero = new GameObject("TownPanelHero");
        hero.AddComponent<Equipment>();
        hero.AddComponent<Inventory>();
        hero.AddComponent<Wallet>();
    }

    [TearDown]
    public void Teardown()
    {
        if (hero != null) Object.DestroyImmediate(hero);
        foreach (var go in Object.FindObjectsByType<ContractObjective>(FindObjectsSortMode.None))
            Object.DestroyImmediate(go.gameObject);
        DiabloClickController.ExternalDrive = false;
        ContractProgress.Reset();
        RunProfile.Reset();
        if (SaveService.HasSave()) SaveService.DeleteSave();
    }

    static ItemInstance Piece(ItemSlot slot) =>
        new ItemInstance { slot = slot, rarity = ItemRarity.Magic, baseType = slot.ToString() };

    [Test]
    public void Filter_SortsSlotsIntoWeaponsArmorConsumables()
    {
        Assert.IsTrue(HudChrome.MatchesFilter(Piece(ItemSlot.Weapon), TownFilter.Weapons));
        Assert.IsFalse(HudChrome.MatchesFilter(Piece(ItemSlot.Weapon), TownFilter.Armor));
        foreach (var s in new[] { ItemSlot.Armor, ItemSlot.Helmet, ItemSlot.Gloves, ItemSlot.Boots, ItemSlot.Belt })
        {
            Assert.IsTrue(HudChrome.MatchesFilter(Piece(s), TownFilter.Armor), s + " is armor");
            Assert.IsFalse(HudChrome.MatchesFilter(Piece(s), TownFilter.Consumables));
        }
        Assert.IsTrue(HudChrome.MatchesFilter(Piece(ItemSlot.Consumable), TownFilter.Consumables));
        foreach (ItemSlot s in System.Enum.GetValues(typeof(ItemSlot)))
            Assert.IsTrue(HudChrome.MatchesFilter(Piece(s), TownFilter.All));
        Assert.IsFalse(HudChrome.MatchesFilter(null, TownFilter.All));
    }

    [Test]
    public void Vendor_FilterShowsOnlyMatchingWares_AndChipsFollow()
    {
        var ui = hero.AddComponent<DiabloVendorUI>();
        var stock = VendorStock.Roll(1234);
        ui.BindStock(stock);
        ui.SetOpen(true);
        var rows = hero.transform.Find("VendorCanvas/Panel/Columns/VendorColumn/Scroll/Viewport/VendorRows");
        Assert.AreEqual(stock.offers.Count, rows.childCount, "All shows every ware");

        ui.SetFilter(TownFilter.Weapons);
        int weapons = stock.offers.Count(o => o.item.slot == ItemSlot.Weapon);
        Assert.AreEqual(weapons, rows.childCount, "weapon chip shows only weapons");
        var chip = hero.transform.Find("VendorCanvas/Panel/PurseRow/FilterBar/Filter_Weapons");
        Assert.IsNotNull(chip);
        Assert.AreEqual(DiabloPalette.MenuChipActive, chip.GetComponent<Image>().color, "active chip is highlighted");
        ui.SetOpen(false);
    }

    [Test]
    public void Vendor_ClickSelects_BuyButtonBuysSelected()
    {
        var ui = hero.AddComponent<DiabloVendorUI>();
        var stock = VendorStock.Roll(1234);
        ui.BindStock(stock);
        hero.GetComponent<Wallet>().Add(5000);
        ui.SetOpen(true);
        var buy = hero.transform.Find("VendorCanvas/Panel/BuyRow/BuySelectedButton").GetComponent<Button>();
        Assert.IsFalse(buy.interactable, "nothing selected yet");

        int before = stock.offers.Count;
        ui.SelectOffer(0);
        Assert.AreEqual(0, ui.SelectedOffer);
        Assert.AreEqual(0, hero.GetComponent<Inventory>().Count, "selecting never buys");
        Assert.IsTrue(buy.interactable);

        buy.onClick.Invoke();
        Assert.AreEqual(1, hero.GetComponent<Inventory>().Count, "buy button moves the ware into the bag");
        Assert.AreEqual(before - 1, stock.offers.Count);
        Assert.AreEqual(-1, ui.SelectedOffer, "selection clears after the buy");
        ui.SetOpen(false);
    }

    [Test]
    public void Stash_FilterHidesOtherSlots()
    {
        RunProfile.Stash.Add(ItemDatabase.CreateStarterSword());
        RunProfile.Stash.Add(Piece(ItemSlot.Helmet));
        var ui = hero.AddComponent<DiabloStashUI>();
        ui.SetOpen(true);
        var rows = hero.transform.Find("StashCanvas/Panel/Columns/StashColumn/Scroll/Viewport/Rows");
        Assert.AreEqual(2, rows.GetComponentsInChildren<Button>().Length);
        Assert.AreEqual(Stash.Capacity, rows.childCount, "All also draws the empty locker slots");
        ui.SetFilter(TownFilter.Armor);
        Assert.AreEqual(1, rows.childCount, "armor chip keeps only the helmet");
        ui.SetOpen(false);
    }

    [Test]
    public void Stash_ClosedWindowDrawsNoScrim()
    {
        var ui = hero.AddComponent<DiabloStashUI>();
        ui.Refresh(); // EditMode: no Awake, Refresh builds the window
        Assert.IsFalse(ui.IsOpen);
        Assert.IsFalse(hero.transform.Find("StashCanvas").GetComponent<Canvas>().enabled, "closed stash never blocks the screen");
    }

    [Test]
    public void Smith_SalvageButtonNeedsASelection()
    {
        var ui = hero.AddComponent<DiabloSmithUI>();
        ui.Refresh(); // EditMode: no Awake, Refresh builds the window
        Assert.IsFalse(hero.transform.Find("SmithCanvas").GetComponent<Canvas>().enabled, "closed smith never blocks the screen");
        ui.SalvageSelected();
        Assert.AreEqual(Loc.T("smith.msg.pickitem"), ui.LastMessage);
    }

    static ContractOffer Offer(string id) => new ContractOffer
    {
        id = id, type = ContractType.Hunt, zone = ActProgress.Town, position = new Vector3(3f, 0f, 3f), gold = 40, targetName = "Ash Elite",
    };

    [Test]
    public void Contract_AbandonOnlyWhileActive()
    {
        Assert.IsFalse(ContractProgress.TryAbandon(), "nothing to abandon");
        Assert.IsTrue(ContractProgress.TryAccept(Offer("c1")));
        Assert.IsTrue(ContractProgress.TryAbandon());
        Assert.IsFalse(ContractProgress.HasContract, "abandon frees the board");
        Assert.IsTrue(ContractProgress.TryAccept(Offer("c2")), "a new contract can be taken afterwards");
        Assert.IsTrue(ContractProgress.TryComplete("c2"));
        Assert.IsFalse(ContractProgress.TryAbandon(), "a finished contract keeps its reward");
        Assert.IsTrue(ContractProgress.HasContract);
    }

    [Test]
    public void ContractUI_AbandonDespawnsObjective_AndShowsOffersAgain()
    {
        var ui = hero.AddComponent<DiabloContractUI>();
        ui.SetOpen(true);
        Assert.IsTrue(ui.AcceptOffer(0));
        Assert.IsNotNull(GameObject.Find(ContractObjective.ObjectivePrefix + ContractProgress.ActiveOffer.id));
        Assert.AreEqual(1, ui.Lines.Count, "active contract replaces the offer list");

        Assert.IsTrue(ui.Abandon());
        Assert.IsFalse(ContractProgress.HasContract);
        Assert.AreEqual(0, Object.FindObjectsByType<ContractObjective>(FindObjectsSortMode.None).Length, "objective despawned");
        Assert.AreEqual(ui.ShownOffers.Length, ui.Lines.Count, "offers are back");
        Assert.AreEqual(Loc.T("contract.notice.abandoned"), ui.Notice);
        Assert.IsFalse(ui.Abandon(), "nothing left to abandon");
        ui.SetOpen(false);
        Assert.IsFalse(DiabloClickController.ExternalDrive);
    }
}
