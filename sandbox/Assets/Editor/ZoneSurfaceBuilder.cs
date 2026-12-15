using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Textured world surfaces for all four zones (sloplike-world-textures).
/// Maps come from art-src/industrial-zones/surfaces.py under Assets/Art/Zones/Textures:
/// albedo (alpha = smoothness), greyscale height imported as normal map, optional emission.
/// <see cref="Apply"/> runs after all builders and the Fen dressing: it hands the greybox
/// floors, pillars, domes and spires a URP/Lit surface material and a mesh copy with
/// world-space box UVs, so texel density stays constant on stretched primitives and
/// neighbouring blocks do not repeat the same tile phase. Names, colliders and positions
/// stay untouched (tests and gameplay read them).
/// </summary>
public static class ZoneSurfaceBuilder
{
    public const string Root = "Assets/Art/Zones";
    public const string Textures = Root + "/Textures";
    const string Materials = Root + "/Materials";

    /// <summary>Surface → (normal strength, emission intensity; 0 = none).</summary>
    public static readonly Dictionary<string, (float bump, float emission)> Surfaces =
        new Dictionary<string, (float, float)>
        {
            { "FenMoor", (0.9f, 0f) },
            { "CryptFlagstone", (1.2f, 0f) },
            { "CryptAshlar", (1.2f, 0f) },
            { "KilnBasalt", (1.1f, 1.1f) },
            { "KilnBrick", (1.0f, 0f) },
            { "Slag", (1.0f, 0f) },
            { "BarrensSand", (0.45f, 0f) },
            { "BarrensStone", (1.1f, 0f) },
            { "Planks", (1.0f, 0f) },
            { "Stone", (1.0f, 0f) },
            { "Bark", (1.2f, 0f) },
            { "DarkWood", (0.8f, 0f) },
            { "Moss", (0.8f, 0f) },
            { "Bone", (0.6f, 0f) },
            { "Iron", (0.7f, 0f) },
            { "BloodCloth", (0.6f, 0f) },
            { "WaystoneRune", (0.6f, 2f) },
            { "PortalVeil", (0.6f, 1.4f) },
            // sloplike-look-scorecard: Crucible wafer floor and racks, Barrens glass scar, robots.
            { "CrucibleWafer", (0.8f, 1.6f) },
            { "CrucibleRack", (1.0f, 1.2f) },
            { "BarrensGlass", (0.4f, 0f) },
            { "RobotShell", (0.9f, 0f) },
            { "RobotLamp", (0.5f, 2.2f) },
        };

    /// <summary>
    /// Patch decals (sloplike-ground-variety) → (bump, emission). Albedo alpha
    /// is coverage, so these materials alpha-blend instead of reading smoothness
    /// from the alpha channel like the opaque surfaces above.
    /// </summary>
    public static readonly (string name, float bump, float emission)[] PatchSurfaces =
    {
        ("DeckStain", .3f, 0f), ("DeckRust", .7f, 0f), ("DeckScrape", .4f, 0f),
        ("CryptBone", .5f, 0f), ("CryptAsh", .2f, 0f), ("CryptSlab", 1f, 0f),
        ("KilnEmber", .8f, 1.6f), ("KilnChar", .3f, 0f), ("KilnSlagSpill", .5f, 0f),
        ("SandShards", .8f, 0f), ("SandRipple", .6f, 0f), ("SandDrift", .2f, 0f),
        ("WaferScorch", .4f, 0f), ("WaferCoolant", .3f, 1.4f), ("WaferChips", .6f, 0f),
    };

