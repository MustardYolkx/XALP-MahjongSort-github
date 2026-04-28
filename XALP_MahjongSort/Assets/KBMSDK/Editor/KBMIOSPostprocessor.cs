using System.IO;
using UnityEditor;
using UnityEditor.Callbacks;
using UnityEngine;
#if UNITY_IOS
using UnityEditor.iOS.Xcode;
#endif

/// <summary>
/// iOS build postprocessor: applies Facebook config to Info.plist from Editor JSON only.
/// No references to runtime SDK folders.
/// </summary>
public static class KBMIOSPostprocessor
{
    private const string ConfigPath = "Assets/KBMSDK/Editor/KBMChannelConfig.json";

    [PostProcessBuild(999)]
    public static void OnPostProcessBuild(BuildTarget target, string pathToBuiltProject)
    {
        if (target != BuildTarget.iOS) return;
        if (!File.Exists(ConfigPath)) return;

        var json = File.ReadAllText(ConfigPath);
        var cfg = JsonUtility.FromJson<ChannelCfg>(json);
        if (cfg == null) return;

#if UNITY_IOS
        var plistPath = Path.Combine(pathToBuiltProject, "Info.plist");
        if (!File.Exists(plistPath)) return;

        var plist = new PlistDocument();
        plist.ReadFromFile(plistPath);
        var root = plist.root;

        // Facebook
        if (cfg.enableFacebookLogin)
        {
            if (!string.IsNullOrEmpty(cfg.facebookAppId))
            {
                root.SetString("FacebookAppID", cfg.facebookAppId);

                // Ensure URL scheme fb<appId>
                var urlTypes = root.values.ContainsKey("CFBundleURLTypes")
                    ? root["CFBundleURLTypes"].AsArray()
                    : root.CreateArray("CFBundleURLTypes");
                var dict = urlTypes.AddDict();
                var schemes = dict.CreateArray("CFBundleURLSchemes");
                schemes.AddString("fb" + cfg.facebookAppId);
            }
            if (!string.IsNullOrEmpty(cfg.facebookClientToken))
            {
                root.SetString("FacebookClientToken", cfg.facebookClientToken);
            }
        }

        File.WriteAllText(plistPath, plist.WriteToString());
#endif
    }

    [System.Serializable]
    private class ChannelCfg
    {
        public bool enableFacebookLogin;
        public string facebookAppId;
        public string facebookClientToken;
    }
}



