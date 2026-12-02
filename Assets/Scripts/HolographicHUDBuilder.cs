using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using TMPro;


public class HolographicHUDBuilder : MonoBehaviour
{
    public static HolographicHUDBuilder Instance;
    private GameObject warningPopup;
    private TMP_Text warningText;
    private float warningTimer = 0f;
    public SatelliteReceiver receiver;
    public TMP_FontAsset customFont;

    private GameObject hudRoot;
    private TMP_Text metText, simTimeText, statusDotText;
    private TMP_Text altHeroText, latLonText;
    private TMP_Text fluxValueText, wingValueText, wingSplitText, sadaSubText;
    private TMP_Text aocsVal, pointingVal, eclipseVal, antennaVal;
    private TMP_Text missionVal, linkVal;

    private Image fluxRing, wingRing;
    private RawImage waveImage;
    private Texture2D waveTex;
    private Color32[] clearPixels;

    private readonly List<float> latHistory = new List<float>();
    private const int WaveW = 320;
    private const int WaveH = 86;
    private float waveTimer = 0f;

    private readonly Color colCyan = new Color(0.18f, 0.88f, 1.0f, 1f);
    private readonly Color colMint = new Color(0.15f, 0.96f, 0.68f, 1f);
    private readonly Color colMuted = new Color(0.55f, 0.74f, 0.88f, 0.9f);

    void Start()
    {
        Instance = this;
        if (receiver == null) receiver = FindFirstObjectByType<SatelliteReceiver>();

        var oldBg = transform.Find("DashboardBackground");
        if (oldBg != null) oldBg.gameObject.SetActive(false);

        Canvas canvas = GetComponent<Canvas>();
        if (canvas != null) canvas.renderMode = RenderMode.ScreenSpaceOverlay;

        CanvasScaler scaler = GetComponent<CanvasScaler>();
        if (scaler == null) scaler = gameObject.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight = 1f; // Guarantees consistent top/bottom margins on any aspect ratio

        transform.localRotation = Quaternion.identity;

        BuildHUD();
    }

