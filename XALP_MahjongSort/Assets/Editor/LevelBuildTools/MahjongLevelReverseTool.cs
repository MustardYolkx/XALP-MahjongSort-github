using UnityEngine;
using UnityEditor;
using System.Collections.Generic;
using System.Linq;

public class MahjongLevelReverseTool : EditorWindow
{
    [System.Serializable]
    public class ContainerState
    {
        public List<MahjongType> Tiles = new List<MahjongType>();
        public int Capacity = 4;
        public ContainerState Clone() => new ContainerState { Tiles = new List<MahjongType>(this.Tiles), Capacity = this.Capacity };
        public bool IsEmpty => Tiles.Count == 0;
        public MahjongType TopType => Tiles.Count > 0 ? Tiles[Tiles.Count - 1] : MahjongType.None;

        // 获取顶部连续同色块的数量
        public int GetTopSameCount()
        {
            if (Tiles.Count == 0) return 0;
            int count = 1;
            MahjongType top = Tiles[Tiles.Count - 1];
            for (int i = Tiles.Count - 2; i >= 0; i--)
            {
                if (Tiles[i] == top) count++;
                else break;
            }
            return count;
        }
    }

    private List<ContainerState> _containers = new List<ContainerState>();
    private Stack<List<ContainerState>> _undoStack = new Stack<List<ContainerState>>();

    // 配置参数
    private int _containerCount = 6;
    private int _slotCapacity = 4;
    private int _emptyKeep = 2;
    private int _autoSteps = 50;

    // 麻将种类池
    private List<MahjongType> _selectedTypes = new List<MahjongType> {
        MahjongType.Wan1, MahjongType.Wan2, MahjongType.Tong1, MahjongType.Tiao1
    };

    private int _srcIdx = -1;
    private string _log = "V13 严格逻辑版：拿起必须整层，放下必须全额。";

    [MenuItem("Tools/MahjongSort2D/Level Reverse Tool V13")]
    public static void ShowWindow() => GetWindow<MahjongLevelReverseTool>("逆向编辑器 V13");

    private void OnGUI()
    {
        // 1. 参数配置区
        using (new EditorGUILayout.VerticalScope(EditorStyles.helpBox))
        {
            GUILayout.Label("1. 基础配置", EditorStyles.boldLabel);
            _containerCount = EditorGUILayout.IntField("容器总数", _containerCount);
            _emptyKeep = EditorGUILayout.IntField("预留空桶", _emptyKeep);
            _slotCapacity = EditorGUILayout.IntField("桶容量", _slotCapacity);

            GUILayout.Space(5);
            GUILayout.Label("2. 配置本关麻将种类 (非空桶数需与之匹配)", EditorStyles.boldLabel);
            for (int i = 0; i < _selectedTypes.Count; i++)
            {
                using (new EditorGUILayout.HorizontalScope())
                {
                    _selectedTypes[i] = (MahjongType)EditorGUILayout.EnumPopup($"种类 {i + 1}", _selectedTypes[i]);
                    if (GUILayout.Button("X", GUILayout.Width(20))) { _selectedTypes.RemoveAt(i); break; }
                }
            }
            if (GUILayout.Button("+ 添加麻将种类")) _selectedTypes.Add(MahjongType.None);
        }

        // 2. 控制指令区
        using (new EditorGUILayout.VerticalScope(EditorStyles.helpBox))
        {
            GUILayout.Label("3. 逆向操作", EditorStyles.boldLabel);
            using (new EditorGUILayout.HorizontalScope())
            {
                if (GUILayout.Button("重置 (碎片化填充)")) ResetToChaos();
                _autoSteps = EditorGUILayout.IntField(_autoSteps, GUILayout.Width(50));
                if (GUILayout.Button("自动打乱")) PerformStrictShuffle(_autoSteps);
            }
            using (new EditorGUILayout.HorizontalScope())
            {
                if (GUILayout.Button("随机一步")) PerformSingleRandomMove();
                if (GUILayout.Button("撤回")) Undo();
            }
        }

        EditorGUILayout.HelpBox(_log, MessageType.Info);

        DrawContainers();

        GUILayout.FlexibleSpace();
        if (GUILayout.Button("导出当前布局为 SO 关卡", GUILayout.Height(35))) SaveToSO();
    }

    private void DrawContainers()
    {
        int cols = Mathf.Max(1, Mathf.FloorToInt(position.width / 130));
        for (int i = 0; i < _containers.Count; i += cols)
        {
            using (new EditorGUILayout.HorizontalScope())
            {
                for (int j = i; j < i + cols && j < _containers.Count; j++)
                {
                    var c = _containers[j];
                    if (_srcIdx == j) GUI.backgroundColor = Color.cyan;
                    using (new EditorGUILayout.VerticalScope(GUI.skin.box, GUILayout.Width(120)))
                    {
                        if (GUILayout.Button($"ID: {j}", EditorStyles.miniButton)) OnContainerClick(j);
                        for (int k = _slotCapacity - 1; k >= 0; k--)
                        {
                            Rect r = EditorGUILayout.GetControlRect(GUILayout.Height(20));
                            if (k < c.Tiles.Count)
                            {
                                EditorGUI.DrawRect(r, GetColor(c.Tiles[k]));
                                var style = new GUIStyle(EditorStyles.miniBoldLabel) { alignment = TextAnchor.MiddleCenter };
                                EditorGUI.LabelField(r, MahjongTypeHelper.GetDisplayName(c.Tiles[k]), style);
                            }
                            else EditorGUI.DrawRect(r, new Color(0, 0, 0, 0.1f));
                        }
                    }
                    GUI.backgroundColor = Color.white;
                }
            }
        }
    }

