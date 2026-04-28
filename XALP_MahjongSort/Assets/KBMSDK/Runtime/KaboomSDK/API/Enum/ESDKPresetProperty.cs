
using System;

/// <summary>
/// 数数预置属性，形式：{属性值数据类型}_{属性名}
/// </summary>
[Serializable]
public enum ESDKPresetProperty {
    // 应用包名或进程名
    String_Bundle_Id,
    // 用户设备的网络运营商，如中国移动，中国电信等
    String_Carrier,
    // 用户的设备 ID，Android 取 androidID
    String_Device_Id,
    // 用户设备的型号，如 iPhone 8 等
    String_Device_Model,
    // 用户设备的制造商，如 Apple，vivo 等
    String_Manufacture,
    // 上传事件时的网络状态，如 WIFI、3G、4G 等
    String_Network_Type,
    // 操作系统，如 Android、iOS 等
    String_Os,
    // 操作系统版本，如iOS 11.2.2、Android 8.0.0 等
    String_Os_Version,
    // 用户设备的屏幕高度，如 1920 等
    Int_Screen_Height,
    // 用户设备的屏幕宽度，如 1080 等
    Int_Screen_Width,
    // 用户设备的系统语言(ISO 639-1，即两位小写英文字母)，如 zh, en 等
    String_System_Language,
    // 时区偏移，数据时间相对 UTC 时间的偏移小时数
    Double_Zone_Offset,
    // APP 版本
    String_App_Version,
    // 程序安装时间
    String_Install_Time,
    // 设备是否是模拟器
    Boolean_Is_Simulator,
    // 用户设备的当前剩余内存和总内存，单位GB，如 1.4/2.4
    String_Ram,
    // 用户设备的当前剩余存储空间和总存储空间，单位GB，如 30/200
    String_Disk,
    // 设备帧率，如 60
    Int_Fps,
    // 设备类型，如 "Tablet"、"Phone"
    String_Device_Type,
}
