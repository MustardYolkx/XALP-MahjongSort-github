using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace MahjongSortGame2D
{
    /// <summary>
    /// 撤回系统管理器 - 负责游戏状态的保存和恢复
    /// </summary>
    public class UndoManager : MonoBehaviour
    {

        

        [Header("配置")]
        [SerializeField] private int maxUndoSteps = 50; // 最大撤回步数
        [SerializeField] private bool enableDebugLog = true; // 启用调试日志

        [Header("事件")]
        public UnityEvent<int> OnUndoPerformed; // 撤回执行（参数：剩余可撤回次数）
        public UnityEvent<int> OnStateSaved; // 状态保存（参数：当前步数）

        // 状态栈
        private Stack<GameStateSnapshot> undoStack = new Stack<GameStateSnapshot>();

        // 移动计数器
        private int moveCounter = 0;

        // 容器引用缓存
        private List<MahjongContainer2D> containers;
        private void Awake()
        {
            
        }
        /// <summary>
        /// 初始化撤回系统
        /// </summary>
        public void Initialize(List<MahjongContainer2D> containerList)
        {
            containers = containerList;
            undoStack.Clear();
            moveCounter = 0;

            if (enableDebugLog)
                Debug.Log("[UndoManager] 撤回系统已初始化");
        }


        public void RegisterAdditionalContainer(MahjongContainer2D newContainer)
        {
            if (containers == null) containers = new List<MahjongContainer2D>();

            if (!containers.Contains(newContainer))
            {
                containers.Add(newContainer);
                if (enableDebugLog)
                    Debug.Log($"[UndoManager] 已动态注册新容器: {newContainer.name}");
            }
        }
        /// <summary>
        /// 保存当前游戏状态
        /// </summary>
        public void SaveState()
        {
            if (containers == null || containers.Count == 0)
            {
                Debug.LogWarning("[UndoManager] 无法保存状态：容器列表为空");
                return;
            }

            // 创建快照
            GameStateSnapshot snapshot = new GameStateSnapshot(containers.Count, moveCounter);

            // 保存每个容器的麻将和锁定状态
            for (int i = 0; i < containers.Count; i++)
            {

                //// 这里的 containers.Count 已经是包含扩展容器后的数量了
                //List<MahjongTile> tiles = containers[i].GetAllTiles();
                //// 记得使用我们之前讨论过的 Clone 逻辑，防止引用污染
                //List<MahjongTile> clonedTiles = new List<MahjongTile>();
                //foreach (var t in tiles) clonedTiles.Add(t.Clone());

                //snapshot.containerTiles.Add(clonedTiles);
                //snapshot.containerLockStates.Add(containers[i].IsLocked);

                var container = containers[i];
                if (container != null)
                {
                    snapshot.CopyContainerTiles(i, container.GetAllTiles());
                    snapshot.SetContainerLockState(i, container.IsLocked);
                    
                }
            }

            // 添加到栈
            undoStack.Push(snapshot);

            // 限制栈大小（防止内存溢出）
            LimitStackSize();

            

            // 触发事件
            OnStateSaved?.Invoke(moveCounter);

            if (enableDebugLog)
                Debug.Log($"[UndoManager] 保存状态 - 步数:{moveCounter}, 栈深度:{undoStack.Count}");
        }

        /// <summary>
        /// 撤回到上一步
        /// </summary>
        public bool Undo()
        {
            if (!CanUndo())
            {
                if (enableDebugLog)
                    Debug.LogWarning("[UndoManager] 无法撤回：没有可撤回的步骤");
                return false;
            }

            // 移除当前状态
            undoStack.Pop();

            // 如果栈为空，说明已经回到初始状态
            if (undoStack.Count == 0)
            {
                if (enableDebugLog)
                    Debug.LogWarning("[UndoManager] 已经是初始状态，无法再撤回");
                return false;
            }

            // 获取上一个状态
            GameStateSnapshot previousState = undoStack.Peek();

            // 恢复状态
            RestoreState(previousState);

            // 更新移动计数
            moveCounter = previousState.moveStep;

            if (enableDebugLog)
                Debug.Log($"[UndoManager] 撤回成功 - 回到步数:{moveCounter}, 剩余可撤回:{GetUndoCount()}");

            //Undo 道具打点
            DataManager.Instance.AddLevelTotalUndoItemUseTime(GameManager.Instance.levelIndex);
            MahjongGameManager2D.Instance.AddUndoItemUseTime();
            // 触发事件
            OnUndoPerformed?.Invoke(GetUndoCount());

            return true;
        }

        /// <summary>
        /// 恢复游戏状态
        /// </summary>
        private void RestoreState(GameStateSnapshot snapshot)
        {
            if (containers == null)
            {
                Debug.LogError("[UndoManager] 无法恢复状态：容器列表为空");
                return;
            }

            for (int i = 0; i < containers.Count; i++)
            {
                var container = containers[i];
                if (container == null)
                    continue;

                // 恢复麻将
                if (i < snapshot.containerTiles.Count)
                {
                    List<MahjongTile> tilesClone = new List<MahjongTile>();
                    foreach (var t in snapshot.containerTiles[i])
                    {
                        tilesClone.Add(new MahjongTile(t.type, t.isHidden));
                    }
                    container.RestoreTiles(tilesClone);
                }
                else
                {
                    containers[i].ClearAllTiles();
                }
                // 恢复锁定状态
                if (i < snapshot.containerLockStates.Count)
                {
                    bool shouldBeLocked = snapshot.containerLockStates[i];

                    if (shouldBeLocked && !container.IsLocked)
                    {
                        // 需要重新锁定
                        // 注意：这里需要获取原始的锁定配置
                        // 通过GameManager或LevelConfig获取
                        var lockConfig = GetContainerLockConfig(i);
                        if (lockConfig != null)
                        {
                            container.Lock(lockConfig);
                        }
                    }
                    else if (!shouldBeLocked && container.IsLocked)
                    {
                        // 需要解锁
                        container.Unlock();
                    }
                }

            }
        }

        /// <summary>
        /// 获取容器锁定配置（需要从外部提供）
        /// </summary>
        private ContainerLockConfig lockConfigProvider;
        private System.Func<int, ContainerLockConfig> getLockConfigFunc;

        /// <summary>
        /// 设置锁定配置提供者
        /// </summary>
        public void SetLockConfigProvider(System.Func<int, ContainerLockConfig> provider)
        {
            getLockConfigFunc = provider;
        }

        /// <summary>
        /// 获取容器的锁定配置
        /// </summary>
        private ContainerLockConfig GetContainerLockConfig(int containerIndex)
        {
            if (getLockConfigFunc != null)
            {
                return getLockConfigFunc(containerIndex);
            }
            return null;
        }

        /// <summary>
        /// 限制栈大小
        /// </summary>
        private void LimitStackSize()
        {
            if (undoStack.Count <= maxUndoSteps)
                return;

            // 移除最底部的快照
            var tempStack = new Stack<GameStateSnapshot>();

            for (int i = 0; i < maxUndoSteps; i++)
            {
                if (undoStack.Count > 0)
                    tempStack.Push(undoStack.Pop());
            }

            undoStack.Clear();

            while (tempStack.Count > 0)
            {
                undoStack.Push(tempStack.Pop());
            }

            if (enableDebugLog)
                Debug.Log($"[UndoManager] 栈大小已限制为 {maxUndoSteps} 步");
        }

        /// <summary>
        /// 增加移动计数
        /// </summary>
        public void IncrementMoveCounter()
        {
            moveCounter++;
        }

        /// <summary>
        /// 检查是否可以撤回
        /// </summary>
        public bool CanUndo()
        {
            if (DataManager.Instance.GetPlayerDefualtData(PlayerDefualtDataType.Item_Undo) >= 0)
            {
                if(undoStack.Count > 1)
                {
                    return true;
                }
            }
            return false;
            // 栈中至少要有2个状态（当前状态 + 上一个状态）
            //return undoStack.Count > 1;
        }

        /// <summary>
        /// 获取可撤回的步数
        /// </summary>
        public int GetUndoCount()
        {
            return Mathf.Max(0, undoStack.Count - 1);
        }

        /// <summary>
        /// 获取当前移动步数
        /// </summary>
        public int GetMoveCount()
        {
            return moveCounter;
        }

        /// <summary>
        /// 清空撤回历史
        /// </summary>
        public void ClearHistory()
        {
            undoStack.Clear();
            moveCounter = 0;

            if (enableDebugLog)
                Debug.Log("[UndoManager] 撤回历史已清空");
        }

        /// <summary>
        /// 重置撤回系统（用于重新开始关卡）
        /// </summary>
        public void Reset()
        {
            ClearHistory();

            if (enableDebugLog)
                Debug.Log("[UndoManager] 撤回系统已重置");
        }

        /// <summary>
        /// 获取栈深度（调试用）
        /// </summary>
        public int GetStackDepth()
        {
            return undoStack.Count;
        }

        /// <summary>
        /// 设置最大撤回步数
        /// </summary>
        public void SetMaxUndoSteps(int max)
        {
            maxUndoSteps = Mathf.Max(1, max);
            LimitStackSize();
        }

        /// <summary>
        /// 获取最大撤回步数
        /// </summary>
        public int GetMaxUndoSteps()
        {
            return maxUndoSteps;
        }

        /// <summary>
        /// 启用/禁用调试日志
        /// </summary>
        public void SetDebugLog(bool enable)
        {
            enableDebugLog = enable;
        }
    }
}