/// <summary>Proper names: places, foes, classes, skills (glossary in docs/story-bible.md).</summary>
public static partial class LocCatalog
{
    /// <summary>
    /// Internal scene/legacy names whose display name no longer matches their English
    /// text (ids, kill targets and saves keep the old names). <see cref="Loc.Display"/>
    /// checks these before the English texts.
    /// </summary>
    public static readonly System.Collections.Generic.Dictionary<string, string> NameAliases =
        new System.Collections.Generic.Dictionary<string, string>(System.StringComparer.OrdinalIgnoreCase)
        {
            // Boss aliases (sloplike-boss-fixes F5)
            { "The Glasswright", "name.enemy.glasswright" },
            { "Glasswright", "name.enemy.glasswright" },
            { "Thewes", "name.enemy.thewes" },
            // Legacy zone/shrine scene names (sloplike-cyberpunk-world-quests)
            { "Lantern Hold", "name.zone.town" },
            { "Ashen Fen", "name.zone.fen" },
            { "Fen Gate", "name.zone.fengate" },
            { "Sunken Ossuary", "name.zone.ossuary" },
            { "Cinder Kiln", "name.zone.kiln" },
            { "Glass Barrens", "name.zone.barrens" },
            { "Jensen's Crucible", "name.zone.jensen" },
            { "Waypoint", "name.shrine.waypoint" },
            { "Risk Shrine", "name.shrine.risk" },
            // Legacy enemy scene names
            { "Husk", "name.enemy.husk" },
            { "Fen Brute", "name.enemy.fenbrute" },
            { "Ash Elite", "name.enemy.ashelite" },
            { "Bone Warden", "name.enemy.bonewarden" },
            { "Bone Warden Elite", "name.enemy.bonewardenelite" },
            { "Hollow Abbot", "name.enemy.abbot" },
            { "The Hollow Abbot", "name.enemy.abbot" },
            { "Cinder Thrall", "name.enemy.thrall" },
            { "Ash Lancer", "name.enemy.lancer" },
            { "Kiln Elite", "name.enemy.kilnelite" },
            { "Kiln Warden", "name.enemy.kilnwarden" },
            { "Shardback", "name.enemy.shardback" },
            { "Dune Augur", "name.enemy.augur" },
            { "Glass Elite", "name.enemy.glasselite" },
            { "Glass Pillar", "name.enemy.glasspillar" },
            { "Shrine Elite", "name.enemy.shrineelite" },
            // Legacy relic scene names
            { "Fen Cache", "name.relic.fencache" },
            { "Crypt Relic", "name.relic.crypt" },
            { "Sunken Relic", "name.relic.sunken" },
            { "Kiln Relic", "name.relic.kiln" },
            // Legacy class / difficulty names
            { "Hero", "name.class.hero" },
            { "Fenwalker", "name.class.fenwalker" },
            { "Lanternbearer", "name.class.lanternbearer" },
            { "Rogue", "name.class.rogue" },
            { "Kindled", "name.difficulty.kindled" },
        };

