using UnityEngine;

/// <summary>
/// S1 light: per-zone look that cross-fades on <c>ZoneGate</c> teleports.
/// Pure-C# grade data + blend math (headless-testable); the URP
/// <c>VolumeProfile</c> assets under <c>Settings/Volumes/</c> are generated
/// by <c>LightingBuilder</c> and mirror <see cref="ForZone"/>.
/// Wiring note: <c>ZoneGate.Teleport</c> is outside the S1 write-set, so the
/// call <c>ZoneAtmosphere.ShowZone(targetZone)</c> there (and the
/// <c>DiabloAmbience.ApplyZone</c> bed-volume hook) lands with the gate
/// edit follow-up; until then callers drive <c>ShowZone</c> directly.
/// </summary>
public sealed class ZoneAtmosphere : MonoBehaviour
{
    /// <summary>Cross-fade time for the zone grade (S1 acceptance).</summary>
    public const float BlendSeconds = 1.5f;

    /// <summary>Headless-testable grade: the knobs LightingBuilder bakes.</summary>
    [System.Serializable]
    public struct Grade
    {
        public float bloomIntensity;
        public float bloomThreshold;
        public float vignette;
        public float exposure;
        public float saturation;
        public float temperature;
        public float tint;
        /// <summary>Split toning (sloplike-look-scorecard light axis): cool shadows against a warm
        /// or zone-coloured key. Grey (0.5) is neutral; costs nothing extra, it bakes into the grading LUT.</summary>
        public Color splitShadows;
        public Color splitHighlights;

        public static Grade Lerp(Grade a, Grade b, float t)
        {
            t = Mathf.Clamp01(t);
            return new Grade
            {
                bloomIntensity = Mathf.Lerp(a.bloomIntensity, b.bloomIntensity, t),
                bloomThreshold = Mathf.Lerp(a.bloomThreshold, b.bloomThreshold, t),
                vignette = Mathf.Lerp(a.vignette, b.vignette, t),
                exposure = Mathf.Lerp(a.exposure, b.exposure, t),
                saturation = Mathf.Lerp(a.saturation, b.saturation, t),
                temperature = Mathf.Lerp(a.temperature, b.temperature, t),
                tint = Mathf.Lerp(a.tint, b.tint, t),
                splitShadows = Color.Lerp(a.splitShadows, b.splitShadows, t),
                splitHighlights = Color.Lerp(a.splitHighlights, b.splitHighlights, t),
            };
        }
    }

    /// <summary>Zone grade table (ActProgress zones; unknown zones fall back to town).</summary>
    public static Grade ForZone(int zone)
    {
        switch (zone)
        {
            case ActProgress.Ossuary: // Sunken Ossuary: near-dark, torch islands pop, vignette.
                return new Grade { bloomIntensity = 0.9f, bloomThreshold = 0.7f, vignette = 0.45f, exposure = -0.45f, saturation = -15f, temperature = -10f, tint = 5f,
                    splitShadows = new Color(0.30f, 0.40f, 0.62f), splitHighlights = new Color(0.62f, 0.66f, 0.70f) };
            case ActProgress.Kiln: // Cinder Kiln: hot ember dark (shares Ossuary mood, hotter tint).
                return new Grade { bloomIntensity = 1.0f, bloomThreshold = 0.65f, vignette = 0.5f, exposure = -0.35f, saturation = -5f, temperature = 15f, tint = 10f,
                    splitShadows = new Color(0.42f, 0.34f, 0.58f), splitHighlights = new Color(0.78f, 0.56f, 0.36f) };
            case ActProgress.Crucible: // Jensen's Crucible: dark server hall, green status glow, hot bloom.
                return new Grade { bloomIntensity = 1.3f, bloomThreshold = 0.7f, vignette = 0.45f, exposure = -0.2f, saturation = 5f, temperature = -10f, tint = -15f,
                    splitShadows = new Color(0.30f, 0.38f, 0.55f), splitHighlights = new Color(0.50f, 0.74f, 0.54f) };
            case ActProgress.Barrens: // Glass Barrens: pale cold glare, bright bloom off the glass, desaturated.
                return new Grade { bloomIntensity = 1.2f, bloomThreshold = 0.75f, vignette = 0.35f, exposure = 0.05f, saturation = -20f, temperature = -20f, tint = -5f,
                    splitShadows = new Color(0.32f, 0.50f, 0.54f), splitHighlights = new Color(0.70f, 0.62f, 0.48f) };
            default: // Lantern Hold / Ashen Fen town: warm 2700K lantern key-light, gentle bloom.
                return new Grade { bloomIntensity = 0.6f, bloomThreshold = 0.9f, vignette = 0.25f, exposure = 0.15f, saturation = 10f, temperature = 25f, tint = 5f,
                    splitShadows = new Color(0.34f, 0.44f, 0.60f), splitHighlights = new Color(0.76f, 0.60f, 0.40f) };
        }
    }

    /// <summary>Global grade volume the scene builder places (<c>LightingBuilder.InstallGradeVolume</c>).</summary>
    public const string VolumeObjectName = "ZoneGradeVolume";

