using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class MultiplierSlider : MonoBehaviour
{
    [Header("UI References")]
    public RectTransform cursor;
    public RectTransform sliderArea;
    public RectTransform[] tierVisualGroups; // 4个档位的父物体
    public TextMeshProUGUI[] tierTexts;

    [Header("Movement Settings")]
    public float moveSpeed = 500f;
    private int direction = 1;
    private float width; // 边界值（半宽）
    private bool isMoving = true;

    [Header("Tier Boundaries (Distance from Center)")]
    public float tier1Boundary = 80f;
    public float tier2Boundary = 180f;
    public float tier3Boundary = 280f;

    private int[] maxGoldTiers = { 500, 400, 300, 200 };

    public void SetupTiers(int baseGold)
    {
        width = sliderArea.rect.width / 2f;

        // 1. 动态设置各档位 UI 的宽度和位置（包含左右对称逻辑）
        UpdateTierVisuals(width);

        // 2. 更新倍率文字显示（核心修改点：支持多个 Text）
        for (int i = 0; i < tierVisualGroups.Length; i++)
        {
            float multiplier = (float)maxGoldTiers[i] / baseGold;
            string multiplierStr = $"x{multiplier:F1}";

            // 获取该档位组下所有的 TextMeshProUGUI 组件（包括左右两边的）
            TextMeshProUGUI[] texts = tierVisualGroups[i].GetComponentsInChildren<TextMeshProUGUI>(true);
            foreach (var t in texts)
            {
                t.text = multiplierStr;
            }
        }

        isMoving = true;
    }
    //private void UpdateTierVisuals()
    //{
    //    // Tier 1: 占据中心 [-t1, t1]，总宽是边界的2倍
    //    SetRect(tierVisualGroups[0], 0, tier1Boundary * 2);

    //    // Tier 2: 占据 [t1, t2] 和 [-t2, -t1]
    //    // 这里的视觉处理建议：让 tierVisualGroups[1] 跨越整个范围，
    //    // 或者你手动在左右各放一个图片。代码只负责调整它们的宽度。
    //    float w2 = tier2Boundary - tier1Boundary;
    //    // 这里仅为演示逻辑，具体取决于你的 UI 结构
    //}

    private void SetRect(RectTransform rect, float posX, float w)
    {
        if (rect == null) return;
        rect.sizeDelta = new Vector2(w, rect.sizeDelta.y);
        rect.anchoredPosition = new Vector2(posX, 0);
    }

    void Update()
    {
        if (!isMoving) return;

        float currentX = cursor.anchoredPosition.x;
        float nextX = currentX + (moveSpeed * direction * Time.unscaledDeltaTime);

        // 使用计算出来的 width 进行碰撞检测
        if (Mathf.Abs(nextX) >= width)
        {
            direction *= -1;
            nextX = Mathf.Clamp(nextX, -width, width);
        }

        cursor.anchoredPosition = new Vector2(nextX, 0);
    }

    public int GetCurrentMaxGold()
    {
        float dist = Mathf.Abs(cursor.anchoredPosition.x);
        if (dist <= tier1Boundary) return maxGoldTiers[0];
        if (dist <= tier2Boundary) return maxGoldTiers[1];
        if (dist <= tier3Boundary) return maxGoldTiers[2];
        return maxGoldTiers[3];
    }

    public void StopMoving() => isMoving = false;
    public void StartMoving() => isMoving =true;

    #region Set Tier
    private void UpdateTierVisuals(float halfWidth)
    {
        // Tier 1: 中心档位
        SetRect(tierVisualGroups[0], 0, tier1Boundary * 2, false);

        // Tier 2: 对称档位
        float w2 = tier2Boundary - tier1Boundary;
        float pos2 = tier1Boundary + (w2 / 2f);
        SetRect(tierVisualGroups[1], pos2, w2, true);

        // Tier 3: 对称档位
        float w3 = tier3Boundary - tier2Boundary;
        float pos3 = tier2Boundary + (w3 / 2f);
        SetRect(tierVisualGroups[2], pos3, w3, true);

        // Tier 4: 边缘对称档位
        float w4 = halfWidth - tier3Boundary;
        float pos4 = tier3Boundary + (w4 / 2f);
        SetRect(tierVisualGroups[3], pos4, w4, true);
    }

    private void SetRect(RectTransform group, float posX, float width, bool isSymmetric)
    {
        if (group == null) return;

        if (isSymmetric && group.childCount >= 2)
        {
            // 自动排列左右两个部分
            RectTransform leftPart = group.GetChild(0).GetComponent<RectTransform>();
            RectTransform rightPart = group.GetChild(1).GetComponent<RectTransform>();

            // 设置宽度（针对具体的 Image 容器）
            leftPart.sizeDelta = new Vector2(width, leftPart.sizeDelta.y);
            rightPart.sizeDelta = new Vector2(width, rightPart.sizeDelta.y);

            // 设置对称位置
            leftPart.anchoredPosition = new Vector2(-posX, 0);
            rightPart.anchoredPosition = new Vector2(posX, 0);
        }
        else
        {
            // Tier 1 逻辑
            RectTransform centerPart = group.GetChild(0).GetComponent<RectTransform>();
            centerPart.sizeDelta = new Vector2(width, centerPart.sizeDelta.y);
            centerPart.anchoredPosition = Vector2.zero;
        }
    }
    #endregion
}