    void BuildHUD()
    {
        Sprite outerSprite = CreateRoundedCardSprite(256, 256, 26,
            new Color(0.02f, 0.08f, 0.17f, 0.68f),
            new Color(0.04f, 0.16f, 0.32f, 0.58f),
            new Color(0.25f, 0.85f, 1.0f, 0.55f), 2);

        Sprite cardSprite = CreateRoundedCardSprite(256, 256, 20,
            new Color(0.02f, 0.06f, 0.14f, 0.62f),
            new Color(0.05f, 0.16f, 0.30f, 0.45f),
            new Color(0.20f, 0.80f, 1.0f, 0.32f), 2);

        Sprite accentCardSprite = CreateRoundedCardSprite(256, 256, 20,
            new Color(0.04f, 0.20f, 0.42f, 0.58f),
            new Color(0.08f, 0.38f, 0.66f, 0.42f),
            new Color(0.35f, 0.92f, 1.0f, 0.60f), 2);

        Sprite ringSprite = CreateRingSprite(128, 0.72f, 0.95f);

        // 390 x 920 leaves 80px breathing room at top and bottom of the 1080p reference height
        GameObject rootObj = new GameObject("HoloHUD_Root", typeof(RectTransform), typeof(Image));
        rootObj.transform.SetParent(transform, false);
        hudRoot = rootObj;

        RectTransform root = rootObj.GetComponent<RectTransform>();
        root.anchorMin = new Vector2(0f, 0.5f);
        root.anchorMax = new Vector2(0f, 0.5f);
        root.pivot = new Vector2(0f, 0.5f);
        root.anchoredPosition = new Vector2(30f, 0f);
        root.sizeDelta = new Vector2(390f, 920f);

        Image rootImg = rootObj.GetComponent<Image>();
        rootImg.sprite = outerSprite;
        rootImg.type = Image.Type.Sliced;

        // Subtle diagonal glass sheen
        GameObject sheenObj = new GameObject("GlassSheen", typeof(RectTransform), typeof(Image));
        sheenObj.transform.SetParent(root, false);
        RectTransform sheenRt = sheenObj.GetComponent<RectTransform>();
        sheenRt.anchorMin = Vector2.zero;
        sheenRt.anchorMax = Vector2.one;
        sheenRt.offsetMin = Vector2.zero;
        sheenRt.offsetMax = Vector2.zero;
        Image sheenImg = sheenObj.GetComponent<Image>();
        sheenImg.sprite = CreateSheenSprite(128, 256);
        sheenImg.raycastTarget = false;

        // --- 1. HEADER ---
        CreateText(root, "Title", "<b>EOSAT-1</b> <color=#6EC8E8>HUD</color>", new Vector2(20, -18), new Vector2(180, 28), 20, Color.white, TextAlignmentOptions.Left, true);
        statusDotText = CreateText(root, "StatusDot", "<color=#26F5AD>● CONNECTING</color>", new Vector2(20, -46), new Vector2(170, 20), 11, colMint, TextAlignmentOptions.Left, true);
        metText = CreateText(root, "MET", "MET 0.0 s", new Vector2(185, -20), new Vector2(185, 24), 15, colCyan, TextAlignmentOptions.Right, true);
        simTimeText = CreateText(root, "SimTime", "UTC --", new Vector2(170, -46), new Vector2(200, 20), 10, colMuted, TextAlignmentOptions.Right, true);

        // --- 2. ORBITAL WAVEFORM CARD ---
        RectTransform orbitCard = CreateCard(root, "OrbitCard", new Vector2(0, -178.5f), new Vector2(354, 205), cardSprite);
        CreateText(orbitCard, "OrbLbl", "ORBITAL TELEMETRY", new Vector2(16, -12), new Vector2(200, 20), 11, colCyan, TextAlignmentOptions.Left, true);
        altHeroText = CreateText(orbitCard, "AltVal", "<b>500.00</b> <size=14><color=#7CE8FF>km</color></size>", new Vector2(16, -34), new Vector2(190, 38), 29, Color.white, TextAlignmentOptions.Left, true);
        latLonText = CreateText(orbitCard, "LatLon", "LAT 0.000°\nLON 0.000°", new Vector2(185, -34), new Vector2(152, 40), 13, colMuted, TextAlignmentOptions.Right, true);

        GameObject waveObj = new GameObject("Waveform", typeof(RectTransform), typeof(RawImage));
        waveObj.transform.SetParent(orbitCard, false);
        RectTransform waveRt = waveObj.GetComponent<RectTransform>();
        waveRt.anchorMin = new Vector2(0.5f, 0f);
        waveRt.anchorMax = new Vector2(0.5f, 0f);
        waveRt.pivot = new Vector2(0.5f, 0f);
        waveRt.anchoredPosition = new Vector2(0, 12);
        waveRt.sizeDelta = new Vector2(322, 88);

        waveTex = new Texture2D(WaveW, WaveH, TextureFormat.RGBA32, false);
        waveTex.wrapMode = TextureWrapMode.Clamp;
        clearPixels = new Color32[WaveW * WaveH];
        waveImage = waveObj.GetComponent<RawImage>();
        waveImage.texture = waveTex;
        for (int i = 0; i < 64; i++) latHistory.Add(0f);

        // --- 3. DUAL RADIAL GAUGES (SOLAR FLUX + SOLAR ARRAYS) ---
        RectTransform fluxCard = CreateCard(root, "FluxCard", new Vector2(-91, -385.5f), new Vector2(171, 185), accentCardSprite);
        CreateText(fluxCard, "FluxLbl", "SOLAR FLUX", new Vector2(0, -12), new Vector2(150, 20), 11, Color.white, TextAlignmentOptions.Center, true);
        fluxRing = CreateRadialGauge(fluxCard, new Vector2(0, -12), 100f, ringSprite, colCyan);
        fluxValueText = CreateText(fluxCard, "FluxVal", "<b>0.0%</b>", new Vector2(0, -84), new Vector2(110, 30), 19, Color.white, TextAlignmentOptions.Center, true);

        RectTransform wingCard = CreateCard(root, "WingCard", new Vector2(91, -385.5f), new Vector2(171, 185), cardSprite);
        CreateText(wingCard, "WingLbl", "SOLAR ARRAYS", new Vector2(0, -12), new Vector2(150, 20), 11, colCyan, TextAlignmentOptions.Center, true);
        wingRing = CreateRadialGauge(wingCard, new Vector2(0, 4), 86f, ringSprite, colMint);
        wingValueText = CreateText(wingCard, "WingVal", "<b>0%</b>", new Vector2(0, -70), new Vector2(100, 28), 18, Color.white, TextAlignmentOptions.Center, true);
        wingSplitText = CreateText(wingCard, "WingSplit", "+Y 0%  |  -Y 0%", new Vector2(0, -142), new Vector2(160, 18), 11, Color.white, TextAlignmentOptions.Center, true);
        sadaSubText = CreateText(wingCard, "SadaSub", "SADA 0.0°", new Vector2(0, -162), new Vector2(150, 18), 11, colMuted, TextAlignmentOptions.Center, true);

        // --- 4. ATTITUDE & SUBSYSTEMS GRID ---
        RectTransform sysCard = CreateCard(root, "SysCard", new Vector2(0, -587.5f), new Vector2(354, 195), cardSprite);
        CreateText(sysCard, "SysLbl", "ATTITUDE & SUBSYSTEMS", new Vector2(16, -12), new Vector2(280, 20), 11, colCyan, TextAlignmentOptions.Left, true);

        aocsVal = CreateStatCell(sysCard, "AOCS MODE", "NOMINAL", new Vector2(16, -42));
        pointingVal = CreateStatCell(sysCard, "POINTING", "NADIR", new Vector2(188, -42));
        eclipseVal = CreateStatCell(sysCard, "ECLIPSE", "FALSE", new Vector2(16, -114));
        antennaVal = CreateStatCell(sysCard, "ANTENNA", "STOWED", new Vector2(188, -114));

        // --- 5. MISSION & LINK FOOTER ---
        RectTransform misCard = CreateCard(root, "MissionCard", new Vector2(0, -797f), new Vector2(354, 200), cardSprite);
        CreateText(misCard, "MisLbl", "MISSION & GROUND LINK", new Vector2(16, -12), new Vector2(280, 20), 11, colCyan, TextAlignmentOptions.Left, true);
        missionVal = CreateText(misCard, "MisVal", "MODE: SAFE\nPHASE: LEOP", new Vector2(16, -42), new Vector2(322, 46), 15, Color.white, TextAlignmentOptions.Left, true);
        linkVal = CreateText(misCard, "LinkVal", "CONTACT: FALSE  |  STATION: --\nSEQ #0", new Vector2(16, -100), new Vector2(322, 54), 13, colMuted, TextAlignmentOptions.Left, true);
        CreateText(misCard, "Hint", "[H] TOGGLE HUD   •   [1-3] CAMERAS", new Vector2(16, -172), new Vector2(322, 18), 10, new Color(0.5f, 0.7f, 0.85f, 0.6f), TextAlignmentOptions.Center, true);
    
        Sprite warnSprite = CreateRoundedCardSprite(256, 64, 16,
        new Color(0.28f, 0.03f, 0.05f, 0.88f),
        new Color(0.45f, 0.06f, 0.09f, 0.82f),
        new Color(1.0f, 0.25f, 0.30f, 0.90f), 2);

        RectTransform warnRt = CreateCard(transform, "SpinWarningPopup", new Vector2(0, -45), new Vector2(560, 56), warnSprite);
        warningPopup = warnRt.gameObject;
        warningText = CreateText(warnRt, "WarnTxt", "", new Vector2(0, -14), new Vector2(530, 32), 16, new Color(1f, 0.85f, 0.85f), TextAlignmentOptions.Center, true);
        warningPopup.SetActive(false);
    }

