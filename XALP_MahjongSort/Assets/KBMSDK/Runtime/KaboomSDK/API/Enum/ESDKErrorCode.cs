using System;

/// <summary>
/// SDK错误码
/// </summary>
[Serializable]
public enum ESDKErrorCode {
    #region ************************** Base **************************

    /// <summary>
    /// 默认，无意义
    /// </summary>
    Default,
    
    #endregion



    #region ************************** Billing **************************

    /// <summary>
    /// Google服务请求超时
    /// </summary>
    Billing_Google_Service_Timeout = 100,

    /// <summary>
    /// GooglePlay版本低，不支持结算服务
    /// </summary>
    Billing_Google_Feature_Not_Supported,

    /// <summary>
    /// 游戏与GooglePlay连接中断，通常是因为用户网络有问题
    /// </summary>
    Billing_Google_Service_Disconnected,

    /// <summary>
    /// 用户取消支付
    /// </summary>
    Billing_Google_User_Canceled,

    /// <summary>
    /// Google服务不可用，通常是因为用户设备与GooglePlay结算服务之间的网络连接有问题
    /// </summary>
    Billing_Google_Service_Unavailable,

    /// <summary>
    /// Google支付不可用，可能原因：
    /// 1. 用户设备上的 Play 商店应用已过期
    /// 2. 用户位于不受支持的国家/地区
    /// 3. 用户是企业用户，其企业管理员已禁止用户进行购买
    /// 4. Google Play 无法通过用户的付款方式扣款。例如，用户的信用卡可能已过期
    /// </summary>
    Billing_Google_Billing_Unavailable,

    /// <summary>
    /// 用户无法购买 Google Play 结算服务订阅或一次性购买商品
    /// 通常在运营更改完后台商品后，玩家立即购买导致
    /// Google更新商品信息存在一定延迟
    /// </summary>
    Billing_Google_Item_Unavailable,

    /// <summary>
    /// SDK调用API不当，通常是因为SDK向Google API中传递了不正确的参数导致
    /// </summary>
    Billing_Google_Developer_Error,

    /// <summary>
    /// GooglePlay自身发生错误
    /// </summary>
    Billing_Google_Error,

    /// <summary>
    /// 用户已经拥有其尝试购买的订阅或一次性商品，可能原因：
    /// 1.用户确实已拥有该订阅或商品
    /// 2.用户设备本地的Google Play 缓存过时了
    /// </summary>
    Billing_Google_Item_Already_Owned,

    /// <summary>
    /// 用户并未拥有其尝试使用的订阅或一次性商品，可能原因：
    /// 1.用户确实未拥有该订阅或商品
    /// 2.用户设备本地的Google Play 缓存过时了
    /// </summary>
    Billing_Google_Item_Not_Owned,

    /// <summary>
    /// 用户设备和 Play 系统之间的网络连接出现问题
    /// </summary>
    Billing_Google_Network_Error,
    
    #endregion
    
    
    
    
    #region ************************** Ad **************************

    /// <summary>
    /// 广告未加载完毕
    /// </summary>
    Ad_Ad_Not_Ready = 200,

    #endregion
}
