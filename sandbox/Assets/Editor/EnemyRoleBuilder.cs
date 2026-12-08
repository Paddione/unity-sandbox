using UnityEngine;

/// <summary>
/// sloplike-enemy-variety (editor only): converts chosen pack slots into the new
/// behaviour roles and gives elites their affix. Zones are re-cast, not enlarged:
/// the body, name and loot tier stay, only the brain and the tint change.
/// </summary>
public static class EnemyRoleBuilder
{
    public static readonly Color LeaperTint = new Color(0.95f, 0.75f, 0.2f);
    public static readonly Color MenderTint = new Color(0.35f, 0.9f, 0.45f);
    public static readonly Color SummonerTint = new Color(0.65f, 0.35f, 0.95f);

    /// <summary>Pack slots per zone that change role (see the plan's role matrix).</summary>
    public static EnemyRoles.Role? FenSlot(int i) => Slot(i, new[] { 3, 8 }, new[] { 11 }, new[] { 14 });
    public static EnemyRoles.Role? OssuarySlot(int i) => Slot(i, new int[0], new[] { 12 }, new[] { 2, 9 });
    public static EnemyRoles.Role? BarrensSlot(int i) => Slot(i, new[] { 4, 13 }, new[] { 9 }, new int[0]);
    public static EnemyRoles.Role? CrucibleSlot(int i) => Slot(i, new[] { 1 }, new int[0], new[] { 5 });

    static EnemyRoles.Role? Slot(int i, int[] leap, int[] mend, int[] summon)
    {
        if (System.Array.IndexOf(leap, i) >= 0) return EnemyRoles.Role.Leap;
        if (System.Array.IndexOf(mend, i) >= 0) return EnemyRoles.Role.Support;
        if (System.Array.IndexOf(summon, i) >= 0) return EnemyRoles.Role.Summoner;
        return null;
    }

    /// <summary>Swap the enemy's brain for <paramref name="role"/> (Leap, Support or Summoner).</summary>
    public static void Convert(GameObject e, EnemyRoles.Role role)
    {
        if (e == null) return;
        foreach (var c in e.GetComponents<EnemyAttack>()) Object.DestroyImmediate(c);
        foreach (var c in e.GetComponents<ShardGuard>()) Object.DestroyImmediate(c);
        foreach (var c in e.GetComponents<DuneAugur>()) Object.DestroyImmediate(c);
        foreach (var c in e.GetComponents<RangedCaster>()) Object.DestroyImmediate(c);
        Color tint;
        switch (role)
        {
            case EnemyRoles.Role.Leap: e.AddComponent<Leaper>(); tint = LeaperTint; break;
            case EnemyRoles.Role.Support: e.AddComponent<Mender>(); tint = MenderTint; break;
            case EnemyRoles.Role.Summoner: e.AddComponent<Summoner>(); tint = SummonerTint; break;
            default: throw new System.ArgumentException($"no convertible role {role}");
        }
        Tint(e, tint);
    }

    public const string SummonPrefabPath = "Assets/AddressableAssets/" + DiabloNetworkBootstrap.SummonPrefabName + ".prefab";

    /// <summary>
    /// Runtime summon body (Abbot adds, Rufer minions) as a registered network prefab:
    /// KayKit minion, husk brain and animator, NetworkObject. Clients instantiate it from
    /// the host's spawn message instead of failing on an unregistered runtime object.
    /// </summary>
    public static void BuildSummonPrefab()
    {
        var model = UnityEditor.AssetDatabase.LoadAssetAtPath<GameObject>(
            "Assets/ThirdParty/KayKit/Skeletons/Characters/Skeleton_Minion.fbx");
        var go = model != null ? (GameObject)UnityEditor.PrefabUtility.InstantiatePrefab(model)
            : GameObject.CreatePrimitive(PrimitiveType.Capsule);
        if (model != null) UnityEditor.PrefabUtility.UnpackPrefabInstance(go,
            UnityEditor.PrefabUnpackMode.Completely, UnityEditor.InteractionMode.AutomatedAction);
        go.name = DiabloNetworkBootstrap.SummonPrefabName;
        go.tag = "Husk";
        if (go.GetComponent<Collider>() == null)
        {
            var col = go.AddComponent<CapsuleCollider>();
            col.height = 1.7f;
            col.radius = 0.35f;
            col.center = new Vector3(0f, 0.85f, 0f);
        }
        go.AddComponent<Unity.Netcode.NetworkObject>();
        var health = go.AddComponent<EnemyHealth>();
        health.SetTier(5, LootTier.Normal);
        health.corpseModel = model;
        go.AddComponent<EnemyAttack>().damage = 1;
        go.AddComponent<SummonedMinion>();
        SandboxBuilder.WireHuskAnimator(go);
        System.IO.Directory.CreateDirectory("Assets/AddressableAssets");
        UnityEditor.PrefabUtility.SaveAsPrefabAsset(go, SummonPrefabPath);
        Object.DestroyImmediate(go);
        Debug.Log("[EnemyRoleBuilder] summon prefab saved: " + SummonPrefabPath);
    }

    public static void Affix(GameObject e, EliteAffix.Kind kind)
    {
        if (e == null) return;
        var a = e.GetComponent<EliteAffix>() ?? e.AddComponent<EliteAffix>();
        a.kind = kind;
    }

    static void Tint(GameObject e, Color c)
    {
        foreach (var r in e.GetComponentsInChildren<Renderer>())
        {
            if (r.sharedMaterial == null) continue;
            var m = new Material(r.sharedMaterial) { color = c };
            r.sharedMaterial = m;
        }
    }
}
