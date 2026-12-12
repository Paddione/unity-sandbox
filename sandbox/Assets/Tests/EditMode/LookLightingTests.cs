using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering.Universal;

/// <summary>
/// sloplike-look-scorecard: the zone grades reach the picture. Before, the scene had no volume
/// and the camera rendered without post-processing, so <see cref="ZoneAtmosphere"/> blended
/// values nobody saw.
/// </summary>
public class LookLightingTests
{
    static readonly int[] Zones =
        { ActProgress.Town, ActProgress.Ossuary, ActProgress.Kiln, ActProgress.Barrens, ActProgress.Crucible };

    [Test]
    public void EveryZone_HasItsOwnGrade()
    {
        for (int i = 0; i < Zones.Length; i++)
            for (int j = i + 1; j < Zones.Length; j++)
                Assert.AreNotEqual(ZoneAtmosphere.ForZone(Zones[i]), ZoneAtmosphere.ForZone(Zones[j]),
                    $"zone {Zones[i]} and {Zones[j]} share a grade");
    }

    [Test]
    public void EveryZone_SplitsCoolShadowsFromItsKey()
    {
        foreach (var z in Zones)
        {
            var g = ZoneAtmosphere.ForZone(z);
            Assert.Greater(g.splitShadows.b, g.splitShadows.r, $"zone {z}: shadows lean cool");
            Assert.AreNotEqual(g.splitShadows, g.splitHighlights, $"zone {z}: shadows and key differ");
        }
    }

    // placement:DiabloZone:ZoneGradeVolume
    [Test]
    public void Scene_HasGlobalGradeVolumeAndPostProcessingCamera()
    {
        EditorSceneManager.OpenScene("Assets/Scenes/DiabloZone.unity", OpenSceneMode.Single);
        var host = GameObject.Find(ZoneAtmosphere.VolumeObjectName);
        Assert.IsNotNull(host, "global grade volume placed by LightingBuilder.InstallGradeVolume");
        // Volume lives in RenderPipelines.Core (not referenced here); read it like ZoneAtmosphere does.
        var volume = host.GetComponent("Volume");
        Assert.IsNotNull(volume);
        Assert.IsTrue((bool)volume.GetType().GetProperty("isGlobal").GetValue(volume));
        var profile = volume.GetType().GetField("sharedProfile").GetValue(volume);
        Assert.IsNotNull(profile);
        var comps = (System.Collections.IList)profile.GetType().GetField("components").GetValue(profile);
        var names = new System.Collections.Generic.List<string>();
        foreach (var c in comps) names.Add(c.GetType().Name);
        CollectionAssert.IsSubsetOf(new[] { "Bloom", "Vignette", "ColorAdjustments", "WhiteBalance", "SplitToning" }, names);

        var cam = GameObject.Find("Main Camera");
        Assert.IsNotNull(cam);
        var data = cam.GetComponent<UniversalAdditionalCameraData>();
        Assert.IsNotNull(data, "camera carries URP data");
        Assert.IsTrue(data.renderPostProcessing, "post-processing renders the zone grade");
    }

    [Test]
    public void Ensure_HostsOnTheSceneVolume()
    {
        // Empty scene: an earlier test may have left DiabloZone (with its own grade volume) open.
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        var host = new GameObject(ZoneAtmosphere.VolumeObjectName);
        host.AddComponent(typeof(Bloom).Assembly.GetType("UnityEngine.Rendering.Volume")
            ?? System.Type.GetType("UnityEngine.Rendering.Volume, Unity.RenderPipelines.Core.Runtime"));
        try
        {
            var atmo = ZoneAtmosphere.Ensure();
            Assert.AreSame(host, atmo.gameObject);
        }
        finally
        {
            Object.DestroyImmediate(host);
        }
    }
}