    /// <summary>Scene object name (exact or prefix ending in '_') → (surface, metres per texture repeat).</summary>
    public static readonly (string name, string surface, float tile)[] Rules =
    {
        ("Ground", "FenMoor", 7f),
        ("OssuaryFloor", "CryptFlagstone", 4f),
        ("OssuaryPillar_", "CryptAshlar", 2.5f),
        ("OssuarySarcophagus_", "CryptAshlar", 2.5f),
        (EncounterBuilder.CoverPrefix, "CryptAshlar", 2.5f),
        ("OssuaryTorch_", "Planks", 1.5f),
        ("KilnFloor", "KilnBasalt", 8f),
        ("KilnDome_", "KilnBrick", 3f),
        ("KilnDomeCap_", "KilnBrick", 3f),
        ("KilnSlag_", "Slag", 2f),
        ("BarrensFloor", "BarrensSand", 10f),
        (BarrensBuilder.DunePrefix, "BarrensSand", 10f),
        (BarrensBuilder.SpirePrefix, "BarrensStone", 2.5f),
        ("WaypointShrine_", "Stone", 1.5f),
        ("ShrineStone", "WaystoneRune", 1.5f),
        (ZoneGate.FenGateName, "PortalVeil", 2.5f),
        (ZoneGate.OssuaryGateName, "PortalVeil", 2.5f),
        (ZoneGate.KilnGateName, "PortalVeil", 2.5f),
        (ZoneGate.KilnReturnGateName, "PortalVeil", 2.5f),
        (ZoneGate.BarrensGateName, "PortalVeil", 2.5f),
        (ZoneGate.BarrensReturnGateName, "PortalVeil", 2.5f),
        (ZoneEdgeBuilder.Prefix + "Ossuary_", "CryptAshlar", 2.5f),
        (ZoneEdgeBuilder.Prefix + "Kiln_", "KilnBrick", 3f),
        (ZoneEdgeBuilder.Prefix + "Barrens_", "BarrensStone", 2.5f),
        ("BarrensGlassScar", "BarrensGlass", 4f),
        ("Inspection cabinet", "Iron", 1.5f),
        ("JensenWaferFloor", "CrucibleWafer", 6f),
        (ActFourBuilder.RackPrefix, "CrucibleRack", 1.6f),
        (ActFourBuilder.FanPrefix, "Iron", 1.5f),
        (ZoneGate.MoortorGateName + "_Jensen", "PortalVeil", 2.5f),
        (ZoneGate.MoortorReturnGateName + "_Jensen", "PortalVeil", 2.5f),
        (ZoneEdgeBuilder.Prefix + StoryIds.ZoneCrucible + "_", "CrucibleRack", 2.5f),
        (ContractBoard.BoardObjectName, "Planks", 1.5f),
        (SmithStation.SmithObjectName, "CryptAshlar", 2.5f),
    };

    [MenuItem("Sandbox/World Art/Import Zone Surfaces")]
    public static void EnsureAssets()
    {
        Directory.CreateDirectory(Materials);
        foreach (var kv in Surfaces) EnsureMaterial(kv.Key, kv.Value.bump, kv.Value.emission);
        foreach (var (name, bump, emission) in PatchSurfaces) EnsurePatchMaterial(name, bump, emission);
        AssetDatabase.SaveAssets();
    }

    public static Material Load(string surface) =>
        AssetDatabase.LoadAssetAtPath<Material>($"{Materials}/{surface}.mat");

    static Material EnsureMaterial(string name, float bump, float emission)
    {
        string albedoPath = $"{Textures}/{name}_Albedo.png";
        string heightPath = $"{Textures}/{name}_Height.png";
        string emissionPath = $"{Textures}/{name}_Emission.png";
        if (!File.Exists(albedoPath))
        {
            Debug.LogWarning($"[ZoneSurfaces] Missing {albedoPath}; run art-src/industrial-zones/surfaces.py.");
            return null;
        }
        ConfigureTexture(albedoPath, srgb: true, normal: false);
        ConfigureTexture(heightPath, srgb: false, normal: true);
        bool glows = emission > 0f && File.Exists(emissionPath);
        if (glows) ConfigureTexture(emissionPath, srgb: true, normal: false);

        string path = $"{Materials}/{name}.mat";
        var m = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (m == null)
        {
            m = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            AssetDatabase.CreateAsset(m, path);
        }
        m.SetTexture("_BaseMap", AssetDatabase.LoadAssetAtPath<Texture2D>(albedoPath));
        m.SetColor("_BaseColor", Color.white);
        // Smoothness lives in the albedo alpha; the slider scales it.
        m.SetFloat("_SmoothnessTextureChannel", 1f);
        m.EnableKeyword("_SMOOTHNESS_TEXTURE_ALBEDO_CHANNEL_A");
        m.SetFloat("_Smoothness", 1f);
        m.SetFloat("_Metallic", name == "Iron" ? .63f : 0f);
        var normal = AssetDatabase.LoadAssetAtPath<Texture2D>(heightPath);
        m.SetTexture("_BumpMap", normal);
        m.SetFloat("_BumpScale", bump);
        if (normal != null) m.EnableKeyword("_NORMALMAP");
        else m.DisableKeyword("_NORMALMAP");
        if (glows)
        {
            m.SetTexture("_EmissionMap", AssetDatabase.LoadAssetAtPath<Texture2D>(emissionPath));
            m.SetColor("_EmissionColor", Color.white * emission);
            m.EnableKeyword("_EMISSION");
            m.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
        }
        else
        {
            m.SetTexture("_EmissionMap", null);
            m.SetColor("_EmissionColor", Color.black);
            m.DisableKeyword("_EMISSION");
            m.globalIlluminationFlags = MaterialGlobalIlluminationFlags.EmissiveIsBlack;
        }
        m.enableInstancing = true;
        EditorUtility.SetDirty(m);
        return m;
    }

