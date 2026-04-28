using System;
using System.Collections.Generic;

/// <summary>
/// 查询商品信息完毕
/// </summary>
[Serializable]
public class MSDKProductDetails {
    public ESDKUnityMsg msg = ESDKUnityMsg.SDK2C_Billing_ProductDetails;
    public List<DSDKProductInfo> productInfoList = new List<DSDKProductInfo>();
}