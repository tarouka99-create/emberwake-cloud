using UnityEditor;
using UnityEditor.Build;
using UnityEngine;

namespace Emberwake.EditorTools
{
    /// <summary>
    /// Entry point for Unity Build Automation (or any headless CI).
    /// Configure this as the Android target's Pre-Export Method:
    ///
    ///     Emberwake.EditorTools.CIBuild.Prepare
    ///
    /// It applies the Android player settings and regenerates the Boot test scene
    /// before Unity's build pipeline runs. The scene builder is deterministic, so
    /// the committed placeholder scene is replaced with the real URP test scene.
    /// </summary>
    public static class CIBuild
    {
        public static void Prepare()
        {
            Debug.Log("[Emberwake][CI] Preparing Android build...");

            // A headless build can run with a broken camera, so never call the
            // Interactive dialog paths. Create the scene first, then apply settings.
            EmberwakeSceneBuilder.CreateBootTestScene();
            EmberwakeProjectSettings.ApplyAndroidProjectSettings();

            // The scene builder inserts Boot at index 0. Keep only enabled scenes
            // that actually exist so Build Automation never sees a stale path.
            var buildScenes = new System.Collections.Generic.List<EditorBuildSettingsScene>(
                EditorBuildSettings.scenes);

            for (int i = buildScenes.Count - 1; i >= 0; i--)
            {
                EditorBuildSettingsScene scene = buildScenes[i];
                if (!scene.enabled)
                {
                    continue;
                }

                if (AssetDatabase.LoadAssetAtPath<SceneAsset>(scene.path) == null)
                {
                    Debug.LogWarning($"[Emberwake][CI] Removing missing build scene: {scene.path}");
                    buildScenes.RemoveAt(i);
                }
            }

            EditorBuildSettings.scenes = buildScenes.ToArray();

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            Debug.Log(
                $"[Emberwake][CI] Ready. Scenes={EditorBuildSettings.scenes.Length}, " +
                $"ARM64={PlayerSettings.Android.targetArchitectures}, " +
                $"IL2CPP={PlayerSettings.GetScriptingBackend(NamedBuildTarget.Android)}");
        }
    }
}
