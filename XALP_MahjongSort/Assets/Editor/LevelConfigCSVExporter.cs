using UnityEngine;
using UnityEditor;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Linq;

namespace MahjongSortGame2D
{
    /// <summary>
    /// LevelConfig导出为CSV工具
    /// 支持将SO文件导出为CSV格式，与导入格式完全一致
    /// </summary>
    public class LevelConfigCSVExporter : EditorWindow
    {
        [MenuItem("麻将分类/导出LevelConfig为CSV")]
        public static void ShowWindow()
        {
            var window = GetWindow<LevelConfigCSVExporter>("导出LevelConfig");
            window.minSize = new Vector2(500, 400);
        }

        private List<LevelConfig> levelConfigs = new List<LevelConfig>();
        private Vector2 scrollPosition;
        private string exportPath = "Assets/LevelConfigs_Export.csv";
        private bool useVerticalLayout = true;
        private string logText = "";

        // 拖放区域样式
        private GUIStyle dropAreaStyle;

        private void OnGUI()
        {
            // 初始化拖放区域样式
            if (dropAreaStyle == null)
            {
                dropAreaStyle = new GUIStyle(GUI.skin.box);
                dropAreaStyle.alignment = TextAnchor.MiddleCenter;
                dropAreaStyle.normal.textColor = Color.white;
                dropAreaStyle.fontSize = 14;
                dropAreaStyle.padding = new RectOffset(10, 10, 30, 30);
            }

            EditorGUILayout.Space(10);
            EditorGUILayout.LabelField("导出LevelConfig为CSV", EditorStyles.boldLabel);
            EditorGUILayout.HelpBox("将LevelConfig SO文件导出为CSV格式。导出的CSV可以重新导入，效果与原SO文件完全相同。", MessageType.Info);

            EditorGUILayout.Space(10);

            // 导出格式选择
            EditorGUILayout.LabelField("导出格式", EditorStyles.boldLabel);
            useVerticalLayout = EditorGUILayout.Toggle("使用垂直布局", useVerticalLayout);
            if (useVerticalLayout)
            {
                EditorGUILayout.HelpBox("垂直布局：每个容器一列，第一行是位置，后续行是麻将（推荐）", MessageType.None);
            }
            else
            {
                EditorGUILayout.HelpBox("水平布局：每个关卡一行（简单但不直观）", MessageType.None);
            }

            EditorGUILayout.Space(10);

            // ===== 拖放区域 =====
            DrawDropArea();

            EditorGUILayout.Space(10);

            // LevelConfig列表
            EditorGUILayout.LabelField("要导出的关卡", EditorStyles.boldLabel);

            scrollPosition = EditorGUILayout.BeginScrollView(scrollPosition, GUILayout.Height(200));

            for (int i = 0; i < levelConfigs.Count; i++)
            {
                EditorGUILayout.BeginHorizontal();
                levelConfigs[i] = (LevelConfig)EditorGUILayout.ObjectField($"关卡 {i + 1}", levelConfigs[i], typeof(LevelConfig), false);

                if (GUILayout.Button("移除", GUILayout.Width(60)))
                {
                    levelConfigs.RemoveAt(i);
                    break;
                }
                EditorGUILayout.EndHorizontal();
            }

            EditorGUILayout.EndScrollView();

            EditorGUILayout.BeginHorizontal();
            if (GUILayout.Button("添加关卡", GUILayout.Height(30)))
            {
                levelConfigs.Add(null);
            }
            if (GUILayout.Button("清空列表", GUILayout.Height(30)))
            {
                levelConfigs.Clear();
            }
            if (GUILayout.Button("从Project选择", GUILayout.Height(30)))
            {
                AddFromProjectSelection();
            }
            EditorGUILayout.EndHorizontal();

            EditorGUILayout.Space(10);

            // 导出路径
            EditorGUILayout.LabelField("导出设置", EditorStyles.boldLabel);
            EditorGUILayout.BeginHorizontal();
            exportPath = EditorGUILayout.TextField("导出路径", exportPath);
            if (GUILayout.Button("选择", GUILayout.Width(60)))
            {
                string path = EditorUtility.SaveFilePanel("选择导出位置", "Assets", "LevelConfigs_Export", "csv");
                if (!string.IsNullOrEmpty(path))
                {
                    exportPath = path;
                }
            }
            EditorGUILayout.EndHorizontal();

            EditorGUILayout.Space(10);

            // 导出按钮
            GUI.enabled = levelConfigs.Count > 0 && levelConfigs.Any(c => c != null);
            if (GUILayout.Button("导出为CSV", GUILayout.Height(40)))
            {
                ExportToCSV();
            }
            GUI.enabled = true;

            // 日志区域
            if (!string.IsNullOrEmpty(logText))
            {
                EditorGUILayout.Space(10);
                EditorGUILayout.LabelField("导出日志", EditorStyles.boldLabel);
                EditorGUILayout.TextArea(logText, GUILayout.Height(100));
            }
        }

