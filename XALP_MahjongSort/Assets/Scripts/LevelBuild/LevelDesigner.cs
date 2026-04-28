using System.Collections.Generic;
using UnityEngine;
using System.Linq;

namespace MahjongSortGame2D
{
    /// <summary>
    /// 关卡设计器 - 逆向打乱系统
    /// 从整齐排列的初始状态，通过逆向移动打乱成可玩关卡
    /// </summary>
    public class LevelDesigner : MonoBehaviour
    {
        [Header("关卡配置")]
        [SerializeField] private int containerCount = 5;
        [SerializeField] private int containerCapacity = 4;
        [SerializeField] private int tileTypeCount = 3; // 麻将类型数量
        [SerializeField]
        private List<MahjongType> availableTypes = new List<MahjongType>
        {
            MahjongType.Wan1,
            MahjongType.Wan2,
            MahjongType.Wan3
        };

        [Header("打乱设置")]
        [SerializeField] private int shuffleSteps = 20; // 打乱步数
        [SerializeField] private bool enableDebugLog = true;

        // 容器状态（使用Stack模拟容器，底部在索引0）
        private List<List<MahjongType>> containers;

        // 打乱历史（用于调试和撤回）
        private List<ShuffleMove> moveHistory = new List<ShuffleMove>();

        /// <summary>
        /// 打乱移动记录
        /// </summary>
        [System.Serializable]
        public class ShuffleMove
        {
            public int fromContainer;
            public int toContainer;
            public MahjongType tileType;
            public int count;

            public ShuffleMove(int from, int to, MahjongType type, int cnt)
            {
                fromContainer = from;
                toContainer = to;
                tileType = type;
                count = cnt;
            }

            public override string ToString()
            {
                return $"移动 {count}个{tileType} 从容器{fromContainer} → 容器{toContainer}";
            }
        }

        private void Start()
        {
            // 测试用
            InitializeOrderedState();
            PrintContainerState("初始状态");
        }

        /// <summary>
        /// 初始化为整齐排列的状态
        /// </summary>
        public void InitializeOrderedState()
        {
            containers = new List<List<MahjongType>>();

            // 计算每种类型需要多少个麻将
            int emptyContainers = containerCount - tileTypeCount;
            int tilesPerType = containerCapacity;

            if (enableDebugLog)
            {
                Debug.Log($"[关卡设计器] 初始化状态:");
                Debug.Log($"  容器数: {containerCount}");
                Debug.Log($"  容量: {containerCapacity}");
                Debug.Log($"  类型数: {tileTypeCount}");
                Debug.Log($"  空容器数: {emptyContainers}");
            }

            // 创建容器
            for (int i = 0; i < containerCount; i++)
            {
                containers.Add(new List<MahjongType>());
            }

            // 前N个容器装满不同类型的麻将
            for (int i = 0; i < tileTypeCount; i++)
            {
                MahjongType type = availableTypes[i % availableTypes.Count];
                for (int j = 0; j < tilesPerType; j++)
                {
                    containers[i].Add(type);
                }
            }

            // 剩余容器保持空
            moveHistory.Clear();
        }

        /// <summary>
        /// 自动打乱指定步数
        /// </summary>
        public bool AutoShuffle(int steps)
        {
            if (enableDebugLog)
                Debug.Log($"[关卡设计器] 开始自动打乱 {steps} 步");

            int successCount = 0;
            int attemptCount = 0;
            int maxAttempts = steps * 10; // 防止死循环

            while (successCount < steps && attemptCount < maxAttempts)
            {
                attemptCount++;

                if (TryRandomMove())
                {
                    successCount++;
                    if (enableDebugLog && successCount % 5 == 0)
                        Debug.Log($"[关卡设计器] 已完成 {successCount}/{steps} 步");
                }
            }

            if (successCount < steps)
            {
                Debug.LogWarning($"[关卡设计器] 只完成了 {successCount}/{steps} 步（尝试了{attemptCount}次）");
                return false;
            }

            if (enableDebugLog)
            {
                Debug.Log($"[关卡设计器] 打乱完成！共 {successCount} 步，尝试 {attemptCount} 次");
                PrintContainerState("打乱后状态");
            }

            return true;
        }

