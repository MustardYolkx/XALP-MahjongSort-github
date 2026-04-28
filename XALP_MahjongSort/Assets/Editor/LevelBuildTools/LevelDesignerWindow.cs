#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using Unity.VisualScripting.FullSerializer;
using UnityEditor;
using UnityEngine;

namespace MahjongSortGame2D
{
    /// <summary>
    /// 关卡设计器编辑器窗口
    /// 可视化打乱和编辑关卡
    /// </summary>
    public class LevelDesignerWindow : EditorWindow
    {
        [MenuItem("麻将分类/关卡设计器")]
        public static void ShowWindow()
        {
            var window = GetWindow<LevelDesignerWindow>("关卡设计器");
            window.minSize = new Vector2(800, 600);
        }

        // 配置
        private int containerCount = 5;
        private int containerCapacity = 4;
        private int tileTypeCount = 3;
        private int shuffleSteps = 20;

        // 麻将类型选择
        private List<MahjongType> selectedTypes = new List<MahjongType>
        {
            MahjongType.Wan1,
            MahjongType.Wan9,
            MahjongType.Tong1
        };

        // 设计器实例
        private LevelDesignerCore designer;

        // UI状态
        private Vector2 scrollPosition;
        private Vector2 historyScrollPosition;
        private Vector2 controlPanelScrollPosition;
        private int selectedSourceContainer = -1;
        private int selectedMoveCount = 1;
        private bool showMoveHistory = true;

        // 颜色配置
        private Dictionary<MahjongType, Color> typeColors = new Dictionary<MahjongType, Color>
        {
            { MahjongType.Wan1, new Color(1f, 0f, 0f) },      // 红
            { MahjongType.Wan5, new Color(0.3f, 0.8f, 0.3f) },    // 绿
            { MahjongType.Wan9, new Color(0.4f, 0.6f, 0.9f) },      // 蓝
            { MahjongType.Tong1, new Color(1f, 0.8f, 0.2f) },      // 黄
            { MahjongType.Tong5, new Color(0.8f, 0.3f, 1f) },      // 紫
            { MahjongType.Tong9, new Color(0.6f, 0.5f, 0.2f) },     // 橙
            { MahjongType.Tiao1, new Color(1f, 0.5f, 0.5f) },
            { MahjongType.Tiao5, new Color(1f, 0.5f, 0.8f) },
            { MahjongType.Tiao9, new Color(0.3f, 0.5f, 1f) },
            { MahjongType.Jian_Bai, new Color(1f, 1f, 0.2f) },
            { MahjongType.Jian_Fa, new Color(0.5f, 1f, 0.2f) },
            { MahjongType.Jian_Zhong, new Color(0.3f, 0.7f, 0.5f) },
            { MahjongType.Feng_Dong, new Color(0.5f, 1f, 0.7f) },
            { MahjongType.Feng_Bei, new Color(1f, 0.5f, 0.2f) },
            { MahjongType.Feng_Nan, new Color(0.8f, 0.3f, 0.2f) },
            { MahjongType.Feng_Xi, new Color(1f, 0.3f, 0.8f) },
            { MahjongType.Wan2, new Color(0.5f, 0.3f, 0.2f) },
            { MahjongType.Wan3, new Color(0.8f, 0.3f, 0.2f) },
            { MahjongType.Wan4, new Color(0.8f, 0.6f, 0.2f) },
        };

        // 在其他配置变量附近添加
        private MahjongSpriteConfig spriteConfig;

        // --- 新增配置变量 ---
        private int initialFullCount = 3; // 对应规则中的 k
        private int entropyValue = 50;    // 对应规则中的 w
                                          // 1. 添加一个对应的 UI 状态变量
        private int entropyWindowT = 5;

        private string saveFileName = "Level_1"; // 默认文件名
        private void OnEnable()
        {
            designer = new LevelDesignerCore();
            InitializeDesigner();
        }

