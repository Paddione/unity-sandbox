using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// sloplike-look-scorecard: machine-checkable instant fails of the visual scorecard
/// (palette discipline). Engine defaults never reach the player: no default material, no
/// untinted default-white particles, no untinted sprite-less HUD panels, and UI colours come
/// from <see cref="DiabloPalette"/> instead of literals.
/// </summary>
public class LookScorecardScanTests
{
    const string ScenePath = "Assets/Scenes/DiabloZone.unity";

    static readonly string[] DefaultMaterialNames = { "Default-Material", "Default-Diffuse", "Lit", "Default-Line" };

    static bool IsDefaultMaterial(Material m)
    {
        if (m == null) return false;
        if (!DefaultMaterialNames.Contains(m.name)) return false;
        var path = AssetDatabase.GetAssetPath(m);
        // Built-in resources or the URP package default; a project-owned material named "Lit" is a choice.
        return string.IsNullOrEmpty(path) || path.StartsWith("Resources/") || path.StartsWith("Library/")
            || path.StartsWith("Packages/com.unity.render-pipelines.universal");
    }

    static bool IsDefaultWhite(Color c) =>
        Mathf.Approximately(c.r, 1f) && Mathf.Approximately(c.g, 1f) && Mathf.Approximately(c.b, 1f);

    static IEnumerable<GameObject> PrefabRoots()
    {
        foreach (var guid in AssetDatabase.FindAssets("t:Prefab", new[] { "Assets" }))
        {
            var path = AssetDatabase.GUIDToAssetPath(guid);
            if (path.StartsWith("Assets/ThirdParty/") || path.Contains("/Samples/")) continue;
            var go = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (go != null) yield return go;
        }
    }

    static IEnumerable<GameObject> SceneRoots()
    {
        var scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
        return scene.GetRootGameObjects();
    }

    static List<string> Scan(IEnumerable<GameObject> roots, string where)
    {
        var hits = new List<string>();
        foreach (var root in roots)
        {
            foreach (var r in root.GetComponentsInChildren<Renderer>(true))
            {
                if (r is ParticleSystemRenderer) continue;
                foreach (var m in r.sharedMaterials)
                    if (IsDefaultMaterial(m)) hits.Add($"{where}: default material on {Path(r.transform)}");
            }
            foreach (var ps in root.GetComponentsInChildren<ParticleSystem>(true))
            {
                var sc = ps.main.startColor;
                if (sc.mode == ParticleSystemGradientMode.Color && IsDefaultWhite(sc.color))
                {
                    var pr = ps.GetComponent<ParticleSystemRenderer>();
                    var mat = pr != null ? pr.sharedMaterial : null;
                    bool tintedMaterial = mat != null && !IsDefaultMaterial(mat)
                        && mat.HasProperty("_BaseColor") && !IsDefaultWhite(mat.GetColor("_BaseColor"));
                    if (!tintedMaterial) hits.Add($"{where}: untinted white particles on {Path(ps.transform)}");
                }
            }
            foreach (var img in root.GetComponentsInChildren<Image>(true))
                if (img.sprite == null && IsDefaultWhite(img.color) && img.color.a > 0.01f)
                    hits.Add($"{where}: untinted sprite-less HUD image {Path(img.transform)}");
        }
        return hits;
    }

    static string Path(Transform t) => t.parent == null ? t.name : Path(t.parent) + "/" + t.name;

    [Test]
    public void Scene_HasNoEngineDefaultLook()
    {
        var hits = Scan(SceneRoots(), "scene");
        Assert.IsEmpty(hits, string.Join("\n", hits));
    }

    [Test]
    public void Prefabs_HaveNoEngineDefaultLook()
    {
        var hits = Scan(PrefabRoots(), "prefab");
        Assert.IsEmpty(hits, string.Join("\n", hits));
    }

