using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

/// <summary>
/// Lantern Hold shared vault / stash chest UI with two scrollable icon-backed columns
/// (Vault Chest 40 slots <-> Hero Bag 20 slots) and a bottom hover inspection bar.
/// </summary>
public sealed class DiabloStashUI : MonoBehaviour
{
    public bool IsOpen { get; private set; }

    Canvas canvas;
    Text countText;
    Text inspectText;
    Transform stashList;
    Transform bagList;
    Inventory inventory;
    Equipment equipment;

    void Awake()
    {
        EnsureBuilt();
        SetOpen(false);
    }

    void EnsureBuilt()
    {
        inventory = GetComponent<Inventory>();
        equipment = GetComponent<Equipment>();
        if (canvas != null) return;
        BuildUI();
    }

    void Update()
    {
        if (DiabloUIFactory.IsRemoteMirror(this)) return;
        var kb = Keyboard.current;
        if (kb == null) return;
        if (kb.escapeKey.wasPressedThisFrame && IsOpen)
        {
            SetOpen(false);
            DiabloUIFactory.MarkEscConsumed();
        }
    }

    public void SetOpen(bool open)
    {
        EnsureBuilt();
        if (DiabloUIFactory.IsRemoteMirror(this)) open = false;
        if (IsOpen == open) return;
        if (open)
        {
            DiabloUIFactory.CloseSecondaryPanels(gameObject, this);
            DiabloAudio.PlayUIClick();
        }
        IsOpen = open;
        if (canvas != null) canvas.enabled = open;
        if (!open) ItemTooltip.HideFor(gameObject);
        DiabloClickController.ExternalDrive = open;
        if (open) Refresh();
        else if (Diablo.IsLocalAuthority()) SaveService.SaveNow(gameObject);
    }

    public bool StoreBagIndex(int index)
    {
        EnsureBuilt();
        var relay = GetComponent<DiabloNetworkPlayer>();
        if (relay != null && relay.IsSpawned)
        {
            var item = inventory?.Get(index);
            return item != null && relay.RequestItemAction(DiabloNetworkPlayer.ItemAction.Store, item);
        }
        bool ok = StashChest.Store(inventory, RunProfile.Stash, index);
        if (ok) { DiabloAudio.PlayUIClick(); Refresh(); }
        return ok;
    }

    public bool TakeStashIndex(int index)
    {
        EnsureBuilt();
        var relay = GetComponent<DiabloNetworkPlayer>();
        if (relay != null && relay.IsSpawned)
        {
            var item = RunProfile.Stash.Get(index);
            return item != null && relay.RequestItemAction(DiabloNetworkPlayer.ItemAction.Take, item);
        }
        bool ok = StashChest.Take(RunProfile.Stash, inventory, index);
        if (ok) { DiabloAudio.PlayLoot(); Refresh(); }
        return ok;
    }

    /// <summary>Header line (test seam).</summary>
    public string CountLine() =>
        Loc.F("stash.count", RunProfile.Stash.Count, Stash.Capacity, (inventory != null ? inventory.Count : 0), inventory != null ? inventory.Slots : Inventory.Capacity);

    TownFilter filter = TownFilter.All;
    Button[] filterChips;

    /// <summary>Active stash filter (chip bar; test seam).</summary>
    public TownFilter Filter => filter;

    public void SetFilter(TownFilter f)
    {
        EnsureBuilt();
        filter = f;
        HudChrome.StyleFilterBar(filterChips, filter);
        Refresh();
    }

    public void Refresh()
    {
        EnsureBuilt();
        if (countText != null) countText.text = CountLine();
        Rebuild(stashList, RunProfile.Stash.Count, Stash.Capacity, i => RunProfile.Stash.Get(i), true, i => TakeStashIndex(i));
        Rebuild(bagList, inventory != null ? inventory.Count : 0, inventory != null ? inventory.Slots : 0, i => inventory.Get(i), false, i => StoreBagIndex(i));
    }

    void Rebuild(Transform list, int count, int capacity, System.Func<int, ItemInstance> get, bool filtered, System.Action<int> onClick)
    {
        if (list == null) return;
        HudChrome.ClearChildren(list);
        int shown = 0;
        for (int i = 0; i < count; i++)
        {
            int index = i;
            var item = get(i);
            if (item == null) continue;
            if (filtered && !HudChrome.MatchesFilter(item, filter)) continue;
            var tile = HudChrome.ItemTile(list, "StashButton", item, null, DiabloPalette.Parchment, false,
                () => onClick(index), () => InspectItem(item));
            ItemTooltip.AttachHover(tile.gameObject, gameObject, () => item);
            shown++;
        }
        int empties = filtered && filter != TownFilter.All ? 0 : capacity - shown;
        for (int i = 0; i < empties; i++) HudChrome.Inset(list, "EmptySlot");
    }