        private void OnGUI()
        {
            DrawHeader();
            EditorGUILayout.Space(10);

            EditorGUILayout.BeginHorizontal();

            // 左侧：配置和操作
            EditorGUILayout.BeginVertical(GUILayout.Width(300));
            controlPanelScrollPosition = EditorGUILayout.BeginScrollView(controlPanelScrollPosition);
            DrawConfigPanel();
            EditorGUILayout.Space(10);
            DrawOperationPanel();
            EditorGUILayout.Space(10);
            DrawManualMovePanel();
            EditorGUILayout.EndScrollView();
            EditorGUILayout.EndVertical();

            EditorGUILayout.Space(10);

            // 右侧：容器显示和历史
            EditorGUILayout.BeginVertical();
            DrawContainerDisplay();
            if (showMoveHistory)
            {
                EditorGUILayout.Space(10);
                DrawMoveHistory();
            }
            EditorGUILayout.EndVertical();

            EditorGUILayout.EndHorizontal();
        }

        private void DrawHeader()
        {
            EditorGUILayout.LabelField("关卡设计器 - 倒水游戏逆向打乱", EditorStyles.boldLabel);
            EditorGUILayout.HelpBox(
                "从整齐排列的初始状态，通过逆向移动打乱成可玩关卡。\n" +
                "规则：只能移动顶部连续同类麻将，移动后源容器顶部必须仍是同类或变空。",
                MessageType.Info
            );
        }

