#if UNITY_IOS
public class IOSTrace : BaseTrace
{
    public void UserSetOnce(string propertiesJson)
    {
        SDKAPIiOS.UserSetOnce(propertiesJson);
    }

    public void UserSet(string propertiesJson)
    {
        SDKAPIiOS.UserSet(propertiesJson);
    }

    public void UserAdd(string propertiesJson)
    {
        SDKAPIiOS.UserAdd(propertiesJson);
    }

    public void SetDynamicSuperProperties(ISDKDynamicSuperPropertyGetter propertyGetter)
    {
    }

    public void Track(string evtName, string propertiesJson = null)
    {
        SDKAPIiOS.Track(evtName, propertiesJson);
    }

    public void TrackFirstEvent(string evtName, string propertiesJson)
    {
        SDKAPIiOS.TrackFirstEvent(evtName, propertiesJson);
    }

    public void TimeEvent(string evtName)
    {
        SDKAPIiOS.TimeEvent(evtName);
    }

    public void CalibrateTime(long timeStamp)
    {
        SDKAPIiOS.CalibrateTime(timeStamp);
    }
}
#endif
