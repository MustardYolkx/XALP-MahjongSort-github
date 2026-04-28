#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEngine;

namespace MahjongSortGame2D
{

    #region CVSTOJson
    [Serializable]
    public class LevelDataWrapper { public List<LevelConfigData> allLevels = new List<LevelConfigData>(); }

    [Serializable]
    public class LevelConfigData
    {
        public int levelIndex;
        public string levelName;
        public int containerCount;
        public int slotsPerContainer;
        public bool useRandomPlacement;
        public List<MahjongType> randomTileTypes;
        public int tilesPerType;
        public bool useManualContainerPositions;
        public List<ContainerPositionConfig> manualContainerPositions;
        public List<SlotConfig> manualSlotConfigs; // 存储手动摆放的数据
        public List<ContainerLockConfig> containerLockConfigs;
        public Vector2 expansionContainerPosition;
    }
    #endregion
    /// <summary>
    /// CSV关卡配置导入器
    /// 支持浏览文件和拖拽导入
    /// </summary>
    public class LevelConfigCSVImporter : EditorWindow
    {
        private string csvFilePath = "";
        private LevelList levelList;
        private Vector2 scrollPosition;
        private string importLog = "";
        private bool showLog = false;

        // 导入设置
        private string outputFolder = "Assets/Resources/SO/Levels";
        private string levelListPath = "Assets/Resources/SO/LevelList.asset";
        private bool overwriteExisting = true;
        private bool autoSaveAssets = true;

        // JSON 输出路径
        // 暴露出来的 JSON 输出文件夹路径
        private string jsonOutputFolder = "Assets/Resources/Data";
        private string jsonFileName = "LevelData.json";
        private string JsonOutputPath => Path.Combine(Application.streamingAssetsPath, "LevelData.json");

        // CSV预览
        private List<string[]> csvPreviewData;
        private bool showPreview = false;
        private int previewLines = 10;

        [MenuItem("Tools/MahjongSort2D/CSV Level Importer")]
        public static void ShowWindow()
        {
            var window = GetWindow<LevelConfigCSVImporter>("关卡配置导入器");
            window.minSize = new Vector2(500, 400);
            window.Show();
        }

        private void OnEnable()
        {
            // 尝试加载已有的LevelList
            LoadOrCreateLevelList();
        }

        private void OnGUI()
        {
            EditorGUILayout.Space(10);
            EditorGUILayout.LabelField("CSV 关卡配置导入器", EditorStyles.boldLabel);
            EditorGUILayout.Space(5);

            DrawSettingsSection();
            EditorGUILayout.Space(10);
            DrawFileSelectionSection();
            EditorGUILayout.Space(10);
            DrawDragDropArea();
            EditorGUILayout.Space(10);

            // --- 新增：直接 CSV 转 JSON 按钮 ---
            DrawJsonExportWindow();

            EditorGUILayout.Space(10);
            DrawPreviewSection();
            EditorGUILayout.Space(10);
            DrawImportSection();
            EditorGUILayout.Space(10);
            DrawLogSection();
        }

        /// <summary>
        /// 绘制设置区域
        /// </summary>
        private void DrawSettingsSection()
        {
            EditorGUILayout.BeginVertical(EditorStyles.helpBox);
            EditorGUILayout.LabelField("导入设置", EditorStyles.boldLabel);

            // 输出文件夹
            EditorGUILayout.BeginHorizontal();
            EditorGUILayout.LabelField("输出文件夹:", GUILayout.Width(100));
            outputFolder = EditorGUILayout.TextField(outputFolder);
            if (GUILayout.Button("浏览", GUILayout.Width(60)))
            {
                string folder = EditorUtility.OpenFolderPanel("选择输出文件夹", "Assets", "");
                if (!string.IsNullOrEmpty(folder))
                {
                    // 转换为相对路径
                    if (folder.StartsWith(Application.dataPath))
                    {
                        outputFolder = "Assets" + folder.Substring(Application.dataPath.Length);
                    }
                }
            }
            EditorGUILayout.EndHorizontal();

            // LevelList路径
            EditorGUILayout.BeginHorizontal();
            EditorGUILayout.LabelField("关卡列表:", GUILayout.Width(100));
            levelList = (LevelList)EditorGUILayout.ObjectField(levelList, typeof(LevelList), false);
            EditorGUILayout.EndHorizontal();

            // 选项
            overwriteExisting = EditorGUILayout.Toggle("覆盖已有文件", overwriteExisting);
            autoSaveAssets = EditorGUILayout.Toggle("自动保存资源", autoSaveAssets);

            EditorGUILayout.EndVertical();
        }
        private void DrawJsonExportWindow()
        {
            // --- 新增：JSON 导出位置选择 ---
            EditorGUILayout.BeginVertical("box");
            GUILayout.Label("2. JSON 导出设置", EditorStyles.miniBoldLabel);

            EditorGUILayout.BeginHorizontal();
            EditorGUILayout.TextField("导出文件夹:", jsonOutputFolder);
            if (GUILayout.Button("浏览", GUILayout.Width(50)))
            {
                // 打开文件夹选择面板，起始路径设为 Application.dataPath
                string path = EditorUtility.OpenFolderPanel("选择 JSON 存储文件夹", Application.dataPath, "");
                if (!string.IsNullOrEmpty(path))
                {
                    // 将绝对路径转换为 Unity 相对路径 (以 Assets 开头)
                    if (path.StartsWith(Application.dataPath))
                    {
                        jsonOutputFolder = "Assets" + path.Substring(Application.dataPath.Length);
                    }
                    else
                    {
                        jsonOutputFolder = path; // 如果选了工程外的路径
                    }
                }
            }
            EditorGUILayout.EndHorizontal();

            jsonFileName = EditorGUILayout.TextField("文件名:", jsonFileName);
            EditorGUILayout.EndVertical();

            EditorGUILayout.Space(20);

            // --- 执行按钮 ---
            GUI.backgroundColor = new Color(0.3f, 1f, 0.3f);
            if (GUILayout.Button("直接从 CSV 导出 JSON", GUILayout.Height(40)))
            {
                ExportCsvToJson();
            }
            GUI.backgroundColor = Color.white;
        }
        /// <summary>
        /// 绘制文件选择区域
        /// </summary>
        private void DrawFileSelectionSection()
        {
            EditorGUILayout.BeginVertical(EditorStyles.helpBox);
            EditorGUILayout.LabelField("方式1: 浏览本地文件", EditorStyles.boldLabel);

            EditorGUILayout.BeginHorizontal();
            EditorGUILayout.LabelField("CSV文件:", GUILayout.Width(100));
            EditorGUILayout.TextField(csvFilePath);
            if (GUILayout.Button("浏览", GUILayout.Width(60)))
            {
                string path = EditorUtility.OpenFilePanel("选择CSV文件", "", "csv");
                if (!string.IsNullOrEmpty(path))
                {
                    csvFilePath = path;
                    LoadCSVPreview();
                }
            }
            EditorGUILayout.EndHorizontal();

            EditorGUILayout.EndVertical();
        }

