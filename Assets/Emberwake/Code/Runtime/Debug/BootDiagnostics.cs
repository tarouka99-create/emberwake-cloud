using System;
using Emberwake.Core;
using Emberwake.UI;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem.UI;
#endif

namespace Emberwake.Debugging
{
    /// <summary>
    /// Development-only on-device diagnostic panel. It shows the hardware tier,
    /// active graphics API, quality level and frame rate, and lets a tester switch
    /// tiers without rebuilding. Built entirely at runtime so it does not depend on
    /// any prefab, font asset or scene wiring.
    ///
    /// This component is added automatically by GameBootstrap in development builds
    /// and in the Editor. It is compiled out of release players by the call site,
    /// but it is harmless if a release build ever includes it.
    /// </summary>
    public sealed class BootDiagnostics : MonoBehaviour
    {
        private const float RefreshInterval = 0.25f;
        private const float PanelWidth = 780f;
        private const float PanelHeight = 430f;

        private GameObject panel;
        private Text statsText;
        private Text toggleLabel;
        private Font font;
        private float smoothedFps = 60f;
        private float nextRefreshTime;
        private bool isVisible = true;

        private void Awake()
        {
            BuildUi();
        }

        private void Update()
        {
            if (Time.unscaledTime < nextRefreshTime)
            {
                return;
            }

            nextRefreshTime = Time.unscaledTime + RefreshInterval;
            smoothedFps = Mathf.Lerp(
                smoothedFps,
                1f / Mathf.Max(Time.unscaledDeltaTime, 0.0001f),
                0.15f);

            if (statsText != null)
            {
                statsText.text = BuildStatsText();
            }
        }

