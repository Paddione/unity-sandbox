using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

/// <summary>Ashen Fen end-to-end (headless): kill, loot to bag, equip, heal.</summary>
public class DiabloAshenFenLoopTests
{
    GameObject player;
    Equipment equipment;
    Inventory inventory;
    PlayerHealth health;
    DiabloInventoryUI ui;
    DiabloClickController controller;
    DiabloMelee melee;

    [SetUp]
    public void Setup()
    {
        DiabloJuice.ForceCrit = false; // exact-damage asserts: no random crits
        ToyTrigger.ResetRun();
        EnemyHealth.ResetRun();
        DiabloMelee.ResetRun();

        player = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        player.name = "Player";
        player.transform.position = new Vector3(0f, 1.05f, 0f);
        player.AddComponent<CharacterController>();
        controller = player.AddComponent<DiabloClickController>();
        melee = player.AddComponent<DiabloMelee>();
        melee.cooldown = 0f;
        equipment = player.AddComponent<Equipment>();
        inventory = player.AddComponent<Inventory>();
        health = player.AddComponent<PlayerHealth>();
        ui = player.AddComponent<DiabloInventoryUI>();
        equipment.Equip(ItemDatabase.CreateStarterSword());
    }

    [TearDown]
    public void TearDown()
    {
        // Every dropped orb, with or without a LootDrop (no-drop rolls leave
        // legacy ToyTrigger orbs that would leak into other suites).
        foreach (var orb in GameObject.FindObjectsOfType<ToyTrigger>())
            if (orb.gameObject.name.StartsWith("DiabloOrb_"))
                Object.DestroyImmediate(orb.gameObject);
        foreach (var loot in GameObject.FindObjectsOfType<LootDrop>())
            if (loot != null) Object.DestroyImmediate(loot.gameObject);
        foreach (var husk in GameObject.FindGameObjectsWithTag("Husk"))
            Object.DestroyImmediate(husk);
        foreach (var left in GameObject.FindObjectsOfType<CampfireHeal>())
            Object.DestroyImmediate(left.gameObject);
        var eventSys = GameObject.Find("EventSystem");
        if (eventSys != null) Object.DestroyImmediate(eventSys);
        var listener = GameObject.Find("TestAudioListener");
        if (listener != null) Object.DestroyImmediate(listener);
        if (player != null) Object.DestroyImmediate(player);
        ToyTrigger.ResetRun();
        EnemyHealth.ResetRun();
        DiabloMelee.ResetRun();
    }

    static GameObject SpawnHusk(Vector3 pos)
    {
        var husk = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        husk.name = "TestHusk";
        husk.tag = "Husk";
        husk.transform.position = pos;
        // Elite tier: 100 % drop (Normal rolls 70 % and would flake the test).
        husk.AddComponent<EnemyHealth>().SetTier(3, LootTier.Elite);
        return husk;
    }

    // (Teleport helper lives in DiabloTestFixture; no local copy.)

    [UnityTest]
    public IEnumerator Kill_LootLandsInBag_EquipFromPanel()
    {
        Assert.AreEqual(3f, equipment.GetDamage(), "Hero must start with the starter sword (+2).");

        var husk = SpawnHusk(new Vector3(0f, 1f, 1.5f));
        controller.SetAimPoint(new Vector3(0f, 0f, 10f));
        Assert.IsTrue(controller.Strike(), "Strike into the arc must hit.");
        yield return DiabloTestFixture.WaitLanding(controller);
        Assert.IsTrue(husk == null, "Husk must die from one starter strike (3 dmg vs 3 HP).");

        // Click the dropped loot (walk-over no longer collects, loot-click-filter).
        var drop = GameObject.FindFirstObjectByType<LootDrop>();
        Assert.IsNotNull(drop, "Kill must drop loot.");
        var looted = drop.item;
        int bagBefore = inventory.Count;
        controller.OrderPickup(drop);
        float pickupWait = 0f;
        while (inventory.Count == bagBefore && pickupWait < 2f)
        {
            yield return null;
            pickupWait += Time.deltaTime;
        }
        Assert.Greater(inventory.Count, bagBefore, "Pickup must land in the bag, not on the body.");
        Assert.IsTrue(equipment.weapon.baseType == "Worn Short Sword",
            "Body must keep the starter while loot goes to the bag.");

        ui.EquipIndex(inventory.Count - 1);
        // second-class S4: 30 % of weapon drops belong to the other class and are
        // correctly refused (loot is random here, so both outcomes are pinned).
        if (!Equipment.CanEquip(looted, RunProfile.ClassId))
        {
            Assert.AreSame(looted, inventory.Get(inventory.Count - 1), "Foreign-class weapon stays in the bag.");
            Assert.AreEqual("Worn Short Sword", equipment.weapon.baseType, "Starter stays wielded.");
            yield break;
        }
        Assert.AreSame(looted, equipment.GetEquipped(looted.slot),
            "Panel equip must wield the looted item in its own slot.");
        if (looted.slot == ItemSlot.Weapon)
            Assert.AreEqual("Worn Short Sword", inventory.Get(inventory.Count - 1).baseType,
                "Starter sword must swap back into the bag.");
    }

