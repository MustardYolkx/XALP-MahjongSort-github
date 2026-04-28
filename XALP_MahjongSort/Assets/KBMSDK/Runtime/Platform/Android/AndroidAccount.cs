using System;
using UnityEngine;

#if UNITY_ANDROID

using KBM.SDK.Helper;
public class AndroidAccount : BaseAccount
{
    private const string Last_Login_Account_Type = "Last_Login_Account_Type";
    public void SetToken(string token)
    {
    }

    public void SetAuthorizationCode(string code)
    {
        
    }

    public string GetToken()
    {
        return SDKAPI.GetToken();
    }

    public string GetPlatformAccount()
    {
        return SDKAPI.GetUserId();
    }

    public string GetDistinctId()
    {
        return SDKAPI.GetDistinctId();
    }

    public void SetPlatformAccount(string account)
    {
        
    }

    public void SetGamePlayerId(string playerId)
    {
        var accountType = GetAccountType();
        if (accountType != ESDKAccountType.Default && accountType != ESDKAccountType.Guest)
        {
            SDKAPI.SetGamePlayerId(playerId);
        }

        // 存储当前账号类型
        PlayerPrefs.SetInt(Last_Login_Account_Type, (int)accountType);
        PlayerPrefs.Save();
    }

    public void Login(ESDKAccountType accountType, Action<string,string> onSuccess = null, Action<string> onFail = null)
    {
        void LoginSuccess(string s1, string s2)
        {
            MainThreadSyncContext.Current.Post(() =>
            {
                onSuccess(s1, s2);
            });
        }

        void LoginFail(string s1)
        {
            MainThreadSyncContext.Current.Post(() =>
            {
                onFail(s1);
            });
        }
        
        ISDKLoginListener listener = new ISDKLoginListener();
        listener.OnSuccess = LoginSuccess;
        listener.OnFail = LoginFail;

        SDKAPI.Login(accountType, listener);
    }

    public void LoginSuccess()
    {
        
    }

    public void LoginFail(string reason)
    {
    }

    public void LoginCancel()
    {
    }

    public void Logout()
    {
        SDKAPI.Logout();
    }

    public ESDKAccountType GetAccountType()
    {
        return SDKAPI.GetCurrentAccountType();
    }

    public ESDKAccountType GetCacheAccountType()
    {
        var typeValue = PlayerPrefs.GetInt(Last_Login_Account_Type);
        return (ESDKAccountType)typeValue;
    }

    public void ResetAccountType()
    {
        PlayerPrefs.SetInt(Last_Login_Account_Type, (int)ESDKAccountType.Default);
    }
}

#endif
