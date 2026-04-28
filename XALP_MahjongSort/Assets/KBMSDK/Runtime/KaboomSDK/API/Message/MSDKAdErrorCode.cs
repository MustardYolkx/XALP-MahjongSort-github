using System;

/// <summary>
/// 广告错误码消息
/// </summary>
[Serializable]
public class MSDKAdErrorCode {
    public ESDKUnityMsg msg = ESDKUnityMsg.SDK2C_Ad_ErrorCode;

    /// <summary>
    /// 错误详情
    /// </summary>
    public string errorDetail;
    
    /// <summary>
    /// SDK错误码
    /// </summary>
    public ESDKErrorCode sdkErrorCode;
}