        /// <summary>
        /// 绘制拖放区域
        /// </summary>
        private void DrawDropArea()
        {
            Event evt = Event.current;
            Rect dropArea = GUILayoutUtility.GetRect(0f, 80f, GUILayout.ExpandWidth(true));

            // 绘制背景
            GUI.Box(dropArea, "", dropAreaStyle);

            // 绘制提示文本
            GUIStyle labelStyle = new GUIStyle(EditorStyles.label);
            labelStyle.alignment = TextAnchor.MiddleCenter;
            labelStyle.normal.textColor = new Color(0.7f, 0.7f, 0.7f);
            labelStyle.fontSize = 12;

            Rect labelRect = new Rect(dropArea.x, dropArea.y + 10, dropArea.width, 20);
            GUI.Label(labelRect, "拖放 LevelConfig 文件到这里", labelStyle);

            Rect iconRect = new Rect(dropArea.x, dropArea.y + 35, dropArea.width, 30);
            labelStyle.fontSize = 24;
            GUI.Label(iconRect, "??", labelStyle);

            // 处理拖放事件
            switch (evt.type)
            {
                case EventType.DragUpdated:
                case EventType.DragPerform:
                    if (!dropArea.Contains(evt.mousePosition))
                        break;

                    DragAndDrop.visualMode = DragAndDropVisualMode.Copy;

                    if (evt.type == EventType.DragPerform)
                    {
                        DragAndDrop.AcceptDrag();

                        foreach (UnityEngine.Object draggedObject in DragAndDrop.objectReferences)
                        {
                            if (draggedObject is LevelConfig levelConfig)
                            {
                                if (!levelConfigs.Contains(levelConfig))
                                {
                                    levelConfigs.Add(levelConfig);
                                    AddLog($"添加关卡: {levelConfig.name}");
                                }
                            }
                        }

                        if (DragAndDrop.objectReferences.Length > 0)
                        {
                            AddLog($"成功添加 {DragAndDrop.objectReferences.Count(o => o is LevelConfig)} 个关卡");
                        }
                    }

                    Event.current.Use();
                    break;
            }

            // 鼠标悬停效果
            if (dropArea.Contains(evt.mousePosition))
            {
                EditorGUIUtility.AddCursorRect(dropArea, MouseCursor.Link);
            }
        }

        /// <summary>
        /// 从Project窗口的当前选择添加
        /// </summary>
        private void AddFromProjectSelection()
        {
            var selection = Selection.objects;
            int addedCount = 0;

            foreach (var obj in selection)
            {
                if (obj is LevelConfig levelConfig)
                {
                    if (!levelConfigs.Contains(levelConfig))
                    {
                        levelConfigs.Add(levelConfig);
                        addedCount++;
                        AddLog($"添加关卡: {levelConfig.name}");
                    }
                }
            }

            if (addedCount > 0)
            {
                AddLog($"从Project选择添加了 {addedCount} 个关卡");
            }
            else
            {
                AddLog("未找到选中的LevelConfig文件");
                EditorUtility.DisplayDialog("提示", "请在Project窗口中选择LevelConfig文件", "确定");
            }
        }

