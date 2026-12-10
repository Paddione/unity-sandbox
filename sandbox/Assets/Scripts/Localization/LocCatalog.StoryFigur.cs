/// <summary>Player text, domain 'storyfigur' (sloplike-ui-story-figur: story and character panel redesign).</summary>
public static partial class LocCatalog
{
    static readonly Entry[] StoryFigur =
    {
        E("story.dialog.keys", "Leertaste: weiter  ·  Esc: abbrechen, das Gespräch bleibt offen", "Space: continue  ·  Esc: cancel, the talk stays open"),
        E("story.dialog.keys.shared", "Esc: ausblenden, das Gespräch läuft weiter", "Esc: hide, the talk goes on"),
        E("story.dialog.progress", "{0} / {1}", "{0} / {1}"),
        E("story.log.lead", "Verfolgte Aufgaben erscheinen im HUD und auf der Karte.", "Tracked tasks appear in the HUD and on the map."),
        E("story.log.ready", "bereit zur Abgabe", "ready to turn in"),
        E("story.log.obj.done", "<color={0}>✓  {1}</color>", "<color={0}>✓  {1}</color>"),
        E("story.log.obj.open", "○  {0}", "○  {0}"),
        E("story.log.obj.count", "○  {0}   <color={1}><b>{2} / {3}</b></color>", "○  {0}   <color={1}><b>{2} / {3}</b></color>"),
        E("char.skill.empowered.tag", "  <color={0}>{1}</color>", "  <color={0}>{1}</color>"),
        E("story.log.done", "Erledigt", "Done"),
        E("h13.choice.shatter.desc", "Die Hirntoast-Terminals gehen aus. Mit dieser Wahl öffnet sich Jensens Siliziumschmelze.", "The Brainrot terminals go dark. This choice opens Jensen's Silicon Foundry."),
        E("h13.choice.hold.desc", "Die Feeds laufen weiter. Mit dieser Wahl öffnet sich Jensens Siliziumschmelze.", "The feeds keep running. This choice opens Jensen's Silicon Foundry."),
        E("h13.choice.final", "Die Entscheidung ist endgültig und gilt für die ganze Gruppe.", "The decision is final and applies to the whole group."),
        E("char.section.attr", "ATTRIBUTE", "ATTRIBUTES"),
        E("char.section.skills", "FERTIGKEITEN", "SKILLS"),
        E("char.tile.strength", "Stärke", "Strength"),
        E("char.tile.vitality", "Vitalität", "Vitality"),
        E("char.tile.focus", "Fokus", "Focus"),
        E("char.tile.strength.fx", "+{0} Nahkampfschaden", "+{0} melee damage"),
        E("char.tile.vitality.fx", "+{0:0} Leben", "+{0:0} max HP"),
        E("char.tile.focus.fx", "+{0:0} % Fertigk. · −{1:0} % CD", "+{0:0}% skill · −{1:0}% cd"),
    };
}
