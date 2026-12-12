#if UNITY_EDITOR
using System;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEngine;
using UnityEngine.Audio;

/// <summary>
/// sloplike-audio-mix: builds <c>Assets/Resources/Audio/SloplikeMixer.mixer</c> with the bus groups
/// Master → Music, Ambience, SFX, Voice, UI and one exposed volume per group
/// (<see cref="SloplikeAudioMix"/> constants). Unity has no public API for authoring mixers, so this
/// goes through the internal <c>UnityEditor.Audio.AudioMixerController</c> by reflection, the same
/// calls the Audio Mixer window makes. Idempotent: an existing asset is replaced.
/// Batch: <c>bash scripts/run-unity-build.sh AudioMixerBuilder.Build "[AudioMixer] Built" 600</c>.
/// </summary>
public static class AudioMixerBuilder
{
    public const string AssetPath = "Assets/Resources/" + SloplikeAudioMix.MixerResource + ".mixer";

    static readonly (string group, string param)[] Buses =
    {
        ("Music", SloplikeAudioMix.MusicParam),
        ("Ambience", SloplikeAudioMix.AmbienceParam),
        ("SFX", SloplikeAudioMix.SfxParam),
        ("Voice", SloplikeAudioMix.VoiceParam),
        ("UI", SloplikeAudioMix.UiParam),
    };

    const BindingFlags Any = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static;

    [MenuItem("Sloplike/Audio/Build Mixer")]
    public static void Build()
    {
        var editorAsm = typeof(Editor).Assembly;
        var controllerType = editorAsm.GetType("UnityEditor.Audio.AudioMixerController", true);
        var groupType = editorAsm.GetType("UnityEditor.Audio.AudioMixerGroupController", true);
        var pathType = editorAsm.GetType("UnityEditor.Audio.AudioGroupParameterPath", true);

        EnsureFolder("Assets/Resources");
        EnsureFolder("Assets/Resources/Audio");
        if (AssetDatabase.LoadMainAssetAtPath(AssetPath) != null) AssetDatabase.DeleteAsset(AssetPath);

        var controller = controllerType.GetMethod("CreateMixerControllerAtPath", Any)
            .Invoke(null, new object[] { AssetPath });
        var master = controllerType.GetProperty("masterGroup", Any).GetValue(controller);
        var createGroup = controllerType.GetMethod("CreateNewGroup", Any);
        var addChild = controllerType.GetMethod("AddChildToParent", Any);
        var addToView = controllerType.GetMethod("AddGroupToCurrentView", Any);
        var addExposed = controllerType.GetMethod("AddExposedParameter", Any);
        var volumeGuid = groupType.GetMethod("GetGUIDForVolume", Any);
        var pathCtor = pathType.GetConstructors(Any).First(c => c.GetParameters().Length == 2);

        Expose(controller, addExposed, pathCtor, master, volumeGuid, SloplikeAudioMix.MasterParam);
        foreach (var (groupName, param) in Buses)
        {
            var group = createGroup.Invoke(controller, new object[] { groupName, false });
            addChild.Invoke(controller, new[] { group, master });
            // Views only drive the Audio Mixer window; a fresh controller has none in batchmode.
            try { addToView?.Invoke(controller, new[] { group }); }
            catch (TargetInvocationException) { }
            Expose(controller, addExposed, pathCtor, group, volumeGuid, param);
        }

        controllerType.GetMethod("OnSubAssetChanged", Any)?.Invoke(controller, null);
        EditorUtility.SetDirty((UnityEngine.Object)controller);
        AssetDatabase.SaveAssets();
        AssetDatabase.ImportAsset(AssetPath);

        var mixer = AssetDatabase.LoadAssetAtPath<AudioMixer>(AssetPath);
        var groups = mixer.FindMatchingGroups("Master").Select(g => g.name).ToArray();
        var exposed = Buses.Select(b => b.param).Prepend(SloplikeAudioMix.MasterParam)
            .Count(p => mixer.GetFloat(p, out _));
        Debug.Log($"[AudioMixer] Built {AssetPath}: groups {string.Join("/", groups)}, {exposed} exposed volumes");
    }

    /// <summary>Exposes the group's volume and names the new entry (the window names it MyExposedParam).</summary>
    static void Expose(object controller, MethodInfo addExposed, ConstructorInfo pathCtor, object group,
        MethodInfo volumeGuid, string name)
    {
        var guid = volumeGuid.Invoke(group, null);
        addExposed.Invoke(controller, new[] { pathCtor.Invoke(new[] { group, guid }) });
        var prop = controller.GetType().GetProperty("exposedParameters", Any);
        var arr = (Array)prop.GetValue(controller);
        var guidField = arr.GetType().GetElementType().GetField("guid", Any);
        var nameField = arr.GetType().GetElementType().GetField("name", Any);
        for (int i = 0; i < arr.Length; i++)
        {
            var entry = arr.GetValue(i);
            if (!guidField.GetValue(entry).Equals(guid)) continue;
            nameField.SetValue(entry, name);
            arr.SetValue(entry, i);
        }
        prop.SetValue(controller, arr);
    }

    static void EnsureFolder(string path)
    {
        if (AssetDatabase.IsValidFolder(path)) return;
        int cut = path.LastIndexOf('/');
        AssetDatabase.CreateFolder(path.Substring(0, cut), path.Substring(cut + 1));
    }
}
#endif
