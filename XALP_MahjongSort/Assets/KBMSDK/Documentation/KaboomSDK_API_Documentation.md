# KaboomSDK API 接口使用说明文档

## 1. 概述

本文档详细说明了KaboomSDK提供的各个API接口的使用方法、参数含义、返回值及使用示例。KaboomSDK是一个为海外发行游戏提供的聚合SDK，包含账号、广告、付费、分析等功能模块。

## 2. 基础API (SDKAPI.Base)

### 2.1 初始化 SDK

```csharp
public static bool Init(string appKey);
```

**参数说明：**
- `appKey`: 应用的密钥，用于识别应用身份

**返回值：**
- `bool`: 初始化是否成功

**使用示例：**
```csharp
bool isSuccess = SDKAPI.Init("your_app_key_here");
if (isSuccess) {
    Debug.Log("SDK初始化成功");
} else {
    Debug.Log("SDK初始化失败");
}
```

### 2.2 获取时区

```csharp
public static string GetTimeZone();
```

**返回值：**
- `string`: 当前设备的时区

**使用示例：**
```csharp
string timeZone = SDKAPI.GetTimeZone();
Debug.Log($"当前时区: {timeZone}");
```

### 2.3 获取设备ID

```csharp
public static string GetDeviceId();
```

**返回值：**
- `string`: 设备唯一标识符

**使用示例：**
```csharp
string deviceId = SDKAPI.GetDeviceId();
Debug.Log($"设备ID: {deviceId}");
```

### 2.4 获取本地区域

```csharp
public static string GetLocalRegion();
```

**返回值：**
- `string`: 设备的区域信息

**使用示例：**
```csharp
string region = SDKAPI.GetLocalRegion();
Debug.Log($"设备区域: {region}");
```

### 2.5 获取预设属性值

```csharp
public static string GetPresetPropertyValue(string key);
```

**参数说明：**
- `key`: 属性键名

**返回值：**
- `string`: 属性值

**使用示例：**
```csharp
string value = SDKAPI.GetPresetPropertyValue("app_version");
Debug.Log($"应用版本: {value}");
```

### 2.6 启动评价流程

```csharp
public static void LaunchReviewFlow();
```

**使用示例：**
```csharp
// 在合适的时机调用，例如游戏通关后
SDKAPI.LaunchReviewFlow();
```

### 2.7 发送邮件

```csharp
public static void SendEmail(string emailAddress, string subject, string body);
```

**参数说明：**
- `emailAddress`: 收件人邮箱地址
- `subject`: 邮件主题
- `body`: 邮件内容

**使用示例：**
```csharp
SDKAPI.SendEmail("support@example.com", "游戏问题反馈", "我在游戏中遇到了以下问题...");
```

## 3. 账号API (SDKAPI.Account)

### 3.1 设置游戏玩家ID

```csharp
public static void SetGamePlayerId(string playerId);
```

**参数说明：**
- `playerId`: 游戏内玩家ID

**使用示例：**
```csharp
SDKAPI.Account.SetGamePlayerId("player123456");
```

### 3.2 获取区分ID

```csharp
public static string GetDistinctId();
```

**返回值：**
- `string`: 区分ID，用于唯一标识用户

**使用示例：**
```csharp
string distinctId = SDKAPI.Account.GetDistinctId();
Debug.Log($"区分ID: {distinctId}");
```

### 3.3 获取用户ID

```csharp
public static string GetUserId();
```

**返回值：**
- `string`: 当前登录用户的ID

**使用示例：**
```csharp
string userId = SDKAPI.Account.GetUserId();
Debug.Log($"用户ID: {userId}");
```

### 3.4 获取令牌

```csharp
public static string GetToken();
```

**返回值：**
- `string`: 当前登录会话的令牌

**使用示例：**
```csharp
string token = SDKAPI.Account.GetToken();
Debug.Log($"登录令牌: {token}");
```

### 3.5 获取当前账号类型

```csharp
public static ESDKAccountType GetCurrentAccountType();
```

**返回值：**
- `ESDKAccountType`: 当前登录账号的类型枚举

**使用示例：**
```csharp
ESDKAccountType accountType = SDKAPI.Account.GetCurrentAccountType();
Debug.Log($"账号类型: {accountType}");
```

### 3.6 登出

```csharp
public static void Logout();
```

**使用示例：**
```csharp
SDKAPI.Account.Logout();
```

### 3.7 登录

```csharp
public static void Login(ESDKAccountType accountType, ISDKLoginListener listener);
```

**参数说明：**
- `accountType`: 要登录的账号类型
- `listener`: 登录结果回调监听器

