#if UNITY_IOS
using System.Runtime.InteropServices;

/// <summary>
/// Thinking Analytics
/// </summary>
public partial class SDKAPIiOS
{
    #region Analytics

    /// <summary>
    /// 设置首次用户属性，重复设置同名的首次用户属性时，只有第一次设置的值生效，后续值将被抛弃
    /// </summary>
    /// <param name="propertiesJson">键值对形式的用户属性Json</param>
    public static void UserSetOnce(string propertiesJson)
    {
        userSetOnce(propertiesJson);
    }
    
    /// <summary>
    /// 设置用户属性，重复设置同名的用户属性时，新值将覆盖旧值
    /// </summary>
    /// <param name="propertiesJson">键值对形式的用户属性Json</param>
    public static void UserSet(string propertiesJson)
    {
        userSet(propertiesJson);
    }

    /// <summary>
    /// 对数值型用户属性进行累加操作，属性值初始为0。可传入负值，等同于相减操作
    /// </summary>
    /// <param name="propertiesJson">键值对形式的用户属性Json</param>
    public static void UserAdd(string propertiesJson)
    {
        userAdd(propertiesJson);
    }

    /// <summary>
    /// 设置动态公共事件属性，重复设置时后续事件将带上所有新属性，所有旧属性将被抛弃
    /// </summary>
    /// <param name="propertyGetter"></param>
    public static void SetDynamicSuperProperties(ISDKDynamicSuperPropertyGetter propertyGetter){
        setDynamicSuperProperties(propertyGetter.GetPropertiesJson());
    }

    /// <summary>
    /// 上报普通事件
    /// </summary>
    /// <param name="evtName">事件名</param>
    /// <param name="propertiesJson">键值对形式的事件属性Json</param>
    public static void Track(string evtName,string propertiesJson = null)
    {
        track(evtName, propertiesJson);
    }
    
    /// <summary>
    /// 上报首次事件。默认以设备为维度，同一设备多次上报同evtName的首次事件时，只有第一次会真正上报
    /// </summary>
    /// <param name="evtName">事件名</param>
    /// <param name="propertiesJson">键值对形式的事件属性Json</param>
    public static void TrackFirstEvent(string evtName,string propertiesJson)
    {
        trackFirstEvent(evtName, propertiesJson);
    }

    /// <summary>
    /// 手动上报崩溃，调用InitException(true,true)后将自动上报崩溃
    /// </summary>
    /// <param name="crashReason">崩溃原因</param>
    public static void TrackException(string crashReason)
    {
        trackException(crashReason);
    }

    /// <summary>
    /// 记录事件时长。调用TimeEvent开始计时，调用Track结束计时并上报事件，事件中将上#duration属性表示记录的时长，单位为秒
    /// </summary>
    /// <param name="evtName">事件名</param>
    public static void TimeEvent(string evtName)
    {
        timeEvent(evtName);
    }

    /// <summary>
    /// 通过时间戳校准时间,单位为毫秒
    /// </summary>
    /// <param name="timeStamp"></param>
    public static void CalibrateTime(long timeStamp)
    {
        calibrateTime(timeStamp);
    }

    #endregion
    
    // =========================__Internal=========================
    [DllImport("__Internal")]
    private static extern void userSetOnce(string propertiesJson);
    
    [DllImport("__Internal")]
    private static extern void userSet(string propertiesJson);
    
    [DllImport("__Internal")]
    private static extern void userAdd(string propertiesJson);
    
    [DllImport("__Internal")]
    private static extern void setDynamicSuperProperties(string propertiesJson);  
    
    [DllImport("__Internal")]
    private static extern void track(string evtName, string propertiesJson);
    
    [DllImport("__Internal")]
    private static extern void trackFirstEvent(string evtName, string propertiesJson);
    
    [DllImport("__Internal")]
    private static extern void trackException(string crashReason);
    
    [DllImport("__Internal")]
    private static extern void timeEvent(string evtName);
    
    [DllImport("__Internal")]
    private static extern void calibrateTime(long timeStamp);

}
#endif
