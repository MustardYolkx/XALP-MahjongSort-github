using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace MahjongSortGame2D
{
    /// <summary>
    /// 关卡设计器核心逻辑（纯C#类，供编辑器使用）
    /// </summary>
    public class LevelDesignerCore
    {
        // 配置
        private int containerCount;
        private int containerCapacity;
        private int tileTypeCount;
        private List<MahjongType> availableTypes;

        // 容器状态
        private List<List<MahjongType>> containers;

        // 移动历史
        private List<ShuffleMove> moveHistory = new List<ShuffleMove>();
        // 新增：用于追踪动态保底的私有变量
        private List<int> currentSafetyIndices = new List<int>();
        private int safetyWindowCounter = 0;
        public int safetyWindowT = 5; // 定义 t 的大小，例如 5 步换一次
        /// <summary>
        /// 打乱移动记录
        /// </summary>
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

        /// <summary>
        /// 初始化
        /// </summary>
        public void Initialize(int contCount, int capacity, int typeCount, List<MahjongType> types)
        {
            containerCount = contCount;
            containerCapacity = capacity;
            tileTypeCount = typeCount;
            availableTypes = new List<MahjongType>(types);

            InitializeOrderedState();
        }

        /// <summary>
        /// 初始化为整齐排列状态
        /// </summary>
        private void InitializeOrderedState()
        {
            containers = new List<List<MahjongType>>();

            // 创建容器
            for (int i = 0; i < containerCount; i++)
            {
                containers.Add(new List<MahjongType>());
            }

            // 前N个容器装满不同类型
            for (int i = 0; i < tileTypeCount; i++)
            {
                MahjongType type = availableTypes[i % availableTypes.Count];
                for (int j = 0; j < containerCapacity; j++)
                {
                    containers[i].Add(type);
                }
            }

            moveHistory.Clear();
        }
        #region Shuffle Progress
        /// <summary>
        /// 自动打乱
        /// </summary>
        public bool AutoShuffle(int steps)
        {
            int successCount = 0;
            int attemptCount = 0;
            int maxAttempts = steps * 10;

            while (successCount < steps && attemptCount < maxAttempts)
            {
                attemptCount++;

                if (TryRandomMove())
                {
                    successCount++;
                }
            }

            return successCount >= steps;
        }

        /// <summary>
        /// 尝试随机移动
        /// </summary>
        private bool TryRandomMove()
        {
            List<PossibleMove> possibleMoves = GetAllPossibleMoves();

            if (possibleMoves.Count == 0)
                return false;

            PossibleMove move = possibleMoves[Random.Range(0, possibleMoves.Count)];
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

            for (int from = 0; from < containers.Count; from++)
            {
                if (containers[from].Count == 0)
                    continue;

                MahjongType topType = GetTopTileType(from);
                int topCount = GetTopSameTypeCount(from);

                for (int count = 1; count <= topCount; count++)
                {
                    for (int to = 0; to < containers.Count; to++)
                    {
                        if (from == to)
                            continue;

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

            // 3. 获取要移动的麻将类型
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
            int remainingCount = fromContainer.Count - count;

            if (remainingCount == 0)
            {
                // 搬空了，合法
                return true;
            }

            // 检查剩余部分的新顶部
            MahjongType newTopType = fromContainer[remainingCount - 1];

            // 新顶部必须与搬走的类型相同
            return newTopType == moveType;
        }
        #endregion

        #region Upadate Shuffle
        public bool EntropyShuffle(int n, int length, int k, int w, List<MahjongType> selectedTypes)
        {
            this.containerCount = n;
            this.containerCapacity = length;
            this.availableTypes = selectedTypes;

            // 初始化容器
            containers = new List<List<MahjongType>>();
            for (int i = 0; i < n; i++)
            {
                containers.Add(new List<MahjongType>());
                if (i < k)
                {
                    for (int j = 0; j < length; j++)
                        containers[i].Add(selectedTypes[i % selectedTypes.Count]);
                }
            }
            moveHistory.Clear();

            int targetToClear = (n - k) * length;
            int maxSteps = targetToClear + (w * 20);
            int currentStep = 0;
            int requiredSafetyCount = n - k;

            // 重置动态保底状态
            currentSafetyIndices.Clear();
            safetyWindowCounter = 0;

            while (currentStep < maxSteps && !IsGoalReached(n - k))
            {
                currentStep++;
                bool moved = false;

                // 1. 维护动态保底清单
                UpdateSafetyPool(n, requiredSafetyCount, false);

                // 2. 角色分配
                // 真正的保底：被选中的那 n-k 个
                List<int> safetyIndices = currentSafetyIndices;
                // 非保底：除了保底以外的所有容器（即使它是纯色的，现在也可以大块动）
                List<int> nonSafetyIndices = Enumerable.Range(0, n)
                    .Where(idx => !safetyIndices.Contains(idx)).ToList();

                // --- 策略 A: 非保底容器尝试大块移动 (length-1 -> 2) ---
                for (int amt = length - 1; amt >= 2; amt--)
                {
                    if (TryExecuteBatchMove(nonSafetyIndices, amt, requiredSafetyCount))
                    {
                        moved = true;
                        break;
                    }
                }

                // --- 策略 B: 若 A 失败，尝试保底容器移动 1 个 (或非保底移动 1 个) ---
                if (!moved)
                {
                    // 优先让非保底动 1 个
                    if (TryExecuteBatchMove(nonSafetyIndices, 1, requiredSafetyCount)) moved = true;
                    // 最后才动保底容器的 1 个
                    else if (TryExecuteBatchMove(safetyIndices, 1, requiredSafetyCount)) moved = true;
                }

                // --- 策略 C: 若依然死路，强制重刷保底清单再试一次 ---
                if (!moved)
                {
                    UpdateSafetyPool(n, requiredSafetyCount, true); // 强制重刷
                    // 重刷后再次尝试 B 策略
                    if (TryExecuteBatchMove(nonSafetyIndices, 1, requiredSafetyCount)) moved = true;
                    else if (TryExecuteBatchMove(safetyIndices, 1, requiredSafetyCount)) moved = true;
                }

                // --- 策略 D: 覆盖规则 8 ---
                if (!moved)
                {
                    moved = TryMoveWithRule8Override(n, requiredSafetyCount);
                }

                if (!moved) break;

                // 步数窗口处理
                safetyWindowCounter++;
                if (safetyWindowCounter >= safetyWindowT)
                {
                    safetyWindowCounter = 0;
                    currentSafetyIndices.Clear(); // 下一步会触发重新选择
                }
            }
            return IsGoalReached(n - k);
        }

        /// <summary>
        /// 更新保底池：从安全容器中随机选 n-k 个
        /// </summary>
        private void UpdateSafetyPool(int totalN, int requiredCount, bool forceRefresh)
        {
            if (!forceRefresh && currentSafetyIndices.Count == requiredCount)
            {
                // 检查当前的保底池是否依然“安全”（即依然是纯色或空）
                // 如果在 T 步内某个保底容器变杂了，也必须重刷
                bool allStillPure = true;
                List<int> nowPure = GetPureContainerIndices();
                foreach (int idx in currentSafetyIndices)
                {
                    if (!nowPure.Contains(idx)) { allStillPure = false; break; }
                }
                if (allStillPure) return;
            }

            // 获取所有当前合法的安全容器
            List<int> validPure = GetPureContainerIndices();

            if (validPure.Count >= requiredCount)
            {
                // 从所有安全的容器中随机抽取 n-k 个
                currentSafetyIndices = validPure.OrderBy(_ => Random.value).Take(requiredCount).ToList();
            }
            else
            {
                // 如果场上纯色桶不足，则全选（这种情况理论上被 PredictSafety 拦截，不应出现）
                currentSafetyIndices = validPure;
            }
        }

        private bool TryExecuteBatchMove(List<int> sources, int count, int requiredSafety)
        {
            var randomSources = sources.Where(s => containers[s].Count > 0).OrderBy(_ => Random.value).ToList();

            foreach (int from in randomSources)
            {
                if (GetTopSameTypeCountInternal(from) < count) continue;
                if (!CanMoveStrict(from, count)) continue;

                var targets = Enumerable.Range(0, containerCount)
                    .Where(to => to != from && CanInsertStrict(to, count, 0))
                    .OrderByDescending(to => GetMoveScore(from, to))
                    .ToList();

                foreach (int to in targets)
                {
                    if (PredictSafety(from, to, count, requiredSafety))
                    {
                        ExecuteMove(from, to, count);
                        return true;
                    }
                }
            }
            return false;
        }
        // --- 核心支撑方法 ---

        
        private bool TryMoveWithRule8Override(int totalN, int requiredSafety)
        {
            // 按照 s 越小（length-s越大）越优先的原则尝试
            for (int s = 1; s <= containerCapacity - 2; s++)
            {
                for (int from = 0; from < totalN; from++)
                {
                    if (containers[from].Count == 0 || !CanMoveStrict(from, 1)) continue;

                    for (int to = 0; to < totalN; to++)
                    {
                        if (from == to || containers[to].Count + 1 > containerCapacity) continue;

                        // 覆盖规则：允许移入到顶部有 s 个相同数字的容器（即使异色）
                        if (GetTopSameTypeCount(to) == s)
                        {
                            if (PredictSafety(from, to, 1, requiredSafety))
                            {
                                ExecuteMove(from, to, 1);
                                return true;
                            }
                        }
                    }
                }
            }
            return false;
        }

        // --- 校验与状态判定方法 ---

        private List<int> GetPureContainerIndices()
        {
            List<int> indices = new List<int>();
            for (int i = 0; i < containers.Count; i++)
            {
                if (containers[i].Count == 0) { indices.Add(i); continue; }
                MahjongType first = containers[i][0];
                if (containers[i].All(t => t == first)) indices.Add(i);
            }
            return indices;
        }

        private bool PredictSafety(int from, int to, int count, int requiredSafety)
        {
            var fromOriginal = new List<MahjongType>(containers[from]);
            var toOriginal = new List<MahjongType>(containers[to]);

            MahjongType type = containers[from].Last();
            for (int i = 0; i < count; i++)
            {
                containers[from].RemoveAt(containers[from].Count - 1);
                containers[to].Add(type);
            }

            bool isSafe = GetPureContainerIndices().Count >= requiredSafety;

            containers[from] = fromOriginal;
            containers[to] = toOriginal;
            return isSafe;
        }

        private bool CanMoveStrict(int from, int count)
        {
            var stack = containers[from];
            if (stack.Count < count) return false;
            MahjongType type = stack.Last();
            for (int i = 0; i < count; i++)
                if (stack[stack.Count - 1 - i] != type) return false;

            int remaining = stack.Count - count;
            return remaining == 0 || stack[remaining - 1] == type;
        }

        private bool CanInsertStrict(int to, int count, int unused)
        {
            var target = containers[to];
            if (target.Count + count > containerCapacity) return false;

            // 基础规则8.1：底层3个相同绝对禁止
            if (target.Count >= 3 && target[0] == target[1] && target[1] == target[2]) return false;

            return true;
        }

        private int GetMoveScore(int from, int to)
        {
            var stack = containers[to];
            MahjongType moveType = containers[from].Last();
            int score = 0;

            if (stack.Count == 0) score += 100;
            else if (stack.Last() != moveType) score += 200;

            // 规则8.3：优先无相邻重复
            if (!HasAdjacentIdentical(stack)) score += 1000;
            // 规则8.2：底层堆叠扣分
            if (stack.Count >= 2 && stack[0] == stack[1]) score -= 500;

            return score;
        }

        private bool HasAdjacentIdentical(List<MahjongType> stack)
        {
            if (stack.Count < 2) return false;
            for (int i = 0; i < stack.Count - 1; i++)
                if (stack[i] == stack[i + 1]) return true;
            return false;
        }

        private bool IsGoalReached(int requiredEmpty)
        {
            int emptyCount = 0;
            for (int i = 0; i < requiredEmpty; i++)
                if (containers[i].Count == 0) emptyCount++;
            return emptyCount >= requiredEmpty;
        }
        /// <summary>
        /// 内部辅助：获取指定容器顶部相同且相邻的数字数量
        /// </summary>
        /// <param name="idx">容器索引</param>
        /// <returns>连续相同数字的数量</returns>
        private int GetTopSameTypeCountInternal(int idx)
        {
            var stack = containers[idx];
            if (stack == null || stack.Count == 0) return 0;

            MahjongType topType = stack[stack.Count - 1];
            int count = 0;

            // 从顶部向下遍历，直到遇到不同的数字或到达底部
            for (int i = stack.Count - 1; i >= 0; i--)
            {
                if (stack[i] == topType)
                    count++;
                else
                    break;
            }
            return count;
        }

        #endregion
        /// <summary>
        /// 执行移动
        /// </summary>
        private void ExecuteMove(int fromIndex, int toIndex, int count)
        {
            var fromContainer = containers[fromIndex];
            var toContainer = containers[toIndex];

            MahjongType tileType = fromContainer[fromContainer.Count - 1];

            // 移动麻将
            for (int i = 0; i < count; i++)
            {
                MahjongType tile = fromContainer[fromContainer.Count - 1];
                fromContainer.RemoveAt(fromContainer.Count - 1);
                toContainer.Add(tile);
            }

            // 记录历史
            moveHistory.Add(new ShuffleMove(fromIndex, toIndex, tileType, count));
        }

        /// <summary>
        /// 手动移动
        /// </summary>
        public bool ManualMove(int fromIndex, int toIndex, int count)
        {
            if (CanMoveReverse(fromIndex, toIndex, count))
            {
                ExecuteMove(fromIndex, toIndex, count);
                return true;
            }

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

            // 反向执行
            var fromContainer = containers[lastMove.toContainer];
            var toContainer = containers[lastMove.fromContainer];

            for (int i = 0; i < lastMove.count; i++)
            {
                MahjongType tile = fromContainer[fromContainer.Count - 1];
                fromContainer.RemoveAt(fromContainer.Count - 1);
                toContainer.Add(tile);
            }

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
        /// 获取容器状态（深拷贝）
        /// </summary>
        public List<List<MahjongType>> GetContainerStates()
        {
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
        /// 导出为SlotConfig列表（用于LevelConfig）
        /// </summary>
        public List<SlotConfig> ExportToSlotConfigs()
        {
            List<SlotConfig> slotConfigs = new List<SlotConfig>();

            for (int containerIdx = 0; containerIdx < containers.Count; containerIdx++)
            {
                var container = containers[containerIdx];

                for (int slotIdx = 0; slotIdx < container.Count; slotIdx++)
                {
                    slotConfigs.Add(new SlotConfig(containerIdx, slotIdx, container[slotIdx], 0)
                    {
                        containerIndex = containerIdx,
                        slotIndex = slotIdx,
                        tileType = container[slotIdx],
                        tileHidden = 0
                    });
                }
            }

            return slotConfigs;
        }

        public LevelConfig ExportLevelConfigSO(List<SlotConfig> slotConfigs)
        {
            LevelConfig config = new LevelConfig();
            config.containerCount = containers.Count;
            config.slotsPerContainer = containerCapacity;
            config.manualSlotConfigs = new List<SlotConfig>();
            for (int i = 0; i < slotConfigs.Count; i++)
            {
                config.manualSlotConfigs.Add(new SlotConfig(slotConfigs[i].containerIndex, slotConfigs[i].slotIndex, slotConfigs[i].tileType));
            }

            return config;        
            
        }

    }
}