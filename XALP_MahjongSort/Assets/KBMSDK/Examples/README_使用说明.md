# KBMSDK 使用示例（去耦合）

本示例展示如何在不依赖项目私有框架（如自定义 Event、Log 系统等）的前提下，直接调用 KBMSDK 的公开 API 完成常见功能：登录、内购、广告、埋点。

## 快速开始

1. 打开 Unity 菜单 `KBMSDK → Channel Config` 配置渠道参数（Facebook、Google、AppsFlyer、AppLovin、ThinkData、Firebase 等），点击 `Apply to Android`。
2. 打开菜单 `KBMSDK → Examples → Create UGUI Demo`，在场景中生成带 Tab（账号/付费/广告/埋点）的示例界面，运行场景即可通过按钮验证各模块。

> Android 构建：示例工具会在 `Assets/Plugins/Android/res/values/strings.xml` 和 `Assets/Plugins/Android/AndroidManifest.xml` 中写入必要字段。
> iOS 构建：导出 Xcode 工程后，`Info.plist` 会写入 `FacebookAppID/FacebookClientToken` 以及 `fb<id>` URL Scheme（如已启用）。

## 示例功能

- 账号
  - 设置游戏内玩家 ID（`SDKAPI.SetGamePlayerId`）
  - 游客/Google/Facebook 登录（`SDKAPI.Login` + `ISDKLoginListener`）
  - 获取访客 ID、用户 ID、Token（`SDKAPI.GetDistinctId/GetUserId/GetToken`）
  - 登出（`SDKAPI.Logout`）

- 内购（Google Play）
  - 查询商品（`SDKAPI.QueryProductDetails`，传入 `DSDKProductInfo` 列表 JSON）
  - 购买（`SDKAPI.Purchase`，传入 `DSDKOrderInfo` JSON）
  - 检查订单、更新最近订单（`SDKAPI.CheckOrders/UpdateRecentPurchase`）

- 广告（AppLovin）
  - 播放广告（`SDKAPI.ShowAd` + `ISDKAdListener`）
  - 查询 GAID / AFID / Applovin AdId（`SDKAPI.GetGAID/GetAFID/GetApplovinAdId`）

- 埋点（数数 / Firebase）
  - 普通事件（`SDKAPI.Track`）
  - 启用自动采集（`SDKAPI.EnableAutoTrack`）

## 拆分的最小脚本（可单独挂载使用）

- `Examples/Scripts/LoginExample.cs`
- `Examples/Scripts/BillingExample.cs`
- `Examples/Scripts/AdsExample.cs`
- `Examples/Scripts/AnalyticsExample.cs`

## 一键创建 UGUI 示例

- 菜单：`KBMSDK → Examples → Create UGUI Demo`
- 会在场景中生成 `Canvas` 和带 Tab（账号/付费/广告/埋点）的示例界面，按钮已绑定到上述示例脚本的方法。
- **自动初始化**：运行场景时，`KBMSDKExampleInit` 会在 Awake 中自动调用 `SDKAPI.Init`，配置来自 `Resources/KBMChannelConfigRuntime.json`（或 Channel Config 导出的配置）。同时会创建名为 `Init` 的 GameObject 并挂载 `AndroidCallbackMessage`，用于接收原生回调。
- 直接运行场景即可验证各模块，无需在工程里额外写初始化代码。

## 关键 API 位置

- 账号相关：`Assets/KBMSDK/Runtime/KaboomSDK/API/SDKAPI.Account.cs`
- 付费相关：`Assets/KBMSDK/Runtime/KaboomSDK/API/SDKAPI.Billing.cs`
- 广告相关：`Assets/KBMSDK/Runtime/KaboomSDK/API/SDKAPI.Ad.cs`
- 统计相关：`Assets/KBMSDK/Runtime/KaboomSDK/API/SDKAPI.Analytics.cs`
- 数据结构：`Assets/KBMSDK/Runtime/KaboomSDK/API/Data`（如 `DSDKProductInfo`、`DSDKOrderInfo`）
- 登录/广告回调接口：`Assets/KBMSDK/Runtime/KaboomSDK/API/Interface`（`ISDKLoginListener`、`ISDKAdListener`）

## 注意事项

- 示例中 JSON 序列化使用 Unity 自带的 `JsonUtility`（无需引入第三方库）。
  - `JsonUtility` 不直接支持 `List<T>` 顶层序列化，示例通过简单的 Wrapper 类解决。
- Android 侧需要根据渠道在 `Channel Config` 中正确填写参数，并执行 `Apply to Android`。
- iOS 侧若启用 Firebase，需要在 Xcode 工程中放置 `GoogleService-Info.plist`。
- 若你们项目想开启“开发模式”（不引入任何 SDK 的情况下运行），可在配置窗口勾选 Development Mode；运行时代码可通过宏 `KBM_DEV_MODE` 做条件编译。

## 常见扩展

- 将示例按钮改造成你们项目的 UI 交互层，保持调用 SDKAPI 即可，无需依赖项目私有事件系统。
- 若需要在运行时读取渠道配置，可通过你们现有的 `Resources/SDKConfig.asset` 或自建配置驱动（本示例不强制）。


