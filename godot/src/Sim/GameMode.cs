namespace ThimbleAcres;

/// <summary>
/// Separates the faithful desktop port of the original farm game (ClassicFarm)
/// from the expanded Farm -> Village -> City strategy mode (CityStrategy).
/// </summary>
public enum GameMode
{
    /// <summary>Faithful native desktop edition of Thimble Acres (no city/tax expansion).</summary>
    ClassicFarm = 0,

    /// <summary>Expanded Farm -> Village -> City strategy edition (utilities, zoning, taxes, economy).</summary>
    CityStrategy = 1
}
