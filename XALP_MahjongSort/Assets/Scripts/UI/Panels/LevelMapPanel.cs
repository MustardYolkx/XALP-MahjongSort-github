using DG.Tweening;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using UnityEngine;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.UI;

public class LevelMapPanel : BasePanel
{
    [Header("配置")]
    public GameObject levelButtonPrefab;
    public int totalLevels = 50; // 游戏总关卡
    public ScrollRect scrollRect;
    public GameObject buttonContainer;
    private int playerReachedLevel; // 玩家当前解锁的最高关卡
    [Header("平滑滚动配置")]
    public float scrollDuration = 1.5f; // 从底部滚动到目标关卡所需的时间（秒）
    public AnimationCurve scrollCurve = AnimationCurve.EaseInOut(0, 0, 1, 1); // 动画曲线，让滑动先慢后快再慢
    public override void OnInit(AsyncOperationHandle handle)
    {
        base.OnInit(handle);
        DataManager.Instance.OnPlayerDefualtDataChange += OnPlayerDataChange;
    }

    private void OnPlayerDataChange(DataManager manager)
    {
        playerReachedLevel = DataManager.Instance.GetPlayerDefualtData(PlayerDefualtDataType.Level);
        if (gameObject.activeInHierarchy)
        {
            // 2. 生成关卡
            GenerateLevelMap();

            // 3. 自动定位（需要延迟一帧等待 UI 刷新布局）
            StartCoroutine(FocusOnCurrentLevel());
        }
       
    }

    public override void OnOpen(params object[] args)
    {
        base.OnOpen(args);
        //AllLevelsData_SO allLevels = Resources.Load<AllLevelsData_SO>("SO/AllLevelsData/AllLevelsIndex");
        //totalLevels = allLevels.allLevels.Count;
        // 1. 模拟从本地加载数据
        playerReachedLevel = DataManager.Instance.GetPlayerDefualtData(PlayerDefualtDataType.Level);

        // 2. 生成关卡
        GenerateLevelMap();

        // 3. 自动定位（需要延迟一帧等待 UI 刷新布局）
        StartCoroutine(FocusOnCurrentLevel());
    }

    
    void GenerateLevelMap()
    {
        ResetPosition();
        // 清除旧的按钮（如果有）
        // 1. 彻底清空 Container (确保不受旧按钮影响)
        // 这里使用倒序删除，并先移出父物体防止 Layout 计算错误
        int childCount = buttonContainer.transform.childCount;
        for (int i = childCount - 1; i >= 0; i--)
        {
            Transform child = buttonContainer.transform.GetChild(i);
            child.SetParent(null); // 立即移出布局计算
            Destroy(child.gameObject);
        }
        // --- 第一步：清理与重置 ---

        scrollRect.StopMovement();
        scrollRect.content.anchoredPosition = Vector2.zero;
        scrollRect.verticalNormalizedPosition = 0;
        for (int i = 1; i <= totalLevels; i++)
        {
            GameObject btnObj = Instantiate(levelButtonPrefab, buttonContainer.transform);
           //LevelMapButton btnScript = btnObj.GetComponent<LevelMapButton>();

            // 如果当前循环的关卡 <= 玩家已解锁关卡，则设为已解锁
            bool isUnlocked = (i <= playerReachedLevel);
            //btnScript.Setup(i, isUnlocked);

            // 命名方便调试
            btnObj.name = "Level_" + i;

            // --- 核心修复代码段 ---

            // 1. 强制 Canvas 立即计算所有 layout (这步很重要)
            Canvas.ForceUpdateCanvases();

            // 2. 强制 Container 重新计算高度 (基于按钮)
            RectTransform containerRT = buttonContainer.GetComponent<RectTransform>();
            LayoutRebuilder.ForceRebuildLayoutImmediate(containerRT);

            // 3. 强制 Content 重新计算高度 (基于 Container)
            RectTransform contentRT = scrollRect.content;
            LayoutRebuilder.ForceRebuildLayoutImmediate(contentRT);
            // --- 第三步：强制布局刷新 (核心) ---
            // 先让 Canvas 知道物体变了
            Canvas.ForceUpdateCanvases();

            // 按顺序从内到外强制重建布局            
            LayoutRebuilder.ForceRebuildLayoutImmediate(scrollRect.content);
            // --- 第四步：定位 ---
            // 确保之前的协程已经停止，防止多个协程冲突
            StopAllCoroutines();
            StartCoroutine(FocusOnCurrentLevel());
            // --- 修复结束 ---
        }
    }
    void ResetPosition()
    {
        // 1. 立即重置滚动条位置为底部
        if (scrollRect != null)
        {
            scrollRect.StopMovement(); // 停止所有正在进行的滑动惯性
            scrollRect.verticalNormalizedPosition = 0;
        }

        // 2. 重置 Content 的本地坐标，防止偏移累加
        if (scrollRect.content != null)
        {
            scrollRect.content.anchoredPosition = Vector2.zero;
        }
    }
    IEnumerator FocusOnCurrentLevel()
    {
        //yield return new WaitForSeconds(0.1f);
        yield return new WaitForEndOfFrame();
        float startNormalizedPos = 0;
        int targetLevel = 0;
        //if (GameManager.Instance.GetTempLevel() == 0)
        //{
        //    targetLevel = playerReachedLevel;
        //}
        //else
        //{
        //    targetLevel = GameManager.Instance.GetTempLevel();
        //}
        if (totalLevels > 6)
        {
            // 基础位置计算
            startNormalizedPos = (float)(targetLevel - 1) / (totalLevels - 1);

            // set origin position little bit lower
            startNormalizedPos -= 0.05f;
        }
        scrollRect.verticalNormalizedPosition = Mathf.Clamp01(startNormalizedPos);
        yield return new WaitForEndOfFrame();
        //// 检查 ScrollRect 是否被销毁，或者所在物体是否被禁用
        //if (scrollRect == null || !scrollRect.gameObject.activeInHierarchy)
        //    yield break;

        float targetNormalizedPos = 0;
        if (totalLevels > 1)
        {
            // 基础位置计算
            targetNormalizedPos = (float)(targetLevel - 1) / (totalLevels - 1);

            // 加上偏移量，让视图往上走（目标关卡在视觉上就会变高）
            targetNormalizedPos -= 0.02f;
        }

        // 必须限制在 0-1 之间，防止滚过头报错
        targetNormalizedPos = Mathf.Clamp01(targetNormalizedPos);

        // 使用 DOTween 1秒内平滑滚动到目标位，并设置 Ease 效果
        scrollRect.DOVerticalNormalizedPos(targetNormalizedPos, 1.0f).SetEase(Ease.OutCubic);
        //scrollRect.verticalNormalizedPosition = Mathf.Clamp01(targetNormalizedPos);
    }
    

    public override void OnPause()
    {
        base.OnPause();
    }

    public override void OnResume()
    {
        base.OnResume();
        //GenerateLevelMap();
        //StartCoroutine(FocusOnCurrentLevel());
    }

    public override void OnClose()
    {
        base.OnClose();
        //ResetPosition();
    }

    public override void OnDestroy()
    {
        base.OnDestroy();
    }
}
