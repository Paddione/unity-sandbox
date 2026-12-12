using UnityEngine;

/// <summary>Ticks <see cref="SloplikeAudioMix"/> once per frame on unscaled time (pause and
/// hit-stop must not freeze the duck). Created on the first routed source.</summary>
public sealed class SloplikeAudioMixDriver : MonoBehaviour
{
    static SloplikeAudioMixDriver instance;

    public static void Ensure()
    {
        if (instance != null) return;
        var go = new GameObject("SloplikeAudioMix");
        DontDestroyOnLoad(go);
        instance = go.AddComponent<SloplikeAudioMixDriver>();
        SloplikeAudioMix.ApplySettings();
    }

    void Update() => SloplikeAudioMix.Tick(Time.unscaledDeltaTime);

    void OnDestroy()
    {
        if (instance == this) instance = null;
    }
}
