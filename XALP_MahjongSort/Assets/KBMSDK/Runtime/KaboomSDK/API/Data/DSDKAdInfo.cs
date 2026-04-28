
using System;

/// <summary>
/// 广告信息
/// </summary>
[Serializable]
public class DSDKAdInfo {
    /// <summary>
    /// 广告收益，单位：美元
    /// </summary>
    public double revenueInUSD;

    /// <summary>
    /// 广告收益精度
    /// </summary>
    public string revenuePrecision;

    /// <summary>
    /// 国家码
    /// </summary>
    public string countryCode;

    /// <summary>
    /// 第三方广告媒体名
    /// </summary>
    public string networkName;

    /// <summary>
    /// Max广告单元id
    /// </summary>
    public string maxAdUnitId;

    /// <summary>
    /// 广告样式，如：REWARDED(激励广告)、BANNER(横幅广告)
    /// </summary>
    public string adFormat;

    /// <summary>
    /// 广告展位
    /// </summary>
    public string placement;

    /// <summary>
    /// 第三方广告媒体广告展位id
    /// </summary>
    public string networkPlacement;

    /// <summary>
    /// 自定义奖励标签
    /// </summary>
    public string rewardLabel;

    /// <summary>
    /// 自定义奖励数量
    /// </summary>
    public int rewardAmount = 0;
}