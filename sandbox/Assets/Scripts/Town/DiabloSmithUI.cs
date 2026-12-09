using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Lantern-Hold-Schmiedefenster (UGUI, zur Laufzeit gebaut wie
/// <see cref="DiabloVendorUI"/> — kein Prefab-Churn, HD-Skalierung 1920×1080).
/// Listet die Tasche mit Materialertrag, zeigt je Auswahl Preis, bisherige
/// Eigenschaft, möglichen Ersatz und Rollspanne; nach Erfolg den tatsächlichen
/// Rollwert plus Kontostände. `F` toggelt, `Esc`/Button schließt (saves).
/// Stash-Transfers und Aus-/Anlegen ändern nichts am Verfahren: Die Station
/// arbeitet immer auf Taschen-Referenzen, der bearbeitete Slot bleibt erhalten.
/// Public contract für Tests: IsOpen, SetOpen, SalvageIndex, ReforgeSelected,
/// SelectBag, SelectAffix, SelectReplacement, Refresh, LastMessage.
/// </summary>
public sealed class DiabloSmithUI : MonoBehaviour
{
    public bool IsOpen { get; private set; }

    /// <summary>Letzte Rückmeldung (Erfolg mit Rollwert / Ablehnungsgrund).</summary>
    public string LastMessage { get; private set; } = "";

    Canvas canvas;
    Text purseText;
    Text detailText;
    Text messageText;
    Transform bagList;
    Transform affixList;
    Transform replacementList;
    bool building;

    Inventory inventory;
    Wallet wallet;
    int selectedBag = -1;
    int selectedAffix = -1;
    string selectedReplacement;

    void Awake()
    {
        EnsureBuilt();
        SetOpen(false);
    }

    void EnsureBuilt()
    {
        if (canvas != null) return;
        wallet = GetComponent<Wallet>();
        inventory = GetComponent<Inventory>();
        BuildUI();
    }

    void Update()
    {
        var kb = UnityEngine.InputSystem.Keyboard.current;
        if (kb == null) return;
        if (kb.fKey.wasPressedThisFrame) SetOpen(!IsOpen);
        if (kb.escapeKey.wasPressedThisFrame && IsOpen) SetOpen(false);
    }

    public void SetOpen(bool open)
    {
        EnsureBuilt();
        if (IsOpen == open) return;
        if (open) DiabloAudio.PlayUIClick();
        IsOpen = open;
        if (canvas != null) canvas.enabled = open;
        if (!open) ItemTooltip.HideFor(gameObject);
        DiabloClickController.ExternalDrive = open;
        if (open) Refresh();
        else SaveService.SaveNow(gameObject);
    }

    public void SelectBag(int index)
    {
        EnsureBuilt();
        selectedBag = index;
        selectedAffix = -1;
        selectedReplacement = null;
        Refresh();
    }

    public void SelectAffix(int index)
    {
        EnsureBuilt();
        selectedAffix = index;
        selectedReplacement = null;
        Refresh();
    }

    public void SelectReplacement(string key)
    {
        EnsureBuilt();
        selectedReplacement = key;
        Refresh();
    }

    /// <summary>Verwertet Tasche[index] (Button-Hook).</summary>
    public void SalvageIndex(int index)
    {
        EnsureBuilt();
        var item = inventory != null ? inventory.Get(index) : null;
        if (item == null) { Say(Loc.T("smith.msg.noitem")); return; }
        int before = inventory.Count;
        if (SmithingService.TrySalvage(gameObject, index, item))
        {
            Say(Loc.F("smith.msg.salvaged", LootDrop.ItemLabel(item)));
            if (selectedBag >= before - 1) selectedBag = -1;
            DiabloAudio.PlayLoot();
        }
        else Say(Loc.T("smith.msg.salvagerejected"));
        Refresh();
    }

    /// <summary>Schmiedet die Auswahl um (Button-Hook).</summary>
    public void ReforgeSelected()
    {
        EnsureBuilt();
        var item = inventory != null ? inventory.Get(selectedBag) : null;
        if (item == null || selectedAffix < 0 || string.IsNullOrEmpty(selectedReplacement))
        { Say(Loc.T("smith.msg.pickall")); return; }
        if (SmithingService.TryReforge(gameObject, selectedBag, item, selectedAffix, selectedReplacement))
        {
            float v = item.affixes[selectedAffix].value;
            Say(Loc.F("smith.msg.reforged", AffixLibrary.Describe(new Affix(selectedReplacement, v)), item.affixTier));
            DiabloAudio.PlayLoot();
        }
        else Say(Loc.T("smith.msg.reforgerejected"));
        Refresh();
    }

    Text goldValue, materialValue;
    Button salvageButton, reforgeButton;

    /// <summary>Zerlegt den gewählten Taschen-Gegenstand (Zerlegen-Button).</summary>
    public void SalvageSelected()
    {
        if (selectedBag < 0) { Say(Loc.T("smith.msg.pickitem")); Refresh(); return; }
        SalvageIndex(selectedBag);
    }

    /// <summary>Gold/Material und alle Listen aus dem State neu aufbauen.</summary>
    public void Refresh()
    {
        EnsureBuilt();
        SmithingService.ReforgeCost(out int mat, out int gold);
        if (goldValue != null) goldValue.text = wallet != null ? wallet.Gold.ToString() : "—";
        if (materialValue != null) materialValue.text = RunProfile.SmithingMaterial.ToString();
        if (purseText != null) purseText.text = Loc.F("smith.cost", mat, gold);
        RebuildBag();
        RebuildAffixes();
        RebuildReplacements();
        var item = inventory != null ? inventory.Get(selectedBag) : null;
        if (salvageButton != null)
        {
            int y = item != null ? SmithingService.SalvageYield(item) : 0;
            salvageButton.interactable = item != null && y > 0;
            var l = salvageButton.transform.Find("Label")?.GetComponent<Text>();
            if (l != null) l.text = y > 0 ? Loc.F("smith.btn.salvage", y) : Loc.T("smith.btn.salvage.none");
        }
        if (reforgeButton != null)
        {
            var l = reforgeButton.transform.Find("Label")?.GetComponent<Text>();
            if (l != null) l.text = Loc.F("smith.btn.reforge.cost", mat, gold);
            reforgeButton.interactable = item != null && selectedAffix >= 0 && !string.IsNullOrEmpty(selectedReplacement);
        }
        if (messageText != null)
        {
            messageText.text = LastMessage;
            messageText.transform.parent.gameObject.SetActive(!string.IsNullOrEmpty(LastMessage));
        }
    }

    void Say(string msg) { LastMessage = msg; }

    void RebuildBag()
    {
        if (bagList == null) return;
        HudChrome.ClearChildren(bagList);
        if (inventory == null) return;
        for (int i = 0; i < inventory.Count; i++)
        {
            int index = i;
            var item = inventory.Get(i);
            int yield = SmithingService.SalvageYield(item);
            var btn = HudChrome.ItemTile(bagList, "Row", item, yield > 0 ? "+" + yield : null, DiabloPalette.GoldCoin,
                index == selectedBag, () => SelectBag(index));
            ItemTooltip.AttachHover(btn.gameObject, gameObject, () => item);
        }
    }

    void RebuildAffixes()
    {
        if (affixList == null) return;
        HudChrome.ClearChildren(affixList);
        var item = inventory != null ? inventory.Get(selectedBag) : null;
        if (detailText != null)
            detailText.text = item == null ? Loc.T("smith.msg.pickitem") :
                item.reforgeIndexPlusOne != 0
                    ? Loc.F("smith.detail.bound", LootDrop.ItemLabel(item), item.reforgeIndexPlusOne)
                    : Loc.F("smith.detail.pickaffix", LootDrop.ItemLabel(item));
        if (item == null || item.affixes == null) return;
        for (int i = 0; i < item.affixes.Count; i++)
        {
            int index = i;
            bool locked = item.reforgeIndexPlusOne != 0; // one reforge per item binds every stat
            HudChrome.ListRow(affixList, "Row", AffixLibrary.Describe(item.affixes[i]), locked ? Loc.T("smith.locked") : null,
                index == selectedAffix, locked, () => SelectAffix(index));
        }
    }

    void RebuildReplacements()
    {
        if (replacementList == null) return;
        HudChrome.ClearChildren(replacementList);
        var item = inventory != null ? inventory.Get(selectedBag) : null;
        if (item == null || selectedAffix < 0) return;
        foreach (var key in SmithingService.ReplacementCandidates(item))
        {
            var def = AffixLibrary.Get(key);
            def.Range(item.affixTier, out float min, out float max);
            HudChrome.ListRow(replacementList, "Row", AffixLibrary.StatName(key),
                Loc.F("smith.range", min, max, item.affixTier), key == selectedReplacement, false, () => SelectReplacement(key));
        }
    }

    // ---------- build (sloplike-ui-stadt, docs/ui-redesign/stadt-spec.md) ----------

    void BuildUI()
    {
        building = true;
        var canvasGo = new GameObject("SmithCanvas");
        canvasGo.transform.SetParent(transform, false);
        canvas = DiabloUIFactory.ConfigureOverlayCanvas(canvasGo, sortingOrder: 23); // above the minimap (22), below pause (24)
        canvas.enabled = IsOpen; // the full-screen scrim must never linger while closed
        HudChrome.Scrim(canvasGo.transform);

        var p = HudChrome.TownPanel(canvasGo.transform, "Panel", new Vector2(900f, 960f), Vector2.zero,
            Loc.T("smith.title"), () => SetOpen(false));

        var stats = HudChrome.Row(p, "PurseRow", 64f, 12f);
        goldValue = HudChrome.StatTile(stats.transform, "GoldTile", Loc.T("smith.gold"), 180f);
        materialValue = HudChrome.StatTile(stats.transform, "MaterialTile", Loc.T("smith.material"), 180f);
        purseText = HudChrome.StatTile(stats.transform, "CostTile", Loc.T("smith.costlabel"));
        purseText.font = DiabloUIFactory.BodyFont;
        purseText.fontSize = 17;
        purseText.color = DiabloPalette.Parchment;

        var bh = HudChrome.Row(p, "BagHead", 22f, 8f);
        var s1 = HudChrome.SectionLabel(bh.transform, "Heading", Loc.T("smith.step.item"));
        DiabloUIFactory.SetLayout(s1.gameObject, prefH: 22f, flexW: 1f);
        var yh = HudChrome.Body(bh.transform, "YieldHint", Loc.T("smith.yield.hint"), 14, DiabloPalette.ParchmentDim, TextAnchor.MiddleRight);
        DiabloUIFactory.SetLayout(yh.gameObject, prefH: 22f, prefW: 400f);
        bagList = HudChrome.TileGrid(p, "BagRows", 92f, 10f, 8, 194f);

        detailText = HudChrome.Hint(p, "Detail", "", 15);

        var colsGo = new GameObject("Columns", typeof(RectTransform));
        colsGo.transform.SetParent(p, false);
        DiabloUIFactory.SetLayout(colsGo, prefH: 252f, flexW: 1f);
        var cols = colsGo.AddComponent<HorizontalLayoutGroup>();
        cols.spacing = 16f;
        cols.childControlWidth = true;
        cols.childControlHeight = true;
        cols.childForceExpandWidth = true;
        cols.childForceExpandHeight = true;
        affixList = MakeColumn(colsGo.transform, "AffixColumn", Loc.T("smith.step.affix"));
        replacementList = MakeColumn(colsGo.transform, "ReplacementColumn", Loc.T("smith.step.replacement"));

        messageText = HudChrome.StatusRow(p, "Message", DiabloPalette.TrimGold, 44f, 15);

        var act = HudChrome.Row(p, "ActionRow", 54f, 10f);
        salvageButton = HudChrome.MenuButton(act.transform, "SalvageButton", Loc.T("smith.btn.salvage.none"), MenuButtonKind.Danger, SalvageSelected, 16, 50f);
        DiabloUIFactory.SetLayout(salvageButton.gameObject, prefH: 50f, prefW: 260f);
        HudChrome.Spacer(act.transform).GetComponent<LayoutElement>().flexibleWidth = 1f;
        reforgeButton = HudChrome.MenuButton(act.transform, "ReforgeButton", Loc.T("smith.btn.reforge"), MenuButtonKind.Primary, ReforgeSelected, 17, 54f);
        DiabloUIFactory.SetLayout(reforgeButton.gameObject, prefH: 54f, prefW: 340f);

        HudChrome.PinBottom(HudChrome.KeyFooter(p, "Footer", ("F", Loc.T("vendor.key.toggle")), ("Esc", Loc.T("town.key.closesave"))), 44f);
        HudChrome.FooterClose(p, Loc.T("town.close"), () => SetOpen(false));
        building = false;
    }

    Transform MakeColumn(Transform parent, string name, string title)
    {
        var col = new GameObject(name, typeof(RectTransform));
        col.transform.SetParent(parent, false);
        HudChrome.Column(col, 0, 0, 0, 0, 8f);
        HudChrome.SectionLabel(col.transform, "Heading", title);
        return HudChrome.ListScroll(col.transform, "Rows", 222f);
    }
}
