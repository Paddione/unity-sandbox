using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// sloplike-feel-polish: screen-space layer for event feedback the world can't carry. A full-screen
/// tint that fades out (fade from black on travel, red veil on death, gold glow on quests,
/// rarity edge on rare drops) and an area banner (display font, OutBack overshoot, hold, fade).
/// Runs on unscaled time so pause and hit stop never freeze it. Counters are test seams.
/// </summary>
public sealed class FeelHud : MonoBehaviour
{
    public const float BannerInSeconds = 0.35f;
    public const float BannerHoldSeconds = 1.6f;
    public const float BannerOutSeconds = 0.4f;

    public static int Flashes;
    public static int Banners;

    static FeelHud instance;

    Image tint;
    Text banner;
    Color tintColor;
    float tintPeak, tintStart, tintSeconds;
    float bannerStart = -100f;

    /// <summary>Current tint alpha (test seam).</summary>
    public static float TintAlpha => instance != null && instance.tint != null && instance.tint.enabled ? instance.tint.color.a : 0f;
    /// <summary>Current banner scale, 0 when hidden (test seam).</summary>
    public static float BannerScale => instance != null && instance.banner != null && instance.banner.enabled
        ? instance.banner.rectTransform.localScale.x : 0f;
    public static string BannerText => instance != null && instance.banner != null ? instance.banner.text : null;

    static FeelHud Ensure()
    {
        if (instance != null) return instance;
        var go = new GameObject("FeelHud");
        DontDestroyOnLoad(go);
        instance = go.AddComponent<FeelHud>();
        instance.Build();
        return instance;
    }

    void Build()
    {
        var canvas = gameObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 90; // over the HUD, under menus and the cursor
        var scaler = gameObject.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;

        var tintGo = new GameObject("FeelTint", typeof(RectTransform));
        tintGo.transform.SetParent(transform, false);
        tint = tintGo.AddComponent<Image>();
        tint.raycastTarget = false;
        tint.enabled = false;
        var tr = tint.rectTransform;
        tr.anchorMin = Vector2.zero; tr.anchorMax = Vector2.one;
        tr.offsetMin = tr.offsetMax = Vector2.zero;

        banner = DiabloUIFactory.MakeText(transform, "FeelBanner", "", 54, DiabloPalette.GoldBright,
            TextAnchor.MiddleCenter, font: DiabloUIFactory.DisplayFont);
        banner.horizontalOverflow = HorizontalWrapMode.Overflow;
        banner.raycastTarget = false;
        var br = banner.rectTransform;
        br.anchorMin = br.anchorMax = br.pivot = new Vector2(0.5f, 0.72f);
        br.sizeDelta = new Vector2(1200f, 90f);
        banner.enabled = false;
    }

    /// <summary>Full-screen <paramref name="color"/> at <paramref name="peak"/> alpha, fading out over <paramref name="seconds"/>.</summary>
    public static void Flash(Color color, float peak, float seconds)
    {
        if (!Application.isPlaying) return;
        var hud = Ensure();
        // A stronger tint (fade from black) is never cut short by a weaker one.
        if (hud.tint.enabled && hud.CurrentTint() > peak) return;
        hud.tintColor = color;
        hud.tintPeak = Mathf.Clamp01(peak);
        hud.tintStart = Time.unscaledTime;
        hud.tintSeconds = Mathf.Max(0.05f, seconds);
        hud.tint.enabled = true;
        hud.ApplyTint();
        Flashes++;
    }

    /// <summary>Area or event title over the playfield.</summary>
    public static void Banner(string title)
    {
        if (!Application.isPlaying || string.IsNullOrEmpty(title)) return;
        var hud = Ensure();
        hud.banner.text = title.ToUpperInvariant();
        hud.banner.enabled = true;
        hud.bannerStart = Time.unscaledTime;
        hud.ApplyBanner();
        Banners++;
    }

    float CurrentTint()
    {
        float t = (Time.unscaledTime - tintStart) / tintSeconds;
        return tintPeak * (1f - Ease.InQuad(Mathf.Clamp01(t)));
    }

    void ApplyTint()
    {
        float t = (Time.unscaledTime - tintStart) / tintSeconds;
        if (t >= 1f)
        {
            tint.enabled = false;
            return;
        }
        var c = tintColor;
        c.a = CurrentTint();
        tint.color = c;
    }

    void ApplyBanner()
    {
        float age = Time.unscaledTime - bannerStart;
        float total = BannerInSeconds + BannerHoldSeconds + BannerOutSeconds;
        if (age >= total)
        {
            banner.enabled = false;
            return;
        }
        float scale = 1f, alpha = 1f;
        if (age < BannerInSeconds) scale = Ease.OutBack(age / BannerInSeconds);
        else if (age > BannerInSeconds + BannerHoldSeconds)
            alpha = 1f - (age - BannerInSeconds - BannerHoldSeconds) / BannerOutSeconds;
        banner.rectTransform.localScale = Vector3.one * Mathf.Max(0.01f, scale);
        var c = banner.color;
        c.a = Mathf.Clamp01(alpha);
        banner.color = c;
    }

    void Update()
    {
        if (tint != null && tint.enabled) ApplyTint();
        if (banner != null && banner.enabled) ApplyBanner();
    }

    void OnDestroy()
    {
        if (instance == this) instance = null;
    }

    public static void ResetRun()
    {
        Flashes = 0;
        Banners = 0;
    }
}

/// <summary>Shared easing curves (t in 0..1).</summary>
public static class Ease
{
    public static float OutCubic(float t) => 1f - Mathf.Pow(1f - Mathf.Clamp01(t), 3f);
    public static float InQuad(float t) => t * t;

    /// <summary>Overshoots to ~1.1 and settles on 1.</summary>
    public static float OutBack(float t)
    {
        const float c1 = 1.70158f, c3 = c1 + 1f;
        t = Mathf.Clamp01(t);
        return 1f + c3 * Mathf.Pow(t - 1f, 3f) + c1 * Mathf.Pow(t - 1f, 2f);
    }
}
