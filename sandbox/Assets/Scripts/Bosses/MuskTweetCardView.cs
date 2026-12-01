using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// sloplike-act-one-musk-fight K2/K3: screen side of <see cref="MuskTweetCard"/>.
/// The static card state stays headless; this overlay draws the up card
/// (own "S" mark, never the X logo) top-centre: the flight brag with its
/// three mocking replies, later the victory "ratio" line. A card stays for
/// <see cref="ShowSeconds"/> and then fades out of the way.
/// </summary>
public sealed class MuskTweetCardView : MonoBehaviour
{
    public const string ObjectName = "MuskTweetCardView";
    public const float ShowSeconds = 9f;

    static MuskTweetCardView instance;

    GameObject card;
    Text body;
    Text replies;
    int seenFlight;
    int seenVictory;
    float shownAt = float.NegativeInfinity;

    /// <summary>True while a card is drawn (test/shot seam).</summary>
    public bool CardVisible => card != null && card.activeSelf;

    public static MuskTweetCardView Ensure()
    {
        if (instance != null) return instance;
        var go = new GameObject(ObjectName);
        DontDestroyOnLoad(go);
        instance = go.AddComponent<MuskTweetCardView>();
        return instance;
    }

    void Awake()
    {
        var canvasGo = new GameObject("TweetCanvas");
        canvasGo.transform.SetParent(transform, false);
        DiabloUIFactory.ConfigureOverlayCanvas(canvasGo, sortingOrder: 40, raycaster: false);
        card = new GameObject("TweetCard", typeof(RectTransform));
        card.transform.SetParent(canvasGo.transform, false);
        var bg = card.AddComponent<Image>();
        bg.color = new Color(0.06f, 0.07f, 0.09f, 0.94f);
        bg.raycastTarget = false;
        var rt = card.GetComponent<RectTransform>();
        rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 1f);
        rt.anchoredPosition = new Vector2(0f, -110f);
        rt.sizeDelta = new Vector2(560f, 230f);

        var mark = DiabloUIFactory.MakeText(card.transform, "TweetMark", MuskTweetCard.LogoGlyph, 30, Color.white,
            TextAnchor.MiddleCenter, shadow: false, font: DiabloUIFactory.DisplayFont);
        Place(mark.rectTransform, new Vector2(16f, -14f), new Vector2(44f, 44f));
        var who = DiabloUIFactory.MakeText(card.transform, "TweetAuthor", "", 18, Color.white,
            TextAnchor.MiddleLeft, shadow: false, font: DiabloUIFactory.BodyFont);
        who.text = Loc.T("npc.musk.name");
        Place(who.rectTransform, new Vector2(70f, -14f), new Vector2(460f, 44f));
        body = DiabloUIFactory.MakeText(card.transform, "TweetBody", "", 19, new Color(0.93f, 0.93f, 0.95f),
            TextAnchor.UpperLeft, shadow: false, font: DiabloUIFactory.BodyFont);
        Place(body.rectTransform, new Vector2(18f, -66f), new Vector2(524f, 70f));
        replies = DiabloUIFactory.MakeText(card.transform, "TweetReplies", "", 15, new Color(0.62f, 0.66f, 0.72f),
            TextAnchor.UpperLeft, shadow: false, font: DiabloUIFactory.BodyFont);
        Place(replies.rectTransform, new Vector2(18f, -140f), new Vector2(524f, 84f));
        card.SetActive(false);
        seenFlight = MuskTweetCard.FlightShown;
        seenVictory = MuskTweetCard.VictoryShown;
    }

    static void Place(RectTransform rt, Vector2 topLeft, Vector2 size)
    {
        rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0f, 1f);
        rt.anchoredPosition = topLeft;
        rt.sizeDelta = size;
    }

    void Update()
    {
        if (MuskTweetCard.VictoryShown != seenVictory)
        {
            seenVictory = MuskTweetCard.VictoryShown;
            Show(MuskTweetCard.VictoryText(), "");
        }
        else if (MuskTweetCard.FlightShown != seenFlight)
        {
            seenFlight = MuskTweetCard.FlightShown;
            Show(MuskTweetCard.FlightText(), string.Join("\n", MuskTweetCard.FlightRetweets()));
        }
        if (card.activeSelf && Time.unscaledTime - shownAt >= ShowSeconds) card.SetActive(false);
    }

    void Show(string text, string replyLines)
    {
        body.text = text;
        replies.text = replyLines;
        shownAt = Time.unscaledTime;
        card.SetActive(true);
    }

    void OnDestroy()
    {
        if (instance == this) instance = null;
    }
}
