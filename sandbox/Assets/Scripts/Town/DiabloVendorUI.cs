using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

/// <summary>
/// Lantern Hold trade window (V toggles, Esc closes and saves; the flask owns key 1).
/// Fixes column layout, adds 3D item icons + rarity slots + PortraitVendor + live
/// hover comparison tooltip + affordability state, while preserving every test seam
/// including reflected private <c>stock</c> and public IsOpen, SetOpen, BuyOffer,
/// SellBagIndex, Refresh, TryCloseOnOutsideClick, Notice.
/// Click outside the panel closes; co-op trades route through the host relay.
/// </summary>
public sealed class DiabloVendorUI : MonoBehaviour
{
    public bool IsOpen { get; private set; }

    Canvas canvas;
    Transform panel;
    int openedFrame = -1;
    Text goldText;
    Text vendorDetailText;
    Text bagDetailText;
    Text inspectText;
    Transform vendorList;
    Transform bagList;

    VendorStock stock; // DO NOT rename: reflected by VendorLoopTests

    /// <summary>Offers on display (automation seam for the shotcheck compare pose).</summary>
    public VendorStock Stock => stock;
    Wallet wallet;
    Inventory inventory;
    Equipment equipment;

    void Awake()
    {
        EnsureBuilt();
    }

    void EnsureBuilt()
    {
        wallet = GetComponent<Wallet>();
        inventory = GetComponent<Inventory>();
        equipment = GetComponent<Equipment>();
        if (canvas != null) return;
        stock = GetComponent<DiabloNetworkPlayer>()?.CurrentNetworkStock
            ?? VendorStock.Roll(Vendor.StockSeed(VendorZoneSeed(), VendorClientId()));
        BuildUI();
    }

    /// <summary>Current assortment (relay-approved buys apply here).</summary>
    public VendorStock CurrentStock
    {
        get { EnsureBuilt(); return stock; }
    }

    /// <summary>Zone seed of the scene vendor (7 when none is placed).</summary>
    static int VendorZoneSeed()
    {
        var go = GameObject.Find(Vendor.VendorObjectName);
        var vendor = go != null ? go.GetComponent<Vendor>() : null;
        return vendor != null ? vendor.zoneSeed : 7;
    }

    /// <summary>Owning client id (0 offline/host — keeps the zone stock).</summary>
    ulong VendorClientId()
    {
        var p = GetComponent<DiabloNetworkPlayer>();
        return p != null && p.IsSpawned ? p.OwnerClientId : 0;
    }

    /// <summary>
    /// Bind the town vendor's stock so Restock() reaches the open window.
    /// Solo only: co-op peers keep their per-player (host-validated) stock.
    /// </summary>
    public void BindStock(VendorStock vendorStock)
    {
        EnsureBuilt();
        var relay = GetComponent<DiabloNetworkPlayer>();
        if (vendorStock == null || (relay != null && relay.IsSpawned)) return;
        stock = vendorStock;
        if (IsOpen) Refresh();
    }

    public void ApplyServerStock(VendorStock serverStock)
    {
        EnsureBuilt();
        stock = serverStock;
        if (IsOpen) Refresh();
    }

    void Update()
    {
        var mouse = UnityEngine.InputSystem.Mouse.current;
        // Click-away closes: a click outside the panel dismisses the window.
        // (V/Esc/button stay; the opening click must not close it right away.)
        if (IsOpen && mouse != null && mouse.leftButton.wasPressedThisFrame
            && Time.frameCount > openedFrame)
            TryCloseOnOutsideClick(mouse.position.ReadValue());
        if (DiabloUIFactory.IsRemoteMirror(this)) return;
        var kb = Keyboard.current;
        if (kb == null) return;
        if (kb.vKey.wasPressedThisFrame && (!DiabloUIFactory.IsAnyModalOpen(gameObject) || IsOpen))
        {
            SetOpen(!IsOpen);
            return;
        }
        if (kb.escapeKey.wasPressedThisFrame && IsOpen)
        {
            SetOpen(false);
            DiabloUIFactory.MarkEscConsumed();
            return;
        }
    }

