using UnityEngine;
using UnityEngine.Networking;
using System;
using System.Collections;
using System.Security.Cryptography;
using System.Text;

public class TimeManager : MonoBehaviour
{
    public static TimeManager Instance;

    [Header("配置")]
    private const string TimeApiUrl = "https://worldtimeapi.org/api/timezone/Etc/UTC";
    private const string LastExitKey = "Secure_LastExitTime";
    private const string SecretKey = "Your_Secret_Key_999";

    // 新增：目标时区偏移（例如：8 代表北京时间 UTC+8，0 代表 UTC 时间）
    public const int TargetTimeZoneOffset = -5;

    private long _serverTimestamp;
    private float _syncRealtime;
    private bool _isInitialized = false;

    void Awake()
    {
        if (Instance == null) { Instance = this; DontDestroyOnLoad(gameObject); }
        else { Destroy(gameObject); }
    }

    void Start()
    {
        StartCoroutine(InitSync());
    }

    public IEnumerator InitSync()
    {
        using (UnityWebRequest webRequest = UnityWebRequest.Get(TimeApiUrl))
        {
            webRequest.timeout = 5;
            yield return webRequest.SendWebRequest();

            if (webRequest.result == UnityWebRequest.Result.Success)
            {
                _serverTimestamp = ParseUnixTime(webRequest.downloadHandler.text);
                _syncRealtime = Time.realtimeSinceStartup;
                _isInitialized = true;

                if (_serverTimestamp < GetLastExitTime())
                {
                    Debug.LogWarning("检测到时间回拨风险！");
                }
            }
        }
    }

    public long GetCurrentUnixTime()
    {
        if (!_isInitialized) return (long)DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        float elapsed = Time.realtimeSinceStartup - _syncRealtime;
        return _serverTimestamp + (long)elapsed;
    }

    /// <summary>
    /// 获取指定时区的当前 DateTime（不再受玩家手机本地时区影响）
    /// </summary>
    public DateTime GetFixedZoneDateTime()
    {
        long now = GetCurrentUnixTime();
        // 先转为标准 UTC，再手动加上偏移量
        return DateTimeOffset.FromUnixTimeSeconds(now).UtcDateTime.AddHours(TargetTimeZoneOffset);
    }

    /// <summary>
    /// 判断是否是新的一天（基于固定时区 0 点）
    /// </summary>
    public bool IsNewDayFixed(long lastTimestamp)
    {
        // 将上次记录的戳转为目标时区的日期部分
        DateTime lastDate = DateTimeOffset.FromUnixTimeSeconds(lastTimestamp).UtcDateTime.AddHours(TargetTimeZoneOffset).Date;
        DateTime currentDate = GetFixedZoneDateTime().Date;

        return currentDate > lastDate;
    }

    // --- 存档与安全逻辑保持不变 ---
    void OnApplicationPause(bool pauseStatus) { if (pauseStatus) SaveExitTime(); }
    void OnApplicationQuit() { SaveExitTime(); }

    private void SaveExitTime()
    {
        long now = GetCurrentUnixTime();
        PlayerPrefs.SetString(LastExitKey, now.ToString());
        PlayerPrefs.SetString(LastExitKey + "_hash", GetMD5(now.ToString() + SecretKey));
        PlayerPrefs.Save();
    }

    private long GetLastExitTime()
    {
        string tsStr = PlayerPrefs.GetString(LastExitKey, "0");
        string savedHash = PlayerPrefs.GetString(LastExitKey + "_hash", "");
        if (string.IsNullOrEmpty(tsStr) || GetMD5(tsStr + SecretKey) != savedHash) return 0;
        return long.Parse(tsStr);
    }

    private long ParseUnixTime(string json)
    {
        try
        {
            int start = json.IndexOf("\"unixtime\":") + 11;
            int end = json.IndexOf(",", start);
            return long.Parse(json.Substring(start, end - start));
        }
        catch { return (long)DateTimeOffset.UtcNow.ToUnixTimeSeconds(); }
    }

    private string GetMD5(string input)
    {
        using (MD5 md5 = MD5.Create())
        {
            byte[] bytes = md5.ComputeHash(Encoding.UTF8.GetBytes(input));
            StringBuilder sb = new StringBuilder();
            foreach (var b in bytes) sb.Append(b.ToString("x2"));
            return sb.ToString();
        }
    }

    /// <summary>
    /// 判断是否是新的一周（基于固定时区 周一 0 点刷新）
    /// </summary>
    public bool IsNewWeekFixed(long lastTimestamp)
    {
        DateTime lastDate = DateTimeOffset.FromUnixTimeSeconds(lastTimestamp).UtcDateTime.AddHours(TargetTimeZoneOffset);
        DateTime currentDate = GetFixedZoneDateTime();

        // 计算上次记录时间所属周的周一（目标时区）
        // DayOfWeek.Sunday 为 0，周一为 1，以此类推
        int lastDaysSinceMonday = ((int)lastDate.DayOfWeek + 6) % 7;
        DateTime lastMonday = lastDate.AddDays(-lastDaysSinceMonday).Date;

        // 计算当前时间所属周的周一（目标时区）
        int currentDaysSinceMonday = ((int)currentDate.DayOfWeek + 6) % 7;
        DateTime currentMonday = currentDate.AddDays(-currentDaysSinceMonday).Date;

        return currentMonday > lastMonday;
    }

    /// <summary>
    /// 判断是否是新的一月（基于固定时区 每月1号 0 点刷新）
    /// </summary>
    public bool IsNewMonthFixed(long lastTimestamp)
    {
        DateTime lastDate = DateTimeOffset.FromUnixTimeSeconds(lastTimestamp).UtcDateTime.AddHours(TargetTimeZoneOffset);
        DateTime currentDate = GetFixedZoneDateTime();

        if (currentDate.Year > lastDate.Year) return true;
        return currentDate.Year == lastDate.Year && currentDate.Month > lastDate.Month;
    }
}