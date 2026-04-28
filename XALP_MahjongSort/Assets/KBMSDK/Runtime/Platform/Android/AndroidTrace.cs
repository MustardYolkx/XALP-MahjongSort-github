#if UNITY_ANDROID

public class AndroidTrace : BaseTrace
{
    public void UserSetOnce(string propertiesJson)
    {
        SDKAPI.UserSetOnce(propertiesJson);
    }

    public void UserSet(string propertiesJson)
    {
        SDKAPI.UserSet(propertiesJson);
    }

    public void UserAdd(string propertiesJson)
    {
        SDKAPI.UserAdd(propertiesJson);
    }

    public void SetDynamicSuperProperties(ISDKDynamicSuperPropertyGetter propertyGetter)
    {
        SDKAPI.SetDynamicSuperProperties(propertyGetter);
    }

    public void Track(string evtName, string propertiesJson = null)
    {
        SDKAPI.Track(evtName,propertiesJson);
    }

    public void TrackFirstEvent(string evtName, string propertiesJson)
    {
        SDKAPI.TrackFirstEvent(evtName,propertiesJson);
    }

    public void TimeEvent(string evtName)
    {
        SDKAPI.TimeEvent(evtName);
    }

    public void CalibrateTime(long timeStamp)
    {
        SDKAPI.CalibrateTime(timeStamp);
    }
    
}

#endif