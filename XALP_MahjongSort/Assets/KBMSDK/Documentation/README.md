# KBM SDK 使用说明

## 概述

KBM SDK是一个用于Unity与Android原生库通信的工具包，支持双向通信功能。

## 功能特性

- Unity调用Android原生方法
- Android原生代码调用Unity方法
- 支持字符串传递和返回值处理

## 安装方法

1. 从Package Manager导入此package
2. 确保在Android平台设置中正确配置了Player Settings

## 使用示例

### Unity调用Android方法

```csharp
// 初始化SDK管理器
var sdkManager = KBMSDKManager.Instance;

// 调用Android原生方法
string message = "Hello from Unity";
bool result = sdkManager.CallAndroidPrintMethod(message);

// 检查结果
Debug.Log($"调用结果: {(result ? "成功" : "失败")}");
```

### Android调用Unity方法

在Android库中，通过以下方式调用Unity方法：

```java
// 使用UnityPlayer调用Unity方法
UnityPlayer.UnitySendMessage("KBMSDKManager", "UnityPrintMethod", "Hello from Android");
```

## Android库集成

1. 将编译好的kbmsdklib.aar文件放入 `Assets/KBMSDK/Runtime/Plugins/Android` 目录
2. 确保Android库中包含Unity交互的必要类和方法

## 注意事项

- 确保在Android平台下测试，在Editor中会使用模拟实现
- 通信方法需要正确匹配，包括方法名和参数类型
- 错误信息会通过Unity的Console输出

## 故障排除

- 检查Android库是否正确引用了Unity classes.jar
- 确保Unity和Android之间的包名和类名完全匹配
- 查看Logcat和Unity Console获取详细错误信息