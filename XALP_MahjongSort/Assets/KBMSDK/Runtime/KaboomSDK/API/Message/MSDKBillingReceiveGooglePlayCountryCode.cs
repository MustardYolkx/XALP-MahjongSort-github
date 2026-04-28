using System;

/// <summary>
/// 收到GooglePlay中玩家绑定的国家/地区代码
/// </summary>
[Serializable]
public class MSDKBillingReceiveGooglePlayCountryCode {
    public ESDKUnityMsg msg = ESDKUnityMsg.SDK2C_Billing_ReceiveGooglePlayCountryCode;
    public string countryCode;
}