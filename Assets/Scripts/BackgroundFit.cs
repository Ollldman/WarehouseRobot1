using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class BackgroundFit : MonoBehaviour
{
    private SpriteRenderer sr;
    private Camera cam;
    private Vector2 baseSize;

    private void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        baseSize = sr.bounds.size;
        cam = Camera.main;
        if (cam == null) cam = FindAnyObjectByType<Camera>();
    }

    private void LateUpdate()
    {
        if (cam == null || !cam.orthographic) return;
        if (baseSize.x <= 0.01f || baseSize.y <= 0.01f) return;

        float visibleH = cam.orthographicSize * 2f;
        float visibleW = visibleH * cam.aspect;

        float scaleX = visibleW / baseSize.x;
        float scaleY = visibleH / baseSize.y;
        float s = Mathf.Max(scaleX, scaleY);

        transform.localScale = new Vector3(s, s, 1f);
    }
}