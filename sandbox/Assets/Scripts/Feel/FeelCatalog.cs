using System.Collections.Generic;

/// <summary>Player-facing moments that must answer with feedback (sloplike-feel-polish).</summary>
public enum FeelEvent
{
    Pickup, Gold, RareDrop, Hit, EnemyDeath, PlayerHurt,
    LevelUp, QuestComplete, ZoneChange, WaypointTravel, PlayerDeath, Respawn
}

/// <summary>Feedback channels; an event answers on at least three (FeelCatalogTests).</summary>
[System.Flags]
public enum FeelChannel
{
    None = 0,
    Vfx = 1 << 0,
    Sound = 1 << 1,
    Motion = 1 << 2,
    Ui = 1 << 3,
    Camera = 1 << 4,
}

/// <summary>
/// sloplike-feel-polish D2: which channels each event plays, where it fires and what it looks
/// like. <see cref="Feel.Fire"/> runs exactly these channels; the source scan in
/// FeelCatalogTests keeps every <c>file</c> calling <c>Feel.Fire(FeelEvent.X</c>.
/// </summary>
public static class FeelCatalog
{
    public readonly struct Entry
    {
        public readonly FeelEvent evt;
        public readonly FeelChannel channels;
        /// <summary>Firing source, relative to Assets/Scripts.</summary>
        public readonly string file;
        public readonly string recipe;

        public Entry(FeelEvent evt, FeelChannel channels, string file, string recipe)
        {
            this.evt = evt;
            this.channels = channels;
            this.file = file;
            this.recipe = recipe;
        }
    }

    public static readonly FeelChannel[] Channels =
        { FeelChannel.Vfx, FeelChannel.Sound, FeelChannel.Motion, FeelChannel.Ui, FeelChannel.Camera };

    const FeelChannel V = FeelChannel.Vfx, S = FeelChannel.Sound, M = FeelChannel.Motion,
        U = FeelChannel.Ui, C = FeelChannel.Camera;

    public static readonly IReadOnlyList<Entry> All = new[]
    {
        new Entry(FeelEvent.Pickup, S | V | U, "Loot/LootDrop.cs",
            "loot chime, gold glint at the hero, item name pops up over the hero"),
        new Entry(FeelEvent.Gold, S | V | U, "Loot/GoldDrop.cs",
            "coin clink, glint, +N rises and the globe's gold counter pops 1 → 1.25 → 1 in 0.15 s"),
        new Entry(FeelEvent.RareDrop, S | V | U | C, "Loot/LootDrop.cs",
            "unique drops only: rare sting, glint burst under the beam, rarity-tinted screen flash, light kick"),
        new Entry(FeelEvent.Hit, V | U | M | C, "EnemyHealth.cs",
            "blood spray + hit ring, damage number, flash + hit pause + punch, trauma 0.22 (crit 0.4)"),
        new Entry(FeelEvent.EnemyDeath, S | V | C, "EnemyHealth.cs",
            "death cue, bone dust + blood, trauma 0.3"),
        new Entry(FeelEvent.PlayerHurt, S | V | U | C, "EnemyAttack.cs",
            "hurt grunt, blood spray, red -N number, trauma 0.35; bars glide with a chip trail"),
        new Entry(FeelEvent.LevelUp, S | V | U | C, "DiabloProgression.cs",
            "fanfare, pillar + glint burst, flash → banner overshoot → XP bar refills, trauma 0.25"),
        new Entry(FeelEvent.QuestComplete, S | V | U, "Story/StoryDirector.cs",
            "quest sting, glint at the hero, gold screen glow"),
        new Entry(FeelEvent.ZoneChange, S | V | U, "Zones/ZoneGate.cs",
            "gate thud, arrival dust, fade from black + zone banner"),
        new Entry(FeelEvent.WaypointTravel, S | V | U, "Zones/WaypointShrine.cs",
            "shrine chime, arrival glint, fade from black + place banner"),
        new Entry(FeelEvent.PlayerDeath, S | V | U | C, "EnemyAttack.cs",
            "death cue, blood + bone burst, red veil flash, trauma 0.7"),
        new Entry(FeelEvent.Respawn, S | V | U, "PlayerHealth.cs",
            "warm chime, glint at the camp, fade from black"),
    };

    public static Entry For(FeelEvent e)
    {
        foreach (var x in All) if (x.evt == e) return x;
        return default;
    }
}
