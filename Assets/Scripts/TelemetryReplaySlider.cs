using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using TMPro;

public class TelemetryReplaySlider : MonoBehaviour
{
    public SatelliteReceiver receiver;
    public TMP_FontAsset customFont;

    private GameObject barRoot;
    private Slider timelineSlider;
    private RectTransform notchRect;
    private GameObject notchObj;
    private TMP_Text timeLabel;
    private TMP_Text modeBtnText;
    private Image modeBtnImg;

    private readonly List<SatelliteData> history = new List<SatelliteData>();
    private int lastRecordedSeq = -1;
    private int deployFrameIndex = -1;

    private bool isReplaying = false;
    private int replayIndex = 0;
    private bool suppressSliderEvent = false;

    private readonly Color colCyan = new Color(0.18f, 0.88f, 1.0f, 1f);
    private readonly Color colMint = new Color(0.15f, 0.96f, 0.68f, 1f);
    private readonly Color colAmber = new Color(1.0f, 0.72f, 0.20f, 1f);
    private readonly Color colMuted = new Color(0.55f, 0.74f, 0.88f, 0.9f);

    void Start()
    {
        if (receiver == null) receiver = FindFirstObjectByType<SatelliteReceiver>();
        BuildReplayBar();
    }

    void Update()
    {
        if (Keyboard.current != null && Keyboard.current.hKey.wasPressedThisFrame && barRoot != null)
            barRoot.SetActive(!barRoot.activeSelf);

        if (receiver == null || receiver.currentData == null) return;

        // 1. Record new unique frames from live stream
        SatelliteData incoming = receiver.currentData;
        if (incoming.seq != lastRecordedSeq && (!isReplaying || incoming != history[replayIndex]))
        {
            lastRecordedSeq = incoming.seq;
            history.Add(incoming);

            // Detect first moment solar panels start deploying
            if (deployFrameIndex < 0 && (incoming.deploy.wing_py.fraction > 0.01f || incoming.deploy.wing_my.fraction > 0.01f))
                deployFrameIndex = history.Count - 1;
        }

        if (history.Count == 0) return;

        // 2. Update slider bounds & notch position
        suppressSliderEvent = true;
        timelineSlider.minValue = 0;
        timelineSlider.maxValue = Mathf.Max(1, history.Count - 1);

        if (!isReplaying)
        {
            replayIndex = history.Count - 1;
            timelineSlider.value = replayIndex;
        }
        else
        {
            receiver.currentData = history[replayIndex];
        }
        suppressSliderEvent = false;

        // Position the solar panel deploy notch along the track
        if (deployFrameIndex >= 0 && history.Count > 1)
        {
            if (!notchObj.activeSelf) notchObj.SetActive(true);
            float norm = (float)deployFrameIndex / (history.Count - 1);
            notchRect.anchorMin = new Vector2(norm, 0.5f);
            notchRect.anchorMax = new Vector2(norm, 0.5f);
            notchRect.anchoredPosition = Vector2.zero;
        }

        // 3. Update timestamp readout
        float currentMet = history[replayIndex].met_s;
        float totalMet = history[history.Count - 1].met_s;
        timeLabel.text = $"<color=#FFFFFF><b>{currentMet:F1}s</b></color> <color=#6E92B0>/ {totalMet:F1}s</color>";
    }

    void OnSliderChanged(float val)
    {
        if (suppressSliderEvent || history.Count == 0) return;
        replayIndex = Mathf.Clamp(Mathf.RoundToInt(val), 0, history.Count - 1);
        SetReplayMode(replayIndex < history.Count - 1);
        receiver.currentData = history[replayIndex];
    }

    void ToggleLiveMode()
    {
        if (history.Count == 0) return;
        SetReplayMode(!isReplaying);
        if (!isReplaying)
        {
            replayIndex = history.Count - 1;
            receiver.currentData = history[replayIndex];
        }
    }

    void SetReplayMode(bool replaying)
{
    isReplaying = replaying;
    if (receiver != null) receiver.pauseLiveUpdates = isReplaying;

    modeBtnText.text = isReplaying ? "<b>REPLAY</b>" : "<b>● LIVE</b>";
    modeBtnText.color = isReplaying ? colAmber : colMint;
    modeBtnImg.color = isReplaying
        ? new Color(0.35f, 0.22f, 0.04f, 0.65f)
        : new Color(0.04f, 0.28f, 0.22f, 0.65f);
}

    void BuildReplayBar()
    {
        Sprite panelSprite = CreateRoundedSprite(256, 64, 18,
            new Color(0.02f, 0.08f, 0.17f, 0.70f),
            new Color(0.05f, 0.18f, 0.34f, 0.58f),
            new Color(0.25f, 0.85f, 1.0f, 0.50f), 2);

        Sprite btnSprite = CreateRoundedSprite(128, 48, 12,
            new Color(1f, 1f, 1f, 1f), new Color(1f, 1f, 1f, 1f),
            new Color(1f, 1f, 1f, 0.8f), 2);

        Sprite circleSprite = CreateCircleSprite(64);

        // Docked at bottom, offset right so it never overlaps the left HUD
        barRoot = new GameObject("ReplayBar_Root", typeof(RectTransform), typeof(Image));
        barRoot.transform.SetParent(transform, false);
        RectTransform rt = barRoot.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 0f);
        rt.anchorMax = new Vector2(0.5f, 0f);
        rt.pivot = new Vector2(0.5f, 0f);
        rt.anchoredPosition = new Vector2(210f, 28f);
        rt.sizeDelta = new Vector2(920f, 68f);

        Image bg = barRoot.GetComponent<Image>();
        bg.sprite = panelSprite;
        bg.type = Image.Type.Sliced;

