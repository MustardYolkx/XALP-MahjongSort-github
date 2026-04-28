using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 在 Project 面板中创建的教程序列资产。
/// 右键 → Create → Tutorial → Sequence Asset
/// </summary>
[CreateAssetMenu(menuName = "Tutorial/Sequence Asset", fileName = "TutorialSequence_New")]
public class TutorialSequenceAsset : ScriptableObject
{
    [Tooltip("序列唯一 ID，用于 TutorialManager.PlayById() 调用")]
    public string sequenceId;

    [Tooltip("该序列的步骤列表")]
    public List<TutorialStepData> steps = new List<TutorialStepData>();
}