namespace ThimbleAcres.I18n;

/// <summary>
/// Localization entry point (HU / EN).
/// Port target for reference/js/i18n.js and reference/js/lang/{hu,en}.js.
/// </summary>
public static class Locale
{
    public static string Code { get; set; } = "hu";

    public static string Title => Code == "hu" ? "Tenyérnyi Tanya" : "Thimble Acres";
}
