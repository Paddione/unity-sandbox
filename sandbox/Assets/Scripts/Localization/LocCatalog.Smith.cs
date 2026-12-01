/// <summary>Player text, domain 'smith' (sloplike-cyberpunk-world-quests).</summary>
public static partial class LocCatalog
{
    static readonly Entry[] Smith =
    {
        E("smith.msg.reforged", "Umgebaut: {0} (Stufe {1}).", "Modded: {0} (T{1})."),
        E("smith.bag.row", "{0} [{1}] (Stufe {2})", "{0} [{1}] (T{2})"),
        E("smith.bag.yield", " — ergibt +{0} Material", " — Salvage +{0}"),
        E("smith.bag.noyield", " — nicht zerlegbar", " — no salvage"),
        E("smith.replacement.row", "{0}: {1:0.##}–{2:0.##} (Stufe {3})", "{0}: {1:0.##}–{2:0.##} (T{3})"),
        E("smith.msg.noitem", "Auf diesem Slot liegt kein Gegenstand.", "No item in this slot."),
        E("smith.msg.salvaged", "Zerlegt ({0}): Material erhalten.", "Salvaged ({0}): material gained."),
        E("smith.msg.salvagerejected", "Zerlegen abgelehnt (einzigartig, gebunden oder veraltetes Angebot).", "Salvage rejected (unique, bound or stale offer)."),
        E("smith.msg.pickall", "Wähle Gegenstand, Stat und Ersatz.", "Pick item, stat and replacement."),
        E("smith.msg.reforgerejected", "Umbau abgelehnt (Mittel, Bindung, Stat oder veraltetes Angebot).", "Mod rejected (funds, binding, stat or stale offer)."),
        E("smith.purse", "Gold: {0}   Material: {1}   (Umbau: {2} Material + {3} Gold)", "Gold: {0}   Material: {1}   (Mod: {2} + {3}g)"),
        E("smith.msg.pickitem", "Wähle einen Gegenstand.", "Pick an item."),
        E("smith.detail.bound", "{0}: Stat {1} ist gelockt.", "{0}: slot {1} is locked."),
        E("smith.detail.pickaffix", "{0}: Wähle den Stat zum Umbauen.", "{0}: pick the stat to reroll."),
        E("smith.btn.reforge", "Umbauen (3 Material + 50 Gold)", "Mod (3 material + 50 gold)"),
        E("smith.title", "Jorin \"Solder\" Hagedorns Werkstatt", "Signal Hold Workbench"),
        E("smith.col.bag", "Tasche (Klick wählt, zeigt Ausbeute)", "Bag (click selects, shows salvage)"),
        E("smith.col.affix", "Stat (Klick wählt)", "Stat (click selects)"),
        E("smith.col.replacement", "Ersatz und Spanne", "Replacement + range"),
        E("smith.footer", "F öffnet und schließt, Esc schließt (speichert).", "F toggles, Esc closes (saves)."),
        E("smith.purse.none", "Gold: —", "Gold: —"),
    };
}