    /// <summary>
    /// Close when the click lands outside the panel (headless-callable with an
    /// explicit screen position; the live Update path passes the mouse). True
    /// when the click closed the window.
    /// </summary>
    public bool TryCloseOnOutsideClick(Vector2 screenPos)
    {
        // Resolve live: a cached panel Transform can report null while its
        // GameObject still stands, so fall back to the path lookup (cheap,
        // runs only on click frames).
        var root = panel != null ? panel : transform.Find("VendorCanvas/Panel");
        if (!IsOpen || root == null) return false;
        var es = EventSystem.current;
        if (es == null) return false;
        var hits = new List<RaycastResult>();
        es.RaycastAll(new PointerEventData(es) { position = screenPos }, hits);
        foreach (var h in hits)
        {
            var t = h.gameObject != null ? h.gameObject.transform : null;
            if (t == root || (t != null && t.IsChildOf(root))) return false;
        }
        SetOpen(false);
        return true;
    }

    public void SetOpen(bool open)
    {
        if (!open) ShowSellConfirm(false);
        EnsureBuilt();
        if (DiabloUIFactory.IsRemoteMirror(this)) open = false;
        if (IsOpen == open) return;
        if (open)
        {
            DiabloUIFactory.CloseSecondaryPanels(gameObject, this);
            DiabloAudio.PlayUIClick();
        }
        IsOpen = open;
        if (open) openedFrame = Time.frameCount;
        canvas.gameObject.SetActive(open);
        if (!open) ItemTooltip.HideFor(gameObject);
        // Same effect as the inventory click guard: while the window is open
        // no click reaches movement or strikes (ExternalDrive ignores mouse
        // + WASD; the camera keeps tracking the hero).
        DiabloClickController.ExternalDrive = open;
        if (open) Refresh();
        else SaveService.SaveNow(gameObject);
    }

    /// <summary>Latest action feedback (funds/capacity/rejection). Test seam.</summary>
    public string Notice { get; private set; } = "";
    Text noticeText;
    void SetNotice(string text)
    {
        Notice = text ?? "";
        ShowNotice();
    }

    /// <summary>S5: sell by instance ID (visible Sell action routes here).</summary>
    public bool SellById(string instanceId)
    {
        EnsureBuilt();
        if (inventory == null) return false;
        int index = inventory.IndexOf(instanceId);
        if (index < 0) { SetNotice(Loc.T("inv.notice.gone")); Refresh(); return false; }
        SellBagIndex(index);
        return true;
    }

    /// <summary>
    /// Buy offers[index] (button hook). Solo/offline applies instantly; with
    /// a session running the host validates (range, row, once-only) and the
    /// purse/bag check runs at apply time — here and on approval alike.
    /// </summary>
    public void BuyOffer(int index)
    {
        EnsureBuilt();
        var relay = GetComponent<DiabloNetworkPlayer>();
        if (relay != null && relay.IsSpawned && CoopSessionRunning())
        {
            if (BuyPrecheck(index)) relay.RequestItemAction(DiabloNetworkPlayer.ItemAction.Buy, stock.offers[index].item);
            else SetNotice(BuyRejection(index));
            Refresh();
            return;
        }
        if (stock != null && stock.TryBuy(index, wallet, inventory))
        {
            DiabloAudio.PlayVendorBuy();
            SetNotice(Loc.F("vendor.notice.bought", LootDrop.ItemLabel(stock.offers[index].item)));
        }
        else SetNotice(BuyRejection(index));
        Refresh();
    }

    string BuyRejection(int index)
    {
        if (stock == null || index < 0 || index >= stock.offers.Count) return Loc.T("vendor.notice.gone");
        if (inventory != null && inventory.FreeSlots <= 0)
            return Loc.F("vendor.notice.bagfull", inventory != null ? inventory.Slots : Inventory.Capacity, inventory != null ? inventory.Slots : Inventory.Capacity);
        if (wallet != null) return Loc.F("vendor.notice.needgold", stock.offers[index].price);
        return Loc.T("vendor.notice.cannotbuy");
    }

    /// <summary>Local funds/bag/row pre-check before asking the host.</summary>
    bool BuyPrecheck(int index)
    {
        if (stock == null || wallet == null || inventory == null) return false;
        if (index < 0 || index >= stock.offers.Count) return false;
        if (inventory.FreeSlots <= 0) return false;
        return wallet.Gold >= stock.offers[index].price;
    }

