using System;
using System.IO;
using KBM.SDK.Config;
using UnityEditor;
using UnityEngine;

/// <summary>
/// KBMSDK Channel Configuration Window
/// - Configure Facebook login parameters
/// - Apply to Android strings.xml and AndroidManifest.xml
/// - Revert to defaults
/// - Feature toggles (facebook login, development mode)
/// </summary>
public class KBMChannelConfigWindow : EditorWindow
{
    private const string ConfigPath = "Assets/KBMSDK/Editor/KBMChannelConfig.json";
    private const string RuntimeConfigPath = "Assets/KBMSDK/Resources/KBMChannelConfigRuntime.json";
    private ChannelConfigData _config;
    private Vector2 _scroll;

    [MenuItem("KBMSDK/Channel Config")] 
    public static void ShowWindow()
    {
        var window = GetWindow<KBMChannelConfigWindow>(false, "KBM Channel Config", true);
        window.minSize = new Vector2(520, 340);
        window.Show();
    }

    private void OnEnable()
    {
        LoadConfig();
    }

    private void LoadConfig()
    {
        if (File.Exists(ConfigPath))
        {
            try
            {
                _config = JsonUtility.FromJson<ChannelConfigData>(File.ReadAllText(ConfigPath));
            }
            catch
            {
                _config = new ChannelConfigData();
            }
        }
        else
        {
            _config = new ChannelConfigData();
        }
        if (_config == null) _config = new ChannelConfigData();
        _config.EnsureIntegrity();
    }

    private void SaveConfig()
    {
        var dir = Path.GetDirectoryName(ConfigPath);
        if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir)) Directory.CreateDirectory(dir);
        File.WriteAllText(ConfigPath, JsonUtility.ToJson(_config, true));
        SaveRuntimeConfig();
        AssetDatabase.Refresh();
    }

    private void SaveRuntimeConfig()
    {
        var dir = Path.GetDirectoryName(RuntimeConfigPath);
        if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir)) Directory.CreateDirectory(dir);
        File.WriteAllText(RuntimeConfigPath, JsonUtility.ToJson(_config, true));
#if UNITY_EDITOR
        ChannelConfigLoader.SetEditorOverride(_config);
