using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.Events;

public class AboutPanel : MonoBehaviour
{
    public Vector2 buttonPosition = new Vector2(0f, -380f);
    public Vector2 buttonSize = new Vector2(420f, 65f);

    private GameObject panel;

    public bool IsOpen => panel != null && panel.activeSelf;

    private void Start()
    {
        BuildPanel();
        BuildMenuButton();
    }

    private void BuildPanel()
    {
        Canvas canvas = GetComponentInParent<Canvas>();
        if (canvas == null) canvas = FindAnyObjectByType<Canvas>();
        if (canvas == null) { Debug.LogError("AboutPanel: Canvas не найден"); return; }

        panel = new GameObject("AboutPanelRoot", typeof(RectTransform), typeof(Image), typeof(CanvasGroup));
        panel.transform.SetParent(canvas.transform, false);
        var rt = panel.GetComponent<RectTransform>();
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = rt.offsetMax = Vector2.zero;
        panel.GetComponent<Image>().color = new Color(0.02f, 0.03f, 0.06f, 0.85f);
        panel.AddComponent<PanelTransition>();

        var box = new GameObject("AboutBox", typeof(RectTransform), typeof(Image));
        box.transform.SetParent(panel.transform, false);
        var boxRt = box.GetComponent<RectTransform>();
        boxRt.anchorMin = boxRt.anchorMax = new Vector2(0.5f, 0.5f);
        boxRt.sizeDelta = new Vector2(1000, 580);
        box.GetComponent<Image>().color = new Color(0.055f, 0.075f, 0.13f, 0.98f);

        MakeText(box.transform, "ОБ ИГРЕ", 0, 220, 900, 60, 36);

        string body =
            "WarehouseRobot · версия " + Application.version + "\n\n" +
            "Учебный проект ПП.ПМ.13, вариант 11 «Складской робот».\n" +
            "Учебная практика по подготовке игры к выпуску.\n\n" +
            "Автор: студент, выполняющий вариант 11.\n\n" +
            "Источники ресурсов:\n" +
            "• Спрайты Robot.png, Box.png, danger_zone.png, Door.png, Background.png: подготовлены для учебного проекта.\n" +
            "• Шрифт LiberationSans и TextMesh Pro: Unity Technologies, лицензия OFL.\n" +
            "• Звуковые сигналы: сгенерированы кодом AudioFeedback.cs.\n\n" +
            "Полный список авторов и лицензий: Release/CREDITS.md.";

        var bodyText = MakeText(box.transform, body, 0, 20, 920, 360, 20);
        bodyText.alignment = TextAlignmentOptions.TopLeft;

        MakeButton(box.transform, "Назад", 0, -230, 420, 65, Close);

        panel.SetActive(false);
    }

    private void BuildMenuButton()
    {
        var menuPanel = GameObject.Find("MainMenuPanel");
        if (menuPanel == null) { Debug.LogWarning("AboutPanel: MainMenuPanel не найден"); return; }
        if (menuPanel.transform.Find("AboutButton") != null) return;

        var go = new GameObject("AboutButton", typeof(RectTransform), typeof(Image), typeof(Button));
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
        MakeText(go.transform, "Об игре", 0, 0, buttonSize.x - 12, buttonSize.y - 8, 24);
    }

    public void Open()
    {
        if (panel == null) return;
        panel.SetActive(true);
        panel.transform.SetAsLastSibling();
    }

    public void Close()
    {
        if (panel != null) panel.SetActive(false);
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