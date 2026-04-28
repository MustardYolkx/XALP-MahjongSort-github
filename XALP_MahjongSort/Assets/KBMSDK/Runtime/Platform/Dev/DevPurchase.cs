using System.Collections.Generic;
using KBM.SDK.Helper;

public class DevPurchase : BasePurchase
{
    private bool mAllowSDKConfirmOrder;
    private ERechargeRegion mRechargeRegion;
    
    public void Init(string countryCode)
    {
        ResetRechargeRegion(countryCode);
    }
    
    public void Dispose()
    {
        
    }
    
    public void Pay(string billNo, string productId, EProductType productType)
    {
        
    }

    public void CheckOrders(List<DSDKOrderInfo> orderInfoList)
    {
        
    }

    public void QueryProductDetails(List<string> googleProductIdList, EProductType productType)
    {
        
    }
    
    public void UpdateRecentPurchase()
    {
        
    }

    public ERechargeRegion GetRechargeRegion()
    {
        throw new System.NotImplementedException();
    }

    public void ResetRechargeRegion()
    {
        throw new System.NotImplementedException();
    }

    public ERechargeRegion GetRechargeRegionByStore()
    {
        throw new System.NotImplementedException();
    }

    public ERechargeRegion GetRechargeRegion(string countryCode)
    {
        if (mRechargeRegion != ERechargeRegion.RrNone)
            return mRechargeRegion;
        
        var rechargeRegion = RechargeRegion.GetLocaleRegion(countryCode);
        if (rechargeRegion != ERechargeRegion.RrNone)
        {
            mRechargeRegion = rechargeRegion;
            return mRechargeRegion;
        }

        rechargeRegion = RechargeRegion.GetDefaultRechargeRegion();
        return rechargeRegion;
    }

    public ERechargeRegion GetRechargeRegionByStore(string countryCode)
    {
        var ret = GetRechargeRegion(countryCode);
        return ret;
    }

    public void SetRechargeRegion(ERechargeRegion rechargeRegion)
    {
        if (rechargeRegion == ERechargeRegion.RrNone)
            return;
        
        mRechargeRegion = rechargeRegion;
    }

    public void ResetRechargeRegion(string countryCode)
    {
        var rechargeRegion = RechargeRegion.GetLocaleRegion(countryCode);
        if (rechargeRegion != ERechargeRegion.RrNone)
        {
            mRechargeRegion = rechargeRegion;
        }
    }

    public void SetAllowSDKConfirmOrder(bool allowSDKConfirmOrder)
    {
        mAllowSDKConfirmOrder = allowSDKConfirmOrder;
    }

    public bool GetAllowSDKConfirmOrder()
    {
        return mAllowSDKConfirmOrder;
    }
}