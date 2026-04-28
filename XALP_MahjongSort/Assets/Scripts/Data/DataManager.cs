
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DataManager : MonoBehaviour
{
    
    public static DataManager Instance { get; private set; }

    public PlayerDefualtData PlayerDefualtData { get; private set; }
    public PlayerData_Setting PlayerSettingData { get; private set; }

    public Action<DataManager> OnPlayerDefualtDataChange;
    public Action<DataManager> OnPlayerLevelDataChange;

    public Action OnDataLoad;
    public bool isDataLoaded;


    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this.gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(this.gameObject);
        
    }
    // Start is called before the first frame update
    void Start()
    {
        //AssetManager.Instance.OnAssetLoadComplete += StartLoadPlayerData;
        LoadAllData();

        //ResetAllTileSkinData();
        //ResetAllWallPaperSkinData();
        //AddSkinDataIndex(0);


    }

    private void StartLoadPlayerData(AssetManager manager)
    {
        LoadAllData();

        SetPlayerDefualtData();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void SetPlayerDefualtData() 
    {
        //SetPlayerDefualtData(PlayerDefualtDataType.Level, 4);
        SetPlayerDefualtData(PlayerDefualtDataType.Item_Undo, 1);
        SetPlayerDefualtData(PlayerDefualtDataType.Item_ExpansionContainer, 1);
        SetPlayerDefualtData(PlayerDefualtDataType.LevelConfigPath, 1);
    }

    #region Player Defualt Data
    public void SavePlayerDefualtData()
    {
        DataSaveSystem.Instance.SaveData<PlayerDefualtData>(PlayerDefualtData);
    }
    public void AddPlayerDefualtData(PlayerDefualtDataType type, int amount)
    {
        PlayerDefualtData.AddDefualtDataValue(type, amount, PlayerDefualtData);
        SavePlayerDefualtData();
        OnPlayerDefualtDataChange?.Invoke(this);
        Debug.Log("player defualt data change");
    }
    public void SetPlayerDefualtData(PlayerDefualtDataType type, int amount)
    {
        PlayerDefualtData.SetDefulatDataValue(type, amount, PlayerDefualtData);
        SavePlayerDefualtData();
        OnPlayerDefualtDataChange?.Invoke(this);
        Debug.Log("player defualt data set");
    }
    public int GetPlayerDefualtData(PlayerDefualtDataType type)
    {
        return PlayerDefualtData.GetCurrentDefulatDataValue(type, PlayerDefualtData);
    }
    public void ResetAllPlayerDefualtValue()
    {
        PlayerDefualtData.ResetDefualtValue(PlayerDefualtData);
    }
    #endregion
    #region Level Info Data
    public void AddLevelData(LevelDataBase leveldata)
    {
        PlayerDefualtData.AddLevelData(leveldata);
        SavePlayerDefualtData();
        OnPlayerDefualtDataChange?.Invoke(this);
        Debug.Log("player defualt data change");
    }
    public void AddLevelTriesTime(int levelIndex)
    {
        PlayerDefualtData.AddLevelTriesTime(levelIndex);
        SavePlayerDefualtData();
        OnPlayerDefualtDataChange?.Invoke(this);
        Debug.Log($"player level tries time change to {GetLevelData(levelIndex).triedTimes}");
    }
    public void AddLevelTotalUndoItemUseTime(int levelIndex)
    {
        PlayerDefualtData.AddLevelTotalUndoItemUseTime(levelIndex);
        SavePlayerDefualtData();
        OnPlayerDefualtDataChange?.Invoke(this);
        Debug.Log($"player level tries time change to {GetLevelData(levelIndex).triedTimes}");
    }
    public void SetLevelPathIndex(int levelIndex,int pathIndex)
    {
        PlayerDefualtData.SetLevelPathIndex(levelIndex, pathIndex);
        SavePlayerDefualtData();
        OnPlayerDefualtDataChange?.Invoke(this);
        Debug.Log($"player level tries time change to {GetLevelData(levelIndex).triedTimes}");
    }
    /// <summary>
    /// 更新并保存关卡的扩展槽位数量
    /// </summary>
    public void AddLevelExpandedCount(int levelIndex, int count)
    {
        
        PlayerDefualtData.AddLevelExpansionSlot(levelIndex);
        SavePlayerDefualtData();
        OnPlayerDefualtDataChange?.Invoke(this);
        Debug.Log($"player level Level Expansion Slot change to {GetLevelData(levelIndex).triedTimes}");
        
        //var levelData = GetLevelData(levelID); // 假设你有通过ID获取数据的方法
        //if (levelData != null)
        //{
        //    levelData.expandedContainerCount = count;
        //    // 如果是正式模式，触发保存到本地
        //    if (GameManager.Instance.usePlayerData)
        //    {
        //        SavePlayerDefualtData();
        //        OnPlayerDefualtDataChange?.Invoke(this);// 假设这是你的保存方法
        //    }
        //}
    }
    public LevelDataBase GetLevelData(int levelIndex)
    {
        return PlayerDefualtData.GetLevelDataByLevelIndex(levelIndex);
    }
    public List<LevelDataBase> GetAllLevelData(int levelIndex)
    {
        return PlayerDefualtData.GetAllLevelData();
    }
    public void ResetAllLevelData()
    {
        PlayerDefualtData.ResetLevelData();
        SavePlayerDefualtData();
        //GameManager.Instance.RestartLevel();
        //OnPlayerLevelDataChange?.Invoke(this);
        OnPlayerDefualtDataChange?.Invoke(this);
    }
    #endregion
    #region Tile Skin Data
    public void AddSkinDataIndex(int index)
    {
        PlayerDefualtData.AddTileSkinIndex(index);
        SavePlayerDefualtData();
        OnPlayerDefualtDataChange?.Invoke(this);
        //Debug.Log($"player level tries time change to {GetLevelData(index).triedTimes}");
    }
    public TileSkinData GetTileSkinData(int index)
    {
        return PlayerDefualtData.GetTileSkinDataByIndex(index);
    }
    public List<TileSkinData> GetAllTileSkinData()
    {
        return PlayerDefualtData.GetAllTileSkinData();
    }
    public void ResetAllTileSkinData()
    {
        PlayerDefualtData.ResetTileSkinDataData();
        SavePlayerDefualtData();        
        OnPlayerDefualtDataChange?.Invoke(this);
    }
    #endregion

    #region Wall Paper
    public void AddWallPaperDataIndex(int index)
    {
        PlayerDefualtData.AddWallPaperIndex(index);
        SavePlayerDefualtData();
        OnPlayerDefualtDataChange?.Invoke(this);
        //Debug.Log($"player level tries time change to {GetLevelData(index).triedTimes}");
    }
    public WallPaperData GetWallPaperSkinData(int index)
    {
        return PlayerDefualtData.GetWallPaperDataByIndex(index);
    }
    public List<WallPaperData> GetAllWallPaperSkinData()
    {
        return PlayerDefualtData.GetAllWallPaperData();
    }
    public void ResetAllWallPaperSkinData()
    {
        PlayerDefualtData.ResetWallPaperDataData();
        SavePlayerDefualtData();
        OnPlayerDefualtDataChange?.Invoke(this);
    }
    #endregion
    #region Setting Data
    public void SaveSettingData()
    {
        DataSaveSystem.Instance.SaveData<PlayerData_Setting>(PlayerSettingData);
    }
    public void ChangeSettingData(SettingValueType type, int amount)
    {
        PlayerSettingData.ChangeData(type, amount, PlayerSettingData);
        SaveSettingData();
        Debug.Log("setting data change");
    }
    public void SetSettingData(SettingValueType type, int amount)
    {
        PlayerSettingData.SetData(type, amount, PlayerSettingData);
        SaveSettingData();
        Debug.Log("setting data set");
    }
    public int GetPlayerDefualtData(SettingValueType type)
    {
        return PlayerSettingData.GetCurrentData(type, PlayerSettingData);
    }
    public void ResetAllSettingData()
    {
        PlayerDefualtData.ResetDefualtValue(PlayerDefualtData);
    }
    #endregion

   
    // --------------------------------
    // LoadPlayerData and Initial
    // --------------------------------
    public void LoadAllData()
    {
        // LoadPlayerData and Initial

        PlayerDefualtData = DataSaveSystem.Instance.LoadData<PlayerDefualtData>();
        PlayerDefualtData.OnInit();
        PlayerSettingData = DataSaveSystem.Instance.LoadData<PlayerData_Setting>();
        PlayerSettingData.OnInit();
        isDataLoaded = true;
        OnDataLoad?.Invoke();

    }

    // --------------------------------
    // Save Player Data
    // --------------------------------
    public void SaveAllData()
    {
       
        
        DataSaveSystem.Instance.SaveData(PlayerDefualtData);
        DataSaveSystem.Instance.SaveData(PlayerSettingData);
        
    }
}