        /// <summary>
        /// 绘制拖拽区域
        /// </summary>
        private void DrawDragDropArea()
        {
            EditorGUILayout.BeginVertical(EditorStyles.helpBox);
            EditorGUILayout.LabelField("方式2: 拖拽导入", EditorStyles.boldLabel);

            // 拖拽区域
            Rect dropArea = GUILayoutUtility.GetRect(0f, 100f, GUILayout.ExpandWidth(true));
            GUI.Box(dropArea, "将CSV文件拖拽到此处", EditorStyles.helpBox);

            // 绘制提示图标
            GUIStyle centeredStyle = new GUIStyle(GUI.skin.label);
            centeredStyle.alignment = TextAnchor.MiddleCenter;
            centeredStyle.fontSize = 24;
            GUI.Label(dropArea, "??", centeredStyle);

            HandleDragAndDrop(dropArea);

            EditorGUILayout.EndVertical();
        }

        /// <summary>
        /// 处理拖拽事件
        /// </summary>
        private void HandleDragAndDrop(Rect dropArea)
        {
            Event evt = Event.current;

            if (dropArea.Contains(evt.mousePosition))
            {
                if (evt.type == EventType.DragUpdated)
                {
                    DragAndDrop.visualMode = DragAndDropVisualMode.Copy;
                    evt.Use();
                }
                else if (evt.type == EventType.DragPerform)
                {
                    DragAndDrop.AcceptDrag();

                    foreach (string path in DragAndDrop.paths)
                    {
                        if (path.EndsWith(".csv"))
                        {
                            csvFilePath = path;
                            LoadCSVPreview();
                            AddLog($"? 已加载文件: {Path.GetFileName(path)}");
                        }
                        else
                        {
                            AddLog($"? 不支持的文件类型: {Path.GetFileName(path)}");
                        }
                    }

                    evt.Use();
                }
            }
        }

        /// <summary>
        /// 绘制预览区域
        /// </summary>
        private void DrawPreviewSection()
        {
            if (csvPreviewData == null || csvPreviewData.Count == 0)
                return;

            EditorGUILayout.BeginVertical(EditorStyles.helpBox);

            showPreview = EditorGUILayout.Foldout(showPreview, $"CSV预览 (前{previewLines}行)", true);

            if (showPreview)
            {
                EditorGUILayout.BeginVertical(EditorStyles.textArea);

                int linesToShow = Mathf.Min(previewLines, csvPreviewData.Count);
                for (int i = 0; i < linesToShow; i++)
                {
                    string[] row = csvPreviewData[i];
                    string rowText = string.Join(" | ", row);

                    if (i == 0)
                    {
                        // 标题行加粗
                        EditorGUILayout.LabelField(rowText, EditorStyles.boldLabel);
                    }
                    else
                    {
                        EditorGUILayout.LabelField(rowText);
                    }
                }

                if (csvPreviewData.Count > previewLines)
                {
                    EditorGUILayout.LabelField($"... 还有 {csvPreviewData.Count - previewLines} 行");
                }

                EditorGUILayout.EndVertical();
            }

            EditorGUILayout.EndVertical();
        }

        /// <summary>
        /// 绘制导入区域
        /// </summary>
        private void DrawImportSection()
        {
            EditorGUILayout.BeginVertical(EditorStyles.helpBox);
            EditorGUILayout.LabelField("导入操作", EditorStyles.boldLabel);

            EditorGUI.BeginDisabledGroup(string.IsNullOrEmpty(csvFilePath) || !File.Exists(csvFilePath));

            if (GUILayout.Button("开始导入", GUILayout.Height(40)))
            {
                ImportCSV();
            }

            EditorGUI.EndDisabledGroup();

            if (levelList != null)
            {
                EditorGUILayout.Space(5);
                EditorGUILayout.LabelField($"当前关卡总数: {levelList.GetTotalLevels()}");

                if (GUILayout.Button("查看关卡列表", GUILayout.Height(30)))
                {
                    Selection.activeObject = levelList;
                    EditorGUIUtility.PingObject(levelList);
                }
            }

            EditorGUILayout.EndVertical();
        }

        /// <summary>
        /// 绘制日志区域
        /// </summary>
        private void DrawLogSection()
        {
            if (string.IsNullOrEmpty(importLog))
                return;

            EditorGUILayout.BeginVertical(EditorStyles.helpBox);

            showLog = EditorGUILayout.Foldout(showLog, "导入日志", true);

            if (showLog)
            {
                scrollPosition = EditorGUILayout.BeginScrollView(scrollPosition, GUILayout.Height(150));
                EditorGUILayout.TextArea(importLog, GUILayout.ExpandHeight(true));
                EditorGUILayout.EndScrollView();

                if (GUILayout.Button("清空日志"))
                {
                    importLog = "";
                }
            }

            EditorGUILayout.EndVertical();
        }

        /// <summary>
        /// 加载CSV预览
        /// </summary>
        private void LoadCSVPreview()
        {
            if (!File.Exists(csvFilePath))
            {
                csvPreviewData = null;
                return;
            }

            try
            {
                csvPreviewData = new List<string[]>();
                string[] lines = File.ReadAllLines(csvFilePath);

                foreach (string line in lines)
                {
                    if (string.IsNullOrWhiteSpace(line))
                        continue;

                    string[] values = ParseCSVLine(line);
                    csvPreviewData.Add(values);
                }

                AddLog($"? 已加载CSV预览，共 {csvPreviewData.Count} 行");
            }
            catch (System.Exception e)
            {
                AddLog($"? 加载预览失败: {e.Message}");
                csvPreviewData = null;
            }
        }

