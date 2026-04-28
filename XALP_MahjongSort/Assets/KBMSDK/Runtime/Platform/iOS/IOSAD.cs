#if UNITY_IOS
using System;

public class IOSAD : BaseAD
{
    private bool jumpAd = false;
    private long mTimerId;
    private string mAFID;
    private const float ReqAFIDInterval = 120f;
    private bool mHasSendAFID2Server;

    private Action<string> mOnShowAdSuccess;
    private Action<string> mOnShowAdFail;
    
    public void Init()
    {
        mAFID = SDKAPIiOS.GetAFID();
        // if (string.IsNullOrEmpty(mAFID))
        // {
        //     mTimerId = GameGlobal.Timer.AddTimer(ReqAFIDInterval, true, OnCountdown, true);
        // }

        mHasSendAFID2Server = false;
    }

    public void SetJumpAD(bool enable)
    {
        jumpAd = enable;
    }

    public bool GetJumpAD()
    {
        return jumpAd;
    }

    public void ShowAD(Action<string> onSuccess = null, Action<string> onFail = null, Action<string> onUserRewarded = null)
    {
        mOnShowAdSuccess = onSuccess;
        mOnShowAdFail = onFail;
        SDKAPIiOS.ShowAd();
    }

    public void ShowBanner(string position) { }
    public void HideBanner() { }
    public void DestroyBanner() { }
    public void ShowInterstitial(Action<string> onSuccess = null, Action<string> onFail = null) { onFail?.Invoke(""); }

    public string GetAdId()
    {
        return SDKAPIiOS.GetApplovinAdId();
    }

    public string GetGAID()
    {
        return "";
    }

    public string GetAFID()
    {
        if (!string.IsNullOrEmpty(mAFID))
            return mAFID;

        mAFID = SDKAPIiOS.GetAFID();
        if (!string.IsNullOrEmpty(mAFID))
            return mAFID;
        
        return string.Empty;
    }

    public void Dispose()
    {
        // GameGlobal.Timer.RemoveTimer(mTimerId);
    }

    public void TryReportAFID()
    {
        if (mHasSendAFID2Server)
            return;

        if (!string.IsNullOrEmpty(mAFID))
        {
            SendAFID2Server();
            return;
        }
    }

    public void ADSuccess(string json)
    {
        mOnShowAdSuccess?.Invoke(json);
    }

    public void ADFail(string adUnitId)
    {
        mOnShowAdFail?.Invoke(adUnitId);
    }

    private void SendAFID2Server()
    {
        // var modPay = GameGlobal.ModuleManager?.GetModule<ModPay>();
        // if(modPay == null)
        //     return;
        // modPay.ReportAFID(mAFID);
        mHasSendAFID2Server = true;
    }
    
    private void OnCountdown()
    {
        // GameGlobal.Timer.RemoveTimer(mTimerId);

        if (string.IsNullOrEmpty(mAFID))
        {
            mAFID = SDKAPIiOS.GetAFID();
        }

        TryReportAFID();
        
        var isIdInvalid = string.IsNullOrEmpty(mAFID);

        // if (isIdInvalid || !mHasSendAFID2Server)
        // {
        //     mTimerId = GameGlobal.Timer.AddTimer(ReqAFIDInterval, true, OnCountdown, true);
        // }
    }
}
#endif