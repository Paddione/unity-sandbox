using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UI;

/// <summary>sloplike-ui-stadt: contract board and overclock terminal build real uGUI panels.</summary>
public class TownPanelPlayTests
{
    GameObject hero;

    [SetUp]
    public void Setup()
    {
        RunProfile.Reset();
        ContractProgress.Reset();
        hero = new GameObject("TownPanelPlayHero");
        hero.AddComponent<Inventory>();
        hero.AddComponent<Wallet>();
    }

    [TearDown]
    public void Teardown()
    {
        if (hero != null) Object.Destroy(hero);
        foreach (var o in Object.FindObjectsByType<ContractObjective>(FindObjectsSortMode.None)) Object.Destroy(o.gameObject);
        DiabloClickController.ExternalDrive = false;
        ContractProgress.Reset();
        RunProfile.Reset();
        if (SaveService.HasSave()) SaveService.DeleteSave();
    }

    [UnityTest]
    public IEnumerator ContractBoard_ShowsOffers_AbandonButtonFreesBoard()
    {
        var ui = hero.AddComponent<DiabloContractUI>();
        ui.SetOpen(true);
        yield return null;
        var canvas = hero.transform.Find("ContractCanvas").GetComponent<Canvas>();
        Assert.IsTrue(canvas.enabled);
        Assert.IsTrue(DiabloClickController.ExternalDrive, "open board locks click movement");
        var offers = hero.transform.Find("ContractCanvas/Panel/OfferList");
        Assert.AreEqual(ui.ShownOffers.Length, offers.childCount, "one card per offer");

        offers.GetChild(0).Find("ActionButton").GetComponent<Button>().onClick.Invoke();
        yield return null;
        Assert.IsTrue(ContractProgress.HasContract);
        var abandon = hero.transform.Find("ContractCanvas/Panel/ActiveHolder/ActiveContract/ActionButton").GetComponent<Button>();
        Assert.AreEqual(Loc.T("contract.btn.abandon"), abandon.transform.Find("Label").GetComponent<Text>().text);
        Assert.IsFalse(offers.GetChild(0).Find("ActionButton").GetComponent<Button>().interactable, "offers wait while a contract runs");

        abandon.onClick.Invoke();
        yield return null;
        Assert.IsFalse(ContractProgress.HasContract);
        Assert.IsTrue(offers.GetChild(0).Find("ActionButton").GetComponent<Button>().interactable);

        ui.SetOpen(false);
        Assert.IsFalse(canvas.enabled);
        Assert.IsFalse(DiabloClickController.ExternalDrive);
    }

    [UnityTest]
    public IEnumerator RiskShrineWindow_IsUguiPanel_WithBackButton()
    {
        var ui = hero.AddComponent<DiabloRiskShrineUI>();
        ui.SetOpen(true);
        yield return null;
        var panel = hero.transform.Find("RiskShrineCanvas/Panel");
        Assert.IsNotNull(panel, "uGUI panel replaces the OnGUI window");
        Assert.IsTrue(DiabloClickController.ExternalDrive);
        var back = panel.Find("BackRow/BackButton").GetComponent<Button>();
        back.onClick.Invoke();
        yield return null;
        Assert.IsFalse(ui.IsOpen);
        Assert.IsFalse(DiabloClickController.ExternalDrive);
    }
}
