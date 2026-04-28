using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 教程管理器（Inspector 配置版）。
/// 支持：
///   1. Inspector 直接配置内联步骤序列（无需额外资产）
///   2. 引用 TutorialSequenceAsset 资产播放
///   3. 代码动态构建步骤播放
/// </summary>
public class TutorialManager : MonoBehaviour
{
    // ── Inspector 配置区 ────────────────────────────────────────

    [Header("遮罩组件引用")]
    private TutorialOverlay overlay;

    [Header("在 Inspector 中直接编辑的序列列表")]
    [SerializeField] private List<InlineSequence> inlineSequences = new List<InlineSequence>();

    // ────────────────────────────────────────────────────────────
    /// <summary>可在 Inspector 中直接编辑、无需额外 Asset 的序列</summary>
    [System.Serializable]
    public class InlineSequence
    {
        [Tooltip("序列 ID，供 PlayById() 调用")]
        public string sequenceId;

        [Tooltip("是否在游戏启动后自动播放")]
        public bool playOnStart = false;

        [Tooltip("该序列的步骤列表")]
        public List<TutorialStepData> steps = new List<TutorialStepData>();
    }

    // ── 运行时状态 ──────────────────────────────────────────────
    private List<TutorialStep> _currentSteps = new List<TutorialStep>();
    private int _stepIndex;
    private bool _isTransitioning = false;
    private System.Action _onSequenceComplete;
    /// <summary>
    /// 外部调用：判定当前是否有教程正在播放
    /// </summary>
    public bool IsPlaying => _currentSteps != null && _stepIndex < _currentSteps.Count;
    // ── 单例 ────────────────────────────────────────────────────
    public static TutorialManager Instance { get; private set; }

