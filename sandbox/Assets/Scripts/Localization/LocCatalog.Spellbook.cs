/// <summary>Player text, domain 'spellbook' (sloplike-cyberpunk-world-quests).</summary>
public static partial class LocCatalog
{
    static readonly Entry[] Spellbook =
    {
        E("spellbook.title", "PROMPT-DECK  [B]", "PROMPT DECK  [B]"),
        E("spellbook.title.count", "PROMPT-DECK  ({1}/{0} frei, Stufe {2})  [B]", "PROMPT DECK  ({1}/{0} open, level {2})  [B]"),
        E("spellbook.hint", "Ziehe einen Skill auf eine der zwei Leisten. Rechtsklick auf einen Slot leert ihn.", "Drag a skill onto either bar. Right-click a slot to clear it."),
        E("spellbook.foot", "Unten Q/E/R/Leertaste/F/G, darüber 1–6. Gesperrte Skills brauchen Stufe oder Akt I.", "Bottom Q/E/R/Space/F/G, above 1–6. Locked skills need level or Act I."),
        E("spellbook.locked.act1", "Schaltet nach Akt I frei", "Unlocks after Act I"),
        E("spellbook.locked.level", "Stufe {0}", "Level {0}"),
        E("spellbook.locked.unknown", "Noch gesperrt", "Still locked"),
        E("spellbook.opened", "Das Prompt-Deck öffnet sich.", "The prompt deck opens."),
    };
}
