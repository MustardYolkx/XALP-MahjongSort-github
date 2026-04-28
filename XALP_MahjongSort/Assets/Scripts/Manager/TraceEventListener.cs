using System.Collections.Generic;

public class TraceEventListener : ITraceEventListener
{
    // 事件的动态公共属性
    private const string PROP_PLAYER_LEVEL = "player_level";
    private const string PROP_ENERGY = "energy";
    
    public override Dictionary<string, object> GetDynamicSuperProperties()
    {
        return _GetDynamicSuperProperties();
    }
    
    private Dictionary<string, object> _GetDynamicSuperProperties()
    {
        int playerLevel = 0;
        long energy = 0;
        Dictionary<string, object> battlepass = new Dictionary<string, object>()
        {
            { "battlepass_type", "free" },
            { "battlepass_level", 0 },
        };
        string maxChapterId = "0";
        // string exitPoint = string.Empty;
        // 最大通过主线章节id
        string maxNormalChapterId = string.Empty;
        // 爬塔模式最大层章节id
        string maxExpeditionId = string.Empty;
        // 挑战模式最大章节id
        string maxHardChapterId = string.Empty;
        
        string allianceId = string.Empty;
        string allianceLevel = string.Empty;

        
        Dictionary<string, object> prop = new Dictionary<string, object>();
        prop.Add(PROP_PLAYER_LEVEL, playerLevel);
        prop.Add(PROP_ENERGY, energy);

        return prop;
    }

    public override void OnInit()
    {
        base.OnInit();
        // GameUtility.AddHandle<EvtChapterEnd>(OnEvtChapterEnd);
    }
    
    public override void OnUpdate()
    {
        base.OnUpdate();
    }
    
    public override void OnDispose()
    {
        base.OnDispose();
        
        // GameUtility.RemoveHandle<EvtChapterEnd>(OnEvtChapterEnd);
    }
    
    /// <summary>
    /// 章节结束（以任意形式从章节退出时打点）
    /// </summary>
    /// <param name="e"></param>
    // private void OnEvtChapterEnd(IEventMessage e)
    // {
    //     var evt = e as EvtChapterEnd;
    //     if (evt == null)
    //         return;
    //     G.PlatformManager.Track("chapter_end", new Dictionary<string, object>()
    //     {
    //         { "chapter_id", evt.ChapterId },
    //         { "chapter_type", evt.ChapterType },
    //         { "end_type", evt.EndType },
    //         { "wave_index", evt.WaveIndex },
    //         { "duration", evt.Duration },
    //         { "supply_have", evt.SupplayHave },
    //         { "wall_health", evt.WallHealth },
    //     });
    // }
}
