using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

/// <summary>
/// sloplike-hero-boss-redesign: dresses a KayKit Skeleton_Warrior boss body in
/// the approved Blender forms (art-src/hero-boss-redesign/boss_export.py).
/// The KayKit meshes go, the form FBX skinned parts are rebound to the boss's
/// own bones by name (like ClassAppearance.MapSkin), so the husk animator keeps
/// driving them. The fight form is placed first in the hierarchy and becomes
/// the corpse model: DiabloCorpse copies materials by renderer index.
/// </summary>
public static class BossFormsBuilder
{
    /// <summary>Spawn-intro lines of the human forms (owner pick 2026-11-29).</summary>
    public const string AltmanSpawnLine = "boss.altman.spawn";
    public const string AmodeiSpawnLine = "boss.amodei.spawn";
    const string Warrior = "Assets/ThirdParty/KayKit/Skeletons/Characters/Skeleton_Warrior.fbx";

    static GameObject Load(string path)
    {
        var model = AssetDatabase.LoadAssetAtPath<GameObject>(path);
        if (model == null) throw new System.Exception($"Boss forms: model missing: {path}");
        return model;
    }

    /// <summary>
    /// Replace the KayKit look of <paramref name="boss"/> with its forms.
    /// <paramref name="deathForm"/> is listed first (corpse model).
    /// </summary>
    public static BossForms Dress(GameObject boss, string humanPath, string monsterPath, string carPath,
        BossForms.Form deathForm, BossForms.Form initial, string spawnLineKey, string speakerKey = "")
    {
        if (PrefabUtility.IsPartOfPrefabInstance(boss))
            PrefabUtility.UnpackPrefabInstance(PrefabUtility.GetOutermostPrefabInstanceRoot(boss),
                PrefabUnpackMode.Completely, InteractionMode.AutomatedAction);
        foreach (var r in boss.GetComponentsInChildren<Renderer>(true))
            Object.DestroyImmediate(r.gameObject);
        var forms = boss.AddComponent<BossForms>();
        var order = new List<BossForms.Form> { deathForm };
        foreach (BossForms.Form f in System.Enum.GetValues(typeof(BossForms.Form)))
            if (f != deathForm) order.Add(f);
        int sibling = 0;
        foreach (var f in order)
        {
            string path = f == BossForms.Form.Human ? humanPath : f == BossForms.Form.Car ? carPath : monsterPath;
            if (string.IsNullOrEmpty(path)) continue;
            var group = MapForm(boss, Load(path), "BossForm_" + f, sibling++);
            if (f == BossForms.Form.Human) forms.human = group;
            else if (f == BossForms.Form.Car) forms.car = group;
            else forms.monster = group;
        }
        forms.initial = initial;
        forms.spawnLineKey = spawnLineKey ?? "";
        forms.speakerKey = speakerKey ?? "";
        forms.Show(initial);
        var health = boss.GetComponent<EnemyHealth>();
        if (health != null)
            health.corpseModel = Load(deathForm == BossForms.Form.Human ? humanPath
                : deathForm == BossForms.Form.Car ? carPath : monsterPath);
        return forms;
    }

    static Renderer[] MapForm(GameObject boss, GameObject model, string containerName, int sibling)
    {
        var bones = new Dictionary<string, Transform>();
        foreach (var t in boss.GetComponentsInChildren<Transform>(true))
            if (!bones.ContainsKey(t.name)) bones[t.name] = t;
        var container = new GameObject(containerName).transform;
        container.SetParent(boss.transform, false);
        container.SetSiblingIndex(sibling);
        var temp = (GameObject)Object.Instantiate(model);
        var result = new List<Renderer>();
        foreach (var r in temp.GetComponentsInChildren<Renderer>(true))
        {
            if (r is SkinnedMeshRenderer smr)
            {
                var mapped = new Transform[smr.bones.Length];
                for (int i = 0; i < mapped.Length; i++)
                {
                    var b = smr.bones[i];
                    mapped[i] = b != null && bones.TryGetValue(b.name, out var hb) ? hb : b;
                }
                smr.bones = mapped;
                if (smr.rootBone != null && bones.TryGetValue(smr.rootBone.name, out var rb)) smr.rootBone = rb;
            }
            var local = r.transform.localPosition;
            var rot = r.transform.localRotation;
            var scale = r.transform.localScale;
            r.transform.SetParent(container, false);
            r.transform.localPosition = local;
            r.transform.localRotation = rot;
            r.transform.localScale = scale;
            result.Add(r);
        }
        Object.DestroyImmediate(temp);
        return result.ToArray();
    }

    /// <summary>
    /// A4 Jensen (D10): prefab with human form, Leather Leviathan and the same
    /// spawn transform, ready for the Act-IV integration (goal sloplike-act-four).
    /// </summary>
    [MenuItem("Sloplike/Build Jensen Boss Prefab")]
    public static void BuildJensenPrefab()
    {
        var body = (GameObject)PrefabUtility.InstantiatePrefab(Load(Warrior));
        body.name = "Jensen";
        Dress(body, BossFormAssets.HuangHuman, BossFormAssets.Leviathan, null, BossForms.Form.Monster, BossForms.Form.Monster, "intro.jensen.4a", "npc.huang.name");
        PrefabUtility.SaveAsPrefabAsset(body, BossFormAssets.JensenPrefab);
        Object.DestroyImmediate(body);
        Debug.Log($"[BossFormsBuilder] saved {BossFormAssets.JensenPrefab}");
    }
}
