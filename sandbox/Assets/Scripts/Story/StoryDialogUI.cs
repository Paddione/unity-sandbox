using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

/// <summary>
/// Bottom dialog window (sloplike-deutsch-story S4): one catalog line at a
/// time, speaker name above it, click/space advances, closing on the last line
/// books the talk via <see cref="StoryDirector.BookTalk"/>. No booking when
/// the window is closed early, so scripts simply replay.
/// Co-op (sloplike-group-quest-map): the speaker's window publishes every
/// line (<see cref="StoryDialogShare"/>); the other players see it as a
/// listener window with the same voice, which never blocks movement or books
/// anything and can be hidden. A player's own talk replaces a shared one.
/// </summary>
public sealed class StoryDialogUI : MonoBehaviour
{
    public static bool AnyOpen { get; private set; }
    /// <summary>True while some listener window shows another hero's talk.</summary>
    public static bool AnyShared { get; private set; }
    public bool IsOpen { get; private set; }
    /// <summary>Listener window: showing another hero's talk.</summary>
    public bool IsShared { get; private set; }
    /// <summary>Line on display (index into the visible lines).</summary>
    public int LineIndex => index;

    Canvas canvas;
    const float PanelWidth = 1100f, PanelHeight = 230f, PanelBottom = 200f, TextLeft = 142f;

    Text speakerText, bodyText, buttonText, sharedText, progressText, keysText, initialsText;
    Image portrait;
    ulong sharedFrom;
    StoryDialog dialog;
    StoryTalkPlan plan;
    string npc;
    readonly List<int> lines = new List<int>();
    int index;

    public void Show(StoryTalkPlan talkPlan, string npcId)
    {
        EnsureBuilt();
        plan = talkPlan;
        dialog = talkPlan.dialog;
        npc = npcId;
        lines.Clear();
        if (dialog != null)
            for (int i = 0; i < dialog.speakers.Length; i++)
            {
                if (!StoryDialog.Visible(dialog.speakers[i], StoryDirector.State.Flags)) continue;
                lines.Add(i);
            }
        index = 0;
        EndShared();
        IsOpen = lines.Count > 0;
        AnyOpen = IsOpen;
        canvas.enabled = IsOpen;
        if (IsOpen)
        {
            DiabloUIFactory.CloseSecondaryPanels(gameObject, this);
            ShowLine();
            StoryDialogShare.Publish(SharedDialogOp.Open, dialog.id, npc, lines, index);
        }
    }

    /// <summary>
    /// Listener window for another hero's talk. Ignored while this player's own
    /// talk is open; a newer shared talk replaces an older one.
    /// </summary>
    public bool ShowShared(ulong from, string speakerName, string npcId, StoryDialog sharedDialog, List<int> visible, int line)
    {
        if (IsOpen || sharedDialog == null || visible == null || visible.Count == 0) return false;
        EnsureBuilt();
        dialog = sharedDialog;
        npc = npcId;
        lines.Clear();
        lines.AddRange(visible);
        index = Mathf.Clamp(line, 0, lines.Count - 1);
        sharedFrom = from;
        IsShared = true;
        AnyShared = true;
        sharedText.text = Loc.F("story.dialog.shared", speakerName ?? "", Loc.T("npc." + npcId + ".name"));
        sharedText.enabled = true;
        canvas.enabled = true;
        ShowLine();
        return true;
    }

    /// <summary>The speaker moved on: show that line (and speak it).</summary>
    public void SharedLine(ulong from, int line)
    {
        if (!IsShared || from != sharedFrom || line < 0 || line >= lines.Count || line == index) return;
        index = line;
        ShowLine();
    }

    /// <summary>The speaker closed the talk.</summary>
    public void SharedClose(ulong from)
    {
        if (IsShared && from == sharedFrom) HideShared();
    }

    /// <summary>Listener hides the shared window locally (the talk goes on for the others).</summary>
    public void HideShared()
    {
        if (!IsShared) return;
        EndShared();
        StoryVoice.Stop();
        if (canvas != null && !IsOpen) canvas.enabled = false;
    }

    void EndShared()
    {
        IsShared = false;
        AnyShared = false;
        if (sharedText != null) sharedText.enabled = false;
    }

    void Update()
    {
        if (IsShared)
        {
            var k = Keyboard.current;
            if (k != null && k.escapeKey.wasPressedThisFrame)
            {
                HideShared();
                DiabloUIFactory.MarkEscConsumed();
            }
            return;
        }
        if (!IsOpen) return;
        var kb = Keyboard.current;
        if (kb != null && (kb.spaceKey.wasPressedThisFrame || kb.enterKey.wasPressedThisFrame))
            Advance();
        else if (kb != null && kb.escapeKey.wasPressedThisFrame)
        {
            Close(false);
            DiabloUIFactory.MarkEscConsumed();
        }
    }

    public void Advance()
    {
        if (IsShared) { HideShared(); return; }
        if (!IsOpen) return;
        DiabloAudio.PlayUIClick();
        if (index + 1 < lines.Count)
        {
            index++;
            ShowLine();
            StoryDialogShare.Publish(SharedDialogOp.Line, dialog.id, npc, null, index);
        }
        else Close(true);
    }

    void Close(bool book)
    {
        if (!IsOpen) return;
        IsOpen = false;
        AnyOpen = false;
        StoryVoice.Stop();
        if (canvas != null) canvas.enabled = false;
        StoryDialogShare.Publish(SharedDialogOp.Close, dialog != null ? dialog.id : "", npc, null, index);
        if (book) StoryDirector.BookTalk(npc, gameObject);
    }

