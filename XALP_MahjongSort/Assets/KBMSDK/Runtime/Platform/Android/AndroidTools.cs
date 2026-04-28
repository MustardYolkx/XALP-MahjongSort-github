#if UNITY_ANDROID

public class AndroidTools : BaseTools
{
    public void Vibration()
    {
        SDKAPI.Vibration();

    }
    public float GetRuntimeMemory()
    {
        return SDKAPI.GetRuntimeMemory();
    }
}

#endif