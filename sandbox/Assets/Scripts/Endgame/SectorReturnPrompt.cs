using System.Linq;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

/// <summary>
/// "Back to Lantern Hold" button of the sector loot phase (sloplike-run-review-polish K4).
/// The host shows it in the sector HUD; a client in the arena gets this small prompt
/// with the group's readiness from the host's vote broadcast.
/// </summary>
public sealed class SectorReturnPrompt : MonoBehaviour
{
    public const string ButtonName = "SectorReturnButton";
    public const string CanvasName = "SectorReturnPromptCanvas";

    static SectorReturnPrompt client;
    Button button;
    Text status;

    /// <summary>The return button, anchored below the sector HUD panel.</summary>
    public static Button BuildButton(Transform canvas, UnityAction onClick)
    {
        var b = HudChrome.MenuButton(canvas, ButtonName, Loc.T("sector.hud.returnbutton"), MenuButtonKind.Primary, onClick, 16, 40f);
        var r = b.GetComponent<RectTransform>();
        r.anchorMin = r.anchorMax = new Vector2(0.5f, 1f);
        r.pivot = new Vector2(0.5f, 1f);
        r.sizeDelta = new Vector2(300f, 40f);
        r.anchoredPosition = new Vector2(0f, -122f);
        b.gameObject.SetActive(false);
        return b;
    }

    /// <summary>Client: show or update the vote; members outside the vote see nothing.</summary>
    public static void ShowClient(ulong[] members, ulong[] ready, bool leaving, ulong self)
    {
        if (members == null || !members.Contains(self)) { HideClient(); return; }
        if (client == null)
        {
            var go = new GameObject(CanvasName, typeof(RectTransform));
            DiabloUIFactory.ConfigureOverlayCanvas(go, 12, raycaster: true);
            client = go.AddComponent<SectorReturnPrompt>();
            var panel = HudChrome.MenuPanel(go.transform, "SectorPanel", new Vector2(420f, 64f));
            panel.anchorMin = panel.anchorMax = new Vector2(0.5f, 1f);
            panel.pivot = new Vector2(0.5f, 1f);
            panel.anchoredPosition = new Vector2(0f, -18f);
            client.status = HudChrome.Body(panel, "Line", "", 16, DiabloPalette.Parchment, TextAnchor.MiddleCenter);
            HudChrome.TopLeft(client.status.rectTransform, 0f, 20f, 420f, 24f);
            client.button = BuildButton(go.transform, () => SectorRun.RequestReturnLocal());
        }
        int readyCount = ready?.Length ?? 0;
        client.status.text = leaving ? Loc.T("sector.hud.cleared") : Loc.F("sector.hud.ready", readyCount, members.Length);
        client.button.gameObject.SetActive(!leaving);
        client.button.interactable = ready == null || !ready.Contains(self);
    }

    public static void HideClient()
    {
        if (client != null) Destroy(client.gameObject);
        client = null;
    }

    /// <summary>Client prompt, null when none is shown (test seam).</summary>
    public static SectorReturnPrompt Client => client;
    public Text Status => status;
    public Button Button => button;
}
