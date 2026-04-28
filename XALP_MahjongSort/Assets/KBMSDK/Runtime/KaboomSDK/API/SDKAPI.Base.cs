#if UNITY_ANDROID

public partial class SDKAPI
{
    #region ************************** Base **************************

    /// <summary>
    /// 初始化SDK
    /// </summary>
    /// <param name="cfgJson">SDKConfig转成的json</param>
    public static void Init(string cfgJson)
    {
        _androidAPI?.CallStatic("Init",cfgJson);
    }

    /// <summary>
    /// 获取当前时区
    /// </summary>
    /// <returns></returns>
    public static double GetTimeZone()
    {
        var ret =_androidAPI?.CallStatic<double>("GetTimeZone") ?? 0.0f;
        if (ret == 0)
        {
            // 我靠，通过数数拿时区失败了
            // 通过unity再拿一遍看看
            ret = System.TimeZone.CurrentTimeZone.GetUtcOffset(System.DateTime.Now).Hours;
        }
        return ret;
    }

    /// <summary>
    /// 获取设备id
    /// </summary>
    /// <returns></returns>
    public static string GetDeviceId()
    {
        return _androidAPI?.CallStatic<string>("GetDeviceId");
    }

    /// <summary>
    /// 获取国家/地区代码
    /// </summary>
    /// <returns></returns>
    public static string GetLocalRegion()
    {
        return _androidAPI?.CallStatic<string>("GetLocalRegion");
    }

    /// <summary>
    /// 获取预置属性的值，若预置属性被禁用了，则返回值为对应数据类型的默认值
    /// </summary>
    /// <param name="propertyType">预置属性类型，查看ESDKPresetProperty</param>
    /// <returns>属性值</returns>
    public static string GetPresetPropertyValue(ESDKPresetProperty propertyType)
    {
        return _androidAPI?.CallStatic<string>("GetPresetPropertyValue",(int)propertyType);
    }
    
    /// <summary>
    /// 拉起评价流程
    /// </summary>
    public static void LaunchReviewFlow()
    {
        _androidAPI?.CallStatic("LaunchReviewFlow");
    }
    
    /// <summary>
    /// 发送邮件
    /// </summary>
    /// <param name="receiverAddress"></param>
    public static void SendEmail(string receiverAddress)
    {
        _androidAPI?.CallStatic("SendEmail", receiverAddress);
    }

    #endregion
}

#endif