    void InspectItem(ItemInstance item)
    {
        if (inspectText == null || item == null) return;
        var eq = equipment != null ? equipment.GetEquipped(item.slot) : null;
        string eqName = eq != null ? LootDrop.ItemLabel(eq) : Loc.T("town.emptyslot");
        inspectText.text = $"<b>{LootDrop.ItemLabel(item)}</b> vs {eqName}:\n{DiabloInventoryUI.CompareSummary(item, eq)}";
    }

    // Artboard geometry (docs/ui-redesign/stadt-spec.md): stash panel left, bag sheet right.
    const float PanelW = 900f, PanelH = 960f, BagW = 860f, Gap = 40f;
    const float GridTop = 172f; // header 64+18, filter row 44+12, count line 22+12

    void BuildUI()
    {
        var canvasGo = new GameObject("StashCanvas");
        canvasGo.transform.SetParent(transform, false);
        canvas = DiabloUIFactory.ConfigureOverlayCanvas(canvasGo, sortingOrder: 23); // above the minimap (22), below pause (24)
        canvas.enabled = IsOpen; // the full-screen scrim must never linger while closed
        HudChrome.Scrim(canvasGo.transform);

        float left = -(PanelW + Gap + BagW) * 0.5f;
        var p = HudChrome.TownPanel(canvasGo.transform, "Panel", new Vector2(PanelW, PanelH),
            new Vector2(left + PanelW * 0.5f, 0f), Loc.T("stash.title"), () => SetOpen(false));

        var top = HudChrome.Row(p, "FilterRow", HudChrome.MenuButtonHeight, 8f);
        filterChips = HudChrome.FilterBar(top.transform, "FilterBar", filter, SetFilter);

        var head = HudChrome.Row(p, "ChestHead", 22f, 8f);
        var hl = HudChrome.SectionLabel(head.transform, "Heading", Loc.T("stash.chest"));
        DiabloUIFactory.SetLayout(hl.gameObject, prefH: 22f, flexW: 1f);
        countText = HudChrome.Body(head.transform, "CountLine", Loc.T("stash.count.zero"), 15, DiabloPalette.Parchment, TextAnchor.MiddleRight);
        DiabloUIFactory.SetLayout(countText.gameObject, prefH: 22f, prefW: 380f);

        var colsGo = new GameObject("Columns", typeof(RectTransform));
        colsGo.transform.SetParent(p, false);
        DiabloUIFactory.SetLayout(colsGo, prefH: 530f, flexW: 1f);
        var cols = colsGo.AddComponent<HorizontalLayoutGroup>();
        cols.childControlWidth = true;
        cols.childControlHeight = true;
        cols.childForceExpandWidth = true;
        cols.childForceExpandHeight = true;
        var sCol = new GameObject("StashColumn", typeof(RectTransform));
        sCol.transform.SetParent(colsGo.transform, false);
        HudChrome.Column(sCol, 0, 0, 0, 0, 0f);
        stashList = HudChrome.TileGrid(sCol.transform, "Rows", 96f, 10f, 8, 530f);

        var sheet = HudChrome.MenuPanel(colsGo.transform, "BagColumn", new Vector2(BagW, PanelH));
        sheet.gameObject.AddComponent<LayoutElement>().ignoreLayout = true;
        sheet.anchorMin = sheet.anchorMax = sheet.pivot = new Vector2(1f, 1f);
        sheet.anchoredPosition = new Vector2(22f + Gap + BagW, GridTop);
        HudChrome.MenuHeader(sheet, Loc.T("stash.bag"), null);
        bagList = HudChrome.TileGrid(sheet, "Rows", 92f, 10f, 8, 0f);
        HudChrome.TopLeft((RectTransform)bagList.parent.parent, 22f, 84f, BagW - 44f, PanelH - 84f - 70f);
        var bh = HudChrome.Body(sheet, "BagHint", Loc.T("stash.bag.hint"), 15, DiabloPalette.ParchmentDim);
        HudChrome.TopLeft(bh.rectTransform, 22f, PanelH - 56f, BagW - 44f, 30f);

        inspectText = HudChrome.CompareCard(p, "InspectBox", Loc.T("stash.hint"), 150f);

        HudChrome.PinBottom(HudChrome.KeyFooter(p, "Footer", ("Esc", Loc.T("town.key.closesave"))), 44f);
        HudChrome.FooterClose(p, Loc.T("town.close"), () => SetOpen(false));
    }
}