        private void DrawConfigPanel()
        {
            EditorGUILayout.LabelField("基础配置", EditorStyles.boldLabel);
            // 在 DrawConfigPanel 内部开头添加
            spriteConfig = (MahjongSpriteConfig)EditorGUILayout.ObjectField("麻将贴图配置", spriteConfig, typeof(MahjongSpriteConfig), false);
            EditorGUILayout.BeginVertical(EditorStyles.helpBox);

            EditorGUI.BeginChangeCheck();

            containerCount = EditorGUILayout.IntSlider("容器数量", containerCount, 3, 18);
            containerCapacity = EditorGUILayout.IntSlider("容器容量", containerCapacity, 3, 8);
            //tileTypeCount = EditorGUILayout.IntSlider("麻将类型数", tileTypeCount, 2, 14);

            // 限制 k 的范围：1 <= k < n
            initialFullCount = EditorGUILayout.IntSlider("初始满栈数 (k)", initialFullCount, 1, containerCount - 1);

            // 规则 4: 凌乱度 w
            entropyValue = EditorGUILayout.IntSlider("目标凌乱度 (w)", entropyValue, 1, 100);
            EditorGUILayout.LabelField("打乱复杂度配置", EditorStyles.boldLabel);

            // 新增：保底容器更换周期 T
            EditorGUILayout.BeginHorizontal();
            EditorGUILayout.LabelField(new GUIContent("保底锁定步数 (T)", "控制保底容器更换的频率。值越大，单色桶锁定时间越长，打乱逻辑越复杂。"), GUILayout.Width(120));
            entropyWindowT = EditorGUILayout.IntSlider(entropyWindowT, 1, 50);
            EditorGUILayout.EndHorizontal();
            if (EditorGUI.EndChangeCheck())
            {
                tileTypeCount = initialFullCount; // 保证类型数与满栈数同步
                while (selectedTypes.Count < tileTypeCount)
                    selectedTypes.Add(GetNextAvailableType());
            }
            if (EditorGUI.EndChangeCheck())
            {
                
                // 确保类型列表足够长
                while (selectedTypes.Count < tileTypeCount)
                {
                    selectedTypes.Add(GetNextAvailableType());
                    
                }
            }

            EditorGUILayout.Space(5);
            EditorGUILayout.LabelField("麻将类型选择:", EditorStyles.miniBoldLabel);
            EditorGUILayout.HelpBox("选择这一关中会出现的麻将类型", MessageType.None);

            //for (int i = 0; i < tileTypeCount; i++)
            //{
            //    EditorGUILayout.BeginHorizontal();
            //    EditorGUILayout.LabelField($"类型{i + 1}:", GUILayout.Width(50));

            //    // 下拉菜单选择类型
            //    selectedTypes[i] = (MahjongType)EditorGUILayout.EnumPopup(selectedTypes[i]);
            //    //selectedTypes[i] = (MahjongType)EditorGUILayout.EnumPopup(selectedTypes[commonType[i]]);
            //    // 显示颜色指示
            //    if (typeColors.ContainsKey(selectedTypes[i]))
            //    {
            //        Color oldColor2 = GUI.backgroundColor;
            //        GUI.backgroundColor = typeColors[selectedTypes[i]];
            //        GUILayout.Box("█", GUILayout.Width(30), GUILayout.Height(EditorGUIUtility.singleLineHeight));
            //        GUI.backgroundColor = oldColor2;
            //    }

            //    EditorGUILayout.EndHorizontal();
            //}
            for (int i = 0; i < tileTypeCount; i++)
            {
                EditorGUILayout.BeginHorizontal();
                EditorGUILayout.LabelField($"类型{i + 1}:", GUILayout.Width(50));

                // 1. 下拉菜单选择类型
                selectedTypes[i] = (MahjongType)EditorGUILayout.EnumPopup(selectedTypes[i]);

                // 2. 显示图片指示 (替换原来的 █ 逻辑)
                // 获取一个正方形的 Rect 区域
                Rect iconRect = GUILayoutUtility.GetRect(25, 25, GUILayout.Width(25), GUILayout.Height(25));
                DrawMahjongIcon(iconRect, selectedTypes[i]);

                EditorGUILayout.EndHorizontal();
            }
            EditorGUILayout.Space(5);

            // 快速预设
            EditorGUILayout.LabelField("快速预设:", EditorStyles.miniBoldLabel);
            EditorGUILayout.BeginHorizontal();

            if (GUILayout.Button("万字牌", GUILayout.Height(20)))
            {
                for (int i = 0; i < Mathf.Min(tileTypeCount, 9); i++)
                {
                    selectedTypes[i] = MahjongType.Wan1 + i;
                }
                Repaint();
            }

            if (GUILayout.Button("筒字牌", GUILayout.Height(20)))
            {
                for (int i = 0; i < Mathf.Min(tileTypeCount, 9); i++)
                {
                    selectedTypes[i] = MahjongType.Tong1 + i;
                }
                Repaint();
            }

            if (GUILayout.Button("条字牌", GUILayout.Height(20)))
            {
                for (int i = 0; i < Mathf.Min(tileTypeCount, 9); i++)
                {
                    selectedTypes[i] = MahjongType.Tiao1 + i;
                }
                Repaint();
            }

            EditorGUILayout.EndHorizontal();

            EditorGUILayout.EndVertical();

            // 计算信息
            int emptyContainers = containerCount - tileTypeCount;
            int totalTiles = tileTypeCount * containerCapacity;

            EditorGUILayout.BeginVertical(EditorStyles.helpBox);
            EditorGUILayout.LabelField("统计信息", EditorStyles.miniBoldLabel);
            EditorGUILayout.LabelField($"空容器: {emptyContainers} 个");
            EditorGUILayout.LabelField($"总麻将: {totalTiles} 个");
            EditorGUILayout.LabelField($"每类型: {containerCapacity} 个");
            EditorGUILayout.EndVertical();
        }

