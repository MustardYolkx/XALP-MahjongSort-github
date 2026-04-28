
#if UNITY_ANDROID

public partial class SDKAPI
{
    #region ************************** Account **************************

    /// <summary>
    /// 设置游戏账号
    /// </summary>
    /// <param name="playerId">设置游戏账号</param>
    public static void SetGamePlayerId(string playerId)
    {
        _androidAPI?.CallStatic("SetGamePlayerId",playerId);
    }

    /// <summary>
    /// 获取访客id
    /// </summary>
    /// <returns></returns>
    public static string GetDistinctId()
    { 
        return _androidAPI?.CallStatic<string>("GetDistinctId");
    }

    /// <summary>
    /// 获取三方平台账号id
    /// </summary>
    /// <returns></returns>
    public static string GetUserId()
    {
        return _androidAPI?.CallStatic<string>("GetUserId");
    }

    /// <summary>
    /// 获取登录令牌
    /// </summary>
    /// <returns></returns>
    public static string GetToken(){
        //这里是idToken
        return _androidAPI?.CallStatic<string>("GetToken");
    }

    /// <summary>
    /// 获取当前成功登录的账号的类型
    /// </summary>
    /// <returns></returns>
    public static ESDKAccountType GetCurrentAccountType()
    {
        var accountTypeValue = _androidAPI?.CallStatic<int>("GetCurrentAccountType") ?? -1;
        if (accountTypeValue != -1)
            return (ESDKAccountType)accountTypeValue;
            
        return ESDKAccountType.Default;
    }

    /// <summary>
    /// 登出账号
    /// </summary>
    public static void Logout()
    {
        _androidAPI?.CallStatic("Logout");
    }

    /// <summary>
    /// 登录账号
    /// </summary>
    /// <param name="accountType">账号类型</param>
    /// <param name="listener">登录监听</param>
    public static void Login(ESDKAccountType accountType,ISDKLoginListener listener)
    {
        _androidAPI?.CallStatic("Login", (int)accountType, listener);
    }

    #endregion
}
#endif