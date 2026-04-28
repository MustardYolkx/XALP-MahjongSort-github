using System;
using System.Collections;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class DailyADButton : MonoBehaviour
{
    [Header("UI 组件")]
    public Button rewardButton;
    public TextMeshProUGUI statusText;
    public TextMeshProUGUI buttonLabel;
    public TextMeshProUGUI countText;          // 新增：用于显示次数，如 "Remaining: 2/3"

    public Sprite claimImage_Disable;
    public Sprite claimImage_Enable;

    public int moneyAmout;
    public TextMeshProUGUI moneyAmoutText;
    [Header("设置")]
    private const string RewardSaveKey = "LastClaimTimestamp_DailyADAward_Money";
    private const string RewardCountKey = "TodayClaimCount_DailyADAward_Money"; // 新增：存储次数的 Key
    public int maxDailyLimit = 3;              // 新增：每日最大领取次数

    private Coroutine _adRetryCoroutine;

    public GameObject hintFloatText;
    private void Start()
    {
        
        rewardButton.onClick.AddListener(OnClickClaim);
        moneyAmoutText.text =$"+{moneyAmout}";
    }
    private void OnEnable()
    {
        StopAllCoroutines();
        StartCoroutine(RefreshTimerCoroutine());
    }
    private IEnumerator RefreshTimerCoroutine()
    {
        while (true)
        {
            UpdateUIState();
            yield return new WaitForSeconds(1.0f);
        }
    }

    private void UpdateUIState()
    {
        long lastClaimTime = GetLastClaimTimestamp();
        int currentCount = GetTodayClaimCount();

        // 1. 跨天逻辑判断
        bool isNewDay = TimeManager.Instance.IsNewDayFixed(lastClaimTime);

        // 如果跨天了，逻辑上的当前次数应视为 0
        if (isNewDay) currentCount = 0;

        // 2. 判断是否还能领取
        bool hasRemainingClicks = currentCount < maxDailyLimit;

        if (hasRemainingClicks)
        {
            rewardButton.interactable = true;
            buttonLabel.text = "Claim Award";
            statusText.text = "Award ready";
            statusText.color = Color.green;
            rewardButton.GetComponent<Image>().sprite = claimImage_Enable;
            // 更新次数显示
            if (countText != null)
                countText.text = $"Remaining: {maxDailyLimit - currentCount}/{maxDailyLimit}";
        }
        else
        {
            rewardButton.interactable = true;
            rewardButton.GetComponent<Image>().sprite = claimImage_Disable;
            buttonLabel.text = "Claimed";
            // 修改倒计时显示逻辑
            statusText.text = "Next refresh: " + GetTimeToNextDayFixedString();
            statusText.color = Color.gray;

            if (countText != null)
                countText.text = $"Remaining: 0/{maxDailyLimit}";
        }
    }
    private string GetTimeToNextDayFixedString()
    {
        // 获取当前固定时区的时间
        DateTime now = TimeManager.Instance.GetFixedZoneDateTime();
        // 计算该时区的明天 0 点
        DateTime nextDay = now.Date.AddDays(1);
        TimeSpan remaining = nextDay - now;

        return string.Format("{0:D2}:{1:D2}:{2:D2}",
            remaining.Hours,
            remaining.Minutes,
            remaining.Seconds);
    }
    //private string GetTimeToNextDayString()
    //{
    //    DateTime now = TimeManager.Instance.GetCurrentLocalDateTime();
    //    DateTime nextDay = now.Date.AddDays(1);
    //    TimeSpan remaining = nextDay - now;

    //    return string.Format("{0:D2}:{1:D2}:{2:D2}",
    //        remaining.Hours,
    //        remaining.Minutes,
    //        remaining.Seconds);
    //}

    public void OnClickClaim()
    {
        long lastClaimTime = GetLastClaimTimestamp();
        int currentCount = GetTodayClaimCount();

        // 只有在没领完 或者 已经到了新的一天时才允许点击
        bool canClick = TimeManager.Instance.IsNewDayFixed(lastClaimTime) || currentCount < maxDailyLimit;

        if (!canClick && lastClaimTime != 0)
        {
            GameObject floatTextObj = Instantiate(hintFloatText, UIManager.Instance.transform);
            FloatText textScr = floatTextObj.GetComponent<FloatText>();
            textScr.OnInit("Already claimed today");
            return;
        }
        

            ADReward();
    }

    private void ADReward()
    {
        if (_adRetryCoroutine != null) StopCoroutine(_adRetryCoroutine);
        _adRetryCoroutine = StartCoroutine(TryShowAdWithRetry(10, 0.5f));
    }

    public void OnCancelAdLoading()
    {
        if (_adRetryCoroutine != null)
        {
            StopCoroutine(_adRetryCoroutine);
            _adRetryCoroutine = null;
            Debug.Log("[Ads] 玩家主动取消了广告加载");
            GetComponentInParent<ShopPanel>().SwitchADLoadingPanel(false, true);
        }
    }

    private IEnumerator TryShowAdWithRetry(int maxRetries, float delay)
    {
        int currentTry = 0;
        bool isSuccess = false;

        if (GetComponentInParent<ShopPanel>() != null)
        {
            GetComponentInParent<ShopPanel>().SwitchADLoadingPanel(true, false, OnCancelAdLoading);
        }

        while (currentTry < maxRetries && !isSuccess)
        {
            currentTry++;
            bool waitCallback = true;

            AdManager.Instance.ShowRewardAd(
                "DailyADReward_Money",
                onSuccess: () => {
                    isSuccess = true;
                    waitCallback = false;

                    // --- 核心修改：保存逻辑 ---
                    ProcessClaimSuccess();

                    DataManager.Instance.AddPlayerDefualtData(PlayerDefualtDataType.Money, moneyAmout);
                },
                onFail: () => {
                    waitCallback = false;
                }
            );

            yield return new WaitUntil(() => !waitCallback);
            if (isSuccess) break;
            if (currentTry < maxRetries) yield return new WaitForSeconds(delay);
        }

        _adRetryCoroutine = null;
        if (GetComponentInParent<ShopPanel>() != null)
        {
            GetComponentInParent<ShopPanel>().SwitchADLoadingPanel(false, !isSuccess);
        }

        // 成功后立即手动刷一次UI
        UpdateUIState();
    }

    private void ProcessClaimSuccess()
    {
        long lastTime = GetLastClaimTimestamp();
        int count = GetTodayClaimCount();

        // 如果是新的一天，次数重置为 1，否则累加
        if (TimeManager.Instance.IsNewDayFixed(lastTime))
        {
            count = 1;
        }
        else
        {
            count++;
        }

        long now = TimeManager.Instance.GetCurrentUnixTime();
        PlayerPrefs.SetString(RewardSaveKey, now.ToString());
        PlayerPrefs.SetInt(RewardCountKey, count);
        PlayerPrefs.Save();
    }

    private long GetLastClaimTimestamp()
    {
        string val = PlayerPrefs.GetString(RewardSaveKey, "0");
        return long.Parse(val);
    }

    private int GetTodayClaimCount()
    {
        return PlayerPrefs.GetInt(RewardCountKey, 0);
    }
}