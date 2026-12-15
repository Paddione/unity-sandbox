using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>Hands drags on the preview image to its <see cref="HeroPreviewView"/>.</summary>
public sealed class HeroPreviewDrag : MonoBehaviour, IDragHandler
{
    public HeroPreviewView view;
    public void OnDrag(PointerEventData e) { if (view != null) view.OnDrag(e); }
}
