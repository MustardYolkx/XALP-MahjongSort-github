#if UNITY_ANDROID

using UnityEngine;

public partial class SDKAPI
{
    private static AndroidJavaClass _androidAPI = new AndroidJavaClass("com.kaboom.casual.api");
}

#endif
