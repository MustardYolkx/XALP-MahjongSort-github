using System;
using System.Collections.Generic;
using KBM.SDK.Helper;
using LitJson;
using UnityEngine;


public interface IPurchaseEventListener
{
    void OnConfirmPurchase(List<DSDKOrderInfo> orderInfoList);
    void OnStoreUnfinishedOrder(List<DSDKOrderInfo> orderInfoList);
    void OnDistributeRewards(List<DSDKOrderInfo> orderInfoList);
    void OnLaunchBillingFollow(List<DSDKOrderInfo> orderInfoList);
    void OnPurchaseSuccess(List<DSDKOrderInfo> orderInfoList);
    void OnPurchaseFail(List<DSDKOrderInfo> orderInfoList);
    void OnCheckOrders(List<DSDKOrderInfo> orderInfoList);
    void OnBillingInnerError();
    void OnBillingDisconnectGooglePlay();
}

public class PlatformManager //: Singleton<PlatformManager>
{
    private BaseCallbackMessage baseCallbackMessage;

    private BaseTools baseTools;
    private BasePlatform basePlatform;
    private BaseAccount baseAccount;
    private BaseAD baseAD;
    private BasePurchase basePurchase;
    private BaseTrace baseTrace;
    private ITraceEventListener traceEventListener;
    private IPurchaseEventListener purchaseEventListener;
    
    private bool useSDK;

    /// <summary>
    /// iOS IAP 服务端校验通过时触发，游戏可订阅此事件并转换为自己的订单类型进行处理。
    /// </summary>
    public static event Action<List<DSDKOrderInfo>> OnIOSConfirmPurchase;

    public void Register(bool useSDK, object version, string countryCode, ITraceEventListener listener)
    {
        this.useSDK = useSDK;
        
        // SDKTrace.Init(useSDK);
        
        InitCallbackMessage();
        InitTools();
        InitPlatform();
        InitLogin();
        InitAD();
        InitPurchase(countryCode);
        InitTrace();
        SetTraceEventListener(listener);

        // if (basePlatform.RequestServer() == string.Empty)
        // {
        //     Debug.LogWarning("推荐服务器是空的");
        //
        //     var serverList = RequestServerList();
        //     if (serverList.Count > 0)
        //     {
        //         SetServerCurrent(serverList[0]);
        //     }
        //     else
        //     {
        //         Debug.LogWarning("服务器列表是空的");
        //     }
        //
        // }
        // else
        // {
        //     SetServerCurrent(basePlatform.RequestServer());
        // }

        UserSet(new Dictionary<string, object>()
        {
            { "app_version", version },
        });

    }

    public void Dispose()
    {
        basePurchase?.Dispose();
        baseAD?.Dispose();
        traceEventListener?.Dispose();
    }
    
    public void Update()
    {
        MainThreadSyncContext.Current.Update();
        traceEventListener?.Update();
    }

    public void InitCallbackMessage()
    {
        if (Application.isEditor)
        {
            baseCallbackMessage = new DevCallbackMessage();
        }
        else
        {
            if (useSDK)
            {
#if UNITY_ANDROID
                baseCallbackMessage = new AndroidCallbackMessage(purchaseEventListener);
#endif
            }
            else
            {
                baseCallbackMessage = new DevCallbackMessage();
            }
        }
    }

    public void InitTools()
    {
        if (Application.isEditor)
        {
            baseTools = new DevTools();
        }
        else
        {
            if (useSDK)
            {
#if UNITY_ANDROID
                if (Application.platform == RuntimePlatform.Android)
                    baseTools = new AndroidTools();
#endif
#if UNITY_IOS
                if (Application.platform == RuntimePlatform.IPhonePlayer)
                {
                    baseTools = new IOSTools();
                }
#endif
            }
            else
            {
                baseTools = new DevTools();
            }
        }

    }

    public void SetPurchaseEventListener(IPurchaseEventListener listener)
    {
        purchaseEventListener = listener;

#if UNITY_ANDROID
        if (baseCallbackMessage is AndroidCallbackMessage androidCallbackMessage)
        {
            androidCallbackMessage.SetPurchaseEventListener(listener);
        }
#endif
    }


