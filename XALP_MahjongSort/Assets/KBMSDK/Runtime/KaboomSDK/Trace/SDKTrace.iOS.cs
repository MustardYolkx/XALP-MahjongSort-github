#if UNITY_IOS
using System;
using System.Collections.Generic;
using LitJson;
using UnityEngine;

public class SDKTraceiOS : SDKTraceBase
{
    public override void Init()
    {
        base.Init();
        Debug.Log("wtmkaboomlogunity SDKTraceiOS Init!");

        UserSetOnce_InstallTime();
    }
    
    /// <summary>
    /// 用户第一次触发ta_app_start后上报
    /// </summary>
    private static void UserSetOnce_InstallTime()
    {
        var zoneOffsetStr = SDKAPIiOS.GetPresetPropertyValue(ESDKPresetProperty.Double_Zone_Offset);
        if (!float.TryParse(zoneOffsetStr, out float zoneOffset))
            zoneOffset = (float)TimeZoneInfo.Local.GetUtcOffset(DateTime.Now).TotalHours;

        Dictionary<string, object> prop = new Dictionary<string, object>()
        {
            { "install_time", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") },
            { "zone_offset", zoneOffset }
        };
        SDKAPIiOS.UserSetOnce(JsonMapper.ToJson(prop));
    }
    
    #region ################################### Private ###################################
    
    // 退出app或退后台节点,初始为loading界面
    // private const string endPoint = "UILoading";
    
    // 事件的动态公共属性
    private const string PROP_PLAYER_LEVEL = "player_level";
    private const string PROP_ENERGY = "energy";
    // 最大通过主线章节id
    private const string PROP_MAX_NORMAL_CHAPTER_ID = "max_normalChapter_id";
    // 爬塔模式最大层章节id
    private const string PROP_MAX_EXPEDITION_ID = "max_expedition_id";
    // 挑战模式最大章节id
    private const string PROP_MAX_HARD_CHAPTER_ID = "max_hardChapter_id";
    
    private const string PROP_BATTLE_PASS = "battlepass";
    private const string PROP_END_POINT = "end_point";
    
    private const string PROP_ALLIANCE_ID = "alliance_id_public";
    private const string PROP_ALLIANCE_LEVEL = "alliance_level_public";
    
    private static string OnGetPropertiesJson()
    {
        Dictionary<string, object> prop = new Dictionary<string, object>();
        prop.Add(PROP_PLAYER_LEVEL, 0);
        prop.Add(PROP_ENERGY, 0);
        prop.Add(PROP_MAX_NORMAL_CHAPTER_ID, string.Empty);
        prop.Add(PROP_MAX_EXPEDITION_ID, string.Empty);
        prop.Add(PROP_MAX_HARD_CHAPTER_ID, string.Empty);

        prop.Add(PROP_BATTLE_PASS, new Dictionary<string, object>()
        {
            {"battlepass_type","free"},
            {"battlepass_level",0},
        });
        
        prop.Add(PROP_ALLIANCE_ID, string.Empty);
        prop.Add(PROP_ALLIANCE_LEVEL, string.Empty);
        // prop.Add(PROP_END_POINT, endPoint);
        
        return JsonMapper.ToJson(prop);
    }
    #endregion
}
#endif
