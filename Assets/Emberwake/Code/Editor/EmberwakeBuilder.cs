using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace Emberwake.EditorTools
{
    /// <summary>
    /// Local Android build entry points. These produce APKs, not AABs, because the
    /// vertical slice is tested by sideloading onto a physical device.
    /// </summary>
    public static class EmberwakeBuilder
    {
        private const string BuildFolder = "Builds/Android";
        private const string DevelopmentApk = BuildFolder + "/Emberwake-dev.apk";
        private const string ReleaseApk = BuildFolder + "/Emberwake-release.apk";

        [MenuItem("Emberwake/Build/Build Development APK", priority = 20)]
        public static void BuildDevelopmentApk()
        {
            BuildApk(development: true);
        }

        [MenuItem("Emberwake/Build/Build Release APK", priority = 21)]
        public static void BuildReleaseApk()
        {
            BuildApk(development: false);
        }

        private static void BuildApk(bool development)
        {
            if (!EmberwakeProjectSettings.ValidateSetup(showDialog: true))
            {
                Debug.LogError("[Emberwake] Build cancelled: setup validation failed.");
                return;
            }

            if (!EnsureAndroidTarget())
            {
                return;
            }

            string[] scenes = GetEnabledScenes();
            if (scenes.Length == 0)
            {
                Debug.LogError("[Emberwake] No enabled scenes in Build Settings. Create the Boot scene first.");
                return;
            }

            Directory.CreateDirectory(BuildFolder);

            string outputPath = development ? DevelopmentApk : ReleaseApk;
            if (File.Exists(outputPath))
            {
                File.Delete(outputPath);
            }

            PlayerSettings.SetIl2CppCompilerConfiguration(
                NamedBuildTarget.Android,
                development ? Il2CppCompilerConfiguration.Debug : Il2CppCompilerConfiguration.Release);

            EditorUserBuildSettings.buildAppBundle = false;
            EditorUserBuildSettings.exportAsGoogleAndroidProject = false;

            var options = new BuildPlayerOptions
            {
                scenes = scenes,
                locationPathName = outputPath,
                target = BuildTarget.Android,
                targetGroup = BuildTargetGroup.Android,
                options = development
                    ? BuildOptions.Development | BuildOptions.AllowDebugging
                    : BuildOptions.None
            };

            Debug.Log($"[Emberwake] Building {(development ? "development" : "release")} APK: {outputPath}");
            BuildReport report = BuildPipeline.BuildPlayer(options);
            BuildSummary summary = report.summary;

            if (summary.result == BuildResult.Succeeded)
            {
                Debug.Log(
                    $"[Emberwake] Build succeeded: {outputPath}\n" +
                    $"Size: {summary.totalSize / (1024f * 1024f):0.0} MB | " +
                    $"Errors: {summary.totalErrors} | Warnings: {summary.totalWarnings}\n" +
                    "Install on a physical ARM64 device with:\n" +
                    $"adb install -r \"{Path.GetFullPath(outputPath)}\"");
            }
            else
            {
                Debug.LogError(
                    $"[Emberwake] Build {summary.result}: {summary.totalErrors} errors, " +
                    $"{summary.totalWarnings} warnings. See the Console for the first error.");
            }
        }

        private static bool EnsureAndroidTarget()
        {
            if (EditorUserBuildSettings.activeBuildTarget == BuildTarget.Android)
            {
                return true;
            }

            Debug.Log("[Emberwake] Switching active build target to Android...");
            bool switched = EditorUserBuildSettings.SwitchActiveBuildTarget(
                BuildTargetGroup.Android,
                BuildTarget.Android);

            if (!switched)
            {
                Debug.LogError(
                    "[Emberwake] Could not switch to Android. Install Android Build Support " +
                    "(SDK, NDK, OpenJDK) from Unity Hub, then try again.");
            }

            return switched;
        }

        private static string[] GetEnabledScenes()
        {
            var scenes = new List<string>();
            foreach (EditorBuildSettingsScene scene in EditorBuildSettings.scenes)
            {
                if (scene.enabled)
                {
                    scenes.Add(scene.path);
                }
            }

            return scenes.ToArray();
        }
    }
}
