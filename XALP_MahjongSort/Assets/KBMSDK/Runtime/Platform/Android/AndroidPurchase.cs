#if UNITY_ANDROID

using System.Collections.Generic;
using KBM.SDK.Helper;
using LitJson;


public class AndroidPurchase : BasePurchase
{
    // GooglePlay国家/地区码
    private string mStoreCountryCode = string.Empty;
    // 缓存从服务器、GooglePlay、GM获取的真正有效的地区
    private ERechargeRegion mRechargeRegionByReliableSource;
    private ERechargeRegion mRechargeRegionByServer;
    private ERechargeRegion mRechargeRegionByGooglePlay;
    private ERechargeRegion mRechargeRegionByLocale;

    
    public void Init(string countryCode)
    {
        mStoreCountryCode = countryCode;
        // GameUtil.RegEvent(EGameEventType.BillingReceiveGooglePlayCountryCode, OnBillingReceiveGooglePlayCountryCode);
        // GameUtil.RegEvent(EGameEventType.UpdateRechargeRegionByServer, OnUpdateRechargeRegionByServer);
    }

    public void Dispose()
    {
        // GameUtil.UnRegEvent(EGameEventType.BillingReceiveGooglePlayCountryCode, OnBillingReceiveGooglePlayCountryCode);
        // GameUtil.UnRegEvent(EGameEventType.UpdateRechargeRegionByServer, OnUpdateRechargeRegionByServer);
    }
    
    public void Pay(string billNo, string productId, EProductType productType)
    {
        DSDKOrderInfo orderInfo = new DSDKOrderInfo();
        orderInfo.billNo = billNo;
        orderInfo.productInfo.productId = productId;
        orderInfo.productInfo.productType = (ESDKProductType)productType;

        SDKAPI.Purchase(JsonMapper.ToJson(orderInfo));
    }

    public void CheckOrders(List<DSDKOrderInfo> orderInfoList)
    {
        if (orderInfoList == null || orderInfoList.Count == 0)
            return;

        SDKAPI.CheckOrders(JsonMapper.ToJson(orderInfoList));
    }

    public void QueryProductDetails(List<string> googleProductIdList, EProductType productType)
    {
        if (googleProductIdList is { Count: < 1 })
            return;
        
        List<DSDKProductInfo> productInfoList = new List<DSDKProductInfo>();

        foreach (var googleProductId in googleProductIdList)
        {
            DSDKProductInfo productInfo = new DSDKProductInfo();
            productInfo.productId = googleProductId;
            productInfo.productType = (ESDKProductType)productType;
            productInfoList.Add(productInfo);   
        }

        SDKAPI.QueryProductDetails(JsonMapper.ToJson(productInfoList));
    }

    public void UpdateRecentPurchase()
    {
        SDKAPI.UpdateRecentPurchase();
    }
    
    public ERechargeRegion GetRechargeRegion()
    {
        // 缓存的有效地区
        if (mRechargeRegionByReliableSource != ERechargeRegion.RrNone)
            return mRechargeRegionByReliableSource;
        
        // 服务器回传的订单地区
        var regionByServer = GetRechargeRegionByServer();
        if (regionByServer != ERechargeRegion.RrNone)
        {
            mRechargeRegionByReliableSource = regionByServer;
            return mRechargeRegionByReliableSource;
        }
        
        // Google商店绑定的地区
        var regionByGooglePlay = GetRechargeRegionByStore();
        if (regionByGooglePlay != ERechargeRegion.RrNone)
        {
            mRechargeRegionByReliableSource = regionByGooglePlay;
            return mRechargeRegionByReliableSource;
        }

        // 手机语言环境对应的地区
        var regionByLocale = GetRechargeRegionByLocale();
        if (regionByLocale != ERechargeRegion.RrNone)
            return regionByLocale;

        // if (KaLogEx.IsDev)
        // {
        //     KaLog.LogError($"出现未知问题，无法获取用户的充值地区，使用默认充值地区（美国）");
        // }

        // 默认地区兜底
        var defaultRechargeRegion = RechargeRegion.GetDefaultRechargeRegion();
        return defaultRechargeRegion;
    }

    private ERechargeRegion GetRechargeRegionByServer()
    {
        return mRechargeRegionByServer;
    }
    
