# KBM SDK 集成与测试指南

## 1. Android库打包流程

### 在Android Studio中打包kbmsdklib库

1. 打开Android工程
2. 确保`kbmsdklib`模块已正确配置
3. 添加Unity交互所需的依赖：
   - 在模块的`build.gradle`文件中添加：
   ```gradle
   dependencies {
       // Unity 2020及以上版本使用
       implementation files('libs/unity-classes.jar')
   }
   ```
4. 将Unity的classes.jar复制到模块的libs目录
   - 通常位于：`Unity安装目录/Editor/Data/PlaybackEngines/AndroidPlayer/Variations/mono/Release/Classes/classes.jar`
5. 实现`com.kbm.sdk.KBMSDKLib`类，包含`printMessage`静态方法
6. 执行Gradle构建：
   ```bash
   ./gradlew :kbmsdklib:assembleRelease
   ```
7. 打包完成后，在`kbmsdklib/build/outputs/aar/`目录下找到`kbmsdklib-release.aar`文件

## 2. 将Android库导入Unity工程

1. 将生成的`kbmsdklib-release.aar`文件重命名为`kbmsdklib.aar`
2. 复制到Unity工程的以下目录：
   ```
   Assets/KBMSDK/Runtime/Plugins/Android/
   ```
3. 选择导入的aar文件，在Inspector面板中：
   - 确保勾选了"Android"平台
   - 设置"Any Platform"或仅选择"Android"
   - 验证"Plugin"设置正确

## 3. Unity工程配置

1. 打开Unity编辑器，转到"Edit > Project Settings > Player"
2. 在"Player Settings"中：
   - 设置"Company Name"和"Product Name"
   - 在"Other Settings"中：
     - 确保"Scripting Backend"设置为"Mono"或"IL2CPP"
     - "Api Compatibility Level"设置为".NET Standard 2.0"
   - 在"Publishing Settings"中：
     - 勾选"Custom Main Gradle Template"
     - 勾选"Custom Gradle Properties Template"

## 4. 发布Unity Package

1. 在Unity编辑器中，打开"Window > Package Manager"
2. 点击左上角的"+"按钮，选择"Export Package..."
3. 选择以下目录进行导出：
   ```
   Assets/KBMSDK/
   ```
4. 确保勾选了"Include dependencies"和"Include metafiles"
5. 点击"Export..."，选择保存位置，命名为"KBMSDK.unitypackage"
6. 点击"Save"完成Package导出

## 5. 在新Unity项目中导入Package

1. 创建或打开新的Unity项目
2. 转到"Assets > Import Package > Custom Package..."
3. 选择之前导出的"KBMSDK.unitypackage"
4. 在导入对话框中，确保所有文件都被选中
5. 点击"Import"完成导入

### 5.1 研发侧已有自定义 Android 配置时（Gradle / ProGuard / Manifest）

若主工程已启用自定义 **mainTemplate.gradle / baseProjectTemplate.gradle / gradleTemplate.properties / proguard-user.txt** 等，与 SDK 包内同名配置会**冲突**（通常只生效一份，不会自动合并）。请参阅文档 **《SDK作为Package接入-Android配置合并说明》**（位于 `docs/`），按说明将 SDK 的依赖与 ProGuard 规则合并到研发侧已有配置中，避免登录/支付等因配置未生效而报错。

## 6. 创建测试场景

1. 在新的Unity项目中，创建一个新的场景
2. 添加UI元素：
   - Canvas
   - InputField (用于输入测试消息)
   - Button (用于触发通信)
   - Text (用于显示结果)
3. 创建一个空GameObject，添加`KBMSampleManager`组件
4. 在Inspector中将UI元素拖拽到组件的对应字段
5. 保存场景

## 7. 构建并测试APK

1. 在Unity中，转到"File > Build Settings"
2. 选择"Android"平台，点击"Switch Platform"
3. 将测试场景添加到"Scenes In Build"列表
4. 点击"Player Settings"，确认Android设置正确
5. 点击"Build And Run"，连接Android设备进行测试
6. 在设备上打开应用，在输入框中输入测试消息
7. 点击按钮，检查Unity和Android之间的通信是否成功
8. 查看Logcat日志，确认消息传递和处理正常

## 8. 验证通信

### Unity调用Android成功的标志：
- Logcat中显示：`D/KBMSDK: 收到来自Unity的消息: [输入内容]android`

### Android调用Unity成功的标志：
- Unity日志中显示：`[KBMSDK] 来自Android的调用: [输入内容] + unity`

## 9. 常见问题排查

1. **找不到Android类**
   - 检查aar文件是否正确放置在Plugins/Android目录
   - 验证Java类包名和类名是否与C#代码中的定义一致

2. **UnityPlayer类找不到**
   - 确保正确导入了Unity的classes.jar到Android库中
   - 检查Gradle依赖配置

3. **通信失败**
   - 确认Android设备已正确连接并启用USB调试
   - 使用Logcat和Unity Console查看详细错误信息
   - 检查方法名和参数类型是否匹配

4. **打包错误**
   - 更新Android SDK和Gradle版本
   - 检查Unity和Android SDK的兼容性
   - 清理项目并重新构建