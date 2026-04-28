using System;
using System.IO;
using System.IO.Compression;
using System.Text;
using System.Text.RegularExpressions;
using UnityEngine;
using CompressionLevel = System.IO.Compression.CompressionLevel;

/// <summary>
/// Utilities to upsert/remove Android values in Plugins/Android strings.xml and AndroidManifest.xml
/// </summary>
public static class KBMAndroidConfigUtil
{
    public const string PluginsAndroidDir = "Assets/Plugins/Android";
    public const string ManifestPath = PluginsAndroidDir + "/AndroidManifest.xml";
    public const string ResValuesDir = PluginsAndroidDir + "/res/values";
    public const string StringsXmlPath = ResValuesDir + "/strings.xml";
    private const string AarPath = "Assets/KBMSDK/Runtime/Plugins/Android/kbmsdklib-debug.aar";
    private const string AarStringsEntry = "res/values/strings.xml";
    private const string DefaultStringsXml = "<?xml version=\"1.0\" encoding=\"utf-8\"?>\n<resources>\n</resources>\n";
    
    public static void EnsureResStructure()
    {
        if (!Directory.Exists(ResValuesDir))
        {
            Directory.CreateDirectory(ResValuesDir);
        }   
    }

    // Generic helpers
    public static void UpsertString(string name, string value)
    {
        EnsureResStructure();
        if (!File.Exists(StringsXmlPath))
        {
            var initial = new StringBuilder();
            initial.AppendLine("<?xml version=\"1.0\" encoding=\"utf-8\"?>");
            initial.AppendLine("<resources>");
            initial.AppendLine("</resources>");
            File.WriteAllText(StringsXmlPath, initial.ToString(), new UTF8Encoding(false));
        }
        var text = File.ReadAllText(StringsXmlPath, Encoding.UTF8);
        text = UpsertStringEntry(text, name, value);
        File.WriteAllText(StringsXmlPath, text, new UTF8Encoding(false));
    }

    public static void RemoveString(string name)
    {
        if (!File.Exists(StringsXmlPath)) return;
        var text = File.ReadAllText(StringsXmlPath, Encoding.UTF8);
        text = RemoveStringEntry(text, name);
        File.WriteAllText(StringsXmlPath, text, new UTF8Encoding(false));
    }

    private static string UpsertStringEntry(string xmlText, string name, string value)
    {
        // Preserve indentation as 4 spaces inside <resources>
        var pattern = new Regex($@"<string\s+name=""{Regex.Escape(name)}"">.*?</string>", RegexOptions.Singleline);
        var replacement = $"    <string name=\"{name}\">{SecurityElementEscape(value)}</string>";

        if (pattern.IsMatch(xmlText))
        {
            return pattern.Replace(xmlText, replacement);
        }

        // Insert before closing </resources>
        var insertIndex = xmlText.LastIndexOf("</resources>", StringComparison.Ordinal);
        if (insertIndex >= 0)
        {
            var prefix = xmlText.Substring(0, insertIndex);
            var suffix = xmlText.Substring(insertIndex);
            if (!prefix.EndsWith("\n")) prefix += "\n";
            prefix += replacement + "\n";
            return prefix + suffix;
        }

        // Fallback: append entry
        if (!xmlText.EndsWith("\n")) xmlText += "\n";
        return xmlText + replacement + "\n";
    }

    private static string RemoveStringEntry(string xmlText, string name)
    {
        var pattern = new Regex($@"\n?\s*<string\s+name=""{Regex.Escape(name)}"">.*?</string>\s*\n?", RegexOptions.Singleline);
        return pattern.Replace(xmlText, "");
    }