    /// <summary>Closes without booking (modal coordination).</summary>
    public void SetOpen(bool open)
    {
        if (!open) Close(false);
    }

    void OnDisable()
    {
        if (IsOpen) Close(false);
        if (IsShared) HideShared();
    }

    /// <summary>Voice length of the line on display in seconds (0 when silent); test/cutscene seam.</summary>
    public float LastLineDuration { get; private set; }

    void ShowLine()
    {
        int i = lines[index];
        string speaker = StoryDialog.Speaker(dialog.speakers[i]);
        bool narrator = speaker == "n";
        speakerText.text = narrator ? "" : Loc.T("npc." + speaker + ".name");
        portrait.gameObject.SetActive(!narrator);
        initialsText.text = narrator ? "" : Initials(speakerText.text);
        progressText.text = HudChrome.Pips(index + 1, Mathf.Min(lines.Count, 12)) + "   " + Loc.F("story.dialog.progress", index + 1, lines.Count);
        bodyText.text = Loc.T(dialog.Key(i));
        LastLineDuration = StoryVoice.Play(dialog.Key(i));
        bodyText.fontStyle = narrator ? FontStyle.Italic : FontStyle.Normal;
        buttonText.text = IsShared ? Loc.T("story.dialog.hide")
            : Loc.T(index + 1 < lines.Count ? "story.dialog.continue" : "story.dialog.end");
        keysText.text = Loc.T(IsShared ? "story.dialog.keys.shared" : "story.dialog.keys");
    }

    void EnsureBuilt()
    {
        if (canvas != null) return;
        var canvasGo = new GameObject("StoryDialogCanvas");
        canvasGo.transform.SetParent(transform, false);
        canvas = DiabloUIFactory.ConfigureOverlayCanvas(canvasGo, sortingOrder: 26);
        canvas.enabled = false;

        // Bottom dialog (story-figur spec): 1100×230, 80 px above the screen edge.
        var panel = HudChrome.MenuPanel(canvasGo.transform, "DialogPanel", new Vector2(PanelWidth, PanelHeight));
        HudChrome.Anchor(panel, new Vector2(0.5f, 0f), new Vector2(0f, PanelBottom), new Vector2(PanelWidth, PanelHeight));

        portrait = HudChrome.Img(panel, "Portrait", null, DiabloPalette.MenuChip);
        var ring = portrait.gameObject.AddComponent<Outline>();
        ring.effectColor = new Color(0.95f, 0.69f, 0.20f, 0.6f);
        ring.effectDistance = new Vector2(1f, -1f);
        HudChrome.TopLeft(portrait.rectTransform, 24f, 20f, 96f, 96f);
        initialsText = HudChrome.Display(portrait.transform, "Initials", "", 34, DiabloPalette.TrimGold, TextAnchor.MiddleCenter);
        HudChrome.Stretch(initialsText.rectTransform, 0f);

        speakerText = HudChrome.Display(panel, "Speaker", "", 19, DiabloPalette.TrimGold);
        HudChrome.TopLeft(speakerText.rectTransform, TextLeft, 18f, 620f, 30f);
        progressText = HudChrome.Body(panel, "Progress", "", 14, DiabloPalette.ParchmentDim, TextAnchor.MiddleRight);
        HudChrome.TopLeft(progressText.rectTransform, PanelWidth - 24f - 320f, 18f, 320f, 30f);

        bodyText = HudChrome.Body(panel, "Body", "", 21, DiabloPalette.Parchment, TextAnchor.UpperLeft);
        bodyText.horizontalOverflow = HorizontalWrapMode.Wrap;
        bodyText.verticalOverflow = VerticalWrapMode.Overflow;
        bodyText.lineSpacing = 1.1f;
        HudChrome.TopLeft(bodyText.rectTransform, TextLeft, 56f, PanelWidth - TextLeft - 24f, 100f);

        keysText = HudChrome.Body(panel, "Keys", Loc.T("story.dialog.keys"), 14, DiabloPalette.ParchmentDim);
        HudChrome.Anchor(keysText.rectTransform, new Vector2(0f, 0f), new Vector2(TextLeft, 16f), new Vector2(600f, 44f));

        var btn = HudChrome.MenuButton(panel, "AdvanceButton", "", MenuButtonKind.Primary, () => Advance());
        HudChrome.Anchor((RectTransform)btn.transform, new Vector2(1f, 0f), new Vector2(-24f, 16f), new Vector2(180f, 44f));
        buttonText = btn.transform.Find("Label").GetComponent<Text>();

        // Listener banner above the panel: "<hero> spricht mit <npc>".
        sharedText = HudChrome.Body(canvasGo.transform, "DialogShared", "", 15, DiabloPalette.ParchmentDim, TextAnchor.MiddleCenter);
        HudChrome.Anchor(sharedText.rectTransform, new Vector2(0.5f, 0f), new Vector2(0f, PanelBottom + PanelHeight + 10f), new Vector2(PanelWidth, 24f));
        sharedText.enabled = false;
    }

    /// <summary>Two-letter badge from a display name ("Otti \"Ping\" Voss" → "OV").</summary>
    public static string Initials(string name)
    {
        if (string.IsNullOrEmpty(name)) return "";
        var words = new List<string>();
        foreach (var w in name.Split(' '))
        {
            string t = w.Trim();
            if (t.Length == 0 || t[0] == '"' || t[0] == '„' || t[0] == '“') continue;
            words.Add(t);
        }
        if (words.Count == 0) return name.Substring(0, 1).ToUpperInvariant();
        string a = words[0].Substring(0, 1);
        string b = words.Count > 1 ? words[words.Count - 1].Substring(0, 1) : "";
        return (a + b).ToUpperInvariant();
    }
}
