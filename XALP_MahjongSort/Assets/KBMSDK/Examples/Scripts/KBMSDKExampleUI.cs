using System;
using UnityEngine;

#if UNITY_ANDROID
/// <summary>
/// KBMSDK 示例：最小化、去耦合的用法展示。
/// 本示例仅依赖 KBMSDK 的公开 API（如 SDKAPI、ESDKAccountType、ISDKLoginListener、ISDKAdListener 等）。
/// 将本脚本挂到一个场景物体上，运行后通过 OnGUI 展示交互按钮。
/// </summary>
public class KBMSDKExampleUI : MonoBehaviour
{
    private string _playerId = "player_10001";
    private string _testProductId = "com.example.coin60";
    private string _lastLoginUserId = "";
    private string _lastLoginToken = "";
    private string _log = "";

    private void AppendLog(string msg)
    {
        if (string.IsNullOrEmpty(_log)) _log = msg;
        else _log = _log + "\n" + msg;
        Debug.Log(msg);
    }

    private void OnGUI()
    {
        var pad = 10f;
        GUILayout.BeginArea(new Rect(pad, pad, Screen.width - pad * 2, Screen.height - pad * 2));
        GUILayout.Label("KBMSDK 示例 UI (无项目耦合)");

        GUILayout.Space(8);
        GUILayout.Label("账号相关");
        _playerId = GUILayout.TextField(_playerId);
        if (GUILayout.Button("设置游戏账号 SetGamePlayerId"))
        {
            SDKAPI.SetGamePlayerId(_playerId);
            AppendLog("SetGamePlayerId: " + _playerId);
        }
        GUILayout.BeginHorizontal();
        if (GUILayout.Button("游客登录 Guest")) DoLogin(ESDKAccountType.Guest);
        if (GUILayout.Button("Google 登录")) DoLogin(ESDKAccountType.Google);
        if (GUILayout.Button("Facebook 登录")) DoLogin(ESDKAccountType.Facebook);
        GUILayout.EndHorizontal();
        GUILayout.BeginHorizontal();
        if (GUILayout.Button("获取游客ID GetDistinctId")) AppendLog("DistinctId: " + SDKAPI.GetDistinctId());
        if (GUILayout.Button("获取UserId")) AppendLog("UserId: " + SDKAPI.GetUserId());
        if (GUILayout.Button("获取Token")) AppendLog("Token: " + SDKAPI.GetToken());
        GUILayout.EndHorizontal();
        if (GUILayout.Button("登出 Logout"))
        {
            SDKAPI.Logout();
            AppendLog("Logout");
        }
        
        // GUILayout.Space(8);
        // GUILayout.Label("内购相关 (Google)");
        // _testProductId = GUILayout.TextField(_testProductId);
        // if (GUILayout.Button("查询商品 QueryProductDetails"))
        // {
        //     var prod = new DSDKProductInfo { productId = _testProductId, productType = ESDKProductType.INAPPConsumable };
        //     var infoList = new System.Collections.Generic.List<DSDKProductInfo> { prod };
        //     var wrapper = new WrapperList<DSDKProductInfo> { list = infoList };
        //     var json = JsonUtility.ToJson(wrapper);
        //     SDKAPI.QueryProductDetails(json);
        //     AppendLog("QueryProductDetails: " + json);
        // }
        // if (GUILayout.Button("购买 Purchase"))
        // {
        //     var order = new DSDKOrderInfo
        //     {
        //         billNo = Guid.NewGuid().ToString("N").Substring(0, 16),
        //         productInfo = new DSDKProductInfo { productId = _testProductId, productType = ESDKProductType.INAPPConsumable }
        //     };
        //     var json = JsonUtility.ToJson(order);
        //     SDKAPI.Purchase(json);
        //     AppendLog("Purchase: " + json);
        // }
        // if (GUILayout.Button("检查未发奖订单 CheckOrders"))
        // {
        //     var order = new DSDKOrderInfo { billNo = "bill_xxx", orderId = "", purchaseToken = "" };
        //     var list = new System.Collections.Generic.List<DSDKOrderInfo> { order };
        //     var wrapper = new WrapperList<DSDKOrderInfo> { list = list };
        //     var json = JsonUtility.ToJson(wrapper);
        //     SDKAPI.CheckOrders(json);
        //     AppendLog("CheckOrders: " + json);
        // }
        // if (GUILayout.Button("更新最近订单 UpdateRecentPurchase"))
        // {
        //     SDKAPI.UpdateRecentPurchase();
        //     AppendLog("UpdateRecentPurchase");
        // }
        //
        // GUILayout.Space(8);
        // GUILayout.Label("广告相关");
        // if (GUILayout.Button("播放广告 ShowAd"))
        // {
        //     var adListener = new ISDKAdListener
        //     {
        //         OnShowSuccess = adInfoJson => AppendLog("Ad Success: " + adInfoJson),
        //         OnShowFail = unitId => AppendLog("Ad Fail: " + unitId)
        //     };
        //     SDKAPI.ShowAd(adListener);
        // }
        // GUILayout.BeginHorizontal();
        // if (GUILayout.Button("GetApplovinAdId")) AppendLog("ApplovinAdId: " + SDKAPI.GetApplovinAdId());
        // if (GUILayout.Button("GetGAID")) AppendLog("GAID: " + SDKAPI.GetGAID());
        // if (GUILayout.Button("GetAFID")) AppendLog("AFID: " + SDKAPI.GetAFID());
        // GUILayout.EndHorizontal();
        //
        // GUILayout.Space(8);
        // GUILayout.Label("数据统计");
        // if (GUILayout.Button("Track 普通事件"))
        // {
        //     // 这里为了避免引入第三方 JSON 库，使用一个简单对象做演示。
        //     var props = new ExampleProps { TestInt = 1, TestString = "Hello" };
        //     var propsJson = JsonUtility.ToJson(props);
        //     SDKAPI.Track("ExampleEvent", propsJson);
        //     AppendLog("Track ExampleEvent: " + propsJson);
        // }
        // if (GUILayout.Button("EnableAutoTrack"))
        // {
        //     SDKAPI.EnableAutoTrack();
        //     AppendLog("EnableAutoTrack");
        // }

        GUILayout.Space(8);
        GUILayout.Label("调试信息");
        GUILayout.Label("Last Login UserId: " + _lastLoginUserId);
        GUILayout.Label("Last Login Token: " + _lastLoginToken);
        GUILayout.TextArea(_log, GUILayout.MinHeight(120));

        GUILayout.EndArea();
    }

    private void DoLogin(ESDKAccountType accountType)
    {
        var listener = new ISDKLoginListener
        {
            OnSuccess = (uid, token) => { _lastLoginUserId = uid; _lastLoginToken = token; AppendLog($"Login Success: {uid}"); },
            OnCancel = () => AppendLog("Login Cancel"),
            OnFail = reason => AppendLog("Login Fail: " + reason)
        };
        Debug.Log("login====== begin test");
        
        SDKTrace.Init(true);
        SDKAPI.Login(accountType, listener);
    }

    // 包装类：用于 JsonUtility 支持 List 序列化
    [Serializable]
    private class WrapperList<T>
    {
        public System.Collections.Generic.List<T> list;
    }

    [Serializable]
    private class ExampleProps
    {
        public int TestInt;
        public string TestString;
    }
}
#endif



