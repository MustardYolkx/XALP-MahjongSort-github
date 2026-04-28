#if UNITY_IOS
using System.Runtime.InteropServices;

/// <summary>
/// Account
/// </summary>
public partial class SDKAPIiOS
{
    public static void SetGamePlayerId(string account)
    {
        setGamePlayerId(account);
    }

    public static string GetDistinctId()
    {
        return getDistinctId();
    }

    public static string GetRefreshToken()
    {
        return getRefreshToken();
    }

    public static void SetRefreshToken(string refreshToken)
    {
        setRefreshToken(refreshToken);
    }

    public static void SyncUserDefaults()
    {
        syncUserDefaults();
    }

    public static void ClearUserDefaultsForKey(string key)
    {
        clearUserDefaultsForKey(key);
    }
    
    // =========================__Internal=========================
    [DllImport("__Internal")]
    private static extern void setGamePlayerId(string account);

    [DllImport("__Internal")]
    private static extern string getDistinctId();
    
    [DllImport("__Internal")]
    private static extern string getRefreshToken();

    [DllImport("__Internal")]
    private static extern void setRefreshToken(string refreshToken);

    [DllImport("__Internal")]
    private static extern void clearUserDefaultsForKey(string key);
    
    [DllImport("__Internal")]
    private static extern void syncUserDefaults();

    [DllImport("__Internal")]
    private static extern void setUserDefaultsStringForKey(string key, string value);

    [DllImport("__Internal")]
    private static extern void setUserDefaultsIntForKey(string key, int value);
}
#endif