    /// <summary>
    /// Alpha-blended patch material: coverage rides in the albedo alpha, so
    /// smoothness falls back to the slider and the surface renders transparent
    /// (SrcAlpha/OneMinusSrcAlpha, no Z-write) a hair above the opaque floor.
    /// </summary>
    static Material EnsurePatchMaterial(string name, float bump, float emission)
    {
        string albedoPath = $"{Textures}/{name}_Albedo.png";
        string heightPath = $"{Textures}/{name}_Height.png";
        string emissionPath = $"{Textures}/{name}_Emission.png";
        if (!File.Exists(albedoPath))
        {
            Debug.LogWarning($"[ZoneSurfaces] Missing {albedoPath}; run art-src/industrial-zones/surfaces.py.");
            return null;
        }
        ConfigurePatchTexture(albedoPath);
        ConfigureTexture(heightPath, srgb: false, normal: true);
        bool glows = emission > 0f && File.Exists(emissionPath);
        if (glows) ConfigureTexture(emissionPath, srgb: true, normal: false);

        string path = $"{Materials}/{name}.mat";
        var m = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (m == null)
        {
            m = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            AssetDatabase.CreateAsset(m, path);
        }
        m.SetTexture("_BaseMap", AssetDatabase.LoadAssetAtPath<Texture2D>(albedoPath));
        m.SetColor("_BaseColor", Color.white);
        m.SetFloat("_SmoothnessTextureChannel", 0f);
        m.DisableKeyword("_SMOOTHNESS_TEXTURE_ALBEDO_CHANNEL_A");
        m.SetFloat("_Smoothness", .35f);
        m.SetFloat("_Metallic", 0f);
        var normal = AssetDatabase.LoadAssetAtPath<Texture2D>(heightPath);
        m.SetTexture("_BumpMap", normal);
        m.SetFloat("_BumpScale", bump);
        if (normal != null) m.EnableKeyword("_NORMALMAP");
        else m.DisableKeyword("_NORMALMAP");
        if (glows)
        {
            m.SetTexture("_EmissionMap", AssetDatabase.LoadAssetAtPath<Texture2D>(emissionPath));
            m.SetColor("_EmissionColor", Color.white * emission);
            m.EnableKeyword("_EMISSION");
            m.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
        }
        else
        {
            m.SetTexture("_EmissionMap", null);
            m.SetColor("_EmissionColor", Color.black);
            m.DisableKeyword("_EMISSION");
            m.globalIlluminationFlags = MaterialGlobalIlluminationFlags.EmissiveIsBlack;
        }
        m.SetFloat("_Surface", 1f);
        m.SetFloat("_Blend", 0f);
        m.SetOverrideTag("RenderType", "Transparent");
        m.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
        m.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
        m.SetInt("_ZWrite", 0);
        m.DisableKeyword("_ALPHATEST_ON");
        m.DisableKeyword("_ALPHAPREMULTIPLY_ON");
        m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
        m.renderQueue = (int)UnityEngine.Rendering.RenderQueue.Transparent;
        m.enableInstancing = true;
        EditorUtility.SetDirty(m);
        return m;
    }

