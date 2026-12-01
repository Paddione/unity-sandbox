/// <summary>Player text, domain 'map' (sloplike-cyberpunk-world-quests): zone map, legend, minimap.</summary>
public static partial class LocCatalog
{
    static readonly Entry[] Map =
    {
        E("map.title", "KARTE — {0}", "MAP — {0}"),
        E("map.quests", "Verfolgte Tickets", "Tracked tickets"),
        E("map.noquest", "Kein Ticket verfolgt. Das Ticket-Log (J) schaltet Tickets ein und aus.", "No ticket tracked. The Ticket Log (J) toggles tickets on and off."),
        E("map.legend", "Legende", "Legend"),
        E("map.legend.you", "Du", "You"),
        E("map.legend.main", "Ziel einer Hauptaufgabe", "Main task goal"),
        E("map.legend.side", "Ziel einer Nebenaufgabe", "Side task goal"),
        E("map.legend.turnin", "Abgabe", "Hand in"),
        E("map.legend.offer", "Neues Ticket", "New ticket"),
        E("map.legend.ally", "Team", "Ally"),
        E("map.legend.npc", "Kontakt", "Contact"),
        E("map.legend.enemy", "Gegner", "Enemy"),
        E("map.legend.gate", "Schleuse", "Gate"),
        E("map.legend.waypoint", "Uplink-Knoten", "Uplink Node"),
        E("map.hint", "◀ ▶ wechselt den Sektor  •  Tab wechselt Overlay/Vollbild  •  Mausrad zoomt  •  M oder Esc schließt", "◀ ▶ switch sector  •  Tab switches overlay/fullscreen  •  Mouse wheel zooms  •  M or Esc closes"),
        E("map.mode.overlay", "Overlay", "Overlay"),
        E("map.mode.fullscreen", "Vollbild", "Fullscreen"),
        E("map.filter.quests", "Tickets", "Tickets"),
        E("map.filter.party", "Team", "Party"),
        E("map.filter.waypoints", "Uplinks & Terminals", "Uplinks & terminals"),
        E("map.filter.persons", "Kontakte", "Contacts"),
        E("map.filter.elites", "Elitegegner", "Elite enemies"),
    };
}
