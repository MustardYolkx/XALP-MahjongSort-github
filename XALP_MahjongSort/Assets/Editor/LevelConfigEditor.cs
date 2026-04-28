#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;


    /// <summary>
    /// 关卡配置的自定义编辑器
    /// 提供更友好的配置界面
    /// </summary>
    [CustomEditor(typeof(LevelConfig))]
    public class LevelConfigEditor : Editor
    {

         private SerializedProperty levelIndex;
        private SerializedProperty levelName;
        private SerializedProperty containerCount;
        private SerializedProperty slotsPerContainer;
        private SerializedProperty useRandomPlacement;
        private SerializedProperty randomTileTypes;        // 新增
        private SerializedProperty tilesPerType;
        private SerializedProperty useLegacyMode;          // 新增
        private SerializedProperty randomTileTypeCount;
        private SerializedProperty manualSlotConfigs;
        private SerializedProperty useManualContainerPositions;  // 新增
        private SerializedProperty manualContainerPositions;
    private SerializedProperty containerLockConfigs;         // 容器锁定配置
    private SerializedProperty expansionContainerPosition;   // 扩展容器位置
                                                             // 在 LevelConfigEditor 类开头添加
    private MahjongSpriteConfig spriteConfig;
    private void OnEnable()
        {
            // 检查 target 是否有效
            if (target == null || serializedObject == null)
                return;
        // 可选：尝试自动从资源路径加载（请确保路径正确）
        if (spriteConfig == null)
        {
            spriteConfig = AssetDatabase.LoadAssetAtPath<MahjongSpriteConfig>("Assets/Resources/SO/SpriteConfig/MahjongSpriteConfig.asset");
        }
        // 安全地查找属性
        levelIndex = serializedObject.FindProperty("levelIndex");
        levelName = serializedObject.FindProperty("levelName");
        containerCount = serializedObject.FindProperty("containerCount");
            slotsPerContainer = serializedObject.FindProperty("slotsPerContainer");
            useRandomPlacement = serializedObject.FindProperty("useRandomPlacement");
            randomTileTypes = serializedObject.FindProperty("randomTileTypes");
            tilesPerType = serializedObject.FindProperty("tilesPerType");
            useLegacyMode = serializedObject.FindProperty("useLegacyMode");
            randomTileTypeCount = serializedObject.FindProperty("randomTileTypeCount");
            manualSlotConfigs = serializedObject.FindProperty("manualSlotConfigs");
            useManualContainerPositions = serializedObject.FindProperty("useManualContainerPositions");
            manualContainerPositions = serializedObject.FindProperty("manualContainerPositions");
            containerLockConfigs = serializedObject.FindProperty("containerLockConfigs");
        expansionContainerPosition = serializedObject.FindProperty("expansionContainerPosition");
    }

        public override void OnInspectorGUI()
        {
            // 安全检查
            if (serializedObject == null || target == null)
            {
                EditorGUILayout.HelpBox("LevelConfig 对象无效", MessageType.Error);
                return;
            }

            // 如果属性为空，尝试重新获取
            if (containerCount == null)
            {
                OnEnable();
                if (containerCount == null)
                {
                    EditorGUILayout.HelpBox("无法加载配置属性，请尝试重新选择资源", MessageType.Error);
                    return;
                }
            }

            serializedObject.Update();
        // 添加这一行
        spriteConfig = (MahjongSpriteConfig)EditorGUILayout.ObjectField("麻将贴图配置", spriteConfig, typeof(MahjongSpriteConfig), false);

        EditorGUILayout.Space();
        EditorGUILayout.LabelField("关卡信息配置", EditorStyles.boldLabel);
        EditorGUILayout.PropertyField(levelIndex, new GUIContent("关卡ID"));
        EditorGUILayout.PropertyField(levelName, new GUIContent("关卡名称"));
        // 容器配置
        EditorGUILayout.LabelField("容器配置", EditorStyles.boldLabel);
        
        EditorGUILayout.PropertyField(containerCount, new GUIContent("容器数量"));
            EditorGUILayout.PropertyField(slotsPerContainer, new GUIContent("每个容器槽位数"));

            EditorGUILayout.Space(10);

            // 初始麻将配置模式
            EditorGUILayout.LabelField("初始麻将配置模式", EditorStyles.boldLabel);
            EditorGUILayout.PropertyField(useRandomPlacement, new GUIContent("使用随机生成"));

            EditorGUILayout.Space(10);

            if (useRandomPlacement.boolValue)
            {
                // 随机生成模式
                DrawRandomPlacementGUI();
            }
            else
            {
                // 手动配置模式
                DrawManualConfigGUI();
            }

            serializedObject.ApplyModifiedProperties();
        }

        /// <summary>
        /// 绘制随机生成配置界面
        /// </summary>
        private void DrawRandomPlacementGUI()
        {
            EditorGUILayout.LabelField("随机放置参数", EditorStyles.boldLabel);

            EditorGUILayout.HelpBox(
                "有两种方式配置随机生成：\n" +
                "方式1（推荐）：指定麻将类型列表\n" +
                "方式2（旧版）：使用简化类型 Type1-5",
                MessageType.Info
            );

            EditorGUILayout.Space(5);

            //// 方式选择
            //EditorGUILayout.PropertyField(useLegacyMode, new GUIContent("使用旧版简化模式"));

            EditorGUILayout.Space(5);

            //if (useLegacyMode.boolValue)
            //{
            //    // 旧版模式
            //    DrawLegacyModeGUI();
            //}
            //else
            //{
                // 新版模式
                DrawNewModeGUI();
            //}

            EditorGUILayout.Space(5);

            // 显示总计信息
            DrawTotalTilesInfo();
        }

        /// <summary>
        /// 绘制新版指定类型列表模式
        /// </summary>
        private void DrawNewModeGUI()
        {
            if (randomTileTypes == null)
            {
                EditorGUILayout.HelpBox("无法加载麻将类型列表属性", MessageType.Error);
                return;
            }

            EditorGUILayout.BeginVertical(EditorStyles.helpBox);

            EditorGUILayout.LabelField("方式1: 指定麻将类型列表（推荐）", EditorStyles.boldLabel);

            EditorGUILayout.PropertyField(randomTileTypes, new GUIContent("麻将类型列表"), true);

            if (randomTileTypes.arraySize == 0)
            {
                EditorGUILayout.HelpBox(
                    "麻将类型列表为空！\n" +
                    "点击上方列表，设置 Size 来添加类型。\n" +
                    "如果留空，游戏将使用默认配置（一万、二万、三万）。",
                    MessageType.Warning
                );

                if (GUILayout.Button("快速添加：万1-3"))
                {
                    randomTileTypes.arraySize = 3;
                    // 使用 intValue 直接设置枚举的实际值
                    randomTileTypes.GetArrayElementAtIndex(0).intValue = (int)MahjongType.Wan1;
                    randomTileTypes.GetArrayElementAtIndex(1).intValue = (int)MahjongType.Wan2;
                    randomTileTypes.GetArrayElementAtIndex(2).intValue = (int)MahjongType.Wan3;
                    serializedObject.ApplyModifiedProperties();
                }
            }
            else
            {
                // 显示已选择的类型
                EditorGUILayout.LabelField($"已选择 {randomTileTypes.arraySize} 种麻将类型：");
                EditorGUI.indentLevel++;
                for (int i = 0; i < Mathf.Min(randomTileTypes.arraySize, 5); i++)
                {
                    var element = randomTileTypes.GetArrayElementAtIndex(i);
                    if (element != null)
                    {
                        // 使用 intValue 获取枚举的实际值
                        MahjongType type = (MahjongType)element.intValue;
                        string displayName = MahjongTypeHelper.GetDisplayName(type);
                        EditorGUILayout.LabelField($"? {displayName} ({type})");
                    }
                }
                if (randomTileTypes.arraySize > 5)
                {
                    EditorGUILayout.LabelField($"... 还有 {randomTileTypes.arraySize - 5} 种");
                }
                EditorGUI.indentLevel--;
            }

            if (tilesPerType != null)
            {
                EditorGUILayout.PropertyField(tilesPerType, new GUIContent("每种类型数量"));
            }

            EditorGUILayout.EndVertical();
        }

        /// <summary>
        /// 绘制旧版简化类型模式
        /// </summary>
        private void DrawLegacyModeGUI()
        {
            EditorGUILayout.BeginVertical(EditorStyles.helpBox);

            EditorGUILayout.LabelField("方式2: 旧版简化类型", EditorStyles.boldLabel);

            EditorGUILayout.HelpBox(
                "使用 Type1, Type2, Type3... 等简化类型\n" +
                "适合简单的颜色匹配游戏",
                MessageType.Info
            );

            EditorGUILayout.PropertyField(randomTileTypeCount, new GUIContent("类型数量 (1-5)"));

            if (randomTileTypeCount.intValue > 5)
            {
                EditorGUILayout.HelpBox("简化类型只支持 Type1-5，超过的部分会被忽略！", MessageType.Warning);
            }

            EditorGUILayout.PropertyField(tilesPerType, new GUIContent("每种类型数量"));

            EditorGUILayout.EndVertical();
        }

        /// <summary>
        /// 显示麻将总数信息
        /// </summary>
        private void DrawTotalTilesInfo()
        {
            // 检查必要的属性
            if (tilesPerType == null || containerCount == null || slotsPerContainer == null)
            {
                return;
            }

            int typeCount;
            int tilesPerTypeValue = tilesPerType.intValue;

            if (useLegacyMode != null && useLegacyMode.boolValue)
            {
                typeCount = randomTileTypeCount != null ? Mathf.Min(randomTileTypeCount.intValue, 5) : 3;
            }
            else
            {
                typeCount = (randomTileTypes != null && randomTileTypes.arraySize > 0) ? randomTileTypes.arraySize : 3; // 默认3种
            }

            int totalTiles = typeCount * tilesPerTypeValue;
            int totalSlots = containerCount.intValue * slotsPerContainer.intValue;

            EditorGUILayout.BeginVertical(EditorStyles.helpBox);

            EditorGUILayout.LabelField("生成信息", EditorStyles.boldLabel);
            EditorGUILayout.LabelField($"类型数量: {typeCount}");
            EditorGUILayout.LabelField($"每种数量: {tilesPerTypeValue}");
            EditorGUILayout.LabelField($"麻将总数: {totalTiles}");
            EditorGUILayout.LabelField($"容器总容量: {totalSlots}");

            if (totalTiles > totalSlots)
            {
                EditorGUILayout.HelpBox(
                    $"?? 警告：麻将总数 ({totalTiles}) 超过了容器总容量 ({totalSlots})！\n" +
                    $"多出 {totalTiles - totalSlots} 个麻将无法放置。\n" +
                    $"请增加容器数量或减少麻将数量。",
                    MessageType.Error
                );
            }
            else if (totalTiles == totalSlots)
            {
                EditorGUILayout.HelpBox($"? 麻将数量刚好填满所有容器", MessageType.Info);
            }
            else
            {
                int emptySlots = totalSlots - totalTiles;
                EditorGUILayout.HelpBox(
                    $"? 麻将配置正常，还有 {emptySlots} 个空槽位",
                    MessageType.Info
                );
            }

            EditorGUILayout.EndVertical();
        }

        /// <summary>
        /// 绘制手动配置界面
        /// </summary>
        private void DrawManualConfigGUI()
        {
            EditorGUILayout.LabelField("手动配置", EditorStyles.boldLabel);

            EditorGUILayout.PropertyField(manualSlotConfigs, new GUIContent("麻将配置列表"), true);

            EditorGUILayout.Space();

            EditorGUILayout.BeginHorizontal();

            if (GUILayout.Button("快速添加配置"))
            {
                ShowQuickAddWindow();
            }

            if (GUILayout.Button("可视化编辑器 ?"))
            {
                ShowVisualEditor();
            }

            if (GUILayout.Button("清空所有配置"))
            {
                if (EditorUtility.DisplayDialog("确认清空", "确定要清空所有手动配置吗？", "确定", "取消"))
                {
                    manualSlotConfigs.ClearArray();
                }
            }

            EditorGUILayout.EndHorizontal();

            EditorGUILayout.Space(5);

            if (manualSlotConfigs.arraySize > 0)
            {
                EditorGUILayout.BeginVertical(EditorStyles.helpBox);
                EditorGUILayout.LabelField($"已配置 {manualSlotConfigs.arraySize} 个麻将");
                EditorGUILayout.EndVertical();
            }
            else
            {
                EditorGUILayout.HelpBox(
                    "尚未配置麻将位置。\n" +
                    "使用上方的\"可视化编辑器\"可以更方便地配置！",
                    MessageType.Info
                );
            }

        EditorGUILayout.Space(15);




             // 容器位置配置 ? 新增
            DrawContainerPositionConfig();
        EditorGUILayout.Space(5);
        EditorGUILayout.HelpBox(
                "手动模式：为每个槽位指定麻将类型\n" +
                "容器编号和槽位编号从0开始\n" +
                "槽位0在底部，数字越大越靠上",
                MessageType.Info
            );

            serializedObject.ApplyModifiedProperties();

        }
    /// <summary>
    /// 绘制容器位置配置界面
    /// </summary>
    private void DrawContainerPositionConfig()
    {
        EditorGUILayout.LabelField("容器位置配置 ?", EditorStyles.boldLabel);

        EditorGUILayout.PropertyField(useManualContainerPositions,
            new GUIContent("手动配置容器位置", "启用后可以自定义每个容器的位置"));

        if (useManualContainerPositions.boolValue)
        {
            EditorGUILayout.Space(5);

            EditorGUILayout.HelpBox(
                "手动配置容器位置可以实现自定义布局。\n" +
                "如果不配置某个容器的位置，该容器将使用默认位置。",
                MessageType.Info
            );

            EditorGUILayout.Space(5);

            EditorGUILayout.PropertyField(manualContainerPositions,
                new GUIContent("容器位置列表"), true);

            EditorGUILayout.Space(5);

            EditorGUILayout.BeginHorizontal();

            if (GUILayout.Button("自动生成位置配置"))
            {
                GenerateDefaultContainerPositions();
            }

            if (GUILayout.Button("清空位置配置"))
            {
                if (EditorUtility.DisplayDialog("确认清空", "确定要清空所有容器位置配置吗？", "确定", "取消"))
                {
                    manualContainerPositions.ClearArray();
                }
            }

            EditorGUILayout.EndHorizontal();

            if (manualContainerPositions.arraySize > 0)
            {
                EditorGUILayout.Space(5);
                EditorGUILayout.BeginVertical(EditorStyles.helpBox);
                EditorGUILayout.LabelField($"已配置 {manualContainerPositions.arraySize} 个容器位置");
                EditorGUILayout.EndVertical();
            }

            // 扩展容器位置配置
            EditorGUILayout.Space(10);
            EditorGUILayout.LabelField("扩展容器位置", EditorStyles.boldLabel);

            EditorGUILayout.HelpBox(
                "配置动态添加容器的位置。\n" +
                "如果不配置，扩展容器将自动放置在最下排末尾。",
                MessageType.Info
            );

            EditorGUILayout.Space(5);

            // 显示当前值
            Vector2 currentPos = expansionContainerPosition.vector2Value;
            bool hasValue = currentPos != Vector2.zero;

            EditorGUILayout.BeginVertical(EditorStyles.helpBox);
            EditorGUILayout.LabelField("当前配置:", EditorStyles.miniBoldLabel);

            if (hasValue)
            {
                EditorGUILayout.LabelField($"扩展容器将在 ({currentPos.x}, {currentPos.y}) 位置创建");
            }
            else
            {
                EditorGUILayout.LabelField("未配置（使用自动布局）", EditorStyles.helpBox);
            }

            EditorGUILayout.EndVertical();

            EditorGUILayout.Space(5);

            // 编辑位置
            EditorGUILayout.PropertyField(expansionContainerPosition,
                new GUIContent("扩展容器位置 (X, Y)"));

            EditorGUILayout.Space(5);
        }
    }
    /// <summary>
    /// 生成默认容器位置配置
    /// </summary>
    private void GenerateDefaultContainerPositions()
    {
        if (containerCount == null)
            return;

        int count = containerCount.intValue;

        manualContainerPositions.ClearArray();

        // 生成默认的横向排列位置
        float spacing = 3f; // 默认间距
        float startX = -(count - 1) * spacing / 2f; // 居中排列

        for (int i = 0; i < count; i++)
        {
            manualContainerPositions.InsertArrayElementAtIndex(i);
            SerializedProperty element = manualContainerPositions.GetArrayElementAtIndex(i);

            SerializedProperty containerIndex = element.FindPropertyRelative("containerIndex");
            SerializedProperty position = element.FindPropertyRelative("position");

            containerIndex.intValue = i;
            position.vector2Value = new Vector2(startX + i * spacing, 0);
        }

        serializedObject.ApplyModifiedProperties();

        EditorUtility.DisplayDialog("生成成功",
            $"已生成 {count} 个容器的默认位置配置\n" +
            $"横向间距: {spacing} 单位\n" +
            "你可以在列表中修改位置",
            "确定");
    }


/// <summary>
/// 显示快速添加窗口
/// </summary>
private void ShowQuickAddWindow()
        {
            QuickAddWindow.ShowWindow((LevelConfig)target);
        }

        private void ShowVisualEditor()
        {
            VisualLevelEditor.ShowWindow((LevelConfig)target,spriteConfig);
        }
    }

    /// <summary>
    /// 快速添加配置的窗口
    /// </summary>
    public class QuickAddWindow : EditorWindow
    {
        private static LevelConfig targetConfig;
        private int containerIndex = 0;
        private int slotIndex = 0;
        private MahjongType tileType = MahjongType.Type1;

        public static void ShowWindow(LevelConfig config)
        {
            targetConfig = config;
            QuickAddWindow window = GetWindow<QuickAddWindow>("快速添加麻将配置");
            window.minSize = new Vector2(300, 200);
            window.Show();
        }

        private void OnGUI()
        {
            if (targetConfig == null)
            {
                EditorGUILayout.HelpBox("未选择目标配置", MessageType.Error);
                return;
            }

            EditorGUILayout.LabelField("关卡信息", EditorStyles.boldLabel);
            EditorGUILayout.LabelField($"容器数量: {targetConfig.containerCount}");
            EditorGUILayout.LabelField($"每容器槽位数: {targetConfig.slotsPerContainer}");

            EditorGUILayout.Space();
            EditorGUILayout.LabelField("添加麻将", EditorStyles.boldLabel);

            containerIndex = EditorGUILayout.IntField("容器编号", containerIndex);
            slotIndex = EditorGUILayout.IntField("槽位编号", slotIndex);
            tileType = (MahjongType)EditorGUILayout.EnumPopup("麻将类型", tileType);

            EditorGUILayout.Space();

            if (GUILayout.Button("添加", GUILayout.Height(30)))
            {
                if (containerIndex >= 0 && containerIndex < targetConfig.containerCount &&
                    slotIndex >= 0 && slotIndex < targetConfig.slotsPerContainer)
                {
                    targetConfig.manualSlotConfigs.Add(
                        new SlotConfig(containerIndex, slotIndex, tileType)
                    );
                    EditorUtility.SetDirty(targetConfig);

                    // 自动递增槽位
                    slotIndex++;
                    if (slotIndex >= targetConfig.slotsPerContainer)
                    {
                        slotIndex = 0;
                        containerIndex++;
                    }
                }
                else
                {
                    EditorUtility.DisplayDialog("错误", "容器编号或槽位编号超出范围！", "确定");
                }
            }

            EditorGUILayout.Space();
            EditorGUILayout.HelpBox(
                "提示：添加后会自动递增槽位编号，方便连续添加",
                MessageType.Info
            );
        }
    }

    /// <summary>
    /// 可视化关卡编辑器
    /// 支持按花色+数字选择麻将类型
    /// </summary>
    public class VisualLevelEditor : EditorWindow
    {
        private static LevelConfig targetConfig;
        private Vector2 scrollPos;
        private MahjongType selectedType = MahjongType.Wan1;
    private MahjongSpriteConfig spriteConfig;
    // 选择模式
    private enum SelectionMode
        {
            ByCategory,  // 按分类选择（推荐）
            AllTypes     // 显示所有类型
        }
        private SelectionMode selectionMode = SelectionMode.ByCategory;

        // 当前选择的花色和数字
        private MahjongSuit currentSuit = MahjongSuit.Wan;
        private int currentNumber = 1;

        // 颜色配置
        private static readonly Color[] suitColors = new Color[]
        {
            Color.grey,                          // None
            new Color(1f, 0.5f, 0.5f),          // Wan - 红
            new Color(0.5f, 1f, 0.5f),          // Tong - 绿
            new Color(0.5f, 0.5f, 1f),          // Tiao - 蓝
            new Color(1f, 1f, 0.5f),            // Feng - 黄
            new Color(1f, 0.5f, 1f),            // Jian - 紫
            Color.white, Color.white, Color.white, Color.white,
            new Color(0.8f, 0.8f, 0.8f),        // Simple - 灰
        };

        public static void ShowWindow(LevelConfig config, MahjongSpriteConfig sprites)
        {
            targetConfig = config;
            VisualLevelEditor window = GetWindow<VisualLevelEditor>("麻将关卡编辑器");
        window.spriteConfig = sprites;
        window.minSize = new Vector2(800, 500);
            window.Show();
        }

        private void OnGUI()
        {
            if (targetConfig == null)
            {
                EditorGUILayout.HelpBox("未选择目标配置", MessageType.Error);
                return;
            }

            DrawToolbar();
            EditorGUILayout.Space();

            EditorGUILayout.BeginHorizontal();

            // 左侧：麻将选择面板
            DrawMahjongSelector();

            // 右侧：容器网格
            scrollPos = EditorGUILayout.BeginScrollView(scrollPos);
            DrawGrid();
            EditorGUILayout.EndScrollView();

            EditorGUILayout.EndHorizontal();
        }

        private void DrawToolbar()
        {
            EditorGUILayout.BeginHorizontal(EditorStyles.toolbar);

            EditorGUILayout.LabelField($"关卡: {targetConfig.name}", EditorStyles.boldLabel, GUILayout.Width(150));

            GUILayout.FlexibleSpace();

            selectionMode = (SelectionMode)EditorGUILayout.EnumPopup(selectionMode, EditorStyles.toolbarDropDown, GUILayout.Width(120));
        if (GUILayout.Button("容器锁定", EditorStyles.toolbarButton, GUILayout.Width(80)))
        {
            ContainerLockEditorWindow.ShowWindow(targetConfig);
        }
        if (GUILayout.Button("清空全部", EditorStyles.toolbarButton, GUILayout.Width(80)))
            {
                if (EditorUtility.DisplayDialog("确认", "确定要清空所有配置吗？", "确定", "取消"))
                {
                    targetConfig.manualSlotConfigs.Clear();
                    EditorUtility.SetDirty(targetConfig);
                }
            }

            EditorGUILayout.EndHorizontal();
        }

        private void DrawMahjongSelector()
        {
            EditorGUILayout.BeginVertical(GUI.skin.box, GUILayout.Width(250));

            EditorGUILayout.LabelField("选择麻将类型", EditorStyles.boldLabel);
            EditorGUILayout.Space();

            if (selectionMode == SelectionMode.ByCategory)
            {
                DrawCategorySelector();
            }
            else
            {
                DrawAllTypesSelector();
            }

            EditorGUILayout.Space(10);

            // 显示当前选中的麻将
            DrawCurrentSelection();

            EditorGUILayout.EndVertical();
        }

        private void DrawCategorySelector()
        {
            // 花色选择
            EditorGUILayout.LabelField("花色:", EditorStyles.miniBoldLabel);

            EditorGUILayout.BeginHorizontal();
            if (GUILayout.Toggle(currentSuit == MahjongSuit.Wan, "万", EditorStyles.miniButton))
                currentSuit = MahjongSuit.Wan;
            if (GUILayout.Toggle(currentSuit == MahjongSuit.Tong, "筒", EditorStyles.miniButton))
                currentSuit = MahjongSuit.Tong;
            if (GUILayout.Toggle(currentSuit == MahjongSuit.Tiao, "条", EditorStyles.miniButton))
                currentSuit = MahjongSuit.Tiao;
            EditorGUILayout.EndHorizontal();

            EditorGUILayout.BeginHorizontal();
            if (GUILayout.Toggle(currentSuit == MahjongSuit.Feng, "风", EditorStyles.miniButton))
                currentSuit = MahjongSuit.Feng;
            if (GUILayout.Toggle(currentSuit == MahjongSuit.Jian, "箭", EditorStyles.miniButton))
                currentSuit = MahjongSuit.Jian;
            if (GUILayout.Toggle(currentSuit == MahjongSuit.Simple, "简化", EditorStyles.miniButton))
                currentSuit = MahjongSuit.Simple;
            EditorGUILayout.EndHorizontal();

            EditorGUILayout.Space(5);

            // 根据花色显示数字/类型选择
            if (currentSuit == MahjongSuit.Wan || currentSuit == MahjongSuit.Tong || currentSuit == MahjongSuit.Tiao)
            {
                // 1-9数字
                EditorGUILayout.LabelField("数字:", EditorStyles.miniBoldLabel);

                for (int row = 0; row < 3; row++)
                {
                    EditorGUILayout.BeginHorizontal();
                    for (int col = 1; col <= 3; col++)
                    {
                        int number = row * 3 + col;
                        if (GUILayout.Toggle(currentNumber == number, number.ToString(), EditorStyles.miniButton, GUILayout.Height(30)))
                        {
                            currentNumber = number;
                            selectedType = MahjongTypeHelper.CreateType(currentSuit, currentNumber);
                        }
                    }
                    EditorGUILayout.EndHorizontal();
                }
            }
            else if (currentSuit == MahjongSuit.Feng)
            {
                // 风牌
                EditorGUILayout.LabelField("类型:", EditorStyles.miniBoldLabel);
                if (GUILayout.Button("东风", GUILayout.Height(30))) selectedType = MahjongType.Feng_Dong;
                if (GUILayout.Button("南风", GUILayout.Height(30))) selectedType = MahjongType.Feng_Nan;
                if (GUILayout.Button("西风", GUILayout.Height(30))) selectedType = MahjongType.Feng_Xi;
                if (GUILayout.Button("北风", GUILayout.Height(30))) selectedType = MahjongType.Feng_Bei;
            }
            else if (currentSuit == MahjongSuit.Jian)
            {
                // 箭牌
                EditorGUILayout.LabelField("类型:", EditorStyles.miniBoldLabel);
                if (GUILayout.Button("红中", GUILayout.Height(30))) selectedType = MahjongType.Jian_Zhong;
                if (GUILayout.Button("发财", GUILayout.Height(30))) selectedType = MahjongType.Jian_Fa;
                if (GUILayout.Button("白板", GUILayout.Height(30))) selectedType = MahjongType.Jian_Bai;
            }
            else if (currentSuit == MahjongSuit.Simple)
            {
                // 简化类型
                EditorGUILayout.LabelField("类型:", EditorStyles.miniBoldLabel);
                if (GUILayout.Button("类型1", GUILayout.Height(30))) selectedType = MahjongType.Type1;
                if (GUILayout.Button("类型2", GUILayout.Height(30))) selectedType = MahjongType.Type2;
                if (GUILayout.Button("类型3", GUILayout.Height(30))) selectedType = MahjongType.Type3;
                if (GUILayout.Button("类型4", GUILayout.Height(30))) selectedType = MahjongType.Type4;
                if (GUILayout.Button("类型5", GUILayout.Height(30))) selectedType = MahjongType.Type5;
            }
        }

        private void DrawAllTypesSelector()
        {
            selectedType = (MahjongType)EditorGUILayout.EnumPopup("麻将类型:", selectedType);
        }

        private void DrawCurrentSelection()
        {
            GUI.backgroundColor = suitColors[(int)MahjongTypeHelper.GetSuit(selectedType)];
            EditorGUILayout.BeginVertical(GUI.skin.box);
            GUI.backgroundColor = Color.white;

            EditorGUILayout.LabelField("当前选择:", EditorStyles.boldLabel);
            EditorGUILayout.LabelField(MahjongTypeHelper.GetDisplayName(selectedType), EditorStyles.largeLabel);
            EditorGUILayout.LabelField($"({selectedType})", EditorStyles.miniLabel);

            EditorGUILayout.EndVertical();
        }

        private void DrawGrid()
        {
            EditorGUILayout.BeginHorizontal();

            for (int container = 0; container < targetConfig.containerCount; container++)
            {
                DrawContainer(container);
                GUILayout.Space(10);
            }

            EditorGUILayout.EndHorizontal();
        }

        private void DrawContainer(int containerIndex)
        {
            EditorGUILayout.BeginVertical(GUI.skin.box, GUILayout.Width(100));

            EditorGUILayout.LabelField($"容器 {containerIndex}", EditorStyles.boldLabel, GUILayout.Width(100));

            // 从上到下绘制（槽位编号从大到小）
            for (int slot = targetConfig.slotsPerContainer - 1; slot >= 0; slot--)
            {
                DrawSlot(containerIndex, slot);
            }

            EditorGUILayout.EndVertical();
        }
    #region Draw Mahjong Sprite
    // 别忘了把这个通用的 DrawSprite 辅助方法也拷进 LevelConfigEditor
    private void DrawSprite(Rect rect, Sprite sprite)
    {
        if (sprite == null) return;
        Rect t = sprite.rect;
        float texWidth = sprite.texture.width;
        float texHeight = sprite.texture.height;
        Rect uv = new Rect(t.x / texWidth, t.y / texHeight, t.width / texWidth, t.height / texHeight);
        GUI.DrawTextureWithTexCoords(rect, sprite.texture, uv);
    }
    #endregion
    #region Draw Slot
    //private void DrawSlot(int containerIndex, int slotIndex)
    //{

    //    // 查找该槽位是否有配置
    //    MahjongType currentType = MahjongType.None;
    //    int currentHidden = 0;
    //    int configIndex = -1;

    //    for (int i = 0; i < targetConfig.manualSlotConfigs.Count; i++)
    //    {
    //        var config = targetConfig.manualSlotConfigs[i];
    //        if (config.containerIndex == containerIndex && config.slotIndex == slotIndex)
    //        {
    //            currentType = config.tileType;
    //            currentHidden = config.tileHidden;
    //            configIndex = i;
    //            break;
    //        }
    //    }

    //    EditorGUILayout.BeginVertical();

    //    // 设置按钮颜色
    //    Color btnColor = currentType == MahjongType.None ?
    //        Color.white : suitColors[(int)MahjongTypeHelper.GetSuit(currentType)];

    //    // 如果隐藏，添加暗色覆盖
    //    if (currentHidden == 1)
    //    {
    //        btnColor = Color.Lerp(btnColor, Color.gray, 0.5f);
    //    }

    //    GUI.backgroundColor = btnColor;

    //    string label = currentType == MahjongType.None ? "-" : MahjongTypeHelper.GetDisplayName(currentType);

    //    // 如果隐藏，添加"?"标记
    //    if (currentHidden == 1 && currentType != MahjongType.None)
    //    {
    //        label = "?" + label;
    //    }

    //    if (GUILayout.Button(label, GUILayout.Height(35)))
    //    {
    //        if (currentType == MahjongType.None)
    //        {
    //            // 添加新配置（默认不隐藏）
    //            targetConfig.manualSlotConfigs.Add(new SlotConfig(containerIndex, slotIndex, selectedType, 0));
    //        }
    //        else if (currentType == selectedType)
    //        {
    //            // 移除配置
    //            if (configIndex >= 0)
    //                targetConfig.manualSlotConfigs.RemoveAt(configIndex);
    //        }
    //        else
    //        {
    //            // 修改配置（保留隐藏状态）
    //            if (configIndex >= 0)
    //                targetConfig.manualSlotConfigs[configIndex] = new SlotConfig(containerIndex, slotIndex, selectedType, currentHidden);
    //        }

    //        EditorUtility.SetDirty(targetConfig);
    //    }

    //    // 隐藏状态切换按钮（仅当有麻将时显示）
    //    if (currentType != MahjongType.None)
    //    {
    //        GUI.backgroundColor = currentHidden == 1 ? new Color(0.8f, 0.3f, 0.3f) : new Color(0.3f, 0.8f, 0.3f);
    //        string hiddenLabel = currentHidden == 1 ? "隐藏" : "显示";

    //        if (GUILayout.Button(hiddenLabel, GUILayout.Height(18)))
    //        {
    //            // 切换隐藏状态
    //            int newHidden = currentHidden == 1 ? 0 : 1;
    //            if (configIndex >= 0)
    //            {
    //                targetConfig.manualSlotConfigs[configIndex] = new SlotConfig(containerIndex, slotIndex, currentType, newHidden);
    //                EditorUtility.SetDirty(targetConfig);
    //            }
    //        }
    //    }

    //    GUI.backgroundColor = Color.white;
    //    EditorGUILayout.EndVertical();
    //}
    private void DrawSlot(int containerIndex, int slotIndex)
    {
        int verticalWidth = 120;
        // 1. 查找该槽位是否有配置
        MahjongType currentType = MahjongType.None;
        int currentHidden = 0;
        int configIndex = -1;

        for (int i = 0; i < targetConfig.manualSlotConfigs.Count; i++)
        {
            var config = targetConfig.manualSlotConfigs[i];
            if (config.containerIndex == containerIndex && config.slotIndex == slotIndex)
            {
                currentType = config.tileType;
                currentHidden = config.tileHidden;
                configIndex = i;
                break;
            }
        }

        EditorGUILayout.BeginVertical(GUILayout.Width(verticalWidth));

        // 2. 获取自定义背景颜色
        Color btnColor = GetCustomMahjongColor(currentType);

        // 如果是隐藏状态，把背景颜色调暗
        if (currentHidden == 1)
        {
            btnColor = Color.Lerp(btnColor, Color.gray, 0.5f);
        }

        GUI.backgroundColor = btnColor;

        // 3. 准备显示内容 (图片 + 文字)
        GUIContent buttonContent = new GUIContent();
        string label = currentType == MahjongType.None ? "-" : MahjongTypeHelper.GetDisplayName(currentType);

        if (currentHidden == 1 && currentType != MahjongType.None)
        {
            label = "?" + label;
        }
        buttonContent.text = label;

        // 保存原始 GUI 颜色用于还原
        Color originalGuiColor = GUI.color;

        // 尝试获取贴图
        if (currentType != MahjongType.None && spriteConfig != null)
        {
            Sprite s = spriteConfig.GetSprite(currentType);
            if (s != null)
            {
                buttonContent.image = s.texture;
            }

            // --- 核心逻辑：隐藏时图片透明度变低 ---
            float alpha = (currentHidden == 1) ? 0.4f : 1.0f;
            GUI.color = new Color(1f, 1f, 1f, alpha);
        }

        // 4. 绘制主按钮
        if (GUILayout.Button(buttonContent, GUILayout.Height(35), GUILayout.Width(verticalWidth)))
        {
            if (currentType == MahjongType.None)
            {
                targetConfig.manualSlotConfigs.Add(new SlotConfig(containerIndex, slotIndex, selectedType, 0));
            }
            else if (currentType == selectedType)
            {
                if (configIndex >= 0)
                    targetConfig.manualSlotConfigs.RemoveAt(configIndex);
            }
            else
            {
                if (configIndex >= 0)
                    targetConfig.manualSlotConfigs[configIndex] = new SlotConfig(containerIndex, slotIndex, selectedType, currentHidden);
            }
            EditorUtility.SetDirty(targetConfig);
        }

        // 还原颜色，避免影响后面的 UI
        GUI.color = originalGuiColor;

        // 5. 隐藏状态切换按钮 (仅当有麻将时)
        if (currentType != MahjongType.None)
        {
            GUI.backgroundColor = currentHidden == 1 ? new Color(0.8f, 0.3f, 0.3f) : new Color(0.3f, 0.8f, 0.3f);
            string hiddenLabel = currentHidden == 1 ? "隐藏" : "显示";

            if (GUILayout.Button(hiddenLabel, GUILayout.Height(18), GUILayout.Width(verticalWidth)))
            {
                int newHidden = currentHidden == 1 ? 0 : 1;
                if (configIndex >= 0)
                {
                    targetConfig.manualSlotConfigs[configIndex] = new SlotConfig(containerIndex, slotIndex, currentType, newHidden);
                    EditorUtility.SetDirty(targetConfig);
                }
            }
        }

        GUI.backgroundColor = Color.white;
        EditorGUILayout.EndVertical();
    }

    /// <summary>
    /// 手动配置不同麻将块的背景颜色
    /// </summary>
    private Color GetCustomMahjongColor(MahjongType type)
    {
        if (type == MahjongType.None) return Color.white;

        switch (type)
        {
            // 万 (红色系)
            case MahjongType.Wan1: return new Color(1f, 0.7f, 0.7f);
            case MahjongType.Wan5: return new Color(1f, 0.4f, 0.4f);
            case MahjongType.Wan9: return new Color(0.8f, 0.1f, 0.1f);

            // 条 (绿色系)
            case MahjongType.Tiao1: return new Color(0.7f, 1f, 0.7f);
            case MahjongType.Tiao5: return new Color(0.4f, 1f, 0.4f);
            case MahjongType.Tiao9: return new Color(0.1f, 0.8f, 0.1f);

            // 筒 (蓝色系)
            case MahjongType.Tong1: return new Color(0.7f, 0.7f, 1f);
            case MahjongType.Tong5: return new Color(0.4f, 0.4f, 1f);
            case MahjongType.Tong9: return new Color(0.1f, 0.1f, 0.8f);

            // 风 (黄色系)
            case MahjongType.Feng_Dong: return new Color(1f, 0.9f, 0.2f);
            case MahjongType.Feng_Nan: return new Color(1f, 0.7f, 0.5f);
            case MahjongType.Feng_Xi: return new Color(1f, 0.92f, 0.5f);
            case MahjongType.Feng_Bei: return new Color(1f, 0.8f, 0.4f);

            // 箭 (中发白)
            case MahjongType.Jian_Zhong: return new Color(1f, 0.3f, 0.3f); // 红中
            case MahjongType.Jian_Fa: return new Color(0.3f, 0.8f, 0.3f);   // 发财
            case MahjongType.Jian_Bai: return new Color(0.95f, 0.95f, 0.95f); // 白板

            // 其他类型走默认花色逻辑
            default:
                // 这里的 suitColors 是你原本在 LevelConfigEditor 里定义的那个数组
                int suitIndex = (int)MahjongTypeHelper.GetSuit(type);
                if (suitIndex >= 0 && suitIndex < suitColors.Length)
                    return suitColors[suitIndex];
                return Color.white;
        }
    }
    #endregion
    /// <summary>
    /// 容器锁定配置编辑器窗口
    /// </summary>
    public class ContainerLockEditorWindow : EditorWindow
    {
        private static LevelConfig targetConfig;
        private Vector2 scrollPosition;

        // 颜色配置
        private static readonly Color lockedColor = new Color(0.8f, 0.3f, 0.3f);
        private static readonly Color unlockedColor = new Color(0.3f, 0.8f, 0.3f);

        public static void ShowWindow(LevelConfig config)
        {
            targetConfig = config;
            ContainerLockEditorWindow window = GetWindow<ContainerLockEditorWindow>("容器锁定配置");
            window.minSize = new Vector2(500, 400);
            window.Show();
        }

        private void OnGUI()
        {
            if (targetConfig == null)
            {
                EditorGUILayout.HelpBox("未选择目标配置", MessageType.Error);
                return;
            }

            EditorGUILayout.Space(10);
            EditorGUILayout.LabelField("容器锁定配置", EditorStyles.boldLabel);
            EditorGUILayout.HelpBox(
                "设置哪些容器初始时被锁定，以及解锁所需的麻将类型。\n" +
                "当指定类型的麻将全部被收集到同一容器时，锁定的容器将被解锁。",
                MessageType.Info
            );

            EditorGUILayout.Space(10);

            // 容器列表
            scrollPosition = EditorGUILayout.BeginScrollView(scrollPosition);

            for (int i = 0; i < targetConfig.containerCount; i++)
            {
                DrawContainerLockConfig(i);
                EditorGUILayout.Space(5);
            }

            EditorGUILayout.EndScrollView();

            EditorGUILayout.Space(10);

            // 快捷按钮
            EditorGUILayout.BeginHorizontal();

            if (GUILayout.Button("全部解锁", GUILayout.Height(30)))
            {
                ClearAllLocks();
            }

            if (GUILayout.Button("保存", GUILayout.Height(30)))
            {
                EditorUtility.SetDirty(targetConfig);
                EditorUtility.DisplayDialog("保存", "配置已保存", "确定");
            }

            EditorGUILayout.EndHorizontal();
        }

        private void DrawContainerLockConfig(int containerIndex)
        {
            EditorGUILayout.BeginVertical(GUI.skin.box);

            // 获取或创建锁定配置
            var lockConfig = targetConfig.GetContainerLockConfig(containerIndex);
            bool isLocked = lockConfig != null && lockConfig.isLocked;
            MahjongType unlockType = lockConfig != null ? lockConfig.unlockType : MahjongType.Wan1;
            int unlockCount = lockConfig != null ? lockConfig.unlockCount : 0;

            EditorGUILayout.BeginHorizontal();

            // 容器标题
            EditorGUILayout.LabelField($"容器 {containerIndex}", EditorStyles.boldLabel, GUILayout.Width(80));

            GUILayout.FlexibleSpace();

            // 锁定状态切换
            GUI.backgroundColor = isLocked ? lockedColor : unlockedColor;
            string lockLabel = isLocked ? "?? 已锁定" : "?? 未锁定";

            if (GUILayout.Button(lockLabel, GUILayout.Width(100), GUILayout.Height(25)))
            {
                ToggleLock(containerIndex, !isLocked, unlockType, unlockCount);
            }

            GUI.backgroundColor = Color.white;

            EditorGUILayout.EndHorizontal();

            // 如果锁定，显示解锁配置
            if (isLocked)
            {
                EditorGUILayout.Space(5);

                EditorGUILayout.BeginHorizontal();
                EditorGUILayout.LabelField("解锁麻将类型:", GUILayout.Width(100));

                MahjongType newUnlockType = (MahjongType)EditorGUILayout.EnumPopup(unlockType);

                if (newUnlockType != unlockType)
                {
                    UpdateLockConfig(containerIndex, true, newUnlockType, unlockCount);
                }

                EditorGUILayout.EndHorizontal();

                EditorGUILayout.BeginHorizontal();
                EditorGUILayout.LabelField("所需数量:", GUILayout.Width(100));
                EditorGUILayout.LabelField("(0=全部)", GUILayout.Width(60));

                int newUnlockCount = EditorGUILayout.IntField(unlockCount, GUILayout.Width(60));

                if (newUnlockCount != unlockCount)
                {
                    UpdateLockConfig(containerIndex, true, unlockType, newUnlockCount);
                }

                EditorGUILayout.EndHorizontal();

                EditorGUILayout.Space(5);

                // 显示提示
                string countText = unlockCount > 0 ? $"{unlockCount}个" : "全部";
                EditorGUILayout.HelpBox(
                    $"需要收集{countText} {MahjongTypeHelper.GetDisplayName(unlockType)} 到同一容器",
                    MessageType.None
                );
            }

            EditorGUILayout.EndVertical();
        }

        private void ToggleLock(int containerIndex, bool locked, MahjongType unlockType, int unlockCount)
        {
            UpdateLockConfig(containerIndex, locked, unlockType, unlockCount);
        }

        private void UpdateLockConfig(int containerIndex, bool locked, MahjongType unlockType, int unlockCount)
        {
            // 查找现有配置
            var existing = targetConfig.GetContainerLockConfig(containerIndex);

            if (existing != null)
            {
                // 更新现有配置
                existing.isLocked = locked;
                existing.unlockType = unlockType;
                existing.unlockCount = unlockCount;
            }
            else
            {
                // 创建新配置
                targetConfig.containerLockConfigs.Add(
                    new ContainerLockConfig(containerIndex, locked, unlockType, unlockCount)
                );
            }

            EditorUtility.SetDirty(targetConfig);
        }

        private void ClearAllLocks()
        {
            if (EditorUtility.DisplayDialog("确认", "确定要清除所有容器锁定吗？", "确定", "取消"))
            {
                targetConfig.containerLockConfigs.Clear();
                EditorUtility.SetDirty(targetConfig);
            }
        }
    }

    }

#endif