    public static void ShowWarning(string message, float duration = 3f)
    {
        if (Instance == null || Instance.warningPopup == null) return;
        Instance.warningText.text = $"<color=#FF4D5E><b>⚠</b></color>  {message}";
        Instance.warningPopup.SetActive(true);
        Instance.warningTimer = duration;
    }

    void Update()
    {
        if (warningTimer > 0f)
        {
            warningTimer -= Time.deltaTime;
            if (warningTimer <= 0f && warningPopup != null)
                warningPopup.SetActive(false);
        }
        if (Keyboard.current != null && Keyboard.current.hKey.wasPressedThisFrame && hudRoot != null)
            hudRoot.SetActive(!hudRoot.activeSelf);

        if (receiver == null || receiver.currentData == null || metText == null) return;
        SatelliteData d = receiver.currentData;

        string statusCol = receiver.isConnected ? "#26F5AD" : "#FF4D5E";
        statusDotText.text = $"<color={statusCol}>● {receiver.connectionStatus.ToUpper()}</color>";
        metText.text = $"MET <b>{d.met_s:F1}</b>s";
        simTimeText.text = string.IsNullOrEmpty(d.sim_time) ? "UTC --" : d.sim_time;

        altHeroText.text = $"<b>{d.orbit.alt_km:F2}</b> <size=14><color=#7CE8FF>km</color></size>";
        latLonText.text = $"LAT <color=#FFFFFF><b>{d.orbit.lat_deg:F3}°</b></color>\nLON <color=#FFFFFF><b>{d.orbit.lon_deg:F3}°</b></color>";

        float flux = Mathf.Clamp01((float)d.sun.sun_fraction);
        fluxRing.fillAmount = Mathf.Lerp(fluxRing.fillAmount, flux, Time.deltaTime * 6f);
        fluxValueText.text = $"<b>{flux * 100f:F1}%</b>";

        float py = Mathf.Clamp01((float)d.deploy.wing_py.fraction);
        float my = Mathf.Clamp01((float)d.deploy.wing_my.fraction);
        float avgWing = (py + my) * 0.5f;
        wingRing.fillAmount = Mathf.Lerp(wingRing.fillAmount, avgWing, Time.deltaTime * 6f);
        wingValueText.text = $"<b>{avgWing * 100f:F0}%</b>";
        wingSplitText.text = $"+Y <b>{py * 100f:F0}%</b>  |  -Y <b>{my * 100f:F0}%</b>";
        sadaSubText.text = $"SADA <color=#FFFFFF>{d.deploy.sada_angle_deg:F1}°</color>";

        aocsVal.text = $"<color=#26F5AD><b>{d.attitude.aocs_mode}</b></color>";
        pointingVal.text = $"<b>{d.attitude.pointing}</b>";
        eclipseVal.text = d.sun.in_eclipse ? "<color=#FFB833><b>TRUE</b></color>" : "<color=#7CE8FF><b>FALSE</b></color>";
        antennaVal.text = $"<color=#26F5AD><b>{d.deploy.antenna.state}</b></color>";

        missionVal.text = $"<color=#8FBCE0>MODE</color>  <b>{d.mission.sc_mode}</b>\n<color=#8FBCE0>PHASE</color> <b>{d.mission.phase}</b>";
        string contactStr = d.mission.in_contact ? "<color=#26F5AD><b>TRUE</b></color>" : "<color=#8FBCE0><b>FALSE</b></color>";
        string stationStr = string.IsNullOrEmpty(d.mission.ground_station) ? "--" : d.mission.ground_station;
        linkVal.text =
            $"CONTACT: {contactStr}   <color=#8FBCE0>STATION:</color> <color=#FFFFFF><b>{stationStr}</b></color>\n" +
            $"<color=#5A7B99>SEQUENCE #{d.seq}</color>";

        waveTimer += Time.deltaTime;
        if (waveTimer >= 0.15f)
        {
            waveTimer = 0f;
            latHistory.RemoveAt(0);
            latHistory.Add((float)d.orbit.lat_deg);
            RedrawWaveform();
        }
    }