    public ERechargeRegion GetRechargeRegionByStore()
    {
        if (mRechargeRegionByGooglePlay != ERechargeRegion.RrNone)
            return mRechargeRegionByGooglePlay;
        
        // 一般通过消息缓存国家/地区码，减少Android和Unity交互次数
        // 这里防止消息丢失导致为空的情况，手动拿一次
        var hasReacquiredCountryCode = false;
        if (string.IsNullOrEmpty(mStoreCountryCode))
        {
            mStoreCountryCode = SDKAPI.GetGooglePlayCountryCode();
            hasReacquiredCountryCode = true;
        }
        
        if(string.IsNullOrEmpty(mStoreCountryCode))
            return ERechargeRegion.RrNone;

        if (hasReacquiredCountryCode)
        {
            TrackCountryCode();
        }
        
        var countryCode = mStoreCountryCode.ToUpper();
        var rechargeRegion = RechargeRegion.GetRechargeRegionByCountryCode(countryCode);
        if (rechargeRegion != ERechargeRegion.RrNone)
        {
            mRechargeRegionByGooglePlay = rechargeRegion;

            if (mRechargeRegionByServer != ERechargeRegion.RrNone
                && mRechargeRegionByServer != mRechargeRegionByGooglePlay)
            {
                // KaLog.LogError($"从GooglePlay更新充值地区时发现和服务器回传地区不一致！优先采用服务器回传地区 GooglePlay国家/地区码：{mStoreCountryCode} GooglePlay回传地区：{mRechargeRegionByGooglePlay} 服务器回传地区：{mRechargeRegionByServer}");
            }
        }

        return rechargeRegion;
    }
    
    private ERechargeRegion GetRechargeRegionByLocale()
    {
        if (mRechargeRegionByLocale != ERechargeRegion.RrNone)
            return mRechargeRegionByLocale;
        
        var rechargeRegion = RechargeRegion.GetLocaleRegion(mStoreCountryCode);
        if (rechargeRegion != ERechargeRegion.RrNone)
        {
            mRechargeRegionByLocale = rechargeRegion;
        }
        
        return rechargeRegion;
    }
    
    // private void OnBillingReceiveGooglePlayCountryCode(GameEventBase eventBase)
    // {
    //     var evt = eventBase as EvtBillingReceiveGooglePlayCountryCode;
    //     if (evt == null)
    //         return;
    //
    //     var countryCode = evt.CountryCode;
    //     if (string.IsNullOrEmpty(countryCode))
    //         return;
    //
    //     mStoreCountryCode = countryCode;
    //     ResetRechargeRegion();
    //
    //     TrackCountryCode();
    // }

    // private void OnUpdateRechargeRegionByServer(GameEventBase eventBase)
    // {
    //     var evt = eventBase as EvtUpdateRechargeRegionByServer;
    //     if (evt == null)
    //         return;
    //
    //     var rechargeRegion = evt.RechargeRegion;
    //     if (rechargeRegion != ERechargeRegion.RrNone)
    //     {
    //         mRechargeRegionByServer = rechargeRegion;
    //         
    //         if (mRechargeRegionByGooglePlay != ERechargeRegion.RrNone
    //             && mRechargeRegionByGooglePlay != mRechargeRegionByServer)
    //         {
    //             KaLog.LogError($"从服务器更新充值地区时发现和GooglePlay回传地区不一致！优先采用服务器回传地区 GooglePlay国家/地区码：{mStoreCountryCode} GooglePlay回传地区：{mRechargeRegionByGooglePlay} 服务器回传地区：{mRechargeRegionByServer}");
    //         }
    //         
    //         ResetRechargeRegion();
    //     }
    // }
    
    public void SetAllowSDKConfirmOrder(bool allowSDKConfirmOrder)
    {
        SDKAPI.SetAllowSDKConfirmOrder(allowSDKConfirmOrder);
    }

    public bool GetAllowSDKConfirmOrder()
    {
        var ret = SDKAPI.GetAllowSDKConfirmOrder();
        return ret;
    }

    public void SetRechargeRegion(ERechargeRegion rechargeRegion)
    {
        mRechargeRegionByReliableSource = rechargeRegion;
    }

    public void ResetRechargeRegion()
    {
        mRechargeRegionByReliableSource = ERechargeRegion.RrNone;
        GetRechargeRegion();
    }

    private void TrackCountryCode()
    {
        // GameGlobal.PlatformManager.UserSetOnce(new Dictionary<string, object>()
        // {
        //     {"country_code",mStoreCountryCode}
        // });
    }
}

#endif