using System;
using UnityEngine;

#if  UNITY_IOS
public class IOSAccount : BaseAccount
{
    private string TOKEN = "";
    private string USER_ID = "";
    private string AUTHORIZATION_CODE = "";
    private Action<string, string> mOnLoginSuccess;
    private Action<string> mOnLoginFail;
    private ESDKAccountType mCurAccountType;
    private const string Last_Login_Account_Type = "Last_Login_Account_Type";
    public void SetPlatformAccount(string account)
    {
        USER_ID = account;
    }

    public void SetGamePlayerId(string playerId)
    {
        SDKAPIiOS.SetGamePlayerId(playerId);
        // 存储当前账号类型
        PlayerPrefs.SetInt(Last_Login_Account_Type, (int)mCurAccountType);
        PlayerPrefs.Save();
    }

    public void SetToken(string token)
    {
        TOKEN = token;
    }

    public void SetAuthorizationCode(string code)
    {
        AUTHORIZATION_CODE = code;
    }

    public string GetAuthorizationCode()
    {
        return AUTHORIZATION_CODE;
    }

    public string GetToken()
    {
        return TOKEN;
    }

    public string GetPlatformAccount()
    {
        return USER_ID;
    }

    public string GetDistinctId()
    {
        return SDKAPIiOS.GetDistinctId();
    }

    public void Login(ESDKAccountType accountType, Action<string, string> onSuccess = null, Action<string> onFail = null)
    {
        mCurAccountType = accountType;
        SDKAPIiOS.Login(accountType);
        mOnLoginSuccess = onSuccess;
        mOnLoginFail = onFail;
    }

    public void LoginSuccess()
    {
        mOnLoginSuccess?.Invoke(USER_ID, TOKEN);
    }

    public void LoginFail(string reason)
    {
        mOnLoginFail?.Invoke(reason);
    }

    public void LoginCancel()
    {
        UnityEngine.Debug.LogWarning("Login Cancelled");
    }

    public void Logout()
    {
    }

    public ESDKAccountType GetAccountType()
    {
        return mCurAccountType;
    }

    public ESDKAccountType GetCacheAccountType()
    {
        var typeValue = PlayerPrefs.GetInt(Last_Login_Account_Type);
        return (ESDKAccountType)typeValue;
    }

    public void ResetAccountType()
    {
        // 存储当前账号类型
        PlayerPrefs.SetInt(Last_Login_Account_Type, (int)ESDKAccountType.Default);
        mCurAccountType = ESDKAccountType.Default;
    }
}
#endif