        /// <summary>
        /// 导入CSV
        /// </summary>
        private void ImportCSV()
        {
            if (!File.Exists(csvFilePath))
            {
                EditorUtility.DisplayDialog("错误", "CSV文件不存在！", "确定");
                return;
            }

            ClearLog();
            AddLog("========== 开始导入 ==========");
            AddLog($"文件: {csvFilePath}");
            AddLog($"输出目录: {outputFolder}");
            AddLog("");

            try
            {
                // 确保输出目录存在
                if (!Directory.Exists(outputFolder))
                {
                    Directory.CreateDirectory(outputFolder);
                    AddLog($"? 创建输出目录: {outputFolder}");
                }

                // 读取CSV
                string[] lines = File.ReadAllLines(csvFilePath);

                if (lines.Length < 2)
                {
                    EditorUtility.DisplayDialog("错误", "CSV文件至少需要2行（标题行+数据行）", "确定");
                    return;
                }

                // 解析标题行
                string[] headers = ParseCSVLine(lines[0]);
                int levelIndexCol = FindColumn(headers, "LevelIndex");
                int levelNameCol = FindColumn(headers, "LevelName");

                if (levelIndexCol == -1 || levelNameCol == -1)
                {
                    EditorUtility.DisplayDialog("错误",
                        "CSV必须包含 'LevelIndex' 和 'LevelName' 列！", "确定");
                    return;
                }

                AddLog($"? 找到列: LevelIndex={levelIndexCol}, LevelName={levelNameCol}");
                AddLog("");

                // 查找其他可选列
                Dictionary<string, int> columnMap = MapColumns(headers);

                int successCount = 0;
                int failCount = 0;

                // 使用新的多行解析逻辑处理关卡
                int currentLine = 1;
                while (currentLine < lines.Length)
                {
                    // 跳过空行
                    if (string.IsNullOrWhiteSpace(lines[currentLine]))
                    {
                        currentLine++;
                        continue;
                    }

                    try
                    {
                        // 解析当前关卡（可能跨多行）
                        int rowsConsumed;
                        bool success = ParseAndImportLevel(lines, currentLine, headers, columnMap, out rowsConsumed);

                        if (success)
                            successCount++;
                        else
                            failCount++;

                        currentLine += rowsConsumed;
                    }
                    catch (System.Exception e)
                    {
                        AddLog($"? 第{currentLine + 1}行导入失败: {e.Message}");
                        failCount++;
                        currentLine++;
                    }
                }

                // 保存LevelList
                EditorUtility.SetDirty(levelList);

                if (autoSaveAssets)
                {
                    AssetDatabase.SaveAssets();
                    AssetDatabase.Refresh();
                    AddLog("");
                    AddLog("? 已保存所有资源");
                }

                AddLog("");
                AddLog("========== 导入完成 ==========");
                AddLog($"成功: {successCount}");
                AddLog($"失败: {failCount}");
                AddLog($"总关卡数: {levelList.GetTotalLevels()}");

                EditorUtility.DisplayDialog("导入完成",
                    $"成功导入 {successCount} 个关卡\n失败 {failCount} 个", "确定");
            }
            catch (System.Exception e)
            {
                AddLog($"??? 导入失败: {e.Message}");
                AddLog(e.StackTrace);
                EditorUtility.DisplayDialog("错误", $"导入失败:\n{e.Message}", "确定");
            }
        }

        /// <summary>
        /// 解析并导入单个关卡（支持多行垂直布局）
        /// </summary>
        private bool ParseAndImportLevel(string[] lines, int startLine, string[] headers,
            Dictionary<string, int> columnMap, out int rowsConsumed)
        {
            rowsConsumed = 1;

            string[] firstRow = ParseCSVLine(lines[startLine]);

            // 获取基本信息
            int levelIndexCol = FindColumn(headers, "LevelIndex");
            int levelNameCol = FindColumn(headers, "LevelName");

            if (string.IsNullOrWhiteSpace(firstRow[levelIndexCol]))
            {
                // LevelIndex为空，跳过此行
                return false;
            }

            int levelIndex = int.Parse(firstRow[levelIndexCol]);
            string levelName = firstRow[levelNameCol];

            AddLog($"[解析关卡 {levelIndex}] {levelName}");

            // 创建或加载LevelConfig
            LevelConfig config = CreateOrLoadLevelConfig(levelIndex);

            AddLog($"  [开始应用CSV数据]");

            // 从CSV设置基本参数
            ApplyCSVDataToConfig(config, firstRow, columnMap);

            // 获取SlotsPerContainer来判断需要读取多少行
            int slotsPerContainer = 4; // 默认值
            if (TryGetValue(columnMap, firstRow, "SlotsPerContainer", out int slots))
            {
                slotsPerContainer = slots;
                AddLog($"  [槽位数] SlotsPerContainer = {slotsPerContainer}");
            }

            // 检查是否使用垂直布局（查找Container_0列）
            bool useVerticalLayout = columnMap.ContainsKey("Container_0");

            AddLog($"  [布局检测] useVerticalLayout = {useVerticalLayout}");

            // 检查是否是随机模式
            bool isRandomMode = false;
            if (TryGetValue(columnMap, firstRow, "UseRandomPlacement", out bool useRandom))
            {
                isRandomMode = useRandom;
                AddLog($"  [模式检测] UseRandomPlacement = {useRandom}");
            }

            if (useVerticalLayout && !isRandomMode)
            {
                AddLog($"  [开始解析垂直布局]");

                // 使用垂直布局解析（包含容器位置）
                var verticalSlots = ParseVerticalLayout(lines, startLine, slotsPerContainer, columnMap,
                    out int additionalRows, out List<ContainerPositionConfig> containerPositions);

                AddLog($"  [垂直布局结果] 解析到 {verticalSlots.Count} 个槽位配置");

                if (verticalSlots.Count > 0)
                {
                    SetField(config, "manualSlotConfigs", verticalSlots);
                }

                // 设置容器位置
                if (containerPositions.Count > 0)
                {
                    SetField(config, "useManualContainerPositions", true);
                    SetField(config, "manualContainerPositions", containerPositions);
                    AddLog($"  [容器位置] 解析到 {containerPositions.Count} 个容器位置");
                }

                rowsConsumed = 1 + additionalRows;
            }
            else
            {
                if (isRandomMode)
                {
                    AddLog($"  [随机模式] 跳过槽位配置");
                }
                else
                {
                    AddLog($"  [单行模式] 不使用垂直布局");
                }
                rowsConsumed = 1;
            }

            // 保存
            EditorUtility.SetDirty(config);

            // 更新LevelList
            levelList.AddOrUpdateLevel(levelIndex, levelName, config);

            AddLog($"? [{levelIndex}] {levelName} 导入完成");
            AddLog("");
            return true;
        }

