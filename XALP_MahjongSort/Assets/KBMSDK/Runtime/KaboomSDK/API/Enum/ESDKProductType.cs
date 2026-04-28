
using System;

/// <summary>
/// 内购商品类型
/// </summary>
[Serializable]
public enum ESDKProductType {
    // 默认值
    Default,
    // 订阅
    SUBS,
    // 一次性消耗型商品
    INAPPConsumable,
    // 一次性非消耗型商品
    INAPPNonConsumable,
}