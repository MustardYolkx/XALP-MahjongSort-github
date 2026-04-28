using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 挂载在场景中，把 ScriptableObject 里的步骤绑定到场景内的实际对象。
/// 按步骤索引对应，留空表示沿用 Asset 中的配置。
/// </summary>
public class TutorialSequenceBinding : MonoBehaviour
{
    [System.Serializable]
    public class StepBinding
    {
        [Tooltip("对应 Asset 中的步骤索引（从 0 开始）")]
        public int stepIndex;

        [Tooltip("覆盖 worldTarget（可不填）")]
        public Transform worldTargetOverride;

        [Tooltip("覆盖 uiTarget（可不填）")]
        public RectTransform uiTargetOverride;
    }

    [Tooltip("要绑定的序列资产")]
    public TutorialSequenceAsset asset;

    [Tooltip("按步骤索引覆盖场景对象引用")]
    public List<StepBinding> bindings = new List<StepBinding>();

    /// <summary>
    /// 将 Asset 的步骤列表合并场景绑定后，转换为运行时 TutorialStep 列表。
    /// </summary>
    public List<TutorialStep> BuildRuntimeSteps(
        List<System.Action> onEnterCallbacks = null,
        List<System.Action> onCompleteCallbacks = null)
    {
        if (asset == null)
        {
            Debug.LogWarning($"[TutorialSequenceBinding] asset 未赋值，位于 {gameObject.name}");
            return new List<TutorialStep>();
        }

        // 建立 index → binding 的快速查找
        var bindingMap = new Dictionary<int, StepBinding>();
        foreach (var b in bindings)
            bindingMap[b.stepIndex] = b;

        var result = new List<TutorialStep>();
        for (int i = 0; i < asset.steps.Count; i++)
        {
            TutorialStepData data = asset.steps[i];

            // 应用场景绑定（覆盖）
            if (bindingMap.TryGetValue(i, out StepBinding bind))
            {
                if (bind.worldTargetOverride != null)
                    data.worldTarget = bind.worldTargetOverride;
                if (bind.uiTargetOverride != null)
                    data.uiTarget = bind.uiTargetOverride;
            }

            System.Action onEnter = (onEnterCallbacks != null && i < onEnterCallbacks.Count) ? onEnterCallbacks[i] : null;
            System.Action onComplete = (onCompleteCallbacks != null && i < onCompleteCallbacks.Count) ? onCompleteCallbacks[i] : null;

            result.Add(data.ToRuntimeStep(onEnter, onComplete));
        }
        return result;
    }
}