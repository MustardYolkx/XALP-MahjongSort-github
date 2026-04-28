using System;
using UnityEngine;
#if UNITY_ANDROID
/// <summary>
/// 埋点最小示例：Track、EnableAutoTrack
/// </summary>
public class AnalyticsExample : MonoBehaviour
{
    [Serializable]
    private class ExampleProps
    {
        public int level;
        public string result;
    }

    public void TrackExample()
    {
        var props = new ExampleProps { level = 1, result = "win" };
        var json = JsonUtility.ToJson(props);
        SDKAPI.Track("level_complete", json);
        Debug.Log("[Analytics] Track level_complete " + json);
    }

    public void EnableAutoTrack()
    {
        SDKAPI.EnableAutoTrack();
        Debug.Log("[Analytics] EnableAutoTrack");
    }
}
#endif