        /// <summary>
        /// 解析垂直布局格式
        /// 第一行（有LevelIndex的行）：容器位置（格式：x;y;z 或 x;y）
        /// 后续行：槽位0（底部）向上依次是槽位1,2,3...
        /// 麻将格式：MahjongType 或 MahjongType;hidden (如 Wan1 或 Wan1;1)
        /// </summary>
        private List<SlotConfig> ParseVerticalLayout(string[] lines, int startLine, int slotsPerContainer,
            Dictionary<string, int> columnMap, out int additionalRowsConsumed,
            out List<ContainerPositionConfig> containerPositions)
        {
            List<SlotConfig> result = new List<SlotConfig>();
            containerPositions = new List<ContainerPositionConfig>();
            additionalRowsConsumed = 0;

            AddLog($"    [垂直布局] 开始解析，slotsPerContainer={slotsPerContainer}");

            // 查找所有Container_X列
            List<int> containerColumns = new List<int>();
            for (int i = 0; ; i++)
            {
                string colName = $"Container_{i}";
                if (columnMap.ContainsKey(colName))
                {
                    containerColumns.Add(columnMap[colName]);
                    AddLog($"    [垂直布局] 找到列: {colName} (索引:{columnMap[colName]})");
                }
                else
                    break;
            }

            if (containerColumns.Count == 0)
            {
                AddLog($"    [垂直布局] ? 未找到任何Container_X列");
                return result;
            }

            AddLog($"    [垂直布局] 共找到 {containerColumns.Count} 个容器列");

            // === 第一行：解析容器位置 ===
            if (startLine < lines.Length)
            {
                string[] firstRow = ParseCSVLine(lines[startLine]);
                AddLog($"    [垂直布局] 第一行（位置行）: {firstRow.Length}个值");

                for (int containerIndex = 0; containerIndex < containerColumns.Count; containerIndex++)
                {
                    int colIndex = containerColumns[containerIndex];

                    if (colIndex < firstRow.Length && !string.IsNullOrWhiteSpace(firstRow[colIndex]))
                    {
                        string posStr = firstRow[colIndex].Trim();
                        Vector2 position = ParseContainerPositionFromCell(posStr, containerIndex);

                        if (position != Vector2.zero || posStr.Contains("0"))
                        {
                            containerPositions.Add(new ContainerPositionConfig(containerIndex, position));
                            AddLog($"      ? Container{containerIndex} 位置 = {position}");
                        }
                    }
                }
            }

            // === 后续行：解析槽位数据 ===
            int rowsToRead = Mathf.Min(slotsPerContainer, lines.Length - startLine - 1);

            AddLog($"    [垂直布局] 将读取 {rowsToRead} 行槽位数据 (startLine={startLine})");

            for (int slotIndex = 0; slotIndex < rowsToRead; slotIndex++)
            {
                int lineIndex = startLine + 1 + slotIndex; // +1 跳过位置行
                if (lineIndex >= lines.Length)
                    break;

                string[] row = ParseCSVLine(lines[lineIndex]);

                AddLog($"    [垂直布局] 槽位{slotIndex}行 (文件行{lineIndex + 1}): {row.Length}个值");

                // 读取每个容器在该槽位的麻将
                for (int containerIndex = 0; containerIndex < containerColumns.Count; containerIndex++)
                {
                    int colIndex = containerColumns[containerIndex];

                    if (colIndex < row.Length && !string.IsNullOrWhiteSpace(row[colIndex]))
                    {
                        string cellValue = row[colIndex].Trim();

                        // 解析麻将类型和隐藏状态
                        MahjongType tileType;
                        int hidden = 0; // 默认不隐藏

                        if (cellValue.Contains(";"))
                        {
                            // 格式：MahjongType;hidden (如 Wan1;1)
                            string[] parts = cellValue.Split(';');

                            if (parts.Length >= 2)
                            {
                                string typeStr = parts[0].Trim();
                                string hiddenStr = parts[1].Trim();

                                // 判断第一部分是位置还是麻将类型
                                // 如果能解析为float，很可能是位置数据（错误）
                                if (float.TryParse(typeStr, out float _))
                                {
                                    AddLog($"      ? Container{containerIndex} Slot{slotIndex} 看起来是位置数据，跳过: '{cellValue}'");
                                    continue;
                                }

                                if (System.Enum.TryParse<MahjongType>(typeStr, out tileType))
                                {
                                    // 解析隐藏状态
                                    if (int.TryParse(hiddenStr, out int parsedHidden))
                                    {
                                        hidden = parsedHidden;
                                        result.Add(new SlotConfig(containerIndex, slotIndex, tileType, hidden));
                                        AddLog($"      ? Container{containerIndex} Slot{slotIndex} = {tileType}, Hidden={hidden}");
                                    }
                                    else
                                    {
                                        AddLog($"      ? 无法解析隐藏状态: '{hiddenStr}'，使用默认值0");
                                        result.Add(new SlotConfig(containerIndex, slotIndex, tileType, 0));
                                    }
                                }
                                else
                                {
                                    AddLog($"      ? 无法解析麻将类型: Container{containerIndex} Slot{slotIndex} = '{typeStr}'");
                                }
                            }
                        }
                        else
                        {
                            // 没有分号，只有麻将类型
                            if (System.Enum.TryParse<MahjongType>(cellValue, out tileType))
                            {
                                result.Add(new SlotConfig(containerIndex, slotIndex, tileType, 0));
                                AddLog($"      ? Container{containerIndex} Slot{slotIndex} = {tileType}");
                            }
                            else
                            {
                                AddLog($"      ? 无法解析: Container{containerIndex} Slot{slotIndex} = '{cellValue}'");
                            }
                        }
                    }
                }

                additionalRowsConsumed++;
            }

            AddLog($"    [垂直布局] 解析完成，共 {result.Count} 个槽位配置，{containerPositions.Count} 个容器位置");
            return result;
        }

