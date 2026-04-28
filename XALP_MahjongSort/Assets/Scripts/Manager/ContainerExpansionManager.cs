using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace MahjongSortGame2D
{
    /// <summary>
    /// 容器扩展管理器 - 负责动态添加容器和槽位
    /// </summary>
    public class ContainerExpansionManager : MonoBehaviour
    {
        [Header("配置")]
        [SerializeField] private bool allowExpansion = true; // 是否允许扩展
        [SerializeField] private int maxSlots = 0; // 最大槽位数（0=使用关卡配置）
        [SerializeField] private bool enableDebugLog = true; // 启用调试日志

        [Header("事件")]
        public UnityEvent<int> OnSlotAdded; // 槽位添加（参数：当前槽位数）
        public UnityEvent OnContainerCompleted; // 容器完成
        public UnityEvent OnMaximumReached; // 达到最大值

        // 引用
        private MahjongGameManager2D gameManager;
        private LevelConfig currentLevel;

        // 扩展容器
        private MahjongContainer2D expansionContainer;
        private int currentSlots = 0; // 当前槽位数
        private int targetSlots = 0; // 目标槽位数（完整容器）
        private bool isCompleted = false; // 是否已完成

        private int tempTestExpandedCount = 0; // 测试模式下的临时记录
        /// <summary>
        /// 初始化
        /// </summary>
        public void Initialize(MahjongGameManager2D manager, LevelConfig level)
        {
            gameManager = manager;
            currentLevel = level;

            // 设置目标槽位数
            targetSlots = maxSlots > 0 ? maxSlots : level.slotsPerContainer;

            // 重置状态
            expansionContainer = null;
            currentSlots = 0;
            isCompleted = false;

            InitializeExpansion(DataManager.Instance.GetLevelData(GameManager.Instance.levelIndex), GameManager.Instance.usePlayerData);
            if (enableDebugLog)
                Debug.Log($"[ContainerExpansion] 初始化 - 目标槽位数: {targetSlots}");
        }
        #region Expansion Data
        /// <summary>
        /// 初始化扩展槽位
        /// </summary>
        public void InitializeExpansion(LevelDataBase currentLevel, bool usePlayerData)
        {
            int countToRestore = 0;

            
            if (usePlayerData)
            {
                if (currentLevel == null)
                    countToRestore = 0;
                else
                    // 从关卡配置读取持久化数据
                    countToRestore = currentLevel.expandedContainerCount;
            }
            else
            {
                // 测试模式：使用内存中的临时变量
                countToRestore = tempTestExpandedCount;
            }

            // 根据记录的数量，自动执行扩展逻辑（不消耗道具）
            RestoreExpandedContainers(countToRestore);
        }

        /// <summary>
        /// 当玩家真正使用道具扩展时调用
        /// </summary>
        public void OnPlayerUseExpansionItem(int levelID, bool usePlayerData)
        {
            if (usePlayerData)
            {

                //int current = DataManager.Instance.GetLevelData(levelID).expandedContainerCount;
                DataManager.Instance.AddLevelExpandedCount(levelID, 1);
            }
            else
            {
                tempTestExpandedCount++;
            }

            // 执行实际的 UI/容器生成逻辑...
        }
        /// <summary>
        /// 恢复已有的扩展容器
        /// </summary>
        /// <param name="count">需要恢复的数量</param>
        private void RestoreExpandedContainers(int count)
        {
            for (int i = 0; i < count; i++)
            {
                // 调用你现有的扩展逻辑，但注意：这里传入 isFree = true 
                // 这样在恢复时就不会再次扣除玩家的道具数量
                AddSlotInit();
                //ExpandSlot(true);
            }
        }
        #endregion
        /// <summary>
        /// 添加一个槽位
        /// </summary>
        public bool AddSlotInit()
        {
            //if (!CanAddSlot())
            //{
            //    if (enableDebugLog)
            //        Debug.LogWarning("[ContainerExpansion] 无法添加槽位");
            //    return false;
            //}

            // 如果还没有扩展容器，创建一个
            if (expansionContainer == null)
            {
                CreateExpansionContainer();

                // 创建容器后立即重新居中布局
                RecenterBottomRow();

                if (enableDebugLog)
                    Debug.Log("[ContainerExpansion] 首次创建扩展容器，已重新居中最下排");
            }

            // 增加槽位
            currentSlots++;

            // 更新容器容量
            UpdateContainerCapacity();
            
            if (enableDebugLog)
                Debug.Log($"[ContainerExpansion] 添加槽位 - 当前: {currentSlots}/{targetSlots}");

            // 触发事件
            OnSlotAdded?.Invoke(currentSlots);

            // 检查是否完成
            if (currentSlots >= targetSlots)
            {
                CompleteExpansion();
            }

            return true;
        }
        /// <summary>
        /// 添加一个槽位
        /// </summary>
        public bool AddSlot()
        {
            if (!CanAddSlot())
            {
                if (enableDebugLog)
                    Debug.LogWarning("[ContainerExpansion] 无法添加槽位");
                return false;
            }
            //Debug.Log("[Test] AddSlot 被调用了，当前堆栈：" + System.Environment.StackTrace);
            // 如果还没有扩展容器，创建一个
            if (expansionContainer == null)
            {
                CreateExpansionContainer();

                // 创建容器后立即重新居中布局
                RecenterBottomRow();

                if (enableDebugLog)
                    Debug.Log("[ContainerExpansion] 首次创建扩展容器，已重新居中最下排");
            }

            // 增加槽位
            currentSlots++;

            // 更新容器容量
            UpdateContainerCapacity();
            OnPlayerUseExpansionItem(GameManager.Instance.levelIndex, GameManager.Instance.usePlayerData);
            if (enableDebugLog)
                Debug.Log($"[ContainerExpansion] 添加槽位 - 当前: {currentSlots}/{targetSlots}");

            // 触发事件
            OnSlotAdded?.Invoke(currentSlots);

            // 检查是否完成
            if (currentSlots >= targetSlots)
            {
                CompleteExpansion();
            }
            
            return true;
        }

        /// <summary>
        /// 创建扩展容器
        /// </summary>
        private void CreateExpansionContainer()
        {
            if (gameManager == null)
            {
                Debug.LogError("[ContainerExpansion] GameManager引用为空");
                return;
            }

            // 获取容器列表和相关配置
            var containers = gameManager.GetContainers();
            int newContainerIndex = containers.Count;

            if (enableDebugLog)
                Debug.Log($"[ContainerExpansion] 创建扩展容器 - 索引: {newContainerIndex}");

            // 计算容器位置
            Vector3 position = CalculateExpansionContainerPosition(containers);

            // 创建容器
            expansionContainer = gameManager.CreateContainer(newContainerIndex, 1); // 初始1个槽位

            if (expansionContainer != null)
            {
                
                // 设置位置
                expansionContainer.transform.position = position;

                // 添加到容器列表
                containers.Add(expansionContainer);

                if (gameManager != null && gameManager.GetUndoManager() != null)
                {
                    gameManager.GetUndoManager().RegisterAdditionalContainer(expansionContainer);
                }
                if (enableDebugLog)
                    Debug.Log($"[ContainerExpansion] 扩展容器已创建 - 位置: {position}");
            }
        }

        /// <summary>
        /// 计算扩展容器位置
        /// </summary>
        private Vector3 CalculateExpansionContainerPosition(List<MahjongContainer2D> containers)
        {
            if (containers.Count == 0)
                return Vector3.zero;

            // 检查是否使用手动位置
            if (currentLevel != null && currentLevel.ShouldUseManualContainerPositions())
            {
                return CalculateManualPosition(containers);
            }
            else
            {
                return CalculateAutoPosition(containers);
            }
        }

        /// <summary>
        /// 计算手动位置（从LevelConfig读取）
        /// </summary>
        private Vector3 CalculateManualPosition(List<MahjongContainer2D> containers)
        {
            int newIndex = containers.Count;

            // 尝试从配置中获取位置
            var pos = currentLevel.GetContainerPosition(newIndex);

            if (pos.HasValue)
            {
                if (enableDebugLog)
                    Debug.Log($"[ContainerExpansion] 使用手动位置: {pos.Value}");
                return new Vector3(pos.Value.x, pos.Value.y, 0);
            }
            else
            {
                // 如果配置中没有，使用最后一个容器的位置 + 偏移
                var lastContainer = containers[containers.Count - 1];
                float spacing = gameManager.GetContainerSpacing();
                Vector3 newPos = lastContainer.transform.position + new Vector3(spacing, 0, 0);

                if (enableDebugLog)
                    Debug.LogWarning($"[ContainerExpansion] 配置中无扩展容器位置，使用默认偏移: {newPos}");
                return newPos;
            }
        }

        /// <summary>
        /// 计算自动位置（在最下排最后）
        /// </summary>
        private Vector3 CalculateAutoPosition(List<MahjongContainer2D> containers)
        {
            // 找出最下排的所有容器
            List<MahjongContainer2D> bottomRowContainers = FindBottomRowContainers(containers);

            if (bottomRowContainers.Count == 0)
            {
                return Vector3.zero;
            }

            // 在最下排最后添加
            var lastInRow = bottomRowContainers[bottomRowContainers.Count - 1];
            float spacing = gameManager.GetContainerSpacing();
            Vector3 newPos = lastInRow.transform.position + new Vector3(spacing, 0, 0);

            if (enableDebugLog)
                Debug.Log($"[ContainerExpansion] 自动位置 - 最下排最后: {newPos}");

            return newPos;
        }

        /// <summary>
        /// 找出最下排的容器
        /// </summary>
        private List<MahjongContainer2D> FindBottomRowContainers(List<MahjongContainer2D> containers)
        {
            if (containers.Count == 0)
                return new List<MahjongContainer2D>();

            // 找到最小Y值（最下排）
            float minY = float.MaxValue;
            foreach (var container in containers)
            {
                if (container.transform.position.y < minY)
                {
                    minY = container.transform.position.y;
                }
            }

            // 收集最下排的容器
            List<MahjongContainer2D> bottomRow = new List<MahjongContainer2D>();
            float tolerance = 0.1f; // 容差值

            foreach (var container in containers)
            {
                if (Mathf.Abs(container.transform.position.y - minY) < tolerance)
                {
                    bottomRow.Add(container);
                }
            }

            // 按X坐标排序
            bottomRow.Sort((a, b) => a.transform.position.x.CompareTo(b.transform.position.x));

            return bottomRow;
        }

        /// <summary>
        /// 重新居中最下排容器
        /// </summary>
        private void RecenterBottomRow()
        {
            var containers = gameManager.GetContainers();
            List<MahjongContainer2D> bottomRow = FindBottomRowContainers(containers);

            if (bottomRow.Count == 0)
                return;

            // 计算当前宽度
            float currentWidth = (bottomRow.Count - 1) * gameManager.GetContainerSpacing();

            // 计算起始X位置（居中）
            float startX = -currentWidth / 2f;
            float y = bottomRow[0].transform.position.y;
            float spacing = gameManager.GetContainerSpacing();

            // 重新定位
            for (int i = 0; i < bottomRow.Count; i++)
            {
                Vector3 newPos = new Vector3(startX + i * spacing, y, 0);
                bottomRow[i].transform.position = newPos;
            }

            if (enableDebugLog)
                Debug.Log($"[ContainerExpansion] 最下排已居中 - 容器数: {bottomRow.Count}");
        }

        /// <summary>
        /// 更新容器容量
        /// </summary>
        private void UpdateContainerCapacity()
        {
            if (expansionContainer == null)
                return;

            // 更新容器的槽位数量
            expansionContainer.UpdateCapacity(currentSlots);

            if (enableDebugLog)
                Debug.Log($"[ContainerExpansion] 容器容量已更新: {currentSlots}");
        }

        /// <summary>
        /// 完成扩展
        /// </summary>
        private void CompleteExpansion()
        {
            isCompleted = true;

            // 重新居中最下排
            RecenterBottomRow();

            if (enableDebugLog)
                Debug.Log("[ContainerExpansion] 扩展容器已完成！");

            // 触发事件
            OnContainerCompleted?.Invoke();
            OnMaximumReached?.Invoke();
        }

        /// <summary>
        /// 检查是否可以添加槽位
        /// </summary>
        public bool CanAddSlot()
        {
            if(DataManager.Instance.GetPlayerDefualtData(PlayerDefualtDataType.Item_ExpansionContainer)<0) return false;   
            if (!allowExpansion)
                return false;

            if (isCompleted)
                return false;

            if (currentSlots >= targetSlots)
                return false;

            return true;
        }

        /// <summary>
        /// 获取当前槽位数
        /// </summary>
        public int GetCurrentSlots()
        {
            return currentSlots;
        }

        /// <summary>
        /// 获取目标槽位数
        /// </summary>
        public int GetTargetSlots()
        {
            return targetSlots;
        }

        /// <summary>
        /// 获取剩余可添加槽位数
        /// </summary>
        public int GetRemainingSlots()
        {
            return Mathf.Max(0, targetSlots - currentSlots);
        }

        /// <summary>
        /// 是否已完成
        /// </summary>
        public bool IsCompleted()
        {
            return isCompleted;
        }

        /// <summary>
        /// 获取扩展容器
        /// </summary>
        public MahjongContainer2D GetExpansionContainer()
        {
            return expansionContainer;
        }

        /// <summary>
        /// 重置
        /// </summary>
        public void Reset()
        {
            if (expansionContainer != null)
            {
                // 销毁扩展容器
                Destroy(expansionContainer.gameObject);
                expansionContainer = null;
            }

            currentSlots = 0;
            isCompleted = false;

            if (enableDebugLog)
                Debug.Log("[ContainerExpansion] 已重置");
        }

        /// <summary>
        /// 设置是否允许扩展
        /// </summary>
        public void SetAllowExpansion(bool allow)
        {
            allowExpansion = allow;
        }

        /// <summary>
        /// 设置调试日志
        /// </summary>
        public void SetDebugLog(bool enable)
        {
            enableDebugLog = enable;
        }
    }
}