using System;
using System.Collections.Generic;

/// <summary>
/// 成功拉起支付
/// </summary>
[Serializable]
public class MSDKFinishLaunchBillingFollow {
    public ESDKUnityMsg msg = ESDKUnityMsg.SDK2C_Billing_LaunchBillingFollow;
    public List<DSDKOrderInfo> orderInfoList = new List<DSDKOrderInfo>();
}