    private static void ModifyAarStringsXml(Func<string, string> transformer)
    {
        if (!File.Exists(AarPath))
        {
            Debug.LogError($"KBMSDK: AAR not found at {AarPath}, cannot update channel strings (Facebook/AppLovin).");
            return;
        }

        var tempPath = Path.GetTempFileName();

        try
        {
            string targetContent = DefaultStringsXml;

            using (var sourceStream = File.OpenRead(AarPath))
            using (var sourceArchive = new ZipArchive(sourceStream, ZipArchiveMode.Read, true))
            {
                var existingEntry = sourceArchive.GetEntry(AarStringsEntry);
                if (existingEntry != null)
                {
                    using (var reader = new StreamReader(existingEntry.Open(), Encoding.UTF8))
                    {
                        targetContent = reader.ReadToEnd();
                    }
                }

                targetContent = transformer(targetContent);

                using (var tempStream = File.Open(tempPath, FileMode.Create, FileAccess.ReadWrite))
                using (var destArchive = new ZipArchive(tempStream, ZipArchiveMode.Create, true))
                {
                    foreach (var entry in sourceArchive.Entries)
                    {
                        if (entry.FullName.Equals(AarStringsEntry, StringComparison.Ordinal))
                        {
                            continue;
                        }
                        CopyZipEntry(entry, destArchive);
                    }

                    var newEntry = destArchive.CreateEntry(AarStringsEntry, CompressionLevel.Optimal);
                    newEntry.LastWriteTime = DateTimeOffset.Now;
                    using (var writer = new StreamWriter(newEntry.Open(), new UTF8Encoding(false)))
                    {
                        writer.Write(targetContent);
                    }
                }
            }

            File.Copy(tempPath, AarPath, true);
        }
        catch (Exception ex)
        {
            Debug.LogError($"KBMSDK: Failed to update AAR strings.xml - {ex}");
        }
        finally
        {
            if (File.Exists(tempPath))
            {
                File.Delete(tempPath);
            }
        }
    }

    private static void CopyZipEntry(ZipArchiveEntry sourceEntry, ZipArchive destinationArchive)
    {
        var newEntry = destinationArchive.CreateEntry(sourceEntry.FullName, CompressionLevel.Optimal);
        newEntry.LastWriteTime = sourceEntry.LastWriteTime;
        using (var sourceStream = sourceEntry.Open())
        using (var destStream = newEntry.Open())
        {
            sourceStream.CopyTo(destStream);
        }
    }

    public static void UpsertFacebookStringsInAar(string appId, string clientToken)
    {
        ModifyAarStringsXml(text =>
        {
            text = UpsertStringEntry(text, "facebook_app_id", appId);
            text = UpsertStringEntry(text, "facebook_client_token", clientToken);
            text = UpsertStringEntry(text, "fb_login_protocol_scheme", "fb" + appId);
            return text;
        });
    }

    public static void RemoveFacebookStringsInAar()
    {
        ModifyAarStringsXml(text =>
        {
            text = RemoveStringEntry(text, "facebook_app_id");
            text = RemoveStringEntry(text, "facebook_client_token");
            text = RemoveStringEntry(text, "fb_login_protocol_scheme");
            return text;
        });
    }

    /// <summary>
    /// 将 AppLovin SDK Key 写入 AAR 内 res/values/strings.xml（与 Facebook 相同方式）
    /// </summary>
    public static void UpsertAppLovinStringsInAar(string applovinSdkKey)
    {
        ModifyAarStringsXml(text =>
        {
            text = UpsertStringEntry(text, "applovin_sdk_key", applovinSdkKey ?? string.Empty);
            return text;
        });
    }

    public static void RemoveAppLovinStringsInAar()
    {
        ModifyAarStringsXml(text =>
        {
            text = RemoveStringEntry(text, "applovin_sdk_key");
            return text;
        });
    }

    /// <summary>将 Google 登录用的 Web Client ID 写入 AAR strings.xml，供原生侧 fallback 读取。</summary>
    public static void UpsertGoogleWebClientIdInAar(string googleWebClientId)
    {
        ModifyAarStringsXml(text =>
        {
            text = UpsertStringEntry(text, "google_web_client_id", googleWebClientId ?? string.Empty);
            return text;
        });
    }

    public static void RemoveGoogleWebClientIdFromAar()
    {
        ModifyAarStringsXml(text =>
        {
            text = RemoveStringEntry(text, "google_web_client_id");
            return text;
        });
    }

    public static void UpsertAppLovinMetaDataInManifest()
    {
        if (!File.Exists(ManifestPath))
        {
            var sb = new StringBuilder();
            sb.AppendLine("<?xml version=\"1.0\" encoding=\"utf-8\"?>");
            sb.AppendLine("<manifest");
            sb.AppendLine("    xmlns:android=\"http://schemas.android.com/apk/res/android\"");
            sb.AppendLine("    xmlns:tools=\"http://schemas.android.com/tools\"> ");
            sb.AppendLine("    <application>");
            sb.AppendLine("    </application>");
            sb.AppendLine("</manifest>");
            File.WriteAllText(ManifestPath, sb.ToString(), new UTF8Encoding(false));
        }
        var manifest = File.ReadAllText(ManifestPath, Encoding.UTF8);
        if (!manifest.Contains("<application"))
        {
            var insertPos = manifest.IndexOf("</manifest>", StringComparison.Ordinal);
            if (insertPos >= 0)
            {
                var prefix = manifest.Substring(0, insertPos);
                var suffix = manifest.Substring(insertPos);
                if (!prefix.EndsWith("\n")) prefix += "\n";
                prefix += "    <application>\n    </application>\n";
                manifest = prefix + suffix;
            }
        }
        manifest = UpsertMetaData(manifest, "applovin.sdk.key", "@string/applovin_sdk_key");
        File.WriteAllText(ManifestPath, manifest, new UTF8Encoding(false));
    }

