using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;

/// <summary>
/// 教程遮罩核心组件。
/// 挂载在全屏 Canvas（Screen Space Overlay，Sort Order 最高）下的 Image 上。
/// Inspector 中 Raycast Target = true。
///
/// 工作原理（就两件事）：
/// 1. ICanvasRaycastFilter.IsRaycastLocationValid
///    - 挖孔区域外：返回 true  → 遮罩拦截该点击（UI 和 2D Sprite 均被挡住）
///    - 挖孔区域内：返回 false → 点击完全穿透，下层物体原有逻辑正常执行
/// 2. Update 检测 Input.GetMouseButtonDown(0)
///    - 点击坐标在挖孔内 → 推进教程到下一步
///    - 点击坐标在挖孔外 → 什么都不做（已被步骤1拦截）
/// </summary>
[RequireComponent(typeof(Image))]
public class TutorialOverlay : MonoBehaviour, ICanvasRaycastFilter
{
    [Header("引用")]
    [SerializeField] private TMP_Text tipLabel;
    [SerializeField] private RectTransform tipContainer;

    [Header("遮罩 Shader")]
    [SerializeField] private Shader maskShader;

    // ── 运行时状态 ──────────────────────────────────────────────
    private Image _image;
    private Material _mat;
    private TutorialStep _current;
    private Camera _uiCamera;
    private Camera _worldCamera;

    // Shader 属性 ID 缓存
    private static readonly int PropHoleCenter = Shader.PropertyToID("_HoleCenter");
    private static readonly int PropHoleSize = Shader.PropertyToID("_HoleSize");
    private static readonly int PropHoleRadius = Shader.PropertyToID("_HoleRadius");
    private static readonly int PropEdgeSoft = Shader.PropertyToID("_EdgeSoft");
    private static readonly int PropColor = Shader.PropertyToID("_Color");

    public event System.Action OnStepCompleted;

    // ────────────────────────────────────────────────────────────
    #region Unity 生命周期

    private void Awake()
    {
        Init();
        // 每次场景加载时把自己注册到 TutorialManager
        if (TutorialManager.Instance != null)
            TutorialManager.Instance.RegisterOverlay(this);
    }

    private void LateUpdate()
    {
        if (_current == null) return;
        // 动态目标每帧更新挖孔位置和材质
        if (_current.holeSource == TutorialStep.HoleSourceType.WorldObject ||
            _current.holeSource == TutorialStep.HoleSourceType.UIRectTransform)
        {
            ApplyHoleToMaterial(_current);
        }
    }

    private void Update()
    {
        if (_current == null) return;
        if (!Input.GetMouseButtonDown(0)) return;

        Vector2 screenPos = Input.mousePosition;

        if (_current.holeSource == TutorialStep.HoleSourceType.None)
        {
            CompleteCurrentStep();
            return;
        }

        // anyClickToAdvance：有高亮但点任意位置推进
        if (_current.anyClickToAdvance)
        {
            CompleteCurrentStep();
            return;
        }

        // 默认：必须点击高亮区域才推进
        if (IsClickInHole(screenPos, _current))
            CompleteCurrentStep();
    }
    private System.Collections.IEnumerator CompleteNextFrame()
    {
        yield return null; // 等一帧
        CompleteCurrentStep();
    }
    #endregion

    // ────────────────────────────────────────────────────────────
    #region 初始化

    private void Init()
    {
        if (_mat != null) return;

        _image = GetComponent<Image>();

        Shader shader = maskShader != null ? maskShader : Shader.Find("UI/TutorialMask");
        if (shader == null)
        {
            Debug.LogError("[TutorialOverlay] 找不到 TutorialMask Shader！请在 Inspector 中手动赋值。");
            return;
        }

        _mat = new Material(shader);
        _image.material = _mat;
        _image.raycastTarget = true;

        _worldCamera = Camera.main;
        var canvas = GetComponentInParent<Canvas>();
        _uiCamera = canvas != null ? canvas.worldCamera : null;
    }