    public void InitPlatform()
    {
        if (Application.isEditor)
        {
            basePlatform = new DevPlatform();
        }
        else
        {
            if (useSDK)
            {
#if UNITY_ANDROID
                if (Application.platform == RuntimePlatform.Android)
                    basePlatform = new AndroidPlatform();
#endif
#if UNITY_IOS
                if (Application.platform == RuntimePlatform.IPhonePlayer)
                {
                    basePlatform = new iOSPlatform();
                }
#endif
            }
            else
            {
                basePlatform = new DevPlatform();
            }
        }

    }
    public void InitLogin()
    {
        if (Application.isEditor)
        {
            baseAccount = new DevAccount();
        }
        else
        {
            if (useSDK)
            {
#if UNITY_ANDROID
                if (Application.platform == RuntimePlatform.Android)
                    baseAccount = new AndroidAccount();
#endif
#if UNITY_IOS
                if (Application.platform == RuntimePlatform.IPhonePlayer)
                {
                    baseAccount = new IOSAccount();
                }      
#endif
            }
            // Debug包允许手动输入账号的情况下，不使用SDK的账号系统
            else
            {
                baseAccount = new DevAccount();
            }
        }
    }
    public void InitAD()
    {
        if (Application.isEditor)
        {
            baseAD = new DevAD();
        }
        else
        {
            if (useSDK)
            {
#if UNITY_ANDROID
                if (Application.platform == RuntimePlatform.Android)
                    baseAD = new AndroidAD();
#endif
#if UNITY_IOS
                if (Application.platform == RuntimePlatform.IPhonePlayer)
                    baseAD = new IOSAD();
#endif
            }
            else
            {
                baseAD = new DevAD();
            }
        }

        baseAD.Init();
    }

    public void InitPurchase(string countryCode)
    {
        if (Application.isEditor)
        {
            basePurchase = new DevPurchase();
        }
        else
        {
            if (useSDK)
            {
#if UNITY_ANDROID
                if (Application.platform == RuntimePlatform.Android)
                    basePurchase = new AndroidPurchase();
#endif
#if UNITY_IOS
                if (Application.platform == RuntimePlatform.IPhonePlayer)
                    basePurchase = new IOSPurchase();
#endif
            }
            else
            {
                basePurchase = new DevPurchase();
            }
        }

        basePurchase.Init(countryCode);
    }
    public void InitTrace()
    {
        if (Application.isEditor)
        {
            baseTrace = new DevTrace();
        }
        else
        {
            if (useSDK)
            {
#if UNITY_ANDROID
                if (Application.platform == RuntimePlatform.Android)
                    baseTrace = new AndroidTrace();
#endif
#if UNITY_IOS
                if (Application.platform == RuntimePlatform.IPhonePlayer)
                    baseTrace = new IOSTrace();
#endif
            }
            else
            {
                baseTrace = new DevTrace();
            }
        }

    }


    public void SetTraceEventListener(ITraceEventListener listener)
    {
        if (listener == null)
            return;
            
        traceEventListener = listener;
        traceEventListener.Init();
    }

    #region 回调
    public void OnAndroidCallback(string jsonstr)
    {
        baseCallbackMessage.OnAndroidCallback(jsonstr);
    }
    #endregion


    #region 平台
    public List<string> RequestServerList()
    {
        return basePlatform.RequestServerList();
    }
    public void SetServerCurrent(string server)
    {
        Debug.LogFormat($"SetServerCurrent server={server}");
        basePlatform.SetServerCurrent(server);
    }
    public string GetServerCurrent()
    {
        return basePlatform.GetServerCurrent();
    }

    public string GetTimeZone()
    {
        return basePlatform.GetTimeZone().ToString();
    }

    public string GetUserRegion()
    {
        return basePlatform.GetUserRegion();
    }

    public void SendEmail(string receiverAddress)
    {
        basePlatform.SendEmail(receiverAddress);
    }

    public void LaunchReviewFlow()
    {
        basePlatform.LaunchReviewFlow();
    }

    #endregion


    #region 账号

    public void SetPlatformAccount(string account)
    {
        baseAccount.SetPlatformAccount(account);
    }

    public string GetPlatformAccount()
    {
        return baseAccount.GetPlatformAccount() + "$kaboom";
    }

    public string GetDistinctId()
    {
        return baseAccount.GetDistinctId();
    }