**使用示例：**
```csharp
// 创建登录监听器
ISDKLoginListener loginListener = new ISDKLoginListener();
loginListener.OnSuccess = (userId, token) => {
    Debug.Log($"登录成功: 用户ID={userId}, 令牌={token}");
};
loginListener.OnCancel = () => {
    Debug.Log("用户取消登录");
};
loginListener.OnFail = (reason) => {
    Debug.Log($"登录失败: {reason}");
};

// 执行Facebook登录
SDKAPI.Account.Login(ESDKAccountType.Facebook, loginListener);
```

## 4. 广告API (SDKAPI.Ad)

### 4.1 展示广告

```csharp
public static void ShowAd(string adUnitId, ISDKAdListener listener);
```

**参数说明：**
- `adUnitId`: 广告单元ID
- `listener`: 广告展示回调监听器

**使用示例：**
```csharp
// 创建广告监听器
ISDKAdListener adListener = new ISDKAdListener();
adListener.OnShowSuccess = (adInfoJson) => {
    Debug.Log($"广告展示成功: {adInfoJson}");
};
adListener.OnShowFail = (maxAdUnitId) => {
    Debug.Log($"广告展示失败: {maxAdUnitId}");
};

// 展示广告
SDKAPI.Ad.ShowAd("your_ad_unit_id", adListener);
```

### 4.2 获取Applovin广告ID

```csharp
public static string GetApplovinAdId();
```

**返回值：**
- `string`: Applovin广告ID

**使用示例：**
```csharp
string applovinId = SDKAPI.Ad.GetApplovinAdId();
Debug.Log($"Applovin广告ID: {applovinId}");
```

### 4.3 获取GAID

```csharp
public static string GetGAID();
```

**返回值：**
- `string`: Google广告ID (Google Advertising ID)

**使用示例：**
```csharp
string gaid = SDKAPI.Ad.GetGAID();
Debug.Log($"Google广告ID: {gaid}");
```

### 4.4 获取AFID

```csharp
public static string GetAFID();
```

**返回值：**
- `string`: AppsFlyer ID

**使用示例：**
```csharp
string afid = SDKAPI.Ad.GetAFID();
Debug.Log($"AppsFlyer ID: {afid}");
```

## 5. 付费API (SDKAPI.Billing)

### 5.1 查询商品详情

```csharp
public static string QueryProductDetails(string productIdsJson);
```

**参数说明：**
- `productIdsJson`: 商品ID列表的JSON字符串

**返回值：**
- `string`: 商品详情的JSON字符串

**使用示例：**
```csharp
// 查询多个商品详情
string productIdsJson = "{\"productIds\":[\"product_id_1\",\"product_id_2\"]}";
string productDetails = SDKAPI.Billing.QueryProductDetails(productIdsJson);
Debug.Log($"商品详情: {productDetails}");
```

### 5.2 购买商品

```csharp
public static void Purchase(string productId, string gameOrderId, string payload);
```

**参数说明：**
- `productId`: 商品ID
- `gameOrderId`: 游戏内部订单ID
- `payload`: 附加数据，可用于验证

**使用示例：**
```csharp
// 创建唯一的游戏订单ID
string gameOrderId = "order_" + System.Guid.NewGuid().ToString();
// 购买商品
SDKAPI.Billing.Purchase("premium_coins_1000", gameOrderId, "{\"userId\":\"user123\"}");
```

### 5.3 检查订单

```csharp
public static void CheckOrders();
```

**使用示例：**
```csharp
// 检查未完成的订单
SDKAPI.Billing.CheckOrders();
```

### 5.4 更新最近购买

```csharp
public static void UpdateRecentPurchase(string productId);
```

**参数说明：**
- `productId`: 最近购买的商品ID

**使用示例：**
```csharp
// 更新最近购买的商品
SDKAPI.Billing.UpdateRecentPurchase("premium_coins_1000");
```

### 5.5 获取Google Play国家代码

```csharp
public static string GetGooglePlayCountryCode();
```

**返回值：**
- `string`: Google Play的国家代码

**使用示例：**
```csharp
string countryCode = SDKAPI.Billing.GetGooglePlayCountryCode();
Debug.Log($"Google Play国家代码: {countryCode}");
```

### 5.6 设置是否允许SDK确认订单

```csharp
public static void SetAllowSDKConfirmOrder(bool allow);
```

**参数说明：**
- `allow`: 是否允许SDK自动确认订单

**使用示例：**
```csharp
// 允许SDK自动确认订单
SDKAPI.Billing.SetAllowSDKConfirmOrder(true);
```

### 5.7 获取是否允许SDK确认订单

```csharp
public static bool GetAllowSDKConfirmOrder();
```

**返回值：**
- `bool`: 是否允许SDK自动确认订单

**使用示例：**
```csharp
bool allowConfirm = SDKAPI.Billing.GetAllowSDKConfirmOrder();
Debug.Log($"是否允许SDK确认订单: {allowConfirm}");
```

