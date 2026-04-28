using UnityEngine;
#if UNITY_ANDROID
/// <summary>
/// 登录最小示例：游客/Google/Facebook。需在真机运行；Editor 下仅打日志。
/// </summary>
public class LoginExample : MonoBehaviour
{
    public void LoginGuest()
    {
        DoLogin(ESDKAccountType.Guest);
    }

    public void LoginGoogle()
    {
        DoLogin(ESDKAccountType.Google);
    }

    public void LoginFacebook()
    {
        DoLogin(ESDKAccountType.Facebook);
    }

    private void DoLogin(ESDKAccountType type)
    {
        if (Application.isEditor)
        {
            Debug.Log("[Login] Editor 下不调用原生登录，请在 Android 真机测试。");
            return;
        }

        var listener = new ISDKLoginListener
        {
            OnSuccess = (uid, token) => Debug.Log($"[Login] Success uid={uid}"),
            OnCancel = () => Debug.Log("[Login] Cancel"),
            OnFail = reason => Debug.LogWarning($"[Login] Fail {reason}")
        };
        SDKAPI.Login(type, listener);
    }
}
#endif


