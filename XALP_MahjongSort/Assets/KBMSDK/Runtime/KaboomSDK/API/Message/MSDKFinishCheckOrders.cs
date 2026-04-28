using System;
using System.Collections.Generic;

/// <summary>
/// 检查未发奖订单完毕
/// </summary>
[Serializable]
public class MSDKFinishCheckOrders {
    public ESDKUnityMsg msg = ESDKUnityMsg.SDK2C_Billing_CheckOrders;
    public List<DSDKOrderInfo> orderInfoList = new List<DSDKOrderInfo>();
}