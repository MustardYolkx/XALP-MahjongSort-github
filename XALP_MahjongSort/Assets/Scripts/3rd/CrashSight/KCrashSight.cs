using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class KCrashSight
{
    public static System.Action onCrashCallbackAnyThread = null;
    public static bool onCrashEnabled = true;
    private static bool bInited = false;
    private static string logFilePath = string.Empty;
    private static bool isOnCrash = false;
    private static readonly List<string> onCrashMsgs = new List<string>();

    class CrashCallback : CrashSightCallback
    {
        public override string OnCrashBaseRetEvent(int methodId, int crashType)
        {
            if (!IsHandleCrashType(crashType))
            {
                return string.Empty;
            }
            OnCrash(methodId, crashType);
            return GetOnCrashString(methodId, crashType);
        }
    }
    
    public static void Init()
    {
        if (!IsEnabled() || bInited)
        {
            return;
        }
        Debug.LogWarning("KCrashSight Init");
        CrashSightAgent.ConfigDebugMode(GetDebugMode());
        CrashSightAgent.ConfigCrashServerUrl(GetServerUrl());
        CrashSightAgent.InitWithAppId(GetAppId());
        bInited = true;
        SetLogPath(logFilePath);
        CrashSightAgent.RegisterCrashCallback(new CrashCallback());
    }

    private static bool IsEnabled()
    {
#if UNITY_EDITOR
        return false;
#else
        return true;
#endif
    }

    private static bool GetDebugMode()
    {
#if DEBUG
        return true;
#else
        return false;
#endif
    }
    
    private static string GetServerUrl()
    {
#if UNITY_ANDROID && !UNITY_EDITOR
        return "https://android.crashsight.wetest.net/pb/async";
#elif UNITY_IOS && !UNITY_EDITOR
        return "https://ios.crashsight.wetest.net/pb/sync";
#else
        return "pc.crashsight.qq.com";
#endif
    }

    private static string GetAppId()
    {
#if UNITY_ANDROID && !UNITY_EDITOR
        return "99d32aed33";
#elif UNITY_IOS && !UNITY_EDITOR
        return "99d32aed33";
#else
        return "12a381497b";
#endif
    }

    public static void PrintLog(string str, LogType type)
    {
        if (!bInited || type == LogType.Log)
        {
            return;
        }
        CrashSightAgent.PrintLog(LogTypeToCrashSightLogSeverity(type), str);
    }

    public static void SetLogPath(string path)
    {
        logFilePath = path;
        if (!bInited || string.IsNullOrEmpty(path))
        {
            return;
        }
        Debug.LogWarning($"set log path: {path}");
        CrashSightAgent.SetLogPath(path);
    }

    public static void AddOnCrashMsg(string str)
    {
        if (!isOnCrash)
        {
            return;
        }
        onCrashMsgs.Add(str);
    }
    
    private static CSLogSeverity LogTypeToCrashSightLogSeverity(LogType type)
    {
        switch (type)
        {
            case LogType.Error:
                return CSLogSeverity.LogError;
            case LogType.Assert:
                return CSLogSeverity.LogError;
            case LogType.Warning:
                return CSLogSeverity.LogWarning;
            case LogType.Log:
                return CSLogSeverity.LogInfo;
            case LogType.Exception:
                return CSLogSeverity.LogError;
            default:
                return CSLogSeverity.LogInfo;
        }
    }

    private static void OnCrash(int methodId, int crashType)
    {
        if (null != onCrashCallbackAnyThread && IsHandleCrashType(crashType))
        {
            isOnCrash = true;
            onCrashCallbackAnyThread.Invoke();
        }
    }

    private static bool IsHandleCrashType(int crashType)
    {
        // 0 java crash
        // 2 native crash
        // 4 ANR
        return crashType == 0 || crashType == 2;
    }

    private static string GetOnCrashString(int methodId, int crashType)
    {
        string str = $"KCrashSight OnCrash called complete. methodId {methodId}, crashType {crashType}{System.Environment.NewLine}";
        if (onCrashMsgs.Count > 0)
        {
            return str + string.Join(System.Environment.NewLine, onCrashMsgs);
        }
        return str;
    }
}