        /// <summary>
        /// 从单元格解析容器位置
        /// 格式: "x;y;z" 或 "x;y" 或直接是麻将类型（如果是第一个槽位的麻将）
        /// </summary>
        private Vector2 ParseContainerPositionFromCell(string cellValue, int containerIndex)
        {
            if (string.IsNullOrWhiteSpace(cellValue))
                return Vector2.zero;

            string trimmed = cellValue.Trim();

            // 检查是否包含分号（位置格式）
            if (trimmed.Contains(";"))
            {
                try
                {
                    string[] parts = trimmed.Split(';');

                    if (parts.Length >= 2)
                    {
                        float x = float.Parse(parts[0].Trim());
                        float y = float.Parse(parts[1].Trim());
                        // z值被忽略，因为是2D游戏

                        return new Vector2(x, y);
                    }
                }
                catch (System.Exception e)
                {
                    AddLog($"      ? 解析容器{containerIndex}位置失败: '{trimmed}' - {e.Message}");
                }
            }

            // 如果不包含分号，可能是麻将类型，返回zero表示无位置配置
            return Vector2.zero;
        }

        /// <summary>
        /// 创建或加载LevelConfig
        /// </summary>
        private LevelConfig CreateOrLoadLevelConfig(int levelIndex)
        {
            string fileName = $"Level_{levelIndex}.asset";
            string filePath = Path.Combine(outputFolder, fileName);

            // 尝试加载已有文件
            LevelConfig config = AssetDatabase.LoadAssetAtPath<LevelConfig>(filePath);

            if (config != null)
            {
                if (overwriteExisting)
                {
                    AddLog($"  → 覆盖已有配置: {fileName}");
                    return config;
                }
                else
                {
                    AddLog($"  → 跳过已有配置: {fileName}");
                    return config;
                }
            }

            // 创建新配置
            config = ScriptableObject.CreateInstance<LevelConfig>();
            AssetDatabase.CreateAsset(config, filePath);
            AddLog($"  → 创建新配置: {fileName}");

            return config;
        }

        /// <summary>
        /// 将CSV数据应用到LevelConfig
        /// </summary>
        private void ApplyCSVDataToConfig(LevelConfig config, string[] values, Dictionary<string, int> columnMap)
        {
            // 关卡信息配置
            if (TryGetValue(columnMap, values, "LevelIndex", out int levelIndex))
                SetField(config, "levelIndex", levelIndex);

            if (TryGetValue(columnMap, values, "LevelName", out string levelName))
                SetField(config, "levelName", levelName);
            // 容器配置
            if (TryGetValue(columnMap, values, "ContainerCount", out int containerCount))
                SetField(config, "containerCount", containerCount);

            if (TryGetValue(columnMap, values, "SlotsPerContainer", out int slotsPerContainer))
                SetField(config, "slotsPerContainer", slotsPerContainer);

            // 随机生成配置
            if (TryGetValue(columnMap, values, "UseRandomPlacement", out bool useRandom))
            {
                SetField(config, "useRandomPlacement", useRandom);

                // 如果使用随机生成，设置随机参数
                if (useRandom)
                {
                    if (TryGetValue(columnMap, values, "RandomTileTypeCount", out int typeCount))
                        SetField(config, "randomTileTypeCount", typeCount);

                    if (TryGetValue(columnMap, values, "TilesPerType", out int tilesPerType))
                        SetField(config, "tilesPerType", tilesPerType);

                    if (TryGetValue(columnMap, values, "UseLegacyMode", out bool useLegacy))
                        SetField(config, "useLegacyMode", useLegacy);

                    // 随机麻将类型列表（可选）
                    if (TryGetValue(columnMap, values, "RandomTileTypes", out string tileTypesStr))
                    {
                        var tileTypes = ParseTileTypesList(tileTypesStr);
                        if (tileTypes.Count > 0)
                        {
                            SetField(config, "randomTileTypes", tileTypes);
                        }
                    }
                }
                else
                {
                    // 手动配置模式

                    // 检查是否显式配置了UseManualContainerPositions
                    if (TryGetValue(columnMap, values, "UseManualContainerPositions", out bool useManualPos))
                    {
                        SetField(config, "useManualContainerPositions", useManualPos);
                        AddLog($"  → 显式设置 UseManualContainerPositions = {useManualPos}");
                    }

                    // 方式1: 旧格式 - ManualSlots列
                    if (TryGetValue(columnMap, values, "ManualSlots", out string manualSlotsStr))
                    {
                        var slotConfigs = ParseManualSlots(manualSlotsStr);
                        if (slotConfigs.Count > 0)
                        {
                            SetField(config, "manualSlotConfigs", slotConfigs);
                            AddLog($"  → 使用旧格式手动配置: {slotConfigs.Count} 个槽位");
                        }
                    }

                    // 方式2: 新格式 - 独立列（优先级更高）
                    var visualSlots = ParseVisualSlots(columnMap, values, containerCount, slotsPerContainer);
                    if (visualSlots.Count > 0)
                    {
                        SetField(config, "manualSlotConfigs", visualSlots);
                        AddLog($"  → 使用可视化格式配置: {visualSlots.Count} 个槽位");
                    }

                    // 容器位置配置（旧格式） - 已被垂直布局格式替代，保留兼容性
                    if (TryGetValue(columnMap, values, "ContainerPositions", out string positionsStr))
                    {
                        var positions = ParseContainerPositions(positionsStr);
                        if (positions.Count > 0)
                        {
                            SetField(config, "useManualContainerPositions", true);
                            SetField(config, "manualContainerPositions", positions);
                            AddLog($"  → 使用旧格式容器位置: {positions.Count} 个容器");
                        }
                    }
                }
            }

            // 容器锁定配置
            var lockConfigs = ParseContainerLockConfigs(columnMap, values, containerCount);
            if (lockConfigs.Count > 0)
            {
                SetField(config, "containerLockConfigs", lockConfigs);
                AddLog($"  → 容器锁定配置: {lockConfigs.Count} 个容器被锁定");
            }

            // 扩展容器位置
            if (columnMap.ContainsKey("ExpansionContainerPosition"))
            {
                int expansionPosIndex = columnMap["ExpansionContainerPosition"];
                if (expansionPosIndex < values.Length && !string.IsNullOrWhiteSpace(values[expansionPosIndex]))
                {
                    var expansionPos = ParseExpansionContainerPosition(values[expansionPosIndex]);
                    if (expansionPos.HasValue)
                    {
                        SetField(config, "expansionContainerPosition", expansionPos.Value);
                        AddLog($"  → 扩展容器位置: {expansionPos.Value}");
                    }
                }
            }
        }