    public string GetGameAccountToken()
    {
        Debug.LogFormat($"CurrentAccountType:{baseAccount.GetAccountType()}");
        switch (baseAccount.GetAccountType())
        {
            case ESDKAccountType.Facebook:
                if (Application.platform == RuntimePlatform.Android)
                    return baseAccount.GetToken() + "$facebook";
                else
                    return baseAccount.GetToken() + "$facebookios";
            case ESDKAccountType.Google:
                return baseAccount.GetToken() + "$google";
            case ESDKAccountType.iOS:
#if UNITY_IOS
                return (baseAccount as IOSAccount)?.GetAuthorizationCode() + "$apple";
#else
                return "$apple";
#endif
            default:
                return baseAccount.GetToken() + "$guest";
        }
    }

    public void Login(ESDKAccountType accountType, Action<string, string> onSuccess = null, Action<string> onFail = null)
    {
        Dictionary<string, object> info = new();
        switch (accountType)
        {
            case ESDKAccountType.Facebook:
                info.Add("login_type", "facebook");
                break;
            case ESDKAccountType.Google:
                info.Add("login_type", "google");
                break;
            case ESDKAccountType.Guest:
                info.Add("login_type", "guest");
                break;
            case ESDKAccountType.iOS:
                info.Add("login_type", "apple");
                break;
            default:
                info.Add("login_type", "default");
                break;
        }
        Track("client_login", info);
        //baseTrace.Track("client_login");

        baseAccount.Login(accountType, onSuccess, onFail);
    }

    public void Logout()
    {
        baseAccount.Logout();
    }

    /// <summary>
    /// 成功登录游戏，设置SDK参数
    /// </summary>
    /// <param name="playerId">游戏账号id</param>
    public void SetGamePlayerId(ulong playerId)
    {
        baseAccount.SetGamePlayerId(playerId.ToString());

        SetTraceParam(playerId);
    }

    public ESDKAccountType GetAccountType()
    {
        return baseAccount.GetAccountType();
    }
    public ESDKAccountType GetCacheAccountType()
    {
        return baseAccount.GetCacheAccountType();
    }

    public void ResetCacheAccountType()
    {
        baseAccount.ResetAccountType();
    }


    #endregion


    #region 广告

    public void SetJumpAD(bool enable)
    {
        baseAD.SetJumpAD(enable);

    }