    // --- 核心逻辑 ---

    private void ResetToChaos()
    {
        _undoStack.Clear(); _containers.Clear();
        int activeCount = _containerCount - _emptyKeep;

        // 1. 收集所有需要的麻将
        List<MahjongType> allTiles = new List<MahjongType>();
        for (int i = 0; i < activeCount; i++)
        {
            MahjongType t = _selectedTypes[i % _selectedTypes.Count];
            for (int j = 0; j < _slotCapacity; j++) allTiles.Add(t);
        }

        // 2. 随机打乱麻将顺序 (Fisher-Yates)
        for (int i = allTiles.Count - 1; i > 0; i--)
        {
            int r = Random.Range(0, i + 1);
            MahjongType tmp = allTiles[i]; allTiles[i] = allTiles[r]; allTiles[r] = tmp;
        }

        // 3. 填入容器（这里是直接填入，虽然不符合逆向过程，但作为“打乱起点”是 OK 的）
        // 如果想 100% 保证可解，建议先 ResetToSorted 再执行“自动打乱”
        int tileIdx = 0;
        for (int i = 0; i < _containerCount; i++)
        {
            var c = new ContainerState { Capacity = _slotCapacity };
            if (i < activeCount)
            {
                for (int j = 0; j < _slotCapacity && tileIdx < allTiles.Count; j++)
                    c.Tiles.Add(allTiles[tileIdx++]);
            }
            _containers.Add(c);
        }
        _log = "已完成碎片化初始化。注意：手动分配的乱序不一定有解，建议从重置后开始“自动打乱”。";
    }

    private void PerformStrictShuffle(int steps)
    {
        AddUndo();
        int actual = 0;
        for (int i = 0; i < steps; i++) if (DoStrictMove()) actual++;
        _log = $"严格逆向打乱完成：执行了 {actual} 步。";
        Repaint();
    }

    private void PerformSingleRandomMove()
    {
        AddUndo();
        if (DoStrictMove()) _log = "执行了一步合法的严格逆向移动。";
        else _log = "当前无可进行的合法逆向移动。";
        Repaint();
    }

    private bool DoStrictMove()
    {
        // 1. 扫描所有合法的严格逆向移动
        // 规则：必须搬走源容器顶部“所有”同色块，且目标容器放得下
        var moves = new List<(int f, int t, int c)>();
        for (int i = 0; i < _containers.Count; i++)
        {
            if (_containers[i].IsEmpty) continue;
            int countToMove = _containers[i].GetTopSameCount();

            for (int j = 0; j < _containers.Count; j++)
            {
                if (i == j) continue;
                int space = _containers[j].Capacity - _containers[j].Tiles.Count;
                if (space >= countToMove) moves.Add((i, j, countToMove));
            }
        }

        if (moves.Count == 0) return false;

        var m = moves[Random.Range(0, moves.Count)];
        ExecuteMove(m.f, m.t, m.c);
        return true;
    }

    private void ExecuteMove(int f, int t, int c)
    {
        MahjongType type = _containers[f].TopType;
        for (int i = 0; i < c; i++)
        {
            _containers[f].Tiles.RemoveAt(_containers[f].Tiles.Count - 1);
            _containers[t].Tiles.Add(type);
        }
    }

    private void OnContainerClick(int idx)
    {
        if (_srcIdx == -1) { if (!_containers[idx].IsEmpty) _srcIdx = idx; }
        else if (_srcIdx == idx) _srcIdx = -1;
        else
        {
            // 手动操作也必须遵循严格规则：必须搬走所有同色
            int count = _containers[_srcIdx].GetTopSameCount();
            int space = _containers[idx].Capacity - _containers[idx].Tiles.Count;
            if (space >= count)
            {
                AddUndo();
                ExecuteMove(_srcIdx, idx, count);
                _srcIdx = -1;
            }
            else
            {
                _srcIdx = idx; // 切换源容器
                _log = "<color=orange>空间不足，无法搬运整组同色块！</color>";
            }
        }
    }

    private Color GetColor(MahjongType t) { int v = (int)t; if (v >= 30) return new Color(0.7f, 1f, 0.7f); if (v >= 20) return new Color(0.7f, 0.85f, 1f); return new Color(1f, 0.75f, 0.75f); }
    private void AddUndo() => _undoStack.Push(_containers.Select(c => c.Clone()).ToList());
    private void Undo() { if (_undoStack.Count > 0) _containers = _undoStack.Pop(); Repaint(); }

    private void SaveToSO()
    {
        LevelConfig config = CreateInstance<LevelConfig>();
        config.containerCount = _containerCount;
        config.slotsPerContainer = _slotCapacity;
        config.manualSlotConfigs = new List<SlotConfig>();
        for (int i = 0; i < _containers.Count; i++)
            for (int j = 0; j < _containers[i].Tiles.Count; j++)
                config.manualSlotConfigs.Add(new SlotConfig(i, j, _containers[i].Tiles[j]));
        AssetDatabase.CreateAsset(config, AssetDatabase.GenerateUniqueAssetPath("Assets/Resources/SO/Levels/StrictLevel.asset"));
        AssetDatabase.SaveAssets();
        EditorUtility.DisplayDialog("成功", "关卡已导出至 Assets/Resources/SO/Levels/", "OK");
    }
}