# KaboomSDK 文档与示例

## 简介

KaboomSDK 是一款为海外游戏发行设计的聚合SDK，提供账号、广告、付费、分析等核心功能，帮助开发者快速实现海外游戏发行所需的各项功能。本SDK支持Unity引擎，提供简洁易用的API接口，适配多种海外平台和服务。

## 目录结构

```
KBMSDK/
├── Documentation/              # 文档目录
│   ├── KaboomSDK_Framework_Documentation.md  # SDK框架与类图关系文档
│   └── KaboomSDK_API_Documentation.md        # API接口使用说明文档
├── Examples/                   # 示例代码目录
│   ├── AccountExample/         # 账号模块示例
│   ├── AdExample/              # 广告模块示例
│   ├── AnalyticsExample/       # 分析模块示例
│   ├── BillingExample/         # 付费模块示例
│   ├── BaseExample/            # 基础功能示例（SDK初始化）
│   ├── ToolsExample/           # 工具模块示例
│   └── Common/                 # 通用示例（多模块组合使用）
├── Runtime/                    # SDK运行时代码
└── Plugins/                    # 平台插件
```

## 文档

本SDK提供了以下详细文档，帮助开发者理解和使用SDK功能：

1. **[KaboomSDK框架与类图关系文档](./Documentation/KaboomSDK_Framework_Documentation.md)**
   - 详细介绍SDK的整体架构、目录结构和核心类关系
   - 包含类图关系和交互流程说明
   - 帮助开发者理解SDK的设计理念和工作原理

2. **[KaboomSDK API接口使用说明文档](./Documentation/KaboomSDK_API_Documentation.md)**
   - 详细说明各个模块的API接口使用方法
   - 包含参数说明、返回值解释和使用示例
   - 涵盖账号、广告、付费、分析、工具等所有功能模块

## 示例代码

SDK提供了全面的示例代码，展示各个功能模块的使用方法。开发者可以参考这些示例快速集成SDK功能。

### 基础示例

- **[SDK初始化示例](./Examples/BaseExample/SDKInitExample.cs)**
  - 展示如何正确初始化SDK
  - 演示初始化回调处理和错误重试机制

### 功能模块示例

- **[账号模块示例](./Examples/AccountExample/AccountManagerExample.cs)**
  - 展示不同类型账号的登录流程
  - 演示用户信息管理和登出功能

- **[广告模块示例](./Examples/AdExample/AdManagerExample.cs)**
  - 展示奖励广告和插页广告的显示方法
  - 演示广告回调处理和广告ID获取

- **[付费模块示例](./Examples/BillingExample/BillingManagerExample.cs)**
  - 展示商品信息查询和购买流程
  - 演示恢复购买和订单处理

- **[分析模块示例](./Examples/AnalyticsExample/AnalyticsManagerExample.cs)**
  - 展示事件跟踪和用户属性设置方法
  - 演示常见游戏事件的上报示例

- **[工具模块示例](./Examples/ToolsExample/ToolsManagerExample.cs)**
  - 展示设备信息获取和剪贴板操作
  - 演示URL打开和网络状态检查

### 综合示例

- **[SDK通用示例](./Examples/Common/SDKCommonExample.cs)**
  - 展示如何组合使用SDK的多个功能模块
  - 演示完整的应用初始化、登录和功能使用流程
  - 包含错误处理和事件上报最佳实践

## 快速入门

### 1. 集成SDK

1. 将`KBMSDK`文件夹复制到Unity项目的`Assets`目录下
2. 根据目标平台，确保正确配置相关权限和设置
3. 在Unity编辑器中导入SDK依赖的包（如果需要）

### 2. 初始化SDK

```csharp
// 在游戏启动场景的脚本中初始化SDK
using UnityEngine;
using System.Collections;

public class GameInitializer : MonoBehaviour
{
    void Start()
    {
        // 设置SDK初始化回调
        SDKAPI.SetInitListener((result, message) => {
            if (result == 0)
            {
                Debug.Log("SDK初始化成功");
                // 初始化成功后的操作
                OnSDKInitialized();
            }
            else
            {
                Debug.LogError($"SDK初始化失败: {message}");
                // 处理初始化失败
            }
        });
        
        // 初始化SDK
        SDKAPI.Init();
    }
    
    private void OnSDKInitialized()
    {
        // 开始执行后续操作，如登录、加载游戏数据等
    }
}
```

### 3. 使用账号功能

```csharp
// 创建登录监听器
ISDKLoginListener loginListener = new ISDKLoginListener();

// 设置回调
loginListener.OnSuccess = (userId, token) => {
    Debug.Log($"登录成功: {userId}");
    // 登录成功后的操作
};

loginListener.OnCancel = () => {
    Debug.Log("登录取消");
};

loginListener.OnFail = (error) => {
    Debug.LogError($"登录失败: {error}");
};

// 执行登录（以游客登录为例）
SDKAPI.Account.Login(ESDKAccountType.Guest, loginListener);
```

### 4. 使用广告功能

```csharp
// 创建广告监听器
ISDKAdListener adListener = new ISDKAdListener();

// 设置回调
adListener.OnShowSuccess = (adInfoJson) => {
    Debug.Log("广告展示成功");
    // 处理广告奖励等
};

adListener.OnShowFail = (adUnitId) => {
    Debug.LogError($"广告展示失败: {adUnitId}");
};

// 显示广告
SDKAPI.Ad.ShowAd("your_ad_unit_id", adListener);
```

### 5. 使用分析功能

```csharp
// 跟踪事件
string properties = "{\"level\":1,\"score\":1000}";
SDKAPI.Analytics.Track("level_complete", properties);

// 设置用户属性
Dictionary<string, string> attributes = new Dictionary<string, string>();
attributes["user_level"] = "5";
attributes["total_spend"] = "9.99";
SDKAPI.Analytics.SetUserAttributes(attributes);
```

## 最佳实践

1. **SDK初始化**
   - 在游戏启动时尽早初始化SDK
   - 实现初始化失败的重试机制
   - 只在初始化成功后再使用其他SDK功能

2. **错误处理**
   - 所有SDK调用都应该包含try-catch块
   - 为关键操作实现重试逻辑
   - 记录详细的错误日志以便调试

3. **事件跟踪**
   - 定义清晰的事件命名规范
   - 包含必要的事件属性以便分析
   - 跟踪关键用户行为和业务指标

4. **性能优化**
   - 避免在游戏主循环中频繁调用SDK
   - 批量处理事件上报
   - 合理设置缓存策略

## 常见问题

### SDK初始化失败
- 检查网络连接是否正常
- 确认应用配置是否正确
- 查看错误日志了解具体原因
- 尝试重启应用并重新初始化

### 广告不显示
- 检查广告单元ID是否正确
- 确认设备网络连接状态
- 查看广告平台配置是否完成
- 检查广告监听器是否正确设置

### 登录失败
- 确认第三方平台配置是否正确
- 检查网络连接状态
- 查看具体错误信息
- 考虑提供备用登录方式

### 支付问题
- 确认商品ID配置是否正确
- 检查应用内购买权限设置
- 验证支付回调是否正确实现
- 提供恢复购买功能

## 支持与联系

如有任何问题或需要技术支持，请联系SDK开发团队。

## 版本历史

### 1.0.0
- 初始版本，包含账号、广告、付费、分析等核心功能
- 提供完整的文档和示例代码

## 许可证

[在此添加许可证信息]