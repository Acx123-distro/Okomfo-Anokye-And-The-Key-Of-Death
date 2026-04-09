using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using TMPro;

/// <summary>
/// Shows a full-screen death overlay with Try Again and Quit. Works with no setup by building UI at runtime.
/// </summary>
public class DeathScreenUI : MonoBehaviour
{
    public static DeathScreenUI Instance { get; private set; }

    [SerializeField] private string deathMessage = "You died";
    [SerializeField] private bool buildRuntimeUIIfNeeded = true;

    private GameObject deathPanelRoot;
    private bool shown;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        if (buildRuntimeUIIfNeeded && deathPanelRoot == null)
            BuildRuntimeUI();
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }

    /// <summary>Call when the player dies (e.g. from Health).</summary>
    public static void ShowForPlayerDeath()
    {
        if (Instance == null)
        {
            var go = new GameObject("DeathScreenUI");
            go.AddComponent<DeathScreenUI>();
        }

        Instance?.Show();
    }

    private void Show()
    {
        if (shown) return;
        shown = true;

        Debug.Log(deathMessage);
        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        if (deathPanelRoot != null)
            deathPanelRoot.SetActive(true);
    }

    public void OnTryAgain()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void OnMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(0);
    }

    private void BuildRuntimeUI()
    {
        EnsureEventSystem();

        var canvasObj = new GameObject("DeathCanvas");
        canvasObj.transform.SetParent(transform, false);
        var canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 5000;
        var scaler = canvasObj.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight = 0.5f;
        canvasObj.AddComponent<GraphicRaycaster>();

        deathPanelRoot = new GameObject("DeathPanel");
        deathPanelRoot.transform.SetParent(canvasObj.transform, false);
        var panelRt = deathPanelRoot.AddComponent<RectTransform>();
        panelRt.anchorMin = Vector2.zero;
        panelRt.anchorMax = Vector2.one;
        panelRt.offsetMin = Vector2.zero;
        panelRt.offsetMax = Vector2.zero;
        var panelImg = deathPanelRoot.AddComponent<Image>();
        panelImg.color = new Color(0.06f, 0.04f, 0.08f, 0.94f);

        var font = Resources.Load<TMP_FontAsset>("Fonts & Materials/LiberationSans SDF");

        var titleGO = new GameObject("Title");
        titleGO.transform.SetParent(deathPanelRoot.transform, false);
        var titleRt = titleGO.AddComponent<RectTransform>();
        titleRt.anchorMin = new Vector2(0.5f, 0.62f);
        titleRt.anchorMax = new Vector2(0.5f, 0.62f);
        titleRt.sizeDelta = new Vector2(960, 140);
        var titleTmp = titleGO.AddComponent<TextMeshProUGUI>();
        if (font != null) titleTmp.font = font;
        titleTmp.text = deathMessage;
        titleTmp.fontSize = 58;
        titleTmp.alignment = TextAlignmentOptions.Center;
        titleTmp.color = Color.white;

        var row = new GameObject("Buttons");
        row.transform.SetParent(deathPanelRoot.transform, false);
        var rowRt = row.AddComponent<RectTransform>();
        rowRt.anchorMin = new Vector2(0.5f, 0.38f);
        rowRt.anchorMax = new Vector2(0.5f, 0.38f);
        rowRt.sizeDelta = new Vector2(720, 88);
        var h = row.AddComponent<HorizontalLayoutGroup>();
        h.spacing = 32f;
        h.childAlignment = TextAnchor.MiddleCenter;
        h.childControlWidth = true;
        h.childControlHeight = true;
        h.childForceExpandWidth = true;
        h.padding = new RectOffset(8, 8, 8, 8);

        CreateButton("Try again", row.transform, OnTryAgain, font);
        CreateButton("Main menu", row.transform, OnMainMenu, font);

        deathPanelRoot.SetActive(false);
    }

    private static void CreateButton(string label, Transform parent, UnityEngine.Events.UnityAction onClick, TMP_FontAsset font)
    {
        var go = new GameObject("Btn_" + label);
        go.transform.SetParent(parent, false);
        var img = go.AddComponent<Image>();
        img.color = new Color(0.22f, 0.18f, 0.32f, 1f);
        var btn = go.AddComponent<Button>();
        btn.targetGraphic = img;
        var colors = btn.colors;
        colors.highlightedColor = new Color(0.35f, 0.3f, 0.48f);
        colors.pressedColor = new Color(0.15f, 0.12f, 0.22f);
        btn.colors = colors;
        btn.onClick.AddListener(onClick);

        var le = go.AddComponent<LayoutElement>();
        le.minHeight = 72f;
        le.flexibleWidth = 1f;

        var txtGo = new GameObject("Text");
        txtGo.transform.SetParent(go.transform, false);
        var txtRt = txtGo.AddComponent<RectTransform>();
        txtRt.anchorMin = Vector2.zero;
        txtRt.anchorMax = Vector2.one;
        txtRt.offsetMin = Vector2.zero;
        txtRt.offsetMax = Vector2.zero;
        var tmp = txtGo.AddComponent<TextMeshProUGUI>();
        if (font != null) tmp.font = font;
        tmp.text = label;
        tmp.fontSize = 30;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.color = Color.white;
    }

    private static void EnsureEventSystem()
    {
        if (Object.FindFirstObjectByType<EventSystem>() != null)
            return;

        var es = new GameObject("EventSystem");
        es.AddComponent<EventSystem>();
        es.AddComponent<InputSystemUIInputModule>();
    }
}