        private void DrawOperationPanel()
        {
            //EditorGUILayout.LabelField("自动操作", EditorStyles.boldLabel);

            //EditorGUILayout.BeginVertical(EditorStyles.helpBox);

            //shuffleSteps = EditorGUILayout.IntSlider("打乱步数", shuffleSteps, 5, 100);

            //EditorGUILayout.Space(5);

            //if (GUILayout.Button("初始化整齐状态", GUILayout.Height(30)))
            //{
            //    InitializeDesigner();
            //}

            //if (GUILayout.Button("自动打乱", GUILayout.Height(30)))
            //{
            //    designer.AutoShuffle(shuffleSteps);
            //    Repaint();
            //}
            EditorGUILayout.LabelField("打乱操作", EditorStyles.boldLabel);
            EditorGUILayout.BeginVertical(EditorStyles.helpBox);

            // 添加新的算法按钮
            GUI.backgroundColor = new Color(0.7f, 0.9f, 1f);
            if (GUILayout.Button("执行高级熵增打乱", GUILayout.Height(40)))
            {
                // 同步 T 值
                designer.safetyWindowT = entropyWindowT;
                // containerCount(n), containerCapacity(length), initialFullCount(k), entropyValue(w)
                bool success = designer.EntropyShuffle(containerCount, containerCapacity, initialFullCount, entropyValue, selectedTypes);
                if (!success)
                {
                    Debug.LogWarning("打乱未完全清空目标栈，尝试调高 w 值。");
                }
                Repaint();
            }
            GUI.backgroundColor = Color.white;

            EditorGUILayout.Space(5);
            if (GUILayout.Button("初始化整齐状态"))
            {
                // 修改初始化调用，适配 k
                designer.Initialize(containerCount, containerCapacity, initialFullCount, selectedTypes);
                Repaint();
            }
            EditorGUILayout.BeginHorizontal();

            if (GUILayout.Button("单步打乱"))
            {
                designer.AutoShuffle(1);
                Repaint();
            }

            if (GUILayout.Button("撤回"))
            {
                designer.UndoLastMove();
                Repaint();
            }

            EditorGUILayout.EndHorizontal();
            EditorGUILayout.BeginVertical(EditorStyles.helpBox);

            EditorGUILayout.Space();
            EditorGUILayout.LabelField("保存设置", EditorStyles.boldLabel);

            // 文件名输入框
            EditorGUILayout.BeginHorizontal();
            EditorGUILayout.LabelField("关卡文件名:", GUILayout.Width(100));
            saveFileName = EditorGUILayout.TextField(saveFileName);
            EditorGUILayout.EndHorizontal();

            EditorGUILayout.Space(5);

            if (GUILayout.Button("导出关卡"))
            {
                //LevelConfig config = CreateInstance<LevelConfig>();
                //config = designer.ExportLevelConfigSO(designer.ExportToSlotConfigs());
                //AssetDatabase.CreateAsset(config, AssetDatabase.GenerateUniqueAssetPath("Assets/Resources/SO/CustomLevel/CustomLevel.asset"));
                //AssetDatabase.SaveAssets();
                //EditorUtility.DisplayDialog("成功", "关卡已保存", "OK");
                SaveLevelAsSO();
                Repaint();
            }
            EditorGUILayout.EndVertical();
            EditorGUILayout.EndVertical();
        }
        private void SaveLevelAsSO()
        {
            // 1. 获取导出的配置数据
            var slotConfigs = designer.ExportToSlotConfigs();
            LevelConfig configSO = designer.ExportLevelConfigSO(slotConfigs);

            // 2. 确保文件名合法且包含 .asset 后缀
            string fileName = saveFileName.Trim();
            if (string.IsNullOrEmpty(fileName)) fileName = "NewLevel";
            if (!fileName.EndsWith(".asset")) fileName += ".asset";

            // 3. 设定保存目录（这里假设保存在 Assets/Resources/Levels，你可以根据需要修改）
            string folderPath = "Assets/Resources/SO/CustomLevel/";

            // 如果文件夹不存在则创建
            if (!AssetDatabase.IsValidFolder(folderPath))
            {
                // 简单处理：递归创建或手动确保路径存在
                Debug.LogWarning($"请确保目录 {folderPath} 存在！");
            }

            string fullPath = $"{folderPath}/{fileName}";

            // 4. 执行保存
            AssetDatabase.CreateAsset(configSO, fullPath);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            Debug.Log($"<color=green>关卡已成功保存至: {fullPath}</color>");
            EditorUtility.DisplayDialog("保存成功", $"关卡已保存为: {fileName}", "确定");
        }
        private void DrawManualMovePanel()
        {
            EditorGUILayout.LabelField("手动移动", EditorStyles.boldLabel);

            EditorGUILayout.BeginVertical(EditorStyles.helpBox);
           
            EditorGUILayout.HelpBox(
                "1. 点击源容器\n" +
                "2. 选择移动数量\n" +
                "3. 点击目标容器\n\n" +
                "注：逆向打乱时可放到任意类型上",
                MessageType.None
            );

            if (selectedSourceContainer >= 0)
            {
                EditorGUILayout.LabelField($"已选择: 容器{selectedSourceContainer}", EditorStyles.boldLabel);

                var states = designer.GetContainerStates();
                if (selectedSourceContainer < states.Count)
                {
                    var container = states[selectedSourceContainer];
                    if (container.Count > 0)
                    {
                        var topType = container[container.Count - 1];
                        int maxCount = GetTopSameTypeCount(container);

                        EditorGUILayout.LabelField($"顶部类型: {topType}");
                        EditorGUILayout.LabelField($"可移动数量: 1-{maxCount}");

                        EditorGUILayout.Space(5);

                        // 可视化数量选择按钮
                        EditorGUILayout.LabelField("选择移动数量:", EditorStyles.miniBoldLabel);
                        EditorGUILayout.BeginHorizontal();

                        for (int i = 1; i <= maxCount; i++)
                        {
                            Color oldColor = GUI.backgroundColor;
                            if (selectedMoveCount == i)
                            {
                                GUI.backgroundColor = Color.green;
                            }

                            if (GUILayout.Button(i.ToString(), GUILayout.Width(40), GUILayout.Height(30)))
                            {
                                selectedMoveCount = i;
                                Repaint();
                            }

                            GUI.backgroundColor = oldColor;
                        }

                        EditorGUILayout.EndHorizontal();

                        // 也保留滑杆（备用）
                        selectedMoveCount = EditorGUILayout.IntSlider("微调", selectedMoveCount, 1, maxCount);
                    }
                }

                EditorGUILayout.Space(5);

                if (GUILayout.Button("取消选择", GUILayout.Height(25)))
                {
                    selectedSourceContainer = -1;
                    Repaint();
                }
            }
            else
            {
                EditorGUILayout.LabelField("未选择源容器", EditorStyles.centeredGreyMiniLabel);
            }
            
            EditorGUILayout.EndVertical();
        }

