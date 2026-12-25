using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.Build;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Emberwake.EditorTools
{
    /// <summary>
    /// One-click Android/quality configuration plus a strict validator. The menu
    /// items are intentionally separate so a developer can inspect each change.
    /// </summary>
    public static class EmberwakeProjectSettings
    {
        public const string BundleIdentifier = "com.yourstudio.emberwake";
        public const string BootScenePath = "Assets/Emberwake/Scenes/Boot.unity";
        public const string UrpLowPath = "Assets/Emberwake/Settings/Rendering/URP_Low.asset";
        public const string UrpMediumPath = "Assets/Emberwake/Settings/Rendering/URP_Medium.asset";
        public const string UrpHighPath = "Assets/Emberwake/Settings/Rendering/URP_High.asset";

        private const string MenuRoot = "Emberwake/Setup/";

        [MenuItem(MenuRoot + "1. Apply Android Project Settings", priority = 1)]
        public static void ApplyAndroidProjectSettings()
        {
            PlayerSettings.companyName = "Emberwake Studio";
            PlayerSettings.productName = "Emberwake";
            PlayerSettings.bundleVersion = "0.1.0";
            PlayerSettings.colorSpace = ColorSpace.Linear;

            PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android, BundleIdentifier);
            PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
            PlayerSettings.SetManagedStrippingLevel(NamedBuildTarget.Android, ManagedStrippingLevel.Medium);
            PlayerSettings.SetIl2CppCompilerConfiguration(NamedBuildTarget.Android, Il2CppCompilerConfiguration.Release);

            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
            PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel26;
            PlayerSettings.Android.targetSdkVersion = AndroidSdkVersions.AndroidApiLevelAuto;
            PlayerSettings.Android.bundleVersionCode = 1;
            PlayerSettings.Android.renderOutsideSafeArea = false;

            PlayerSettings.defaultInterfaceOrientation = UIOrientation.AutoRotation;
            PlayerSettings.allowedAutorotateToPortrait = false;
            PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;
            PlayerSettings.allowedAutorotateToLandscapeLeft = true;
            PlayerSettings.allowedAutorotateToLandscapeRight = true;

            PlayerSettings.SetUseDefaultGraphicsAPIs(BuildTarget.Android, false);
            PlayerSettings.SetGraphicsAPIs(BuildTarget.Android, new[]
            {
                GraphicsDeviceType.Vulkan,
                GraphicsDeviceType.OpenGLES3
            });

            PlayerSettings.gcIncremental = true;
            QualitySettings.vSyncCount = 0;

            EditorUserBuildSettings.buildAppBundle = false;
            EditorUserBuildSettings.exportAsGoogleAndroidProject = false;

            AssetDatabase.SaveAssets();

            Debug.Log(
                "[Emberwake] Android project settings applied: Linear color, IL2CPP, ARM64, " +
                "min API 26, Vulkan first, landscape-only auto-rotation, safe-area rendering off. " +
                "Next: create the three quality levels and assign the URP assets.");
        }

        [MenuItem(MenuRoot + "2. Assign URP Assets to Quality Levels", priority = 2)]
        public static void AssignUrpAssets()
        {
            var low = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(UrpLowPath);
            var medium = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(UrpMediumPath);
            var high = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(UrpHighPath);

            if (low == null || medium == null || high == null)
            {
                Debug.LogError(
                    "[Emberwake] Missing URP assets. Expected:\n" +
                    $"{UrpLowPath}\n{UrpMediumPath}\n{UrpHighPath}\n" +
                    "Duplicate the URP assets from the Universal 3D template and rename them exactly.");
                return;
            }

            bool lowAssigned = TryAssignUrp(GraphicsQualityServiceNames.Low, low);
            bool mediumAssigned = TryAssignUrp(GraphicsQualityServiceNames.Medium, medium);
            bool highAssigned = TryAssignUrp(GraphicsQualityServiceNames.High, high);

            AssetDatabase.SaveAssets();

            if (lowAssigned && mediumAssigned && highAssigned)
            {
                Debug.Log("[Emberwake] URP assets assigned to all three quality levels.");
            }
            else
            {
                Debug.LogError(
                    "[Emberwake] Could not assign every URP asset. Create quality levels named " +
                    "exactly 'Emberwake Low', 'Emberwake Medium' and 'Emberwake High' first.");
            }
        }

        private static bool TryAssignUrp(string qualityName, UniversalRenderPipelineAsset asset)
        {
            string[] names = QualitySettings.names;
            for (int i = 0; i < names.Length; i++)
            {
                if (!string.Equals(names[i], qualityName, StringComparison.Ordinal))
                {
                    continue;
                }

                QualitySettings.SetQualityLevel(i, applyExpensiveChanges: false);
                QualitySettings.renderPipeline = asset;
                Debug.Log($"[Emberwake] Assigned {asset.name} to quality level {i} ({qualityName}).");
                return true;
            }

            Debug.LogError($"[Emberwake] Quality level '{qualityName}' was not found.");
            return false;
        }

        [MenuItem(MenuRoot + "4. Validate Setup", priority = 4)]
        public static void ValidateSetupMenu()
        {
            ValidateSetup(showDialog: true);
        }

        public static bool ValidateSetup(bool showDialog)
        {
            var errors = new List<string>();
            var warnings = new List<string>();

            if (PlayerSettings.colorSpace != ColorSpace.Linear)
            {
                errors.Add("Color Space must be Linear (Project Settings > Player > Other Settings).");
            }

            if (PlayerSettings.GetScriptingBackend(NamedBuildTarget.Android) != ScriptingImplementation.IL2CPP)
            {
                errors.Add("Android scripting backend must be IL2CPP.");
            }

            if (PlayerSettings.Android.targetArchitectures != AndroidArchitecture.ARM64)
            {
                errors.Add("Android target architecture must be ARM64 only.");
            }

            if (PlayerSettings.Android.minSdkVersion < AndroidSdkVersions.AndroidApiLevel26)
            {
                errors.Add("Android minimum API level must be 26 or newer.");
            }

            GraphicsDeviceType[] apis = PlayerSettings.GetGraphicsAPIs(BuildTarget.Android);
            if (apis.Length == 0 || apis[0] != GraphicsDeviceType.Vulkan)
            {
                errors.Add("Android graphics API order must start with Vulkan (then OpenGLES3).");
            }

            if (PlayerSettings.Android.renderOutsideSafeArea)
            {
                errors.Add("Render Outside Safe Area should be disabled; the HUD uses SafeAreaFitter.");
            }

            if (PlayerSettings.defaultInterfaceOrientation != UIOrientation.AutoRotation ||
                !PlayerSettings.allowedAutorotateToLandscapeLeft ||
                !PlayerSettings.allowedAutorotateToLandscapeRight ||
                PlayerSettings.allowedAutorotateToPortrait)
            {
                errors.Add("Orientation must be landscape-only auto-rotation.");
            }

            if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.Android)
            {
                warnings.Add("The active build target is not Android. Switch it before building the APK.");
            }

#if !ENABLE_INPUT_SYSTEM
            errors.Add("Input System package is missing or Active Input Handling is not set to Input System.");
#endif
#if ENABLE_LEGACY_INPUT_MANAGER
            warnings.Add("Legacy Input Manager is still enabled. Set Active Input Handling to 'Input System Package (New)'.");
#endif

            ValidateQualityLevels(errors);
            ValidateBootScene(errors);

            if (string.Equals(PlayerSettings.GetApplicationIdentifier(NamedBuildTarget.Android), BundleIdentifier,
                    StringComparison.Ordinal))
            {
                warnings.Add("Bundle identifier is still the placeholder " + BundleIdentifier + "; change it before release.");
            }

            if (EditorUserBuildSettings.buildAppBundle)
            {
                warnings.Add("Build App Bundle is enabled. This workflow produces an APK; disable AAB for local device testing.");
            }

            string summary =
                $"Emberwake setup validation\n\n" +
                $"Errors: {errors.Count}\n" +
                (errors.Count > 0 ? string.Join("\n", errors) + "\n\n" : "") +
                $"Warnings: {warnings.Count}\n" +
                (warnings.Count > 0 ? string.Join("\n", warnings) : "None");

            if (errors.Count > 0)
            {
                Debug.LogError(summary);
            }
            else if (warnings.Count > 0)
            {
                Debug.LogWarning(summary);
            }
            else
            {
                Debug.Log(summary);
            }

            if (showDialog && !Application.isBatchMode)
            {
                EditorUtility.DisplayDialog(
                    errors.Count > 0 ? "Emberwake Setup: FAIL" : "Emberwake Setup: PASS",
                    summary,
                    "OK");
            }

            return errors.Count == 0;
        }

        private static void ValidateQualityLevels(List<string> errors)
        {
            string[] names = QualitySettings.names;
            int originalLevel = QualitySettings.GetQualityLevel();

            ValidateQualityLevel(names, GraphicsQualityServiceNames.Low, errors);
            ValidateQualityLevel(names, GraphicsQualityServiceNames.Medium, errors);
            ValidateQualityLevel(names, GraphicsQualityServiceNames.High, errors);

            QualitySettings.SetQualityLevel(originalLevel, applyExpensiveChanges: false);
        }

        private static void ValidateQualityLevel(
            string[] names,
            string qualityName,
            List<string> errors)
        {
            int index = Array.IndexOf(names, qualityName);
            if (index < 0)
            {
                errors.Add($"Quality level '{qualityName}' is missing. Create it in Project Settings > Quality.");
                return;
            }

            QualitySettings.SetQualityLevel(index, applyExpensiveChanges: false);
            RenderPipelineAsset pipeline = QualitySettings.renderPipeline;
            if (pipeline == null)
            {
                errors.Add($"Quality level '{qualityName}' has no Render Pipeline Asset assigned.");
            }
            else if (!(pipeline is UniversalRenderPipelineAsset))
            {
                errors.Add($"Quality level '{qualityName}' is not using a URP asset.");
            }
        }

        private static void ValidateBootScene(List<string> errors)
        {
            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(BootScenePath) == null)
            {
                errors.Add($"Boot scene not found at {BootScenePath}. Run Emberwake > Setup > Create Boot Test Scene.");
                return;
            }

            bool inBuild = false;
            foreach (EditorBuildSettingsScene scene in EditorBuildSettings.scenes)
            {
                if (scene.enabled && string.Equals(scene.path, BootScenePath, StringComparison.Ordinal))
                {
                    inBuild = true;
                    break;
                }
            }

            if (!inBuild)
            {
                errors.Add("Boot scene is not enabled in Build Settings.");
            }
        }

        /// <summary>
        /// Mirrors the runtime quality names without creating a dependency on the
        /// runtime assembly from the Editor folder.
        /// </summary>
        private static class GraphicsQualityServiceNames
        {
            public const string Low = "Emberwake Low";
            public const string Medium = "Emberwake Medium";
            public const string High = "Emberwake High";
        }
    }
}
