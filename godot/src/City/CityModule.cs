namespace ThimbleAcres.City;

/// <summary>
/// Isolated entry point for the Farm -> Village -> City strategy expansion.
/// Kept strictly separate from the base desktop farm simulation (ThimbleAcres.Sim)
/// so the classic desktop version can always be built or played standalone.
/// </summary>
public sealed class CityModule
{
    public bool HasPowerUtility { get; private set; }
    public bool HasWaterUtility { get; private set; }
    public bool IsVillageUnlocked => HasPowerUtility && HasWaterUtility;

    public void UnlockPower() => HasPowerUtility = true;
    public void UnlockWater() => HasWaterUtility = true;
}
