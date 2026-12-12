using UnityEngine;
using UnityEngine.UI;

public sealed class IntroCutsceneView : MonoBehaviour
{
    public const string ObjectName = "IntroCutsceneView";
    RawImage wreck;
    float startTime;
    Camera cabCamera;
    RenderTexture cabImage;
    DeliveryWreck cab;
    bool triedCabShot;
    AudioSource hinge;
    bool heardHinge;

    static IntroCutsceneView instance;

    Canvas canvas;
    Text banner;
    Text line;
    Text hint;

    /// <summary>The intro run this view drives (<see cref="IntroCutscene.Starts"/> at Begin).</summary>
    int ownStart = -1;

    /// <summary>Starts the intro for a new campaign and shows the overlay. False when it does not run.</summary>
    public static bool Begin(bool resumedFromSave)
    {
        if (!IntroCutscene.TryStartNewCampaign(Time.unscaledTime, resumedFromSave)) return false;
        var view = Ensure();
        view.ownStart = IntroCutscene.Starts;
        view.startTime = Time.unscaledTime;
        view.heardHinge = false;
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
        wreck = new GameObject("DeliveryVan", typeof(RectTransform), typeof(RawImage)).GetComponent<RawImage>();
        wreck.transform.SetParent(canvasGo.transform, false);
        Stretch(wreck.rectTransform, Vector2.zero, Vector2.one);
        wreck.texture = Resources.Load<Texture2D>("CampaignWreck");
        wreck.raycastTarget = false;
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
        hinge = gameObject.AddComponent<AudioSource>();
        SloplikeAudioMix.Route(hinge, AudioBus.Sfx);
        hinge.playOnAwake = false;
        hinge.clip = Resources.Load<AudioClip>("VanHinge");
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
            var hero = HeroLocator.Solo();
            if (hero && hero.TryGetComponent<StoryDirector>(out var story))
                story.Toast(IntroText.Get("intro.handoff"));
            Destroy(gameObject);
            return;
        }
        if (!canvas.enabled) canvas.enabled = true;
        banner.text = IntroCutscene.BannerText;
        line.text = IntroCutscene.CurrentLine;
        hint.text = IntroText.Get("intro.skip");
        float elapsed = Time.unscaledTime - startTime;
        if (!heardHinge && elapsed >= 4f)
        {
            heardHinge = true;
            hinge.volume = DiabloAudio.SfxGain;
            if (!DiabloAudio.MutePlayback && hinge.clip) hinge.Play();
        }
        if (IntroCutscene.BeatIndex >= 3 && !triedCabShot)
        {
            triedCabShot = true;
            if (SystemInfo.graphicsDeviceType != UnityEngine.Rendering.GraphicsDeviceType.Null)
                BeginCabShot();
        }
        float fade = Mathf.Clamp01((elapsed - IntroCutscene.Beats.Length * IntroCutscene.BeatSeconds) / 2f);
        float light = elapsed > 1.32f && elapsed < 1.42f ? 0.75f : 1f;
        wreck.color = new Color(light, light, light, 1f - fade);
        if (fade > 0f)
        {
            banner.text = "";
            line.text = IntroText.Get("intro.handoff");
        }
        if (cabCamera && cab)
        {
            float pan = Mathf.SmoothStep(0f, 1f, (elapsed - 3 * IntroCutscene.BeatSeconds) / 5f);
            var position = Vector3.Lerp(new Vector3(-3.3f, 1.65f, 3.4f), new Vector3(-2.8f, 1.4f, -2.5f), pan);
            var target = Vector3.Lerp(new Vector3(0f, 1.1f, 0.6f), new Vector3(-0.55f, 1.2f, -1.25f), pan);
            cabCamera.transform.position = cab.transform.TransformPoint(position);
            cabCamera.transform.LookAt(cab.transform.TransformPoint(target));
            return;
        }
        float reveal = Mathf.SmoothStep(0f, 1f, (elapsed - 1.5f) / 5f);
        float cabPan = Mathf.SmoothStep(0f, 1f, (elapsed - 3 * IntroCutscene.BeatSeconds) / 5f);
        float width = Mathf.Lerp(Mathf.Lerp(0.52f, 1f, reveal), 0.62f, cabPan);
        float aspect = wreck.rectTransform.rect.width / Mathf.Max(1f, wreck.rectTransform.rect.height);
        float height = Mathf.Min(1f, width * 2f / aspect);
        width = height * aspect / 2f;
        float x = Mathf.Lerp(Mathf.Lerp(0.23f, 0.5f, reveal), 0.75f, cabPan);
        float y = Mathf.Lerp(0.76f, 0.5f, reveal);
        wreck.uvRect = new Rect(Mathf.Clamp(x - width / 2f, 0f, 1f - width),
            Mathf.Clamp(y - height / 2f, 0f, 1f - height), width, height);
    }

    void BeginCabShot()
    {
        cab = Object.FindFirstObjectByType<DeliveryWreck>();
        if (!cab || !Camera.main) return;
        var go = new GameObject("Cab camera");
        go.SetActive(false);
        go.transform.SetParent(transform, false);
        cabCamera = go.AddComponent<Camera>();
        cabCamera.CopyFrom(Camera.main);
        cabCamera.orthographic = false;
        cabCamera.fieldOfView = 42f;
        cabCamera.nearClipPlane = 0.08f;
        int width = Mathf.Clamp(Screen.width, 320, 1920);
        int height = Mathf.Max(1, Mathf.RoundToInt(width * Screen.height / (float)Mathf.Max(1, Screen.width)));
        cabImage = new RenderTexture(width, height, 24);
        cabCamera.targetTexture = cabImage;
        wreck.texture = cabImage;
        wreck.uvRect = new Rect(0f, 0f, 1f, 1f);
        go.SetActive(true);
    }

    void OnDestroy()
    {
        if (cabCamera) cabCamera.targetTexture = null;
        if (cabImage)
        {
            cabImage.Release();
            Destroy(cabImage);
        }
        if (instance == this) instance = null;
    }
}