    /// <summary>
    /// Sell bag[bagIndex] back (button hook). Same routing as buys; resale
    /// touches no shared stock, so the host only gates range and price.
    /// </summary>
    public void SellBagIndex(int index)
    {
        EnsureBuilt();
        var item = inventory?.Get(index);
        var relay = GetComponent<DiabloNetworkPlayer>();
        if (relay != null && relay.IsSpawned && CoopSessionRunning())
        {
            if (item != null) relay.RequestItemAction(DiabloNetworkPlayer.ItemAction.Sell, item);
            else SetNotice(Loc.T("vendor.notice.nothing"));
            Refresh();
            return;
        }
        if (VendorStock.TrySell(index, wallet, inventory))
        {
            DiabloAudio.PlayVendorSell();
            SetNotice(item != null ? Loc.F("vendor.notice.sold", LootDrop.ItemLabel(item)) : Loc.T("vendor.notice.sold.plain"));
        }
        else SetNotice(Loc.T("vendor.notice.salerejected"));
        Refresh();
    }

    Button sellAllButton, sellYesButton, sellNoButton;
    Text sellConfirmText;

    /// <summary>True while the sell-all confirmation is showing.</summary>
    public bool SellAllConfirmVisible { get; private set; }

    void ShowSellConfirm(bool show)
    {
        SellAllConfirmVisible = show;
        if (sellConfirmText != null) sellConfirmText.gameObject.SetActive(show);
        if (sellYesButton != null) sellYesButton.gameObject.SetActive(show);
        if (sellNoButton != null) sellNoButton.gameObject.SetActive(show);
        if (sellAllButton != null) sellAllButton.gameObject.SetActive(!show);
    }

    /// <summary>
    /// "Alle Rares verkaufen": shows the confirmation with count and gold sum.
    /// Returns the previewed gold (0 = nothing to sell, a notice explains it).
    /// </summary>
    public int RequestSellAllRares()
    {
        EnsureBuilt();
        int gold = VendorStock.PreviewSellAllRares(inventory, out int count);
        if (count == 0)
        {
            ShowSellConfirm(false);
            SetNotice(Loc.T("vendor.sellall.none"));
            Refresh();
            return 0;
        }
        if (sellConfirmText != null) sellConfirmText.text = Loc.F("vendor.sellall.confirm", count, gold);
        ShowSellConfirm(true);
        return gold;
    }

    /// <summary>Confirmed: sell every Rare in the bag (co-op: the host applies it).</summary>
    public void ConfirmSellAllRares()
    {
        EnsureBuilt();
        ShowSellConfirm(false);
        var relay = GetComponent<DiabloNetworkPlayer>();
        if (relay != null && relay.IsSpawned && CoopSessionRunning())
        {
            relay.RequestItemAction(DiabloNetworkPlayer.ItemAction.SellRares);
            Refresh();
            return;
        }
        int gold = VendorStock.SellAllRares(wallet, inventory, out int count);
        if (count > 0)
        {
            DiabloAudio.PlayVendorSell();
            SetNotice(Loc.F("vendor.sellall.done", count, gold));
        }
        else SetNotice(Loc.T("vendor.sellall.none"));
        Refresh();
    }

    public void CancelSellAllRares()
    {
        ShowSellConfirm(false);
    }

    /// <summary>True while a co-op session replicates (host + client alike).</summary>
    static bool CoopSessionRunning()
    {
        var nm = Unity.Netcode.NetworkManager.Singleton;
        if (nm == null || !nm.IsListening) return false;
        var local = nm.SpawnManager != null ? nm.SpawnManager.GetLocalPlayerObject() : null;
        return local != null;
    }

    // ---- sloplike-ui-stadt: wares grid, filter chips, selection + buy button ----

    TownFilter filter = TownFilter.All;
    int selectedOffer = -1;
    Button[] filterChips;
    Button buyButton;

    /// <summary>Active ware filter (chip bar; test seam).</summary>
    public TownFilter Filter => filter;

    /// <summary>Selected offer index (-1 = none). Clicking a ware selects it, the buy button buys it.</summary>
    public int SelectedOffer => selectedOffer;

    public void SetFilter(TownFilter f)
    {
        EnsureBuilt();
        filter = f;
        if (selectedOffer >= 0 && (stock == null || selectedOffer >= stock.offers.Count
            || !HudChrome.MatchesFilter(stock.offers[selectedOffer].item, f)))
            selectedOffer = -1;
        HudChrome.StyleFilterBar(filterChips, filter);
        Refresh();
    }