    [UnityTest]
    public IEnumerator PanelButton_SubmitsThroughEventSystem()
    {
        var eventSysGo = new GameObject("EventSystem");
        eventSysGo.AddComponent<UnityEngine.EventSystems.EventSystem>();
        eventSysGo.AddComponent<UnityEngine.InputSystem.UI.InputSystemUIInputModule>();
        // Regression pin: StandaloneInputModule threw legacy-Input exceptions
        // every frame (and spammed the server log). UI must use the Input
        // System module. (Headless audio runs on nosound, so per-frame
        // no-listener warnings are environmental — not asserted here.)
        Assert.IsNotNull(eventSysGo.GetComponent<UnityEngine.InputSystem.UI.InputSystemUIInputModule>());
        Assert.IsNull(eventSysGo.GetComponent<UnityEngine.EventSystems.StandaloneInputModule>());
        var axe = new ItemInstance
        {
            slot = ItemSlot.Weapon, rarity = ItemRarity.Rare, baseType = "HeavyAxe",
            affixes = new System.Collections.Generic.List<Affix> { new Affix("Damage", 5f) },
        };
        inventory.Add(axe);
        ui.SetOpen(true);
        ui.ShowTab(DiabloInventoryUI.MenuTab.Bag); // bag buttons live on the Bag tab
        UnityEngine.UI.Button button = null;
        foreach (var b in GameObject.FindObjectsOfType<UnityEngine.UI.Button>(true))
            if (b.gameObject.name.StartsWith("BagButton")) { button = b; break; }
        Assert.IsNotNull(button, "Open panel must build a bag button.");
        UnityEngine.EventSystems.ExecuteEvents.Execute(button.gameObject,
            new UnityEngine.EventSystems.PointerEventData(UnityEngine.EventSystems.EventSystem.current),
            UnityEngine.EventSystems.ExecuteEvents.submitHandler);
        Assert.AreSame(axe, equipment.weapon, "Submit must wield the bag weapon.");
        yield return null;
    }

    [UnityTest]
    public IEnumerator AttackMove_KillPlaysSwing()
    {
        var driver = player.AddComponent<DiabloAnimator>(); // no controller: counts only
        var husk = SpawnHusk(new Vector3(0f, 1f, 6f));
        controller.AttackTarget(husk);
        float waited = 0f;
        while (husk != null && waited < 8f)
        {
            yield return null;
            waited += Time.deltaTime;
        }
        Assert.IsTrue(husk == null, "Chase must reach and kill the husk.");
        Assert.Greater(driver.strikeCount, 0, "Chase-kill must play a swing (no silent despawn).");
    }

    [UnityTest]
    public IEnumerator Campfire_HealsHeroStandingInRadius()
    {
        var fire = new GameObject("CampfireHeal");
        fire.transform.position = new Vector3(10f, 1f, 10f);
        var col = fire.AddComponent<BoxCollider>();
        col.isTrigger = true;
        col.size = new Vector3(CampfireHeal.Radius * 2f, 3f, CampfireHeal.Radius * 2f);
        fire.AddComponent<CampfireHeal>();

        health.TakeDamage(health.MaxHP - 1f);
        Assert.AreEqual(1f, health.CurrentHP);
        DiabloTestFixture.TeleportHero(player, new Vector3(10f, 1.05f, 10f));
        float waited = 0f;
        while (waited < 1.5f)
        {
            yield return null;
            waited += Time.deltaTime;
        }
        Assert.Greater(health.CurrentHP, 1f, "Standing in the campfire must heal over time.");
    }
}
