using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 关卡配置 - ScriptableObject
/// </summary>
[CreateAssetMenu(fileName = "LevelConfig", menuName = "MahjongSort2D/Level Config")]
public class LevelConfig : ScriptableObject
{
    [Header("关卡基础信息配置")]
    public int levelIndex = 1;
    public string levelName = "Level ";

    [Header("容器配置")]
    public int containerCount = 5;           // 容器数量
    public int slotsPerContainer = 4;        // 每个容器的槽位数量

    [Header("初始麻将配置模式")]
    public bool useRandomPlacement = false;  // 是否使用随机放置

    [Header("随机放置参数")]
    [Tooltip("方式1（推荐）：指定要使用的麻将类型列表")]
    public List<MahjongType> randomTileTypes = new List<MahjongType>();

    [Tooltip("每种类型的麻将数量")]
    public int tilesPerType = 4;
    [Tooltip("容器位置配置")]
    public bool useManualContainerPositions = false;
    public List<ContainerPositionConfig> manualContainerPositions = new List<ContainerPositionConfig>();

    [Space(10)]
    [Tooltip("方式2（旧版兼容）：使用简化类型Type1-5")]
    private bool useLegacyMode = false;
    [Tooltip("旧版模式：使用多少种简化类型")]
    private int randomTileTypeCount = 3;

    [Header("手动配置")]
    [Tooltip("手动配置的麻将初始位置")]
    public List<SlotConfig> manualSlotConfigs = new List<SlotConfig>();

    [Space(10)]
    [Tooltip("容器锁定配置")]
    public List<ContainerLockConfig> containerLockConfigs = new List<ContainerLockConfig>();

    [Space(10)]
    [Tooltip("扩展容器位置（用于动态添加的容器）")]
    public Vector2 expansionContainerPosition = Vector2.zero;
    /// <summary>
    /// 验证配置是否有效
    /// </summary>
    public bool ValidateConfig()
    {
        if (containerCount <= 0 || slotsPerContainer <= 0)
            return false;

        if (!useRandomPlacement)
        {
            // 检查手动配置是否有效
            foreach (var config in manualSlotConfigs)
            {
                if (config.containerIndex >= containerCount ||
                    config.slotIndex >= slotsPerContainer)
                    return false;
            }
        }

        return true;
    }

    /// <summary>
    /// 获取初始化数据
    /// </summary>
    public List<SlotConfig> GetInitialPlacement()
    {
        if (useRandomPlacement)
        {
            return GenerateRandomPlacement();
        }
        else
        {
            return new List<SlotConfig>(manualSlotConfigs);
        }
    }
    /// <summary>
    /// 获取容器位置（如果启用手动配置）
    /// </summary>
    /// <param name="containerIndex">容器索引</param>
    /// <returns>容器位置，如果未配置则返回null</returns>
    public Vector2? GetContainerPosition(int containerIndex)
    {
        // 仅在手动配置模式且启用了手动位置时有效
        if (useRandomPlacement || !useManualContainerPositions)
            return null;

        var config = manualContainerPositions.Find(c => c.containerIndex == containerIndex);
        return config?.position;
    }

    /// <summary>
    /// 是否使用手动容器位置
    /// </summary>
    public bool ShouldUseManualContainerPositions()
    {
        return !useRandomPlacement && useManualContainerPositions;
    }

    /// <summary>
    /// 生成随机放置配置
    /// </summary>
    private List<SlotConfig> GenerateRandomPlacement()
    {
        List<SlotConfig> configs = new List<SlotConfig>();
        List<MahjongTile> allTiles = new List<MahjongTile>();

        // 决定使用哪种模式生成麻将
        if (useLegacyMode)
        {
            // 旧版模式：使用简化类型 Type1-5
            GenerateLegacyTiles(allTiles);
        }
        else if (randomTileTypes != null && randomTileTypes.Count > 0)
        {
            // 新模式：使用指定的麻将类型列表
            GenerateTilesFromList(allTiles);
        }
        else
        {
            // 默认：如果没有配置，使用一些基本的万字牌
            Debug.LogWarning("未配置随机麻将类型，使用默认配置（一万、二万、三万）");
            GenerateDefaultTiles(allTiles);
        }

        // 打乱顺序（Fisher-Yates洗牌算法）
        ShuffleTiles(allTiles);

        // 分配到容器
        AssignTilesToContainers(allTiles, configs);

        return configs;
    }