        /// <summary>
        /// 尝试一次随机移动
        /// </summary>
        private bool TryRandomMove()
        {
            // 获取所有可能的移动
            List<PossibleMove> possibleMoves = GetAllPossibleMoves();

            if (possibleMoves.Count == 0)
                return false;

            // 随机选择一个移动
            PossibleMove move = possibleMoves[Random.Range(0, possibleMoves.Count)];

            // 执行移动
            ExecuteMove(move.fromContainer, move.toContainer, move.count);

            return true;
        }

        /// <summary>
        /// 可能的移动
        /// </summary>
        private class PossibleMove
        {
            public int fromContainer;
            public int toContainer;
            public MahjongType tileType;
            public int count;

            public PossibleMove(int from, int to, MahjongType type, int cnt)
            {
                fromContainer = from;
                toContainer = to;
                tileType = type;
                count = cnt;
            }
        }

        /// <summary>
        /// 获取所有可能的合法移动
        /// </summary>
        private List<PossibleMove> GetAllPossibleMoves()
        {
            List<PossibleMove> moves = new List<PossibleMove>();

            // 遍历所有源容器
            for (int from = 0; from < containers.Count; from++)
            {
                if (containers[from].Count == 0)
                    continue; // 空容器不能作为源

                // 获取顶部连续的同类麻将
                MahjongType topType = GetTopTileType(from);
                int topCount = GetTopSameTypeCount(from);

                // 尝试移动1到topCount个麻将
                for (int count = 1; count <= topCount; count++)
                {
                    // 遍历所有目标容器
                    for (int to = 0; to < containers.Count; to++)
                    {
                        if (from == to)
                            continue;

                        // 检查是否可以移动
                        if (CanMoveReverse(from, to, count))
                        {
                            moves.Add(new PossibleMove(from, to, topType, count));
                        }
                    }
                }
            }

            return moves;
        }

        /// <summary>
        /// 检查逆向移动是否合法
        /// </summary>
        private bool CanMoveReverse(int fromIndex, int toIndex, int count)
        {
            var fromContainer = containers[fromIndex];
            var toContainer = containers[toIndex];

            // 1. 源容器必须有足够的麻将
            if (fromContainer.Count < count)
                return false;

            // 2. 目标容器必须有足够空间
            if (toContainer.Count + count > containerCapacity)
                return false;

            // 3. 获取要移动的麻将类型（顶部）
            MahjongType moveType = fromContainer[fromContainer.Count - 1];

            // 4. 检查源容器顶部count个是否同类型
            for (int i = fromContainer.Count - count; i < fromContainer.Count; i++)
            {
                if (fromContainer[i] != moveType)
                    return false;
            }

            // 5. 目标容器检查：只需要有空间即可（逆向不限制放置类型）
            // 逆向打乱时可以放到任意类型上，正向游戏时玩家会受规则限制

            // 6. 核心：检查移动后源容器的合法性
            // 移动后，源容器剩余部分的顶部必须是同类型或变为空
            int remainingCount = fromContainer.Count - count;

            if (remainingCount == 0)
            {
                // 搬空了，合法
                return true;
            }

            // 检查剩余部分的新顶部
            MahjongType newTopType = fromContainer[remainingCount - 1];

            // 新顶部必须与搬走的类型相同
            if (newTopType != moveType)
            {
                // 暴露了不同类型，不合法
                return false;
            }

            return true;
        }

        /// <summary>
        /// 执行移动
        /// </summary>
        public void ExecuteMove(int fromIndex, int toIndex, int count)
        {
            if (!CanMoveReverse(fromIndex, toIndex, count))
            {
                Debug.LogError($"[关卡设计器] 非法移动: 从{fromIndex}到{toIndex}移动{count}个");
                return;
            }

            var fromContainer = containers[fromIndex];
            var toContainer = containers[toIndex];

            // 获取要移动的麻将类型
            MahjongType tileType = fromContainer[fromContainer.Count - 1];

            // 移动麻将
            for (int i = 0; i < count; i++)
            {
                MahjongType tile = fromContainer[fromContainer.Count - 1];
                fromContainer.RemoveAt(fromContainer.Count - 1);
                toContainer.Add(tile);
            }

            // 记录移动历史
            ShuffleMove move = new ShuffleMove(fromIndex, toIndex, tileType, count);
            moveHistory.Add(move);

            if (enableDebugLog)
                Debug.Log($"[关卡设计器] {move}");
        }

