#if UNITY_ANDROID
public partial class SDKAPI
{
    #region ************************* APM **************************


    public static void Vibration()
    {
        long ms = 200;
        _androidAPI?.CallStatic("Vibrate", ms);
    }


    /**
     * 获取运行时内存占用情况（单位：MB）
     * @return
     */
    public static float GetRuntimeMemory()
    {
        return _androidAPI?.CallStatic<float>("GetRuntimeMemory") ?? 0.0f;
    }

    #endregion
}
#endif