    /// <summary>
    /// 生成旧版简化类型麻将（Type1-5）
    /// </summary>
    private void GenerateLegacyTiles(List<MahjongTile> allTiles)
    {
        for (int i = 0; i < randomTileTypeCount; i++)
        {
            MahjongType type = (MahjongType)(101 + i); // Type1=101, Type2=102...

            if (type > MahjongType.Type5)
            {
                Debug.LogWarning($"简化类型只支持Type1-5，已跳过Type{i + 1}");
                continue;
            }

            for (int j = 0; j < tilesPerType; j++)
            {
                allTiles.Add(new MahjongTile(type));
            }
        }
    }

    /// <summary>
    /// 从指定的麻将类型列表生成
    /// </summary>
    private void GenerateTilesFromList(List<MahjongTile> allTiles)
    {
        foreach (var type in randomTileTypes)
        {
            if (type == MahjongType.None)
            {
                Debug.LogWarning("跳过None类型");
                continue;
            }

            for (int j = 0; j < tilesPerType; j++)
            {
                allTiles.Add(new MahjongTile(type));
            }
        }
    }

    /// <summary>
    /// 生成默认麻将（一万、二万、三万）
    /// </summary>
    private void GenerateDefaultTiles(List<MahjongTile> allTiles)
    {
        MahjongType[] defaultTypes = { MahjongType.Wan1, MahjongType.Wan2, MahjongType.Wan3 };

        foreach (var type in defaultTypes)
        {
            for (int j = 0; j < tilesPerType; j++)
            {
                allTiles.Add(new MahjongTile(type));
            }
        }
    }

    /// <summary>
    /// 打乱麻将顺序（Fisher-Yates洗牌算法）
    /// </summary>
    private void ShuffleTiles(List<MahjongTile> tiles)
    {
        for (int i = tiles.Count - 1; i > 0; i--)
        {
            int randomIndex = UnityEngine.Random.Range(0, i + 1);
            var temp = tiles[i];
            tiles[i] = tiles[randomIndex];
            tiles[randomIndex] = temp;
        }
    }

    /// <summary>
    /// 将麻将分配到容器
    /// </summary>
    private void AssignTilesToContainers(List<MahjongTile> tiles, List<SlotConfig> configs)
    {
        int tileIndex = 0;

        for (int container = 0; container < containerCount && tileIndex < tiles.Count; container++)
        {
            for (int slot = 0; slot < slotsPerContainer && tileIndex < tiles.Count; slot++)
            {
                var tile = tiles[tileIndex];
                configs.Add(new SlotConfig(container, slot, tile.type, tile.isHidden));
                tileIndex++;
            }
        }

        // 如果还有剩余麻将，给出警告
        if (tileIndex < tiles.Count)
        {
            int remaining = tiles.Count - tileIndex;
            Debug.LogWarning($"容器空间不足，还有 {remaining} 个麻将未放置。" +
                $"请增加容器数量或减少麻将数量。");
        }
    }
    #region Container Lock Func
    /// <summary>
    /// 获取容器锁定配置
    /// </summary>
    public ContainerLockConfig GetContainerLockConfig(int containerIndex)
    {
        if (containerLockConfigs == null)
            return null;

        return containerLockConfigs.Find(c => c.containerIndex == containerIndex);
    }
   
    /// <summary>
    /// 检查容器是否锁定
    /// </summary>
    public bool IsContainerLocked(int containerIndex)
    {
        var lockConfig = GetContainerLockConfig(containerIndex);
        return lockConfig != null && lockConfig.isLocked;
    }


    #endregion
}