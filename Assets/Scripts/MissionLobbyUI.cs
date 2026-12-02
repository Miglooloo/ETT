using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using TMPro;

public class MissionLobbyUI : MonoBehaviour
{
    public TMP_FontAsset customFont;

    private GameObject lobbyRoot;
    private GameObject mainPanel;
    private GameObject guidePanel;

    private readonly Color colCyan = new Color(0.18f, 0.88f, 1.0f, 1f);
    private readonly Color colMint = new Color(0.15f, 0.96f, 0.68f, 1f);
    private readonly Color colMuted = new Color(0.65f, 0.80f, 0.92f, 0.95f);

    void Start()
    {
        BuildLobby();
        // Keep lobby on top of HUD & Replay Bar
        lobbyRoot.transform.SetAsLastSibling();
    }

    void Update()
    {
        // Press ESC anytime during the sim to reopen the lobby/guide
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame && lobbyRoot != null)
        {
            lobbyRoot.SetActive(!lobbyRoot.activeSelf);
            lobbyRoot.transform.SetAsLastSibling();
        }
    }

    void LaunchSim()
    {
        lobbyRoot.SetActive(false);
    }

    void OpenGuide()
    {
        mainPanel.SetActive(false);
        guidePanel.SetActive(true);
    }

    void BackToLobby()
    {
        guidePanel.SetActive(false);
        mainPanel.SetActive(true);
    }

    void BuildLobby()
    {
        Sprite cardSprite = CreateRoundedSprite(256, 256, 24,
            new Color(0.02f, 0.08f, 0.17f, 0.88f),
            new Color(0.04f, 0.16f, 0.32f, 0.82f),
            new Color(0.25f, 0.85f, 1.0f, 0.65f), 2);

        Sprite primaryBtnSprite = CreateRoundedSprite(256, 64, 14,
            new Color(0.05f, 0.35f, 0.55f, 0.90f),
            new Color(0.10f, 0.55f, 0.78f, 0.90f),
            new Color(0.35f, 0.95f, 1.0f, 0.95f), 2);

        Sprite secondaryBtnSprite = CreateRoundedSprite(256, 64, 14,
            new Color(0.03f, 0.10f, 0.20f, 0.85f),
            new Color(0.06f, 0.18f, 0.34f, 0.85f),
            new Color(0.25f, 0.75f, 0.95f, 0.55f), 2);

        // Full-screen dim backdrop
        lobbyRoot = new GameObject("MissionLobby_Root", typeof(RectTransform), typeof(Image));
        lobbyRoot.transform.SetParent(transform, false);
        RectTransform rootRt = lobbyRoot.GetComponent<RectTransform>();
        rootRt.anchorMin = Vector2.zero;
        rootRt.anchorMax = Vector2.one;
        rootRt.offsetMin = Vector2.zero;
        rootRt.offsetMax = Vector2.zero;
        lobbyRoot.GetComponent<Image>().color = new Color(0.01f, 0.03f, 0.08f, 0.72f);

        // --- MAIN LOBBY CARD ---
        RectTransform mainRt = CreateCard(rootRt, "MainLobbyCard", Vector2.zero, new Vector2(540, 360), cardSprite);
        mainPanel = mainRt.gameObject;

        CreateText(mainRt, "Subtitle", "MISSION CONTROL INTERFACE", new Vector2(0, 128), new Vector2(460, 24), 12, colCyan, TextAlignmentOptions.Center);
        CreateText(mainRt, "Title", "<b>EOSAT-1</b> TELEMETRY", new Vector2(0, 86), new Vector2(460, 48), 34, Color.white, TextAlignmentOptions.Center);
        CreateText(mainRt, "Desc", "Real-time orbital visualization, attitude telemetry, and timeline replay.", new Vector2(0, 34), new Vector2(440, 40), 14, colMuted, TextAlignmentOptions.Center);

        CreateButton(mainRt, "LaunchBtn", "<b>▶  LAUNCH SIMULATION</b>", new Vector2(0, -44), new Vector2(360, 56), primaryBtnSprite, Color.white, LaunchSim);
        CreateButton(mainRt, "GuideBtn", "<b>OPERATOR GUIDE & FAQ</b>", new Vector2(0, -116), new Vector2(360, 50), secondaryBtnSprite, colCyan, OpenGuide);

        // --- TRAINING GUIDE / FAQ CARD ---
        RectTransform guideRt = CreateCard(rootRt, "GuideCard", Vector2.zero, new Vector2(680, 520), cardSprite);
        guidePanel = guideRt.gameObject;

        CreateText(guideRt, "GuideTitle", "<b>OPERATOR GUIDE & CONTROLS</b>", new Vector2(0, 212), new Vector2(600, 36), 24, colCyan, TextAlignmentOptions.Center);

        string guideBody =
            "<b><color=#2EE0FF>CAMERA VIEWS</color></b>\n" +
            "• Press <b>[C]</b> or <b>[Space]</b> to cycle viewpoints, or <b>[1–5]</b> to jump directly.\n" +
            "• <b>Spin-Rate Safety:</b> Satellite-fixed views automatically lock if spin rate exceeds safe limits.\n\n" +
            "<b><color=#2EE0FF>TIMELINE REPLAY</color></b>\n" +
            "• Drag the bottom slider to scrub through recorded telemetry history.\n" +
            "• The glowing <color=#26F5AD><b>PANELS</b></color> notch marks the exact moment solar arrays deploy.\n" +
            "• Click <b>REPLAY / ● LIVE</b> to snap back to the live stream.\n\n" +
            "<b><color=#2EE0FF>HUD & SHORTCUTS</color></b>\n" +
            "• Press <b>[H]</b> to hide or show the HUD for an unobstructed view.\n" +
            "• Press <b>[ESC]</b> anytime to return to this menu.";

        CreateText(guideRt, "GuideBody", guideBody, new Vector2(0, 12), new Vector2(600, 320), 15, Color.white, TextAlignmentOptions.Left);

        CreateButton(guideRt, "BackBtn", "<b>← BACK</b>", new Vector2(-145, -200), new Vector2(220, 48), secondaryBtnSprite, colCyan, BackToLobby);
        CreateButton(guideRt, "GuideLaunchBtn", "<b>▶ LAUNCH SIM</b>", new Vector2(145, -200), new Vector2(220, 48), primaryBtnSprite, Color.white, LaunchSim);

        guidePanel.SetActive(false);
    }

    RectTransform CreateCard(Transform parent, string name, Vector2 pos, Vector2 size, Sprite sprite)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(Image));
        go.transform.SetParent(parent, false);
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;
        Image img = go.GetComponent<Image>();
        img.sprite = sprite;
        img.type = Image.Type.Sliced;
        return rt;
    }

    void CreateButton(Transform parent, string name, string label, Vector2 pos, Vector2 size, Sprite sprite, Color textColor, UnityEngine.Events.UnityAction onClick)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button));
        go.transform.SetParent(parent, false);
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;

        Image img = go.GetComponent<Image>();
        img.sprite = sprite;
        img.type = Image.Type.Sliced;

        Button btn = go.GetComponent<Button>();
        btn.onClick.AddListener(onClick);

        CreateText(rt, "Label", label, Vector2.zero, size, 16, textColor, TextAlignmentOptions.Center);
    }

    TMP_Text CreateText(Transform parent, string name, string text, Vector2 pos, Vector2 size, float fontSize, Color color, TextAlignmentOptions align)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(TextMeshProUGUI));
        go.transform.SetParent(parent, false);
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;

        TextMeshProUGUI tmp = go.GetComponent<TextMeshProUGUI>();
        if (customFont != null) tmp.font = customFont;
        tmp.text = text;
        tmp.fontSize = fontSize;
        tmp.color = color;
        tmp.alignment = align;
        tmp.characterSpacing = 1.2f;
        return tmp;
    }

    Sprite CreateRoundedSprite(int w, int h, int r, Color bottomCol, Color topCol, Color borderCol, int borderPx)
    {
        Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
        Color[] px = new Color[w * h];
        for (int y = 0; y < h; y++)
        {
            Color fill = Color.Lerp(bottomCol, topCol, (float)y / (h - 1));
            for (int x = 0; x < w; x++)
            {
                float dx = Mathf.Max(0, Mathf.Max(r - x, x - (w - 1 - r)));
                float dy = Mathf.Max(0, Mathf.Max(r - y, y - (h - 1 - r)));
                float dist = Mathf.Sqrt(dx * dx + dy * dy);
                float alpha = Mathf.Clamp01(r - dist + 0.5f);
                if (alpha <= 0f) { px[y * w + x] = Color.clear; continue; }

                bool isBorder = dist > (r - borderPx) || x < borderPx || x >= w - borderPx || y < borderPx || y >= h - borderPx;
                Color c = isBorder ? Color.Lerp(fill, borderCol, borderCol.a) : fill;
                if (isBorder) c.a = Mathf.Max(fill.a, borderCol.a);
                c.a *= alpha;
                px[y * w + x] = c;
            }
        }
        tex.SetPixels(px);
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect, new Vector4(r + 2, r + 2, r + 2, r + 2));
    }
}