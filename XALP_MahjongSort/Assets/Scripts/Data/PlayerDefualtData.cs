
using Newtonsoft.Json;
using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting.Antlr3.Runtime.Misc;
using UnityEngine;
public enum PlayerDefualtDataType
{
    Item_Undo,
    Item_ExpansionContainer,
    Level,
    LevelConfigPath,
    Money,
    EquipedTileSkin,
    EquipedWallPaper,
}

[System.Serializable]
public class PlayerDefualtData : BaseData
{
    public int item_Undo;
    public int item_ExpansionContainer;
    
    public int levelConfigPath = 0;
    public int money;
    public int equipedTileSkinIndex;
    public int equipedWallPapernIndex;
    public int level = 1;
    public List<LevelDataBase> _levelDataList = new List<LevelDataBase>();
    public List<TileSkinData> _tileSkinData = new List<TileSkinData>();
    public List<WallPaperData> _wallPaperData = new List<WallPaperData>();

    [JsonIgnore] public Dictionary<PlayerDefualtDataType, Action<PlayerDefualtData, int, bool>> _defaultDatapgradeAction = new Dictionary<PlayerDefualtDataType, Action<PlayerDefualtData, int, bool>>();
    [JsonIgnore] private Dictionary<PlayerDefualtDataType, Func<PlayerDefualtData, int>> _defaultDataGetters;
    public override void OnInit()
    {
        _defaultDataGetters = new Dictionary<PlayerDefualtDataType, Func<PlayerDefualtData, int>>
        {
            
            { PlayerDefualtDataType.Item_Undo, stats => stats.item_Undo },

            
            { PlayerDefualtDataType.Item_ExpansionContainer, stats => stats.item_ExpansionContainer },

            
            { PlayerDefualtDataType.Level, stats => stats.level },

            { PlayerDefualtDataType.LevelConfigPath, stats => stats.levelConfigPath },

            { PlayerDefualtDataType.Money, stats => stats.money },

            { PlayerDefualtDataType.EquipedTileSkin, stats => stats.equipedTileSkinIndex },

            { PlayerDefualtDataType.EquipedWallPaper, stats => stats.equipedWallPapernIndex },
             
            // { StatType.MaxHP, stats => stats.MaxHP }
        };

        //add data to dictionary
        _defaultDatapgradeAction.Add(PlayerDefualtDataType.Item_Undo, AddUndoItem);
        _defaultDatapgradeAction.Add(PlayerDefualtDataType.Item_ExpansionContainer, AddExpansionItem);
        _defaultDatapgradeAction.Add(PlayerDefualtDataType.Level, AddLevel);
        _defaultDatapgradeAction.Add(PlayerDefualtDataType.LevelConfigPath, SetLevelConfigPath);
        _defaultDatapgradeAction.Add(PlayerDefualtDataType.Money, AddMoney);
        _defaultDatapgradeAction.Add(PlayerDefualtDataType.EquipedTileSkin, SetEquippedSkinIndex);
        _defaultDatapgradeAction.Add(PlayerDefualtDataType.EquipedWallPaper, SetEquippedWallPaperIndex);
    }
    #region Set Value Func
    int SetNumber(int targetValue, int amount)
    {
        int minV = 0;
        int maxV = 5000;
        targetValue = Mathf.Clamp(amount, minV, maxV);
        return targetValue;
    }
    int AddNumber(int targetValue, int amount)
    {
        targetValue += amount;
        return targetValue;
    }
 
    #region Add Data Func 
    void AddInfinityBulletItem(PlayerDefualtData stats, int amount)
    {
            stats.item_Undo = AddNumber(stats.item_Undo, amount);
            Debug.Log($"{stats.item_Undo} Add");

    }
    void AddPowerfulBulletItem(PlayerDefualtData stats, int amount)
    {

        stats.item_ExpansionContainer = AddNumber(stats.item_ExpansionContainer, amount);
        Debug.Log($"{stats.item_ExpansionContainer}  Add");

    }
    void AddLevel(PlayerDefualtData stats, int amount)
    {
        stats.level = AddNumber(stats.level, amount);
        Debug.Log($"{stats.level} upgraded");

    }
    void AddFreezeTimeItem(PlayerDefualtData stats, int amount)
    {
        
            stats.levelConfigPath = AddNumber(stats.levelConfigPath, amount);
            Debug.Log($"{stats.levelConfigPath}  Add");
        
    }

