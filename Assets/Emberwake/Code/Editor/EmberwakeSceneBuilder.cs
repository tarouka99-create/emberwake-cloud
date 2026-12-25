using System.Collections.Generic;
using Emberwake.Core;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

namespace Emberwake.EditorTools
{
    /// <summary>
    /// Builds a small, deterministic URP test scene. It is deliberately made of
    /// primitives: Step 1 validates the pipeline, lighting, post-processing and
    /// Android build path before any production art exists.
    /// </summary>
    public static class EmberwakeSceneBuilder
    {
        private const string ScenePath = "Assets/Emberwake/Scenes/Boot.unity";
        private const string MaterialFolder = "Assets/Emberwake/Art/Materials";
        private const string RenderingFolder = "Assets/Emberwake/Settings/Rendering";

        [MenuItem("Emberwake/Setup/3. Create Boot Test Scene", priority = 3)]
        public static void CreateBootTestScene()
        {
            EnsureFolder("Assets/Emberwake/Scenes");
            EnsureFolder(MaterialFolder);
            EnsureFolder(RenderingFolder);

            if (!Application.isBatchMode && AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath) != null)
            {
                bool overwrite = EditorUtility.DisplayDialog(
                    "Rebuild Boot scene?",
                    "This replaces Assets/Emberwake/Scenes/Boot.unity and its test materials.\n\n" +
                    "Continue?",
                    "Rebuild",
                    "Cancel");

                if (!overwrite)
                {
                    return;
                }
            }

            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            CreateEnvironment();
            CreateCamera();
            CreateLighting();
            CreatePostProcessing();

            var bootstrapGo = new GameObject("GameBootstrap");
            bootstrapGo.AddComponent<GameBootstrap>();

            EditorSceneManager.SaveScene(scene, ScenePath);
            AddSceneToBuildSettings(ScenePath);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            if (!Application.isBatchMode)
            {
                EditorSceneManager.OpenScene(ScenePath);
                GameObject loadedBootstrap = GameObject.Find("GameBootstrap");
                if (loadedBootstrap != null)
                {
                    Selection.activeGameObject = loadedBootstrap;
                }
            }

            Debug.Log(
                $"[Emberwake] Boot test scene created at {ScenePath}. " +
                "Press Play, then build a development APK and run the Step 1 checklist.");
        }

        private static void CreateEnvironment()
        {
            Material groundMaterial = CreateLitMaterial(
                "M_TestGround",
                new Color(0.055f, 0.075f, 0.085f),
                metallic: 0.0f,
                smoothness: 0.18f);

            Material iceMaterial = CreateLitMaterial(
                "M_TestIce",
                new Color(0.42f, 0.62f, 0.72f),
                metallic: 0.0f,
                smoothness: 0.72f);

            Material ironMaterial = CreateLitMaterial(
                "M_TestIron",
                new Color(0.18f, 0.17f, 0.16f),
                metallic: 0.85f,
                smoothness: 0.35f);

            Material emberMaterial = CreateLitMaterial(
                "M_TestEmber",
                new Color(0.95f, 0.24f, 0.06f),
                metallic: 0.0f,
                smoothness: 0.25f);

            var ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
            ground.name = "Test Ground";
            ground.transform.position = Vector3.zero;
            ground.transform.localScale = new Vector3(8f, 1f, 8f);
            ground.GetComponent<Renderer>().sharedMaterial = groundMaterial;

            CreatePrimitive("Ice Shard A", PrimitiveType.Cube, new Vector3(-3.2f, 1.1f, 1.5f),
                new Vector3(1.2f, 2.2f, 1.2f), Quaternion.Euler(0f, 18f, 8f), iceMaterial);
            CreatePrimitive("Ice Shard B", PrimitiveType.Cube, new Vector3(3.6f, 0.8f, -1.2f),
                new Vector3(1.6f, 1.6f, 1.0f), Quaternion.Euler(0f, -22f, -6f), iceMaterial);
            CreatePrimitive("Iron Block", PrimitiveType.Cube, new Vector3(0f, 0.75f, 0f),
                new Vector3(1.5f, 1.5f, 1.5f), Quaternion.Euler(0f, 32f, 0f), ironMaterial);
            CreatePrimitive("Ember Orb", PrimitiveType.Sphere, new Vector3(0f, 2.4f, 0f),
                Vector3.one * 0.55f, Quaternion.identity, emberMaterial);
            CreatePrimitive("Apprentice Silhouette", PrimitiveType.Capsule, new Vector3(-1.8f, 1.1f, -2.2f),
                new Vector3(0.65f, 1.1f, 0.65f), Quaternion.identity, ironMaterial);
            CreatePrimitive("Warrior Silhouette", PrimitiveType.Capsule, new Vector3(1.8f, 1.25f, -2.2f),
                new Vector3(0.95f, 1.25f, 0.95f), Quaternion.identity, groundMaterial);

            var emberLightGo = new GameObject("Ember Light");
            emberLightGo.transform.position = new Vector3(0f, 2.4f, 0f);
            var emberLight = emberLightGo.AddComponent<Light>();
            emberLight.type = LightType.Point;
            emberLight.color = new Color(1f, 0.36f, 0.12f);
            emberLight.intensity = 3.5f;
            emberLight.range = 8f;
            emberLight.shadows = LightShadows.None;

            var fillLightGo = new GameObject("Cold Fill");
            fillLightGo.transform.position = new Vector3(-5f, 3.5f, 4f);
            var fillLight = fillLightGo.AddComponent<Light>();
            fillLight.type = LightType.Point;
            fillLight.color = new Color(0.35f, 0.6f, 0.85f);
            fillLight.intensity = 1.2f;
            fillLight.range = 12f;
            fillLight.shadows = LightShadows.None;
        }

