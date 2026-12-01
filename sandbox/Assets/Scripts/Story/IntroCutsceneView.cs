using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// sloplike-intro-cutscene K2/K4: screen side of <see cref="IntroCutscene"/>.
/// A new campaign (<see cref="ClassSelectUI"/> new hero, never Continue)
/// calls <see cref="Begin"/>; this overlay ticks the beat clock, draws
/// letterbox bars, the banner, the narrated line and the skip hint, and
/// stages the three brainrot creatures in front of the camera while the
/// screens beat (2) runs. The logic stays headless in IntroCutscene.
/// </summary>
public sealed class IntroCutsceneView : MonoBehaviour
{
    public const string ObjectName = "IntroCutsceneView";
    /// <summary>Beat that shows the brainrot screens (0-based).</summary>
    public const int CreatureBeat = 1;

    static IntroCutsceneView instance;

    Canvas canvas;
    Text banner;
    Text line;
    Text hint;
    readonly List<GameObject> creatures = new List<GameObject>();
    /// <summary>The intro run this view drives (<see cref="IntroCutscene.Starts"/> at Begin).</summary>
    int ownStart = -1;

    /// <summary>Creatures standing right now (test/shot seam).</summary>
    public int CreatureCount => creatures.Count;

    /// <summary>Starts the intro for a new campaign and shows the overlay. False when it does not run.</summary>
    public static bool Begin(bool resumedFromSave)
    {
        if (!IntroCutscene.TryStartNewCampaign(Time.unscaledTime, resumedFromSave)) return false;
        Ensure().ownStart = IntroCutscene.Starts;
        Debug.Log("[Intro] new campaign intro started.");
        return true;
    }

    public static IntroCutsceneView Ensure()
    {
        if (instance != null) return instance;
        var go = new GameObject(ObjectName);
        DontDestroyOnLoad(go);
        instance = go.AddComponent<IntroCutsceneView>();
        return instance;
    }

    void Awake() => Build();

    void Build()
    {
        var canvasGo = new GameObject("IntroCanvas");
        canvasGo.transform.SetParent(transform, false);
        canvas = DiabloUIFactory.ConfigureOverlayCanvas(canvasGo, sortingOrder: 60, raycaster: false);
        Bar(canvasGo.transform, "IntroBarTop", new Vector2(0f, 0.84f), new Vector2(1f, 1f));
        Bar(canvasGo.transform, "IntroBarBottom", new Vector2(0f, 0f), new Vector2(1f, 0.2f));
        banner = DiabloUIFactory.MakeText(canvasGo.transform, "IntroBanner", "", 30, DiabloPalette.TrimGold,
            TextAnchor.MiddleCenter, font: DiabloUIFactory.DisplayFont);
        Stretch(banner.rectTransform, new Vector2(0.1f, 0.86f), new Vector2(0.9f, 0.98f));
        line = DiabloUIFactory.MakeText(canvasGo.transform, "IntroLine", "", 22, DiabloPalette.Parchment,
            TextAnchor.MiddleCenter, font: DiabloUIFactory.BodyFont);
        Stretch(line.rectTransform, new Vector2(0.12f, 0.05f), new Vector2(0.88f, 0.18f));
        hint = DiabloUIFactory.MakeText(canvasGo.transform, "IntroSkip", "", 14, DiabloPalette.ParchmentDim,
            TextAnchor.LowerRight, font: DiabloUIFactory.BodyFont);
        Stretch(hint.rectTransform, new Vector2(0.6f, 0.005f), new Vector2(0.99f, 0.05f));
        canvas.enabled = false;
    }

    static void Bar(Transform parent, string name, Vector2 min, Vector2 max)
    {
        var go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        var img = go.AddComponent<Image>();
        img.color = new Color(0f, 0f, 0f, 0.92f);
        img.raycastTarget = false;
        Stretch(go.GetComponent<RectTransform>(), min, max);
    }

    static void Stretch(RectTransform rt, Vector2 min, Vector2 max)
    {
        rt.anchorMin = min;
        rt.anchorMax = max;
        rt.offsetMin = rt.offsetMax = Vector2.zero;
    }

    void Update()
    {
        // Only the run this view started: once it ends (or someone else started
        // one, e.g. a headless caller with its own clock) the overlay goes away.
        if (!IntroCutscene.Active || IntroCutscene.Starts != ownStart)
        {
            Destroy(gameObject);
            return;
        }
        IntroCutscene.Tick(Time.unscaledTime);
        if (!IntroCutscene.Active)
        {
            Destroy(gameObject);
            return;
        }
        if (!canvas.enabled) canvas.enabled = true;
        banner.text = IntroCutscene.BannerText;
        line.text = IntroCutscene.CurrentLine;
        hint.text = IntroText.Get("intro.skip");
        if (IntroCutscene.BeatIndex == CreatureBeat) StageCreatures();
        else ClearCreatures();
    }

    /// <summary>The three creatures side by side 7 m in front of the camera, facing it.</summary>
    void StageCreatures()
    {
        if (creatures.Count > 0) return;
        var cam = Camera.main;
        if (cam == null) return;
        var fwd = cam.transform.forward;
        fwd.y = 0f;
        if (fwd.sqrMagnitude < 0.01f) fwd = Vector3.forward;
        fwd.Normalize();
        var right = Vector3.Cross(Vector3.up, fwd);
        var hero = HeroLocator.Solo();
        var center = (hero != null ? hero.position : cam.transform.position + fwd * 10f) + fwd * 3f;
        center.y = hero != null ? hero.position.y - 1f : 0f;
        for (int i = 0; i < BrainrotCreatures.All.Length; i++)
        {
            var c = BrainrotCreatures.Spawn(BrainrotCreatures.All[i].id, center + right * ((i - 1) * 2.6f));
            if (c == null) continue;
            c.transform.rotation = Quaternion.LookRotation(-fwd);
            foreach (var col in c.GetComponentsInChildren<Collider>()) Destroy(col);
            creatures.Add(c);
        }
    }

    void ClearCreatures()
    {
        if (creatures.Count == 0) return;
        foreach (var c in creatures) if (c != null) Destroy(c);
        creatures.Clear();
    }

    void OnDestroy()
    {
        ClearCreatures();
        if (instance == this) instance = null;
    }
}
