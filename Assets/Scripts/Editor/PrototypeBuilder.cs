using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace TacticalDrill.Editor
{
    public static class PrototypeBuilder
    {
        private const string BuildDir = "Build/Android";

        [MenuItem("Tactical Drill/Initialize Prototype Scene")]
        public static void InitializeScene()
        {
            Debug.Log("原型场景需要在 Unity 编辑器中按 README 配置；当前脚本负责初始化基础目录和打包入口。");
        }

        [MenuItem("Tactical Drill/Build Android APK")]
        public static void BuildApk()
        {
            if (!Directory.Exists(BuildDir)) Directory.CreateDirectory(BuildDir);

            BuildPlayerOptions options = new BuildPlayerOptions
            {
                scenes = new[] { "Assets/Scenes/Main.unity" },
                locationPathName = Path.Combine(BuildDir, "TacticalDrill.apk"),
                target = BuildTarget.Android,
                options = BuildOptions.None
            };

            BuildReport report = BuildPipeline.BuildPlayer(options);
            BuildSummary summary = report.summary;

            if (summary.result == BuildResult.Succeeded)
            {
                Debug.Log($"APK 构建成功：{summary.outputPath}");
            }
            else
            {
                Debug.LogError($"APK 构建失败：{summary.totalErrors} 个错误");
            }
        }

        [MenuItem("Tactical Drill/Export Android Gradle Project")]
        public static void ExportGradleProject()
        {
            PlayerSettings.Android.exportProject = true;

            BuildPlayerOptions options = new BuildPlayerOptions
            {
                scenes = new[] { "Assets/Scenes/Main.unity" },
                locationPathName = Path.Combine(BuildDir, "AndroidGradleProject"),
                target = BuildTarget.Android,
                options = BuildOptions.AcceptExternalModificationsToPlayer
            };

            BuildPipeline.BuildPlayer(options);
            PlayerSettings.Android.exportProject = false;
        }
    }
}