        /// <summary>
        /// 解析容器位置配置字符串
        /// 格式: "C0=(x,y);C1=(x,y);C2=(x,y)"
        /// 示例: "C0=(0,0);C1=(3,0);C2=(6,0)"
        /// </summary>
        private List<ContainerPositionConfig> ParseContainerPositions(string str)
        {
            List<ContainerPositionConfig> result = new List<ContainerPositionConfig>();

            if (string.IsNullOrWhiteSpace(str))
                return result;

            char[] separators = new char[] { ',', ';', '|' };
            string[] parts = str.Split(separators, System.StringSplitOptions.RemoveEmptyEntries);

            foreach (string part in parts)
            {
                try
                {
                    // 解析格式: C0=(x,y)
                    string trimmed = part.Trim();

                    if (!trimmed.Contains("=") || !trimmed.Contains("(") || !trimmed.Contains(")"))
                    {
                        AddLog($"  ? 容器位置格式错误: {trimmed} (应为 C0=(x,y))");
                        continue;
                    }

                    // 分割C0和(x,y)
                    int equalIndex = trimmed.IndexOf("=");
                    string containerPart = trimmed.Substring(0, equalIndex).Trim(); // C0
                    string posPart = trimmed.Substring(equalIndex + 1).Trim(); // (x,y)

                    // 解析容器索引
                    if (!containerPart.StartsWith("C"))
                    {
                        AddLog($"  ? 容器标识错误: {containerPart} (应为 C0, C1...)");
                        continue;
                    }

                    int containerIndex = int.Parse(containerPart.Substring(1));

                    // 解析位置 (x,y)
                    posPart = posPart.Trim('(', ')');
                    string[] coords = posPart.Split(',');

                    if (coords.Length != 2)
                    {
                        AddLog($"  ? 位置格式错误: {posPart} (应为 x,y)");
                        continue;
                    }

                    float x = float.Parse(coords[0].Trim());
                    float y = float.Parse(coords[1].Trim());

                    result.Add(new ContainerPositionConfig(containerIndex, new Vector2(x, y)));
                }
                catch (System.Exception e)
                {
                    AddLog($"  ? 解析容器位置失败: {part} - {e.Message}");
                }
            }

            return result;
        }

        /// <summary>
        /// 解析容器锁定配置
        /// 格式: ContainerLock_0, ContainerLock_1, ...
        /// 值格式: "1;Wan1;4" (isLocked;unlockType;unlockCount)
        /// </summary>
        private List<ContainerLockConfig> ParseContainerLockConfigs(Dictionary<string, int> columnMap,
            string[] values, int containerCount)
        {
            List<ContainerLockConfig> result = new List<ContainerLockConfig>();

            for (int i = 0; i < containerCount; i++)
            {
                string columnName = $"ContainerLock_{i}";

                if (columnMap.ContainsKey(columnName))
                {
                    int colIndex = columnMap[columnName];

                    if (colIndex < values.Length && !string.IsNullOrWhiteSpace(values[colIndex]))
                    {
                        string lockData = values[colIndex].Trim();

                        // 解析格式: "1;Wan1;4"
                        string[] parts = lockData.Split(';');

                        if (parts.Length >= 3)
                        {
                            try
                            {
                                bool isLocked = parts[0].Trim() == "1";

                                if (isLocked)
                                {
                                    string unlockTypeStr = parts[1].Trim();
                                    int unlockCount = int.Parse(parts[2].Trim());

                                    // 解析麻将类型
                                    if (System.Enum.TryParse<MahjongType>(unlockTypeStr, out MahjongType unlockType))
                                    {
                                        result.Add(new ContainerLockConfig(i, true, unlockType, unlockCount));
                                        AddLog($"  → 容器{i}锁定: 需要{(unlockCount > 0 ? unlockCount.ToString() : "全部")}{MahjongTypeHelper.GetDisplayName(unlockType)}");
                                    }
                                    else
                                    {
                                        AddLog($"  ? 容器{i}锁定配置错误: 无法解析麻将类型 {unlockTypeStr}");
                                    }
                                }
                            }
                            catch (System.Exception e)
                            {
                                AddLog($"  ? 容器{i}锁定配置解析失败: {lockData} - {e.Message}");
                            }
                        }
                        else if (parts.Length > 0 && parts[0].Trim() == "0")
                        {
                            // 显式未锁定，不添加配置
                        }
                        else
                        {
                            AddLog($"  ? 容器{i}锁定配置格式错误: {lockData} (应为 isLocked;unlockType;unlockCount)");
                        }
                    }
                }
            }

            return result;
        }

        /// <summary>
        /// 解析可视化格式的槽位配置
        /// 格式: Container0_Slot0, Container0_Slot1, ...
        /// </summary>
        private List<SlotConfig> ParseVisualSlots(Dictionary<string, int> columnMap, string[] values,
            int containerCount, int slotsPerContainer)
        {
            List<SlotConfig> result = new List<SlotConfig>();

            // 遍历所有可能的容器和槽位列
            for (int c = 0; c < containerCount; c++)
            {
                for (int s = 0; s < slotsPerContainer; s++)
                {
                    string columnName = $"Container{c}_Slot{s}";

                    if (columnMap.ContainsKey(columnName))
                    {
                        int colIndex = columnMap[columnName];

                        // 检查是否有值
                        if (colIndex < values.Length && !string.IsNullOrWhiteSpace(values[colIndex]))
                        {
                            string tileTypeStr = values[colIndex].Trim();

                            // 解析麻将类型
                            if (System.Enum.TryParse<MahjongType>(tileTypeStr, out MahjongType tileType))
                            {
                                result.Add(new SlotConfig(c, s, tileType, 0));
                            }
                            else
                            {
                                AddLog($"  ? 无法解析麻将类型: {columnName}={tileTypeStr}");
                            }
                        }
                    }
                }
            }

            return result;
        }

