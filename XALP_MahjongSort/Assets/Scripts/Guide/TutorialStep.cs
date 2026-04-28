using UnityEngine;

/// <summary>
/// 描述教程的一个步骤：挖孔位置来源、提示文字、点击后回调等
/// </summary>
[System.Serializable]
public class TutorialStep
{
    public enum HoleSourceType
    {
        None,           // 无挖孔（全屏遮挡，点击任意位置继续）
        ScreenRect,     // 直接给屏幕坐标矩形
        WorldObject,    // 跟随场景中的 Transform（会自动换算到屏幕坐标）
        UIRectTransform // 跟随 UI RectTransform
    }

    [Header("挖孔来源")]
    public HoleSourceType holeSource = HoleSourceType.None;

    [Tooltip("HoleSource = ScreenRect 时使用：中心点(x,y)和尺寸(z,w)，单位像素")]
    public Vector4 screenRect;          // (centerX, centerY, width, height)

    [Tooltip("HoleSource = WorldObject 时使用")]
    public Transform worldTarget;

    [Tooltip("WorldObject 模式下：在世界坐标包围盒基础上向外扩展的像素数")]
    public Vector2 worldPadding = Vector2.zero;

    [Tooltip("HoleSource = UIRectTransform 时使用")]
    public RectTransform uiTarget;

    [Tooltip("UIRectTransform 模式下：在 UI 矩形基础上向外扩展的像素数")]
    public Vector2 uiPadding = Vector2.zero;

    [Header("外观")]
    [Tooltip("挖孔圆角半径（像素）")]
    public float cornerRadius = 8f;

    [Tooltip("遮罩颜色（alpha 控制不透明度）")]
    public Color overlayColor = new Color(0, 0, 0, 0.75f);

    [Tooltip("孔边缘软化宽度（像素）")]
    public float edgeSoftness = 4f;

    [Header("提示文字（可选）")]
    [TextArea] public string tipText;

    [Tooltip("提示文字相对于挖孔区域的偏移（像素）")]
    public Vector2 tipOffset = new Vector2(0, -60);

    [Tooltip("true = 有高亮但点击任意位置推进；false = 必须点击高亮区域才推进")]
    public bool anyClickToAdvance = false;

    [Header("回调")]

    [Tooltip("完成该步骤后，显示下一步前的延迟时间（秒）")]
    public float delayBeforeNextStep = 0f;
    /// <summary>进入该步骤时触发</summary>
    public System.Action onEnter;
    /// <summary>完成该步骤（点击命中）时触发，返回 true 表示消耗事件</summary>
    public System.Action onComplete;
}