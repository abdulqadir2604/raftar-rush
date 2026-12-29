#if UNITY_EDITOR
using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace RaftarRush.Editor
{
    /// <summary>
    /// Command-line Android APK / AAB builder for Unity 6 CI and local batch builds (Section 10.2).
    /// </summary>
    public static class AndroidBuildScript
    {
        private const string PackageId = "com.raftarrush.game";
        private const string DefaultApkOutput = "Builds/Android/RaftarRush.apk";
        private const string DefaultAabOutput = "Builds/Android/RaftarRush.aab";

        [MenuItem("Raftar Rush/Build/Android APK (ARM64)")]
        public static void BuildApk()
        {
            BuildAndroid(buildAppBundle: false, outputPath: DefaultApkOutput);
        }

        [MenuItem("Raftar Rush/Build/Android App Bundle (AAB)")]
        public static void BuildAab()
        {
            BuildAndroid(buildAppBundle: true, outputPath: DefaultAabOutput);
        }

        public static void BuildFromCli()
        {
            string[] args = Environment.GetCommandLineArgs();
            bool isAab = args.Contains("-buildAab");
            string customOut = GetArgValue(args, "-customBuildPath");
            string outPath = string.IsNullOrWhiteSpace(customOut)
                ? (isAab ? DefaultAabOutput : DefaultApkOutput)
                : customOut;

            BuildAndroid(isAab, outPath);
        }

        private static void BuildAndroid(bool buildAppBundle, string outputPath)
        {
            PlayerSettings.SetApplicationIdentifier(UnityEditor.Build.NamedBuildTarget.Android, PackageId);
            PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel24;
            PlayerSettings.Android.targetSdkVersion = AndroidSdkVersions.AndroidApiLevel35;
            PlayerSettings.SetScriptingBackend(UnityEditor.Build.NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
            EditorUserBuildSettings.buildAppBundle = buildAppBundle;

            string dir = Path.GetDirectoryName(outputPath);
            if (!string.IsNullOrEmpty(dir))
            {
                Directory.CreateDirectory(dir);
            }

            string[] scenes = EditorBuildSettings.scenes
                .Where(s => s.enabled)
                .Select(s => s.path)
                .ToArray();

            if (scenes.Length == 0)
            {
                Debug.LogWarning("[RaftarRush] No enabled scenes in EditorBuildSettings; add Boot, MainMenu, and Gameplay scenes before releasing.");
            }

            var options = new BuildPlayerOptions
            {
                scenes = scenes,
                locationPathName = outputPath,
                target = BuildTarget.Android,
                options = BuildOptions.None
            };

            BuildReport report = BuildPipeline.BuildPlayer(options);
            if (report.summary.result != BuildResult.Succeeded)
            {
                throw new Exception($"Android build failed: {report.summary.result}");
            }

            Debug.Log($"[RaftarRush] Android build succeeded: {outputPath} ({report.summary.totalSize} bytes)");
        }

        private static string GetArgValue(string[] args, string key)
        {
            for (int i = 0; i < args.Length - 1; i++)
            {
                if (string.Equals(args[i], key, StringComparison.Ordinal))
                {
                    return args[i + 1];
                }
            }

            return null;
        }
    }
}
#endif