    void RedrawWaveform()
    {
        Color32[] px = new Color32[WaveW * WaveH];

        Color32 gridCol = new Color32(45, 160, 220, 35);
        for (int y = 21; y < WaveH; y += 21)
            for (int x = 0; x < WaveW; x++) px[y * WaveW + x] = gridCol;

        int n = latHistory.Count;
        for (int x = 0; x < WaveW; x++)
        {
            float t = (float)x / (WaveW - 1) * (n - 1);
            int i0 = Mathf.FloorToInt(t);
            int i1 = Mathf.Min(i0 + 1, n - 1);
            float val = Mathf.Lerp(latHistory[i0], latHistory[i1], t - i0);
            float norm = Mathf.Clamp01((val + 90f) / 180f);
            int yLine = Mathf.Clamp(Mathf.RoundToInt(norm * (WaveH - 16)) + 8, 2, WaveH - 3);

            for (int y = 0; y < yLine; y++)
            {
                byte a = (byte)(Mathf.Pow((float)y / yLine, 1.8f) * 95f);
                px[y * WaveW + x] = new Color32(25, 200, 255, a);
            }
            for (int dy = -1; dy <= 1; dy++)
                px[(yLine + dy) * WaveW + x] = new Color32(130, 242, 255, 255);
        }

        waveTex.SetPixels32(px);
        waveTex.Apply();
    }

