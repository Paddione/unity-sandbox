using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Boss title card (sloplike-boss-intro-spektakel): at the freeze frame of a boss
/// intro the painted name graphic slams in over a colour wash, with a white flash,
/// a slanted accent bar, screen shake and a witty subtitle. Phase-2 changes show a
/// short mini version at the top edge that never blocks input.
/// Static and headless-callable with explicit time, like <see cref="CutsceneDirector"/>.
/// Without the painted sprite (batchmode, missing Addressable) the name falls back
/// to Cinzel text inside the same card.
/// </summary>
public static class BossTitleCard
{
    /// <summary>Slam-in time of the name graphic.</summary>
    public const float SlamSeconds = 0.16f;
    /// <summary>Delay of the subtitle after the slam.</summary>
    public const float SubtitleDelay = 0.35f;
    /// <summary>Lifetime of the phase-2 mini card.</summary>
    public const float MiniSeconds = 1.4f;
    const float ShakeSeconds = 0.4f;
    const float FlashSeconds = 0.28f;

    /// <summary>Art keys, index-aligned with <see cref="CutsceneDirector.BossIntros"/>.</summary>
    public static readonly string[] Bosses = { "abbot", "musk", "glasswright", "thewes", "jensen" };

    /// <summary>Accent per boss, matching the splash colours of scripts/make_boss_titles.py.</summary>
    static readonly Color[] Accent =
    {
        new Color32(40, 190, 210, 255),
        new Color32(255, 96, 24, 255),
        new Color32(120, 200, 255, 255),
        new Color32(190, 80, 255, 255),
        new Color32(100, 200, 20, 255),
    };

    public static string SpriteAddress(int index, string lang) => $"BossTitles/{Bosses[index]}_{lang}";
    static readonly string[] SubtitleKeys =
    {
        "cutscene.title.abbot.sub", "cutscene.title.musk.sub", "cutscene.title.glasswright.sub",
        "cutscene.title.thewes.sub", "cutscene.title.jensen.sub",
    };
    public static string SubtitleKey(int index) => SubtitleKeys[index];

    /// <summary>Cards shown this run (test seam).</summary>
    public static int Shown { get; private set; }
    /// <summary>Test seam: skip the painted sprite and show the Cinzel fallback.</summary>
    public static bool ForceTextFallback { get; set; }
    public static bool Visible => root != null && root.activeSelf;
    public static bool Mini { get; private set; }
    /// <summary>True when the painted name sprite is on the card (not the text fallback).</summary>
    public static bool HasArt => Visible && art != null && art.enabled && art.sprite != null;
    public static Texture TitleTexture => HasArt ? art.sprite.texture : null;
    /// <summary>Fallback name text, or "" while the painted sprite shows.</summary>
    public static string NameText => Visible && nameText != null && nameText.enabled ? nameText.text : "";
    public static string Subtitle => Visible && subtitle != null && subtitle.enabled ? subtitle.text : "";
    /// <summary>Colour wash alpha (test seam for the freeze look).</summary>
    public static float WashAlpha => wash != null ? wash.color.a : 0f;

    static GameObject root;
    static RectTransform content, artRect, barRect;
    static Image wash, flash, bar, art;
    static Text nameText, subtitle;
    static float shownAt;
    static readonly System.Random shakeRng = new System.Random(7);

    public static void ShowFull(int index, float now) => Show(index, now, mini: false);
    public static void ShowMini(int index, float now) => Show(index, now, mini: true);

    static void Show(int index, float now, bool mini)
    {
        if (index < 0 || index >= Bosses.Length) return;
        Ensure();
        Mini = mini;
        shownAt = now;
        Shown++;
        var accent = Accent[index];

        Sprite sprite = null;
        string lang = Loc.Language == Loc.English ? Loc.English : Loc.German;
        if (!ForceTextFallback)
        try
        {
            if (!Res.TryGet(SpriteAddress(index, lang), out sprite))
                Res.TryGet(SpriteAddress(index, Loc.German), out sprite);
        }
        catch { sprite = null; }
        art.sprite = sprite;
        art.enabled = sprite != null;
        nameText.text = Loc.T(CutsceneDirector.BossIntros[index].bannerKey).ToUpperInvariant();
        nameText.color = Color.Lerp(accent, Color.white, 0.35f);
        nameText.enabled = sprite == null;

        subtitle.text = mini ? "" : Loc.T(SubtitleKey(index));
        subtitle.enabled = false;
        bar.color = new Color(0.05f, 0.04f, 0.04f, 0.92f);
        bar.gameObject.SetActive(!mini);
        wash.color = new Color(accent.r * 0.35f, accent.g * 0.35f, accent.b * 0.35f, 0f);
        wash.enabled = !mini;
        flash.enabled = !mini;

        if (mini)
        {
            SetAnchors(content, new Vector2(0.30f, 0.80f), new Vector2(0.70f, 0.98f));
        }
        else
        {
            SetAnchors(content, new Vector2(0.04f, 0.30f), new Vector2(0.70f, 0.80f));
        }
        root.SetActive(true);
        Tick(now);
    }