        /// <summary>
        /// 导出为CSV
        /// </summary>
        private void ExportToCSV()
        {
            logText = "";
            AddLog("开始导出...");

            // 过滤空引用
            var validConfigs = levelConfigs.Where(c => c != null).ToList();

            if (validConfigs.Count == 0)
            {
                AddLog("错误: 没有有效的LevelConfig!");
                EditorUtility.DisplayDialog("导出失败", "请至少添加一个有效的LevelConfig!", "确定");
                return;
            }

            try
            {
                if (useVerticalLayout)
                {
                    ExportVerticalLayout(validConfigs);
                }
                else
                {
                    ExportHorizontalLayout(validConfigs);
                }

                AddLog($"? 导出成功! 文件: {exportPath}");
                EditorUtility.DisplayDialog("导出成功", $"成功导出{validConfigs.Count}个关卡到:\n{exportPath}", "确定");

                // 刷新资源
                AssetDatabase.Refresh();
            }
            catch (System.Exception e)
            {
                AddLog($"? 导出失败: {e.Message}");
                EditorUtility.DisplayDialog("导出失败", e.Message, "确定");
            }
        }

        /// <summary>
        /// 导出为垂直布局格式
        /// </summary>
        private void ExportVerticalLayout(List<LevelConfig> configs)
        {
            StringBuilder sb = new StringBuilder();

            // 确定最大容器数
            int maxContainers = configs.Max(c => c.containerCount);

            AddLog($"最大容器数: {maxContainers}");

            // 写入表头
            List<string> headers = new List<string>
            {
                "LevelIndex",
                "LevelName",
                "ContainerCount",
                "SlotsPerContainer",
                "UseRandomPlacement",
                "UseManualContainerPositions",
                "RandomTileTypes",
                "TilesPerType"
            };

            // 添加容器列
            for (int i = 0; i < maxContainers; i++)
            {
                headers.Add($"Container_{i}");
            }

            // 添加容器锁定列
            for (int i = 0; i < maxContainers; i++)
            {
                headers.Add($"ContainerLock_{i}");
            }

            // 添加扩展容器位置列
            headers.Add("ExpansionContainerPosition");

            sb.AppendLine(string.Join(",", headers));

            //// 导出每个关卡
            //for (int levelIdx = 0; levelIdx < configs.Count; levelIdx++)
            //{
            //    var config = configs[levelIdx];
            //    AddLog($"[关卡 {levelIdx + 1}] {config.name}");

            //    ExportLevelVertical(sb, config, levelIdx + 1, maxContainers);
            //}
            // 导出每个关卡
            for (int i = 0; i < configs.Count; i++)
            {
                var config = configs[i];
                AddLog($"[关卡 {config.levelIndex}] {config.levelName}");

                ExportLevelVertical(sb, config, config.levelIndex, maxContainers);
            }
            // 写入文件
            File.WriteAllText(exportPath, sb.ToString(), Encoding.UTF8);
        }

        /// <summary>
        /// 导出单个关卡（垂直格式）
        /// </summary>
        private void ExportLevelVertical(StringBuilder sb, LevelConfig config, int levelIndex, int maxContainers)
        {
            // 第一行：关卡基本信息 + 容器位置
            List<string> firstRow = new List<string>
            {
                levelIndex.ToString(),
                QuoteCSV(config.levelName),
                config.containerCount.ToString(),
                config.slotsPerContainer.ToString(),
                config.useRandomPlacement ? "1" : "0",
                config.useManualContainerPositions ? "1" : "0",
                config.useRandomPlacement ? FormatTileTypesList(config.randomTileTypes) : "",
                config.useRandomPlacement ? config.tilesPerType.ToString() : ""
            };

            // 添加容器位置（第一行）
            for (int i = 0; i < maxContainers; i++)
            {
                if (i < config.containerCount && config.useManualContainerPositions)
                {
                    var pos = config.GetContainerPosition(i);
                    if (pos.HasValue)
                    {
                        firstRow.Add($"{pos.Value.x};{pos.Value.y}");
                        AddLog($"  容器{i} 位置: {pos.Value}");
                    }
                    else
                    {
                        firstRow.Add("");
                    }
                }
                else
                {
                    firstRow.Add("");
                }
            }

            // 添加容器锁定配置
            for (int i = 0; i < maxContainers; i++)
            {
                if (i < config.containerCount)
                {
                    var lockConfig = config.GetContainerLockConfig(i);
                    if (lockConfig != null && lockConfig.isLocked)
                    {
                        string lockData = $"1;{lockConfig.unlockType};{lockConfig.unlockCount}";
                        firstRow.Add(lockData);
                        string countText = lockConfig.unlockCount > 0 ? lockConfig.unlockCount.ToString() : "全部";
                        AddLog($"  容器{i} 锁定: 需要{countText}{MahjongTypeHelper.GetDisplayName(lockConfig.unlockType)}");
                    }
                    else
                    {
                        firstRow.Add("0;;");
                    }
                }
                else
                {
                    firstRow.Add("");
                }
            }

            // 添加扩展容器位置
            if (config.useManualContainerPositions && config.expansionContainerPosition != Vector2.zero)
            {
                firstRow.Add($"{config.expansionContainerPosition.x};{config.expansionContainerPosition.y}");
                AddLog($"  扩展容器位置: {config.expansionContainerPosition}");
            }
            else
            {
                firstRow.Add("");
            }

            sb.AppendLine(string.Join(",", firstRow));

            // 后续行：槽位数据
            if (!config.useRandomPlacement)
            {
                ExportSlotsVertical(sb, config, maxContainers);
            }
            else
            {
                // 随机模式，添加空行
                for (int s = 0; s < config.slotsPerContainer; s++)
                {
                    List<string> emptyRow = new List<string>();
                    // 8个基本列 + maxContainers个容器列 + maxContainers个锁定列 + 1个扩展容器位置列
                    for (int i = 0; i < 8 + maxContainers * 2 + 1; i++)
                        emptyRow.Add("");
                    sb.AppendLine(string.Join(",", emptyRow));
                }
            }
        }

