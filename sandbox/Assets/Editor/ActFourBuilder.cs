#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// sloplike-act-four: Jensen's Crucible construction (Act IV) at
/// <see cref="ActFourZone.ZoneOffset"/> (+900 m X) in DiabloZone.unity.
/// Layout-Builder pattern after BarrensBuilder (floor, dressing rows, glow
/// lights, enemy anchors, boss, gate pair): a black wafer floor, green
/// server-rack rows, humming fan walls, Silicon Husks + Fan Wardens at
/// variant-0 anchors, and Jensen at the south end (human intro 4a, Monster
/// controller attached, melee through EnemyAttack — no new boss system, no
/// new arena). Menu: Sloplike/ActFour/Build + Verify. Standalone by design:
/// SandboxBuilder stays untouched (parallel S7 packet owns it), so the
/// builder opens DiabloZone.unity itself when run from the menu.
/// </summary>
public static class ActFourBuilder
{
    public const string RackPrefix = "JensenRack_";
    public const string FanPrefix = "JensenFan_";
    public const string GlowPrefix = "JensenGlow_";
    public const string WaferPrefix = "JensenWafer_";
    /// <summary>Boss art (sloplike-hero-boss-redesign): Leather Leviathan on the KayKit Rig_Medium
    /// (husk clips bind); human form + spawn transform: <see cref="BossFormAssets.JensenPrefab"/>.</summary>
    public const string LeviathanModel = BossFormAssets.Leviathan;

    static readonly Color SiliconGreen = new Color(0.3f, 0.95f, 0.45f);
    static readonly Color WaferBlack = new Color(0.08f, 0.09f, 0.11f);

    [MenuItem("Sloplike/ActFour/Build Act Four")]
    public static void BuildActFourMenu()
    {
        var scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
        bool isDiabloZone = scene.name == "DiabloZone";
        if (!isDiabloZone)
        {
            scene = UnityEditor.SceneManagement.EditorSceneManager.OpenScene("Assets/Scenes/DiabloZone.unity");
        }
        BuildActFour();
        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(scene);
        UnityEditor.SceneManagement.EditorSceneManager.SaveScene(scene);
    }

    [MenuItem("Sloplike/ActFour/Verify Act Four")]
    public static void VerifyActFourMenu()
    {
        var scene = UnityEditor.SceneManagement.EditorSceneManager.OpenScene("Assets/Scenes/DiabloZone.unity");
        VerifyActFour(scene);
    }