    public static void RemoveAppLovinMetaDataFromManifest()
    {
        if (!File.Exists(ManifestPath)) return;
        var manifest = File.ReadAllText(ManifestPath, Encoding.UTF8);
        manifest = RemoveMetaData(manifest, "applovin.sdk.key");
        File.WriteAllText(ManifestPath, manifest, new UTF8Encoding(false));
    }

    /// <summary>AdMob App ID 写入 AAR strings.xml 与 AndroidManifest，满足 Google Mobile Ads SDK 要求，避免启动崩溃。</summary>
    public static void UpsertAdMobStringsInAar(string admobAppId)
    {
        ModifyAarStringsXml(text =>
        {
            text = UpsertStringEntry(text, "admob_app_id", admobAppId ?? string.Empty);
            return text;
        });
    }

    public static void RemoveAdMobStringsInAar()
    {
        ModifyAarStringsXml(text =>
        {
            text = RemoveStringEntry(text, "admob_app_id");
            return text;
        });
    }

    public static void UpsertAdMobMetaDataInManifest()
    {
        if (!File.Exists(ManifestPath))
        {
            var sb = new StringBuilder();
            sb.AppendLine("<?xml version=\"1.0\" encoding=\"utf-8\"?>");
            sb.AppendLine("<manifest");
            sb.AppendLine("    xmlns:android=\"http://schemas.android.com/apk/res/android\"");
            sb.AppendLine("    xmlns:tools=\"http://schemas.android.com/tools\"> ");
            sb.AppendLine("    <application>");
            sb.AppendLine("    </application>");
            sb.AppendLine("</manifest>");
            File.WriteAllText(ManifestPath, sb.ToString(), new UTF8Encoding(false));
        }
        var manifest = File.ReadAllText(ManifestPath, Encoding.UTF8);
        if (!manifest.Contains("<application"))
        {
            var insertPos = manifest.IndexOf("</manifest>", StringComparison.Ordinal);
            if (insertPos >= 0)
            {
                var prefix = manifest.Substring(0, insertPos);
                var suffix = manifest.Substring(insertPos);
                if (!prefix.EndsWith("\n")) prefix += "\n";
                prefix += "    <application>\n    </application>\n";
                manifest = prefix + suffix;
            }
        }
        manifest = UpsertMetaData(manifest, "com.google.android.gms.ads.APPLICATION_ID", "@string/admob_app_id");
        File.WriteAllText(ManifestPath, manifest, new UTF8Encoding(false));
    }

    public static void RemoveAdMobMetaDataFromManifest()
    {
        if (!File.Exists(ManifestPath)) return;
        var manifest = File.ReadAllText(ManifestPath, Encoding.UTF8);
        manifest = RemoveMetaData(manifest, "com.google.android.gms.ads.APPLICATION_ID");
        File.WriteAllText(ManifestPath, manifest, new UTF8Encoding(false));
    }

    public static void UpsertFacebookMetaDataInManifest()
    {
        if (!File.Exists(ManifestPath))
        {
            // Create a minimal manifest if missing to avoid failing the apply step
            var sb = new StringBuilder();
            sb.AppendLine("<?xml version=\"1.0\" encoding=\"utf-8\"?>");
            sb.AppendLine("<manifest");
            sb.AppendLine("    xmlns:android=\"http://schemas.android.com/apk/res/android\"");
            sb.AppendLine("    xmlns:tools=\"http://schemas.android.com/tools\"> ");
            sb.AppendLine("    <application>");
            sb.AppendLine("    </application>");
            sb.AppendLine("</manifest>");
            File.WriteAllText(ManifestPath, sb.ToString(), new UTF8Encoding(false));
        }

        var manifest = File.ReadAllText(ManifestPath, Encoding.UTF8);

        // Ensure <application> exists
        if (!manifest.Contains("<application"))
        {
            var insertPos = manifest.IndexOf("</manifest>", StringComparison.Ordinal);
            if (insertPos >= 0)
            {
                var prefix = manifest.Substring(0, insertPos);
                var suffix = manifest.Substring(insertPos);
                if (!prefix.EndsWith("\n")) prefix += "\n";
                prefix += "    <application>\n    </application>\n";
                manifest = prefix + suffix;
            }
        }

        manifest = UpsertMetaData(manifest, "com.facebook.sdk.ApplicationId", "@string/facebook_app_id");
        manifest = UpsertMetaData(manifest, "com.facebook.sdk.ClientToken", "@string/facebook_client_token");

        File.WriteAllText(ManifestPath, manifest, new UTF8Encoding(false));
    }

