#if UNITY_IOS
using System.Collections.Generic;
using KBM.SDK.Helper;

public class IOSPurchase : BasePurchase
{
    // iOS国家/地区码
    private string mStoreCountryCode = string.Empty;
    // 缓存从服务器、iOS、GM获取的真正有效的地区
    private ERechargeRegion mRechargeRegionByReliableSource;
    
    private ERechargeRegion mRechargeRegionByServer;
    private ERechargeRegion mRechargeRegionByGooglePlay;
    private ERechargeRegion mRechargeRegionByLocale;
    
    public void Init(string countryCode)
    {
        mStoreCountryCode = countryCode;
    }

    public void Dispose()
    {
    }

    public void Pay(string billNo, string productId, EProductType productType)
    {
        SDKAPIiOS.Purchase(billNo, productId);
    }

    public void CheckOrders(List<DSDKOrderInfo> orderInfoList)
    {
    }

    public void QueryProductDetails(List<string> googleProductIdList, EProductType productType)
    {
    }

    public void UpdateRecentPurchase()
    {
        SDKAPIiOS.UpdateRecentOrders();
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

        // 默认地区兜底
        var defaultRechargeRegion = RechargeRegion.GetDefaultRechargeRegion();
        return defaultRechargeRegion;
    }

    public void ResetRechargeRegion()
    {
    }
    
    private ERechargeRegion GetRechargeRegionByServer()
    {
        return mRechargeRegionByServer;
    }

    public ERechargeRegion GetRechargeRegionByStore()
    {
        if (mRechargeRegionByGooglePlay != ERechargeRegion.RrNone)
            return mRechargeRegionByGooglePlay;
        
        // 一般通过消息缓存国家/地区码，这里防止消息丢失导致为空的情况，手动拿一次
        if (string.IsNullOrEmpty(mStoreCountryCode))
        {
            mStoreCountryCode = SDKAPIiOS.GetStoreRegionCode();
        }
        
        if(string.IsNullOrEmpty(mStoreCountryCode))
            return ERechargeRegion.RrNone;

        // if (hasReacquiredCountryCode)
        // {
        //     TrackCountryCode();
        // }
        
        var countryCode = mStoreCountryCode.ToUpper();
        var rechargeRegion = RechargeRegion.GetRechargeRegionByCountryCode(countryCode);
        if (rechargeRegion != ERechargeRegion.RrNone)
        {
            mRechargeRegionByGooglePlay = rechargeRegion;

            if (mRechargeRegionByServer != ERechargeRegion.RrNone
                && mRechargeRegionByServer != mRechargeRegionByGooglePlay)
            {
                UnityEngine.Debug.LogError($"从商店更新充值地区时发现和服务器回传地区不一致！优先采用服务器回传地区 国家/地区码：{mStoreCountryCode} 回传地区：{mRechargeRegionByGooglePlay} 服务器回传地区：{mRechargeRegionByServer}");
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

    public void SetRechargeRegion(ERechargeRegion rechargeRegion)
    {
        
    }

    public void SetAllowSDKConfirmOrder(bool allowSDKConfirmOrder)
    {
    }

    public bool GetAllowSDKConfirmOrder()
    {
        return false;
    }
}
#endif