        private static void CreatePrimitive(
            string name,
            PrimitiveType type,
            Vector3 position,
            Vector3 scale,
            Quaternion rotation,
            Material material)
        {
            var go = GameObject.CreatePrimitive(type);
            go.name = name;
            go.transform.position = position;
            go.transform.localScale = scale;
            go.transform.rotation = rotation;
            go.GetComponent<Renderer>().sharedMaterial = material;
        }

        private static void CreateCamera()
        {
            var cameraGo = new GameObject("Main Camera");
            try
            {
                cameraGo.tag = "MainCamera";
            }
            catch (UnityException)
            {
                Debug.LogWarning(
                    "[Emberwake] The MainCamera tag is missing from TagManager. " +
                    "The scene will still work, but scripts that search by tag may not find the camera.");
            }

            cameraGo.transform.position = new Vector3(0f, 3.2f, -8.5f);
            cameraGo.transform.rotation = Quaternion.Euler(12f, 0f, 0f);

            var camera = cameraGo.AddComponent<Camera>();
            camera.fieldOfView = 55f;
            camera.nearClipPlane = 0.1f;
            camera.farClipPlane = 500f;
            camera.clearFlags = CameraClearFlags.Skybox;
            camera.allowHDR = true;
            camera.allowMSAA = true;

            cameraGo.AddComponent<AudioListener>();

            var cameraData = cameraGo.AddComponent<UniversalAdditionalCameraData>();
            cameraData.renderPostProcessing = true;
            cameraData.antialiasing = AntialiasingMode.None;
            cameraData.renderShadows = true;
        }

        private static void CreateLighting()
        {
            var sunGo = new GameObject("Sun");
            var sun = sunGo.AddComponent<Light>();
            sun.type = LightType.Directional;
            sun.color = new Color(1f, 0.93f, 0.82f);
            sun.intensity = 1.35f;
            sun.shadows = LightShadows.Soft;
            sun.shadowStrength = 0.82f;
            sun.shadowBias = 0.04f;
            sun.shadowNormalBias = 0.35f;
            sunGo.transform.rotation = Quaternion.Euler(46f, -38f, 0f);

            Material skybox = CreateSkyboxMaterial();

            RenderSettings.skybox = skybox;
            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = new Color(0.18f, 0.27f, 0.36f);
            RenderSettings.ambientEquatorColor = new Color(0.11f, 0.15f, 0.19f);
            RenderSettings.ambientGroundColor = new Color(0.04f, 0.05f, 0.06f);
            RenderSettings.ambientIntensity = 1f;

            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.ExponentialSquared;
            RenderSettings.fogColor = new Color(0.13f, 0.19f, 0.24f);
            RenderSettings.fogDensity = 0.012f;
        }

