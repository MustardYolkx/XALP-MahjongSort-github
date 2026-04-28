using UnityEngine;

/// <summary>
/// 示例按钮的序列化数据：运行时由 DemoBinder 读取并绑定 onClick，解决 Edit 模式添加的监听器在 Play 时丢失的问题。
/// </summary>
public class DemoButtonAction : MonoBehaviour
{
    [Tooltip("示例组件类型名，如 AdsExample")]
    public string componentTypeName;
    [Tooltip("要调用的方法名，如 ShowBannerBottom")]
    public string methodName;
}
