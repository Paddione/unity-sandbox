using System;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// sloplike-ui-tooltips: one helper for every surface that gains a hover
/// tooltip. Makes the target graphic raycastable (the AttrTile precedent:
/// HUD images stay raycast-free until they become hover targets) and binds
/// the shared <see cref="HoverInfoSource"/>. The host owns the overlay
/// canvas: the hero in gameplay, the panel root in menu-only contexts —
/// both pass the remote-mirror guard, which only rejects hero mirrors.
/// </summary>
public static class TooltipWiring
{
    public static HoverInfoSource Bind(GameObject target, GameObject host,
        Func<(string title, string meta, string body, string hint)> provider, Image tint = null)
    {
        var graphic = target.GetComponent<Graphic>();
        if (graphic != null) graphic.raycastTarget = true; // hover target (AttrTile precedent)
        var hover = target.GetComponent<HoverInfoSource>();
        if (hover == null) hover = target.AddComponent<HoverInfoSource>();
        hover.Bind(host, provider, tint);
        return hover;
    }
}