    public void ShowAD(string clickPos, Action onSuccess = null, Action onFail = null)
    {
        if (baseAD.GetJumpAD())
        {
            // 这里的打点要怎么处理？
            onSuccess?.Invoke();
            return;
        }

        // 玩家点击广告
        Track("iaa_click", new Dictionary<string, object>()
        {
            { "iaa_position", clickPos },
            { "iaa_id", baseAD.GetAdId() },
        });


        // var clickEvt = GameEventPool.CreateEvent<EvtIaaClick>();
        // clickEvt.position = clickPos;
        // clickEvt.adId = baseAD.GetAdId();
        // GameUtil.SendGameEvent(clickEvt);

        // 广告播放成功
        Action<string> onAdShowSuccess = adInfoJson =>
        {
            var adInfo = JsonMapper.ToObject<DSDKAdInfo>(adInfoJson);
            var adId = adInfo.maxAdUnitId;
            var amount = adInfo.revenueInUSD;
            var label = adInfo.revenuePrecision;

            // var completeEvt = GameEventPool.CreateEvent<EvtIaaComplete>();
            // completeEvt.position = clickPos;
            // completeEvt.adId = adId;
            // completeEvt.cost = amount;
            // completeEvt.costLabel = label;
            // completeEvt.info = adInfoJson;
            // completeEvt.success = true;
            // GameUtil.SendGameEvent(completeEvt);

            Track("iaa_complete", new Dictionary<string, object>()
        {
            { "iaa_position", clickPos },
            {"iaa_id" ,adId },
            {"iaa_cost" ,amount },
            {"iaa_cost_label" ,label },
            {"iaa_info" ,adInfoJson },
            {"iaa_success" ,true },
        });

            var iaaTimeProp = new Dictionary<string, object>() { { "first_iaa_time", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") } };
            baseTrace.UserSetOnce(JsonMapper.ToJson(iaaTimeProp));

            var iaaCostProp = new Dictionary<string, object>() { { "total_iaa_cost", amount } };
            baseTrace.UserAdd(JsonMapper.ToJson(iaaCostProp));

            var addProp = new Dictionary<string, object>()
            {
                { "total_ad_frequency", 1 }
            };
            baseTrace.UserAdd(JsonMapper.ToJson(addProp));

            onSuccess?.Invoke();
        };

        // 广告播放失败
        Action<string> onAdShowFail = maxAdUnitId =>
        {
            
            Track("iaa_complete", new Dictionary<string, object>()
        {
            { "iaa_position", clickPos },
            {"iaa_id" ,maxAdUnitId },
            {"iaa_cost" ,0 },
            {"iaa_cost_label" ,string.Empty },
            {"iaa_info", string.Empty },
            {"iaa_success" ,false },
        });
            // var completeEvt = GameEventPool.CreateEvent<EvtIaaComplete>();
            // completeEvt.position = clickPos;
            // completeEvt.adId = maxAdUnitId;
            // completeEvt.cost = 0;
            // completeEvt.costLabel = string.Empty;
            // completeEvt.info = string.Empty;
            // completeEvt.success = false;
            // GameUtil.SendGameEvent(completeEvt);
            //
            // GameUtil.ShowFloatingTips("UI_Ad_Watch_Fail");


            onFail?.Invoke();
        };

        baseAD.ShowAD(onAdShowSuccess, onAdShowFail);
    }

    /// <summary>展示 Banner，position 为 "top" 或 "bottom"</summary>
    public void ShowBanner(string position)
    {
        baseAD.ShowBanner(position ?? "bottom");
    }

    public void HideBanner()
    {
        baseAD.HideBanner();
    }

    public void DestroyBanner()
    {
        baseAD.DestroyBanner();
    }

    /// <summary>展示插屏广告</summary>
    public void ShowInterstitial(Action onSuccess = null, Action onFail = null)
    {
        if (baseAD.GetJumpAD())
        {
            // 这里的打点要怎么处理？
            onSuccess?.Invoke();
            return;
        }
        // 广告播放成功
        Action<string> onAdShowSuccess = adInfoJson =>
        {
            var adInfo = JsonMapper.ToObject<DSDKAdInfo>(adInfoJson);
            var adId = adInfo.maxAdUnitId;
            var amount = adInfo.revenueInUSD;
            var label = adInfo.revenuePrecision;

            Track("iaa_interstitialAD", new Dictionary<string, object>()
        {
            {"iaa_id" ,adId },
            {"iaa_cost" ,amount },
            {"iaa_cost_label" ,label },
            {"iaa_info" ,adInfoJson },
            {"iaa_success" ,true },
        });

            var iaaTimeProp = new Dictionary<string, object>() { { "first_interstitialAD_time", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") } };
            baseTrace.UserSetOnce(JsonMapper.ToJson(iaaTimeProp));

            var iaaCostProp = new Dictionary<string, object>() { { "total_interstitialAD_cost", amount } };
            baseTrace.UserAdd(JsonMapper.ToJson(iaaCostProp));

            var addProp = new Dictionary<string, object>()
            {
                { "total_interstitialAD_frequency", 1 }
            };
            baseTrace.UserAdd(JsonMapper.ToJson(addProp));

            onSuccess?.Invoke();
        };

        // 广告播放失败
        Action<string> onAdShowFail = maxAdUnitId =>
        {

            Track("iaa_interstitialAD", new Dictionary<string, object>()
        {
            {"iaa_id" ,maxAdUnitId },
            {"iaa_cost" ,0 },
            {"iaa_cost_label" ,string.Empty },
            {"iaa_info", string.Empty },
            {"iaa_success" ,false },
        });


            onFail?.Invoke();
        };
        baseAD.ShowInterstitial(onAdShowSuccess,onAdShowFail);
        //baseAD.ShowInterstitial(
        //    _ => onSuccess?.Invoke(),
        //    _ => onFail?.Invoke());
    }

    public string GetGAID()
    {
        return baseAD.GetGAID();
    }

    public string GetAFID()
    {
        return baseAD.GetAFID();
    }

    public void TryReportAFID()
    {
        baseAD.TryReportAFID();
    }


    #endregion


    #region 支付
    public void Pay(string billNo, string productId, EProductType productType)
    {
        basePurchase.Pay(billNo, productId, productType);
    }

    public void CheckOrders(List<DSDKOrderInfo> orderInfoList)
    {
        basePurchase.CheckOrders(orderInfoList);
    }

    public void QueryProductDetails(List<string> googleProductIdList, EProductType productType)
    {
        basePurchase.QueryProductDetails(googleProductIdList, productType);
    }

    public void UpdateRecentPurchase()
    {
        basePurchase.UpdateRecentPurchase();
    }

    public ERechargeRegion GetRechargeRegion()
    {
        var rechargeRegion = basePurchase.GetRechargeRegion();
        return rechargeRegion;
    }

    public ERechargeRegion GetRechargeRegionByStore()
    {
        var rechargeRegion = basePurchase.GetRechargeRegionByStore();
        return rechargeRegion;
    }

    public void SetRechargeRegion(string countryCode)
    {
        var rechargeRegion = RechargeRegion.GetRechargeRegionByCountryCode(countryCode);
        basePurchase.SetRechargeRegion(rechargeRegion);
        var currentRechargeRegion = basePurchase.GetRechargeRegion();
        // log
        return;
    }

    public void ResetRechargeRegion()
    {
        basePurchase.ResetRechargeRegion();
        var currentRechargeRegion = basePurchase.GetRechargeRegion();
        // log
        return;
    }

    public void SetAllowSDKConfirmOrder(bool allowSDKConfirmOrder)
    {
        basePurchase.SetAllowSDKConfirmOrder(allowSDKConfirmOrder);
    }

    public bool GetAllowSDKConfirmOrder()
    {
        var ret = basePurchase.GetAllowSDKConfirmOrder();
        return ret;
    }
    #endregion


    #region 埋点

    public void TrackFirstEvent(string eventName, Dictionary<string, object> properties = null)
    {
        baseTrace.TrackFirstEvent(eventName, JsonMapper.ToJson(properties ?? new Dictionary<string, object>()));
    }

    public void Track(string eventName, Dictionary<string, object> properties = null)
    {
        baseTrace.Track(eventName, JsonMapper.ToJson(properties ?? new Dictionary<string, object>()));
    }

    public void UserSet(Dictionary<string, object> userProperties)
    {
        baseTrace.UserSet(JsonMapper.ToJson(userProperties ?? new Dictionary<string, object>()));
    }

    public void UserSetOnce(Dictionary<string, object> userProperties)
    {
        baseTrace.UserSetOnce(JsonMapper.ToJson(userProperties ?? new Dictionary<string, object>()));
    }

    public void UserAdd(Dictionary<string, object> userProperties)
    {
        baseTrace.UserAdd(JsonMapper.ToJson(userProperties ?? new Dictionary<string, object>()));
    }

    public void CalibrateTime(long serverTime)
    {
        baseTrace.CalibrateTime(serverTime * 1000);
    }

    private void SetTraceParam(ulong playerId)
    {
        // 这里因为接口原因做特殊处理 
#if UNITY_ANDROID
        if (baseTrace is AndroidTrace androidTrace)
        {
            ISDKDynamicSuperPropertyGetter realPropertyGetter = new ISDKDynamicSuperPropertyGetter();
            realPropertyGetter.OnGetPropertiesJson = OnGetPropertiesJson;

            androidTrace.SetDynamicSuperProperties(realPropertyGetter);
        } 
#endif
        var setOnceProp = new Dictionary<string, object>()
        {
            { "channel", basePlatform.GetChannel() },
            { "account_id", playerId },
            { "device_id", basePlatform.GetDeviceId() },
            { "first_login_time", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") },
            { "country_code", basePlatform.GetUserRegion() }
        };
        baseTrace.UserSetOnce(JsonMapper.ToJson(setOnceProp));

        var commonProp = new Dictionary<string, object>()
        {
            { "last_login_time", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") },
        };
        baseTrace.UserSet(JsonMapper.ToJson(commonProp));
    }

    private string OnGetPropertiesJson()
    {
        return JsonMapper.ToJson(traceEventListener.GetDynamicSuperProperties());
    }

    #endregion

    #region 工具

    public void Vibration()
    {
        baseTools.Vibration();
    }

    //获取运行时内存占用情况（单位：MB）
    public float GetRuntimeMemory()
    {
        return baseTools.GetRuntimeMemory();
    }

    #endregion



    #region iOS

#if UNITY_IOS
    public void OnIOSCallback(string jsonStr)
    {
        var baseMsg = JsonMapper.ToObject<IOSMsgTypeBase>(jsonStr);
        switch (baseMsg.sdk_msg_code)
        {
            case (int)ESDKIOSMessageType.FB_LOGIN_SUCC:
                var facebookMsg = JsonMapper.ToObject<FBLoginSuccMsg>(jsonStr);
                baseAccount.SetPlatformAccount(facebookMsg.facebook_user_id);
                baseAccount.SetToken(facebookMsg.facebook_token);
                baseAccount.LoginSuccess();
                SDKAPIiOS.AFLogin();
                break;
            case (int)ESDKIOSMessageType.FB_LOGIN_FAIL:
                var fbLoginFailMsg = JsonMapper.ToObject<FBLoginFailMsg>(jsonStr);
                baseAccount.LoginFail(fbLoginFailMsg.facebook_login_error);
                break;
            case (int)ESDKIOSMessageType.FB_LOGIN_CANCEL:
                baseAccount.LoginCancel();
                break;
            
            case (int)ESDKIOSMessageType.IOS_LOGIN_SUCC:
                var iOSLoginMsg = JsonMapper.ToObject<IOSLoginSuccMsg>(jsonStr);
                baseAccount.SetPlatformAccount(iOSLoginMsg.iOS_user_id);
                baseAccount.SetToken(iOSLoginMsg.iOS_token);
                var iOS_code = iOSLoginMsg.iOS_code;
                var iOS_refresh_token = iOSLoginMsg.iOS_refresh_token;
                Debug.Log($"OnIOSCallback IOS_LOGIN_SUCC >>> iOS_code={iOS_code}, iOS_refresh_token={iOS_refresh_token}");
                if (string.IsNullOrEmpty(iOS_refresh_token))
                {
                    Debug.Log("SetAuthorizationCode iOS_code");
                    baseAccount.SetAuthorizationCode($"code#{iOS_code}");
                }
                else
                {
                    Debug.Log("SetAuthorizationCode iOS_refresh_token");
                    baseAccount.SetAuthorizationCode(iOSLoginMsg.iOS_refresh_token);
                }
                baseAccount.LoginSuccess();
                SDKAPIiOS.AFLogin();
                break;
            case (int)ESDKIOSMessageType.IOS_LOGIN_FAIL:
                break;
            case (int)ESDKIOSMessageType.IOS_LOGIN_CANCEL:
                break;
            
            case (int)ESDKIOSMessageType.GUIDE_LOGIN_SUCC:
                var guideLoginSuccMsg = JsonMapper.ToObject<GuideLoginSuccMsg>(jsonStr);
                baseAccount.SetPlatformAccount(guideLoginSuccMsg.guide_user_id);
                baseAccount.LoginSuccess();
                SDKAPIiOS.AFLogin();
                break;
            case (int)ESDKIOSMessageType.AD_SUCCESS:
                var adSuccMsg = JsonMapper.ToObject<ADSuccMsg>(jsonStr);
                baseAD.ADSuccess(adSuccMsg.ad_info_json);
                break;
            case (int)ESDKIOSMessageType.AD_FAIL:
                var adFailMsg = JsonMapper.ToObject<ADFailMsg>(jsonStr);
                baseAD.ADFail(adFailMsg.ad_unit_id);
                break;
            case (int)ESDKIOSMessageType.IAP_SERVER_VAILD:
                Debug.Log("kaboom ios iap_server_vaild start");
                var iapServerVaildMsg = JsonMapper.ToObject<IAPServerVaildMsg>(jsonStr);

                List<DSDKOrderInfo> dsdkOrderInfoList = new List<DSDKOrderInfo>();
                DSDKOrderInfo dsdkOrderInfo = new DSDKOrderInfo();
                dsdkOrderInfo.billNo = iapServerVaildMsg.iap_bill_no;
                dsdkOrderInfo.orderId = iapServerVaildMsg.iap_transaction_id;
                dsdkOrderInfo.purchaseToken = iapServerVaildMsg.iap_transaction_id;
                dsdkOrderInfo.productInfo = new DSDKProductInfo();
                dsdkOrderInfo.productInfo.productId = iapServerVaildMsg.iap_product_id;
                dsdkOrderInfo.productInfo.productType = ESDKProductType.INAPPConsumable;
                dsdkOrderInfoList.Add(dsdkOrderInfo);

                purchaseEventListener?.OnConfirmPurchase(dsdkOrderInfoList);
                OnIOSConfirmPurchase?.Invoke(dsdkOrderInfoList);
                Debug.Log("kaboom ios iap_server_vaild end");
                break;
        }
    }
#endif
    #endregion
}