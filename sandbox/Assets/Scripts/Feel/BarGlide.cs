using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// sloplike-feel-polish D3/D4: a bar's shown value glides to its target in
/// <see cref="GlideSeconds"/> (OutCubic) instead of snapping. A drop leaves a chip at the old
/// value that holds <see cref="ChipHoldSeconds"/>, then drains onto the bar in
/// <see cref="ChipDrainSeconds"/>, so the player reads how much a hit took. Plain state, ticked
/// by the owning HUD (EditMode-testable).
/// </summary>
public sealed class BarGlide
{
    public const float GlideSeconds = 0.3f;
    public const float ChipHoldSeconds = 0.35f;
    public const float ChipDrainSeconds = 0.45f;

    float from, target, glideAge = GlideSeconds;
    float chipFrom, chipAge;
    bool chipping;

    public float Shown { get; private set; }
    public float Chip { get; private set; }

    /// <summary>Jump without animation (new target, first frame, respawn).</summary>
    public void Snap(float value)
    {
        from = target = Shown = Chip = Mathf.Clamp01(value);
        glideAge = GlideSeconds;
        chipping = false;
    }

    /// <summary>Advance by <paramref name="dt"/> toward <paramref name="value"/>.</summary>
    public void Tick(float value, float dt)
    {
        value = Mathf.Clamp01(value);
        if (!Mathf.Approximately(value, target))
        {
            if (value < Shown && !chipping)
            {
                chipping = true;
                chipFrom = Mathf.Max(Chip, Shown);
                chipAge = 0f;
            }
            else if (value < Shown) // a new hit while the chip shows: hold again from where it is
            {
                chipFrom = Chip;
                chipAge = 0f;
            }
            from = Shown;
            target = value;
            glideAge = 0f;
        }
        glideAge += dt;
        Shown = Mathf.Lerp(from, target, Ease.OutCubic(glideAge / GlideSeconds));

        if (chipping)
        {
            chipAge += dt;
            float drain = Mathf.Clamp01((chipAge - ChipHoldSeconds) / ChipDrainSeconds);
            Chip = Mathf.Lerp(chipFrom, Shown, Ease.OutCubic(drain));
            if (drain >= 1f) chipping = false;
        }
        if (!chipping || Chip < Shown) Chip = Shown;
    }

    /// <summary>
    /// Ghost image behind <paramref name="fill"/>: same sprite and fill method, pale
    /// <paramref name="color"/>, drawn first so the live fill covers it.
    /// </summary>
    public static Image MakeChip(Image fill, Color color)
    {
        var go = new GameObject(fill.gameObject.name + "Chip", typeof(RectTransform));
        go.transform.SetParent(fill.transform.parent, false);
        go.transform.SetSiblingIndex(fill.transform.GetSiblingIndex());
        var chip = go.AddComponent<Image>();
        chip.sprite = fill.sprite;
        chip.type = Image.Type.Filled;
        chip.fillMethod = fill.fillMethod;
        chip.fillOrigin = fill.fillOrigin;
        chip.preserveAspect = fill.preserveAspect;
        chip.color = color;
        chip.raycastTarget = false;
        var src = fill.rectTransform;
        var r = chip.rectTransform;
        r.anchorMin = src.anchorMin; r.anchorMax = src.anchorMax; r.pivot = src.pivot;
        r.offsetMin = src.offsetMin; r.offsetMax = src.offsetMax;
        r.anchoredPosition = src.anchoredPosition; r.sizeDelta = src.sizeDelta;
        chip.fillAmount = fill.fillAmount;
        return chip;
    }
}

/// <summary>Scale pop 1 → <see cref="Peak"/> → 1 in <see cref="Seconds"/> (sloplike-feel-polish D3).</summary>
public sealed class FeelPop : MonoBehaviour
{
    public const float Peak = 1.25f;
    public const float Seconds = 0.15f;

    float started = -1f;
    Vector3 baseScale = Vector3.one;

    public static void On(Transform t)
    {
        if (t == null || !Application.isPlaying) return;
        var pop = t.GetComponent<FeelPop>();
        if (pop == null) pop = t.gameObject.AddComponent<FeelPop>();
        if (pop.started < 0f) pop.baseScale = t.localScale;
        pop.started = Time.unscaledTime;
    }

    void Update()
    {
        if (started < 0f) return;
        float t = (Time.unscaledTime - started) / Seconds;
        if (t >= 1f)
        {
            transform.localScale = baseScale;
            started = -1f;
            return;
        }
        transform.localScale = baseScale * (1f + (Peak - 1f) * Mathf.Sin(t * Mathf.PI));
    }
}
