using System;

/// <summary>
/// SDK日志输出消息
/// </summary>
[Serializable]
public class MSDKLog {
    public ESDKUnityMsg msg = ESDKUnityMsg.SDK2C_Base_Log;

    /// <summary>
    /// 日志级别
    /// </summary>
    public ESDKLogLevel logLevel;

    /// <summary>
    /// 日志标签，SDK日志均带”KaboomSDK“标签
    /// </summary>
    public string tag;

    /// <summary>
    /// 日志内容
    /// </summary>
    public string content;
}