    [Test]
    public void RuntimeFactories_NeverSpawnDefaultWhiteParticles()
    {
        var rx = new Regex(@"startColor\s*=\s*(Color\.white|new\s+Color\(\s*1f?\s*,\s*1f?\s*,\s*1f?\s*[,)])");
        var hits = ScriptFiles(_ => true)
            .SelectMany(f => File.ReadAllLines(f).Select((l, i) => (f, l, i)))
            .Where(x => rx.IsMatch(x.l))
            .Select(x => $"{x.f}:{x.i + 1}: {x.l.Trim()}")
            .ToList();
        Assert.IsEmpty(hits, string.Join("\n", hits));
    }

    /// <summary>Player-facing text never falls back to the engine font; only the font
    /// loader in <see cref="DiabloUIFactory"/> keeps it as a missing-asset fallback.</summary>
    [Test]
    public void Text_NeverUsesTheEngineDefaultFont()
    {
        var hits = ScriptFiles(f => System.IO.Path.GetFileName(f) != "DiabloUIFactory.cs")
            .SelectMany(f => File.ReadAllLines(f).Select((l, i) => (f, l, i)))
            .Where(x => x.l.Contains("LegacyRuntime.ttf") || x.l.Contains("DiabloUIFactory.DefaultFont"))
            .Select(x => $"{x.f}:{x.i + 1}: {x.l.Trim()}")
            .ToList();
        Assert.IsEmpty(hits, string.Join("\n", hits));
    }

    [Test]
    public void MakeText_WithoutFont_UsesTheBodyFont()
    {
        var root = new GameObject("LookScanRoot", typeof(RectTransform));
        try
        {
            var t = DiabloUIFactory.MakeText(root.transform, "Probe", "x", 14, DiabloPalette.Parchment);
            Assert.AreEqual(DiabloUIFactory.BodyFont, t.font);
            Assert.AreNotEqual("LegacyRuntime", t.font.name);
        }
        finally { Object.DestroyImmediate(root); }
    }

    /// <summary>UI surfaces read every colour from <see cref="DiabloPalette"/> (art bible rule).</summary>
    [Test]
    public void UiScripts_UsePaletteInsteadOfLiteralColours()
    {
        // Constant literals only: colours computed from palette inputs (gradients in generated art) pass.
        const string num = @"\s*-?\d*\.?\d+f?\s*";
        var rx = new Regex(@"new\s+Color(32)?\s*\(" + num + "," + num + "," + num + "(," + num + @")?\)");
        var hits = ScriptFiles(IsUiScript)
            .SelectMany(f => File.ReadAllLines(f).Select((l, i) => (f, l, i)))
            .Where(x => rx.IsMatch(x.l) && !x.l.TrimStart().StartsWith("//") && !x.l.TrimStart().StartsWith("///"))
            .Select(x => $"{x.f}:{x.i + 1}: {x.l.Trim()}")
            .ToList();
        Assert.IsEmpty(hits, $"{hits.Count} literal colours in UI scripts:\n" + string.Join("\n", hits));
    }

    internal static bool IsUiScript(string path)
    {
        var p = path.Replace('\\', '/');
        var name = System.IO.Path.GetFileName(p);
        if (name == "DiabloPalette.cs") return false;
        return p.Contains("/Menu/") || name.StartsWith("HudChrome") || name.Contains("UI")
            || name.Contains("Hud") || name == "DiabloLifeGlobe.cs" || name == "DiabloTargetBar.cs"
            || name == "DiabloMenuArt.cs" || name == "DiabloLootLabels.cs" || name == "MapIcons.cs";
    }

    static IEnumerable<string> ScriptFiles(System.Func<string, bool> filter)
    {
        var scripts = System.IO.Path.Combine(Application.dataPath, "Scripts");
        return Directory.GetFiles(scripts, "*.cs", SearchOption.AllDirectories)
            .Where(filter)
            .Select(f => "Assets/Scripts/" + f.Substring(scripts.Length + 1).Replace('\\', '/'));
    }
}
