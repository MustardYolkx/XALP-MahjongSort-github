using System.Collections.Generic;
using KBM.SDK.Helper;

public interface BasePurchase
{
    void Init(string countryCode);
    void Dispose();
    void Pay(string billNo, string productId, EProductType productType);

    void CheckOrders(List<DSDKOrderInfo> orderInfoList);

    void QueryProductDetails(List<string> googleProductIdList, EProductType productType);
    void UpdateRecentPurchase();
    ERechargeRegion GetRechargeRegion();
    void ResetRechargeRegion();
    ERechargeRegion GetRechargeRegionByStore();
    void SetRechargeRegion(ERechargeRegion rechargeRegion);
    void SetAllowSDKConfirmOrder(bool allowSDKConfirmOrder);
    bool GetAllowSDKConfirmOrder();
}