        /// <summary>
        /// 手动移动（供UI调用）
        /// </summary>
        public bool ManualMove(int fromIndex, int toIndex, int count)
        {
            if (CanMoveReverse(fromIndex, toIndex, count))
            {
                ExecuteMove(fromIndex, toIndex, count);
                return true;
            }

            Debug.LogWarning($"[关卡设计器] 移动不合法");
            return false;
        }

        /// <summary>
        /// 撤回上一步
        /// </summary>
        public bool UndoLastMove()
        {
            if (moveHistory.Count == 0)
                return false;

            ShuffleMove lastMove = moveHistory[moveHistory.Count - 1];
            moveHistory.RemoveAt(moveHistory.Count - 1);

            // 反向执行移动
            var fromContainer = containers[lastMove.toContainer];
            var toContainer = containers[lastMove.fromContainer];

            for (int i = 0; i < lastMove.count; i++)
            {
                MahjongType tile = fromContainer[fromContainer.Count - 1];
                fromContainer.RemoveAt(fromContainer.Count - 1);
                toContainer.Add(tile);
            }

            if (enableDebugLog)
                Debug.Log($"[关卡设计器] 撤回: {lastMove}");

            return true;
        }

        /// <summary>
        /// 获取顶部麻将类型
        /// </summary>
        private MahjongType GetTopTileType(int containerIndex)
        {
            var container = containers[containerIndex];
            if (container.Count == 0)
                return MahjongType.None;

            return container[container.Count - 1];
        }

        /// <summary>
        /// 获取顶部连续相同类型的数量
        /// </summary>
        private int GetTopSameTypeCount(int containerIndex)
        {
            var container = containers[containerIndex];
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

        /// <summary>
        /// 打印容器状态（调试用）
        /// </summary>
        public void PrintContainerState(string title = "")
        {
            if (!string.IsNullOrEmpty(title))
                Debug.Log($"===== {title} =====");

            for (int i = 0; i < containers.Count; i++)
            {
                string content = string.Join(", ", containers[i]);
                Debug.Log($"容器{i}: [{content}] ({containers[i].Count}/{containerCapacity})");
            }

            Debug.Log($"移动历史: {moveHistory.Count} 步");
        }

        /// <summary>
        /// 获取容器状态（供UI显示）
        /// </summary>
        public List<List<MahjongType>> GetContainerStates()
        {
            // 返回深拷贝
            return containers.Select(c => new List<MahjongType>(c)).ToList();
        }

        /// <summary>
        /// 获取移动历史
        /// </summary>
        public List<ShuffleMove> GetMoveHistory()
        {
            return new List<ShuffleMove>(moveHistory);
        }

        /// <summary>
        /// 导出为LevelConfig
        /// </summary>
        public LevelConfig ExportToLevelConfig()
        {
            // TODO: 实现导出逻辑
            Debug.Log("[关卡设计器] 导出功能待实现");
            return null;
        }

        // ===== Inspector测试按钮 =====
        [ContextMenu("初始化整齐状态")]
        private void TestInitialize()
        {
            InitializeOrderedState();
            PrintContainerState("初始状态");
        }

        [ContextMenu("自动打乱")]
        private void TestAutoShuffle()
        {
            AutoShuffle(shuffleSteps);
        }

        [ContextMenu("打印当前状态")]
        private void TestPrintState()
        {
            PrintContainerState("当前状态");
        }

        [ContextMenu("撤回上一步")]
        private void TestUndo()
        {
            UndoLastMove();
            PrintContainerState("撤回后");
        }
    }
}