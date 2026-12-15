using System.Collections.Generic;
using NUnit.Framework;

/// <summary>
/// sloplike-ui-tooltips: every new tooltip key exists with German and English
/// text. The catalog walker in LocalizationTests enforces this globally; this
/// test pins the goal's new surfaces explicitly so a missing key fails with
/// the key name.
/// </summary>
public sealed class TooltipLocTests
{
    // Keep in sync with the wiring in the HUD, map, contract and settings surfaces.
    static readonly string[] Keys =
    {
        "hud.tip.globe.hp", "hud.tip.globe.regen",
        "hud.tip.flask.charges", "hud.tip.flask.cooldown", "hud.tip.flask.heal",
        "hud.tip.xp.body", "hud.tip.party.hp", "hud.tip.target.hp",
        "map.tip.prev", "map.tip.next", "map.tip.cycle.body",
        "map.tip.zoomin", "map.tip.zoomout", "map.tip.zoom.body",
        "map.tip.mode.title", "map.tip.mode.body", "map.tip.filter.body",
        "map.tip.gate.body", "map.tip.gate.locked.body", "map.tip.waypoint.body", "map.tip.npc.body",
        "map.tip.quest.offer.body", "map.tip.quest.turnin.body", "map.tip.quest.objective.body",
        "map.tip.quest.routed", "map.tip.minimap.hint",
        "map.tip.count.waypoints", "map.tip.count.gates", "map.tip.count.npcs",
        "map.tip.count.enemies", "map.tip.count.quests",
        "contract.tip.hunt.body", "contract.tip.recovery.body", "contract.tip.claim.body",
        "settings.master.hint", "settings.music.hint", "settings.sfx.hint", "settings.ui.hint",
        "settings.voice.hint", "settings.quality.hint", "settings.resolution.hint",
        "settings.fullscreen.hint", "settings.screen.window.hint", "settings.vsync.hint",
        "settings.loot.filter.hint", "settings.reset.hint",
        "settings.newrun.normal.hint", "settings.newrun.kindled.hint",
    };

    [TearDown]
    public void ResetLanguage() => Loc.Language = Loc.German;

    [Test]
    public void TooltipKeys_ExistInGermanAndEnglish()
    {
        var missing = new List<string>();
        foreach (var key in Keys)
        {
            if (!Loc.Has(key)) { missing.Add("missing " + key); continue; }
            Loc.Language = Loc.German;
            if (string.IsNullOrWhiteSpace(Loc.T(key))) missing.Add("no de " + key);
            Loc.Language = Loc.English;
            if (string.IsNullOrWhiteSpace(Loc.T(key))) missing.Add("no en " + key);
        }
        Assert.IsEmpty(missing, string.Join("\n", missing));
    }
}
