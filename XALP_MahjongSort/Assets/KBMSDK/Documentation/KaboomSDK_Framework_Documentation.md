# KaboomSDK 框架和类图关系文档

## 1. SDK 整体架构

KaboomSDK 是一个面向海外发行的Unity聚合SDK，采用分层架构设计，主要包括API接口层、原生交互层和功能模块层。SDK通过Unity的AndroidJavaClass机制与原生Android代码进行通信，实现跨平台功能调用。

```
+----------------------+
|     Unity 应用      |
+----------------------+
           |
+----------------------+
|   API 接口层 (C#)    |
+----------------------+
           |
+----------------------+
| 原生交互层 (Android) |
+----------------------+
           |
+----------------------+
|   功能模块层 (原生)   |
+----------------------+
```

## 2. 目录结构

KaboomSDK 在Unity项目中的主要目录结构如下：

```
KBMSDK/
├── Runtime/
│   └── KaboomSDK/
│       ├── API/
│       │   ├── Data/              # 数据模型
│       │   ├── Enum/              # 枚举类型
│       │   ├── Interface/         # 接口定义
│       │   ├── Message/           # 消息结构
│       │   ├── SDKAPI.cs          # 主API类
│       │   ├── SDKAPI.Account.cs  # 账号相关API
│       │   ├── SDKAPI.Ad.cs       # 广告相关API
│       │   ├── SDKAPI.Billing.cs  # 付费相关API
│       │   ├── SDKAPI.Analytics.cs # 分析相关API
│       │   └── SDKAPI.Tools.cs    # 工具相关API
│       ├── CrashSight/            # 崩溃监控
│       ├── Native/                # 原生交互相关
│       └── Trace/                 # 性能追踪
```

## 3. 核心类及其关系

### 3.1 主要类图

```
SDKAPI (partial) <-- SDKAPI.Base
                <-- SDKAPI.Account
                <-- SDKAPI.Ad
                <-- SDKAPI.Billing
                <-- SDKAPI.Analytics
                <-- SDKAPI.Tools
                
ISDKLoginListener <-- AndroidJavaProxy
ISDKAdListener    <-- AndroidJavaProxy
                
ESDKAccountType (enum)
```

### 3.2 类关系详解

1. **SDKAPI (主API类)**
   - 采用C#的partial类机制，将不同功能模块的API分离到不同文件中
   - 负责初始化与原生Android的通信通道
   - 作为Unity应用与SDK功能模块的统一入口

2. **功能模块API类**
   - SDKAPI.Base：提供初始化、设备信息获取等基础功能
   - SDKAPI.Account：提供账号相关操作，如登录、登出、账号类型获取等
   - SDKAPI.Ad：提供广告展示、ID获取等功能
   - SDKAPI.Billing：提供商品查询、购买、订单检查等付费功能
   - SDKAPI.Analytics：提供用户属性设置、事件追踪等分析功能
   - SDKAPI.Tools：提供振动、内存获取等工具功能

3. **接口类**
   - ISDKLoginListener：登录回调接口，继承自AndroidJavaProxy
   - ISDKAdListener：广告回调接口，继承自AndroidJavaProxy
   - 这些接口用于处理从原生Android层返回到Unity层的异步回调

4. **枚举类**
   - ESDKAccountType：定义SDK支持的账号类型，包括Facebook、Google、Guest和iOS等

## 4. 模块关系

### 4.1 模块依赖关系

```
Unity 应用 ---> SDKAPI ---> 功能模块API (Account/Ad/Billing/Analytics/Tools) ---> 回调接口 (ISDKLoginListener/ISDKAdListener)
                                                                              |
                                                                              v
                                                          Android原生实现 (com.kaboom.casual.api)
```

### 4.2 交互流程

1. **初始化流程**
   - Unity应用调用SDKAPI.Init()初始化SDK
   - SDKAPI创建AndroidJavaClass实例，建立与原生层的通信
   - 原生层完成初始化并返回结果

2. **功能调用流程**
   - Unity应用调用特定功能API（如SDKAPI.Account.Login）
   - 功能API通过AndroidJavaClass调用原生方法
   - 原生层执行相应操作
   - 操作完成后通过回调接口（如ISDKLoginListener）将结果返回给Unity应用

## 5. 技术特点

1. **分层设计**：清晰的分层架构使功能模块解耦，便于维护和扩展
2. **跨平台通信**：利用Unity的AndroidJavaClass机制实现与Android原生代码的通信
3. **异步回调**：采用回调接口处理异步操作结果，避免阻塞主线程
4. **模块化API**：通过partial类将不同功能模块的API分离，提高代码可读性和维护性
5. **聚合功能**：集成了账号、广告、付费、分析等多种功能，为海外发行提供全方位支持

## 6. 扩展性设计

SDK设计考虑了良好的扩展性，主要体现在以下几个方面：

1. **模块化结构**：新功能可以通过添加新的partial类文件轻松集成
2. **统一接口风格**：所有API采用一致的命名和使用方式，降低学习成本
3. **回调接口模式**：标准的回调接口设计使异步功能的扩展变得简单
4. **枚举类型定义**：使用枚举类型定义状态和选项，便于扩展新的类型值

## 7. 核心流程图

### 7.1 SDK初始化流程

```mermaid
sequenceDiagram
    participant Unity as Unity应用
    participant SDK as SDKAPI
    participant Native as Android原生API
    
    Unity->>SDK: 调用SDKAPI.Init()
    SDK->>SDK: 创建AndroidJavaClass实例
    SDK->>Native: 调用原生初始化方法
    Native-->>SDK: 返回初始化结果
    SDK-->>Unity: 返回操作结果
```

### 7.2 登录流程

```mermaid
sequenceDiagram
    participant Unity as Unity应用
    participant SDK as SDKAPI.Account
    participant Listener as ISDKLoginListener
    participant Native as Android原生API
    
    Unity->>Listener: 创建并设置回调
    Unity->>SDK: 调用Login方法
    SDK->>Native: 调用原生登录方法
    Native-->>Listener: 登录成功/失败/取消
    Listener-->>Unity: 通过Action回调通知结果
```

## 8. 类继承关系

```
AndroidJavaProxy (UnityEngine)  
    ^
    |
    +---- ISDKLoginListener
    |
    +---- ISDKAdListener
```

## 9. 总结

KaboomSDK 采用模块化、分层的架构设计，通过Unity与Android原生代码的桥接，实现了账号、广告、付费、分析等多种功能的聚合。SDK的设计注重扩展性和易用性，为Unity游戏的海外发行提供了全方位的支持。