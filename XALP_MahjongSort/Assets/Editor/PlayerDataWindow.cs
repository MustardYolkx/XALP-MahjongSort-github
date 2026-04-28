using UnityEngine;
using UnityEditor;
using System;
using System.IO;
using System.Text;
using Newtonsoft.Json;
using System.Collections.Generic;
using MahjongSortGame2D;

public class PlayerDataWindow : EditorWindow
{
    // ========== 变量声明区 ==========
    // 用于存储窗口的状态和数据
    private string constantAnimalName = "";
    private string oneTimeAnimalName = "";
    private string password;
    private string textArea;
    private int intValue;
    private float floatValue;
    private bool toggleValue = false;
    private bool foldout;
    private float sliderValue = 0.5f;
    private int intSlider;
    private bool showDebugPanel = true;
    private Rect windowRect = new Rect(20, 20, 300, 400);
    private float minVal;
    private float maxVal;

    private Vector3 pos;
    private Vector2 size;
    private Color color;
    private int selectedIndex;

    private int myMask;
    private int selectedTab;
    private int selectedGrid;

    //↑========Templete============

    // 对应 DataSaveSystem 中的密钥，必须保持一致
    private const string ENCRYPTION_KEY = "MySecretKey_Unity_123456";

    private Vector2 scrollPosition;
    // 资源引用 (新增)
    private LevelList allLevelData_SO;

    // 临时变量
    private int playerLevelNumber = 1; // 用于输入框的临时变量
    // 运行时引用
    private DataManager runtimeDataManager;
    private GameManager runtimeGameManager;

    // 离线模式缓存数据
    private PlayerDefualtData offlineData;
    private bool isOfflineDataLoaded = false;

    [MenuItem("Tools/玩家数据调试面板")]
    public static void ShowWindow()
    {
        PlayerDataWindow window = GetWindow<PlayerDataWindow>("玩家数据管理");
        window.minSize = new Vector2(400, 500);
        window.Show();
    }

    private void OnEnable()
    {
        FindSceneObjects();
        // 2.加载关卡配置 SO(新增)
        if (allLevelData_SO == null)
        {
            allLevelData_SO = Resources.Load<LevelList>("SO/AllLevelsData/AllLevelsIndex");
            if (allLevelData_SO == null)
            {
                Debug.LogWarning("未找到 AllLevelsData_SO，请检查 Resources/SO/AllLevelsData/AllLevelsIndex 路径是否正确");
            }
        }
    }
    private void OnFocus()
    {
        // 当窗口重新获得焦点时刷新引用（防止切换场景后引用丢失）
        FindSceneObjects();
    }

    private void FindSceneObjects()
    {
        runtimeGameManager = FindObjectOfType<GameManager>();
        runtimeDataManager = FindObjectOfType<DataManager>();
    }
    private void OnGUI()
    {
        scrollPosition = EditorGUILayout.BeginScrollView(scrollPosition);

        GUILayout.Label("游戏综合控制面板", EditorStyles.boldLabel);
        EditorGUILayout.Space(5);

        // --- 模块 A: 关卡专属控制 (你要求添加的部分) ---
        DrawSpecialLevelControl();

        GUILayout.Box("", GUILayout.ExpandWidth(true), GUILayout.Height(2)); // 分割线
        // 1. 标题
        GUILayout.Label("游戏综合控制面板", EditorStyles.boldLabel);
        EditorGUILayout.Space(10);

        // 2. GameManager 控制区域 (新增功能)
        DrawGameManagerSettings();

        EditorGUILayout.Space(10);
        GUILayout.Box("", GUILayout.ExpandWidth(true), GUILayout.Height(2)); // 分割线
        EditorGUILayout.Space(10);
        GUILayout.Label("玩家数据控制面板", EditorStyles.boldLabel);
        EditorGUILayout.Space();

        if (Application.isPlaying)
        {
            DrawPlayModeGUI();
        }
        else
        {
            DrawEditModeGUI();
        }

        EditorGUILayout.EndScrollView();
    }

