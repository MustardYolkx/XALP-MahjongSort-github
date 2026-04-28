using System;
using LitJson;

public class DevAD : BaseAD
{
    public void Init()
    {
        
    }
    
    public void SetJumpAD(bool enable)
    {
    }
    public bool GetJumpAD()
    {
        return true;

    }
    public void ShowAD(Action<string> onSuccess = null, Action<string> onFail = null, Action<string> onUserRewarded = null)
    {
        DSDKAdInfo adInfo = new DSDKAdInfo();
        var json = JsonMapper.ToJson(adInfo);
        onSuccess?.Invoke(json);
        onUserRewarded?.Invoke(json);
    }

    public void ShowBanner(string position) { }
    public void HideBanner() { }
    public void DestroyBanner() { }
    public void ShowInterstitial(Action<string> onSuccess = null, Action<string> onFail = null) { onFail?.Invoke(""); }

    public string GetAdId()
    {
        return string.Empty;
    }

    public string GetGAID()
    {
        return string.Empty;
    }
    
    public string GetAFID()
    {
        return string.Empty;
    }

    public void Dispose()
    {
        
    }

    public void TryReportAFID()
    {
        
    }

    public void ADSuccess(string json)
    {
        
    }

    public void ADFail(string adUnitId)
    {
    }
}