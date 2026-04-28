#if UNITY_ANDROID
public partial class SDKAPI
{
    #region ************************** Facebook App Events **************************

    /// <summary>
    /// 上报 Facebook 标准事件 AchievedLevel（达成关卡）。在玩家达成某关卡时调用，供 Meta 优化与归因使用。
    /// </summary>
    /// <param name="level">关卡号，如 10</param>
    public static void LogFacebookAchieveLevel(int level)
    {
        _androidAPI?.CallStatic("LogFacebookAchieveLevel", level);
    }

    #endregion
}
#endif