    public void SelectOffer(int index)
    {
        EnsureBuilt();
        selectedOffer = stock != null && index >= 0 && index < stock.offers.Count ? index : -1;
        Refresh();
        if (selectedOffer >= 0)
            InspectItem(stock.offers[selectedOffer].item, Loc.F("vendor.buy.offer", stock.offers[selectedOffer].price));
    }

    /// <summary>Buy the selected offer (buy button hook).</summary>
    public void BuySelected()
    {
        if (selectedOffer < 0) { SetNotice(Loc.T("vendor.buy.pick")); Refresh(); return; }
        int index = selectedOffer;
        selectedOffer = -1;
        BuyOffer(index);
    }

    /// <summary>Rebuild gold label, wares grid, bag grid and buy button.</summary>
    public void Refresh()
    {
        EnsureBuilt();
        if (goldText != null)
            goldText.text = wallet != null ? Loc.F("vendor.purse", wallet.Gold) : Loc.T("vendor.purse.none");
        if (stock != null && selectedOffer >= stock.offers.Count) selectedOffer = -1;
        RebuildVendor();
        RebuildBag();
        RefreshBuyButton();
        ShowNotice();
    }

    /// <summary>Status row only while there is something to say.</summary>
    void ShowNotice()
    {
        if (noticeText == null) return;
        noticeText.text = Notice;
        noticeText.transform.parent.gameObject.SetActive(!string.IsNullOrEmpty(Notice));
    }

    void RefreshBuyButton()
    {
        if (buyButton == null) return;
        var label = buyButton.transform.Find("Label")?.GetComponent<Text>();
        bool has = stock != null && selectedOffer >= 0 && selectedOffer < stock.offers.Count;
        if (label != null)
            label.text = has ? Loc.F("vendor.buy.offer", stock.offers[selectedOffer].price) : Loc.T("vendor.buy.pick");
        buyButton.interactable = has;
    }

    void RebuildVendor()
    {
        if (vendorList == null) return;
        HudChrome.ClearChildren(vendorList);
        if (stock == null)
        {
            if (vendorDetailText != null) vendorDetailText.text = Loc.T("vendor.notice.nostock");
            return;
        }
        if (vendorDetailText != null)
            vendorDetailText.text = stock.offers.Count == 0
                ? Loc.T("vendor.soldout")
                : Loc.F("vendor.offers.count", stock.offers.Count);
        int gold = wallet != null ? wallet.Gold : 0;
        for (int i = 0; i < stock.offers.Count; i++)
        {
            int index = i;
            var offer = stock.offers[i];
            if (!HudChrome.MatchesFilter(offer.item, filter)) continue;
            bool afford = gold >= offer.price;
            var tile = HudChrome.ItemTile(vendorList, "TradeRow", offer.item, $"{offer.price}g",
                afford ? DiabloPalette.GoldBright : DiabloPalette.Blood,
                index == selectedOffer,
                () => SelectOffer(index),
                () => InspectItem(offer.item, Loc.F("vendor.buy.offer", offer.price)));
            if (!Equipment.CanEquip(offer.item, RunProfile.ClassId))
                tile.GetComponent<Image>().color = new Color(0.6f, 0.55f, 0.55f, 1f);
            ItemTooltip.AttachHover(tile.gameObject, gameObject, () => offer.item, Loc.F("vendor.buy.offer", offer.price));
        }
    }

    void RebuildBag()
    {
        if (bagList == null) return;
        HudChrome.ClearChildren(bagList);
        if (inventory == null)
        {
            if (bagDetailText != null) bagDetailText.text = Loc.T("vendor.notice.nobag");
            return;
        }
        if (bagDetailText != null)
            bagDetailText.text = inventory.Count == 0
                ? Loc.T("vendor.bag.empty")
                : Loc.F("vendor.bag.header", inventory.Count, inventory.Slots);
        for (int i = 0; i < inventory.Count; i++)
        {
            int index = i;
            var item = inventory.Get(i);
            int price = VendorStock.SellPrice(item);
            var tile = HudChrome.ItemTile(bagList, "SellRow", item, $"+{price}g", DiabloPalette.TrimGold, false,
                () => SellBagIndex(index), () => InspectItem(item, Loc.F("vendor.sell", price)));
            ItemTooltip.AttachHover(tile.gameObject, gameObject, () => item, Loc.F("vendor.sell", price));
        }
        for (int i = inventory.Count; i < inventory.Slots; i++)
            HudChrome.Inset(bagList, "EmptySlot");
    }

