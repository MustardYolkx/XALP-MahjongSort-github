using System;
using UnityEngine;
#if UNITY_ANDROID
public partial class SDKAPI
{
    #region ************************** Native **************************

    private static bool _hasRegisteredException;
    private static bool _enableTrackLogError;
    private static bool _enableTrackException;
    
    private static void _RegisterException()
    {
        if (_hasRegisteredException)
            return;

        _hasRegisteredException = true;
        
        Application.logMessageReceived += _LogHandler;
        AppDomain.CurrentDomain.UnhandledException += _UncaughtExceptionHandler;
    }

    private static void _LogHandler(string logString, string stackTrace, LogType type)
    {
        if (_enableTrackLogError)
        {
            if (type == LogType.Error || type == LogType.Exception || type == LogType.Assert)
            {
                //Report exception event
                string reasonStr = "crash_time: " + DateTime.Now.ToString() + " <br> " + "exception_type: " + type.ToString() + " <br> " + "exception_message: " + logString +
                                   " <br> " + "stack_trace: " + stackTrace + " <br> ";

                TrackException(reasonStr);
            }
        }

        OnLog?.Invoke(logString, stackTrace, type);
    }

    private static void _UncaughtExceptionHandler(object sender, System.UnhandledExceptionEventArgs args)
    {
        if (_enableTrackException)
        {
            var exceptionType = args?.ExceptionObject?.GetType();
            if (exceptionType != null && exceptionType == typeof(System.Exception))
            {
                System.Exception e = (System.Exception)args.ExceptionObject;

                //Report exception event
                string reasonStr = "crash_time: " + DateTime.Now.ToString() + " <br> " + "exception_type: " + e.GetType().Name + " <br> " + "exception_message: " + e.Message +
                                   " <br> " + "stack_trace: " + e.StackTrace + " <br> ";

                TrackException(reasonStr);
            }
        }

        OnException?.Invoke(sender, args);
    }

    #endregion
}
#endif