    #region LevelControl
    // ==========================================
    // 新增模块: 关卡专属控制 (整合了你的需求)
    // ==========================================
    private void DrawSpecialLevelControl()
    {
        EditorGUILayout.LabelField("玩家关卡快速设置 (Level Control)", EditorStyles.boldLabel);
        EditorGUILayout.BeginVertical("box");

        //// 1. 显示当前 PlayerPrefs 中的关卡
        //GUILayout.Label($"当前 PlayerPrefs 记录关卡：{PlayerPrefs.GetFloat("PlayerLevel", 1)}");

        // 2. 显示当前 DataManager 中的关卡 (区分运行时和离线)
        int currentDataLevel = 0;
        if (Application.isPlaying && runtimeDataManager != null && runtimeDataManager.PlayerDefualtData != null)
        {
            currentDataLevel = runtimeDataManager.GetPlayerDefualtData(PlayerDefualtDataType.Level);
        }
        else if (!Application.isPlaying && isOfflineDataLoaded && offlineData != null)
        {
            currentDataLevel = offlineData.level; // 离线数据
        }
        GUILayout.Label($"当前存档 (Json) 记录关卡：{currentDataLevel}");

        // 3. 关卡输入框与范围限制逻辑
        playerLevelNumber = EditorGUILayout.IntField("目标设置关卡:", playerLevelNumber);

        // 获取最大关卡数
        int maxLevel = (allLevelData_SO != null) ? allLevelData_SO.levels.Count : 999;

        if (allLevelData_SO != null)
        {
            EditorGUILayout.HelpBox($"当前游戏配置最大关卡数: {maxLevel}", MessageType.Info);
        }
        else
        {
            EditorGUILayout.HelpBox("未加载到 AllLevelsData_SO，无法限制最大关卡。", MessageType.Warning);
        }

        // 限制范围 (Clamping)
        if (playerLevelNumber <= 0) playerLevelNumber = 1;
        if (playerLevelNumber > maxLevel) playerLevelNumber = maxLevel;

        EditorGUILayout.BeginHorizontal();

        // 4. 设置按钮
        if (GUILayout.Button("一键设置关卡 (PlayerPrefs + Data)", GUILayout.Height(30)))
        {
            // A. 设置 PlayerPrefs
            PlayerPrefs.SetFloat("PlayerLevel", playerLevelNumber);
            PlayerPrefs.Save();
            Debug.Log($"PlayerPrefs 关卡已设置为: {playerLevelNumber}");

            // B. 设置 DataManager / OfflineData
            SetLevelData(playerLevelNumber);
        }

        // 5. 重置按钮
        if (GUILayout.Button("重置为第 1 关", GUILayout.Height(30)))
        {
            playerLevelNumber = 1;
            PlayerPrefs.SetFloat("PlayerLevel", 1);
            PlayerPrefs.Save();
            SetLevelData(1);
            Debug.Log("关卡数据已重置为 1");
        }
        //// 5. 重置按钮
        //if (GUILayout.Button("重置关卡数据", GUILayout.Height(30)))
        //{
            
        //    PlayerPrefs.SetFloat("PlayerLevel", 1);
        //    PlayerPrefs.Save();
        //    SetLevelData(1);
        //    Debug.Log("关卡数据已重置为 1");
        //}
        EditorGUILayout.EndHorizontal();
        EditorGUILayout.EndVertical();
    }

