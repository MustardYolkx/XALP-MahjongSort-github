using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class ContainerConfig 
{
    
}
[Serializable]
public class ContainerLockConfig
{
    public int containerIndex;       // 容器编号
    public bool isLocked;           // 是否锁定
    public MahjongType unlockType;  // 解锁所需的麻将类型
    public int unlockCount;         // 解锁所需数量（0=全部）

    public ContainerLockConfig(int index, bool locked, MahjongType type, int count = 0)
    {
        containerIndex = index;
        isLocked = locked;
        unlockType = type;
        unlockCount = count;
    }
}

[Serializable]
public class ContainerPositionConfig
{
    public ContainerPositionConfig(int container_Index, Vector2 pos)
    {
        containerIndex = container_Index;
        position = pos;
    }
    public int containerIndex;  // 容器编号
    public Vector2 position;    // 容器位置
}

/// <summary>
/// 游戏状态快照 - 用于撤回功能
/// </summary>
[Serializable]
public class GameStateSnapshot
{
    // 每个容器的麻将列表
    public List<List<MahjongTile>> containerTiles;

    // 每个容器的锁定状态
    public List<bool> containerLockStates;

    // 每个容器的完成状态（是否已触发过完成判定）
    public List<bool> containerCompletionStates;

    // 移动的步数（用于调试）
    public int moveStep;

    public GameStateSnapshot(int containerCount, int moveStep)
    {
        containerTiles = new List<List<MahjongTile>>();
        containerLockStates = new List<bool>();

        for (int i = 0; i < containerCount; i++)
        {
            containerTiles.Add(new List<MahjongTile>());
            containerLockStates.Add(false);
        }

        this.moveStep = moveStep;
    }

    /// <summary>
    /// 深拷贝麻将列表（避免引用问题）
    /// </summary>
    public void CopyContainerTiles(int containerIndex, List<MahjongTile> tiles)
    {
        containerTiles[containerIndex].Clear();

        foreach (var tile in tiles)
        {
            // 创建新的MahjongTile对象（深拷贝）
            containerTiles[containerIndex].Add(new MahjongTile(
                tile.type,
                tile.isHidden
            ));


        }
    }
    //public void CopyContainerTiles(int containerIndex, List<MahjongTile> tiles)
    //{
    //    containerTiles[containerIndex].Clear();

    //    foreach (var tile in tiles)
    //    {
    //        var newTile = new MahjongTile(
    //            tile.type,                
    //            tile.isHidden
    //        );

    //        // ?? 重要：手动复制 isRevealed 状态
    //        newTile.isHidden = tile.isHidden;

    //        containerTiles[containerIndex].Add(newTile);
    //    }
    //}
    /// <summary>
    /// 设置容器锁定状态
    /// </summary>
    public void SetContainerLockState(int containerIndex, bool isLocked)
    {
        if (containerIndex < containerLockStates.Count)
        {
            containerLockStates[containerIndex] = isLocked;
        }
    }

    /// <summary>
    /// 设置容器完成状态
    /// </summary>
    public void SetContainerCompletionState(int containerIndex, bool isCompleted)
    {
        // 如果列表为空，初始化它
        if (containerCompletionStates == null)
        {
            containerCompletionStates = new List<bool>();
            // 填充到与其他列表相同的大小
            int targetSize = containerTiles?.Count ?? 0;
            for (int i = 0; i < targetSize; i++)
            {
                containerCompletionStates.Add(false);
            }
        }

        // 确保列表足够大
        while (containerCompletionStates.Count <= containerIndex)
        {
            containerCompletionStates.Add(false);
        }

        if (containerIndex >= 0 && containerIndex < containerCompletionStates.Count)
        {
            containerCompletionStates[containerIndex] = isCompleted;
        }
    }
}