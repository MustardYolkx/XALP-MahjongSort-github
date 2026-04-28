using DG.Tweening.Core.Easing;
using MahjongSortGame2D;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SkipLevelButton : MonoBehaviour
{
    // Start is called before the first frame update

    private Coroutine _adRetryCoroutine; // 用于记录正在运行的广告重试协程
    [SerializeField] private Button skipLevelButton;

    private void Start()
    {
        if (skipLevelButton == null)
        {
            skipLevelButton = GetComponent<Button>();
        }

        if (skipLevelButton != null)
        {
            skipLevelButton.onClick.AddListener(OnSkipButtonClick);
        }
    }
    public void OnSkipButtonClick()
    {
        if (_adRetryCoroutine != null) StopCoroutine(_adRetryCoroutine);
        _adRetryCoroutine = StartCoroutine(TryShowAdWithRetry(10, 0.5f));
    }
    #region Ad play
    /// <summary>
    /// 绑定到 UI 上的“取消加载”按钮
    /// </summary>
    public void OnCancelAdLoading()
    {
        if (_adRetryCoroutine != null)
        {
            StopCoroutine(_adRetryCoroutine);
            _adRetryCoroutine = null;
            Debug.Log("[Ads] 玩家主动取消了广告加载");

            // 如果你有加载动画或转圈，在这里关闭它
            GetComponentInParent<LevelPanel>().SwitchADLoadingPanel(false, true);
        }
    }

    private IEnumerator TryShowAdWithRetry(int maxRetries, float delay)
    {
        int currentTry = 0;
        bool isSuccess = false;

        // 显示等待界面/转圈 UI
        if (GetComponentInParent<LevelPanel>() != null)
        {

            GetComponentInParent<LevelPanel>().SwitchADLoadingPanel(true, false, OnCancelAdLoading);
        }

        while (currentTry < maxRetries && !isSuccess)
        {
            currentTry++;
            bool waitCallback = true;

            AdManager.Instance.ShowRewardAd(
                "skipLevel",
                onSuccess: () => {
                    isSuccess = true;
                    waitCallback = false;
                    
                },
                onFail: () => {
                    waitCallback = false;
                }
            );

            // 等待 SDK 回调
            yield return new WaitUntil(() => !waitCallback);

            if (isSuccess) break;

            if (currentTry < maxRetries)
            {
                yield return new WaitForSeconds(delay);
            }
        }

        if (!isSuccess)
        {
            Debug.Log("广告加载结束（失败或已达重试上限）");
        }

        // 无论成功还是失败，最后都要清理引用并关闭 UI
        // 循环结束后统一处理
        if (isSuccess)
        {
            // 1. 先执行逻辑
            MahjongGameManager2D.Instance.StopAllCoroutines();
            GameManager.Instance.AddLevel(1);
            MahjongGameManager2D.Instance.ResetLevel();

            // 2. 清理面板（趁着物体还没禁用）
            if (GetComponentInParent<LevelPanel>() != null)
            {
                GetComponentInParent<LevelPanel>().SwitchADLoadingPanel(false, false);
            }

            // 3. 最后再禁用自己
            _adRetryCoroutine = null;
            gameObject.SetActive(false);
        }
        else
        {
            // 失败处理
            _adRetryCoroutine = null;
            if (GetComponentInParent<LevelPanel>() != null)
            {
                GetComponentInParent<LevelPanel>().SwitchADLoadingPanel(false, true);
            }
        }
    }
    #endregion
}
