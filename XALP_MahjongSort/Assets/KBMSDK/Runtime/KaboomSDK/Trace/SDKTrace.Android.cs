#if UNITY_ANDROID

using System;
using System.Collections.Generic;
using KBM.SDK.Config;
using KBM.SDK.Helper;
using LitJson;
using UnityEngine;

public class SDKTraceAndroid : SDKTraceBase
{
    public override void Init()
    {
        // var sdkJenkinsSetting = JsonHelper.ToObject<SDKJenkinsSetting>(Resources.Load<TextAsset>("SdkConfig").text);
        
        var channelConfig = ChannelConfigLoader.Load();
        SDKConfig cfg = channelConfig.ToSDKConfig("Init", "OnAndroidCallback", enableSdkConfirmOrder: false, forceEnableLog: true);
        // cfg.adjustAppToken = "g6ym9asgqccg";
        // cfg.adjustLoginEvtCode = "hgnj7n";
        // cfg.enableSdkConfirmOrder = false;
        // cfg.accountGoogleWebClientId = "283580223652-94ofs3pfh93qk5l703qp29qffr2cv8uf.apps.googleusercontent.com";
        // cfg.adjustFBAppId = "3685594008379693";
        // cfg.adjustIAAEvtCode = "rsp3cm";
        // cfg.adjustIAPEvtCode = "aqy2pt";
        // cfg.disableAdjust = sdkJenkinsSetting.DisableAdjust;
        // cfg.disableAdjust = true;
        // cfg.applovinAdId = "b549b08eee2dc4f8";

        // SDKAPI.InitException(true, true);
        SDKAPI.InitException(false, false);

        // 已移入SDK内部，数数初始化完后立即启动自动采集，然后再初始化其他SDK
        // SDKAPI.EnableAutoTrack();
        
        SDKAPI.Init(JsonMapper.ToJson(cfg));
        
        ISDKDynamicSuperPropertyGetter tmpPropertyGetter = new ISDKDynamicSuperPropertyGetter();
        tmpPropertyGetter.OnGetPropertiesJson = OnGetPropertiesJson;
        SDKAPI.SetDynamicSuperProperties(tmpPropertyGetter);

        UserSetOnce_InstallTime();
    }
    
    /// <summary>
    /// 版本验证
    /// </summary>
    public override void VersionCheck()
    {
        SDKAPI.Track("version_check");
    }

    /// <summary>
    /// 开始热更新
    /// </summary>
    public override void UpdateStart()
    {
        SDKAPI.Track("update_start");
    }

    /// <summary>
    /// 完成热更新
    /// </summary>
    public override void UpdateEnd()
    {
        SDKAPI.Track("update_end");
    }

    /// <summary>
    /// 游戏初始化开始
    /// </summary>
    public override void InitializationStart()
    {
        SDKAPI.Track("initialization_start");
    }

    /// <summary>
    /// 游戏初始化结束
    /// </summary>
    public override void InitializationEnd()
    {
        SDKAPI.Track("initialization_end");
    }

    /// <summary>
    /// 成功进入登录界面
    /// </summary>
    public override void EnterLoginStatus()
    {
        SDKAPI.Track("enter_login_status");
    }
    
    /// <summary>
    /// 上报事件
    /// </summary>
    /// <param name="evt"></param>
    public override void Trace(string evt)
    {
        SDKAPI.Track(evt);
    }
    
    #region ################################### Private ###################################
    
    // 退出app或退后台节点,初始为loading界面
    // private const string endPoint = "UILoading";
    
    // 事件的动态公共属性
    private const string PROP_PLAYER_LEVEL = "player_level";
    private const string PROP_ENERGY = "energy";
    // 最大通过主线章节id
    private const string PROP_MAX_NORMAL_CHAPTER_ID = "max_normalChapter_id";
    // 爬塔模式最大层章节id
    private const string PROP_MAX_EXPEDITION_ID = "max_expedition_id";
    // 挑战模式最大章节id
    private const string PROP_MAX_HARD_CHAPTER_ID = "max_hardChapter_id";
    
    private const string PROP_BATTLE_PASS = "battlepass";
    private const string PROP_END_POINT = "end_point";
    
    private const string PROP_ALLIANCE_ID = "alliance_id_public";
    private const string PROP_ALLIANCE_LEVEL = "alliance_level_public";
    
    private static string OnGetPropertiesJson()
    {
        Dictionary<string, object> prop = new Dictionary<string, object>();
        prop.Add(PROP_PLAYER_LEVEL, 0);
        prop.Add(PROP_ENERGY, 0);
        prop.Add(PROP_MAX_NORMAL_CHAPTER_ID, string.Empty);
        prop.Add(PROP_MAX_EXPEDITION_ID, string.Empty);
        prop.Add(PROP_MAX_HARD_CHAPTER_ID, string.Empty);

        prop.Add(PROP_BATTLE_PASS, new Dictionary<string, object>()
        {
            {"battlepass_type","free"},
            {"battlepass_level",0},
        });
        
        prop.Add(PROP_ALLIANCE_ID, string.Empty);
        prop.Add(PROP_ALLIANCE_LEVEL, string.Empty);
        // prop.Add(PROP_END_POINT, endPoint);
        
        return JsonMapper.ToJson(prop);
    }
    
    /// <summary>
    /// 用户第一次触发ta_app_start后上报
    /// </summary>
    private static void UserSetOnce_InstallTime()
    {
        Dictionary<string, object> prop = new Dictionary<string, object>()
        {
            { "install_time", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") },
            { "zone_offset", SDKAPI.GetTimeZone() }
        };
        SDKAPI.UserSetOnce(JsonMapper.ToJson(prop));
    }
    #endregion
}

#endif
