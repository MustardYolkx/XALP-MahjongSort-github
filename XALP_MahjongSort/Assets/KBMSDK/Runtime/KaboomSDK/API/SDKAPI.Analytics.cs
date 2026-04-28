
// 用户属性和事件属性的值均支持基础数据类型、对象类型和对象组类型，示例如下：
//      Dictionary<string, object> prop = new Dictionary<string, object>();
//      prop.Add("TestInt", 1);
//      prop.Add("TestBool",true);
//      prop.Add("TestFloat",0.2f);
//      prop.Add("TestDouble",0.00005);
//      prop.Add("TestLong",5L);
//      prop.Add("TestString","String");
//      prop.Add("TestChar",'c');
//      
//      Dictionary<string, object> obj = new Dictionary<string, object>();
//      obj.Add("ObjProp1","ObjProp1");
//      obj.Add("ObjProp2","ObjProp2");
//      // 对象类型数据
//      prop.Add("Obj", obj);
//      
//      List<Dictionary<string, object>> objList = new List<Dictionary<string, object>>();
//      objList.Add(new Dictionary<string, object>()
//      {
//          {"ListObj_1_prop_1","ListObj_1_prop_1"},
//          {"ListObj_1_prop_2","ListObj_1_prop_2"},
//      });
//      objList.Add(new Dictionary<string, object>()
//      {
//          {"ListObj_2_prop_1","ListObj_2_prop_1"},
//          {"ListObj_2_prop_2","ListObj_2_prop_2"},
//      });
//      // 对象组类型数据
//      prop.Add("ObjList", objList);
//              
//      var evtName = "TestAllPropertiesEvent";
//      var propJson = JsonMapper.ToJson(prop);
//      SDKAPI.Track(evtName, propJson);

#if UNITY_ANDROID
public partial class SDKAPI
{
    #region ************************** Analytics **************************

    /// <summary>
    /// 设置首次用户属性，重复设置同名的首次用户属性时，只有第一次设置的值生效，后续值将被抛弃
    /// </summary>
    /// <param name="propertiesJson">键值对形式的用户属性Json</param>
    public static void UserSetOnce(string propertiesJson)
    {
        _androidAPI?.CallStatic("UserSetOnce",propertiesJson);
    }

    /// <summary>
    /// 设置用户属性，重复设置同名的用户属性时，新值将覆盖旧值
    /// </summary>
    /// <param name="propertiesJson">键值对形式的用户属性Json</param>
    public static void UserSet(string propertiesJson)
    {
        _androidAPI?.CallStatic("UserSet",propertiesJson);
    }

    /// <summary>
    /// 对数值型用户属性进行累加操作，属性值初始为0。可传入负值，等同于相减操作
    /// </summary>
    /// <param name="propertiesJson">键值对形式的用户属性Json</param>
    public static void UserAdd(string propertiesJson)
    {
        _androidAPI?.CallStatic("UserAdd",propertiesJson);
    }

    /// <summary>
    /// 设置动态公共事件属性，重复设置时后续事件将带上所有新属性，所有旧属性将被抛弃
    /// </summary>
    /// <param name="propertyGetter"></param>
    public static void SetDynamicSuperProperties(ISDKDynamicSuperPropertyGetter propertyGetter){
        _androidAPI?.CallStatic("SetDynamicSuperProperties",propertyGetter);
    }

    /// <summary>
    /// 上报普通事件
    /// </summary>
    /// <param name="evtName">事件名</param>
    /// <param name="propertiesJson">键值对形式的事件属性Json</param>
    public static void Track(string evtName,string propertiesJson = null)
    {
        _androidAPI?.CallStatic("Track",evtName,propertiesJson);
    }
    
    /// <summary>
    /// 上报首次事件。默认以设备为维度，同一设备多次上报同evtName的首次事件时，只有第一次会真正上报
    /// </summary>
    /// <param name="evtName">事件名</param>
    /// <param name="propertiesJson">键值对形式的事件属性Json</param>
    public static void TrackFirstEvent(string evtName,string propertiesJson)
    {
        _androidAPI?.CallStatic("TrackFirstEvent",evtName,propertiesJson);
    }

    /// <summary>
    /// 手动上报崩溃，调用InitException(true,true)后将自动上报崩溃
    /// </summary>
    /// <param name="crashReason">崩溃原因</param>
    public static void TrackException(string crashReason)
    {
        _androidAPI?.CallStatic("TrackException",crashReason);
    }

    /// <summary>
    /// 记录事件时长。调用TimeEvent开始计时，调用Track结束计时并上报事件，事件中将上#duration属性表示记录的时长，单位为秒
    /// </summary>
    /// <param name="evtName">事件名</param>
    public static void TimeEvent(string evtName)
    {
        _androidAPI?.CallStatic("TimeEvent",evtName);
    }

    /// <summary>
    /// 通过时间戳校准时间,单位为毫秒
    /// </summary>
    /// <param name="timeStamp"></param>
    public static void CalibrateTime(long timeStamp)
    {
        _androidAPI?.CallStatic("CalibrateTime",timeStamp);
    }

    /// <summary>
    /// 启用自动采集事件
    /// </summary>
    public static void EnableAutoTrack()
    {
        _androidAPI?.CallStatic("EnableAutoTrack");
    }
    #endregion
}
#endif