    #endregion

    // ────────────────────────────────────────────────────────────
    #region 公开接口

    public void Show(TutorialStep step)
    {
        Init();
        _current = step;

        // 不要在这里 SetActive，保持常驻显示
        gameObject.SetActive(true);

        ApplyHoleToMaterial(step);
        ApplyTipText(step);

        step.onEnter?.Invoke();
    }

    public void Hide()
    {
        _current = null;
        gameObject.SetActive(false);
        if (tipContainer != null) tipContainer.gameObject.SetActive(false);
    }
    // 过渡期间用：清空当前步骤但保持 GameObject 激活
    // 这样遮罩继续存在拦截点击，但不显示挖孔
    public void ClearForTransition()
    {
        _current = null;
        if (tipContainer != null) tipContainer.gameObject.SetActive(false);
        // 把遮罩颜色设为全屏不透明，挡住所有点击
        if (_mat != null)
            _mat.SetVector(PropHoleSize, Vector4.zero); // 挖孔尺寸设为0，视觉上无挖孔
    }
    #endregion

    // ────────────────────────────────────────────────────────────
    #region ICanvasRaycastFilter — 核心拦截逻辑

    /// <summary>
    /// 决定该屏幕坐标的点击是否能穿透这个遮罩 Image。
    /// 返回 true  = 遮罩拦截（UI 和 Sprite 均点不到）
    /// 返回 false = 遮罩放行（点击穿透到下层）
    /// </summary>
    public bool IsRaycastLocationValid(Vector2 screenPoint, Camera eventCamera)
    {
        if (_current == null) return false;

        // None 模式：全屏拦截
        if (_current.holeSource == TutorialStep.HoleSourceType.None) return true;

        var (center, size) = GetHoleScreenRect(_current);
        bool inHole = IsClickInHole(screenPoint, _current);
        //Debug.Log($"[Tutorial] click={screenPoint} holeCenter={center} holeSize={size} inHole={inHole}");
        // 挖孔区域内放行，挖孔区域外拦截
        return !IsClickInHole(screenPoint, _current);
    }

    #endregion

    // ────────────────────────────────────────────────────────────
    #region 挖孔坐标判定
    public bool IsClickInHole(Vector2 screenPos)
    {
        if (_current == null) return true;
        if (_current.holeSource == TutorialStep.HoleSourceType.None) return true;
        return IsClickInHole(screenPos, _current);
    }
    public bool IsClickInHole(Vector2 screenPos, TutorialStep step)
    {
        var (center, size) = GetHoleScreenRect(step);
        if (size == Vector2.zero) return false;

        Rect rect = new Rect(center - size * 0.5f, size);
        return rect.Contains(screenPos);
    }

    private (Vector2 center, Vector2 size) GetHoleScreenRect(TutorialStep step)
    {
        switch (step.holeSource)
        {
            case TutorialStep.HoleSourceType.ScreenRect:
                return (new Vector2(step.screenRect.x, step.screenRect.y),
                        new Vector2(step.screenRect.z, step.screenRect.w));

            case TutorialStep.HoleSourceType.WorldObject:
                return WorldObjectToScreen(step);

            case TutorialStep.HoleSourceType.UIRectTransform:
                return UIRectToScreen(step);

            default:
                return (Vector2.zero, Vector2.zero);
        }
    }

