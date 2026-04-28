using System;
using UnityEngine;

namespace KBM.SDK.Config
{
    public static class ChannelConfigLoader
    {
        private const string ResourcePath = "KBMChannelConfigRuntime";
        private static ChannelConfigData _cached;

        public static ChannelConfigData Load()
        {
            if (_cached != null) return _cached;

            var asset = Resources.Load<TextAsset>(ResourcePath);
            if (asset == null)
            {
                Debug.LogWarning($"KBMSDK ChannelConfig resource not found at Resources/{ResourcePath}.json");
                _cached = new ChannelConfigData();
                _cached.EnsureIntegrity();
                return _cached;
            }

            try
            {
                _cached = JsonUtility.FromJson<ChannelConfigData>(asset.text) ?? new ChannelConfigData();
            }
            catch (Exception ex)
            {
                Debug.LogError($"KBMSDK ChannelConfig parse failed: {ex}");
                _cached = new ChannelConfigData();
            }

            _cached.EnsureIntegrity();
            return _cached;
        }

#if UNITY_EDITOR
        public static void SetEditorOverride(ChannelConfigData data)
        {
            _cached = data;
        }
#endif
    }
}

