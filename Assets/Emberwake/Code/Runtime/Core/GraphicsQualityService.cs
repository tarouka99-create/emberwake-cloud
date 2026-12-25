using System;
using UnityEngine;

namespace Emberwake.Core
{
    /// <summary>
    /// Owns the mapping between the game's three quality tiers and Unity's
    /// QualitySettings levels. The Editor setup creates levels named exactly
    /// "Emberwake Low", "Emberwake Medium" and "Emberwake High"; if those names
    /// are missing we fall back to indices 0..2 and warn once.
    /// </summary>
    public sealed class GraphicsQualityService
    {
        public const int HighTierTargetFrameRate = 60;
        public const int MidTierTargetFrameRate = 30;
        public const string LowQualityName = "Emberwake Low";
        public const string MediumQualityName = "Emberwake Medium";
        public const string HighQualityName = "Emberwake High";

        private readonly GameSettingsService settings;
        private bool initialized;
        private bool warnedAboutFallback;

        public QualityTier CurrentTier { get; private set; }
        public QualityPreference Preference => settings.QualityPreference;
        public int TargetFrameRate { get; private set; }
        public int CurrentQualityLevel => QualitySettings.GetQualityLevel();
        public string CurrentQualityName => QualitySettings.names.Length > 0
            ? QualitySettings.names[Mathf.Clamp(CurrentQualityLevel, 0, QualitySettings.names.Length - 1)]
            : "None";

        public event Action<QualityTier> TierChanged;

        public GraphicsQualityService(GameSettingsService settings)
        {
            this.settings = settings ?? throw new ArgumentNullException(nameof(settings));
        }

        public void Initialize()
        {
            if (initialized)
            {
                return;
            }

            initialized = true;

            QualityTier tier = settings.QualityPreference == QualityPreference.Auto
                ? DeviceTierDetector.Detect()
                : (QualityTier)settings.QualityPreference;

            ApplyTier(tier, save: false);
        }

        /// <summary>
        /// Applies an explicit player preference. Auto re-runs detection.
        /// </summary>
        public void SetPreference(QualityPreference preference)
        {
            settings.SetQualityPreference(preference);

            QualityTier tier = preference == QualityPreference.Auto
                ? DeviceTierDetector.Detect()
                : (QualityTier)preference;

            ApplyTier(tier, save: false);
        }

        /// <summary>
        /// Applies a tier and stores it as an explicit preference. Useful for a
        /// debug overlay or a settings menu that has a direct Low/Medium/High row.
        /// </summary>
        public void SetTier(QualityTier tier)
        {
            settings.SetQualityPreference((QualityPreference)tier);
            ApplyTier(tier, save: false);
        }

        private void ApplyTier(QualityTier tier, bool save)
        {
            int level = ResolveQualityLevel(tier);
            QualitySettings.SetQualityLevel(level, applyExpensiveChanges: true);

            // Mobile frame pacing is controlled explicitly. VSync is disabled so
            // the target frame rate is the single source of truth.
            QualitySettings.vSyncCount = 0;
            TargetFrameRate = tier == QualityTier.High
                ? HighTierTargetFrameRate
                : MidTierTargetFrameRate;

            Application.targetFrameRate = TargetFrameRate;

            CurrentTier = tier;

            if (save)
            {
                settings.Save();
            }

            TierChanged?.Invoke(tier);

            Debug.Log($"[Emberwake] Quality tier={tier}, level={level} ({CurrentQualityName}), targetFPS={TargetFrameRate}");
        }

        private int ResolveQualityLevel(QualityTier tier)
        {
            string expectedName = GetQualityName(tier);
            string[] names = QualitySettings.names;

            for (int i = 0; i < names.Length; i++)
            {
                if (string.Equals(names[i], expectedName, StringComparison.Ordinal))
                {
                    return i;
                }
            }

            int fallback = Mathf.Clamp((int)tier, 0, Mathf.Max(0, names.Length - 1));

            if (!warnedAboutFallback)
            {
                warnedAboutFallback = true;
                Debug.LogWarning(
                    $"[Emberwake] Quality level '{expectedName}' was not found. " +
                    $"Falling back to index {fallback}. Run Emberwake > Setup > Validate Setup " +
                    "and create the three named quality levels.");
            }

            return fallback;
        }

        public static string GetQualityName(QualityTier tier)
        {
            switch (tier)
            {
                case QualityTier.Low: return LowQualityName;
                case QualityTier.Medium: return MediumQualityName;
                default: return HighQualityName;
            }
        }
    }
}
