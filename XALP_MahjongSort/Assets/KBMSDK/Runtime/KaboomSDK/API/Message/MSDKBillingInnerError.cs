using System;

/// <summary>
/// SDK内部错误
/// </summary>
[Serializable]
public class MSDKBillingInnerError {
    public ESDKUnityMsg msg = ESDKUnityMsg.SDK2C_Billing_InnerError;
}