    static void ConfigurePatchTexture(string path)
    {
        var ti = AssetImporter.GetAtPath(path) as TextureImporter;
        if (ti == null)
        {
            AssetDatabase.ImportAsset(path);
            ti = AssetImporter.GetAtPath(path) as TextureImporter;
            if (ti == null) return;
        }
        bool dirty = false;
        void Set<T>(T current, T wanted, System.Action<T> apply)
        {
            if (EqualityComparer<T>.Default.Equals(current, wanted)) return;
            apply(wanted);
            dirty = true;
        }
        Set(ti.textureType, TextureImporterType.Default, v => ti.textureType = v);
        Set(ti.sRGBTexture, true, v => ti.sRGBTexture = v);
        // Each decal quad maps UV 0..1 exactly once: clamp instead of repeat.
        Set(ti.wrapMode, TextureWrapMode.Clamp, v => ti.wrapMode = v);
        Set(ti.mipmapEnabled, true, v => ti.mipmapEnabled = v);
        Set(ti.anisoLevel, 4, v => ti.anisoLevel = v);
        Set(ti.alphaIsTransparency, true, v => ti.alphaIsTransparency = v);
        if (dirty) ti.SaveAndReimport();
    }

    static void ConfigureTexture(string path, bool srgb, bool normal)
    {
        var ti = AssetImporter.GetAtPath(path) as TextureImporter;
        if (ti == null)
        {
            AssetDatabase.ImportAsset(path);
            ti = AssetImporter.GetAtPath(path) as TextureImporter;
            if (ti == null) return;
        }
        bool dirty = false;
        void Set<T>(T current, T wanted, System.Action<T> apply)
        {
            if (EqualityComparer<T>.Default.Equals(current, wanted)) return;
            apply(wanted);
            dirty = true;
        }
        Set(ti.textureType, normal ? TextureImporterType.NormalMap : TextureImporterType.Default, v => ti.textureType = v);
        Set(ti.convertToNormalmap, normal, v => ti.convertToNormalmap = v);
        if (normal)
        {
            Set(ti.heightmapScale, 0.12f, v => ti.heightmapScale = v);
            Set(ti.normalmapFilter, TextureImporterNormalFilter.Sobel, v => ti.normalmapFilter = v);
        }
        Set(ti.sRGBTexture, srgb && !normal, v => ti.sRGBTexture = v);
        Set(ti.wrapMode, TextureWrapMode.Repeat, v => ti.wrapMode = v);
        Set(ti.mipmapEnabled, true, v => ti.mipmapEnabled = v);
        Set(ti.anisoLevel, 4, v => ti.anisoLevel = v);
        Set(ti.alphaIsTransparency, false, v => ti.alphaIsTransparency = v);
        if (dirty) ti.SaveAndReimport();
    }

    // ------------------------------------------------------------------ scene

    /// <summary>Texture the greybox surfaces of the open DiabloZone scene (after all builders).</summary>
    public static void Apply()
    {
        EnsureAssets();
        int applied = 0;
        foreach (var go in Object.FindObjectsByType<MeshFilter>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            var rule = Match(go.gameObject.name);
            if (rule.surface == null) continue;
            var r = go.GetComponent<MeshRenderer>();
            if (r == null || !r.enabled || go.sharedMesh == null) continue;
            var mat = Load(rule.surface);
            if (mat == null) continue;
            go.sharedMesh = WorldUvMesh(go.sharedMesh, go.transform, rule.tile);
            r.sharedMaterial = mat;
            applied++;
        }
        applied += ApplyRobots();
        Debug.Log($"[ZoneSurfaces] Textured {applied} surfaces.");
    }

    /// <summary>Industrial robots: armour plates get <c>RobotShell</c>, lamps <c>RobotLamp</c>.
    /// <see cref="IndustrialRobot"/> still tints both per job through a property block, so the
    /// light shell texture carries the job colour instead of the engine default material.</summary>
    static int ApplyRobots()
    {
        var shell = Load("RobotShell");
        var lamp = Load("RobotLamp");
        if (shell == null || lamp == null) return 0;
        int applied = 0;
        foreach (var robot in Object.FindObjectsByType<IndustrialRobot>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            applied += Paint(robot.armor, shell);
            applied += Paint(robot.lamps, lamp);
        }
        return applied;
    }

