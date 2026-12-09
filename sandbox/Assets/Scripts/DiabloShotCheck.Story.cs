using System.Collections;
using UnityEngine;

/// <summary>
/// Shotcheck part: story and character panels once (-story-shots,
/// sloplike-ui-story-figur): dialog, ticket log, H13 decision, character
/// sheet, item compare tooltip and info tooltip. Uses only API that existed
/// before the redesign, so the same sequence shoots the before and after builds.
/// </summary>
public sealed partial class DiabloShotCheck
{
    const string StoryFlag = "-story-shots";

    IEnumerator StoryPanelShots(DiabloClickController hero)
    {
        var go = hero.gameObject;
        DiabloClickController.ExternalDrive = true;

        var state = StoryDirector.State;
        state.Refresh(RunProfile.Act);
        var plan = StoryDialogs.Plan(state, StoryIds.Ottilie);
        var dlg = go.GetComponent<StoryDialogUI>() ?? go.AddComponent<StoryDialogUI>();
        if (plan.dialog != null)
        {
            dlg.Show(plan, StoryIds.Ottilie);
            dlg.Advance();
            dlg.Advance();
            yield return Wait(0.4f);
            yield return Shot("story_dialog");
            while (dlg.IsOpen) dlg.Advance();
            yield return Wait(0.2f);
        }
        state.Accept("h1");
        state.Refresh(RunProfile.Act);

        var log = go.GetComponent<StoryQuestUI>() ?? go.AddComponent<StoryQuestUI>();
        log.SetOpen(true);
        yield return Wait(0.4f);
        yield return Shot("story_log");
        log.SetOpen(false);
        yield return Wait(0.2f);

        var h13 = new GameObject(H13ChoiceUI.ObjectName).AddComponent<H13ChoiceUI>();
        yield return Wait(0.4f);
        yield return Shot("story_h13");
        Destroy(h13.gameObject);
        yield return Wait(0.2f);

        var prog = go.GetComponent<DiabloProgression>();
        if (prog != null && prog.Sheet != null)
        {
            for (int i = 0; i < 8; i++) prog.Sheet.AwardLevel(RunProfile.Class);
            prog.Sheet.SpendSkill(RunProfile.Loadout.Get(0) ?? DiabloSkills.Skill.Cleave);
            prog.Sheet.SpendSkill(RunProfile.Loadout.Get(0) ?? DiabloSkills.Skill.Cleave);
            prog.Sheet.SpendSkill(RunProfile.Loadout.Get(2) ?? DiabloSkills.Skill.Fireball);
        }
        var sheet = go.GetComponent<DiabloCharacterUI>() ?? go.AddComponent<DiabloCharacterUI>();
        sheet.SetOpen(true);
        sheet.Refresh();
        yield return Wait(0.4f);
        yield return Shot("char_sheet");

        var info = InfoTooltip.For(go);
        var entry = CharacterStatBreakdown.BuildFor(go).Find("strength");
        if (entry != null)
        {
            info.PinnedScreen = new Vector2(Screen.width * 0.42f, Screen.height * 0.70f);
            info.Show(entry.name, entry.formula, entry.RenderTooltipBody(), null, entry.capNote);
            yield return Wait(0.35f);
            yield return Shot("tip_info");
            info.Hide();
            info.PinnedScreen = null;
        }
        sheet.SetOpen(false);
        yield return Wait(0.2f);

        var eq = go.GetComponent<Equipment>();
        if (eq != null)
        {
            eq.Equip(GalleryItem(ItemDatabase.StarterSwordBase, ItemRarity.Magic,
                (AffixLibrary.Damage, 4f), (AffixLibrary.Crit, 6f)));
            var rival = GalleryItem(ItemDatabase.StarterSwordBase, ItemRarity.Rare,
                (AffixLibrary.Damage, 7f), (AffixLibrary.Crit, 2f), (AffixLibrary.MaxHP, 10f), (AffixLibrary.LifeSteal, 3f));
            yield return CompareShot(go, "InventoryCanvas", rival, "tip_item_compare");
        }
        Log($"STORY panels shot dialog={(plan.dialog != null)} h1={state.Status("h1")}");
    }
}
