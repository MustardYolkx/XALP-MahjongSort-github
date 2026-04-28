using System;
using UnityEngine;

[Serializable]
public class SDKJenkinsSetting
{
    public string ReportAddr;        //埋点上报地址

    public bool IsDebugMode;         //是否为Debug模式
    public bool DisableAdjust;       //屏蔽adjust

    public string ReportAppId;       //埋点上报项目Id
}

public class SDKTrace
{
    private static ISDKTrace mSDKTrace = null;

    public static void Init(bool useSDK)
    {
        if (useSDK)
        {
            mSDKTrace = new SDKTraceBase();
            switch (Application.platform)
            {
                case RuntimePlatform.Android:
#if UNITY_ANDROID
                    mSDKTrace = new SDKTraceAndroid();
#endif
                    break;
                case RuntimePlatform.IPhonePlayer:
#if UNITY_IOS
                    mSDKTrace = new SDKTraceiOS();
#endif
                    break;
            }
        }
        else
        {
            mSDKTrace = new SDKTraceEditor();
        }
        mSDKTrace.Init();
    }
    
    public static void Trace(string evt)
    {
        mSDKTrace?.Trace(evt);
    }

    /// <summary>
    /// 上报版本验证
    /// </summary>
    public static void VersionCheck()
    {
        mSDKTrace?.VersionCheck();
    }

    /// <summary>
    /// 上报开始热更新
    /// </summary>
    public static void UpdateStart()
    {
        mSDKTrace?.UpdateStart();
    }

    /// <summary>
    /// 上报完成热更新
    /// </summary>
    public static void UpdateEnd()
    {
        mSDKTrace?.UpdateEnd();
    }

    /// <summary>
    /// 上报游戏初始化开始
    /// </summary>
    public static void InitializationStart()
    {
        mSDKTrace?.InitializationStart();   
    }

    /// <summary>
    /// 上报游戏初始化结束
    /// </summary>
    public static void InitializationEnd()
    {
        mSDKTrace?.InitializationEnd();
    }

    /// <summary>
    /// 上报成功进入登录界面
    /// </summary>
    public static void EnterLoginStatus()
    {
        mSDKTrace?.EnterLoginStatus();
    }
}