    void MoneySpentChange(PlayerDefualtData stats, int amount)
    {
        if (amount > 0)
        {
            stats.money = AddNumber(stats.money, amount);
            Debug.Log($"{stats.money} upgraded");
        }
        else { Debug.LogError("���ѵ�Ǯ����ֻ������"); }
    }
    #endregion
    void AddUndoItem(PlayerDefualtData stats, int amount, bool isAddAmount)
    {
        if (isAddAmount)
        {
            stats.item_Undo = AddNumber(stats.item_Undo, amount);
            Debug.Log($"{stats.item_Undo} Add");
        }
        else
        {
            stats.item_Undo = SetNumber(stats.item_Undo, amount);
        }


    }
    void AddExpansionItem(PlayerDefualtData stats, int amount, bool isAddAmount)
    {
        if (isAddAmount)
        {
            stats.item_ExpansionContainer = AddNumber(stats.item_ExpansionContainer, amount);
            Debug.Log($"{stats.item_ExpansionContainer}  Add");
        }
        else
        {
            stats.item_ExpansionContainer = SetNumber(stats.item_ExpansionContainer, amount);
        }

    }
    void AddLevel(PlayerDefualtData stats, int amount, bool isAddAmount)
    {
        if (stats.level <= 0)
        {
            stats.level = 1;
        }
        if (isAddAmount)
        {
            stats.level = AddNumber(stats.level, amount);
            Debug.Log($"{stats.level} upgraded");
        }
        else
        {
            stats.level = SetNumber(stats.level, amount);
        }
        
    }
    void SetLevelConfigPath(PlayerDefualtData stats, int amount, bool isAddAmount)
    {
        if (isAddAmount)
        {
            
                stats.levelConfigPath = AddNumber(stats.levelConfigPath, amount);
                Debug.Log($"{stats.levelConfigPath} add");
            
            
        }
        else
        {
            stats.levelConfigPath = SetNumber(stats.levelConfigPath, amount);
        }
    }

    void AddMoney(PlayerDefualtData stats, int amount, bool isAddAmount)
    {
        if (isAddAmount)
        {
            stats.money = AddNumber(stats.money, amount);
            Debug.Log($"{stats.money}  Add");
        }
        else
        {
            stats.money = SetNumber(stats.money, amount);
        }
    }
    void SetEquippedSkinIndex(PlayerDefualtData stats, int amount, bool isAddAmount)
    {
        stats.equipedTileSkinIndex = SetNumber(stats.equipedTileSkinIndex, amount);
    }
    void SetEquippedWallPaperIndex(PlayerDefualtData stats, int amount, bool isAddAmount)
    {
        stats.equipedWallPapernIndex = SetNumber(stats.equipedWallPapernIndex, amount);
    }
   
    #endregion


    public override void VersionUpgrade()
    {
        // ֻversion updata
        if (SaveVersion < GameDefualtData.CURRENT_VERSION)
        {

            // step 1: update V1 to V2
            if (SaveVersion < 2)
            {

                if (level > 1)
                {
                    level = 1;
                    
                }
            }

            // step 2: update to other version
            // if (SaveVersion < 3) { ... }

            SaveVersion = GameDefualtData.CURRENT_VERSION;
        }
    }

    #region DefualtValue
    public int GetCurrentDefulatDataValue(PlayerDefualtDataType dataType, PlayerDefualtData data)
    {
        if (_defaultDataGetters.TryGetValue(dataType, out var getterFunc))
        {
            
            return getterFunc(data);
        }
        else
        {
            Debug.LogError($"Getter not defined for: {dataType}");
            return 0; 
        }
       
    }

    public void AddDefualtDataValue(PlayerDefualtDataType dataType, int amount, PlayerDefualtData deviceData)
    {
        
        if (_defaultDatapgradeAction.TryGetValue(dataType, out var upgradeAction))
        {

            upgradeAction(deviceData, amount, true);

           
            Debug.Log($"Successfully executed upgrade for {dataType}");
        }
        else
        {
            Debug.LogError($"Upgrade logic not defined for StatType: {dataType}");
        }

    }
    public void SetDefulatDataValue(PlayerDefualtDataType dataType, int amount, PlayerDefualtData deviceData)
    {
        
        if (_defaultDatapgradeAction.TryGetValue(dataType, out var upgradeAction))
        {
            
            // if (!CanAffordUpgrade(statToUpgrade)) return; 

            upgradeAction(deviceData, amount, false);

           
            Debug.Log($"Successfully executed set level for {dataType}");
        }
        else
        {
            Debug.LogError($"Upgrade logic not defined for StatType: {dataType}");
        }

    }

    public void ResetDefualtValue(PlayerDefualtData data)
    {
        foreach (Action<PlayerDefualtData, int, bool> action in _defaultDatapgradeAction.Values)
        {
            action(data, 1, false);
        }
    }
    #endregion
    #region LevelData
    #region 重置LevelData数据
    public void ResetAllData()
    {
        _levelDataList.Clear();
        
    }