        // 1. LIVE / REPLAY Button (Left)
        GameObject btnObj = new GameObject("ModeBtn", typeof(RectTransform), typeof(Image), typeof(Button));
        btnObj.transform.SetParent(rt, false);
        RectTransform btnRt = btnObj.GetComponent<RectTransform>();
        btnRt.anchorMin = new Vector2(0f, 0.5f);
        btnRt.anchorMax = new Vector2(0f, 0.5f);
        btnRt.pivot = new Vector2(0f, 0.5f);
        btnRt.anchoredPosition = new Vector2(16f, 0f);
        btnRt.sizeDelta = new Vector2(102f, 36f);

        modeBtnImg = btnObj.GetComponent<Image>();
        modeBtnImg.sprite = btnSprite;
        modeBtnImg.type = Image.Type.Sliced;
        btnObj.GetComponent<Button>().onClick.AddListener(ToggleLiveMode);

        modeBtnText = CreateText(btnRt, "ModeTxt", "<b>● LIVE</b>", Vector2.zero, new Vector2(102, 36), 13, colMint, TextAlignmentOptions.Center);
        SetReplayMode(false);

        // 2. Slider Track (Center)
        GameObject sliderObj = new GameObject("TimelineSlider", typeof(RectTransform), typeof(Slider));
        sliderObj.transform.SetParent(rt, false);
        RectTransform sRt = sliderObj.GetComponent<RectTransform>();
        sRt.anchorMin = new Vector2(0f, 0.5f);
        sRt.anchorMax = new Vector2(1f, 0.5f);
        sRt.offsetMin = new Vector2(138f, -14f);
        sRt.offsetMax = new Vector2(-175f, 14f);

        // Track Background
        GameObject trackBg = new GameObject("TrackBG", typeof(RectTransform), typeof(Image));
        trackBg.transform.SetParent(sRt, false);
        RectTransform tbRt = trackBg.GetComponent<RectTransform>();
        tbRt.anchorMin = new Vector2(0f, 0.5f);
        tbRt.anchorMax = new Vector2(1f, 0.5f);
        tbRt.sizeDelta = new Vector2(0f, 6f);
        trackBg.GetComponent<Image>().color = new Color(0.15f, 0.45f, 0.65f, 0.35f);

        // Fill Area
        GameObject fillArea = new GameObject("FillArea", typeof(RectTransform));
        fillArea.transform.SetParent(sRt, false);
        RectTransform faRt = fillArea.GetComponent<RectTransform>();
        faRt.anchorMin = new Vector2(0f, 0.5f);
        faRt.anchorMax = new Vector2(1f, 0.5f);
        faRt.sizeDelta = new Vector2(0f, 6f);

        GameObject fill = new GameObject("Fill", typeof(RectTransform), typeof(Image));
        fill.transform.SetParent(faRt, false);
        RectTransform fRt = fill.GetComponent<RectTransform>();
        fRt.sizeDelta = Vector2.zero;
        fill.GetComponent<Image>().color = colCyan;

        // Solar Panel Deploy Notch
        notchObj = new GameObject("PanelDeployNotch", typeof(RectTransform), typeof(Image));
        notchObj.transform.SetParent(sRt, false);
        notchRect = notchObj.GetComponent<RectTransform>();
        notchRect.sizeDelta = new Vector2(4f, 20f);
        notchObj.GetComponent<Image>().color = colMint;

        TMP_Text notchLbl = CreateText(notchRect, "NotchLbl", "PANELS", new Vector2(0, 17f), new Vector2(70, 14), 9, colMint, TextAlignmentOptions.Center);
        notchLbl.raycastTarget = false;
        notchObj.SetActive(false);

        // Handle Slide Area
        GameObject handleArea = new GameObject("HandleArea", typeof(RectTransform));
        handleArea.transform.SetParent(sRt, false);
        RectTransform haRt = handleArea.GetComponent<RectTransform>();
        haRt.anchorMin = Vector2.zero;
        haRt.anchorMax = Vector2.one;
        haRt.offsetMin = Vector2.zero;
        haRt.offsetMax = Vector2.zero;

        GameObject handle = new GameObject("Handle", typeof(RectTransform), typeof(Image));
        handle.transform.SetParent(haRt, false);
        RectTransform hRt = handle.GetComponent<RectTransform>();
        hRt.sizeDelta = new Vector2(18f, 18f);
        Image hImg = handle.GetComponent<Image>();
        hImg.sprite = circleSprite;
        hImg.color = Color.white;

        timelineSlider = sliderObj.GetComponent<Slider>();
        timelineSlider.fillRect = fRt;
        timelineSlider.handleRect = hRt;
        timelineSlider.targetGraphic = hImg;
        timelineSlider.wholeNumbers = true;
        timelineSlider.onValueChanged.AddListener(OnSliderChanged);

        // 3. MET Time Readout (Right)
        timeLabel = CreateText(rt, "TimeLabel", "0.0s / 0.0s", new Vector2(-18f, 0f), new Vector2(145f, 36f), 13, colMuted, TextAlignmentOptions.Right);
        RectTransform tlRt = timeLabel.rectTransform;
        tlRt.anchorMin = new Vector2(1f, 0.5f);
        tlRt.anchorMax = new Vector2(1f, 0.5f);
        tlRt.pivot = new Vector2(1f, 0.5f);
        tlRt.anchoredPosition = new Vector2(-18f, 0f);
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

    Sprite CreateCircleSprite(int size)
    {
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        Color[] px = new Color[size * size];
        float half = size * 0.5f;
        for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                float d = Vector2.Distance(new Vector2(x, y), new Vector2(half, half)) / half;
                px[y * size + x] = new Color(1f, 1f, 1f, Mathf.Clamp01((0.95f - d) * 20f));
            }
        tex.SetPixels(px);
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f));
    }
}