#if UNITY_IOS
using System.Runtime.InteropServices;

public partial class SDKAPIiOS
{
    public static void Login(ESDKAccountType accountType)
    {
        login((int)accountType);
    }

    public static string GetPresetPropertyValue(ESDKPresetProperty propertyType)
    {
        return getPresetPropertyValue((int)propertyType);
    }

    public static string GetLocalRegion()
    {
        return getLocalRegion();
    }

    public static void AFLogin()
    {
        afLogin();
    }

    public static void AFAdView(float adRevenue, string countryCode)
    {
        afAdView(adRevenue, countryCode);
    }

    public static void Purchase(string billNo, string productId)
    {
        purchase(billNo, productId);
    }

    public static string GetStoreRegionCode()
    {
        return getStoreRegionCode();
    }

    public static void UpdateRecentOrders()
    {
        updateRecentOrders();
    }
    
    [DllImport("__Internal")]
    private static extern void ShowIOSAlert(string title, string value);
    
    [DllImport("__Internal")]
    private static extern void login(int accountType);

    [DllImport("__Internal")]
    private static extern string getPresetPropertyValue(int propertyType);
    
    [DllImport("__Internal")]
    private static extern string getLocalRegion();
    
    [DllImport("__Internal")]
    private static extern void afLogin();
    [DllImport("__Internal")]
    private static extern void afAdView(float adRevenue, string countryCode);
    [DllImport("__Internal")]
    private static extern void purchase(string billNo, string productId);
    [DllImport("__Internal")]
    private static extern string getStoreRegionCode();
    [DllImport("__Internal")]
    private static extern void updateRecentOrders();
    
}
#endif
