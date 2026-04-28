using System;
using System.Collections.Generic;

public class DevPlatform : BasePlatform
{
    public string curServer;

    public string RequestServer()
    {
        // return Launcher.Instance.mSvrLoginServer;
        return null;
    }
    public List<string> RequestServerList()
    {
        // if (Launcher.Instance.mSvrLoginServerList == null)
        // {
        //     return new List<string>();
        // }
        // return Launcher.Instance.mSvrLoginServerList;
        return null;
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
        return "";
    }

    public double GetTimeZone()
    {
        return TimeZoneInfo.Local.GetUtcOffset(DateTime.Now).TotalHours;
    }

    public string GetChannel()
    {
        return string.Empty;
    }

    public string GetDeviceId()
    {
        return string.Empty;
    }
    
    public void SendEmail(string receiverAddress)
    {
        
    }

    public void LaunchReviewFlow()
    {
        
    }
}