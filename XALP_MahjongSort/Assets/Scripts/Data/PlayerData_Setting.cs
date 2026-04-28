
using Newtonsoft.Json;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum SettingValueType
{
    Volume,
    Volume_Switch,
}
[System.Serializable]
public class PlayerData_Setting : BaseData
{

    //volume
    public int volume;
    public bool volume_switch;

    [JsonIgnore] public Dictionary<SettingValueType, Action<PlayerData_Setting, int, bool>> _settingChangeAction = new Dictionary<SettingValueType, Action<PlayerData_Setting, int, bool>>();
    [JsonIgnore] private Dictionary<SettingValueType, Func<PlayerData_Setting, int>> _settingValueGetters;
    //public Dictionary<CookingDeviceType, Action<PlayerDeviceData.DeviceStats, int>> deviceUpgradeAction = new Dictionary<CookingDeviceType, Action<DeviceStats, int>>
    //{
    //    { CookingDeviceType.CornSheller,CornShellerUpgrade}
    //};

    public override void OnInit()
    {
        _settingValueGetters = new Dictionary<SettingValueType, Func<PlayerData_Setting, int>>
        {
            
            { SettingValueType.Volume, stats => stats.volume },

        };

        //add certain type to dictionary
        _settingChangeAction.Add(SettingValueType.Volume, VolumeDataChange);
        _settingChangeAction.Add(SettingValueType.Volume_Switch, VolumeSwitchDataChange);

    }
    #region change data
    int SetData(int targetValue, int amount)
    {
        int minV = 0;
        int maxV = 10;
        targetValue = Mathf.Clamp(amount, minV, maxV);
        return targetValue;
    }
    int AddData(int targetValue, int amount)
    {
        targetValue += amount;
        return targetValue;
    }

    void VolumeDataChange(PlayerData_Setting stats, int amount, bool isAddAmount)
    {
        if (isAddAmount)
        {
            stats.volume = AddData(stats.volume, amount);
            Debug.Log($"{stats.volume} upgraded");
        }
        else
        {
            stats.volume = SetData(stats.volume, amount);
        }
    }
    void VolumeSwitchDataChange(PlayerData_Setting stats, int amount, bool isAddAmount)
    {

         stats.volume_switch = isAddAmount;
        
    }
    #endregion
    public override void VersionUpgrade()
    {
        // ֻcheck game version data
        if (SaveVersion < GameDefualtData.CURRENT_VERSION)
        {
            // upgrade game base on version
            Version2();

            // step 2: updata other version
            // if (SaveVersion < 3) { ... }

            

            // set version to current
            SaveVersion = GameDefualtData.CURRENT_VERSION;
        }
    }


    public int GetCurrentData(SettingValueType dataType, PlayerData_Setting data)
    {
        if (_settingValueGetters.TryGetValue(dataType, out var getterFunc))
        {
            // get target value
            return getterFunc(data);
        }
        else
        {
            Debug.LogError($"Getter not defined for: {dataType}");
            return 0; 
        }

    }

    public void ChangeData(SettingValueType type, int amount, PlayerData_Setting data)
    {
        // change target data
        if (_settingChangeAction.TryGetValue(type, out var upgradeAction))
        {

            upgradeAction(data, amount, true);

            
            Debug.Log($"Successfully executed upgrade for {type}");
        }
        else
        {
            Debug.LogError($"Upgrade logic not defined for StatType: {type}");
        }

    }
    public void SetData(SettingValueType type, int amount, PlayerData_Setting deviceData)
    {
        // set data
        if (_settingChangeAction.TryGetValue(type, out var upgradeAction))
        {

            upgradeAction(deviceData, amount, false);

           
            Debug.Log($"Successfully executed set level for {type}");
        }
        else
        {
            Debug.LogError($"Upgrade logic not defined for StatType: {type}");
        }

    }

    public void ResetSettingData(PlayerData_Setting data)
    {
        foreach (Action<PlayerData_Setting, int, bool> action in _settingChangeAction.Values)
        {
            action(data, 1, false);
        }
    }
    #region version
    public void Version2()
    {
        if (SaveVersion < 2)
        {

        }
    }
    #endregion
}
//public enum DeviceUpgradeType
//{
//    CornSheller,
//    HayPile,
//    StewPot,
//}
