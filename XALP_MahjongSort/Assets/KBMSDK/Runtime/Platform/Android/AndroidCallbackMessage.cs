#if UNITY_ANDROID

using System.Collections.Generic;
using LitJson;

public class AndroidCallbackMessage : BaseCallbackMessage
{
    private object _purchaseEventListener;

    public AndroidCallbackMessage(object purchaseEventListener = null)
    {
        _purchaseEventListener = purchaseEventListener;
    }

    public void SetPurchaseEventListener(object purchaseEventListener)
    {
        _purchaseEventListener = purchaseEventListener;
    }

    private void InvokePurchaseListener(string methodName, params object[] args)
    {
        if (_purchaseEventListener == null)
            return;

        var methodInfo = _purchaseEventListener.GetType().GetMethod(methodName);
        methodInfo?.Invoke(_purchaseEventListener, args);
    }

    public void OnAndroidCallback(string msgJson)
    {
        if (string.IsNullOrEmpty(msgJson))
            return;
        
        MSDKBase baseMsg = JsonMapper.ToObject<MSDKBase>(msgJson);
        switch (baseMsg.msgType)
        {
            //case ESDKUnityMsg.SDK2C_Base_Log:
            //    HandleLog(JsonMapper.ToObject<MSDKLog>(msgJson));
            //    break;
            case ESDKUnityMsg.SDK2C_Billing_ConfirmPurchase:
                HandleConfirmPurchase(JsonMapper.ToObject<MSDKFinishConfirmPurchase>(msgJson));
                break;
            case ESDKUnityMsg.SDK2C_Billing_ErrorCode:
                HandleErrorCode(JsonMapper.ToObject<MSDKBillingErrorCode>(msgJson));
                break;
            case ESDKUnityMsg.SDK2C_Billing_StoreUnfinishedOrder:
                HandleStoreUnfinishedOrder(JsonMapper.ToObject<MSDKNotifyStoreUnfinishedOrders>(msgJson));
                break;
            case ESDKUnityMsg.SDK2C_Billing_DistributeRewards:
                HandleDistributeRewards(JsonMapper.ToObject<MSDKNotifyDistributeRewards>(msgJson));
                break;
            case ESDKUnityMsg.SDK2C_Billing_LaunchBillingFollow:
                HandleLaunchBillingFollow(JsonMapper.ToObject<MSDKFinishLaunchBillingFollow>(msgJson));
                break;
            case ESDKUnityMsg.SDK2C_Billing_PurchaseSuccess:
                HandlePurchaseSuccess(JsonMapper.ToObject<MSDKPurchaseSuccess>(msgJson));
                break;
            case ESDKUnityMsg.SDK2C_Billing_PurchaseFail:
                HandlePurchaseFail(JsonMapper.ToObject<MSDKPurchaseFail>(msgJson));
                break;
            case ESDKUnityMsg.SDK2C_Billing_CheckOrders:
                HandleCheckOrders(JsonMapper.ToObject<MSDKFinishCheckOrders>(msgJson));
                break;
            case ESDKUnityMsg.SDK2C_Billing_ProductDetails:
                HandleProductDetails(JsonMapper.ToObject<MSDKProductDetails>(msgJson));
                break;
            case ESDKUnityMsg.SDK2C_Billing_InnerError:
                HandleBillingInnerError(JsonMapper.ToObject<MSDKBillingInnerError>(msgJson));
                break;
            case ESDKUnityMsg.SDK2C_Billing_DisconnectGooglePlay:
                HandleBillingDisconnectGooglePlay(JsonMapper.ToObject<MSDKBillingDisconnectGooglePlay>(msgJson));
                break;
            case ESDKUnityMsg.SDK2C_Billing_ReceiveGooglePlayCountryCode:
                HandleBillingReceiveGooglePlayCountryCode(JsonMapper.ToObject<MSDKBillingReceiveGooglePlayCountryCode>(msgJson));
                break;
            case ESDKUnityMsg.SDK2C_Review_Complete:
                HandleReviewComplete(JsonMapper.ToObject<MSDKReviewComplete>(msgJson));
                break;
            default:
                break;
        }
    }

    private void HandleConfirmPurchase(MSDKFinishConfirmPurchase msg)
    {
        if (msg == null)
            return;
        
        var orderInfoList = Convert2GameOrderInfo(msg.orderInfoList);
        if (orderInfoList == null || orderInfoList.Count == 0)
            return;

        InvokePurchaseListener("OnConfirmPurchase", orderInfoList);
    }
    
    private List<DSDKOrderInfo> Convert2GameOrderInfo(List<DSDKOrderInfo> orderInfoList)
    {
        if (orderInfoList == null || orderInfoList.Count == 0)
            return null;
        return orderInfoList;

        // List<OrderInfo> result = new List<OrderInfo>();
        // for (int i = 0; i < orderInfoList.Count; ++i)
        // {
        //     DSDKOrderInfo sdkOrderInfo = orderInfoList[i];
        //     
        //     OrderInfo gameOrderInfo = new OrderInfo();
        //     gameOrderInfo.BillNo = sdkOrderInfo.billNo ?? string.Empty;
        //     gameOrderInfo.OrderId = sdkOrderInfo.orderId ?? string.Empty;
        //     gameOrderInfo.ProductId = sdkOrderInfo.productInfo.productId ?? string.Empty;
        //     gameOrderInfo.ProductType = (int)sdkOrderInfo.productInfo.productType;
        //     gameOrderInfo.PurchaseToken = sdkOrderInfo.purchaseToken ?? string.Empty;
        //     
        //     result.Add(gameOrderInfo);
        // }
        //
        // return result;
    }
    
