using System.Collections;
using System.Reflection;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Shotcheck part: every menu panel once (-menu-shots, sloplike-ui-menues):
/// start screen, creation step, both dialogs, account, settings tabs, co-op,
/// pause and pause settings. Uses only API that existed before the redesign
/// (plus name lookups), so the same sequence shoots the before and after builds.
/// </summary>
public sealed partial class DiabloShotCheck
{
    IEnumerator MenuPanelShots()
    {
        var go = new GameObject("ShotCheckMenus");
        var ui = go.AddComponent<ClassSelectUI>();
        ui.SetOpen(true);
        yield return Wait(1.0f);
        yield return Shot("menu_start");

        ui.OpenCustomize(ClassCatalog.HeroId);
        yield return Wait(0.8f);
        yield return Shot("menu_create");
        ui.CancelCustomize();
        yield return Wait(0.2f);

        ClassSelectUI.HeroInWorld = true; // a hero at stake: the restart warning opens
        ui.RequestNew(ClassCatalog.HeroId);
        yield return Wait(0.3f);
        yield return Shot("menu_dialog_restart");
        ui.CancelNew();
        ClassSelectUI.HeroInWorld = false;

        var conflict = typeof(ClassSelectUI).GetMethod("OnCloudConflict", BindingFlags.Instance | BindingFlags.NonPublic);
        if (conflict != null)
        {
            var cloud = new SaveGame { classId = ClassCatalog.HeroId, level = 14, gold = 1284 };
            var local = new SaveGame { classId = ClassCatalog.HeroId, level = 9, gold = 612 };
            conflict.Invoke(ui, new object[] { cloud, local });
            yield return Wait(0.3f);
            yield return Shot("menu_dialog_herochoice");
            var choice = ui.transform.Find("ClassSelectCanvas/HeroChoicePanel");
            if (choice != null) choice.gameObject.SetActive(false);
        }

        ui.Account.SetOpen(true);
        yield return Wait(0.3f);
        yield return Shot("menu_account");
        ui.Account.SetOpen(false);

        ui.ShowSettings(true);
        yield return Wait(0.3f);
        var tabs = ui.transform.Find("ClassSelectCanvas/StartupSettingsPanel/Tabs");
        if (tabs == null) yield return Shot("menu_settings");
        else
            for (int i = 0; i < tabs.childCount; i++)
            {
                tabs.GetChild(i).GetComponent<Button>().onClick.Invoke();
                yield return Wait(0.2f);
                yield return Shot($"menu_settings_{i}");
            }
        ui.ShowSettings(false);

        var join = JoinPanel.Open();
        yield return Wait(0.5f);
        yield return Shot("menu_coop");
        join.SetOpen(false);

        ui.SetOpen(false);
        yield return Wait(1.0f);
        var pause = Object.FindFirstObjectByType<PauseMenuUI>(FindObjectsInactive.Include);
        if (pause != null)
        {
            pause.SetOpen(true);
            yield return Wait(0.4f);
            yield return Shot("menu_pause");
            pause.ShowSettings();
            yield return Wait(0.3f);
            yield return Shot("menu_pause_settings");
            pause.SetOpen(false);
        }
        Destroy(go);
    }
}