    // 辅助：统一处理关卡数据的写入
    private void SetLevelData(int level)
    {
        if (Application.isPlaying)
        {
            // 运行模式：调用 DataManager
            if (runtimeDataManager != null)
            {
                runtimeDataManager.SetPlayerDefualtData(PlayerDefualtDataType.Level, level);
                runtimeDataManager.ResetAllLevelData();
            }
            else
            {
                Debug.LogError("运行时 DataManager 为空，无法设置关卡数据！");
            }
        }
        else
        {
            // 编辑模式：修改离线数据
            if (!isOfflineDataLoaded)
            {
                // 如果还没加载，尝试先加载一次
                LoadOfflineData();
            }

            if (isOfflineDataLoaded && offlineData != null)
            {
                // 手动修改离线数据字段
                offlineData.level = level;
                Debug.Log($"离线数据 Level 已修改为 {level} (请记得点击保存到硬盘)");
            }
            else
            {
                Debug.LogError("请先点击下方'读取本地存档'按钮后再设置关卡！");
            }
        }
    }
    #endregion

    #region GameManger Setting
    // ==========================================
    // 新增：GameManager 设置区域
    // ==========================================
    private void DrawGameManagerSettings()
    {
        EditorGUILayout.LabelField("场景关卡配置 (GameManager)", EditorStyles.boldLabel);

        if (runtimeGameManager == null)
        {
            runtimeGameManager = FindObjectOfType<GameManager>();
            if (runtimeGameManager == null)
            {
                EditorGUILayout.HelpBox("当前场景未找到 GameManager！请确保场景中存在该物体。", MessageType.Error);
                return;
            }
        }

        // 开始检测 GUI 变化，以便在编辑模式下保存修改
        EditorGUI.BeginChangeCheck();

        EditorGUILayout.BeginVertical("box");

        // --- 1. 是否使用玩家数据 ---
        // 假设 GameManager 中的变量名为 usePlayerData (根据你之前提供的 snippet)
        bool useData = EditorGUILayout.Toggle("使用玩家存档 (Use Data)", runtimeGameManager.usePlayerData);

        // --- 2. 关卡索引设置 ---
        // 假设 GameManager 中的变量名为 levelIndex
        int lvlIndex = EditorGUILayout.IntField("目标关卡 (Level Index)", runtimeGameManager.levelIndex);
        int maxLevel = (allLevelData_SO != null) ? allLevelData_SO.levels.Count : 999;
        // 简单的范围限制 (可选)
        if (lvlIndex < 1) lvlIndex = 1;
        
        if (lvlIndex > maxLevel) lvlIndex = maxLevel;
        EditorGUILayout.EndVertical();

        // 如果用户修改了值
        if (EditorGUI.EndChangeCheck())
        {
            // 记录撤销操作 (Ctrl+Z 可撤销)
            Undo.RecordObject(runtimeGameManager, "Change GameManager Settings");
            
            runtimeGameManager.usePlayerData = useData;
            runtimeGameManager.levelIndex = lvlIndex;
            
            // 如果是在编辑模式（非运行），必须标记为“脏”，否则保存场景时不会保存这些值
            if (!Application.isPlaying)
            {
                EditorUtility.SetDirty(runtimeGameManager);
            }
        }

        // 显示当前状态提示
        if (runtimeGameManager.usePlayerData)
        {
            EditorGUILayout.HelpBox($"当前逻辑：游戏启动将读取存档中的关卡进度。", MessageType.Info);
        }
        else
        {
            EditorGUILayout.HelpBox($"当前逻辑：游戏启动将强制加载第 {runtimeGameManager.levelIndex} 关。", MessageType.Warning);
        }
    }
    #endregion

    #region Play Mode
    // ==========================================
    // 1. 运行模式 GUI (Play Mode)
    // ==========================================
    private void DrawPlayModeGUI()
    {
        EditorGUILayout.HelpBox("当前处于运行模式 (Play Mode)。修改将直接影响游戏内存并保存。", MessageType.Info);

        if (runtimeDataManager == null) runtimeDataManager = DataManager.Instance;
        if (runtimeDataManager == null)
        {
            EditorGUILayout.HelpBox("未找到 DataManager 实例，请确保场景已初始化。", MessageType.Warning);
            return;
        }

        // 修复调用：去掉第一个 string 参数
        DrawDataSection(runtimeDataManager.PlayerDefualtData, (type, amount) =>
        {
            runtimeDataManager.SetPlayerDefualtData(type, amount);
        });
        EditorGUILayout.Space();
        if (GUILayout.Button("重置所有数据"))
        {
            runtimeDataManager.ResetAllPlayerDefualtValue();
            Debug.Log("运行时数据已重置");
        }
    }
    #endregion