    private void HandleErrorCode(MSDKBillingErrorCode msg)
    {
        if (msg == null)
            return;

        // Log.Error(JsonMapper.ToJson(msg));
    }
    
    private void HandleStoreUnfinishedOrder(MSDKNotifyStoreUnfinishedOrders msg)
    {
        if (msg == null)
            return;

        var orderInfoList = Convert2GameOrderInfo(msg.orderInfoList);
        if (orderInfoList == null || orderInfoList.Count == 0)
            return;

        InvokePurchaseListener("OnStoreUnfinishedOrder", orderInfoList);
    }

    //private void HandleLog(MSDKLog msg)
    //{
    //    if(msg == null)
    //        return;

    //    string logDetail = $"{msg.tag}:{msg.content}";
    //    switch (msg.logLevel)
    //    {
    //        case ESDKLogLevel.Verbose:
    //            KaLog.LogCritical(logDetail);
    //            break;
    //        case ESDKLogLevel.Debug:
    //            KaLog.LogDebug(logDetail);
    //            break;
    //        case ESDKLogLevel.Info:
    //            KaLog.LogInfo(logDetail);
    //            break;
    //        case ESDKLogLevel.Warn:
    //            KaLog.LogWarning(logDetail);
    //            break;
    //        case ESDKLogLevel.Error:
    //            KaLog.LogError(logDetail);
    //            break;
    //    }
    //}

    private void HandleDistributeRewards(MSDKNotifyDistributeRewards msg)
    {
        if (msg == null)
            return;
        
        var orderInfoList = Convert2GameOrderInfo(msg.orderInfoList);
        if (orderInfoList == null || orderInfoList.Count == 0)
            return;

        InvokePurchaseListener("OnDistributeRewards", orderInfoList);
    }
    
    private void HandleCheckOrders(MSDKFinishCheckOrders msg)
    {
        if (msg == null)
            return;

        if (msg.orderInfoList == null || msg.orderInfoList.Count == 0)
            return;

        InvokePurchaseListener("OnCheckOrders", msg.orderInfoList);
    }
    
    private void HandleLaunchBillingFollow(MSDKFinishLaunchBillingFollow msg)
    {
        if (msg == null)
            return;
        
        if (msg.orderInfoList == null || msg.orderInfoList.Count == 0)
            return;

        InvokePurchaseListener("OnLaunchBillingFollow", msg.orderInfoList);
    }
    
    private void HandlePurchaseSuccess(MSDKPurchaseSuccess msg)
    {
        if (msg == null)
            return;
        
        if (msg.orderInfoList == null || msg.orderInfoList.Count == 0)
            return;

        InvokePurchaseListener("OnPurchaseSuccess", msg.orderInfoList);
    }
    
    private void HandlePurchaseFail(MSDKPurchaseFail msg)
    {
        if (msg == null)
            return;
        
        if (msg.orderInfoList == null || msg.orderInfoList.Count == 0)
            return;

        InvokePurchaseListener("OnPurchaseFail", msg.orderInfoList);
    }
    
    private void HandleProductDetails(MSDKProductDetails msg)
    {
        if (msg == null)
            return;

        var productInfoList = msg.productInfoList;
        if (productInfoList == null || productInfoList.Count == 0)
            return;

        // var dataList = new List<ShopItemData>();
        // for (int i = 0; i < productInfoList.Count; ++i)
        // {
        //     var productInfo = productInfoList[i];
        //
        //     var oriFormatPriceStr = productInfo.formatPriceStr;
        //
        //     var data = new ShopItemData();
        //     data.oriPriceStr = oriFormatPriceStr;
        //     data.googleProductId = productInfo.productId;
        //     data.productType = (EProductType)productInfo.productType;
        //     data.formatPriceStr = oriFormatPriceStr;
        //     data.coinType = productInfo.priceCurrencyCode;
        //     data.priceCount = productInfo.priceAmount;
        //     
        //     dataList.Add(data);
        // }
        //
        // var evt = GameEventPool.CreateEvent<EvtReceiveProductPrices>();
        // evt.dataList.AddRange(dataList);
        //
        // GameUtil.SendGameEvent(evt);
    }

    private void HandleBillingInnerError(MSDKBillingInnerError msg)
    {
        InvokePurchaseListener("OnBillingInnerError");
    }
    
    private void HandleBillingDisconnectGooglePlay(MSDKBillingDisconnectGooglePlay msg)
    {
        InvokePurchaseListener("OnBillingDisconnectGooglePlay");
    }
    
    private void HandleBillingReceiveGooglePlayCountryCode(MSDKBillingReceiveGooglePlayCountryCode msg)
    {
        if (msg == null)
            return;
        
        // var evt = GameEventPool.CreateEvent<EvtBillingReceiveGooglePlayCountryCode>();
        // evt.CountryCode = msg.countryCode; 
        // GameUtil.SendGameEvent(evt);
    }

    private void HandleReviewComplete(MSDKReviewComplete msg)
    {
        // var evt = GameEventPool.CreateEvent<EvtGooglePlayReviewComplete>();
        // GameUtil.SendGameEvent(evt);
    }
}

#endif