        /// <summary>
        /// 导出槽位数据（垂直格式）
        /// </summary>
        private void ExportSlotsVertical(StringBuilder sb, LevelConfig config, int maxContainers)
        {
            // 按槽位索引组织数据
            for (int slotIdx = 0; slotIdx < config.slotsPerContainer; slotIdx++)
            {
                List<string> row = new List<string>();

                // 前8列为空（基本信息只在第一行）
                for (int i = 0; i < 8; i++)
                    row.Add("");

                // 每个容器在该槽位的麻将
                for (int containerIdx = 0; containerIdx < maxContainers; containerIdx++)
                {
                    if (containerIdx < config.containerCount)
                    {
                        // 查找该槽位的配置
                        var slotConfig = config.manualSlotConfigs.FirstOrDefault(
                            s => s.containerIndex == containerIdx && s.slotIndex == slotIdx
                        );

                        if (slotConfig != null)
                        {
                            string tileData = slotConfig.tileType.ToString();

                            // 添加隐藏状态
                            if (slotConfig.tileHidden == 1)
                            {
                                tileData += ";1";
                                AddLog($"  槽位{slotIdx} 容器{containerIdx}: {slotConfig.tileType} (隐藏)");
                            }
                            else
                            {
                                AddLog($"  槽位{slotIdx} 容器{containerIdx}: {slotConfig.tileType}");
                            }

                            row.Add(tileData);
                        }
                        else
                        {
                            row.Add("");
                        }
                    }
                    else
                    {
                        row.Add("");
                    }
                }

                // 添加容器锁定列（槽位行为空）
                for (int i = 0; i < maxContainers; i++)
                {
                    row.Add("");
                }

                // 添加扩展容器位置列（槽位行为空）
                row.Add("");

                sb.AppendLine(string.Join(",", row));
            }
        }

        /// <summary>
        /// 导出为水平布局格式（暂不实现，使用垂直布局）
        /// </summary>
        private void ExportHorizontalLayout(List<LevelConfig> configs)
        {
            AddLog("水平布局暂未实现，请使用垂直布局");
            EditorUtility.DisplayDialog("提示", "水平布局暂未实现，请使用垂直布局", "确定");
        }

        /// <summary>
        /// 格式化麻将类型列表
        /// </summary>
        private string FormatTileTypesList(List<MahjongType> types)
        {
            if (types == null || types.Count == 0)
                return "";

            return string.Join(";", types.Select(t => t.ToString()));
        }

        /// <summary>
        /// CSV引号处理
        /// </summary>
        private string QuoteCSV(string value)
        {
            if (string.IsNullOrEmpty(value))
                return value;

            if (value.Contains(",") || value.Contains("\"") || value.Contains("\n"))
            {
                return "\"" + value.Replace("\"", "\"\"") + "\"";
            }
            return value;
        }

        /// <summary>
        /// 添加日志
        /// </summary>
        private void AddLog(string message)
        {
            logText += message + "\n";
            Debug.Log($"[CSV导出] {message}");
        }
    }
}