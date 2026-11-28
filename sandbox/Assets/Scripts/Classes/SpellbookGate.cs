using UnityEngine;

/// <summary>
/// single-hero P5 (goal sloplike-protagonist-evolution D3): the Act I boss
/// kill opens the spellbook. Called on the host/solo kill and when a co-op
/// client books the host's kill, so every hero's save opens it. The visible
/// "spellbook opens" moment belongs to the spellbook HUD (goal
/// sloplike-spellbook-hud), which reads <see cref="JustOpened"/>.
/// </summary>
public static class SpellbookGate
{
    /// <summary>True from the opening until the spellbook UI consumed it.</summary>
    public static bool JustOpened { get; private set; }

    /// <summary>Opens the spellbook once; true the first time.</summary>
    public static bool OnActOneComplete()
    {
        if (RunProfile.SpellbookOpen) return false;
        RunProfile.SpellbookOpen = true;
        JustOpened = true;
        Debug.Log("[Spellbook] opened by the Act I boss kill.");
        return true;
    }

    /// <summary>The spellbook UI showed the opening moment.</summary>
    public static void ConsumeJustOpened() => JustOpened = false;
}
