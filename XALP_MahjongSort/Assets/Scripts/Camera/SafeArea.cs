using UnityEngine;

[RequireComponent(typeof(RectTransform))]
public class SafeArea : MonoBehaviour
{
    private RectTransform panel;
    private Rect lastSafeArea = new Rect(0, 0, 0, 0);
    private Vector2Int lastScreenSize = new Vector2Int(0, 0);

    void Awake()
    {
        panel = GetComponent<RectTransform>();
        Refresh();
    }

    void Update()
    {
        // 每一帧检测屏幕方向或分辨率是否变化（比如手机横竖屏切换）
        if (lastSafeArea != Screen.safeArea || lastScreenSize.x != Screen.width || lastScreenSize.y != Screen.height)
        {
            Refresh();
        }
    }

    void Refresh()
    {
        lastSafeArea = Screen.safeArea;
        lastScreenSize.x = Screen.width;
        lastScreenSize.y = Screen.height;

        ApplySafeArea(lastSafeArea);
    }

    void ApplySafeArea(Rect r)
    {
        // 如果没有找到 RectTransform，就不做处理
        if (panel == null) return;

        // 计算锚点 (Anchor) 的归一化坐标
        // 也就是把像素坐标 (x, y, width, height) 转换成 0 到 1 之间的比例
        Vector2 anchorMin = r.position;
        Vector2 anchorMax = r.position + r.size;

        anchorMin.x /= Screen.width;
        anchorMin.y /= Screen.height;
        anchorMax.x /= Screen.width;
        anchorMax.y /= Screen.height;

        // 应用锚点
        panel.anchorMin = anchorMin;
        panel.anchorMax = anchorMax;

        // 重置偏移量，确保面板完全贴合锚点区域
        // 这是为了防止手动调整过 Left/Right/Top/Bottom 后导致的错位
        panel.offsetMin = Vector2.zero;
        panel.offsetMax = Vector2.zero;

        Debug.Log($"[SafeArea] Applied: {r} | Screen: {Screen.width}x{Screen.height}");
    }
}