#if UNITY_ANDROID

using System.Collections.Generic;
using KBM.SDK.Config;
using LitJson;
using UnityEngine;

/// <summary>
/// 示例用 SDK 初始化：UI 启动时自动调用 SDKAPI.Init，使用 ChannelConfig 配置。
/// 需场景中存在名为 "Init" 的 GameObject 并挂载可接收 OnAndroidCallback 的组件（如 AndroidCallbackMessage），供原生回调。
/// </summary>
public class KBMSDKExampleInit : MonoBehaviour
{
    private static bool _inited;
    private PlatformManager _platformManager;

    private void Awake()
    {
        if (_inited) return;
        _inited = true;
        DoInit();
    }

    private void DoInit()
    {
        // var channelConfig = ChannelConfigLoader.Load();
        // var cfg = channelConfig.ToSDKConfig("Init", "OnAndroidCallback", enableSdkConfirmOrder: false, forceEnableLog: true);
        // SDKAPI.InitException(false, false);
        // SDKAPI.Init(JsonMapper.ToJson(cfg));
        // Debug.Log("[KBMSDK Example] SDKAPI.Init 已调用，配置来自 ChannelConfig。");

        SDKTrace.Init(true);
        SDKTrace.Trace("initialization_start");
        (_platformManager ??= new PlatformManager()).Register(
            true,
            "0.0.1",
            "US",
            new DemoTraceEventListener()
        );
        SDKTrace.Trace("initialization_end");
    }
}

public class DemoTraceEventListener : ITraceEventListener
{
    // 事件的动态公共属性
    private const string PROP_PLAYER_LEVEL = "player_level";
    private const string PROP_ENERGY = "energy";
    
    public override Dictionary<string, object> GetDynamicSuperProperties()
    {
        return _GetDynamicSuperProperties();
    }
    
    private Dictionary<string, object> _GetDynamicSuperProperties()
    {
        int playerLevel = 0;
        long energy = 0;
        Dictionary<string, object> battlepass = new Dictionary<string, object>()
        {
            { "battlepass_type", "free" },
            { "battlepass_level", 0 },
        };
        // string maxChapterId = "0";
        // string exitPoint = string.Empty;
        // 最大通过主线章节id
        string maxNormalChapterId = string.Empty;
        // 爬塔模式最大层章节id
        string maxExpeditionId = string.Empty;
        // 挑战模式最大章节id
        string maxHardChapterId = string.Empty;
        
        string allianceId = string.Empty;
        string allianceLevel = string.Empty;

        
        Dictionary<string, object> prop = new Dictionary<string, object>();
        prop.Add(PROP_PLAYER_LEVEL, playerLevel);
        prop.Add(PROP_ENERGY, energy);

        return prop;
    }

    public override void OnInit()
    {
        base.OnInit();
        // GameUtility.AddHandle<EvtChapterEnd>(OnEvtChapterEnd);
    }
    
    public override void OnUpdate()
    {
        base.OnUpdate();
    }
    
    public override void OnDispose()
    {
        base.OnDispose();
        
        // GameUtility.RemoveHandle<EvtChapterEnd>(OnEvtChapterEnd);
    }

}

#endif