    static readonly Entry[] Names =
    {
        // Places
        E("name.region", "Sloplike", "Sloplike"),
        E("name.zone.town", "Signalwacht", "Signal Hold"),
        E("name.zone.fen", "Schrottsektor", "Scrap Sector"),
        E("name.zone.fengate", "Sektortor", "Sector Gate"),
        E("name.zone.ossuary", "Kaltarchiv", "Cold Archive"),
        E("name.zone.kiln", "Musks Gigafabrik", "Musk's Gigafactory"),
        E("name.zone.barrens", "Altmans Speicherpark", "Altman's Memory Park"),
        E("name.shrine.waypoint", "Uplink-Knoten", "Uplink Node"),
        E("name.shrine.risk", "Overclock-Terminal", "Overclock Terminal"),

        // Foes
        E("name.enemy.hauler", "Taktschlepper", "Shift Hauler"),
        E("name.enemy.sorter", "Quotengreifer", "Quota Picker"),
        E("name.enemy.inspector", "Prüfläufer", "Audit Walker"),
        E("name.enemy.stacker", "Racksetzer", "Rack Stacker"),
        E("name.enemy.boxer", "Taktmeister", "Shift Boxer"),
        E("name.enemy.hound", "Lastenriese", "Load Hound"),
        E("name.enemy.drone", "Pulsdrohne", "Pulse Drone"),
        E("name.enemy.husk", "Doomscroller", "Doomscroller"),
        E("name.enemy.fenbrute", "Schrottbrecher", "Scrap Crusher"),
        E("name.enemy.ashelite", "Schlacke-Mech", "Slag Mech"),
        E("name.enemy.bonewarden", "Archiv-Bot", "Archive Bot"),
        E("name.enemy.abbot", "Der Geister-Pilot", "The Ghost Pilot"),
        E("name.enemy.thrall", "Akkuknecht", "Battery Thrall"),
        E("name.enemy.leaper", "Sprung-Servo", "Hop Servo"),
        E("name.enemy.mender", "Flickerin", "Patcher"),
        E("name.enemy.summoner", "Spawn-Rufer", "Spawn Caller"),
        E("name.enemy.minion", "Spawn-Drohne", "Spawn Drone"),
        E("affix.elite.swift", "Turbo", "Turbo"),
        E("affix.elite.armored", "Gepanzert", "Armored"),
        E("affix.elite.volatile", "Explosiv", "Volatile"),
        E("affix.elite.format", "{0} {1}", "{0} {1}"),
        E("name.enemy.lancer", "Hydraulik-Lanzer", "Hydraulic Lancer"),
        E("name.enemy.kilnelite", "Takt-Schinder", "Clock Enforcer"),
        E("name.enemy.kilnwarden", "Werksschutz-Bot", "Plant Guard Bot"),
        E("name.enemy.shardback", "Wafer-Brecher", "Waferback"),
        E("name.enemy.augur", "Prompt-Seher", "Prompt Augur"),
        E("name.enemy.glasselite", "VRAM-Vogt", "VRAM Warden"),
        E("name.enemy.glasspillar", "Rack-Pylon", "Rack Pylon"),
        E("name.enemy.glasswright", "RAM Altman", "RAM Altman"),
        E("name.enemy.thewes", "Maude", "Maude"),

        // Classes and roles
        E("name.class.hero", "Normalo", "Normie"),
        E("name.class.fenwalker", "Sektor-Tank", "Sector Tank"),
        E("name.class.lanternbearer", "Feed-Supporterin", "Feed Supporter"),
        E("name.class.rogue", "Leaker", "Leaker"),
        E("name.role.tank", "Schild", "Tank"),
        E("name.role.healer", "Heilung", "Healer"),
        E("name.role.dps", "Schaden", "DPS"),

        // Skills
        E("name.skill.fireball", "Thermal-Burst", "Thermal Burst"),
        E("name.skill.arrow", "Rail-Bolzen", "Rail Bolt"),
        E("name.skill.cleave", "Kabel-Schnitt", "Cable Cleave"),
        E("name.skill.seismicslam", "Rack-Beben", "Rack Slam"),
        E("name.skill.lanternbolt", "Signal-Puls", "Signal Bolt"),
        E("name.skill.wisps", "Micro-Drohnen", "Micro Drones"),
        E("name.skill.searinghalo", "Overheat-Ring", "Overheat Ring"),
        E("name.skill.veilstep", "Proxy-Blink", "Proxy Blink"),
        E("name.skill.mendinglight", "Hotfix-Strahl", "Hotfix Beam"),
        E("name.skill.renewingcircle", "Patch-Feld", "Patch Field"),
        E("name.skill.quickshot", "Burst-Schuss", "Burst Shot"),
        E("name.skill.bladeflurry", "Klingen-Takt", "Blade Clock"),
        E("name.skill.mirehook", "Schlepphaken", "Tow Hook"),
        E("name.skill.bogcharge", "Schicht-Ramme", "Shift Ram"),
        E("name.skill.mireground", "Öl-Lache", "Coolant Spill"),
        E("name.skill.ironvow", "Firewall-Schild", "Firewall Guard"),
        E("name.skill.smokepot", "Nebel-Ventil", "Vent Cloud"),
        E("name.skill.shadowroll", "Ghost-Roll", "Ghost Roll"),
        E("name.skill.venomvial", "Säure-Ampulle", "Acid Vial"),
        E("name.skill.powderkeg", "Akku-Bombe", "Battery Bomb"),
        E("name.skill.strike", "Schlag", "Strike"),
        E("name.skill.thrust", "Stoß", "Thrust"),
        E("name.skill.block", "Block", "Block"),

        // Boss ability showcases (cutscene.ability.*) carry no captions since
        // sloplike-act-boss-gating: players read the abilities from the animation.

        // Difficulty
        E("name.difficulty.normal", "Normal", "Normal"),
        E("name.difficulty.kindled", "Übertaktet", "Overclocked"),
    };
}
