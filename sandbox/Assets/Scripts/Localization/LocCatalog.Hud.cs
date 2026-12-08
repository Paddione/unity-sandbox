/// <summary>Player text, domain 'hud' (sloplike-cyberpunk-world-quests).</summary>
public static partial class LocCatalog
{
    static readonly Entry[] Hud =
    {
        E("hud.skillbar.thrust", "     RMT: Stoß", "     RMB: Thrust"),
        E("hud.levelup.gains", "+{0:0} Leben  +{1} Attribute (Klasse), +1 Skillpunkt", "+{0:0} Life  +{1} Attributes (class), +1 Skill"),
        E("hud.levelup.title", "STUFE {0}", "LEVEL {0}"),
        E("hud.level.short", "St. {0}", "Lv {0}"),
        // sloplike-hud-redesign
        E("hud.globe.life", "LEBEN", "LIFE"),
        E("hud.shield.chip", "Schild {0} · {1} s", "Shield {0} · {1} s"),
        E("hud.flask.name", "Stim-Flask", "Stim Flask"),
        E("hud.gold.caption", "GOLD", "GOLD"),
        E("hud.menu.bag", "Tasche", "Bag"),
        E("hud.menu.character", "Figur", "Character"),
        E("hud.menu.map", "Karte", "Map"),
        E("hud.menu.pause", "Pause", "Pause"),
        E("hud.menu.key", "<color={0}><b>{1}</b></color> {2}", "<color={0}><b>{1}</b></color> {2}"),
        E("hud.xp.level", "Stufe {0}", "Level {0}"),
        E("hud.xp.amount", "{0} / {1} EP", "{0} / {1} XP"),
        E("hud.xp.max", "Höchststufe", "Max level"),
        E("hud.tier.elite", "ELITE", "ELITE"),
        E("hud.tier.boss", "BOSS", "BOSS"),
        E("hud.tier.actboss", "AKTBOSS", "ACT BOSS"),
        E("hud.tracker.title", "TICKET-LOG", "TICKET LOG"),
        E("hud.party.level", "{0} · St. {1}", "{0} · Lv {1}"),
        E("hud.boss.phase1", "PHASE I", "PHASE I"),
        E("hud.boss.phase2", "PHASE II", "PHASE II"),
        E("juice.evaded", "Ausgewichen", "Evaded"),
        E("hud.globe.points", "   <color={0}>+{1} Punkte [C]</color>", "   <color={0}>+{1} pts [C]</color>"),
        E("hud.globe.purse", "<color={0}>{1} Gold</color>   •   Stim-Flask [1]: {2}{3}", "<color={0}>{1}g</color>   •   Stim Flask [1]: {2}{3}"),
        E("hud.death.sub", "Der Not-Uplink holt dich zurück in die Signalwacht. Irgendwer zahlt die Rechnung.", "The emergency uplink pulls you back to Signal Hold."),
        E("hud.death.title", "DU BIST OFFLINE", "YOU ARE OFFLINE"),
        E("hud.zonetoast.title", "SIGNALWACHT  •  SCHROTTSEKTOR", "SIGNAL HOLD  •  SCRAP SECTOR"),
        E("hud.zonetoast.keys", "WASD Laufen  •  Klick Schlagen  •  Q/E/R Skills  •  I Tasche  •  C Figur  •  J Ticket-Log  •  M Karte  •  Klick auf Loot Aufheben  •  Esc Pause", "WASD Move  •  Click Strike  •  Q/E/R Skills  •  I Bag  •  C Character  •  J Ticket Log  •  M Map  •  Click loot to pick up  •  Esc Pause"),
        E("hud.xp.gain", "+{0} EP", "+{0} XP"),
        E("hud.gold.gain", "+{0} Gold", "+{0} gold"),
    };
}
