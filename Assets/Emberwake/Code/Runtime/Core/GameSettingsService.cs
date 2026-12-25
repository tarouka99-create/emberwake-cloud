using System;
using UnityEngine;

namespace Emberwake.Core
{
    /// <summary>
    /// Small, allocation-free settings store backed by PlayerPrefs.
    /// Later steps will add a versioned JSON save for progression; options stay
    /// in PlayerPrefs because they are device-local and tiny.
    /// </summary>
    public sealed class GameSettingsService
    {
        private const string KeyQualityPreference = "ew.quality.preference";
        private const string KeyCameraSensitivity = "ew.camera.sensitivity";
        private const string KeyInvertY = "ew.camera.invertY";
        private const string KeyMasterVolume = "ew.audio.master";
        private const string KeyHaptics = "ew.input.haptics";

        public const float DefaultCameraSensitivity = 1.0f;
        public const float DefaultMasterVolume = 0.8f;

        public QualityPreference QualityPreference { get; private set; } = QualityPreference.Auto;
        public float CameraSensitivity { get; private set; } = DefaultCameraSensitivity;
        public bool InvertY { get; private set; }
        public float MasterVolume { get; private set; } = DefaultMasterVolume;
        public bool HapticsEnabled { get; private set; } = true;

        /// <summary>Raised whenever an option changes so UI can refresh.</summary>
        public event Action Changed;

        public void Load()
        {
            int storedPreference = PlayerPrefs.GetInt(KeyQualityPreference, (int)QualityPreference.Auto);
            if (storedPreference < (int)QualityPreference.Auto || storedPreference > (int)QualityPreference.High)
            {
                storedPreference = (int)QualityPreference.Auto;
            }

            QualityPreference = (QualityPreference)storedPreference;
            CameraSensitivity = Mathf.Clamp(
                PlayerPrefs.GetFloat(KeyCameraSensitivity, DefaultCameraSensitivity), 0.2f, 3.0f);
            InvertY = PlayerPrefs.GetInt(KeyInvertY, 0) == 1;
            MasterVolume = Mathf.Clamp01(PlayerPrefs.GetFloat(KeyMasterVolume, DefaultMasterVolume));
            HapticsEnabled = PlayerPrefs.GetInt(KeyHaptics, 1) == 1;

            ApplyAudio();
            Changed?.Invoke();
        }

        public void SetQualityPreference(QualityPreference preference)
        {
            if (QualityPreference == preference)
            {
                return;
            }

            QualityPreference = preference;
            PlayerPrefs.SetInt(KeyQualityPreference, (int)preference);
            Save();
            Changed?.Invoke();
        }

        public void SetCameraSensitivity(float value)
        {
            value = Mathf.Clamp(value, 0.2f, 3.0f);
            if (Mathf.Approximately(CameraSensitivity, value)) return;

            CameraSensitivity = value;
            PlayerPrefs.SetFloat(KeyCameraSensitivity, value);
            Save();
            Changed?.Invoke();
        }

        public void SetInvertY(bool value)
        {
            if (InvertY == value) return;

            InvertY = value;
            PlayerPrefs.SetInt(KeyInvertY, value ? 1 : 0);
            Save();
            Changed?.Invoke();
        }

        public void SetMasterVolume(float value)
        {
            value = Mathf.Clamp01(value);
            if (Mathf.Approximately(MasterVolume, value)) return;

            MasterVolume = value;
            PlayerPrefs.SetFloat(KeyMasterVolume, value);
            ApplyAudio();
            Save();
            Changed?.Invoke();
        }

        public void SetHaptics(bool value)
        {
            if (HapticsEnabled == value) return;

            HapticsEnabled = value;
            PlayerPrefs.SetInt(KeyHaptics, value ? 1 : 0);
            Save();
            Changed?.Invoke();
        }

        public void ResetToDefaults()
        {
            QualityPreference = QualityPreference.Auto;
            CameraSensitivity = DefaultCameraSensitivity;
            InvertY = false;
            MasterVolume = DefaultMasterVolume;
            HapticsEnabled = true;

            PlayerPrefs.SetInt(KeyQualityPreference, (int)QualityPreference);
            PlayerPrefs.SetFloat(KeyCameraSensitivity, CameraSensitivity);
            PlayerPrefs.SetInt(KeyInvertY, 0);
            PlayerPrefs.SetFloat(KeyMasterVolume, MasterVolume);
            PlayerPrefs.SetInt(KeyHaptics, 1);
            ApplyAudio();
            Save();
            Changed?.Invoke();
        }

        public void Save()
        {
            PlayerPrefs.Save();
        }

        private void ApplyAudio()
        {
            AudioListener.volume = MasterVolume;
        }
    }
}
