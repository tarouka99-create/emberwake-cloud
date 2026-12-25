namespace Emberwake.Core
{
    /// <summary>
    /// The three shipping performance tiers. The order is intentional:
    /// the enum value is also the Unity Quality Level index fallback.
    /// </summary>
    public enum QualityTier
    {
        Low = 0,
        Medium = 1,
        High = 2
    }

    /// <summary>
    /// Player-facing quality preference. Auto lets the device detector choose.
    /// </summary>
    public enum QualityPreference
    {
        Auto = -1,
        Low = 0,
        Medium = 1,
        High = 2
    }
}