    #region Edit Mode
    // ==========================================
    // 2. 离线模式 GUI (Edit Mode)
    // ==========================================
    private void DrawEditModeGUI()
    {
        EditorGUILayout.HelpBox("当前处于编辑模式 (Edit Mode)。\n您可以直接修改本地存档文件，无需运行游戏。", MessageType.Warning);

        if (GUILayout.Button("读取本地存档 (PlayerDefualtData.sav)", GUILayout.Height(30)))
        {
            LoadOfflineData();
        }

        if (isOfflineDataLoaded && offlineData != null)
        {
            // 修复调用：去掉第一个 string 参数
            DrawDataSection(offlineData, (type, amount) =>
            {
                UpdateOfflineDataField(type, amount);
            });
            EditorGUILayout.Space();
            GUI.backgroundColor = Color.green;
            if (GUILayout.Button("保存修改到硬盘", GUILayout.Height(40)))
            {
                SaveOfflineData();
            }
            GUI.backgroundColor = Color.white;
        }
    }
    #endregion
    // ==========================================
    // 通用绘制逻辑
    // ==========================================
    private void DrawDataSection(PlayerDefualtData data, Action<PlayerDefualtDataType, int> onValueChanged)
    {
        if (data == null) return;

        EditorGUILayout.BeginVertical("box");
        foreach (PlayerDefualtDataType type in Enum.GetValues(typeof(PlayerDefualtDataType)))
        {
            EditorGUILayout.BeginHorizontal();

            // --- 修复点：安全地获取当前值 ---
            int currentValue = 0;
            try
            {
                // 如果是在离线模式，且字典没初始化好，我们尝试直接读字段
                currentValue = GetValueSafe(data, type);
            }
            catch { /* 忽略错误 */ }

            EditorGUILayout.LabelField(type.ToString(), GUILayout.Width(160));

            int newValue = EditorGUILayout.IntField(currentValue);

            if (GUILayout.Button("-", GUILayout.Width(25))) newValue--;
            if (GUILayout.Button("+", GUILayout.Width(25))) newValue++;

            EditorGUILayout.EndHorizontal();

            if (newValue != currentValue)
            {
                onValueChanged(type, newValue);
            }
        }
        EditorGUILayout.EndVertical();
    }

    // 新增一个辅助方法，确保在编辑器下也能读到值
    private int GetValueSafe(PlayerDefualtData data, PlayerDefualtDataType type)
    {
        // 如果是运行时，正常调用
        if (Application.isPlaying) return data.GetCurrentDefulatDataValue(type, data);

        // 如果是编辑器模式，字典可能失效，直接读取字段
        switch (type)
        {
            case PlayerDefualtDataType.Item_Undo: return data.item_Undo;
            case PlayerDefualtDataType.Item_ExpansionContainer: return data.item_ExpansionContainer;
            case PlayerDefualtDataType.Level: return data.level;
            case PlayerDefualtDataType.LevelConfigPath: return data.levelConfigPath;
            case PlayerDefualtDataType.Money: return data.money;
            case PlayerDefualtDataType.EquipedTileSkin: return data.equipedTileSkinIndex;
            case PlayerDefualtDataType.EquipedWallPaper: return data.equipedWallPapernIndex;
            default: return 0;
        }
    }

    // ==========================================
    // 离线数据处理逻辑 (复制自 DataSaveSystem)
    // ==========================================