        private void DrawContainerDisplay()
        {
            EditorGUILayout.LabelField("容器状态", EditorStyles.boldLabel);

            scrollPosition = EditorGUILayout.BeginScrollView(scrollPosition);

            var states = designer.GetContainerStates();

            EditorGUILayout.BeginHorizontal();

            for (int i = 0; i < states.Count; i++)
            {
                DrawSingleContainer(i, states[i]);
            }

            EditorGUILayout.EndHorizontal();

            EditorGUILayout.EndScrollView();
        }

        private void DrawSingleContainer(int index, List<MahjongType> tiles)
        {
            int verticalWidth = 100;
            EditorGUILayout.BeginVertical(GUILayout.Width(verticalWidth));

            // 容器标题
            EditorGUILayout.LabelField($"容器 {index}", EditorStyles.centeredGreyMiniLabel, GUILayout.Width(verticalWidth));

            // 容器框
            Color oldColor = GUI.backgroundColor;

            // 如果是选中的源容器，高亮显示
            if (index == selectedSourceContainer)
            {
                GUI.backgroundColor = Color.yellow;
            }

            EditorGUILayout.BeginVertical(EditorStyles.helpBox, GUILayout.Height(200),GUILayout.Width(verticalWidth));

            // 剩余空槽（在上面）
            GUI.backgroundColor = new Color(0.8f, 0.8f, 0.8f);
            for (int i = tiles.Count; i < containerCapacity; i++)
            {
                GUILayout.Box("空", GUILayout.Height(30), GUILayout.Width(verticalWidth));
            }

            // 从上到下显示麻将：顶部（索引大）在上，底部（索引小）在下
            // 这样符合直觉：开口朝上，顶部的麻将在视觉上也在上面
            //for (int i = tiles.Count - 1; i >= 0; i--)
            //{
            //    MahjongType tile = tiles[i];

            //    // 获取麻将颜色
            //    Color tileColor = typeColors.ContainsKey(tile) ? typeColors[tile] : Color.gray;
            //    GUI.backgroundColor = tileColor;

            //    // 显示类型名和位置信息
            //    string displayText = $"{tile}\n(#{i})";
            //    GUILayout.Box(displayText, GUILayout.Height(35));
            //}
            for (int i = tiles.Count - 1; i >= 0; i--)
            {
                MahjongType tile = tiles[i];

                // 获取矩形区域，预留高度
                Rect rect = GUILayoutUtility.GetRect(80, 40);

                // 绘制背景（保留你原来的颜色标识，作为底色）
                Color tileColor = typeColors.ContainsKey(tile) ? typeColors[tile] : Color.gray;
                EditorGUI.DrawRect(rect, tileColor * 0.6f); // 稍微暗一点作为衬底

                // --- 核心修改：绘制 Sprite ---
                if (spriteConfig != null)
                {
                    Sprite sprite = spriteConfig.GetSprite(tile);
                    if (sprite != null)
                    {
                        // 计算图片的绘制区域（居中并保持比例）
                        Rect spriteRect = new Rect(rect.x + 5, rect.y + 2, 36, 36);

                        // 将 Sprite 渲染到 GUI 上
                        // 注意：sprite.texture 是大图，textureRect 是该麻将在大图中的位置
                        DrawSprite(spriteRect, sprite);

                        // 在图片旁边显示简短名字，增加可读性
                        Rect labelRect = new Rect(rect.x + 45, rect.y, rect.width - 45, rect.height);
                        GUI.Label(labelRect, tile.ToString(), EditorStyles.miniLabel);
                    }
                    else
                    {
                        GUI.Label(rect, $"{tile}\n(缺失图片)", EditorStyles.centeredGreyMiniLabel);
                    }
                }
                else
                {
                    // 如果没分配 SO，退回到文字显示
                    GUI.Label(rect, $"{tile}\n(未配置SO)", EditorStyles.centeredGreyMiniLabel);
                }

                GUILayout.Space(2); // 块之间的间距
            }
            GUI.backgroundColor = oldColor;

            EditorGUILayout.EndVertical();

            // 容器信息
            string infoText = $"{tiles.Count}/{containerCapacity}";
            if (tiles.Count > 0)
            {
                var topType = tiles[tiles.Count - 1];
                infoText += $" [顶:{topType}]";
            }
            EditorGUILayout.LabelField(infoText, EditorStyles.centeredGreyMiniLabel, GUILayout.Width(verticalWidth));

            // 点击按钮
            if (selectedSourceContainer < 0)
            {
                // 选择源容器
                if (GUILayout.Button("选为源", GUILayout.Height(25), GUILayout.Width(verticalWidth)))
                {
                    if (tiles.Count > 0)
                    {
                        selectedSourceContainer = index;
                        selectedMoveCount = 1;
                        Repaint();
                    }
                }
            }
            else if (selectedSourceContainer != index)
            {
                // 移动到此容器
                if (GUILayout.Button("移动到此", GUILayout.Height(25), GUILayout.Width(verticalWidth)))
                {
                    if (designer.ManualMove(selectedSourceContainer, index, selectedMoveCount))
                    {
                        selectedSourceContainer = -1;
                        Repaint();
                    }
                    else
                    {
                        EditorUtility.DisplayDialog("移动失败",
                            "此移动不符合逆向规则\n\n" +
                            "提示：\n" +
                            "• 只能移动顶部连续同类型的麻将\n" +
                            "• 移动后源容器新顶部必须是同类或变空",
                            "确定");
                    }
                }
            }

            EditorGUILayout.EndVertical();
        }
        #region 绘制麻将sprite
        /// <summary>
        /// 通用方法：在 GUI 中绘制麻将图标
        /// </summary>
        private void DrawMahjongIcon(Rect rect, MahjongType type)
        {
            if (spriteConfig == null)
            {
                // 如果没有配置 SO，显示纯色方块作为保底
                Color backupColor = typeColors.ContainsKey(type) ? typeColors[type] : Color.gray;
                EditorGUI.DrawRect(rect, backupColor);
                return;
            }

            Sprite sprite = spriteConfig.GetSprite(type);
            if (sprite != null)
            {
                // 绘制背景（可选，让图标更有层感）
                EditorGUI.DrawRect(rect, new Color(0.2f, 0.2f, 0.2f, 0.1f));

                // 计算 UV 坐标以处理 Sprite Atlas (图集)
                Rect t = sprite.rect;
                float texWidth = sprite.texture.width;
                float texHeight = sprite.texture.height;
                Rect uv = new Rect(t.x / texWidth, t.y / texHeight, t.width / texWidth, t.height / texHeight);

                // 绘制纹理
                GUI.DrawTextureWithTexCoords(rect, sprite.texture, uv);
            }
            else
            {
                // 有 SO 但没配图片时显示文字提示
                GUI.Label(rect, "None", EditorStyles.miniLabel);
            }
        }
        // 辅助方法：处理 Sprite 裁剪问题
        private void DrawSprite(Rect rect, Sprite sprite)
        {
            if (sprite == null) return;

            // 获取 Sprite 在 Texture2D 中的归一化坐标
            Rect t = sprite.rect;
            float texWidth = sprite.texture.width;
            float texHeight = sprite.texture.height;
            Rect uv = new Rect(t.x / texWidth, t.y / texHeight, t.width / texWidth, t.height / texHeight);

            // 绘制纹理的特定部分
            GUI.DrawTextureWithTexCoords(rect, sprite.texture, uv);
        }
        #endregion
        private void DrawMoveHistory()
        {
            EditorGUILayout.LabelField("移动历史", EditorStyles.boldLabel);

            var history = designer.GetMoveHistory();

            EditorGUILayout.BeginVertical(EditorStyles.helpBox, GUILayout.Height(150));
            historyScrollPosition = EditorGUILayout.BeginScrollView(historyScrollPosition);

            if (history.Count == 0)
            {
                EditorGUILayout.LabelField("暂无移动记录");
            }
            else
            {
                for (int i = history.Count - 1; i >= 0; i--)
                {
                    var move = history[i];
                    EditorGUILayout.LabelField($"{i + 1}. {move}");
                }
            }

            EditorGUILayout.EndScrollView();
            EditorGUILayout.EndVertical();
        }

