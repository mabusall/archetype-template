namespace Archetype.Shared.Configuration;

public sealed class OtpPolicyOptions
{
    public const string ConfigurationKey = "OtpPolicy";

    [Range(1, int.MaxValue)]
    public int LifetimeSeconds { get; set; } = 120;

    [Range(1, int.MaxValue)]
    public int IssueCooldownSeconds { get; set; } = 180;

    [Range(1, int.MaxValue)]
    public int MaxAttempts { get; set; } = 3;
}