    public void ResetLevelData()
    {
        _levelDataList.Clear();
    }
    #endregion
    public void AddLevelData(LevelDataBase levelData)
    {
        bool isContainLevelData = false;
        foreach (LevelDataBase data in _levelDataList)
        {
            if(levelData.levelIndex == data.levelIndex)
            {
                data.isPerfect = levelData.isPerfect;
                data.isComplete = levelData.isComplete;
                data.triedTimes = levelData.triedTimes;
                data.levelPathIndex = levelData.levelPathIndex;
                data.expandedContainerCount = levelData.expandedContainerCount;
                isContainLevelData = true;
                break;
            }
        }
        if (isContainLevelData == false)
        {
            _levelDataList.Add(levelData);
        }
        
    }
    public void AddLevelExpansionSlot(int levelIndex)
    {
        bool isContainLevelData = false;
        foreach (LevelDataBase data in _levelDataList)
        {
            if (levelIndex == data.levelIndex)
            {
                data.expandedContainerCount++;
                isContainLevelData = true;
                break;
            }
        }
        if (isContainLevelData == false)
        {
            LevelDataBase levelData = new LevelDataBase();
            levelData.levelIndex = levelIndex;
            levelData.expandedContainerCount = 1;
            _levelDataList.Add(levelData);
        }
    }
    public void AddLevelTriesTime(int levelIndex)
    {
        bool isContainLevelData = false;
        foreach (LevelDataBase data in _levelDataList)
        {
            if (levelIndex == data.levelIndex)
            {
                data.triedTimes++;
                isContainLevelData = true;
                break;
            }
        }
        if (isContainLevelData == false)
        {
            LevelDataBase levelData = new LevelDataBase();
            levelData.levelIndex = levelIndex;
            levelData.triedTimes = 1;
            _levelDataList.Add(levelData);
        }
    }
    public void AddLevelTotalUndoItemUseTime(int levelIndex)
    {
        bool isContainLevelData = false;
        foreach (LevelDataBase data in _levelDataList)
        {
            if (levelIndex == data.levelIndex)
            {
                data.totalUndoUseTime++;
                isContainLevelData = true;
                break;
            }
        }
        if (isContainLevelData == false)
        {
            LevelDataBase levelData = new LevelDataBase();
            levelData.levelIndex = levelIndex;
            levelData.totalUndoUseTime = 1;
            _levelDataList.Add(levelData);
        }
    }
    public void SetLevelPathIndex(int levelIndex,int pathIndex)
    {
        bool isContainLevelData = false;
        foreach (LevelDataBase data in _levelDataList)
        {
            if (levelIndex == data.levelIndex)
            {
                data.levelPathIndex = pathIndex;
                isContainLevelData = true;
                break;
            }
        }
        if (isContainLevelData == false)
        {
            LevelDataBase levelData = new LevelDataBase();
            levelData.levelIndex = levelIndex;
            levelData.levelPathIndex = pathIndex;
            _levelDataList.Add(levelData);
        }
    }
    public List<LevelDataBase> GetAllLevelData()
    {
        return _levelDataList;
    }

    public LevelDataBase GetLevelDataByLevelIndex(int level_Index)
    {
        if (_levelDataList.Count == 0) { return null; }
        foreach (LevelDataBase data in _levelDataList)
        {
            if (data.levelIndex == level_Index)
            {
                return data;
            }

        }
        return null;
    }
    #endregion

    #region Tile Skin Data
    public void AddTileSkinData(TileSkinData skinData)
    {
        bool isContainTileSkinData = false;
        foreach (TileSkinData data in _tileSkinData)
        {
            if (skinData.index == data.index)
            {                
                isContainTileSkinData = true;
                break;
            }
        }
        if (isContainTileSkinData == false)
        {
            _tileSkinData.Add(skinData);
        }
    }

    public void AddTileSkinIndex(int index)
    {
        bool isContainSkinData = false;
        foreach (TileSkinData data in _tileSkinData)
        {
            if (index == data.index)
            {
                
                isContainSkinData = true;
                break;
            }
        }
        if (isContainSkinData == false)
        {
            TileSkinData skinData = new TileSkinData();
            skinData.index = index;
            
            _tileSkinData.Add(skinData);
        }
    }

    public List<TileSkinData> GetAllTileSkinData()
    {
        return _tileSkinData;
    }

    public TileSkinData GetTileSkinDataByIndex(int index)
    {
        if (_tileSkinData.Count == 0) { return null; }
        foreach (TileSkinData data in _tileSkinData)
        {
            if (data.index == index)
            {
                return data;
            }

        }
        return null;
    }

    public void ResetTileSkinDataData()
    {
        _tileSkinData.Clear();
        equipedTileSkinIndex = 0;
    }
    #endregion

    #region Wall Paper
    public void AddWallPaperIndex(int index)
    {
        bool isContainSkinData = false;
        foreach (WallPaperData data in _wallPaperData)
        {
            if (index == data.index)
            {

                isContainSkinData = true;
                break;
            }
        }
        if (isContainSkinData == false)
        {
            WallPaperData skinData = new WallPaperData();
            skinData.index = index;

            _wallPaperData.Add(skinData);
        }
    }

    public List<WallPaperData> GetAllWallPaperData()
    {
        return _wallPaperData;
    }
    public WallPaperData GetWallPaperDataByIndex(int index)
    {
        if (_wallPaperData.Count == 0) { return null; }
        foreach (WallPaperData data in _wallPaperData)
        {
            if (data.index == index)
            {
                return data;
            }

        }
        return null;
    }
    public void ResetWallPaperDataData()
    {
        _wallPaperData.Clear();
        equipedWallPapernIndex = 0;
    }
    #endregion
}
