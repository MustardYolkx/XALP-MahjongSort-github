using System;
using System.Collections.Generic;

/// <summary>
/// 付款成功
/// </summary>
[Serializable]
public class MSDKPurchaseSuccess {
    public ESDKUnityMsg msg = ESDKUnityMsg.SDK2C_Billing_PurchaseSuccess;
    public List<DSDKOrderInfo> orderInfoList = new List<DSDKOrderInfo>();
}