    public static void BuildActFour()
    {
        var off = ActFourZone.ZoneOffset;
        var root = new GameObject(ActFourZone.RootName);
        root.transform.position = off;

        var floor = GameObject.CreatePrimitive(PrimitiveType.Plane);
        floor.name = "JensenWaferFloor";
        floor.transform.SetParent(root.transform, false);
        floor.transform.localScale = new Vector3(8f, 1f, 8f);
        Paint(floor, WaferBlack);

        // Wafer grid: thin glowing streets across the black floor.
        for (int i = 0; i < 4; i++)
        {
            var street = GameObject.CreatePrimitive(PrimitiveType.Cube);
            street.name = WaferPrefix + i;
            Object.DestroyImmediate(street.GetComponent<Collider>());
            street.transform.SetParent(root.transform, false);
            bool across = i % 2 == 0;
            street.transform.localPosition = new Vector3(across ? 0f : -12f + i * 6f, 0.02f, across ? -12f + i * 8f : 0f);
            street.transform.localScale = across ? new Vector3(30f, 0.02f, 0.25f) : new Vector3(0.25f, 0.02f, 30f);
            PaintEmissive(street, SiliconGreen * 0.5f);
        }

        // Server racks: two facing rows of four, lanes stay open north/south.
        for (int i = 0; i < ActFourZone.ServerRacks; i++)
        {
            var rack = GameObject.CreatePrimitive(PrimitiveType.Cube);
            rack.name = RackPrefix + i;
            rack.transform.SetParent(root.transform, false);
            rack.transform.position = ActFourZone.RackAnchor(i);
            rack.transform.localScale = new Vector3(2.4f, 3.2f, 1.2f);
            Paint(rack, new Color(0.12f, 0.13f, 0.15f));
            var strip = GameObject.CreatePrimitive(PrimitiveType.Cube);
            strip.name = "RackStrip";
            Object.DestroyImmediate(strip.GetComponent<Collider>());
            strip.transform.SetParent(rack.transform, false);
            strip.transform.localPosition = new Vector3(0f, 0.3f, 0.55f);
            strip.transform.localScale = new Vector3(0.8f, 0.1f, 0.05f);
            PaintEmissive(strip, SiliconGreen);
        }

        // Fan walls: humming slabs before Jensen's dais.
        for (int i = 0; i < ActFourZone.FanWalls; i++)
        {
            var fan = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            fan.name = FanPrefix + i;
            fan.transform.SetParent(root.transform, false);
            fan.transform.position = off + new Vector3(-6f + i * 4f, 1f, -9f);
            fan.transform.localScale = new Vector3(2f, 0.4f, 2f);
            Paint(fan, new Color(0.16f, 0.17f, 0.19f));
        }

        // Green glow lights between the racks (the zone mood beside the volume grade).
        for (int i = 0; i < ActFourZone.ServerRacks; i++)
        {
            var go = new GameObject(GlowPrefix + i);
            go.transform.SetParent(root.transform, false);
            go.transform.position = ActFourZone.RackAnchor(i) + Vector3.up * 3.6f;
            var l = go.AddComponent<Light>();
            l.type = LightType.Point;
            l.color = new Color(0.45f, 1f, 0.55f);
            l.range = 11f;
            l.intensity = 1.8f;
        }

        TryKayKitDressing(root);
        SpawnEnemies(root.transform);
        SpawnJensen(root.transform);

        // Gate pair: crucible mouth + return. The Jensen gate opens via the
        // H13 decision (ActProgress.TryUnlockCrucible through ActBossGate.Tick,
        // finale pattern like the Moortor); the return gate stays local.
        var gate = SpawnGate(ZoneGate.MoortorGateName + "_Jensen", ActFourZone.JensenGatePos, ActFourZone.JensenArrival,
            ActFourZone.ActFour, withHint: true);
        // The mouth stands in the Barrens (past the Moortor); it belongs to that zone root.
        var barrens = GameObject.Find(BarrensLayout.RootName);
        gate.transform.SetParent(barrens != null ? barrens.transform : root.transform, true);
        var ret = SpawnGate(ZoneGate.MoortorReturnGateName + "_Jensen", ActFourZone.JensenReturnPos, ActFourZone.MoortorReturnArrival,
            ActFourZone.ActFour, withHint: false);
        ret.transform.SetParent(root.transform, true);
    }

    static void SpawnEnemies(Transform parent)
    {
        for (int i = 0; i < ActFourZone.HuskCount; i++)
        {
            var h = SpawnHusk("Silicon Husk", ActFourZone.HuskPrefix + i, ActFourZone.HuskAnchor(i), 14, LootTier.Normal, 1f, 1, parent);
            var role = EnemyRoleBuilder.CrucibleSlot(i); // sloplike-enemy-variety
            if (role.HasValue) EnemyRoleBuilder.Convert(h, role.Value);
        }
        for (int i = 0; i < ActFourZone.WardenCount; i++)
            EnemyRoleBuilder.Affix(SpawnHusk("Fan Warden", ActFourZone.WardenPrefix + i, ActFourZone.WardenAnchor(i), 30, LootTier.Elite, 1.3f, 2, parent),
                i % 2 == 0 ? EliteAffix.Kind.Volatile : EliteAffix.Kind.Armored);
    }

    /// <summary>Jensen at the south end: boss tier for the target bar, melee through EnemyAttack, transform brain attached.</summary>
    static void SpawnJensen(Transform parent)
    {
        var boss = SpawnBossBody(LeviathanModel, "Skeletons/Characters/Skeleton_Warrior.fbx", JensenBossController.BossName,
            ActFourZone.JensenPos, JensenBossController.MaxHP, LootTier.Boss, 2.2f, parent);
        var attack = boss.AddComponent<EnemyAttack>();
        attack.damage = BalanceTable.JensenMelee;
        attack.encounterGroup = EncounterLayout.FrontGroup;
        boss.AddComponent<JensenBossController>();
        boss.AddComponent<BossSignatureRelay>();  // sloplike-boss-signature-fights: co-op fan-out of the signatures
        // sloplike-hero-boss-redesign D8/D18: Huang appears in person, says 4a and becomes
        // the Leather Leviathan in the spawn intro (same forms as JensenBoss.prefab).
        BossFormsBuilder.Dress(boss, BossFormAssets.HuangHuman, BossFormAssets.Leviathan, null,
            BossForms.Form.Monster, BossForms.Form.Monster, JensenBossController.IntroHuman, "npc.huang.name");
        SandboxBuilder.WireHuskAnimator(boss);
    }

