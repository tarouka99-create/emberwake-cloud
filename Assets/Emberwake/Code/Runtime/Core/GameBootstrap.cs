using Emberwake.Debugging;
using UnityEngine;

namespace Emberwake.Core
{
    /// <summary>
    /// The single persistent entry point for the game. Place one in the Boot scene.
    /// It loads device-local settings, resolves the quality tier, locks frame pacing
    /// and (in development builds) creates the on-device diagnostic overlay.
    /// </summary>
    [DefaultExecutionOrder(-1000)]
    public sealed class GameBootstrap : MonoBehaviour
    {
        public static GameBootstrap Instance { get; private set; }

        [Header("Lifetime")]
        [SerializeField] private bool persistAcrossScenes = true;

        [Header("Development")]
        [SerializeField] private bool createDiagnosticsInDevelopmentBuilds = true;

        public GameSettingsService Settings { get; private set; }
        public GraphicsQualityService Quality { get; private set; }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;

            if (persistAcrossScenes)
            {
                DontDestroyOnLoad(gameObject);
            }

            Application.runInBackground = false;
            Screen.sleepTimeout = SleepTimeout.NeverSleep;

            Settings = new GameSettingsService();
            Settings.Load();

            Quality = new GraphicsQualityService(Settings);
            Quality.Initialize();

            QualitySettings.vSyncCount = 0;
            Application.targetFrameRate = Quality.TargetFrameRate;

            if (createDiagnosticsInDevelopmentBuilds &&
                ShouldCreateDiagnostics())
            {
                BootDiagnostics existingDiagnostics = FindFirstObjectByType<BootDiagnostics>();

                if (existingDiagnostics == null)
                {
                    gameObject.AddComponent<BootDiagnostics>();
                }
                else if (existingDiagnostics.gameObject != gameObject)
                {
                    // A previous play session (or a stale scene object) can leave
                    // an overlay bound to a destroyed bootstrap. Replace it.
                    Destroy(existingDiagnostics.gameObject);
                    gameObject.AddComponent<BootDiagnostics>();
                }
            }

            Debug.Log(
                $"[Emberwake] Boot complete. Tier={Quality.CurrentTier}, " +
                $"QualityLevel={Quality.CurrentQualityLevel}, TargetFPS={Application.targetFrameRate}\n" +
                DeviceTierDetector.GetDeviceSummary());
        }

        private static bool ShouldCreateDiagnostics()
        {
            // Step 1 is a device-test build. Cloud builds are release players, so
            // Debug.isDebugBuild is false there; keep the overlay available until
            // the gameplay HUD replaces it in Step 8.
            return true;
        }

        private void OnApplicationPause(bool paused)
        {
            if (paused)
            {
                Settings?.Save();
            }
        }

        private void OnApplicationQuit()
        {
            Settings?.Save();
        }

        private void OnDestroy()
        {
            if (Instance == this)
            {
                Instance = null;
            }
        }
    }
}