    RectTransform CreateCard(Transform parent, string name, Vector2 topCenterPos, Vector2 size, Sprite sprite)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(Image));
        go.transform.SetParent(parent, false);
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 1f);
        rt.anchorMax = new Vector2(0.5f, 1f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = topCenterPos;
        rt.sizeDelta = size;
        Image img = go.GetComponent<Image>();
        img.sprite = sprite;
        img.type = Image.Type.Sliced;
        return rt;
    }

    TMP_Text CreateText(Transform parent, string name, string text, Vector2 topLeftPos, Vector2 size, float fontSize, Color color, TextAlignmentOptions align, bool topAnchor)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(TextMeshProUGUI));
        go.transform.SetParent(parent, false);
        RectTransform rt = go.GetComponent<RectTransform>();
        if (align == TextAlignmentOptions.Center && topAnchor)
        {
            rt.anchorMin = new Vector2(0.5f, 1f);
            rt.anchorMax = new Vector2(0.5f, 1f);
            rt.pivot = new Vector2(0.5f, 1f);
        }
        else
        {
            rt.anchorMin = new Vector2(0f, 1f);
            rt.anchorMax = new Vector2(0f, 1f);
            rt.pivot = new Vector2(0f, 1f);
        }
        rt.anchoredPosition = topLeftPos;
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

    TMP_Text CreateStatCell(Transform parent, string label, string value, Vector2 pos)
    {
        CreateText(parent, label + "_L", label, pos, new Vector2(150, 18), 10, colMuted, TextAlignmentOptions.Left, true);
        return CreateText(parent, label + "_V", value, pos + new Vector2(0, -18), new Vector2(150, 28), 16, Color.white, TextAlignmentOptions.Left, true);
    }

    Image CreateRadialGauge(Transform parent, Vector2 offset, float size, Sprite ringSprite, Color fillCol)
    {
        GameObject bgObj = new GameObject("RingBG", typeof(RectTransform), typeof(Image));
        bgObj.transform.SetParent(parent, false);
        RectTransform bgRt = bgObj.GetComponent<RectTransform>();
        bgRt.anchoredPosition = offset;
        bgRt.sizeDelta = new Vector2(size, size);
        Image bgImg = bgObj.GetComponent<Image>();
        bgImg.sprite = ringSprite;
        bgImg.color = new Color(1f, 1f, 1f, 0.12f);

        GameObject fgObj = new GameObject("RingFill", typeof(RectTransform), typeof(Image));
        fgObj.transform.SetParent(parent, false);
        RectTransform fgRt = fgObj.GetComponent<RectTransform>();
        fgRt.anchoredPosition = offset;
        fgRt.sizeDelta = new Vector2(size, size);
        Image fgImg = fgObj.GetComponent<Image>();
        fgImg.sprite = ringSprite;
        fgImg.color = fillCol;
        fgImg.type = Image.Type.Filled;
        fgImg.fillMethod = Image.FillMethod.Radial360;
        fgImg.fillOrigin = (int)Image.Origin360.Top;
        fgImg.fillClockwise = true;
        fgImg.fillAmount = 0.5f;
        return fgImg;
    }

    Sprite CreateRoundedCardSprite(int w, int h, int r, Color bottomCol, Color topCol, Color borderCol, int borderPx)
    {
        Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
        Color[] px = new Color[w * h];
        for (int y = 0; y < h; y++)
        {
            float gy = (float)y / (h - 1);
            Color fill = Color.Lerp(bottomCol, topCol, gy);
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

    Sprite CreateRingSprite(int size, float innerR, float outerR)
    {
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        Color[] px = new Color[size * size];
        float half = size * 0.5f;
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float d = Vector2.Distance(new Vector2(x, y), new Vector2(half, half)) / half;
                float aOut = Mathf.Clamp01((outerR - d) * 35f);
                float aIn = Mathf.Clamp01((d - innerR) * 35f);
                px[y * size + x] = new Color(1f, 1f, 1f, aOut * aIn);
            }
        }
        tex.SetPixels(px);
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f));
    }

    Sprite CreateSheenSprite(int w, int h)
    {
        Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
        Color[] px = new Color[w * h];
        for (int y = 0; y < h; y++)
        {
            for (int x = 0; x < w; x++)
            {
                float diag = ((float)x / w) * 0.7f + ((float)y / h) * 0.3f;
                float streak = Mathf.Exp(-Mathf.Pow((diag - 0.58f) * 9f, 2f)) * 0.14f;
                float topGlow = Mathf.Pow((float)y / h, 5f) * 0.10f;
                px[y * w + x] = new Color(0.75f, 0.94f, 1f, streak + topGlow);
            }
        }
        tex.SetPixels(px);
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f));
    }
}