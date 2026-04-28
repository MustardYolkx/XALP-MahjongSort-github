
using System;

/// <summary>
/// SDK配置
/// </summary>
[Serializable]
public class SDKConfig {
    /// <summary>
    /// SDK运行模式
    /// </summary>
    public ESDKRunMode runMode;

    /// <summary>
    /// Unity中接收SDK消息的物体的名字
    /// </summary>
    public string unityObjName;

    /// <summary>
    /// Unity中接收SDK消息的方法的名字
    /// </summary>
    public string unityFuncName;

    /// <summary>
    /// 是否允许SDK输出日志
    /// </summary>
    public bool enableLog;


    #region billing
    public bool enableBilling = false;
    /// <summary>
    /// 是否由SDK核销订单
    /// </summary>
    public bool enableSdkConfirmOrder;
    #endregion

    #region google
    
    public bool enableGoogle = false;
    /// <summary>
    /// Google Cloud后台Web应用客户端id
    /// </summary>
    public string accountGoogleWebClientId;
    /// <summary>
    /// 是否使用 Credential Manager 新版「使用 Google 账号登录」；false 则使用旧版 play-services-auth。仅 Android API 23+ 生效。
    /// </summary>
    public bool useCredentialManagerForGoogleLogin;

    #endregion


    #region thinkData
    /// <summary>
    /// 是否启用thinkData
    /// </summary>
    public bool enableThinkData = false;
    /// <summary>
    /// 数据上报服务器的地址
    /// </summary>
    public string analyticsServerUrl;

    /// <summary>
    /// 数数后台项目ID
    /// </summary>
    public string analyticsAppId; 

    #endregion


    #region applovin
    // AppLovin MAX：激励视频 / Banner / 插屏
    public bool enableApplovin = false;
    public string applovinAdId;
    public string applovinBannerAdUnitId;
    public string applovinInterstitialAdUnitId;
    #endregion

    #region appflyer
    // appflyer相关
    public bool enableAppsflyer = false;
    /// <summary>
    /// appflyer的devKey
    /// </summary>
    public string appsflyerDevKey; 
    #endregion

    #region adjust
    public bool enableAdjust = false;
    /// <summary>
    /// 是否屏蔽Adjust
    /// </summary>
    public bool disableAdjust;
    /// <summary>
    /// Facebook后台应用的AppId,Adjust用来做MIR
    /// </summary>
    public string adjustFBAppId;

    /// <summary>
    /// Adjust的appToken
    /// </summary>
    public string adjustAppToken;

    /// <summary>
    /// Adjust的登录事件码
    /// </summary>
    public string adjustLoginEvtCode;

    /// <summary>
    /// Adjust的内购事件码
    /// </summary>
    public string adjustIAPEvtCode;

    /// <summary>
    /// Adjust的广告事件码
    /// </summary>
    public string adjustIAAEvtCode;
    #endregion
} 