    private (Vector2 center, Vector2 size) WorldObjectToScreen(TutorialStep step)
    {
        if (step.worldTarget == null) return (Vector2.zero, Vector2.zero);

        Camera cam = _worldCamera != null ? _worldCamera : Camera.main;
        if (cam == null) return (Vector2.zero, Vector2.zero);

        Renderer rend = step.worldTarget.GetComponentInChildren<Renderer>();
        if (rend != null)
        {
            Bounds b = rend.bounds;
            Vector3 min = b.min, max = b.max;
            Vector3[] corners = {
                new Vector3(min.x, min.y, min.z),
                new Vector3(max.x, min.y, min.z),
                new Vector3(min.x, max.y, min.z),
                new Vector3(max.x, max.y, min.z),
                new Vector3(min.x, min.y, max.z),
                new Vector3(max.x, min.y, max.z),
                new Vector3(min.x, max.y, max.z),
                new Vector3(max.x, max.y, max.z),
            };

            Vector2 sMin = new Vector2(float.MaxValue, float.MaxValue);
            Vector2 sMax = new Vector2(float.MinValue, float.MinValue);
            foreach (var c in corners)
            {
                Vector2 sp = cam.WorldToScreenPoint(c);
                sMin = Vector2.Min(sMin, sp);
                sMax = Vector2.Max(sMax, sp);
            }

            sMin -= step.worldPadding;
            sMax += step.worldPadding;
            return ((sMin + sMax) * 0.5f, sMax - sMin);
        }
        else
        {
            Vector2 sp = cam.WorldToScreenPoint(step.worldTarget.position);
            Vector2 sz = new Vector2(60, 60) + step.worldPadding * 2;
            return (sp, sz);
        }
    }

    private (Vector2 center, Vector2 size) UIRectToScreen(TutorialStep step)
    {
        if (step.uiTarget == null) return (Vector2.zero, Vector2.zero);

        Vector3[] corners = new Vector3[4];
        step.uiTarget.GetWorldCorners(corners);

        Canvas canvas = step.uiTarget.GetComponentInParent<Canvas>();
        Canvas rootCanvas = canvas != null ? canvas.rootCanvas : null;

        Vector2 sMin = new Vector2(float.MaxValue, float.MaxValue);
        Vector2 sMax = new Vector2(float.MinValue, float.MinValue);

        foreach (var c in corners)
        {
            Vector2 sp;
            if (rootCanvas != null && rootCanvas.renderMode == RenderMode.ScreenSpaceCamera && _uiCamera != null)
                sp = _uiCamera.WorldToScreenPoint(c);
            else
                sp = new Vector2(c.x, c.y);
            sMin = Vector2.Min(sMin, sp);
            sMax = Vector2.Max(sMax, sp);
        }

        sMin -= step.uiPadding;
        sMax += step.uiPadding;
        return ((sMin + sMax) * 0.5f, sMax - sMin);
    }

    #endregion

    // ────────────────────────────────────────────────────────────
    #region 材质 & 提示文字

    private void ApplyHoleToMaterial(TutorialStep step)
    {
        if (_mat == null) return;

        var (center, size) = GetHoleScreenRect(step);

        _mat.SetVector(PropHoleCenter, new Vector4(center.x, center.y, 0, 0));
        _mat.SetVector(PropHoleSize, new Vector4(size.x, size.y, 0, 0));
        _mat.SetFloat(PropHoleRadius, step.cornerRadius);
        _mat.SetFloat(PropEdgeSoft, step.edgeSoftness);
        _mat.SetColor(PropColor, step.overlayColor);
    }

    private void ApplyTipText(TutorialStep step)
    {
        if (tipLabel == null || tipContainer == null) return;

        bool hasTip = !string.IsNullOrEmpty(step.tipText);
        tipContainer.gameObject.SetActive(hasTip);
        if (!hasTip) return;

        tipLabel.text = step.tipText;

        var (center, _) = GetHoleScreenRect(step);
        RectTransform canvasRect = GetComponentInParent<Canvas>().GetComponent<RectTransform>();
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            canvasRect, center + step.tipOffset, _uiCamera, out Vector2 localPos);
        tipContainer.localPosition = localPos;
    }

    #endregion

    // ────────────────────────────────────────────────────────────
    #region 内部

    private void CompleteCurrentStep()
    {
        if (_current == null) return; // 防止重复调用
        var step = _current;
        _current = null; // 先置空，防止 IsRaycastLocationValid 在切换期间用错位置
        step.onComplete?.Invoke();
        OnStepCompleted?.Invoke();
    }

    #endregion
}