    /// <summary>Per-frame animation; also hides the mini card after <see cref="MiniSeconds"/>.</summary>
    public static void Tick(float now)
    {
        if (!Visible) return;
        float t = now - shownAt;
        if (Mini && t >= MiniSeconds) { Hide(); return; }

        // Slam: from 2.6x with a tilt down to 1x, a small overshoot, then settle.
        float k = Mathf.Clamp01(t / SlamSeconds);
        float scale = Mathf.Lerp(2.6f, 1f, 1f - (1f - k) * (1f - k));
        if (t > SlamSeconds) scale = 1f + 0.06f * Mathf.Exp(-(t - SlamSeconds) * 14f) * Mathf.Cos((t - SlamSeconds) * 40f);
        if (Mini) scale *= 0.85f;
        artRect.localScale = new Vector3(scale, scale, 1f);
        artRect.localRotation = Quaternion.Euler(0f, 0f, Mathf.Lerp(-9f, 0f, k));

        // Screen shake decays over ShakeSeconds once the name lands.
        float shake = t >= SlamSeconds && t < SlamSeconds + ShakeSeconds
            ? (1f - (t - SlamSeconds) / ShakeSeconds) * (Mini ? 6f : 18f) : 0f;
        content.anchoredPosition = new Vector2(
            ((float)shakeRng.NextDouble() * 2f - 1f) * shake, ((float)shakeRng.NextDouble() * 2f - 1f) * shake);

        if (Mini) return;
        // Freeze look: colour wash snaps in with the slam and settles.
        var w = wash.color;
        w.a = t < SlamSeconds ? 0f : Mathf.Lerp(0.55f, 0.32f, Mathf.Clamp01((t - SlamSeconds) / 0.6f));
        wash.color = w;
        var f = flash.color;
        f.a = t < SlamSeconds ? 0f : Mathf.Clamp01(1f - (t - SlamSeconds) / FlashSeconds) * 0.85f;
        flash.color = f;
        // Accent bar slides in from the left under the name.
        float bk = Mathf.Clamp01(t / 0.22f);
        barRect.anchoredPosition = new Vector2(Mathf.Lerp(-1400f, 0f, 1f - (1f - bk) * (1f - bk) * (1f - bk)), 0f);
        // Subtitle types on after the slam.
        bool sub = t >= SlamSeconds + SubtitleDelay;
        subtitle.enabled = sub;
        if (sub)
        {
            var rt = subtitle.rectTransform;
            float sk = Mathf.Clamp01((t - SlamSeconds - SubtitleDelay) / 0.2f);
            rt.anchoredPosition = new Vector2(Mathf.Lerp(80f, 0f, sk), 0f);
            var c = subtitle.color; c.a = sk; subtitle.color = c;
        }
    }

    public static void Hide()
    {
        if (root != null) root.SetActive(false);
        Mini = false;
    }

    /// <summary>Reset run state (scene load / headless tests).</summary>
    public static void ResetRun()
    {
        if (root != null) Object.DestroyImmediate(root);
        root = null;
        Mini = false;
        Shown = 0;
    }

    static void Ensure()
    {
        if (root != null) return;
        root = new GameObject("BossTitleCard");
        root.SetActive(false);
        var canvas = root.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 45; // above the letterbox (40)
        var scaler = root.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;

        wash = MakeImage(root.transform, "Wash", Vector2.zero, Vector2.one);
        content = new GameObject("Content", typeof(RectTransform)).GetComponent<RectTransform>();
        content.SetParent(root.transform, false);

        bar = MakeImage(content, "AccentBar", new Vector2(-0.05f, 0.08f), new Vector2(1.10f, 0.42f));
        barRect = bar.rectTransform;
        barRect.localRotation = Quaternion.Euler(0f, 0f, 4f);
        var edge = MakeImage(barRect, "Edge", new Vector2(0f, 0.86f), new Vector2(1f, 1f));
        edge.color = new Color(1f, 0.85f, 0.25f, 0.95f);

        art = MakeImage(content, "TitleArt", new Vector2(0f, 0.18f), new Vector2(1f, 1f));
        art.preserveAspect = true;
        artRect = art.rectTransform;
        nameText = DiabloUIFactory.MakeText(artRect, "TitleFallback", "", 92, Color.white,
            TextAnchor.MiddleCenter, shadow: true, richText: false, font: DiabloUIFactory.DisplayFont);
        Stretch(nameText.rectTransform);
        nameText.resizeTextForBestFit = true;
        nameText.resizeTextMinSize = 24;
        nameText.resizeTextMaxSize = 110;
        var outline = nameText.gameObject.AddComponent<Outline>();
        outline.effectColor = Color.black;
        outline.effectDistance = new Vector2(4f, -4f);

        subtitle = DiabloUIFactory.MakeText(content, "Subtitle", "", 40, Color.white,
            TextAnchor.MiddleLeft, shadow: true, richText: false);
        SetAnchors(subtitle.rectTransform, new Vector2(0.08f, 0.05f), new Vector2(1.05f, 0.30f));
        subtitle.fontStyle = FontStyle.BoldAndItalic;
        subtitle.resizeTextForBestFit = true;
        subtitle.resizeTextMinSize = 16;
        subtitle.resizeTextMaxSize = 44;

        flash = MakeImage(root.transform, "Flash", Vector2.zero, Vector2.one);
        flash.color = new Color(1f, 1f, 1f, 0f);
    }

    static Image MakeImage(Transform parent, string name, Vector2 min, Vector2 max)
    {
        var go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        var img = go.AddComponent<Image>();
        img.raycastTarget = false;
        SetAnchors(img.rectTransform, min, max);
        return img;
    }

    static void SetAnchors(RectTransform rt, Vector2 min, Vector2 max)
    {
        rt.anchorMin = min;
        rt.anchorMax = max;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
    }

    static void Stretch(RectTransform rt) => SetAnchors(rt, Vector2.zero, Vector2.one);
}
