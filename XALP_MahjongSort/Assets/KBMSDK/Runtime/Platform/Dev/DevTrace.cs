
using UnityEngine;

// 编辑器下无法上报数数，通过日志快速查找问题
public class DevTrace : BaseTrace
{
    public void UserSetOnce(string propertiesJson)
    {
        var funcName = "UserSetOnce";
        Debug.Log($"funcName: {funcName} \n propertiesJson: {propertiesJson}");
    }

    public void UserSet(string propertiesJson)
    {
        var funcName = "UserSet";
        Debug.Log($"funcName: {funcName} \n propertiesJson: {propertiesJson}");
    }

    public void UserAdd(string propertiesJson)
    {
        var funcName = "UserAdd";
        Debug.Log($"funcName: {funcName} \n propertiesJson: {propertiesJson}");
    }

    public void SetDynamicSuperProperties(ISDKDynamicSuperPropertyGetter propertyGetter)
    {
        var funcName = "SetDynamicSuperProperties";
        Debug.Log($"funcName: {funcName} \n propertyGetter: {propertyGetter}");
    }

    public void Track(string evtName, string propertiesJson = null)
    {
        var funcName = "Track";
        Debug.Log($"funcName: {funcName} \n evtName: {evtName} \n propertiesJson: {propertiesJson}");
    }

    public void TrackFirstEvent(string evtName, string propertiesJson)
    {
        var funcName = "TrackFirstEvent";
        Debug.Log($"funcName: {funcName} \n evtName: {evtName} \n propertiesJson: {propertiesJson}");
    }

    public void TimeEvent(string evtName)
    {
        var funcName = "TimeEvent";
        Debug.Log($"funcName: {funcName} \n evtName: {evtName}");
    }

    public void CalibrateTime(long timeStamp)
    {
        var funcName = "CalibrateTime";
        Debug.Log($"funcName: {funcName} \n timeStamp: {timeStamp}");
    }
}