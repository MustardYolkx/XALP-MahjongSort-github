using System;

public interface BaseAD
{
    void Init();
    void SetJumpAD(bool enable);
    bool GetJumpAD();
    /// <summary>播放激励视频广告。onUserRewarded：激励视频用户已获得奖励时回调（建议在此发游戏内奖励），仅 Android 有区分。</summary>
    void ShowAD(Action<string> onSuccess = null, Action<string> onFail = null, Action<string> onUserRewarded = null);

    /// <summary>展示 Banner，position 为 "top" 或 "bottom"</summary>
    void ShowBanner(string position);
    void HideBanner();
    void DestroyBanner();
    /// <summary>展示插屏广告</summary>
    void ShowInterstitial(Action<string> onSuccess = null, Action<string> onFail = null);

    string GetAdId();
    string GetGAID();
    string GetAFID();
    void Dispose();
    void TryReportAFID();

    void ADSuccess(string json);
    void ADFail(string adUnitId);
}