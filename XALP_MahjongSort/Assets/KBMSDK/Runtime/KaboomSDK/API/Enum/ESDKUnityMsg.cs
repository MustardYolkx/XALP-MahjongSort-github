using System;

/// <summary>
/// SDK发给Unity的消息的类型
/// </summary>
[Serializable]
public enum ESDKUnityMsg {
    #region ************************** Base **************************

    /// <summary>
    /// 默认，无意义
    /// </summary>
    SDK2C_Base_Default = 0,

    /// <summary>
    /// 日志
    /// </summary>
    SDK2C_Base_Log,
    
    #endregion



    #region ************************** Billing **************************

    /// <summary>
    /// 核销订单完毕
    /// </summary>
    SDK2C_Billing_ConfirmPurchase = 100,

    /// <summary>
    /// 支付错误码
    /// </summary>
    SDK2C_Billing_ErrorCode,

    /// <summary>
    /// 通知服务器存储Google订单号和PurchaseToken
    /// </summary>
    SDK2C_Billing_StoreUnfinishedOrder,

    /// <summary>
    /// 通知服务器发奖
    /// </summary>
    SDK2C_Billing_DistributeRewards,

    /// <summary>
    /// 成功拉起支付
    /// </summary>
    SDK2C_Billing_LaunchBillingFollow,

    /// <summary>
    /// 付款成功
    /// </summary>
    SDK2C_Billing_PurchaseSuccess,

    /// <summary>
    /// 付款失败
    /// </summary>
    SDK2C_Billing_PurchaseFail,

    /// <summary>
    /// 检查未发奖订单完毕
    /// </summary>
    SDK2C_Billing_CheckOrders,

    /// <summary>
    /// 查询商品信息完毕
    /// </summary>
    SDK2C_Billing_ProductDetails,
    
    /// <summary>
    /// SDK内部错误
    /// </summary>
    SDK2C_Billing_InnerError,
    
    /// <summary>
    /// 未连接Google商店
    /// </summary>
    SDK2C_Billing_DisconnectGooglePlay,
    
    /// <summary>
    /// 收到GooglePlay国家/地区代码
    /// </summary>
    SDK2C_Billing_ReceiveGooglePlayCountryCode,
    #endregion

    
    
    #region ************************** Ad **************************

    /// <summary>
    /// 广告错误码
    /// </summary>
    SDK2C_Ad_ErrorCode = 200,

    #endregion
    
    
    
    #region ************************** GooglePlay **************************

    /// <summary>
    /// 商店评价结束
    /// </summary>
    SDK2C_Review_Complete = 300,

    #endregion
}