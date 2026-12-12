using UnityEngine;

/// <summary>
/// sloplike-look-scorecard perf attribution: switches parts of the post stack at runtime so
/// <c>-look-bench</c> (DiabloShotCheck) can alternate them inside one process, where external GPU
/// load drifts equally over both states. <c>-grade-probe-off|-grade-probe-nobloom</c> applies one
/// state for a whole run. URP types are reached by reflection (no URP reference in
/// Sandbox.Runtime), like <see cref="ZoneAtmosphere"/>.
/// </summary>
public static class LookPerfProbe
{
    public const string Prefix = "-grade-probe-";

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Apply()
    {
        string mode = ModeFrom(System.Environment.GetCommandLineArgs());
        if (mode == null) return;
        if (mode == "off") SetPost(false);
        else if (mode == "nobloom") SetBloom(false);
        Debug.Log("[LookPerfProbe] " + mode);
    }

    /// <summary>Camera post-processing on or off (main camera's URP camera data).</summary>
    public static void SetPost(bool on)
    {
        try
        {
            var cam = Camera.main;
            var data = cam != null ? cam.GetComponent("UniversalAdditionalCameraData") : null;
            data?.GetType().GetProperty("renderPostProcessing")?.SetValue(data, on, null);
        }
        catch (System.Exception e) { Debug.LogWarning("[LookPerfProbe] post: " + e.Message); }
    }

    /// <summary>Bloom override of the grade volume on or off.</summary>
    public static void SetBloom(bool on)
    {
        try
        {
            var host = GameObject.Find(ZoneAtmosphere.VolumeObjectName);
            var volume = host != null ? host.GetComponent("Volume") : null;
            var profile = volume?.GetType().GetProperty("profile")?.GetValue(volume, null);
            var comps = profile?.GetType().GetProperty("components")?.GetValue(profile, null) as System.Collections.IList;
            if (comps == null) return;
            foreach (var c in comps)
                if (c != null && c.GetType().Name == "Bloom") c.GetType().GetField("active")?.SetValue(c, on);
        }
        catch (System.Exception e) { Debug.LogWarning("[LookPerfProbe] bloom: " + e.Message); }
    }

    /// <summary>The probe mode of the first <see cref="Prefix"/> flag, or null.</summary>
    public static string ModeFrom(string[] args)
    {
        if (args == null) return null;
        foreach (var a in args)
            if (a != null && a.StartsWith(Prefix) && a.Length > Prefix.Length) return a.Substring(Prefix.Length);
        return null;
    }
}