        /// <summary>
        /// 解析麻将类型列表字符串
        /// 格式: "Wan1,Wan2,Wan3" 或 "Wan1;Wan2;Wan3"
        /// </summary>
        private List<MahjongType> ParseTileTypesList(string str)
        {
            List<MahjongType> result = new List<MahjongType>();

            if (string.IsNullOrWhiteSpace(str))
                return result;

            // 支持逗号或分号分隔
            char[] separators = new char[] { ',', ';', '|' };
            string[] parts = str.Split(separators, System.StringSplitOptions.RemoveEmptyEntries);

            foreach (string part in parts)
            {
                string trimmed = part.Trim();
                if (System.Enum.TryParse<MahjongType>(trimmed, out MahjongType type))
                {
                    result.Add(type);
                }
                else
                {
                    AddLog($"  ? 无法解析麻将类型: {trimmed}");
                }
            }

            return result;
        }

        /// <summary>
        /// 解析手动槽位配置字符串（旧格式兼容）
        /// 格式: "C0S0=Wan1,C0S1=Wan2,C1S0=Tong1" 
        /// 或分号分隔: "C0S0=Wan1;C0S1=Wan2;C1S0=Tong1"
        /// </summary>
        private List<SlotConfig> ParseManualSlots(string str)
        {
            List<SlotConfig> result = new List<SlotConfig>();

            if (string.IsNullOrWhiteSpace(str))
                return result;

            // 支持逗号或分号分隔
            char[] separators = new char[] { ',', ';', '|' };
            string[] parts = str.Split(separators, System.StringSplitOptions.RemoveEmptyEntries);

            foreach (string part in parts)
            {
                try
                {
                    // 解析格式: C0S0=Wan1
                    string trimmed = part.Trim();

                    if (!trimmed.Contains("="))
                    {
                        AddLog($"  ? 槽位配置格式错误: {trimmed} (应为 C0S0=Wan1)");
                        continue;
                    }

                    string[] kvp = trimmed.Split('=');
                    if (kvp.Length != 2)
                        continue;

                    string posStr = kvp[0].Trim(); // C0S0
                    string typeStr = kvp[1].Trim(); // Wan1

                    // 解析位置: C0S0
                    if (!posStr.StartsWith("C") || !posStr.Contains("S"))
                    {
                        AddLog($"  ? 位置格式错误: {posStr} (应为 C0S0)");
                        continue;
                    }

                    int sIndex = posStr.IndexOf("S");
                    string containerStr = posStr.Substring(1, sIndex - 1); // 0
                    string slotStr = posStr.Substring(sIndex + 1); // 0

                    int containerIndex = int.Parse(containerStr);
                    int slotIndex = int.Parse(slotStr);

                    // 解析麻将类型
                    if (!System.Enum.TryParse<MahjongType>(typeStr, out MahjongType tileType))
                    {
                        AddLog($"  ? 无法解析麻将类型: {typeStr}");
                        continue;
                    }

                    result.Add(new SlotConfig(containerIndex, slotIndex, tileType, 0));
                }
                catch (System.Exception e)
                {
                    AddLog($"  ? 解析槽位配置失败: {part} - {e.Message}");
                }
            }

            return result;
        }

        /// <summary>
        /// 解析CSV行（处理逗号分隔和引号包裹）
        /// </summary>
        private string[] ParseCSVLine(string line)
        {
            List<string> result = new List<string>();
            bool inQuotes = false;
            string currentValue = "";

            for (int i = 0; i < line.Length; i++)
            {
                char c = line[i];

                if (c == '"')
                {
                    inQuotes = !inQuotes;
                }
                else if (c == ',' && !inQuotes)
                {
                    result.Add(currentValue.Trim());
                    currentValue = "";
                }
                else
                {
                    currentValue += c;
                }
            }

            result.Add(currentValue.Trim());
            return result.ToArray();
        }

        /// <summary>
        /// 查找列索引
        /// </summary>
        private int FindColumn(string[] headers, string columnName)
        {
            for (int i = 0; i < headers.Length; i++)
            {
                if (headers[i].Trim().Equals(columnName, System.StringComparison.OrdinalIgnoreCase))
                    return i;
            }
            return -1;
        }

        /// <summary>
        /// 映射所有列
        /// </summary>
        private Dictionary<string, int> MapColumns(string[] headers)
        {
            Dictionary<string, int> map = new Dictionary<string, int>();

            for (int i = 0; i < headers.Length; i++)
            {
                map[headers[i].Trim()] = i;
            }

            return map;
        }

