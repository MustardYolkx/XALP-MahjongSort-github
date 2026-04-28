
public interface BaseTrace
{
    void UserSetOnce(string propertiesJson);
    void UserSet(string propertiesJson);
    void UserAdd(string propertiesJson);
    void SetDynamicSuperProperties(ISDKDynamicSuperPropertyGetter propertyGetter);
    void Track(string evtName, string propertiesJson = null);
    void TrackFirstEvent(string evtName, string propertiesJson);
    void TimeEvent(string evtName);
    void CalibrateTime(long timeStamp);
}