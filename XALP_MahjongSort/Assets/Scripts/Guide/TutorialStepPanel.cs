using UnityEngine;
using UnityEngine.UI;

public class TutorialStepPanel : MonoBehaviour
{
    public string stepName; // 步骤的唯一标识
    [Header("配置此步骤要挖孔的目标")]

    public Transform targetTransform; // 可以是UI元素，也可以是场景2D物体



    [Header("挖孔参数 (如果想自动获取尺寸，请将 autoSize 设置为 true)")]
    public bool autoSize = true;
    public Vector2 holeSize = new Vector2(200, 200); // 手动设置时使用
    public float padding = 20f; // 挖孔比目标大一圈的边距

    public bool isCircle = true; // 圆孔还是方孔

    // 动态初始化接口
    public void Init(Transform target, Vector2 customSize, bool customIsCircle)
    {
        this.targetTransform = target;
        this.holeSize = customSize;
        this.isCircle = customIsCircle;
    }

    // 辅助方法，用于在运行时获取目标尺寸
    public Vector2 GetActualHoleSize(Camera cam)
    {
        if (autoSize && targetTransform != null)
        {
            if (targetTransform is RectTransform rectTrans)
            {
                // UI 元素的尺寸
                return rectTrans.rect.size + new Vector2(padding, padding);
            }
            else if (targetTransform.TryGetComponent<SpriteRenderer>(out SpriteRenderer sr))
            {
                // 2D 场景物体的尺寸，需要转换到屏幕空间
                Vector3 worldSize = sr.bounds.size;
                // 将世界大小转换为屏幕像素大小的近似值
                Vector3 screenPointA = cam.WorldToScreenPoint(sr.bounds.min);
                Vector3 screenPointB = cam.WorldToScreenPoint(sr.bounds.max);
                return new Vector2(Mathf.Abs(screenPointB.x - screenPointA.x), Mathf.Abs(screenPointB.y - screenPointA.y)) + new Vector2(padding, padding);
            }
            else
            {
                // 兜底，如果既不是UI也不是SpriteRenderer，就用默认尺寸
                return holeSize + new Vector2(padding, padding);
            }
        }
        return holeSize; // 如果autoSize为false，使用手动尺寸
    }
}