    // 辅助：根据 Enum 更新离线对象的具体字段
    private void UpdateOfflineDataField(PlayerDefualtDataType type, int value)
    {
        // 由于 PlayerDefualtData 的 setter 逻辑封装在 Action 中，
        // 在离线模式我们没有初始化那些 Action 字典，所以这里需要手动赋值
        switch (type)
        {
            case PlayerDefualtDataType.Item_Undo: offlineData.item_Undo = value; break;
            case PlayerDefualtDataType.Item_ExpansionContainer: offlineData.item_ExpansionContainer = value; break;
            case PlayerDefualtDataType.Level: offlineData.level = value; break;
            case PlayerDefualtDataType.LevelConfigPath: offlineData.levelConfigPath = value; break;
            case PlayerDefualtDataType.Money: offlineData.money = value; break;
            case PlayerDefualtDataType.EquipedTileSkin: offlineData.equipedTileSkinIndex = value; break;
            case PlayerDefualtDataType.EquipedWallPaper: offlineData.equipedWallPapernIndex = value; break;
        }
    }

    private void LoadOfflineData()
    {
        string fileName = typeof(PlayerDefualtData).Name;
        string path = Path.Combine(Application.persistentDataPath, fileName + ".sav");

        if (!File.Exists(path))
        {
            offlineData = new PlayerDefualtData();
            offlineData.OnInit(); // 必须调用
            isOfflineDataLoaded = true;
            return;
        }

        try
        {
            string fileContent = File.ReadAllText(path);
            string json = EncryptDecrypt(fileContent);

            // 注意：反序列化不会执行构造函数里的初始化
            offlineData = JsonConvert.DeserializeObject<PlayerDefualtData>(json);

            if (offlineData != null)
            {
                // 重新手动触发初始化，确保内部字典被 new 出来
                offlineData.OnInit();
                isOfflineDataLoaded = true;
                Debug.Log($"[成功] 已加载离线数据: {path}");
            }
        }
        catch (Exception e)
        {
            Debug.LogError($"读取失败，可能是加密格式不匹配: {e.Message}");
            // 如果读取失败，至少给一个新对象防止报错
            offlineData = new PlayerDefualtData();
            offlineData.OnInit();
        }
    }

    private void SaveOfflineData()
    {
        if (offlineData == null) return;

        string fileName = typeof(PlayerDefualtData).Name;
        string path = Path.Combine(Application.persistentDataPath, fileName + ".sav");

        try
        {
            string json = JsonConvert.SerializeObject(offlineData);
            string encryptedJson = EncryptDecrypt(json);
            File.WriteAllText(path, encryptedJson);

            AssetDatabase.Refresh(); // 刷新编辑器资源（如果是存放在Assets下）
            Debug.Log($"保存成功: {path}");

            EditorUtility.DisplayDialog("成功", "数据已保存到硬盘！", "确定");
        }
        catch (Exception e)
        {
            Debug.LogError($"保存失败: {e.Message}");
        }
    }