        private void BuildUi()
        {
            font = LoadFont();

            var canvasGo = new GameObject("BootDiagnosticsCanvas",
                typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            canvasGo.transform.SetParent(transform, false);

            var canvas = canvasGo.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 5000;

            var scaler = canvasGo.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;

            EnsureEventSystem();

            var safeAreaGo = new GameObject("SafeArea", typeof(RectTransform));
            safeAreaGo.transform.SetParent(canvasGo.transform, false);
            var safeAreaRect = (RectTransform)safeAreaGo.transform;
            safeAreaRect.anchorMin = Vector2.zero;
            safeAreaRect.anchorMax = Vector2.one;
            safeAreaRect.offsetMin = Vector2.zero;
            safeAreaRect.offsetMax = Vector2.zero;
            safeAreaGo.AddComponent<SafeAreaFitter>();

            panel = CreatePanel(safeAreaRect);
            statsText = CreateStatsText(panel.transform);
            CreateQualityButtons(panel.transform);

            var toggle = CreateButton(
                safeAreaRect,
                "HIDE",
                new Vector2(-24f, -24f),
                new Vector2(150f, 62f),
                new Vector2(1f, 1f),
                TogglePanel);
            toggleLabel = toggle.GetComponentInChildren<Text>();
            toggle.transform.SetAsLastSibling();

            UpdateStatsNow();
        }

        private GameObject CreatePanel(RectTransform parent)
        {
            var panelGo = new GameObject("Panel", typeof(RectTransform), typeof(Image));
            panelGo.transform.SetParent(parent, false);

            var rect = (RectTransform)panelGo.transform;
            rect.anchorMin = new Vector2(0f, 1f);
            rect.anchorMax = new Vector2(0f, 1f);
            rect.pivot = new Vector2(0f, 1f);
            rect.anchoredPosition = new Vector2(24f, -24f);
            rect.sizeDelta = new Vector2(PanelWidth, PanelHeight);

            var image = panelGo.GetComponent<Image>();
            image.color = new Color(0.02f, 0.035f, 0.05f, 0.78f);
            image.raycastTarget = false;

            return panelGo;
        }

        private Text CreateStatsText(Transform parent)
        {
            var textGo = new GameObject("Stats", typeof(RectTransform), typeof(Text));
            textGo.transform.SetParent(parent, false);

            var rect = (RectTransform)textGo.transform;
            rect.anchorMin = new Vector2(0f, 0f);
            rect.anchorMax = new Vector2(1f, 1f);
            rect.offsetMin = new Vector2(22f, 94f);
            rect.offsetMax = new Vector2(-22f, -18f);

            var text = textGo.GetComponent<Text>();
            text.font = font;
            text.fontSize = 22;
            text.lineSpacing = 1.12f;
            text.color = new Color(0.88f, 0.93f, 0.96f, 1f);
            text.alignment = TextAnchor.UpperLeft;
            text.horizontalOverflow = HorizontalWrapMode.Wrap;
            text.verticalOverflow = VerticalWrapMode.Overflow;
            text.raycastTarget = false;
            text.supportRichText = true;
            return text;
        }

        private void CreateQualityButtons(Transform parent)
        {
            float x = 20f;
            const float y = 20f;
            const float width = 150f;
            const float height = 58f;
            const float spacing = 10f;

            CreateButton(parent, "AUTO", new Vector2(x, y), new Vector2(width, height),
                new Vector2(0f, 0f), () => SetQuality(QualityPreference.Auto));
            x += width + spacing;

            CreateButton(parent, "LOW", new Vector2(x, y), new Vector2(width, height),
                new Vector2(0f, 0f), () => SetQuality(QualityPreference.Low));
            x += width + spacing;

            CreateButton(parent, "MEDIUM", new Vector2(x, y), new Vector2(width, height),
                new Vector2(0f, 0f), () => SetQuality(QualityPreference.Medium));
            x += width + spacing;

            CreateButton(parent, "HIGH", new Vector2(x, y), new Vector2(width, height),
                new Vector2(0f, 0f), () => SetQuality(QualityPreference.High));
        }

        private Button CreateButton(
            Transform parent,
            string label,
            Vector2 anchoredPosition,
            Vector2 size,
            Vector2 anchor,
            Action onClick)
        {
            var buttonGo = new GameObject(label + "Button",
                typeof(RectTransform), typeof(Image), typeof(Button));
            buttonGo.transform.SetParent(parent, false);

            var rect = (RectTransform)buttonGo.transform;
            rect.anchorMin = anchor;
            rect.anchorMax = anchor;
            rect.pivot = anchor;
            rect.anchoredPosition = anchoredPosition;
            rect.sizeDelta = size;

            var image = buttonGo.GetComponent<Image>();
            image.color = new Color(0.09f, 0.14f, 0.19f, 0.96f);

            var button = buttonGo.GetComponent<Button>();
            button.targetGraphic = image;
            button.navigation = new Navigation { mode = Navigation.Mode.None };

            var colors = button.colors;
            colors.normalColor = Color.white;
            colors.highlightedColor = new Color(0.82f, 0.92f, 1f, 1f);
            colors.pressedColor = new Color(0.62f, 0.82f, 1f, 1f);
            colors.selectedColor = new Color(0.82f, 0.92f, 1f, 1f);
            colors.disabledColor = new Color(0.35f, 0.35f, 0.35f, 0.6f);
            colors.colorMultiplier = 1f;
            button.colors = colors;
            button.onClick.AddListener(() => onClick?.Invoke());

            var labelGo = new GameObject("Label", typeof(RectTransform), typeof(Text));
            labelGo.transform.SetParent(buttonGo.transform, false);

            var labelRect = (RectTransform)labelGo.transform;
            labelRect.anchorMin = Vector2.zero;
            labelRect.anchorMax = Vector2.one;
            labelRect.offsetMin = Vector2.zero;
            labelRect.offsetMax = Vector2.zero;

            var text = labelGo.GetComponent<Text>();
            text.font = font;
            text.fontSize = 21;
            text.fontStyle = FontStyle.Bold;
            text.color = new Color(0.92f, 0.96f, 1f, 1f);
            text.alignment = TextAnchor.MiddleCenter;
            text.raycastTarget = false;
            text.text = label;

            return button;
        }

        private void TogglePanel()
        {
            isVisible = !isVisible;
            panel.SetActive(isVisible);
            if (toggleLabel != null)
            {
                toggleLabel.text = isVisible ? "HIDE" : "SHOW";
            }
        }

        private void SetQuality(QualityPreference preference)
        {
            GameBootstrap bootstrap = GameBootstrap.Instance;
            if (bootstrap == null || bootstrap.Quality == null)
            {
                return;
            }

            bootstrap.Quality.SetPreference(preference);
            UpdateStatsNow();
        }

        private void UpdateStatsNow()
        {
            smoothedFps = 1f / Mathf.Max(Time.unscaledDeltaTime, 0.0001f);
            if (statsText != null)
            {
                statsText.text = BuildStatsText();
            }
        }

        private string BuildStatsText()
        {
            GameBootstrap bootstrap = GameBootstrap.Instance;
            GraphicsQualityService quality = bootstrap != null ? bootstrap.Quality : null;

            string tier = quality != null ? quality.CurrentTier.ToString() : "n/a";
            string preference = quality != null ? quality.Preference.ToString() : "n/a";
            string level = quality != null ? quality.CurrentQualityLevel.ToString() : "n/a";
            string qualityName = quality != null ? quality.CurrentQualityName : "n/a";
            int targetFps = Application.targetFrameRate;
            string safeArea = Screen.safeArea.ToString();

            string inputMode =
#if ENABLE_INPUT_SYSTEM && ENABLE_LEGACY_INPUT_MANAGER
                "Both (legacy still enabled)";
#elif ENABLE_INPUT_SYSTEM
                "Input System (New)";
#elif ENABLE_LEGACY_INPUT_MANAGER
                "Legacy Input Manager";
#else
                "No input backend";
#endif

            return
                "<b>EMBERWAKE // BOOT DIAGNOSTICS</b>\n" +
                $"Device: {SystemInfo.deviceModel}\n" +
                $"GPU: {SystemInfo.graphicsDeviceName}  |  API: {SystemInfo.graphicsDeviceType}\n" +
                $"CPU: {SystemInfo.processorCount} cores  |  RAM: {SystemInfo.systemMemorySize} MB  |  " +
                $"VRAM: {SystemInfo.graphicsMemorySize} MB\n" +
                $"Screen: {Screen.width}x{Screen.height} @ {Screen.currentResolution.refreshRateRatio.value:0} Hz  |  " +
                $"Safe: {safeArea}\n" +
                $"Tier: <b>{tier}</b>  |  Preference: {preference}  |  Level: {level} ({qualityName})\n" +
                $"Target FPS: {targetFps}  |  VSync: {QualitySettings.vSyncCount}  |  " +
                $"Smoothed FPS: <b>{smoothedFps:0}</b>\n" +
                $"Input: {inputMode}\n" +
                $"Build: {(Application.isEditor ? "Editor" : "Player")}  |  " +
                $"Version: {Application.version}  |  " +
                $"Unity: {Application.unityVersion}";
        }

        private static Font LoadFont()
        {
            Font loaded = null;

            // GetBuiltinResource throws when the requested built-in resource is
            // absent (it is not a nullable lookup). LegacyRuntime.ttf is the
            // Unity 6 built-in font; keep the OS-font fallback outside the throw.
            try
            {
                loaded = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            }
            catch (Exception exception)
            {
                Debug.LogWarning($"[Emberwake] Built-in font unavailable: {exception.Message}");
            }

            if (loaded == null)
            {
                loaded = Font.CreateDynamicFontFromOSFont("Arial", 22);
            }

            if (loaded == null)
            {
                Debug.LogWarning("[Emberwake] Could not load a UI font for BootDiagnostics.");
            }

            return loaded;
        }

        private static void EnsureEventSystem()
        {
            EventSystem eventSystem = FindFirstObjectByType<EventSystem>();
            if (eventSystem == null)
            {
                var eventSystemGo = new GameObject("EventSystem", typeof(EventSystem));
                eventSystem = eventSystemGo.AddComponent<EventSystem>();
                DontDestroyOnLoad(eventSystemGo);
            }

#if ENABLE_INPUT_SYSTEM
            if (eventSystem.GetComponent<InputSystemUIInputModule>() == null)
            {
                // Add the new module first so there is never a frame with no
                // active input module while the legacy one is being disabled.
                var inputModule = eventSystem.gameObject.AddComponent<InputSystemUIInputModule>();
                inputModule.AssignDefaultActions();

                var legacyModule = eventSystem.GetComponent<StandaloneInputModule>();
                if (legacyModule != null)
                {
                    legacyModule.enabled = false;
                }
            }
#elif ENABLE_LEGACY_INPUT_MANAGER
            if (eventSystem.GetComponent<StandaloneInputModule>() == null)
            {
                eventSystem.gameObject.AddComponent<StandaloneInputModule>();
            }
#endif
        }
    }
}
