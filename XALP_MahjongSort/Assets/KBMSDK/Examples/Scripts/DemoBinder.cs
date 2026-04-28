using System;
using System.Reflection;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 运行时为带 DemoButtonAction 的按钮绑定 onClick，解决 Editor 中 AddListener 不序列化导致 Play 时无响应的问题。
/// </summary>
public class DemoBinder : MonoBehaviour
{
    private void Start()
    {
        BindAll();
    }

    private void BindAll()
    {
        var actions = GetComponentsInChildren<DemoButtonAction>(true);
        int bound = 0;
        foreach (var action in actions)
        {
            if (string.IsNullOrEmpty(action.componentTypeName) || string.IsNullOrEmpty(action.methodName))
                continue;
            var btn = action.GetComponent<Button>();
            if (btn == null)
                continue;
            var type = FindType(action.componentTypeName);
            if (type == null)
            {
                Debug.LogWarning($"[KBMSDK Demo] 未找到类型: {action.componentTypeName}");
                continue;
            }
            var section = action.transform.parent;
            if (section == null) continue;
            var holder = section.Find("_Holder");
            if (holder == null) continue;
            var target = holder.GetComponent(type);
            if (target == null)
            {
                Debug.LogWarning($"[KBMSDK Demo] 未找到组件 {action.componentTypeName} on _Holder");
                continue;
            }
            var mi = type.GetMethod(action.methodName, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
            if (mi == null)
            {
                Debug.LogWarning($"[KBMSDK Demo] 未找到方法: {action.componentTypeName}.{action.methodName}");
                continue;
            }
            var component = target;
            var method = mi;
            btn.onClick.AddListener(() =>
            {
                Debug.Log($"[KBMSDK Demo] 点击: {action.componentTypeName}.{action.methodName}");
                try
                {
                    method.Invoke(component, null);
                }
                catch (Exception ex)
                {
                    // 反射 Invoke 抛出的真实异常在 InnerException 里
                    var inner = ex is TargetInvocationException tie ? tie.InnerException : ex;
                    var msg = inner != null ? inner.Message : ex.Message;
                    var stack = inner != null ? inner.StackTrace : ex.StackTrace;
                    Debug.LogError($"[KBMSDK Demo] 调用异常: {msg}\n{stack}\n(外层 Invocation: {ex.Message})");
                }
            });
            bound++;
        }
        if (bound > 0)
            Debug.Log($"[KBMSDK Demo] 已绑定 {bound} 个按钮");
    }

    private static Type FindType(string typeName)
    {
        foreach (var asm in AppDomain.CurrentDomain.GetAssemblies())
        {
            var t = asm.GetType(typeName);
            if (t != null) return t;
        }
        return null;
    }
}
