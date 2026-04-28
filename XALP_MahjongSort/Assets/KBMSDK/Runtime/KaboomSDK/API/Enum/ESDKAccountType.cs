
using System;

/// <summary>
/// 账号类型
/// </summary>
[Serializable]
public enum ESDKAccountType {
    // 默认值,无意义
    Default = 0,
    Facebook = 1 << 0,
    Google = 1 << 1,
    Guest = 1 << 2,
    iOS = 1 << 3,
}