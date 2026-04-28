using UnityEngine;

/// <summary>
/// 可在 Inspector / ScriptableObject 中配置的单步数据。
/// 运行时通过 ToRuntimeStep() 转换为带回调的 TutorialStep。
/// </summary>
[System.Serializable]
public class TutorialStepData
{
    [Header("挖孔来源")]
    public TutorialStep.HoleSourceType holeSource = TutorialStep.HoleSourceType.None;

    [Tooltip("ScreenRect 模式：中心(x,y) 和尺寸(z,w)，单位屏幕像素")]
    public Vector4 screenRect;

    [Tooltip("WorldObject 模式：目标 Transform")]
    public Transform worldTarget;

    [Tooltip("WorldObject 模式：包围盒向外扩展的像素数")]
    public Vector2 worldPadding;

    [Tooltip("UIRectTransform 模式：目标 RectTransform")]
    public RectTransform uiTarget;

    [Tooltip("UIRectTransform 模式：矩形向外扩展的像素数")]
    public Vector2 uiPadding;

    [Header("外观")]
    public float cornerRadius = 8f;
    public Color overlayColor = new Color(0, 0, 0, 0.75f);
    public float edgeSoftness = 4f;

    [Header("提示文字")]
    [TextArea(2, 4)] public string tipText;
    public Vector2 tipOffset = new Vector2(0, -60);

    /// <summary>转换为运行时 TutorialStep（可附加额外回调）</summary>
    public TutorialStep ToRuntimeStep(
        System.Action onEnter = null,
        System.Action onComplete = null)
    {
        return new TutorialStep
        {
            holeSource = holeSource,
            screenRect = screenRect,
            worldTarget = worldTarget,
            worldPadding = worldPadding,
            uiTarget = uiTarget,
            uiPadding = uiPadding,
            cornerRadius = cornerRadius,
            overlayColor = overlayColor,
            edgeSoftness = edgeSoftness,
            tipText = tipText,
            tipOffset = tipOffset,
            onEnter = onEnter,
            onComplete = onComplete,
        };
    }
}