    // ────────────────────────────────────────────────────────────
    #region Unity 生命周期

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else { Destroy(gameObject); return; }

        
    }

    private void Start()
    {
        // 自动播放标记了 playOnStart 的序列
        foreach (var seq in inlineSequences)
        {
            if (seq.playOnStart)
            {
                PlayById(seq.sequenceId);
                break; // 只自动播放第一个命中的
            }
        }
    }

    private void OnDestroy()
    {
        if (overlay != null)
            overlay.OnStepCompleted -= HandleStepCompleted;
    }

    #endregion

    // ────────────────────────────────────────────────────────────
    #region 公开接口 — Inspector 序列播放

    /// <summary>按序列 ID 播放 Inspector 中配置的 InlineSequence</summary>
    public void PlayById(string id, System.Action onComplete = null)
    {
        InlineSequence found = inlineSequences.Find(s => s.sequenceId == id);
        if (found == null)
        {
            Debug.LogWarning($"[TutorialManager] 未找到序列 ID: {id}");
            return;
        }
        PlayInlineSequence(found, onComplete);
    }

    /// <summary>按列表索引播放 InlineSequence</summary>
    public void PlayByIndex(int index, System.Action onComplete = null)
    {
        if (index < 0 || index >= inlineSequences.Count)
        {
            Debug.LogWarning($"[TutorialManager] 索引越界: {index}");
            return;
        }
        PlayInlineSequence(inlineSequences[index], onComplete);
    }

    #endregion

    // ────────────────────────────────────────────────────────────
    #region 公开接口 — ScriptableObject Asset 播放

    /// <summary>直接播放 TutorialSequenceAsset（配合 TutorialSequenceBinding 使用）</summary>
    public void PlayAsset(TutorialSequenceAsset asset, System.Action onComplete = null)
    {
        if (asset == null) return;
        var steps = new List<TutorialStep>();
        foreach (var data in asset.steps)
            steps.Add(data.ToRuntimeStep());
        PlaySequence(steps, onComplete);
    }

    /// <summary>通过 Binding 组件播放（自动注入场景对象引用）</summary>
    public void PlayBinding(TutorialSequenceBinding binding,
                            List<System.Action> onEnterCallbacks = null,
                            List<System.Action> onCompleteCallbacks = null,
                            System.Action onAllComplete = null)
    {
        if (binding == null) return;
        var steps = binding.BuildRuntimeSteps(onEnterCallbacks, onCompleteCallbacks);
        PlaySequence(steps, onAllComplete);
    }

    #endregion

    // ────────────────────────────────────────────────────────────
    #region 公开接口 — 代码动态构建（与之前相同）
    // 新增注册方法
    public void RegisterOverlay(TutorialOverlay newOverlay)
    {
        // 先取消旧的订阅
        if (overlay != null)
            overlay.OnStepCompleted -= HandleStepCompleted;

        overlay = newOverlay;
        overlay.OnStepCompleted += HandleStepCompleted;
    }
    public void PlaySequence(IEnumerable<TutorialStep> steps, System.Action onComplete = null)
    {
        _currentSteps.Clear();
        _currentSteps.AddRange(steps);
        _stepIndex = 0;
        _onSequenceComplete = onComplete;
        ShowCurrentStep();
    }

    public void PlaySingleStep(TutorialStep step, System.Action onComplete = null)
        => PlaySequence(new[] { step }, onComplete);

    public void HighlightUI(RectTransform target, string tip = "",
                            Vector2 padding = default, System.Action onComplete = null)
    {
        PlaySingleStep(new TutorialStep
        {
            holeSource = TutorialStep.HoleSourceType.UIRectTransform,
            uiTarget = target,
            uiPadding = padding,
            tipText = tip,
        }, onComplete);
    }

    public void HighlightWorldObject(Transform target, string tip = "",
                                     Vector2 padding = default, System.Action onComplete = null)
    {
        PlaySingleStep(new TutorialStep
        {
            holeSource = TutorialStep.HoleSourceType.WorldObject,
            worldTarget = target,
            worldPadding = padding,
            tipText = tip,
        }, onComplete);
    }

    public void HighlightScreenRect(Vector2 centerPx, Vector2 sizePx, string tip = "",
                                    System.Action onComplete = null)
    {
        PlaySingleStep(new TutorialStep
        {
            holeSource = TutorialStep.HoleSourceType.ScreenRect,
            screenRect = new Vector4(centerPx.x, centerPx.y, sizePx.x, sizePx.y),
            tipText = tip,
        }, onComplete);
    }
    // TutorialManager.cs
    public bool IsClickAllowed(Vector2 screenPos)
    {
        // 步骤切换过渡中：全部拦截
        if (_isTransitioning) return false;

        if (overlay == null || !overlay.gameObject.activeSelf) return true;
        return overlay.IsClickInHole(screenPos);
    }
    public void StopTutorial()
    {
        _currentSteps.Clear();
        _stepIndex = 0; // 重置索引
        if (overlay != null)
        {
            overlay.Hide();
        }
    }

    #endregion

    // ────────────────────────────────────────────────────────────
    #region 内部

    private void PlayInlineSequence(InlineSequence seq, System.Action onComplete)
    {
        var steps = new List<TutorialStep>();
        foreach (var data in seq.steps)
            steps.Add(data.ToRuntimeStep());
        PlaySequence(steps, onComplete);
    }

    private void ShowCurrentStep()
    {
        if (_stepIndex >= _currentSteps.Count)
        {
            overlay.Hide();
            _onSequenceComplete?.Invoke();
            return;
        }
        overlay.Show(_currentSteps[_stepIndex]);
    }

    private void HandleStepCompleted()
    {
        StartCoroutine(AdvanceStep(_currentSteps[_stepIndex].delayBeforeNextStep));
    }
    private IEnumerator AdvanceStep(float delay)
    {
        _isTransitioning = true;
        overlay.ClearForTransition(); // 不禁用 GameObject，只清空步骤

        if (delay > 0f)
            yield return new WaitForSeconds(delay);

        _isTransitioning = false;
        _stepIndex++;
        ShowCurrentStep();
    }
    #endregion
}