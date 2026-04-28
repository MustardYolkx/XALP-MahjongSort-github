
using System;
using UnityEngine;

/// <summary>
/// 动态公共事件属性接口
/// </summary>
public class ISDKDynamicSuperPropertyGetter : AndroidJavaProxy {
    public Func<string> OnGetPropertiesJson;

    public ISDKDynamicSuperPropertyGetter() : base("com.kaboom.casual.ISDKDynamicSuperPropertyGetter")
    {
        
    }

    /// <summary>
    /// 获取动态公共事件属性Json
    /// </summary>
    /// <returns></returns>
    public string GetPropertiesJson()
    {
        return OnGetPropertiesJson?.Invoke();
    }
}