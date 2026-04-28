#if UNITY_ANDROID

using System;
using KBM.SDK.Helper;

public class AndroidAD : BaseAD
{
    private bool jumpAd;
    private string mAFID;
    private bool mHasSendAFID2Server;

    /// <summary>AFID 获取后可在此回调中上报到游戏服，由业务侧赋值，不依赖 GameGlobal。</summary>
    public Action<string> OnAFIDReadyToReport { get; set; }

    public void Init()
    {
        mAFID = SDKAPI.GetAFID();
        mHasSendAFID2Server = false;
    }
    
    public void SetJumpAD(bool enable)
    {
        jumpAd = enable;

    }
    public bool GetJumpAD()
    {
       return jumpAd;

    }
    
    /// <summary>
    /// 展示激励视频广告；回调通过 MainThreadSyncContext 派发到主线程，不依赖游戏侧 GameGlobal。
    /// </summary>
    /// <param name="onSuccess">广告关闭且视为展示成功时回调（参数为广告信息 JSON）</param>
    /// <param name="onFail">展示失败或未达发奖条件时回调（参数为 adUnitId）</param>
    /// <param name="onUserRewarded">激励视频：用户已获得奖励时回调（应在此发游戏内奖励；参数含 rewardLabel、rewardAmount 等）</param>
    public void ShowAD(Action<string> onSuccess = null, Action<string> onFail = null, Action<string> onUserRewarded = null)
    {
        void ShowAdSuccess(string adInfoJson)
        {
            MainThreadSyncContext.Current.Post(() => onSuccess?.Invoke(adInfoJson));
        }

        void ShowAdFail(string adUnitId)
        {
            MainThreadSyncContext.Current.Post(() => onFail?.Invoke(adUnitId));
        }

        void OnUserRewarded(string adInfoJson)
        {
            MainThreadSyncContext.Current.Post(() => onUserRewarded?.Invoke(adInfoJson));
        }

        var adListener = new ISDKAdListener
        {
            OnShowSuccess = ShowAdSuccess,
            OnShowFail = ShowAdFail,
            OnUserRewardedCallback = OnUserRewarded
        };
        SDKAPI.ShowAd(adListener);
    }
    
    /// <summary>
    /// 展示 Banner，position 为 "top" 或 "bottom"
    /// </summary>
    public void ShowBanner(string position)
    {
        SDKAPI.ShowBanner(position ?? "bottom");
    }

    public void HideBanner()
    {
        SDKAPI.HideBanner();
    }

    public void DestroyBanner()
    {
        SDKAPI.DestroyBanner();
    }

    /// <summary>
    /// 展示插屏广告
    /// </summary>
    public void ShowInterstitial(Action<string> onSuccess = null, Action<string> onFail = null)
    {
        SDKAPI.SetInterstitialDisplayCallback(onSuccess ?? (_ => { }), onFail ?? (_ => { }));
        SDKAPI.ShowInterstitial();
    }

    /// <summary>
    /// 获取 AppLovin 激励视频广告位 Id
    /// </summary>
    public string GetAdId()
    {
        return SDKAPI.GetApplovinAdId();
    }
    
    public string GetGAID()
    {
        return SDKAPI.GetGAID();
    }
    
    public string GetAFID()
    {
        if (!string.IsNullOrEmpty(mAFID))
            return mAFID;

        mAFID = SDKAPI.GetAFID();
        if (!string.IsNullOrEmpty(mAFID))
            return mAFID;
        
        return string.Empty;
    }
    
    public void Dispose()
    {
        OnAFIDReadyToReport = null;
    }

    /// <summary>
    /// 若当前已有 AFID 且尚未上报，则调用 OnAFIDReadyToReport 并标记已上报。
    /// 业务侧可在 Init 后或定时轮询时调用；无需依赖 GameGlobal.Timer。
    /// </summary>
    public void TryReportAFID()
    {
        if (mHasSendAFID2Server)
            return;

        if (!string.IsNullOrEmpty(mAFID))
        {
            SendAFID2Server();
            return;
        }
    }

    /// <summary>激励广告展示成功时的入口，业务侧可在子类重写或仅使用 ShowAD 的 onSuccess 回调。</summary>
    public void ADSuccess(string json) { }

    /// <summary>激励广告展示失败时的入口，业务侧可在子类重写或仅使用 ShowAD 的 onFail 回调。</summary>
    public void ADFail(string adUnitId) { }

    private void SendAFID2Server()
    {
        OnAFIDReadyToReport?.Invoke(mAFID);
        mHasSendAFID2Server = true;
    }
}

#endif