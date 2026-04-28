using System;
using System.Collections.Generic;

/// <summary>
/// 通知服务器发奖
/// </summary>
[Serializable]
public class MSDKNotifyDistributeRewards {
    public ESDKUnityMsg msg = ESDKUnityMsg.SDK2C_Billing_DistributeRewards;
    public List<DSDKOrderInfo> orderInfoList = new List<DSDKOrderInfo>();
}