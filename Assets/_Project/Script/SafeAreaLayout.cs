using UnityEngine;

public sealed class SafeAreaLayout : MonoBehaviour
{
    [SerializeField] RectTransform content;

    Rect lastSafeArea;
    Vector2Int lastScreenSize;
    Vector2 lastCanvasSize;

    void LateUpdate()
    {
        var safeArea = Screen.safeArea;
        var screenSize = new Vector2Int(Screen.width, Screen.height);
        var canvasSize = ((RectTransform)content.parent).rect.size;
        if (safeArea == lastSafeArea && screenSize == lastScreenSize && canvasSize == lastCanvasSize)
            return;

        lastSafeArea = safeArea;
        lastScreenSize = screenSize;
        lastCanvasSize = canvasSize;

        var center = new Vector2(safeArea.center.x / screenSize.x, safeArea.center.y / screenSize.y);
        var safeWidth = canvasSize.x * safeArea.width / screenSize.x;
        var safeHeight = canvasSize.y * safeArea.height / screenSize.y;
        var designSize = content.sizeDelta;

        content.anchorMin = center;
        content.anchorMax = center;
        content.anchoredPosition = Vector2.zero;
        content.localScale = Vector3.one * Mathf.Min(1f, Mathf.Min(safeWidth / designSize.x, safeHeight / designSize.y));
    }
}
