using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.Events;

public class TutorialController : MonoBehaviour
{
    public const string SeenKey = "WarehouseRobot.Tutorial.v1";

    [Header("Положение кнопки «Как играть» в MainMenuPanel")]
    public Vector2 buttonPosition = new Vector2(0f, -300f);
    public Vector2 buttonSize = new Vector2(420f, 65f);

    private readonly string[] steps =
    {
        "1 / 3 · УПРАВЛЕНИЕ\nУдерживайте экранную стрелку или клавиши WASD, чтобы двигать робота. Отпустите кнопку, чтобы остановиться.",
        "2 / 3 · ДОСТАВКА ПО ОДНОЙ\nПодъезжайте к коробке, робот берёт только одну коробку. Отвезите её в зону выхода, там засчитается доставка. Вторую коробку взять нельзя, пока первая не доставлена.",
        "3 / 3 · ОПАСНОСТЬ И ВЫХОД\nКрасная зона отнимает жизнь и возвращает робота на старт. Доставьте все коробки в зону выхода, чтобы победить."
    };

    private GameObject panel;
    private TMP_Text messageText;
    private TMP_Text nextLabel;
    private int index;

    public bool IsOpen => panel != null && panel.activeSelf;

    private void Start()
    {
        BuildTutorialPanel();
        BuildMenuButton();
        if (PlayerPrefs.GetInt(SeenKey, 0) == 0) Open();
    }

    private void BuildTutorialPanel()
    {
        Canvas canvas = GetComponentInParent<Canvas>();
        if (canvas == null) canvas = FindAnyObjectByType<Canvas>();
        if (canvas == null) { Debug.LogError("TutorialController: Canvas не найден"); return; }

        panel = new GameObject("TutorialPanel", typeof(RectTransform), typeof(Image), typeof(CanvasGroup));
        panel.transform.SetParent(canvas.transform, false);
        var rt = panel.GetComponent<RectTransform>();
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = rt.offsetMax = Vector2.zero;
        panel.GetComponent<Image>().color = new Color(0.02f, 0.03f, 0.06f, 0.85f);
        panel.AddComponent<PanelTransition>();

        var box = new GameObject("TutorialBox", typeof(RectTransform), typeof(Image));
        box.transform.SetParent(panel.transform, false);
        var boxRt = box.GetComponent<RectTransform>();
        boxRt.anchorMin = boxRt.anchorMax = new Vector2(0.5f, 0.5f);
        boxRt.sizeDelta = new Vector2(1000, 580);
        box.GetComponent<Image>().color = new Color(0.055f, 0.075f, 0.13f, 0.98f);

        MakeText(box.transform, "КАК ИГРАТЬ", 0, 220, 900, 60, 36);
        messageText = MakeText(box.transform, "", 0, 45, 900, 230, 26);

        Button nextBtn = MakeButton(box.transform, "Далее", 200, -200, 360, 70, Advance);
        nextLabel = nextBtn.GetComponentInChildren<TMP_Text>();
        MakeButton(box.transform, "Пропустить", -200, -200, 360, 70, Close);

        panel.SetActive(false);
    }

    private void BuildMenuButton()
    {
        var menuPanel = GameObject.Find("MainMenuPanel");
        if (menuPanel == null) { Debug.LogWarning("TutorialController: MainMenuPanel не найден"); return; }
        if (menuPanel.transform.Find("TutorialButton") != null) return;

        var go = new GameObject("TutorialButton", typeof(RectTransform), typeof(Image), typeof(Button));
        go.transform.SetParent(menuPanel.transform, false);
        var rt = go.GetComponent<RectTransform>();
        rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.sizeDelta = buttonSize;
        rt.anchoredPosition = buttonPosition;
        var img = go.GetComponent<Image>();
        img.color = new Color(0.16f, 0.55f, 0.75f, 0.98f);
        var btn = go.GetComponent<Button>();
        btn.targetGraphic = img;
        btn.onClick.AddListener(Open);
        MakeText(go.transform, "Как играть", 0, 0, buttonSize.x - 12, buttonSize.y - 8, 24);
    }

    public void Open()
    {
        if (panel == null) return;
        index = 0;
        panel.SetActive(true);
        panel.transform.SetAsLastSibling();
        Refresh();
    }

    public void Advance()
    {
        if (!IsOpen) return;
        if (index < steps.Length - 1) { index++; Refresh(); }
        else Close();
    }

    public void Close()
    {
        PlayerPrefs.SetInt(SeenKey, 1);
        PlayerPrefs.Save();
        if (panel != null) panel.SetActive(false);
    }

    private void Refresh()
    {
        if (messageText == null) return;
        messageText.text = steps[index];
        if (nextLabel != null)
            nextLabel.text = index == steps.Length - 1 ? "В меню" : "Далее";
    }

    private TMP_Text MakeText(Transform parent, string text, float x, float y, float w, float h, int size)
    {
        var go = new GameObject("Text", typeof(RectTransform), typeof(TextMeshProUGUI));
        go.transform.SetParent(parent, false);
        var rt = go.GetComponent<RectTransform>();
        rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.sizeDelta = new Vector2(w, h);
        rt.anchoredPosition = new Vector2(x, y);
        var tmp = go.GetComponent<TextMeshProUGUI>();
        tmp.text = text;
        tmp.fontSize = size;
        tmp.color = Color.white;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.raycastTarget = false;
        return tmp;
    }

    private Button MakeButton(Transform parent, string label, float x, float y, float w, float h, UnityAction action)
    {
        var go = new GameObject("Button_" + label, typeof(RectTransform), typeof(Image), typeof(Button));
        go.transform.SetParent(parent, false);
        var rt = go.GetComponent<RectTransform>();
        rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.sizeDelta = new Vector2(w, h);
        rt.anchoredPosition = new Vector2(x, y);
        var img = go.GetComponent<Image>();
        img.color = new Color(0.16f, 0.55f, 0.75f, 0.98f);
        var btn = go.GetComponent<Button>();
        btn.targetGraphic = img;
        if (action != null) btn.onClick.AddListener(action);
        MakeText(go.transform, label, 0, 0, w - 12, h - 8, 24);
        return btn;
    }
}