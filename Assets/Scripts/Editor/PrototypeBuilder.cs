using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace TacticalDrill.Editor
{
    public static class PrototypeBuilder
    {
        private const string BuildDir = "Build/Android";
        private const string ScenePath = "Assets/Scenes/Main.unity";

        [MenuItem("Tactical Drill/Initialize Prototype Scene")]
        public static void InitializeScene()
        {
            if (!File.Exists(ScenePath))
            {
                Debug.LogError($"场景不存在：{ScenePath}");
                return;
            }

            EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            Debug.Log("原型场景已打开。");
        }

        public static void BuildApk()
        {
            EnsureOutputDirectory();
            EnsureAndroidPlayerSettings();

            string outputPath = Path.Combine(BuildDir, "TacticalDrill.apk");
            BuildPlayerOptions options = new BuildPlayerOptions
            {
                scenes = new[] { ScenePath },
                locationPathName = outputPath,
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
                Debug.LogError($"APK 构建失败：{summary.totalErrors} 个错误；输出：{summary.outputPath}");
                EditorApplication.Exit(1);
            }
        }

        [MenuItem("Tactical Drill/Export Android Gradle Project")]
        public static void ExportGradleProject()
        {
            EnsureOutputDirectory();
            EnsureAndroidPlayerSettings();
            PlayerSettings.Android.exportProject = true;

            BuildPlayerOptions options = new BuildPlayerOptions
            {
                scenes = new[] { ScenePath },
                locationPathName = Path.Combine(BuildDir, "AndroidGradleProject"),
                target = BuildTarget.Android,
                options = BuildOptions.AcceptExternalModificationsToPlayer
            };

            BuildPipeline.BuildPlayer(options);
            PlayerSettings.Android.exportProject = false;
        }

        private static void EnsureOutputDirectory()
        {
            if (!Directory.Exists(BuildDir))
            {
                Directory.CreateDirectory(BuildDir);
            }
        }

        private static void EnsureAndroidPlayerSettings()
        {
            PlayerSettings.companyName = "TacticalDrill";
            PlayerSettings.productName = "Tactical Drill";
            PlayerSettings.bundleVersion = "0.1.0";
            PlayerSettings.Android.bundleVersionCode = 1;
            PlayerSettings.Android.minSdkVersion = 24;
            PlayerSettings.Android.targetSdkVersion = 34;
            PlayerSettings.Android.applicationIdentifier = "com.example.tacticaldrill";
            PlayerSettings.Android.arm64 = true;
            PlayerSettings.Android.arm7 = true;
            PlayerSettings.Android.enablex86 = false;
            PlayerSettings.Android.enablex86_64 = false;
        }
    }
}
