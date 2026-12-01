/// <summary>
/// Act IV text (sloplike-act-four P9, integrated): Jensen's beats 4a-4d,
/// German and English side by side, verbatim per GOAL decision D4
/// (Eigner 2026-11-28). Satire guard D2 + Jensen note D5: 4d stays a
/// Zeitungs-Anspielung ("steht doch in der Zeitung") with no invented
/// details; the workers appear as normal, sympathetic people (no accent
/// jokes, no ethnic stereotypes). Wired into
/// <see cref="LocCatalog.Domains"/>; the catalog tests walk it like every
/// other domain.
/// </summary>
public static partial class LocCatalog
{
    static readonly Entry[] ActFour =
    {
        E("name.zone.jensen", "Jensens Siliziumschmelze", "Jensen's Silicon Foundry"),
        E("npc.jensen.name", "Jensen", "Jensen"),
        E("npc.jensen.role", "Der Mann in der Lederjacke", "The man in the leather jacket"),
        E("intro.jensen.4a", "Je mehr ihr kauft, desto mehr spart ihr. Leider nicht euer Leben.", "The more you buy, the more you save. Not your lives, though."),
        E("intro.jensen.4b", "Die Jacke bleibt an. Die Handschuhe ziehe ich aus.", "The jacket stays on. The gloves come off."),
        E("boss.jensen.4c", "Jedes Pixel dieser Welt läuft auf meinem Silizium.", "Every pixel in this world runs on my silicon."),
        E("pointe.jensen.4d", "Du willst ‘Superintelligenz’? Was habe ich damit zu tun? Ich bin nur wegen der Frauen hier, steht doch in der Zeitung. Wenn du mich fragst, steht SI für ‘Still Indians’. Die Brüder sind einfach preiswert.", "You want 'superintelligence'? What's that got to do with me? I'm only here for the women, it's in the papers. If you ask me, SI stands for 'Still Indians'. The guys are just cheap."),
        E("quest.h20.title", "Die Siliziumschmelze", "The silicon foundry"),
        E("quest.h20.summary", "Hinter dem Sektortor glüht Jensens Siliziumschmelze. Seine Bots schleppen Wafer, seine Wächter drehen die Lüfter auf.", "Beyond the Sector Gate glows Jensen's silicon foundry. His bots haul wafers, his guards spin up the fans."),
        E("quest.h20.obj.enter", "Jensens Siliziumschmelze betreten", "Enter Jensen's Silicon Foundry"),
        E("quest.h21.title", "Die Lederjacke", "The leather jacket"),
        E("quest.h21.summary", "Jensen wartet am Ende der Siliziumschmelze. Die Jacke bleibt an.", "Jensen waits at the end of the silicon foundry. The jacket stays on."),
        E("quest.h21.obj.jensen", "Jensen bezwingen", "Defeat Jensen"),
        // Spawn intro banner (CutsceneDirector "intro.jensen"; showcase abilities carry no captions).
        E("name.enemy.jensen", "Lederjacken-Leviathan", "Leather Leviathan"),
    };

    /// <summary>Test seam: the Act IV lines (Domains() gains them on integration).</summary>
    public static Entry[] ActFourLines() => ActFour;
}