    static GameObject SpawnBossBody(string model, string fallback, string name, Vector3 pos, int hp, LootTier tier, float scale, Transform parent)
    {
        // Forms are dressed onto the KayKit warrior rig (BossFormsBuilder); the model only matters as fallback art.
        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/ThirdParty/KayKit/" + fallback);
        if (prefab == null) prefab = AssetDatabase.LoadAssetAtPath<GameObject>(model);
        GameObject e = prefab != null ? (GameObject)PrefabUtility.InstantiatePrefab(prefab)
            : GameObject.CreatePrimitive(PrimitiveType.Capsule);
        if (e.GetComponent<Collider>() == null)
        {
            var col = e.AddComponent<CapsuleCollider>();
            col.height = 1.7f;
            col.radius = 0.35f;
            col.center = new Vector3(0f, 0.85f, 0f);
        }
        e.name = name;
        e.tag = "Husk";
        e.transform.SetParent(parent, true);
        e.transform.position = pos;
        e.transform.rotation = Quaternion.LookRotation(Vector3.forward);
        e.transform.localScale = Vector3.one * scale;
        e.AddComponent<Unity.Netcode.NetworkObject>();
        var health = e.AddComponent<EnemyHealth>();
        health.SetTier(hp, tier);
        health.corpseModel = prefab;
        return e;
    }

    static GameObject SpawnHusk(string kind, string name, Vector3 pos, int hp, LootTier tier, float scale, int damage, Transform parent)
    {
        var e = SpawnBody("Skeletons/Characters/Skeleton_Warrior.fbx", name, pos, hp, tier, scale, parent);
        var attack = e.AddComponent<EnemyAttack>();
        attack.damage = damage;
        attack.encounterGroup = EncounterLayout.FrontGroup;
        SandboxBuilder.WireHuskAnimator(e);
        return e;
    }

    static GameObject SpawnBody(string model, string name, Vector3 pos, int hp, LootTier tier, float scale, Transform parent)
    {
        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/ThirdParty/KayKit/" + model);
        GameObject e = prefab != null ? (GameObject)PrefabUtility.InstantiatePrefab(prefab)
            : GameObject.CreatePrimitive(PrimitiveType.Capsule);
        if (e.GetComponent<Collider>() == null)
        {
            var col = e.AddComponent<CapsuleCollider>();
            col.height = 1.7f;
            col.radius = 0.35f;
            col.center = new Vector3(0f, 0.85f, 0f);
        }
        e.name = name;
        e.tag = "Husk";
        e.transform.SetParent(parent, true);
        e.transform.position = pos;
        e.transform.rotation = Quaternion.LookRotation(Vector3.forward);
        e.transform.localScale = Vector3.one * scale;
        e.AddComponent<Unity.Netcode.NetworkObject>();
        var health = e.AddComponent<EnemyHealth>();
        health.SetTier(hp, tier);
        health.corpseModel = prefab;
        return e;
    }

    static GameObject SpawnGate(string name, Vector3 at, Vector3 dest, int zone, bool withHint)
    {
        var gate = GameObject.CreatePrimitive(PrimitiveType.Cube);
        gate.name = name;
        gate.transform.position = at;
        gate.transform.localScale = new Vector3(2.4f, 2.4f, 0.6f);
        Paint(gate, new Color(0.3f, 0.8f, 0.45f));
        gate.GetComponent<BoxCollider>().isTrigger = true;
        var zg = gate.AddComponent<ZoneGate>();
        zg.destination = dest;
        zg.targetZone = zone;
        if (withHint)
        {
            var hint = new GameObject(ZoneGate.LockedHintName);
            hint.transform.SetParent(gate.transform, false);
            hint.transform.localPosition = new Vector3(0f, 0.9f, 0f);
            hint.transform.localScale = new Vector3(1f / 2.4f, 1f / 2.4f, 1f / 0.6f) * 0.25f;
        }
        return gate;
    }

