using System;

/// <summary>
/// 支付错误码
/// </summary>
[Serializable]
public class MSDKBillingErrorCode {
    public ESDKUnityMsg msg = ESDKUnityMsg.SDK2C_Billing_ErrorCode;

    /// <summary>
    /// 错误详情
    /// </summary>
    public string errorDetail;

    /// <summary>
    /// Google原始错误码
    /// </summary>
    public int originalErrorCode;

    /// <summary>
    /// SDK错误码
    /// </summary>
    public ESDKErrorCode sdkErrorCode;
}