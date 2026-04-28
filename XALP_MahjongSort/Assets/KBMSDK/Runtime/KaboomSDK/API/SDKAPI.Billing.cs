
#if UNITY_ANDROID
public partial class SDKAPI
{
    #region ************************** Billing **************************

    /// <summary>
    /// 查询商品信息
    /// </summary>
    /// <param name="productInfoListJson">DSDKProductInfo列表转成的json</param>
    public static void QueryProductDetails(string productInfoListJson)
    {
        _androidAPI?.CallStatic("QueryProductDetails",productInfoListJson);
    }

    /// <summary>
    /// 购买商品
    /// </summary>
    /// <param name="orderInfoJson">DSDKOrderInfo转成的json</param>
    public static void Purchase(string orderInfoJson)
    {
        _androidAPI?.CallStatic("Purchase",orderInfoJson);
    }

    /// <summary>
    /// 检查未发奖订单
    /// </summary>
    /// <param name="orderInfoJsonListJson">DSDKOrderInfo列表转成的json</param>
    public static void CheckOrders(string orderInfoJsonListJson)
    {
        _androidAPI?.CallStatic("CheckOrders",orderInfoJsonListJson);
    }
    
    /// <summary>
    /// 检查最近的订单 
    /// </summary>
    public static void UpdateRecentPurchase()
    {
        _androidAPI?.CallStatic("UpdateRecentPurchase");
    }
    
    /// <summary>
    /// 获取Google商店所在地区
    /// </summary>
    /// <returns></returns>
    public static string GetGooglePlayCountryCode()
    {
        return _androidAPI?.CallStatic<string>("GetGooglePlayCountryCode");
    }
    
    /// <summary>
    /// 开启/关闭 SDK核销订单功能
    /// </summary>
    /// <param name="allowSDKConfirmOrder"></param>
    public static void SetAllowSDKConfirmOrder(bool allowSDKConfirmOrder)
    {
        _androidAPI?.CallStatic("SetAllowSDKConfirmOrder", allowSDKConfirmOrder);
    }

    /// <summary>
    /// 获取SDK核销订单功能是否开启
    /// </summary>
    /// <returns></returns>
    public static bool GetAllowSDKConfirmOrder()
    {
        return _androidAPI?.CallStatic<bool>("GetAllowSDKConfirmOrder") ?? false;
    }
    #endregion
}
#endif