#if UNITY_ANDROID && !UNITY_EDITOR_LINUX
using System.IO;
using UnityEditor;
using UnityEditor.Android;

namespace KBM.SDK.Editor
{
    /// <summary>
    /// 将 Unity 的 Android 构建指向 Gradle 8.13，与本地 Android Studio 工程 (android/) 一致，有助于避免 D8/dex 等版本差异问题。
    /// 注意：Unity 的「Gradle 路径」必须是 Gradle 安装目录（即包含 bin/gradle 的 gradle-8.13 文件夹），不能填 Android 工程根路径。
    /// 本脚本会在用户目录 .gradle/wrapper/dists 下自动查找已下载的 Gradle 8.13；若未找到，请先在本机执行一次 android 工程的 gradlew 构建。
    /// 使用方式：菜单 KBMSDK > Android > 使用 Gradle 8.13（与 AS 工程一致）
    /// </summary>
    public static class KBMGradlePathHelper
    {
        private const string GradleVersion = "8.13";
        private const string MenuUseGradle813 = "KBMSDK/Android/使用 Gradle 8.13（与 AS 工程一致）";
        private const string MenuClearGradlePath = "KBMSDK/Android/恢复 Unity 默认 Gradle";

        [MenuItem(MenuUseGradle813)]
        public static void SetGradlePathTo813()
        {
            string path = FindGradle813Installation();
            if (string.IsNullOrEmpty(path))
            {
                EditorUtility.DisplayDialog(
                    "未找到 Gradle 8.13",
                    "未在默认位置找到 Gradle 8.13。\n\n请先在 Android Studio 或命令行执行一次 android 工程的构建，例如：\n  cd <工程根>/android\n  .\\gradlew.bat assembleDebug\n\nGradle 8.13 会下载到：\n" + GetGradleDistsPath() + "\n\n然后再次执行本菜单。\n\n也可在 Edit > Preferences > External Tools > Android 中手动指定 Gradle 安装目录（指向包含 bin/gradle 的 gradle-8.13 文件夹）。",
                    "确定");
                return;
            }

            SetGradlePath(path);
            EditorUtility.DisplayDialog("已设置", "Gradle 路径已设为：\n" + path + "\n\n下次构建 Android 将使用此 Gradle 8.13。", "确定");
        }

        [MenuItem(MenuClearGradlePath)]
        public static void ClearGradlePath()
        {
            SetGradlePath(string.Empty);
            EditorUtility.DisplayDialog("已恢复", "已恢复为 Unity 内置 Gradle。", "确定");
        }

        private static void SetGradlePath(string path)
        {
            // Unity 2022: AndroidExternalToolsSettings.gradlePath (deprecated) 或 Gradle.path
            var type = typeof(AndroidExternalToolsSettings);
            var gradleType = type.GetNestedType("Gradle", System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static);
            if (gradleType != null)
            {
                var prop = gradleType.GetProperty("path", System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static);
                if (prop != null)
                {
                    prop.SetValue(null, path);
                    return;
                }
            }
            var legacyProp = type.GetProperty("gradlePath", System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static);
            if (legacyProp != null)
                legacyProp.SetValue(null, path);
        }

        /// <summary>
        /// 在用户目录 .gradle/wrapper/dists 下查找 gradle-8.13 解压后的目录（包含 bin/gradle 的文件夹）。
        /// </summary>
        public static string FindGradle813Installation()
        {
            string dists = GetGradleDistsPath();
            if (!Directory.Exists(dists))
                return null;

            // 查找 gradle-8.13-bin 或 gradle-8.13-all 等
            foreach (string dir in Directory.GetDirectories(dists))
            {
                string name = Path.GetFileName(dir);
                if (name.StartsWith("gradle-" + GradleVersion) && (name.EndsWith("-bin") || name.EndsWith("-all")))
                {
                    // 其下有一层 hash 目录，再下一层是 gradle-8.13
                    foreach (string hashDir in Directory.GetDirectories(dir))
                    {
                        string gradleRoot = Path.Combine(hashDir, "gradle-" + GradleVersion);
                        if (Directory.Exists(gradleRoot))
                        {
                            string binGradleBat = Path.Combine(gradleRoot, "bin", "gradle.bat");
                            string binGradle = Path.Combine(gradleRoot, "bin", "gradle");
                            if (File.Exists(binGradleBat) || File.Exists(binGradle))
                                return gradleRoot;
                        }
                    }
                }
            }
            return null;
        }

        private static string GetGradleDistsPath()
        {
            string userHome = System.Environment.GetFolderPath(System.Environment.SpecialFolder.UserProfile);
            return Path.Combine(userHome, ".gradle", "wrapper", "dists");
        }
    }
}
#endif
