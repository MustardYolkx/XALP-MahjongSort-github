using System;
using System.Collections.Generic;

/// <summary>
/// 核销订单完毕
/// </summary>
[Serializable]
public class MSDKFinishConfirmPurchase {
    public ESDKUnityMsg msg = ESDKUnityMsg.SDK2C_Billing_ConfirmPurchase;
    public List<DSDKOrderInfo> orderInfoList = new List<DSDKOrderInfo>();
}