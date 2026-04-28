
using System;
using UnityEngine;

/// <summary>
/// 广告监听。激励视频：建议在 OnUserRewarded 下发游戏内奖励；OnShowSuccess 为广告关闭时回调。
/// </summary>
public class ISDKAdListener : AndroidJavaProxy
{
    public Action<string> OnShowSuccess;
    public Action<string> OnShowFail;
    /// <summary>激励视频：用户已获得奖励（含 rewardLabel/rewardAmount），应在此回调发游戏内奖励</summary>
    public Action<string> OnUserRewardedCallback;

    public ISDKAdListener() : base("com.kaboom.casual.ISDKAdListener")
    {
    }

    /// <summary>广告展示完成并关闭（激励视频建议以 OnUserRewarded 为准发奖）</summary>
    public void ShowSuccess(string adInfoJson)
    {
        OnShowSuccess?.Invoke(adInfoJson);
    }

    /// <summary>广告展示失败或未达发奖条件</summary>
    public void ShowFail(string maxAdUnitId)
    {
        OnShowFail?.Invoke(maxAdUnitId);
    }

    /// <summary>激励视频：用户已获得奖励，可在此下发游戏内奖励；adInfoJson 含 rewardLabel、rewardAmount 等</summary>
    public void OnUserRewarded(string adInfoJson)
    {
        OnUserRewardedCallback?.Invoke(adInfoJson);
    }
}