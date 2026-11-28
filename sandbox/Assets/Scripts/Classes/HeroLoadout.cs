using Skill = DiabloSkills.Skill;

/// <summary>
/// The hero's two action bars (single-hero P1, goal sloplike-spellbook-hud
/// D1): 12 slots, bottom bar Q/E/R/Space/F/G, top bar 1–6. Each skill sits
/// in at most one slot; setting it elsewhere moves it. Serialised as int[12]
/// with -1 for empty slots (save v18).
/// </summary>
public sealed class HeroLoadout
{
    public const int SlotCount = 12;
    public const int Empty = -1;

    public static readonly string[] Keys = { "Q", "E", "R", "Space", "F", "G", "1", "2", "3", "4", "5", "6" };

    readonly int[] slots = new int[SlotCount];

    public HeroLoadout()
    {
        for (int i = 0; i < SlotCount; i++) slots[i] = Empty;
    }

    /// <summary>New-campaign bar: the start skills on Q/E/R/Space.</summary>
    public static HeroLoadout Default()
    {
        var l = new HeroLoadout();
        l.Set(0, Skill.Cleave);
        l.Set(1, Skill.QuickShot);
        l.Set(2, Skill.Fireball);
        l.Set(3, Skill.Arrow);
        return l;
    }

    static bool InRange(int slot) => slot >= 0 && slot < SlotCount;

    static bool IsSkill(int value) => System.Enum.IsDefined(typeof(Skill), value);

    public Skill? Get(int slot) => InRange(slot) && slots[slot] != Empty ? (Skill)slots[slot] : (Skill?)null;

    public int IndexOf(Skill skill) => System.Array.IndexOf(slots, (int)skill);

    public void Set(int slot, Skill skill)
    {
        if (!InRange(slot)) return;
        int old = IndexOf(skill);
        if (old >= 0) slots[old] = Empty;
        slots[slot] = (int)skill;
    }

    public void Clear(int slot)
    {
        if (InRange(slot)) slots[slot] = Empty;
    }

    public void Swap(int a, int b)
    {
        if (!InRange(a) || !InRange(b)) return;
        (slots[a], slots[b]) = (slots[b], slots[a]);
    }

    /// <summary>Occupied slots in bar order (bottom bar first).</summary>
    public System.Collections.Generic.IEnumerable<(int slot, Skill skill)> Bound()
    {
        for (int i = 0; i < SlotCount; i++)
            if (slots[i] != Empty) yield return (i, (Skill)slots[i]);
    }

    /// <summary>Display label of a slot's key ("Space" localised).</summary>
    public static string KeyLabel(int slot) =>
        slot < 0 || slot >= SlotCount ? "-" : Keys[slot] == "Space" ? Loc.T("key.space") : Keys[slot];

    /// <summary>Short label for the 72-px HUD slots.</summary>
    public static string ShortKeyLabel(int slot) =>
        slot < 0 || slot >= SlotCount ? "-" : Keys[slot] == "Space" ? Loc.T("key.space.short") : Keys[slot];

    public int[] ToArray() => (int[])slots.Clone();

    /// <summary>Loads a saved bar; unknown values and duplicates become empty slots.</summary>
    public static HeroLoadout FromArray(int[] data)
    {
        var l = new HeroLoadout();
        if (data == null) return l;
        for (int i = 0; i < SlotCount && i < data.Length; i++)
        {
            int v = data[i];
            if (!IsSkill(v) || l.IndexOf((Skill)v) >= 0) continue;
            l.slots[i] = v;
        }
        return l;
    }
}
