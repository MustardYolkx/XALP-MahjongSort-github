using UnityEngine;
#if UNITY_ANDROID
/// <summary>
/// 广告测试示例：激励视频、Banner、插屏及广告标识获取
/// </summary>
public class AdsExample : MonoBehaviour
{
    // ----- 激励视频 -----
    public void ShowRewardedAd()
    {
        if (Application.isEditor)
        {
            Debug.Log("[Ads] 激励视频需在 Android 设备或 Build 后测试，Editor 下仅打印日志。");
            return;
        }
        try
        {
            var listener = new ISDKAdListener
            {
                OnShowSuccess = info => Debug.Log("[Ads] 激励视频 关闭/成功: " + info),
                OnShowFail = id => Debug.LogWarning("[Ads] 激励视频 Fail: " + id),
                OnUserRewardedCallback = info => Debug.Log("[Ads] 激励视频 已发奖(可在此发游戏内奖励): " + info)
            };
            SDKAPI.ShowAd(listener);
        }
        catch (System.Exception e)
        {
            Debug.LogWarning("[Ads] 激励视频 调用异常: " + e.Message);
        }
    }

    // ----- Banner -----
    public void ShowBannerBottom()
    {
        SDKAPI.ShowBanner("bottom");
        Debug.Log("[Ads] Banner 展示位置: bottom");
    }

    public void ShowBannerTop()
    {
        SDKAPI.ShowBanner("top");
        Debug.Log("[Ads] Banner 展示位置: top");
    }

    public void HideBanner()
    {
        SDKAPI.HideBanner();
        Debug.Log("[Ads] Banner 已隐藏");
    }

    public void DestroyBanner()
    {
        SDKAPI.DestroyBanner();
        Debug.Log("[Ads] Banner 已销毁");
    }

    // ----- 插屏 -----
    public void ShowInterstitial()
    {
        if (Application.isEditor)
        {
            Debug.Log("[Ads] 插屏需在 Android 设备或 Build 后测试，Editor 下仅打印日志。");
            return;
        }
        try
        {
            SDKAPI.SetInterstitialDisplayCallback(
                onSuccess: adInfo => Debug.Log("[Ads] 插屏 Success: " + adInfo),
                onFail: adUnitId => Debug.LogWarning("[Ads] 插屏 Fail: " + adUnitId)
            );
            SDKAPI.ShowInterstitial();
            Debug.Log("[Ads] 已请求展示插屏");
        }
        catch (System.Exception e)
        {
            Debug.LogWarning("[Ads] 插屏 调用异常: " + e.Message);
        }
    }

    // ----- 广告/归因 ID -----
    public void GetIds()
    {
        Debug.Log("[Ads] ApplovinAdId: " + SDKAPI.GetApplovinAdId());
        Debug.Log("[Ads] GAID: " + SDKAPI.GetGAID());
        Debug.Log("[Ads] AFID: " + SDKAPI.GetAFID());
    }
}
#endif