    public static void RemoveFacebookMetaDataFromManifest()
    {
        if (!File.Exists(ManifestPath)) return;
        var manifest = File.ReadAllText(ManifestPath, Encoding.UTF8);
        manifest = RemoveMetaData(manifest, "com.facebook.sdk.ApplicationId");
        manifest = RemoveMetaData(manifest, "com.facebook.sdk.ClientToken");
        File.WriteAllText(ManifestPath, manifest, new UTF8Encoding(false));
    }

    // Generic helpers
    public static void UpsertMetaData(string name, string value)
    {
        if (!File.Exists(ManifestPath))
        {
            var sb = new StringBuilder();
            sb.AppendLine("<?xml version=\"1.0\" encoding=\"utf-8\"?>");
            sb.AppendLine("<manifest");
            sb.AppendLine("    xmlns:android=\"http://schemas.android.com/apk/res/android\"");
            sb.AppendLine("    xmlns:tools=\"http://schemas.android.com/tools\"> ");
            sb.AppendLine("    <application>");
            sb.AppendLine("    </application>");
            sb.AppendLine("</manifest>");
            File.WriteAllText(ManifestPath, sb.ToString(), new UTF8Encoding(false));
        }
        var manifest = File.ReadAllText(ManifestPath, Encoding.UTF8);
        manifest = UpsertMetaData(manifest, name, value);
        File.WriteAllText(ManifestPath, manifest, new UTF8Encoding(false));
    }

    public static void RemoveMetaData(string name)
    {
        if (!File.Exists(ManifestPath)) return;
        var manifest = File.ReadAllText(ManifestPath, Encoding.UTF8);
        manifest = RemoveMetaData(manifest, name);
        File.WriteAllText(ManifestPath, manifest, new UTF8Encoding(false));
    }

    private static string UpsertMetaData(string manifestText, string name, string value)
    {
        // Try to locate <application ...> ... </application>
        var appOpenIdx = manifestText.IndexOf("<application", StringComparison.Ordinal);
        var appCloseIdx = manifestText.IndexOf("</application>", StringComparison.Ordinal);
        if (appOpenIdx < 0 || appCloseIdx < 0 || appCloseIdx <= appOpenIdx)
        {
            return manifestText;
        }

        var appSection = manifestText.Substring(appOpenIdx, appCloseIdx - appOpenIdx);

        var metaPattern = new Regex($@"<meta-data\s+android:name=""{Regex.Escape(name)}""[^>]*/>" , RegexOptions.Singleline);
        var metaLine = $"        <meta-data android:name=\"{name}\" android:value=\"{value}\"/>";

        if (metaPattern.IsMatch(appSection))
        {
            appSection = metaPattern.Replace(appSection, metaLine);
        }
        else
        {
            if (!appSection.EndsWith("\n")) appSection += "\n";
            appSection += metaLine + "\n";
        }

        // Replace back into manifest
        var prefix = manifestText.Substring(0, appOpenIdx);
        var suffix = manifestText.Substring(appOpenIdx + (appCloseIdx - appOpenIdx));
        return prefix + appSection + suffix;
    }

    private static string RemoveMetaData(string manifestText, string name)
    {
        var appOpenIdx = manifestText.IndexOf("<application", StringComparison.Ordinal);
        var appCloseIdx = manifestText.IndexOf("</application>", StringComparison.Ordinal);
        if (appOpenIdx < 0 || appCloseIdx < 0 || appCloseIdx <= appOpenIdx)
        {
            return manifestText;
        }

        var appSection = manifestText.Substring(appOpenIdx, appCloseIdx - appOpenIdx);
        var metaPattern = new Regex($@"\n?\s*<meta-data\s+android:name=""{Regex.Escape(name)}""[^>]*/>\s*\n?", RegexOptions.Singleline);
        appSection = metaPattern.Replace(appSection, "");

        var prefix = manifestText.Substring(0, appOpenIdx);
        var suffix = manifestText.Substring(appOpenIdx + (appCloseIdx - appOpenIdx));
        return prefix + appSection + suffix;
    }

    private static string SecurityElementEscape(string str)
    {
        if (string.IsNullOrEmpty(str)) return string.Empty;
        return str.Replace("&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("\"", "&quot;").Replace("'", "&apos;");
    }
}