    static ZoneAtmosphere instance;
    public static ZoneAtmosphere Instance => instance;

    Grade from;
    Grade to;
    float blendT = 1f;
    int zone = ActProgress.Town;

    /// <summary>Current zone (ActProgress id).</summary>
    public int Zone => zone;
    /// <summary>True while a cross-fade is running.</summary>
    public bool Blending => blendT < 1f;
    /// <summary>Current (possibly mid-blend) grade.</summary>
    public Grade Current => Grade.Lerp(from, to, BlendSeconds <= 0f ? 1f : blendT);

    public static ZoneAtmosphere Ensure()
    {
        var host = GameObject.Find(VolumeObjectName);
        // A volume-less host from before the scene loaded cannot show anything: move to the volume.
        if (instance != null && host != null && instance.gameObject != host && instance.GetComponent("Volume") == null)
        {
            var stale = instance;
            instance = null;
            if (Application.isPlaying) Destroy(stale.gameObject); else DestroyImmediate(stale.gameObject);
        }
        if (instance == null)
        {
            GameObject go = host;
            if (go == null)
            {
                go = new GameObject("ZoneAtmosphere");
                if (Application.isPlaying) DontDestroyOnLoad(go);
            }
            instance = go.GetComponent<ZoneAtmosphere>();
            if (instance == null) instance = go.AddComponent<ZoneAtmosphere>();
            instance.from = instance.to = ForZone(instance.zone);
        }
        return instance;
    }

    /// <summary>Start the 1.5 s cross-fade to the zone grade (headless-callable).</summary>
    public void ShowZone(int next)
    {
        from = Current;
        to = ForZone(next);
        zone = next;
        blendT = 0f;
        if (from.Equals(to)) blendT = 1f;
    }

    /// <summary>Advance the blend; returns true while blending. Headless-callable.</summary>
    public bool Tick(float dt)
    {
        if (blendT >= 1f) return false;
        blendT = Mathf.Min(1f, blendT + dt / BlendSeconds);
        Apply(Current);
        return blendT < 1f;
    }

    void Update() => Tick(Time.deltaTime);

    /// <summary>Push the grade into the scene volume (guarded: no volume = no-op, stays headless-safe.
    /// URP types via reflection (no compile-time URP asm dependency in Sandbox.Runtime).</summary>
    void Apply(Grade g)
    {
        var volume = GetComponent("Volume") as Behaviour;
        if (volume == null) return;
        try
        {
            var profileProp = volume.GetType().GetProperty("profile");
            var profile = profileProp != null ? profileProp.GetValue(volume, null) : null;
            if (profile == null) return;
            var tryGet = profile.GetType().GetMethods();
            foreach (var kv in new System.Collections.Generic.KeyValuePair<string, System.Action<object>>[]
            {
                new System.Collections.Generic.KeyValuePair<string, System.Action<object>>("Bloom", c => {
                    SetParam(c, "intensity", g.bloomIntensity); SetParam(c, "threshold", g.bloomThreshold); }),
                new System.Collections.Generic.KeyValuePair<string, System.Action<object>>("Vignette", c => {
                    SetParam(c, "intensity", g.vignette); }),
                new System.Collections.Generic.KeyValuePair<string, System.Action<object>>("ColorAdjustments", c => {
                    SetParam(c, "postExposure", g.exposure); SetParam(c, "saturation", g.saturation); }),
                new System.Collections.Generic.KeyValuePair<string, System.Action<object>>("WhiteBalance", c => {
                    SetParam(c, "temperature", g.temperature); SetParam(c, "tint", g.tint); }),
                new System.Collections.Generic.KeyValuePair<string, System.Action<object>>("SplitToning", c => {
                    SetParam(c, "shadows", g.splitShadows); SetParam(c, "highlights", g.splitHighlights); }),
            })
            {
                var comp = FindVolumeComponent(profile, kv.Key);
                if (comp != null) kv.Value(comp);
            }
        }
        catch { }
    }

    static object FindVolumeComponent(object profile, string shortName)
    {
        try
        {
            var tryGetMethods = profile.GetType().GetMethod("TryGet", new System.Type[0]);
            // Generic TryGet<T>(out T) needs type; fall back to components list.
            var compsProp = profile.GetType().GetProperty("components");
            var comps = compsProp != null ? compsProp.GetValue(profile, null) as System.Collections.IList : null;
            if (comps == null) return null;
            foreach (var c in comps)
                if (c != null && c.GetType().Name == shortName) return c;
        }
        catch { }
        return null;
    }

    static void SetParam<T>(object component, string field, T value)
    {
        try
        {
            var f = component.GetType().GetField(field);
            var param = f != null ? f.GetValue(component) : null;
            if (param == null) return;
            var m = param.GetType().GetMethod("Override", new System.Type[] { typeof(T) });
            if (m != null) m.Invoke(param, new object[] { value });
        }
        catch { }
    }

    void OnDestroy()
    {
        if (instance == this) instance = null;
    }
}