    static int Paint(Renderer[] parts, Material material)
    {
        if (parts == null) return 0;
        int n = 0;
        foreach (var r in parts)
        {
            if (r == null) continue;
            r.sharedMaterial = material;
            n++;
        }
        return n;
    }

    public static (string surface, float tile) Match(string objectName)
    {
        foreach (var (name, surface, tile) in Rules)
        {
            bool prefix = name.EndsWith("_");
            if (prefix ? objectName.StartsWith(name) : objectName == name) return (surface, tile);
        }
        return (null, 0f);
    }

    /// <summary>
    /// Copy of <paramref name="src"/> with UV0 in world metres / tile. Flat faces use box
    /// projection on the dominant world normal axis (V = world up on walls); round sides of
    /// built-in cylinders and spheres keep their seam-split UVs, scaled to whole repeats
    /// around the circumference so the texel size matches the flat faces.
    /// </summary>
    public static Mesh WorldUvMesh(Mesh src, Transform t, float tile)
    {
        var mesh = Object.Instantiate(src);
        mesh.name = src.name + "_WorldUV";
        var verts = mesh.vertices;
        var normals = mesh.normals;
        var uvs = mesh.uv;
        bool round = src.name == "Cylinder" || src.name == "Sphere" || src.name == "Capsule";
        var size = Vector3.Scale(src.bounds.size, t.lossyScale);
        float circumference = Mathf.PI * Mathf.Max(size.x, size.z);
        float repeatsU = Mathf.Max(1f, Mathf.Round(circumference / tile));
        float meridian = src.name == "Sphere" ? Mathf.PI * 0.5f * (size.x + size.y) * 0.5f : size.y;
        var result = new Vector2[verts.Length];
        for (int i = 0; i < verts.Length; i++)
        {
            var wp = t.TransformPoint(verts[i]);
            var wn = t.TransformDirection(normals.Length == verts.Length ? normals[i] : Vector3.up).normalized;
            if (round && Mathf.Abs(wn.y) < 0.95f && uvs.Length == verts.Length)
            {
                result[i] = new Vector2(uvs[i].x * repeatsU, uvs[i].y * meridian / tile);
                continue;
            }
            float ax = Mathf.Abs(wn.x), ay = Mathf.Abs(wn.y), az = Mathf.Abs(wn.z);
            Vector2 p;
            if (ay >= ax && ay >= az) p = new Vector2(wp.x, wp.z);
            else if (ax >= az) p = new Vector2(wp.z, wp.y);
            else p = new Vector2(wp.x, wp.y);
            result[i] = p / tile;
        }
        mesh.uv = result;
        mesh.RecalculateTangents();
        return mesh;
    }

    /// <summary>Box UVs in mesh space (FBX props): same projection, no transform.</summary>
    public static void BoxUvInPlace(Mesh mesh, float tile)
    {
        var verts = mesh.vertices;
        var normals = mesh.normals;
        if (normals.Length != verts.Length) return;
        var uv = new Vector2[verts.Length];
        for (int i = 0; i < verts.Length; i++)
        {
            var v = verts[i];
            var n = normals[i];
            float ax = Mathf.Abs(n.x), ay = Mathf.Abs(n.y), az = Mathf.Abs(n.z);
            Vector2 p;
            if (ay >= ax && ay >= az) p = new Vector2(v.x, v.z);
            else if (ax >= az) p = new Vector2(v.z, v.y);
            else p = new Vector2(v.x, v.y);
            uv[i] = p / tile;
        }
        mesh.uv = uv;
        mesh.RecalculateTangents();
    }
}

/// <summary>Blender props ship without a UV layout: project box UVs at import (1 m per repeat).</summary>
public class WorldPropUvPostprocessor : AssetPostprocessor
{
    public override uint GetVersion() => 1;

    void OnPostprocessModel(GameObject root)
    {
        if (!assetPath.StartsWith(WorldArtBuilder.Root + "/Models/")) return;
        foreach (var mf in root.GetComponentsInChildren<MeshFilter>(true))
            if (mf.sharedMesh != null) ZoneSurfaceBuilder.BoxUvInPlace(mf.sharedMesh, 1f);
    }
}
