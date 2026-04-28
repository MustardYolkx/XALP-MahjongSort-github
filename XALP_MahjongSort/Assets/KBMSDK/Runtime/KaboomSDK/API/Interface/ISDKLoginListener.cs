
using System;
using UnityEngine;

/**
 * 登录监听器
 */
public class ISDKLoginListener : AndroidJavaProxy
{
    public Action<string, string> OnSuccess;
    public Action OnCancel;
    public Action<string> OnFail;

    public ISDKLoginListener() : base("com.kaboom.casual.ISDKLoginListener")
    {
        
    }

    /// <summary>
    /// 登录成功
    /// </summary>
    /// <param name="userId">三方平台用户id</param>
    /// <param name="token">登录令牌</param>
    public void Success(string userId, string token)
    {
        OnSuccess?.Invoke(userId,token);
    }

    /// <summary>
    /// 用户取消登录
    /// </summary>
    public void Cancel()
    {
        OnCancel?.Invoke();
    }

    /// <summary>
    /// 登录失败
    /// </summary>
    /// <param name="reason">失败原因</param>
    public void Fail(string reason)
    {
        OnFail?.Invoke(reason);
    }
}