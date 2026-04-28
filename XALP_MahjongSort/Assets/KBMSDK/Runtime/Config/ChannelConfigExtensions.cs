namespace KBM.SDK.Config
{
    public static class ChannelConfigExtensions
    {
        public static SDKConfig ToSDKConfig(this ChannelConfigData channelConfig, string unityObjName, string unityFuncName, bool enableSdkConfirmOrder = false, bool forceEnableLog = false)
        {
            var data = channelConfig ?? new ChannelConfigData();
            data.EnsureIntegrity();

            var selectedThinkData = data.enableThinkData ? data.GetActiveThinkData() : null;

            return new SDKConfig
            {
                unityObjName = unityObjName,
                unityFuncName = unityFuncName,
                
                // enableBilling = data.enableBilling,
                enableBilling = false,
                enableSdkConfirmOrder = enableSdkConfirmOrder,
                
                enableLog = forceEnableLog || data.developmentMode,
                runMode = data.developmentMode ? ESDKRunMode.Debug : ESDKRunMode.Product,
                
                enableThinkData = data.enableThinkData,
                analyticsServerUrl = selectedThinkData?.thinkDataServerUrl ?? string.Empty,
                analyticsAppId = selectedThinkData?.thinkDataAppId ?? string.Empty,
                
                accountGoogleWebClientId = data.enableGoogleLogin ? data.googleWebClientId : string.Empty,
                enableGoogle = data.enableGoogleLogin,
                useCredentialManagerForGoogleLogin = data.enableGoogleLogin, // 仅 Credential Manager，已移除旧版
                
                enableAdjust = false,
                // enableAdjust = data.enableAdjust,
                // adjustAppToken = data.enableAdjust ? data.adjustAppToken : string.Empty,
                // adjustLoginEvtCode = data.enableAdjust ? data.adjustLoginEvtCode : string.Empty,
                // adjustIAPEvtCode = data.enableAdjust ? data.adjustIAPEvtCode : string.Empty,
                // adjustIAAEvtCode = data.enableAdjust ? data.adjustIAAEvtCode : string.Empty,
                
                enableApplovin = data.enableAppLovin,
                applovinAdId = data.enableAppLovin ? data.appLovinRewardedVideoAdUnitId : string.Empty,
                applovinBannerAdUnitId = data.enableAppLovin ? data.appLovinBannerAdUnitId : string.Empty,
                applovinInterstitialAdUnitId = data.enableAppLovin ? data.appLovinInterstitialAdUnitId : string.Empty,
                
                enableAppsflyer = data.enableAppsFlyer,
                appsflyerDevKey = data.enableAppsFlyer ? data.appsFlyerDevKey : string.Empty,
            };
        }
    }
}

