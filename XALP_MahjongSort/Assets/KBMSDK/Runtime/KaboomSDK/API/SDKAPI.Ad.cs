#if UNITY_ANDROID
public partial class SDKAPI
{
    #region ************************** Ad **************************

    /// <summary>
    /// 播放激励视频广告
    /// </summary>
    /// <param name="listener"></param>
    public static void ShowAd(ISDKAdListener listener)
    {
        _androidAPI?.CallStatic("ShowAd", listener);
    }

    /// <summary>
    /// 展示 Banner，position 为 "top" 或 "bottom"
    /// </summary>
    public static void ShowBanner(string position)
    {
        _androidAPI?.CallStatic("ShowBanner", position ?? "bottom");
    }

    /// <summary>
    /// 隐藏 Banner
    /// </summary>
    public static void HideBanner()
    {
        _androidAPI?.CallStatic("HideBanner");
    }

    /// <summary>
    /// 销毁 Banner
    /// </summary>
    public static void DestroyBanner()
    {
        _androidAPI?.CallStatic("DestroyBanner");
    }

    /// <summary>
    /// 设置插屏展示回调，再调用 ShowInterstitial
    /// </summary>
    public static void SetInterstitialDisplayCallback(System.Action<string> onSuccess, System.Action<string> onFail)
    {
        _androidAPI?.CallStatic("SetInterstitialDisplayCallback", new ISDKAdDisplayCallbackProxy(onSuccess, onFail));
    }

    /// <summary>
    /// 展示插屏广告
    /// </summary>
    public static void ShowInterstitial()
    {
        _androidAPI?.CallStatic("ShowInterstitial");
    }
    
    /// <summary>
    /// 获取 AppLovin 激励视频广告位 Id
    /// </summary>
    public static string GetApplovinAdId()
    {
        return _androidAPI?.CallStatic<string>("GetApplovinAdId");
    }

    /// <summary>
    /// 获取 Google Advertising ID
    /// </summary>
    public static string GetGAID()
    {
        return _androidAPI?.CallStatic<string>("GetGAID");
    }
    
    /// <summary>
    /// 获取 AppsFlyer ID
    /// </summary>
    public static string GetAFID()
    {
        return _androidAPI?.CallStatic<string>("GetAFID");
    }
    #endregion
}

/// <summary>
/// 供 Android ISDKAdDisplayCallback 使用的代理（插屏回调）
/// </summary>
internal class ISDKAdDisplayCallbackProxy : UnityEngine.AndroidJavaProxy
{
    private readonly System.Action<string> _onSuccess;
    private readonly System.Action<string> _onFail;

    public ISDKAdDisplayCallbackProxy(System.Action<string> onSuccess, System.Action<string> onFail)
        : base("com.kaboom.api.sdkinterface.ISDKAdDisplayCallback")
    {
        _onSuccess = onSuccess;
        _onFail = onFail;
    }

    public void ShowSuccess(string adInfoJson)
    {
        _onSuccess?.Invoke(adInfoJson);
    }

    public void ShowFail(string maxAdUnitId)
    {
        _onFail?.Invoke(maxAdUnitId);
    }
}
#endif