## 6. 分析API (SDKAPI.Analytics)

### 6.1 设置用户属性（仅一次）

```csharp
public static void UserSetOnce(string propertiesJson);
```

**参数说明：**
- `propertiesJson`: 用户属性的JSON字符串，这些属性只会被设置一次

**使用示例：**
```csharp
// 设置用户首次注册信息（仅设置一次）
string properties = "{\"first_registration_date\":\"2023-06-01\",\"initial_level\":1}";
SDKAPI.Analytics.UserSetOnce(properties);
```

### 6.2 设置用户属性

```csharp
public static void UserSet(string propertiesJson);
```

**参数说明：**
- `propertiesJson`: 用户属性的JSON字符串

**使用示例：**
```csharp
// 更新用户信息
string properties = "{\"level\":10,\"game_coins\":10000,\"vip_level\":3}";
SDKAPI.Analytics.UserSet(properties);
```

### 6.3 用户属性累加

```csharp
public static void UserAdd(string propertiesJson);
```

**参数说明：**
- `propertiesJson`: 要累加的用户属性JSON字符串

**使用示例：**
```csharp
// 增加用户游戏时长（秒）
string properties = "{\"play_time_seconds\":1800}";
SDKAPI.Analytics.UserAdd(properties);
```

### 6.4 设置动态公共事件属性

```csharp
public static void SetDynamicSuperProperties(string propertiesJson);
```

**参数说明：**
- `propertiesJson`: 动态公共事件属性的JSON字符串

**使用示例：**
```csharp
// 设置全局的游戏版本信息
string properties = "{\"game_version\":\"1.0.5\",\"server_id\":\"server_01\"}";
SDKAPI.Analytics.SetDynamicSuperProperties(properties);
```

### 6.5 上报事件

```csharp
public static void Track(string eventName, string propertiesJson = "{}");
```

**参数说明：**
- `eventName`: 事件名称
- `propertiesJson`: 事件属性的JSON字符串（可选）

**使用示例：**
```csharp
// 上报关卡完成事件
string properties = "{\"level_id\":\"level_10\",\"completion_time_seconds\":120,\"stars_earned\":3}";
SDKAPI.Analytics.Track("level_complete", properties);

// 上报简单事件，不带属性
SDKAPI.Analytics.Track("game_start");
```

### 6.6 上报首次事件

```csharp
public static void TrackFirstEvent(string eventName, string propertiesJson = "{}");
```

**参数说明：**
- `eventName`: 事件名称
- `propertiesJson`: 事件属性的JSON字符串（可选）

**使用示例：**
```csharp
// 上报首次购买事件
string properties = "{\"product_id\":\"premium_coins_1000\",\"price\":0.99}";
SDKAPI.Analytics.TrackFirstEvent("first_purchase", properties);
```

### 6.7 上报异常

```csharp
public static void TrackException(string exceptionInfo);
```

**参数说明：**
- `exceptionInfo`: 异常信息

**使用示例：**
```csharp
try {
    // 可能引发异常的代码
} catch (Exception e) {
    SDKAPI.Analytics.TrackException($"Exception: {e.Message}\nStack Trace: {e.StackTrace}");
}
```

### 6.8 设置事件计时

```csharp
public static void TimeEvent(string eventName);
```

**参数说明：**
- `eventName`: 要计时的事件名称

**使用示例：**
```csharp
// 开始计时关卡时间
SDKAPI.Analytics.TimeEvent("level_complete");

// 玩家开始挑战关卡...

// 关卡完成时上报事件，SDK会自动添加持续时间属性
SDKAPI.Analytics.Track("level_complete", "{\"level_id\":\"level_10\"}");
```

### 6.9 校准时间

```csharp
public static void CalibrateTime(long serverTimestamp);
```

**参数说明：**
- `serverTimestamp`: 服务器时间戳（毫秒）

**使用示例：**
```csharp
// 校准SDK时间与服务器时间一致
SDKAPI.Analytics.CalibrateTime(1622544000000); // 2021-06-01 00:00:00
```

### 6.10 启用自动追踪

```csharp
public static void EnableAutoTrack(bool enable);
```

**参数说明：**
- `enable`: 是否启用自动追踪

**使用示例：**
```csharp
// 启用自动事件追踪
SDKAPI.Analytics.EnableAutoTrack(true);
```

## 7. 工具API (SDKAPI.Tools)

### 7.1 振动

```csharp
public static void Vibration();
```

**使用示例：**
```csharp
// 触发振动反馈（200毫秒）
SDKAPI.Tools.Vibration();
```

### 7.2 获取运行时内存

```csharp
public static long GetRuntimeMemory();
```

**返回值：**
- `long`: 运行时内存占用（MB）

