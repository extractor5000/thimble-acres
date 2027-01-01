using Godot;

namespace ThimbleAcres.Ui;

/// <summary>
/// A webes reference/css/style.css meleg papír/fa makett-palettájának 1:1 Godot Theme fordítása (PLAN 10.5).
/// </summary>
public static class UiThemeBuilder
{
    /// <summary>Meleg papír panel háttér.</summary>
    public static readonly Color PapirHatter = new(0.96f, 0.93f, 0.86f, 0.94f);

    /// <summary>Sötét fa keret és szöveg.</summary>
    public static readonly Color FaKeret = new(0.32f, 0.22f, 0.14f);

    /// <summary>Kiemelő zöld gomb.</summary>
    public static readonly Color ZoldGomb = new(0.31f, 0.56f, 0.24f);

    /// <summary>Létrehozza az egységes meleg makett Godot <see cref="Theme"/> erőforrást.</summary>
    public static Theme EpitsTema()
    {
        var theme = new Theme();

        var panelBox = new StyleBoxFlat
        {
            BgColor = PapirHatter,
            BorderColor = FaKeret,
            BorderWidthLeft = 2,
            BorderWidthTop = 2,
            BorderWidthRight = 2,
            BorderWidthBottom = 3,
            CornerRadiusTopLeft = 10,
            CornerRadiusTopRight = 10,
            CornerRadiusBottomLeft = 10,
            CornerRadiusBottomRight = 10,
            ContentMarginLeft = 12,
            ContentMarginRight = 12,
            ContentMarginTop = 8,
            ContentMarginBottom = 8
        };
        theme.SetStylebox("panel", "PanelContainer", panelBox);

        var btnNormal = new StyleBoxFlat
        {
            BgColor = new Color(0.92f, 0.87f, 0.77f),
            BorderColor = FaKeret,
            BorderWidthLeft = 1,
            BorderWidthTop = 1,
            BorderWidthRight = 1,
            BorderWidthBottom = 2,
            CornerRadiusTopLeft = 8,
            CornerRadiusTopRight = 8,
            CornerRadiusBottomLeft = 8,
            CornerRadiusBottomRight = 8,
            ContentMarginLeft = 10,
            ContentMarginRight = 10,
            ContentMarginTop = 6,
            ContentMarginBottom = 6
        };

        var btnHover = (StyleBoxFlat)btnNormal.Duplicate();
        btnHover.BgColor = new Color(0.98f, 0.94f, 0.85f);

        var btnPressed = (StyleBoxFlat)btnNormal.Duplicate();
        btnPressed.BgColor = ZoldGomb;

        theme.SetStylebox("normal", "Button", btnNormal);
        theme.SetStylebox("hover", "Button", btnHover);
        theme.SetStylebox("pressed", "Button", btnPressed);
        theme.SetColor("font_color", "Button", FaKeret);
        theme.SetColor("font_hover_color", "Button", FaKeret);
        theme.SetColor("font_pressed_color", "Button", Colors.White);
        theme.SetColor("font_color", "Label", FaKeret);

        return theme;
    }
}