    void InspectItem(ItemInstance item, string tradeTag)
    {
        if (inspectText == null || item == null) return;
        var eq = equipment != null ? equipment.GetEquipped(item.slot) : null;
        string eqName = eq != null ? LootDrop.ItemLabel(eq) : Loc.T("town.emptyslot");
        inspectText.text = $"<b>{LootDrop.ItemLabel(item)}</b> ({tradeTag}) vs {eqName}:\n{DiabloInventoryUI.CompareSummary(item, eq)}";
    }

    // Artboard geometry (docs/ui-redesign/stadt-spec.md): trade panel left, bag sheet right.
    const float PanelW = 900f, PanelH = 960f, BagW = 860f, Gap = 40f;
    const float WaresTop = 172f; // header 64+18, filter row 44+12, wares heading 22+12

    void BuildUI()
    {
        var canvasGo = new GameObject("VendorCanvas");
        canvasGo.SetActive(false);
        canvasGo.transform.SetParent(transform, false);
        canvas = DiabloUIFactory.ConfigureOverlayCanvas(canvasGo, sortingOrder: 23); // above the minimap (22), below pause (24)
        HudChrome.Scrim(canvasGo.transform);

        float left = -(PanelW + Gap + BagW) * 0.5f;
        var p = HudChrome.TownPanel(canvasGo.transform, "Panel", new Vector2(PanelW, PanelH),
            new Vector2(left + PanelW * 0.5f, 0f), Loc.T("vendor.title"), () => SetOpen(false));
        panel = p;

        // Filter chips + purse
        var top = HudChrome.Row(p, "PurseRow", HudChrome.MenuButtonHeight, 8f);
        filterChips = HudChrome.FilterBar(top.transform, "FilterBar", filter, SetFilter);
        HudChrome.Spacer(top.transform).GetComponent<LayoutElement>().flexibleWidth = 1f;
        goldText = HudChrome.Body(top.transform, "GoldLabel", Loc.T("vendor.purse.none"), 18, DiabloPalette.GoldCoin, TextAnchor.MiddleRight, bold: true);
        DiabloUIFactory.SetLayout(goldText.gameObject, prefH: 44f, prefW: 220f);

        var head = HudChrome.Row(p, "WaresHead", 22f, 8f);
        var wl = HudChrome.SectionLabel(head.transform, "Heading", Loc.T("vendor.wares").ToUpperInvariant());
        DiabloUIFactory.SetLayout(wl.gameObject, prefH: 22f, prefW: 200f);
        vendorDetailText = HudChrome.Body(head.transform, "Subtitle", "", 14, DiabloPalette.ParchmentDim, TextAnchor.MiddleRight);
        DiabloUIFactory.SetLayout(vendorDetailText.gameObject, prefH: 22f, flexW: 1f);

        // Columns: wares grid in the panel, the bag sheet docked to the right of it.
        var colsGo = new GameObject("Columns", typeof(RectTransform));
        colsGo.transform.SetParent(p, false);
        DiabloUIFactory.SetLayout(colsGo, prefH: 318f, flexW: 1f);
        var cols = colsGo.AddComponent<HorizontalLayoutGroup>();
        cols.childControlWidth = true;
        cols.childControlHeight = true;
        cols.childForceExpandWidth = true;
        cols.childForceExpandHeight = true;
        var vCol = new GameObject("VendorColumn", typeof(RectTransform));
        vCol.transform.SetParent(colsGo.transform, false);
        HudChrome.Column(vCol, 0, 0, 0, 0, 0f);
        vendorList = HudChrome.TileGrid(vCol.transform, "VendorRows", 96f, 10f, 8, 318f);

        BuildBagSheet(colsGo.transform);

        inspectText = HudChrome.CompareCard(p, "InspectBox", Loc.T("vendor.hint"), 150f);

        var act = HudChrome.Row(p, "BuyRow", 50f, 10f);
        buyButton = HudChrome.MenuButton(act.transform, "BuySelectedButton", Loc.T("vendor.buy.pick"), MenuButtonKind.Primary, BuySelected, 17, 50f);
        DiabloUIFactory.SetLayout(buyButton.gameObject, prefH: 50f, prefW: 300f);
        HudChrome.Spacer(act.transform).GetComponent<LayoutElement>().flexibleWidth = 1f;
        var resale = HudChrome.Body(act.transform, "ResaleHint", Loc.T("vendor.resale"), 14, DiabloPalette.ParchmentDim, TextAnchor.MiddleRight);
        DiabloUIFactory.SetLayout(resale.gameObject, prefH: 50f, prefW: 300f);

        // sloplike-vendor-sell-all: one button sells every Rare in the bag after a confirm with the gold sum.
        var sellRow = HudChrome.Row(p, "SellAllRow", HudChrome.MenuButtonHeight, 8f);
        sellAllButton = HudChrome.MenuButton(sellRow.transform, "SellAllRaresButton", Loc.T("vendor.sellall"), MenuButtonKind.Gold, () => RequestSellAllRares());
        DiabloUIFactory.SetLayout(sellAllButton.gameObject, prefH: 44f, prefW: 260f);
        sellConfirmText = HudChrome.Body(sellRow.transform, "SellAllConfirmText", "", 15, DiabloPalette.GoldCoin, TextAnchor.MiddleLeft);
        DiabloUIFactory.SetLayout(sellConfirmText.gameObject, prefH: 44f, flexW: 1f);
        sellYesButton = HudChrome.MenuButton(sellRow.transform, "SellAllYesButton", Loc.T("vendor.sellall.yes"), MenuButtonKind.Primary, () => ConfirmSellAllRares());
        DiabloUIFactory.SetLayout(sellYesButton.gameObject, prefH: 44f, prefW: 150f);
        sellNoButton = HudChrome.MenuButton(sellRow.transform, "SellAllNoButton", Loc.T("vendor.sellall.no"), MenuButtonKind.Dim, () => CancelSellAllRares());
        DiabloUIFactory.SetLayout(sellNoButton.gameObject, prefH: 44f, prefW: 150f);
        ShowSellConfirm(false);

        noticeText = HudChrome.StatusRow(p, "Notice", DiabloPalette.TrimGold, 44f, 15);

        HudChrome.PinBottom(HudChrome.KeyFooter(p, "Footer", ("V", Loc.T("vendor.key.toggle")), ("1", Loc.T("vendor.key.flask")), ("Esc", Loc.T("town.key.close"))), 44f);
        // Explicit footer close (direct child "SmallButton": the save-on-close contract tests click it).
        HudChrome.FooterClose(p, Loc.T("town.close"), () => SetOpen(false));
    }

