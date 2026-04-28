#if UNITY_IOS
using System.Runtime.InteropServices;

public partial class SDKAPIiOS
{
    public static void ShowAd()
    {
        showAd();
    }
    
    public static string GetAFID()
    {
        return getAFID();
    }
    
    public static string GetApplovinAdId()
    {
        return getApplovinAdId();
    }
    
    [DllImport("__Internal")]
    private static extern void showAd();
    
    [DllImport("__Internal")]
    private static extern string getAFID();
    
    [DllImport("__Internal")]
    private static extern string getApplovinAdId();
}
#endif

