#if UNITY_IOS
/// <summary>
/// System
/// </summary>
public class IOSTools : BaseTools
{
    public void Vibration()
    {
        SDKAPIiOS.Vibration();
    }

    public float GetRuntimeMemory()
    {
        return SDKAPIiOS.GetRuntimeMemory();
    }
}
#endif