    /// <summary>Bag sheet (sell side) docked right of the trade panel; stays under Panel so clicks count as inside.</summary>
    void BuildBagSheet(Transform columns)
    {
        var sheet = HudChrome.MenuPanel(columns, "BagColumn", new Vector2(BagW, PanelH));
        var le = sheet.gameObject.AddComponent<LayoutElement>();
        le.ignoreLayout = true;
        sheet.anchorMin = sheet.anchorMax = sheet.pivot = new Vector2(1f, 1f);
        sheet.anchoredPosition = new Vector2(22f + Gap + BagW, WaresTop);
        HudChrome.MenuHeader(sheet, Loc.T("vendor.yourbag"), null);
        bagDetailText = HudChrome.Body(sheet, "Subtitle", "", 15, DiabloPalette.ParchmentDim);
        HudChrome.TopLeft(bagDetailText.rectTransform, 22f, 80f, BagW - 44f, 24f);
        bagList = HudChrome.TileGrid(sheet, "BagRows", 92f, 10f, 8, 0f);
        HudChrome.TopLeft((RectTransform)bagList.parent.parent, 22f, 116f, BagW - 44f, PanelH - 116f - 70f);
        var hint = HudChrome.Body(sheet, "BagHint", Loc.T("vendor.bag.hint"), 15, DiabloPalette.ParchmentDim);
        HudChrome.TopLeft(hint.rectTransform, 22f, PanelH - 56f, BagW - 44f, 30f);
    }
}
