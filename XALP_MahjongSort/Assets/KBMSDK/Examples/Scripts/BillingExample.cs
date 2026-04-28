using System;
using System.Collections.Generic;
using UnityEngine;
using LitJson;
#if UNITY_ANDROID
/// <summary>
/// 付费最小示例：查询/购买/检查/更新。
/// 原生侧要求：QueryProductDetails / CheckOrders 传入的是 JSON 数组格式 [...]，需用 LitJson 序列化 List。
/// </summary>
public class BillingExample : MonoBehaviour
{
    public string productId = "com.example.coin60";

    public void QueryProduct()
    {
        if (Application.isEditor)
        {
            Debug.Log("[Billing] Editor 下不调用原生，请在 Android 真机测试。");
            return;
        }
        var prod = new DSDKProductInfo { productId = productId, productType = ESDKProductType.INAPPConsumable };
        var list = new List<DSDKProductInfo> { prod };
        var json = JsonMapper.ToJson(list);
        SDKAPI.QueryProductDetails(json);
        Debug.Log("[Billing] QueryProductDetails " + json);
    }

    public void Purchase()
    {
        if (Application.isEditor)
        {
            Debug.Log("[Billing] Editor 下不调用原生，请在 Android 真机测试。");
            return;
        }
        var order = new DSDKOrderInfo
        {
            billNo = Guid.NewGuid().ToString("N").Substring(0, 16),
            productInfo = new DSDKProductInfo { productId = productId, productType = ESDKProductType.INAPPConsumable }
        };
        var json = JsonMapper.ToJson(order);
        SDKAPI.Purchase(json);
        Debug.Log("[Billing] Purchase " + json);
    }

    /// <summary>
    /// 检查未发奖订单：传入服务器下发的未发奖订单列表（含 purchaseToken）。
    /// 示例仅传空列表做流程测试；正式需传服务器返回的 DSDKOrderInfo 列表。
    /// </summary>
    public void CheckOrders()
    {
        if (Application.isEditor)
        {
            Debug.Log("[Billing] Editor 下不调用原生，请在 Android 真机测试。");
            return;
        }
        var list = new List<DSDKOrderInfo>();
        var json = JsonMapper.ToJson(list);
        SDKAPI.CheckOrders(json);
        Debug.Log("[Billing] CheckOrders " + json);
    }

    public void UpdateRecentPurchase()
    {
        if (Application.isEditor)
        {
            Debug.Log("[Billing] Editor 下不调用原生，请在 Android 真机测试。");
            return;
        }
        SDKAPI.UpdateRecentPurchase();
        Debug.Log("[Billing] UpdateRecentPurchase");
    }
}

#endif


