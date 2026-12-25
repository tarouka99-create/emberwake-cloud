using System;
using UnityEngine;

namespace Emberwake.Core
{
    /// <summary>
    /// Snapshot of the hardware facts we use to choose a starting quality tier.
    /// Kept as a plain struct so the scoring rules can be unit-tested and tuned
    /// without a physical device.
    /// </summary>
    public readonly struct DeviceProfile
    {
        public readonly int GraphicsMemoryMb;
        public readonly int SystemMemoryMb;
        public readonly int ProcessorCount;
        public readonly int MaxTextureSize;
        public readonly int GraphicsShaderLevel;
        public readonly bool IsHandheld;

        public DeviceProfile(
            int graphicsMemoryMb,
            int systemMemoryMb,
            int processorCount,
            int maxTextureSize,
            int graphicsShaderLevel,
            bool isHandheld)
        {
            GraphicsMemoryMb = graphicsMemoryMb;
            SystemMemoryMb = systemMemoryMb;
            ProcessorCount = processorCount;
            MaxTextureSize = maxTextureSize;
            GraphicsShaderLevel = graphicsShaderLevel;
            IsHandheld = isHandheld;
        }

        public static DeviceProfile FromSystemInfo()
        {
            return new DeviceProfile(
                SystemInfo.graphicsMemorySize,
                SystemInfo.systemMemorySize,
                SystemInfo.processorCount,
                SystemInfo.maxTextureSize,
                SystemInfo.graphicsShaderLevel,
                SystemInfo.deviceType == DeviceType.Handheld);
        }
    }

    /// <summary>
    /// Conservative, model-agnostic device classification.
    ///
    /// We deliberately avoid a whitelist of phone model names: those lists age
    /// badly and punish new hardware. Instead we score memory, CPU width, texture
    /// limits and shader capability. The thresholds are tuned for a 60/30 FPS
    /// target and are safe to adjust after real-device profiling.
    /// </summary>
    public static class DeviceTierDetector
    {
        public const int HighScoreThreshold = 10;
        public const int MediumScoreThreshold = 7;

        public static QualityTier Detect()
        {
#if UNITY_EDITOR
            // In the Editor, expose the full visual target by default. Use the
            // debug overlay or the quality menu to preview Low/Medium.
            return QualityTier.High;
#else
            DeviceProfile profile = DeviceProfile.FromSystemInfo();
            if (!profile.IsHandheld)
            {
                return QualityTier.High;
            }

            return Evaluate(profile);
#endif
        }

        /// <summary>
        /// Pure scoring function. Max score is 12.
        /// </summary>
        public static QualityTier Evaluate(DeviceProfile profile)
        {
            if (!profile.IsHandheld)
            {
                return QualityTier.High;
            }

            int score = 0;

            // GPU memory: the strongest single signal on mobile.
            if (profile.GraphicsMemoryMb >= 6144) score += 4;
            else if (profile.GraphicsMemoryMb >= 4096) score += 3;
            else if (profile.GraphicsMemoryMb >= 2048) score += 2;
            else if (profile.GraphicsMemoryMb >= 1024) score += 1;

            // System RAM.
            if (profile.SystemMemoryMb >= 12288) score += 3;
            else if (profile.SystemMemoryMb >= 8192) score += 2;
            else if (profile.SystemMemoryMb >= 6144) score += 1;

            // CPU width.
            if (profile.ProcessorCount >= 8) score += 2;
            else if (profile.ProcessorCount >= 6) score += 1;

            // Texture budget and shader capability.
            if (profile.MaxTextureSize >= 8192) score += 2;
            else if (profile.MaxTextureSize >= 4096) score += 1;

            if (profile.GraphicsShaderLevel >= 45) score += 1;

            if (score >= HighScoreThreshold) return QualityTier.High;
            if (score >= MediumScoreThreshold) return QualityTier.Medium;
            return QualityTier.Low;
        }

        public static string GetDeviceSummary()
        {
            return string.Format(
                "{0} | GPU: {1} ({2} MB) | CPU: {3} cores | RAM: {4} MB | MaxTex: {5} | Shader: {6} | API: {7}",
                SystemInfo.deviceModel,
                SystemInfo.graphicsDeviceName,
                SystemInfo.graphicsMemorySize,
                SystemInfo.processorCount,
                SystemInfo.systemMemorySize,
                SystemInfo.maxTextureSize,
                SystemInfo.graphicsShaderLevel,
                SystemInfo.graphicsDeviceType);
        }
    }
}
