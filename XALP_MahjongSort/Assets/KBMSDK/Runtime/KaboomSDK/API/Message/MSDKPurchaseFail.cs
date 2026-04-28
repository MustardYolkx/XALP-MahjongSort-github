using System;
using System.Collections.Generic;

/// <summary>
/// 付款失败
/// </summary>
[Serializable]
public class MSDKPurchaseFail {
    public ESDKUnityMsg msg = ESDKUnityMsg.SDK2C_Billing_PurchaseFail;
    public List<DSDKOrderInfo> orderInfoList = new List<DSDKOrderInfo>();
}