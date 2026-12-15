using System.Collections.Generic;
using UnityEngine;
using B = BossUniqueCatalog;

/// <summary>
/// sloplike-boss-unique-models: the 25 boss pieces wear their own modelled
/// meshes (<see cref="GearMeshAsset"/>, built in Blender around the Normalo
/// hero). Weapons, armour and helmets build their "main" part on the usual
/// mount; gloves, boots and belts build per side on the limb bones.
/// </summary>
public static partial class HeroGearModels
{
    static readonly Color BossLimbFallback = new Color32(51, 58, 74, 255);

    static HeroGearModels()
    {
        foreach (var id in B.All)
        {
            var slot = ItemDatabase.CreateUnique(id).slot;
            string key = id;
            Models[id] = new Model(slot, root => BuildModelled(root, key, slot));
            if (IsLimbSlot(slot))
                Limbs[id] = new LimbLook(slot, BossLimbFallback, BossLimbFallback, 1);
        }
    }

    /// <summary>True when the piece has a modelled mesh (all boss uniques).</summary>
    public static bool IsModelled(string id) =>
        id != null && B.IsBossUnique(id) && GearMeshAsset.Get(B.IconName(id)) != null;

    /// <summary>Part names of a modelled piece for one slot and side.</summary>
    public static IEnumerable<string> ModelledParts(ItemSlot slot, bool left = true)
    {
        string side = left ? ".l" : ".r";
        switch (slot)
        {
            case ItemSlot.Gloves: yield return "glove" + side; break;
            case ItemSlot.Boots: yield return "shaft" + side; yield return "shoe" + side; break;
            case ItemSlot.Belt: yield return "belt"; break;
            default: yield return "main"; break;
        }
    }

    /// <summary>Stand-alone build (verification, previews): every part of the left side under one root.</summary>
    static void BuildModelled(Transform root, string id, ItemSlot slot)
    {
        foreach (var part in ModelledParts(slot))
            ModelledPart(root, id, part);
    }

    /// <summary>One modelled part as a child of <paramref name="parent"/>; null when the asset lacks it.</summary>
    static Transform ModelledPart(Transform parent, string id, string partName)
    {
        var asset = GearMeshAsset.Get(B.IconName(id));
        var part = asset?.Find(partName);
        if (part == null)
        {
            Debug.LogError($"[HeroGearModels] modelled part missing: {id} {partName}");
            return null;
        }
        var go = new GameObject(partName);
        go.transform.SetParent(parent, false);
        go.AddComponent<MeshFilter>().sharedMesh = part.Mesh;
        var materials = new Material[part.Surfaces.Length];
        for (int i = 0; i < materials.Length; i++) materials[i] = SurfaceMaterial(part.Surfaces[i]);
        go.AddComponent<MeshRenderer>().sharedMaterials = materials;
        return go.transform;
    }

    static readonly Dictionary<GearMeshAsset.Surface, Material> SurfaceMaterials = new Dictionary<GearMeshAsset.Surface, Material>();

    static Material SurfaceMaterial(GearMeshAsset.Surface surface)
    {
        if (SurfaceMaterials.TryGetValue(surface, out var material) && material != null) return material;
        var shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null) return null; // dedicated server builds ship no shaders
        material = new Material(shader) { name = "Boss gear surface" };
        material.SetColor(ColorProperty, surface.Color);
        material.SetFloat("_Metallic", surface.Metallic);
        material.SetFloat("_Smoothness", surface.Smoothness);
        if (surface.Emission > 0f)
        {
            material.EnableKeyword("_EMISSION");
            material.SetColor("_EmissionColor", surface.Color.linear * (.8f * surface.Emission));
        }
        SurfaceMaterials[surface] = material;
        return material;
    }
}
