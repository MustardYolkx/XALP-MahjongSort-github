using System;
using System.Collections.Generic;

/// <summary>
/// 通知服务器存储Google订单号和PurchaseToken
/// </summary>
[Serializable]
public class MSDKNotifyStoreUnfinishedOrders {
    public ESDKUnityMsg msg = ESDKUnityMsg.SDK2C_Billing_StoreUnfinishedOrder;
    public List<DSDKOrderInfo> orderInfoList = new List<DSDKOrderInfo>();
}