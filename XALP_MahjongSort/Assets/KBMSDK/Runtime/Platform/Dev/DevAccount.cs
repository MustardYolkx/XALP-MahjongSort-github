
using System;

public class DevAccount : BaseAccount
{
    private string _account;
    private string _token = string.Empty;

    public string GetDistinctId()
    {
        return string.Empty;
    }

    public void SetPlatformAccount(string account)
    {
        _account = account;
    }

    public void SetGamePlayerId(string playerId)
    {
        
    }

    public void SetToken(string token)
    {
        
    }

    public void SetAuthorizationCode(string code)
    {
        
    }

    public string GetToken()
    {
        return _token;
    }

    public string GetPlatformAccount()
    {
        return _account;
    }

    public void Login(ESDKAccountType accountType, Action<string, string> onSuccess = null, Action<string> onFail = null)
    {
        onSuccess?.Invoke(_account, _token);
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
        _account = string.Empty;
    }

    public ESDKAccountType GetAccountType()
    {
        return ESDKAccountType.Guest;
    }

    public ESDKAccountType GetCacheAccountType()
    {
        return ESDKAccountType.Guest;
    }

    public void ResetAccountType()
    {
        return;
    }
}