
using System;

/// <summary>
/// 订单信息
/// </summary>
[Serializable]
public class DSDKOrderInfo {
    /// <summary>
    /// 游戏订单号
    /// </summary>
    public string billNo;

    /// <summary>
    /// Google订单号
    /// </summary>
    public string orderId;

    /// <summary>
    /// Google购买令牌
    /// </summary>
    public string purchaseToken;

    /// <summary>
    /// 商品信息
    /// </summary>
    public DSDKProductInfo productInfo = new DSDKProductInfo();
}