        private void InitializeDesigner()
        {
            designer.Initialize(containerCount, containerCapacity, tileTypeCount, selectedTypes);
            selectedSourceContainer = -1;
            Repaint();
        }

        private MahjongType GetNextAvailableType()
        {
            
            var allTypes = System.Enum.GetValues(typeof(MahjongType));
            List<int> commonType = new List<int> { 11, 19, 21, 29, 31, 39, 41, 44, 51, 52, 53, 15, 25, 35, 42, 43, 12, 13, 14, 16 };
            List<MahjongType> tempMahjongTypeList = new List<MahjongType> ();
            foreach (int c in commonType)
            {
                tempMahjongTypeList.Add((MahjongType)c);
            }
            foreach (MahjongType type in tempMahjongTypeList)
            {
                if (type != MahjongType.None && !selectedTypes.Contains(type))
                    return type;
            }
            //foreach (MahjongType type in allTypes)
            //{
            //    if (type != MahjongType.None && !selectedTypes.Contains(type))
            //        return type;
            //}
            return MahjongType.Wan1;
        }

        private int GetTopSameTypeCount(List<MahjongType> container)
        {
            if (container.Count == 0)
                return 0;

            MahjongType topType = container[container.Count - 1];
            int count = 0;

            for (int i = container.Count - 1; i >= 0; i--)
            {
                if (container[i] == topType)
                    count++;
                else
                    break;
            }

            return count;
        }
    }
}
#endif