using System;

namespace KBM.SDK.Config
{
    [Serializable]
    public class ThinkDataConfig
    {
        public string thinkDataServerUrl;
        public string thinkDataAppId;
    }

    [Serializable]
    public class ChannelConfigData
    {
        // Login
        public bool enableFacebookLogin;
        public string facebookAppId;
        public string facebookClientToken;
        public bool developmentMode;

        // Google Login
        public bool enableGoogleLogin;
        public string googleWebClientId;
        /// <summary>true 使用 Credential Manager 新版接口（需 Android API 23+）；false 使用旧版 play-services-auth，便于回退。</summary>
        public bool useCredentialManagerForGoogleLogin;

        // AppsFlyer
        public bool enableAppsFlyer;
        public string appsFlyerDevKey;

        // AppLovin (MAX: SDK Key 写入 AAR/Manifest，Ad Unit ID 运行时传入)
        public bool enableAppLovin;
        public string appLovinSdkKey;
        public string appLovinRewardedVideoAdUnitId;
        public string appLovinBannerAdUnitId;
        public string appLovinInterstitialAdUnitId;
        /// <summary>AdMob App ID，使用 Google adapter 时必填，否则启动会崩溃；可先用测试 ID: ca-app-pub-3940256099942544~3347511713</summary>
        public string admobAppId;

        // Analytics
        public bool enableThinkData;
        public ThinkDataConfig thinkDataDev = new ThinkDataConfig();
        public ThinkDataConfig thinkDataRelease = new ThinkDataConfig();
        public bool enableFirebase;

        // Others
        public bool enableGuestLogin;
        public bool enablePayments;
        public bool enableCrashSight;
        public string crashSightAppId;
        public bool enableFairGuard;

        public void EnsureIntegrity()
        {
            if (thinkDataDev == null) thinkDataDev = new ThinkDataConfig();
            if (thinkDataRelease == null) thinkDataRelease = new ThinkDataConfig();
        }

        public ThinkDataConfig GetActiveThinkData()
        {
            return developmentMode ? thinkDataDev : thinkDataRelease;
        }
    }
}