    // 必须与 DataSaveSystem 中的算法完全一致
    private string EncryptDecrypt(string textToProcess)
    {
        StringBuilder input = new StringBuilder(textToProcess);
        StringBuilder output = new StringBuilder(textToProcess.Length);

        for (int i = 0; i < textToProcess.Length; i++)
        {
            char character = input[i];
            char keyChar = ENCRYPTION_KEY[i % ENCRYPTION_KEY.Length];
            character = (char)(character ^ keyChar);
            output.Append(character);
        }

        return output.ToString();
    }



void FunctionTemplete()
    {
        // ========== 标签和文本 ==========

        // 普通标签
        GUILayout.Label("普通文本");

        // 使用编辑器样式的标签
        EditorGUILayout.LabelField("标题", EditorStyles.boldLabel);
        EditorGUILayout.LabelField("小标题", EditorStyles.miniBoldLabel);

        // 带有两列的标签（左右对齐）
        EditorGUILayout.LabelField("左侧文本", "右侧文本");

        // 帮助框（带图标的提示信息）
        EditorGUILayout.HelpBox("这是提示信息", MessageType.Info);
        // MessageType: None, Info, Warning, Error

        // ========== 输入控件 ==========

        // 文本输入框
        constantAnimalName = EditorGUILayout.TextField("文本输入:", constantAnimalName);

        // 密码输入框
        password = EditorGUILayout.PasswordField("密码:", password);

        // 多行文本框
        textArea = EditorGUILayout.TextArea(textArea, GUILayout.Height(60));

        // 整数输入
        intValue = EditorGUILayout.IntField("整数:", intValue);

        // 浮点数输入
        floatValue = EditorGUILayout.FloatField("浮点数:", floatValue);



        // ========== 按钮 ==========

        // 普通按钮
        if (GUILayout.Button("点击我"))
        {
            Debug.Log("按钮被点击");
        }

        // 设置按钮高度
        if (GUILayout.Button("大按钮", GUILayout.Height(40)))
        {
            // 执行操作
        }

        // 带样式的按钮
        if (GUILayout.Button("样式按钮", EditorStyles.miniButton))
        {
            // 执行操作
        }

        // ========== 开关和选择 ==========

        // 复选框/开关
        toggleValue = EditorGUILayout.Toggle("启用选项", toggleValue);

        // 折叠标签（可展开/收起的区域）
        foldout = EditorGUILayout.Foldout(foldout, "可折叠区域");
        if (foldout)
        {
            EditorGUI.indentLevel++;  // 增加缩进
            GUILayout.Label("折叠内容");
            EditorGUI.indentLevel--;  // 恢复缩进
        }

        // ========== 滑动条 ==========

        // 普通滑动条
        sliderValue = EditorGUILayout.Slider("滑动条:", sliderValue, 0f, 1f);

        //// 整数滑动条
        intSlider = EditorGUILayout.IntSlider("整数滑动条:", intSlider, 0, 100);

        // 最小最大滑动条（范围选择）
        EditorGUILayout.MinMaxSlider("范围:", ref minVal, ref maxVal, 0f, 100f);
    }
    void DrawAdvancedControls()
    {
        // ========== 对象选择 ==========

        // 选择场景或项目中的对象
        //levelConfig = EditorGUILayout.ObjectField(
        //    "选择对象",           // 标签
        //    levelConfig,         // 当前值
        //    typeof(GameObject),   // 对象类型
        //    true                  // true=场景对象, false=仅资源
        //) as GameObject;

        // ========== 向量和颜色 ==========

        // Vector3输入
        pos = EditorGUILayout.Vector3Field("位置", pos);

        // Vector2输入
        size = EditorGUILayout.Vector2Field("大小", size);

        // 颜色选择器
        color = EditorGUILayout.ColorField("颜色", color);

        // ========== 下拉菜单 ==========

        // 下拉列表（Popup）
        string[] options = { "选项1", "选项2", "选项3" };
        selectedIndex = EditorGUILayout.Popup("选择:", selectedIndex, options);

        //// 枚举下拉菜单
        //myEnum = (MyEnumType)EditorGUILayout.EnumPopup("枚举:", myEnum);

        // 标签下拉菜单（多选）
        myMask = EditorGUILayout.MaskField("多选:", myMask, options);

        // ========== 工具栏 ==========

        // 标签页式工具栏
        string[] toolbarTabs = { "标签1", "标签2", "标签3" };
        selectedTab = GUILayout.Toolbar(selectedTab, toolbarTabs);

        // 选择网格（类似工具栏但是网格布局）
        selectedGrid = GUILayout.SelectionGrid(selectedGrid, options, 2); // 2列
    }

    void ScrollBar()
    {
        // 开始滚动区域
        scrollPosition = EditorGUILayout.BeginScrollView(scrollPosition);



        // 结束滚动区域
        EditorGUILayout.EndScrollView();
    }
}