        private static Material CreateSkyboxMaterial()
        {
            Shader shader = Shader.Find("Skybox/Procedural");
            if (shader == null)
            {
                return null;
            }

            var material = new Material(shader) { name = "M_TestSky" };
            material.SetFloat("_SunDisk", 2f);
            material.SetFloat("_SunSize", 0.045f);
            material.SetFloat("_SunSizeConvergence", 4f);
            material.SetFloat("_AtmosphereThickness", 0.75f);
            material.SetColor("_SkyTint", new Color(0.42f, 0.58f, 0.72f));
            material.SetColor("_GroundColor", new Color(0.12f, 0.15f, 0.17f));
            material.SetFloat("_Exposure", 1.1f);

            string path = RenderingFolder + "/M_TestSky.mat";
            AssetDatabase.DeleteAsset(path);
            AssetDatabase.CreateAsset(material, path);
            return material;
        }

        private static void CreatePostProcessing()
        {
            var profile = ScriptableObject.CreateInstance<VolumeProfile>();
            profile.name = "VP_BootTest";

            string path = RenderingFolder + "/VP_BootTest.asset";
            AssetDatabase.DeleteAsset(path);
            AssetDatabase.CreateAsset(profile, path);

            var tonemapping = profile.Add<Tonemapping>(true);
            tonemapping.mode.Override(TonemappingMode.ACES);
            AssetDatabase.AddObjectToAsset(tonemapping, profile);

            var bloom = profile.Add<Bloom>(true);
            bloom.threshold.Override(0.9f);
            bloom.intensity.Override(0.35f);
            bloom.scatter.Override(0.6f);
            AssetDatabase.AddObjectToAsset(bloom, profile);

            var colorAdjustments = profile.Add<ColorAdjustments>(true);
            colorAdjustments.contrast.Override(8f);
            colorAdjustments.saturation.Override(-4f);
            colorAdjustments.postExposure.Override(0.1f);
            AssetDatabase.AddObjectToAsset(colorAdjustments, profile);

            AssetDatabase.SaveAssets();

            var volumeGo = new GameObject("Global Volume");
            var volume = volumeGo.AddComponent<Volume>();
            volume.isGlobal = true;
            volume.priority = 0f;
            volume.sharedProfile = profile;
        }

        private static Material CreateLitMaterial(
            string name,
            Color baseColor,
            float metallic,
            float smoothness)
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null)
            {
                shader = Shader.Find("Standard");
            }

            var material = new Material(shader) { name = name };
            material.SetColor("_BaseColor", baseColor);
            material.SetFloat("_Metallic", metallic);
            material.SetFloat("_Smoothness", smoothness);

            string path = $"{MaterialFolder}/{name}.mat";
            AssetDatabase.DeleteAsset(path);
            AssetDatabase.CreateAsset(material, path);
            return material;
        }

        private static void AddSceneToBuildSettings(string scenePath)
        {
            var scenes = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
            int existingIndex = scenes.FindIndex(scene => scene.path == scenePath);

            if (existingIndex >= 0)
            {
                scenes[existingIndex] = new EditorBuildSettingsScene(scenePath, true);
            }
            else
            {
                scenes.Insert(0, new EditorBuildSettingsScene(scenePath, true));
            }

            EditorBuildSettings.scenes = scenes.ToArray();
        }

        private static void EnsureFolder(string path)
        {
            if (AssetDatabase.IsValidFolder(path))
            {
                return;
            }

            string parent = System.IO.Path.GetDirectoryName(path)?.Replace('\\', '/');
            string leaf = System.IO.Path.GetFileName(path);

            if (string.IsNullOrEmpty(parent) || string.IsNullOrEmpty(leaf))
            {
                return;
            }

            EnsureFolder(parent);
            AssetDatabase.CreateFolder(parent, leaf);
        }
    }
}