        /// <summary>
        /// 尝试获取值
        /// </summary>
        private bool TryGetValue<T>(Dictionary<string, int> columnMap, string[] values,
            string columnName, out T result)
        {
            result = default(T);

            if (!columnMap.ContainsKey(columnName))
                return false;

            int index = columnMap[columnName];
            if (index >= values.Length || string.IsNullOrWhiteSpace(values[index]))
                return false;

            try
            {
                string value = values[index].Trim();

                if (typeof(T) == typeof(int))
                {
                    result = (T)(object)int.Parse(value);
                }
                else if (typeof(T) == typeof(float))
                {
                    result = (T)(object)float.Parse(value);
                }
                else if (typeof(T) == typeof(bool))
                {
                    result = (T)(object)(value == "1" || value.ToLower() == "true");
                }
                else if (typeof(T) == typeof(string))
                {
                    result = (T)(object)value;
                }

                return true;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// 使用反射设置字段值
        /// </summary>
        private void SetField(object obj, string fieldName, object value)
        {
            var type = obj.GetType();

            // 尝试查找public字段
            var field = type.GetField(fieldName,
                System.Reflection.BindingFlags.Public |
                System.Reflection.BindingFlags.Instance);

            // 如果没找到，尝试查找private字段
            if (field == null)
            {
                field = type.GetField(fieldName,
                    System.Reflection.BindingFlags.NonPublic |
                    System.Reflection.BindingFlags.Instance);
            }

            if (field != null)
            {
                field.SetValue(obj, value);
                AddLog($"    [设置] {fieldName} = {value}");
            }
            else
            {
                AddLog($"    ? 未找到字段: {fieldName}");
            }
        }

        /// <summary>
        /// 加载或创建LevelList
        /// </summary>
        private void LoadOrCreateLevelList()
        {
            levelList = AssetDatabase.LoadAssetAtPath<LevelList>(levelListPath);

            if (levelList == null)
            {
                // 创建新的LevelList
                levelList = ScriptableObject.CreateInstance<LevelList>();

                // 确保目录存在
                string directory = Path.GetDirectoryName(levelListPath);
                if (!Directory.Exists(directory))
                {
                    Directory.CreateDirectory(directory);
                }

                AssetDatabase.CreateAsset(levelList, levelListPath);
                AssetDatabase.SaveAssets();

                AddLog("? 创建新的LevelList资源");
            }
        }

        /// <summary>
        /// 添加日志
        /// </summary>
        private void AddLog(string message)
        {
            importLog += message + "\n";
            scrollPosition = new Vector2(0, float.MaxValue);
            Repaint();
        }

        /// <summary>
        /// 清空日志
        /// </summary>
        private void ClearLog()
        {
            importLog = "";
        }

        /// <summary>
        /// 解析扩展容器位置
        /// 格式: "x;y"
        /// 示例: "8;-2"
        /// </summary>
        private Vector2? ParseExpansionContainerPosition(string posStr)
        {
            if (string.IsNullOrWhiteSpace(posStr))
                return null;

            var parts = posStr.Split(';');
            if (parts.Length != 2)
            {
                AddLog($"  ? 扩展容器位置格式错误: {posStr}，应为 'x;y'");
                return null;
            }

            if (float.TryParse(parts[0].Trim(), out float x) &&
                float.TryParse(parts[1].Trim(), out float y))
            {
                return new Vector2(x, y);
            }
            else
            {
                AddLog($"  ? 扩展容器位置解析失败: {posStr}");
                return null;
            }
        }

        /// <summary>
        /// 直接读取 CSV 并转换为 JSON
        /// </summary>
        private void ExportCsvToJson()
        {
            if (string.IsNullOrEmpty(csvFilePath)) return;

            LevelDataWrapper wrapper = new LevelDataWrapper();
            string[] lines = File.ReadAllLines(csvFilePath, Encoding.UTF8);
            if (lines.Length < 2) return;

            string[] headers = lines[0].Split(',');
            Dictionary<string, int> columnMap = new Dictionary<string, int>();
            for (int i = 0; i < headers.Length; i++)
            {
                string h = headers[i].Trim();
                if (!string.IsNullOrEmpty(h) && !columnMap.ContainsKey(h)) columnMap.Add(h, i);
            }

            string GetVal(string[] row, string colName)
            {
                if (columnMap.TryGetValue(colName, out int idx) && idx < row.Length) return row[idx].Trim();
                return "";
            }

            LevelConfigData currentLevel = null;
            int successCount = 0;

            for (int i = 1; i < lines.Length; i++)
            {
                string[] v = lines[i].Split(',');
                string levelIdxStr = GetVal(v, "LevelIndex");

                // --- 情况 A: 新关卡起始行 (处理配置、坐标、锁定) ---
                if (!string.IsNullOrEmpty(levelIdxStr) && int.TryParse(levelIdxStr, out int lIdx))
                {
                    currentLevel = new LevelConfigData();
                    currentLevel.levelIndex = lIdx;
                    currentLevel.levelName = GetVal(v, "LevelName");
                    currentLevel.containerCount = int.TryParse(GetVal(v, "ContainerCount"), out int cc) ? cc : 5;
                    currentLevel.slotsPerContainer = int.TryParse(GetVal(v, "SlotsPerContainer"), out int sc) ? sc : 4;
                    currentLevel.useRandomPlacement = GetVal(v, "UseRandomPlacement") == "1";
                    currentLevel.useManualContainerPositions = GetVal(v, "UseManualContainerPositions") == "1";
                    currentLevel.tilesPerType = int.TryParse(GetVal(v, "TilesPerType"), out int tpt) ? tpt : 4;

                    currentLevel.manualSlotConfigs = new List<SlotConfig>();
                    currentLevel.containerLockConfigs = new List<ContainerLockConfig>();
                    currentLevel.manualContainerPositions = new List<ContainerPositionConfig>();

                    for (int j = 0; j <= 13; j++)
                    {
                        // 1. 解析首行预留坐标 (x;y)
                        string posStr = GetVal(v, $"Container_{j}");
                        if (!string.IsNullOrEmpty(posStr) && posStr.Contains(";"))
                        {
                            var pParts = posStr.Split(';');
                            if (float.TryParse(pParts[0], out float px) && float.TryParse(pParts[1], out float py))
                            {
                                currentLevel.manualContainerPositions.Add(new ContainerPositionConfig(j, new Vector2(px, py)));
                            }
                        }

                        // 2. 解析锁定信息 (1;Jian_Fa;0)
                        string lockStr = GetVal(v, $"ContainerLock_{j}");
                        if (!string.IsNullOrEmpty(lockStr) && lockStr != "none")
                        {
                            var lParts = lockStr.Split(';');
                            if (lParts.Length >= 2)
                            {
                                bool isLocked = lParts[0] == "1";
                                Enum.TryParse(lParts[1], out MahjongType lt);
                                // 如果第3位是0或空，默认需要该类型所有麻将(通常为4或tilesPerType)
                                int lCount = (lParts.Length > 2 && int.TryParse(lParts[2], out int lc) && lc > 0) ? lc : 0;
                                currentLevel.containerLockConfigs.Add(new ContainerLockConfig(j, isLocked, lt, lCount));
                            }
                        }
                    }
                    wrapper.allLevels.Add(currentLevel);
                    successCount++;
                }
                // --- 情况 B: 后续数据行 (解析麻将块 Type;Hidden) ---
                else if (currentLevel != null)
                {
                    for (int j = 0; j <= 13; j++)
                    {
                        string content = GetVal(v, $"Container_{j}");
                        if (!string.IsNullOrEmpty(content) && content.ToLower() != "none")
                        {
                            // 解析 Jian_Bai;1 格式
                            string mTypeName = content;
                            int isHidden = 0;
                            if (content.Contains(";"))
                            {
                                var mParts = content.Split(';');
                                mTypeName = mParts[0];
                                int.TryParse(mParts[1], out isHidden);
                            }

                            if (Enum.TryParse(mTypeName, out MahjongType mType))
                            {
                                int sIdx = currentLevel.manualSlotConfigs.Count(s => s.containerIndex == j);
                                currentLevel.manualSlotConfigs.Add(new SlotConfig(j, sIdx, mType, isHidden));
                            }
                        }
                    }
                }
            }

            File.WriteAllText(Path.Combine(jsonOutputFolder, jsonFileName), JsonUtility.ToJson(wrapper, true));
            AssetDatabase.Refresh();
            EditorUtility.DisplayDialog("导出结果", $"成功处理 {successCount} 关，已包含坐标、隐藏和锁定深度数据", "确定");
        }
    }
}
#endif