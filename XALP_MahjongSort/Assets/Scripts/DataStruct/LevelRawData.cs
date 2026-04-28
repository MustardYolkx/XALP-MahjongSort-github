using Spine;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// 用于解析 JSON 的数据容器
    [System.Serializable]
    public class LevelDataWrapper
{
    public List<LevelConfigData> allLevels = new List<LevelConfigData>();
}

[Serializable]
public class LevelConfigData
{
    public int levelIndex;
    public string levelName;
    public int containerCount;
    public int slotsPerContainer;
    public bool useRandomPlacement;
    public int tilesPerType;
    public bool useManualContainerPositions;

    // 关键：确保这些 List 在定义时就初始化，或者在解析时确保不为 null
    public List<MahjongType> randomTileTypes = new List<MahjongType>();
    public List<ContainerPositionConfig> manualContainerPositions = new List<ContainerPositionConfig>();
    public List<SlotConfig> manualSlotConfigs = new List<SlotConfig>();
    public List<ContainerLockConfig> containerLockConfigs = new List<ContainerLockConfig>();

    public Vector2 expansionContainerPosition;
}