**使用示例：**
```csharp
long memoryMB = SDKAPI.Tools.GetRuntimeMemory();
Debug.Log($"当前内存占用: {memoryMB} MB");
```

## 8. 回调接口使用指南

### 8.1 ISDKLoginListener（登录回调）

**主要成员：**
- `OnSuccess`: 登录成功回调 (userId, token)
- `OnCancel`: 用户取消登录回调 ()
- `OnFail`: 登录失败回调 (reason)

**使用示例：**
```csharp
ISDKLoginListener loginListener = new ISDKLoginListener();
loginListener.OnSuccess = (userId, token) => {
    // 处理登录成功
    PlayerPrefs.SetString("userId", userId);
    PlayerPrefs.SetString("token", token);
    PlayerPrefs.Save();
    
    // 更新UI显示登录状态
    UpdateLoginUI(true, userId);
};
loginListener.OnCancel = () => {
    // 处理用户取消登录
    Debug.Log("登录已取消");
};
loginListener.OnFail = (reason) => {
    // 处理登录失败
    Debug.LogError($"登录失败: {reason}");
    ShowErrorMessage("登录失败，请重试");
};

// 传递给登录方法
SDKAPI.Account.Login(ESDKAccountType.Google, loginListener);
```

### 8.2 ISDKAdListener（广告回调）

**主要成员：**
- `OnShowSuccess`: 广告展示成功回调 (adInfoJson)
- `OnShowFail`: 广告展示失败回调 (maxAdUnitId)

**使用示例：**
```csharp
ISDKAdListener adListener = new ISDKAdListener();
adListener.OnShowSuccess = (adInfoJson) => {
    // 处理广告展示成功
    Debug.Log($"广告展示成功，信息: {adInfoJson}");
    
    // 可能的后续操作，如发放奖励
    GrantRewardToUser();
};
adListener.OnShowFail = (maxAdUnitId) => {
    // 处理广告展示失败
    Debug.LogError($"广告展示失败，广告单元: {maxAdUnitId}");
    
    // 可能的后续操作，如显示错误提示或尝试其他广告单元
    TryAlternativeAdUnit();
};

// 传递给显示广告方法
SDKAPI.Ad.ShowAd("rewarded_video_ad_unit", adListener);
```

## 9. 枚举类型说明

### 9.1 ESDKAccountType（账号类型）

**枚举值：**
- `Default`: 默认值，无意义
- `Facebook`: Facebook账号
- `Google`: Google账号
- `Guest`: 游客账号
- `iOS`: iOS账号

**使用示例：**
```csharp
// 检查当前账号类型
ESDKAccountType currentType = SDKAPI.Account.GetCurrentAccountType();
switch (currentType) {
    case ESDKAccountType.Facebook:
        Debug.Log("用户使用Facebook账号登录");
        break;
    case ESDKAccountType.Google:
        Debug.Log("用户使用Google账号登录");
        break;
    case ESDKAccountType.Guest:
        Debug.Log("用户使用游客账号登录");
        break;
    case ESDKAccountType.iOS:
        Debug.Log("用户使用iOS账号登录");
        break;
    default:
        Debug.Log("未登录或未知账号类型");
        break;
}
```

## 10. 最佳实践

### 10.1 SDK初始化

1. 在游戏启动时尽早初始化SDK
2. 检查初始化结果，失败时采取适当措施
3. 存储初始化状态，避免重复初始化

### 10.2 登录管理

1. 实现自动登录逻辑，提升用户体验
2. 妥善处理登录回调，特别是失败情况
3. 保存用户凭证，方便后续使用

### 10.3 广告管理

1. 在展示广告前检查网络状态
2. 实现广告加载和展示的状态管理
3. 处理各种广告回调情况，提供良好的用户反馈

### 10.4 付费处理

1. 生成唯一的订单ID，避免重复处理
2. 实现订单状态追踪和恢复机制
3. 处理付费回调，确保商品正确发放

### 10.5 数据分析

1. 设计清晰的事件和属性体系
2. 合理使用首次事件和累加属性
3. 定期校准时间，确保数据准确性

## 11. 注意事项

1. 所有API调用都应在主线程中执行
2. 对于异步操作，务必设置适当的回调监听器
3. 处理可能的网络异常和回调失败情况
4. 遵循相关平台的政策要求，特别是在广告和付费方面
5. 定期检查SDK版本，及时更新以获取新功能和修复

## 12. 常见问题排查

1. **初始化失败**：检查appKey是否正确，网络是否可用
2. **登录失败**：检查账号类型是否支持，相关SDK是否正确集成
3. **广告不显示**：检查广告单元ID是否正确，广告资源是否可用
4. **付费流程问题**：确认商品ID有效，订单ID唯一，验证支付回调