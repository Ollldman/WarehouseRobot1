using UnityEngine;

public class SafeAreaPanel : MonoBehaviour
{
    public bool simulateInsets;
    private RectTransform area, content;

    public RectTransform Initialize(RectTransform parent)
    {
        area = (RectTransform)transform;

        if (area != parent)
            area.SetParent(parent, false);

        var existing = transform.Find("SafeContent");
        if (existing != null)
            content = (RectTransform)existing;
        else
        {
            content = new GameObject("SafeContent", typeof(RectTransform)).GetComponent<RectTransform>();
            content.SetParent(area, false);
        }
        content.anchorMin = content.anchorMax = new Vector2(0.5f, 0.5f);
        content.sizeDelta = new Vector2(1280, 720);

        Apply();
        return content;
    }

    public void Apply()
    {
        if (content == null || Screen.width == 0 || Screen.height == 0) return;

        Rect safe = Screen.safeArea;
        if (simulateInsets)
            safe = new Rect(Screen.width * 0.08f, Screen.height * 0.05f,
                            Screen.width * 0.84f, Screen.height * 0.9f);

        ApplyRect(safe, new Vector2(Screen.width, Screen.height));
    }

    public void ApplyRect(Rect safe, Vector2 screen)
    {
        if (content == null || screen.x <= 0 || screen.y <= 0) return;

        // Если area — не Canvas, ему можно менять якоря (тогда он сам «сжимается» под safe rect).
        // Если area — сам Canvas, якоря менять нельзя (их держит CanvasScaler) — только скейлим контент.
        bool isCanvas = area.GetComponent<Canvas>() != null;
        if (!isCanvas && area.parent != null)
        {
            area.anchorMin = new Vector2(safe.xMin / screen.x, safe.yMin / screen.y);
            area.anchorMax = new Vector2(safe.xMax / screen.x, safe.yMax / screen.y);
            area.offsetMin = area.offsetMax = Vector2.zero;
        }

        // Размер SafeContent (1280×720) вписываем в доступную часть Canvas в ЛОГИЧЕСКИХ единицах Canvas.
        // CanvasScaler сам умножит на scaleFactor — поэтому считаем долю safe/screen, а не пиксели напрямую.
        RectTransform sizingParent = isCanvas ? area : (RectTransform)area.parent;
        if (sizingParent == null) return;

        float fractionX = safe.width / screen.x;
        float fractionY = safe.height / screen.y;
        float availableW = sizingParent.rect.width * fractionX;
        float availableH = sizingParent.rect.height * fractionY;
        float scale = Mathf.Min(availableW / 1280f, availableH / 720f);
        content.localScale = Vector3.one * scale;
    }

    private void LateUpdate() => Apply();
}