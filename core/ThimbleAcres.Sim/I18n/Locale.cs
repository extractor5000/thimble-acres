namespace ThimbleAcres.I18n;

/// <summary>
/// Localization entry point (HU / EN).
/// Port target for reference/js/i18n.js and reference/js/lang/{hu,en}.js.
/// </summary>
public static class Locale
{
    /// <summary>Aktuális nyelvkód ("hu" vagy "en").</summary>
    public static string Code { get; set; } = "hu";

    /// <summary>A játék lokalizált címe.</summary>
    public static string Title => Code == "hu" ? "Tenyérnyi Tanya" : "Thimble Acres";
}