#endif
    }

    private void OnGUI()
    {
        _scroll = EditorGUILayout.BeginScrollView(_scroll);

        EditorGUILayout.LabelField("Login", EditorStyles.boldLabel);
        _config.enableFacebookLogin = EditorGUILayout.ToggleLeft("Use Facebook Login", _config.enableFacebookLogin);
        using (new EditorGUI.DisabledScope(!_config.enableFacebookLogin))
        {
            EditorGUI.indentLevel++;
            _config.facebookAppId = EditorGUILayout.TextField("facebook_app_id", _config.facebookAppId);
            _config.facebookClientToken = EditorGUILayout.TextField("facebook_client_token", _config.facebookClientToken);
            EditorGUI.indentLevel--;
        }

        _config.enableGoogleLogin = EditorGUILayout.ToggleLeft("Use Google Login (Credential Manager，需 Android API 23+)", _config.enableGoogleLogin);
        using (new EditorGUI.DisabledScope(!_config.enableGoogleLogin))
        {
            EditorGUI.indentLevel++;
            _config.googleWebClientId = EditorGUILayout.TextField("google_web_client_id", _config.googleWebClientId);
            _config.useCredentialManagerForGoogleLogin = true; // 仅支持 Credential Manager，已移除旧版
            EditorGUI.indentLevel--;
        }

        EditorGUILayout.Space(10);
        EditorGUILayout.LabelField("Modes", EditorStyles.boldLabel);
        _config.developmentMode = EditorGUILayout.ToggleLeft("Development Mode (no real SDK calls)", _config.developmentMode);

        EditorGUILayout.Space(10);
        EditorGUILayout.LabelField("Attribution & Ads", EditorStyles.boldLabel);
        _config.enableAppsFlyer = EditorGUILayout.ToggleLeft("Use AppsFlyer", _config.enableAppsFlyer);
        using (new EditorGUI.DisabledScope(!_config.enableAppsFlyer))
        {
            EditorGUI.indentLevel++;
            _config.appsFlyerDevKey = EditorGUILayout.TextField("appsflyer_dev_key", _config.appsFlyerDevKey);
            EditorGUI.indentLevel--;
        }
        _config.enableAppLovin = EditorGUILayout.ToggleLeft("Use AppLovin (MAX)", _config.enableAppLovin);
        using (new EditorGUI.DisabledScope(!_config.enableAppLovin))
        {
            EditorGUI.indentLevel++;
            _config.appLovinSdkKey = EditorGUILayout.TextField("applovin_sdk_key", _config.appLovinSdkKey);
            _config.appLovinRewardedVideoAdUnitId = EditorGUILayout.TextField("激励视频 Ad Unit ID", _config.appLovinRewardedVideoAdUnitId);
            _config.appLovinBannerAdUnitId = EditorGUILayout.TextField("Banner Ad Unit ID", _config.appLovinBannerAdUnitId);
            _config.appLovinInterstitialAdUnitId = EditorGUILayout.TextField("插屏 Ad Unit ID", _config.appLovinInterstitialAdUnitId);
            EditorGUI.indentLevel--;
        }
        EditorGUILayout.LabelField("AdMob App ID (Google adapter 必填，否则启动崩溃)", EditorStyles.miniLabel);
        _config.admobAppId = EditorGUILayout.TextField("admob_app_id", _config.admobAppId);
        if (string.IsNullOrEmpty(_config.admobAppId))
            EditorGUILayout.HelpBox("未填写时将使用 Google 测试 ID，正式包请填写真实 AdMob App ID。", MessageType.None);

        EditorGUILayout.Space(10);
        EditorGUILayout.LabelField("Analytics", EditorStyles.boldLabel);
        _config.enableThinkData = EditorGUILayout.ToggleLeft("Use ThinkData", _config.enableThinkData);
        using (new EditorGUI.DisabledScope(!_config.enableThinkData))
        {
            EditorGUI.indentLevel++;
            EditorGUILayout.LabelField("Development", EditorStyles.miniLabel);
            EditorGUI.indentLevel++;
            _config.thinkDataDev.thinkDataServerUrl = EditorGUILayout.TextField("thinkdata_server_url", _config.thinkDataDev.thinkDataServerUrl);
            _config.thinkDataDev.thinkDataAppId = EditorGUILayout.TextField("thinkdata_app_id", _config.thinkDataDev.thinkDataAppId);
            EditorGUI.indentLevel--;
            EditorGUILayout.Space(5);
            EditorGUILayout.LabelField("Release", EditorStyles.miniLabel);
            EditorGUI.indentLevel++;
            _config.thinkDataRelease.thinkDataServerUrl = EditorGUILayout.TextField("thinkdata_server_url", _config.thinkDataRelease.thinkDataServerUrl);
            _config.thinkDataRelease.thinkDataAppId = EditorGUILayout.TextField("thinkdata_app_id", _config.thinkDataRelease.thinkDataAppId);
            EditorGUI.indentLevel--;
            EditorGUI.indentLevel--;
        }
        _config.enableFirebase = EditorGUILayout.ToggleLeft("Use Firebase (Android needs google-services.json)", _config.enableFirebase);

        EditorGUILayout.Space(10);
        EditorGUILayout.LabelField("Others", EditorStyles.boldLabel);
        _config.enableGuestLogin = EditorGUILayout.ToggleLeft("Enable Guest Login", _config.enableGuestLogin);
        _config.enablePayments = EditorGUILayout.ToggleLeft("Enable Payments (Google Play / Apple)", _config.enablePayments);
        _config.enableCrashSight = EditorGUILayout.ToggleLeft("Use CrashSight", _config.enableCrashSight);
        using (new EditorGUI.DisabledScope(!_config.enableCrashSight))
        {
            EditorGUI.indentLevel++;
            _config.crashSightAppId = EditorGUILayout.TextField("crashsight_app_id", _config.crashSightAppId);
            EditorGUI.indentLevel--;
        }
        _config.enableFairGuard = EditorGUILayout.ToggleLeft("Use FairGuard (anti-cheat)", _config.enableFairGuard);

        EditorGUILayout.Space(12);
        using (new EditorGUILayout.HorizontalScope())
        {
            if (GUILayout.Button("Apply to Android"))
            {
                ApplyToAndroid();
            }
            if (GUILayout.Button("Revert Defaults"))
            {
                if (EditorUtility.DisplayDialog("Revert Defaults", "This will remove Facebook, AppLovin and AdMob entries from AAR strings.xml and AndroidManifest.xml.", "Revert", "Cancel"))
                {
                    RevertDefaults();
                }
            }
            if (GUILayout.Button("Save Config"))
            {
                SaveConfig();
                EditorUtility.DisplayDialog("KBMSDK", "Configuration saved.", "OK");
            }
        }

        EditorGUILayout.Space(6);
        EditorGUILayout.HelpBox("Apply to Android: Facebook/AppLovin/AdMob 等渠道参数会写入 AAR 内 res/values/strings.xml，并在 AndroidManifest.xml 的 <application> 下添加对应 <meta-data>。使用 Google adapter 时必须配置 AdMob App ID。", MessageType.Info);

        EditorGUILayout.EndScrollView();
    }

    private void ApplyToAndroid()
    {
        if (_config.enableFacebookLogin)
        {
            if (string.IsNullOrEmpty(_config.facebookAppId) || string.IsNullOrEmpty(_config.facebookClientToken))
            {
                EditorUtility.DisplayDialog("KBMSDK", "Please fill facebook_app_id and facebook_client_token.", "OK");
                return;
            }

            KBMAndroidConfigUtil.UpsertFacebookStringsInAar(_config.facebookAppId, _config.facebookClientToken);
            KBMAndroidConfigUtil.UpsertFacebookMetaDataInManifest();
        }
        else
        {
            // If Facebook login is disabled, remove related entries
            KBMAndroidConfigUtil.RemoveFacebookStringsInAar();
            KBMAndroidConfigUtil.RemoveFacebookMetaDataFromManifest();
        }

        // AppLovin: SDK Key 写入 AAR + Manifest（与 Facebook 相同方式）
        if (_config.enableAppLovin)
        {
            if (string.IsNullOrEmpty(_config.appLovinSdkKey))
            {
                EditorUtility.DisplayDialog("KBMSDK", "请填写 applovin_sdk_key。", "OK");
                return;
            }
            KBMAndroidConfigUtil.UpsertAppLovinStringsInAar(_config.appLovinSdkKey);
            KBMAndroidConfigUtil.UpsertAppLovinMetaDataInManifest();
        }
        else
        {
            KBMAndroidConfigUtil.RemoveAppLovinStringsInAar();
            KBMAndroidConfigUtil.RemoveAppLovinMetaDataFromManifest();
        }

        // Google 登录：Web Client ID 写入 AAR，供原生 Init 时 fallback 读取（主来源仍为运行时 ChannelConfig）
        if (_config.enableGoogleLogin && !string.IsNullOrWhiteSpace(_config.googleWebClientId))
            KBMAndroidConfigUtil.UpsertGoogleWebClientIdInAar(_config.googleWebClientId.Trim());
        else
            KBMAndroidConfigUtil.RemoveGoogleWebClientIdFromAar();

        // AdMob: 使用 Google adapter 时必须在 Manifest 中声明 APPLICATION_ID，否则启动崩溃
        const string admobTestAppId = "ca-app-pub-3940256099942544~3347511713";
        string admobId = !string.IsNullOrWhiteSpace(_config.admobAppId) ? _config.admobAppId.Trim() : admobTestAppId;
        KBMAndroidConfigUtil.UpsertAdMobStringsInAar(admobId);
        KBMAndroidConfigUtil.UpsertAdMobMetaDataInManifest();
        if (string.IsNullOrWhiteSpace(_config.admobAppId))
            Debug.LogWarning("KBMSDK: admob_app_id 为空，已使用 Google 测试 ID，正式包请在 Channel Config 中填写真实 AdMob App ID。");

        // 其他渠道暂时只写入 facebook / AppLovin / AdMob，其余不处理
        // // Google Login (string only is sufficient for Unity Google Sign-In usage)
        // if (_config.enableGoogleLogin)
        // {
        //     if (string.IsNullOrEmpty(_config.googleWebClientId))
        //     {
        //         EditorUtility.DisplayDialog("KBMSDK", "Please fill google_web_client_id.", "OK");
        //         return;
        //     }
        //     KBMAndroidConfigUtil.UpsertString("google_web_client_id", _config.googleWebClientId);
        // }
        // else
        // {
        //     KBMAndroidConfigUtil.RemoveString("google_web_client_id");
        // }
        //
        // // AppsFlyer
        // if (_config.enableAppsFlyer)
        // {
        //     if (string.IsNullOrEmpty(_config.appsFlyerDevKey))
        //     {
        //         EditorUtility.DisplayDialog("KBMSDK", "Please fill appsflyer_dev_key.", "OK");
        //         return;
        //     }
        //     KBMAndroidConfigUtil.UpsertString("appsflyer_dev_key", _config.appsFlyerDevKey);
        //     KBMAndroidConfigUtil.UpsertMetaData("com.appsflyer.AF_DEV_KEY", "@string/appsflyer_dev_key");
        // }
        // else
        // {
        //     KBMAndroidConfigUtil.RemoveString("appsflyer_dev_key");
        //     KBMAndroidConfigUtil.RemoveMetaData("com.appsflyer.AF_DEV_KEY");
        // }
        //
        // // AppLovin
        // if (_config.enableAppLovin)
        // {
        //     if (string.IsNullOrEmpty(_config.appLovinSdkKey))
        //     {
        //         EditorUtility.DisplayDialog("KBMSDK", "Please fill applovin_sdk_key.", "OK");
        //         return;
        //     }
        //     KBMAndroidConfigUtil.UpsertString("applovin_sdk_key", _config.appLovinSdkKey);
        //     KBMAndroidConfigUtil.UpsertMetaData("applovin.sdk.key", "@string/applovin_sdk_key");
        // }
        // else
        // {
        //     KBMAndroidConfigUtil.RemoveString("applovin_sdk_key");
        //     KBMAndroidConfigUtil.RemoveMetaData("applovin.sdk.key");
        // }
        //
        // // ThinkData (store in strings for native reading if needed)
        // if (_config.enableThinkData)
        // {
        //     // Select config based on development mode
        //     var thinkDataConfig = _config.GetActiveThinkData();
        //     
        //     if (!string.IsNullOrEmpty(thinkDataConfig.thinkDataServerUrl))
        //         KBMAndroidConfigUtil.UpsertString("thinkdata_server_url", thinkDataConfig.thinkDataServerUrl);
        //     else
        //         KBMAndroidConfigUtil.RemoveString("thinkdata_server_url");
        //
        //     if (!string.IsNullOrEmpty(thinkDataConfig.thinkDataAppId))
        //         KBMAndroidConfigUtil.UpsertString("thinkdata_app_id", thinkDataConfig.thinkDataAppId);
        //     else
        //         KBMAndroidConfigUtil.RemoveString("thinkdata_app_id");
        // }
        // else
        // {
        //     KBMAndroidConfigUtil.RemoveString("thinkdata_server_url");
        //     KBMAndroidConfigUtil.RemoveString("thinkdata_app_id");
        // }

        // Firebase toggle saved only; reminder comment visible in UI.

        // Optional: write development mode symbol
        SetScriptingDefine("KBM_DEV_MODE", _config.developmentMode);

        SaveConfig();
        AssetDatabase.Refresh();
        EditorUtility.DisplayDialog("KBMSDK", "Android configuration updated.", "OK");
    }

    private void RevertDefaults()
    {
        _config = new ChannelConfigData();
        _config.EnsureIntegrity();

        KBMAndroidConfigUtil.RemoveFacebookStringsInAar();
        KBMAndroidConfigUtil.RemoveFacebookMetaDataFromManifest();

        KBMAndroidConfigUtil.RemoveString("google_web_client_id");

        KBMAndroidConfigUtil.RemoveString("appsflyer_dev_key");
        KBMAndroidConfigUtil.RemoveMetaData("com.appsflyer.AF_DEV_KEY");

        KBMAndroidConfigUtil.RemoveAppLovinStringsInAar();
        KBMAndroidConfigUtil.RemoveAppLovinMetaDataFromManifest();

        KBMAndroidConfigUtil.RemoveAdMobStringsInAar();
        KBMAndroidConfigUtil.RemoveAdMobMetaDataFromManifest();

        KBMAndroidConfigUtil.RemoveGoogleWebClientIdFromAar();

        KBMAndroidConfigUtil.RemoveString("thinkdata_server_url");
        KBMAndroidConfigUtil.RemoveString("thinkdata_app_id");

        SaveConfig();
        AssetDatabase.Refresh();
        EditorUtility.DisplayDialog("KBMSDK", "Reverted Facebook, AppLovin and AdMob entries.", "OK");
    }

    private static void SetScriptingDefine(string symbol, bool enable)
    {
        var buildTargetGroup = EditorUserBuildSettings.selectedBuildTargetGroup;
        var defines = PlayerSettings.GetScriptingDefineSymbolsForGroup(buildTargetGroup);
        var list = new System.Collections.Generic.HashSet<string>((defines ?? string.Empty).Split(new[] {';'}, StringSplitOptions.RemoveEmptyEntries));
        if (enable)
        {
            list.Add(symbol);
        }
        else
        {
            list.Remove(symbol);
        }
        var merged = string.Join(";", list);
        PlayerSettings.SetScriptingDefineSymbolsForGroup(buildTargetGroup, merged);
    }
}


