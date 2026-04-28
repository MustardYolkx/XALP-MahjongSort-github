using System;
using UnityEngine;
#if UNITY_ANDROID
public partial class SDKAPI
{
    #region ************************* Exception **************************

    /// <summary>
    /// <para>全局log回调，若对log有特殊处理，请使用这个</para>
    /// <para>参数: 日志内容，日志堆栈，日志类型</para>
    /// </summary>
    public static Action<string, string, LogType> OnLog;
    
    /// <summary>
    /// <para>全局exception回调，若对exception有特殊处理，请使用这个</para>
    /// <para>参数: 发送方，崩溃参数</para>
    /// </summary>
    public static Action<object, UnhandledExceptionEventArgs> OnException;
    
    /// <summary>
    /// 初始化崩溃处理
    /// </summary>
    /// <param name="enableTrackLogError">打印Error级日志时，是否上报数数</param>
    /// <param name="enableTrackException">发生崩溃时，是否上报数数</param>
    public static void InitException(bool enableTrackLogError, bool enableTrackException)
    {
        _enableTrackLogError = enableTrackLogError;
        _enableTrackException = enableTrackException;
        
        _RegisterException();
    }
    
    #endregion
}
#endif
