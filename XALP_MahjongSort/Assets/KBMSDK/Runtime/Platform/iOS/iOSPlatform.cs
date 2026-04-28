#if UNITY_IOS
using System;
using System.Collections.Generic;

public class iOSPlatform : BasePlatform
{
    public string curServer;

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
        return SDKAPIiOS.GetLocalRegion();
    }

    public double GetTimeZone()
    {
        var ret = 0f;
        var zoneOffsetStr = SDKAPIiOS.GetPresetPropertyValue(ESDKPresetProperty.Double_Zone_Offset);
        if (string.IsNullOrEmpty(zoneOffsetStr))
        {
            ret = (float)TimeZoneInfo.Local.GetUtcOffset(DateTime.Now).TotalHours;
        }
        else
        {
            float.TryParse(zoneOffsetStr, out ret);
            if (ret == 0)
            {
                ret = (float)TimeZoneInfo.Local.GetUtcOffset(DateTime.Now).TotalHours;
            }
        }
        return ret;
    }

    public string GetChannel()
    {
        return SDKAPIiOS.GetPresetPropertyValue(ESDKPresetProperty.String_Os);
    }

    public string GetDeviceId()
    {
        return SDKAPIiOS.GetPresetPropertyValue(ESDKPresetProperty.String_Device_Id);
    }

    public void SendEmail(string receiverAddress)
    {
        SDKAPIiOS.SendEmail(receiverAddress);
    }

    public void LaunchReviewFlow()
    {
        SDKAPIiOS.LaunchReviewFlow();
    }
}
#endif