
#if UNITY_ANDROID

using System.Collections.Generic;

public class AndroidPlatform : BasePlatform
{
    public string curServer;

    // public string RequestServer()
    // {
    //     return Launcher.Instance.mSvrLoginServer;
    // }
    // public List<string> RequestServerList()
    // {
    //     return Launcher.Instance.mSvrLoginServerList;
    // }
    public string RequestServer()
    {
        return string.Empty;
    }

    public List<string> RequestServerList()
    {
        return new List<string>();
    }

    public void SetServerCurrent(string server)
    {
        curServer = server;
    }
    public string GetServerCurrent()
    {
        return curServer;
    }

    public string GetUserRegion()
    {
        return SDKAPI.GetLocalRegion();
    }

    public double GetTimeZone()
    {
        return SDKAPI.GetTimeZone();
    }

    public string GetChannel()
    {
        return SDKAPI.GetPresetPropertyValue(ESDKPresetProperty.String_Os);
    }

    public string GetDeviceId()
    {
        return SDKAPI.GetPresetPropertyValue(ESDKPresetProperty.String_Device_Id);
    }

    public void SendEmail(string receiverAddress)
    {
        SDKAPI.SendEmail(receiverAddress);
    }

    public void LaunchReviewFlow()
    {
        SDKAPI.LaunchReviewFlow();
    }
}

#endif