using System;

public interface BaseAccount
{
    void SetPlatformAccount(string account);

    void SetGamePlayerId(string playerId);
    void SetToken(string token);
    void SetAuthorizationCode(string code);
    string GetToken();
    string GetPlatformAccount();

    string GetDistinctId();

    void Login(ESDKAccountType accountType, Action<string,string> onSuccess = null, Action<string> onFail = null);
    void LoginSuccess();
    void LoginFail(string reason);
    void LoginCancel();
    void Logout();
    
    ESDKAccountType GetAccountType();
    ESDKAccountType GetCacheAccountType();
    void ResetAccountType();
}