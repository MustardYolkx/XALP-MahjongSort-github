#if UNITY_IOS
using System.Runtime.InteropServices;

public partial class SDKAPIiOS
{
    public static void Vibration()
    {
        vibrate();
    }

    public static long GetRuntimeMemory()
    {
        return getRuntimeMemory();
    }

    public static void SendEmail(string receiverAddress)
    {
        sendEmail(receiverAddress);
    }

    public static void LaunchReviewFlow()
    {
        launchReviewFlow();
    }

    [DllImport("__Internal")]
    private static extern void vibrate();
    
    [DllImport("__Internal")]
    private static extern long getRuntimeMemory();

    [DllImport("__Internal")]
    private static extern void sendEmail(string receiverAddress);

    [DllImport("__Internal")]
    private static extern void launchReviewFlow();
}
#endif
