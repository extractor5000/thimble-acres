namespace ThimbleAcres.City;

/// <summary>
/// Isolated entry point for the Farm -> Village -> City strategy expansion.
/// Kept strictly separate from the base desktop farm simulation (ThimbleAcres.Sim)
/// so the classic desktop version can always be built or played standalone.
/// </summary>
public sealed class CityModule
{
    /// <summary>Gets whether the first electrical power utility has been built.</summary>
    public bool HasPowerUtility { get; private set; }

    /// <summary>Gets whether the first piped water utility has been built.</summary>
    public bool HasWaterUtility { get; private set; }

    /// <summary>Gets whether the Village milestone is unlocked (requires both power and water).</summary>
    public bool IsVillageUnlocked => HasPowerUtility && HasWaterUtility;

    /// <summary>Marks electrical power as unlocked.</summary>
    public void UnlockPower() => HasPowerUtility = true;

    /// <summary>Marks piped water as unlocked.</summary>
    public void UnlockWater() => HasWaterUtility = true;
}