    static void TryKayKitDressing(GameObject root)
    {
        void Place(string model, string name, Vector3 local, float yaw)
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/ThirdParty/KayKit/Dungeon/Models/" + model);
            if (prefab == null) return;
            var go = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
            go.name = name;
            go.transform.SetParent(root.transform, false);
            go.transform.localPosition = local;
            go.transform.localRotation = Quaternion.Euler(0f, yaw, 0f);
        }
        Place("pillar.fbx", "JensenPillar_0", new Vector3(-4f, 0f, 7f), 0f);
        Place("rubble_large.fbx", "JensenRubble_0", new Vector3(8f, 0f, -8f), 110f);
        Place("torch_lit.fbx", "JensenTorch_0", new Vector3(-2.5f, 0f, 15f), 180f);
        Place("torch_lit.fbx", "JensenTorch_1", new Vector3(2.5f, 0f, 15f), 180f);
    }

    static Material Lit(Color color)
    {
        return new Material(Shader.Find("Universal Render Pipeline/Lit")) { color = color };
    }

    static void Paint(GameObject go, Color color)
    {
        var r = go.GetComponent<Renderer>();
        if (r != null) r.sharedMaterial = Lit(color);
    }

    static void PaintEmissive(GameObject go, Color color)
    {
        var r = go.GetComponent<Renderer>();
        if (r == null) return;
        var m = Lit(color);
        m.EnableKeyword("_EMISSION");
        m.SetColor("_EmissionColor", color * 2f);
        r.sharedMaterial = m;
    }

    /// <summary>Headless proof: crucible root, racks, fans, glows, sealed gate pair, husks, wardens, Jensen.</summary>
    public static void VerifyActFour(Scene scene)
    {
        bool root = false, gate = false, hint = false, ret = false;
        int racks = 0, fans = 0, glows = 0, husks = 0, wardens = 0;
        bool jensen = false;
        foreach (var r in scene.GetRootGameObjects())
            foreach (var t in r.GetComponentsInChildren<Transform>(true))
            {
                string n = t.name;
                if (n == ActFourZone.RootName && Vector3.Distance(t.position, ActFourZone.ZoneOffset) < 0.01f) root = true;
                if (n.StartsWith(RackPrefix) && n != "RackStrip") racks++;
                if (n.StartsWith(FanPrefix)) fans++;
                if (n.StartsWith(GlowPrefix) && t.GetComponent<Light>() != null) glows++;
                var zg = t.GetComponent<ZoneGate>();
                if (n == ZoneGate.MoortorGateName + "_Jensen" && zg != null)
                {
                    gate = true;
                    hint = t.Find(ZoneGate.LockedHintName) != null;
                }
                if (n == ZoneGate.MoortorReturnGateName + "_Jensen" && zg != null) ret = true;
                var eh = t.GetComponent<EnemyHealth>();
                if (n.StartsWith(ActFourZone.HuskPrefix) && (t.GetComponent<EnemyAttack>() != null || t.GetComponent<Leaper>() != null || t.GetComponent<Summoner>() != null)) husks++; // enemy-variety re-cast
                if (n.StartsWith(ActFourZone.WardenPrefix) && eh != null && eh.tier == LootTier.Elite) wardens++;
                if (n == JensenBossController.BossName && t.GetComponent<JensenBossController>() != null
                    && eh != null && eh.tier == LootTier.Boss) jensen = true;
            }
        Debug.Log($"[ActFourBuilder] Verify: root={root} racks={racks} fans={fans} glows={glows} " +
                  $"gate={gate} hint={hint} ret={ret} husks={husks} wardens={wardens} jensen={jensen}");
        if (!root || racks != ActFourZone.ServerRacks || fans != ActFourZone.FanWalls || glows != ActFourZone.ServerRacks
            || !gate || !hint || !ret || husks != ActFourZone.HuskCount || wardens != ActFourZone.WardenCount || !jensen)
            throw new System.Exception("ActFour verify failed: zone 5 inventory incomplete.");
        Debug.Log("[ActFourBuilder] Verify: OK (Jensen's crucible + gates present).");
    }
}
#endif
