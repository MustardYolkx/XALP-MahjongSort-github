
using System;

/// <summary>
/// 商品信息
/// </summary>
[Serializable]
public class DSDKProductInfo {
    /// <summary>
    /// Google商品id
    /// </summary>
    public string productId;

    /// <summary>
    /// 自定义商品类型
    /// </summary>
    public ESDKProductType productType;

    /// <summary>
    /// 格式化本地价格字符串
    /// </summary>
    public string formatPriceStr;

    /// <summary>
    /// 价格货币代码
    /// </summary>
    public string priceCurrencyCode;

    /// <summary>
    /// 价格货币数量
    /// </summary>
    public double priceAmount;
}