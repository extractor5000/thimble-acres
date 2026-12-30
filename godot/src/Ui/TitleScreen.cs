using Godot;
using ThimbleAcres.Sim;
using ThimbleAcres.Sim.I18n;

namespace ThimbleAcres.Ui;

/// <summary>
/// Főképernyő (TitleScreen): HU/EN nyelvváltó, Folytatás / Új játék / Napi kihívás,
/// játékmód-választó és Minimap előnézet (PLAN 10.1).
/// </summary>
public partial class TitleScreen : CanvasLayer
{
    private Label? _cim;
    private Button? _folytatGomb;
    private Button? _ujJatekGomb;
    private Button? _napiGomb;
    private Button? _nyelvGomb;
    private MinimapControl? _minimap;

    /// <summary>Esemény, amikor a játékos elindítja a játékot.</summary>
    public event Action<GameMode>? OnStartRequested;

    /// <inheritdoc />
    public override void _Ready()
    {
        Layer = 20;

        var root = new CenterContainer
        {
            Theme = UiThemeBuilder.EpitsTema()
        };
        root.SetAnchorsPreset(Control.LayoutPreset.FullRect);
        AddChild(root);

        var panel = new PanelContainer();
        root.AddChild(panel);

        var vbox = new VBoxContainer { CustomMinimumSize = new Vector2(320, 0) };
        vbox.AddThemeConstantOverride("separation", 10);
        panel.AddChild(vbox);

        _cim = new Label { HorizontalAlignment = HorizontalAlignment.Center };
        _cim.AddThemeFontSizeOverride("font_size", 24);
        vbox.AddChild(_cim);

        _minimap = new MinimapControl();
        vbox.AddChild(_minimap);

        _folytatGomb = new Button();
        _folytatGomb.Pressed += () => OnStartRequested?.Invoke(GameMode.ClassicFarm);
        vbox.AddChild(_folytatGomb);

        _ujJatekGomb = new Button();
        _ujJatekGomb.Pressed += () => OnStartRequested?.Invoke(GameMode.ClassicFarm);
        vbox.AddChild(_ujJatekGomb);

        _napiGomb = new Button();
        _napiGomb.Pressed += () => OnStartRequested?.Invoke(GameMode.CityStrategy);
        vbox.AddChild(_napiGomb);

        _nyelvGomb = new Button();
        _nyelvGomb.Pressed += () =>
        {
            LocaleEngine.AktualisNyelv = LocaleEngine.AktualisNyelv == NyelvKod.Hu ? NyelvKod.En : NyelvKod.Hu;
        };
        vbox.AddChild(_nyelvGomb);

        LocaleEngine.OnLanguageChanged += FrissitFeliratok;
        FrissitFeliratok(LocaleEngine.AktualisNyelv);
    }

    /// <summary>Frissíti a címképernyő minimap előnézetét.</summary>
    public void FrissitElonezet(FarmMap map) => _minimap?.Frissit(map);

    private void FrissitFeliratok(NyelvKod nyelv)
    {
        if (_cim is null || _folytatGomb is null || _ujJatekGomb is null || _napiGomb is null || _nyelvGomb is null)
        {
            return;
        }

        _cim.Text = LocaleEngine.Szoveg("app.title", nyelv);
        _folytatGomb.Text = LocaleEngine.Szoveg("menu.continue", nyelv);
        _ujJatekGomb.Text = $"{LocaleEngine.Szoveg("menu.new_game", nyelv)} ({LocaleEngine.Szoveg("mode.classic", nyelv)})";
        _napiGomb.Text = $"{LocaleEngine.Szoveg("menu.new_game", nyelv)} ({LocaleEngine.Szoveg("mode.city", nyelv)})";
        _nyelvGomb.Text = nyelv == NyelvKod.Hu ? "Nyelv: Magyar → English" : "Language: English → Magyar";
    }

    /// <inheritdoc />
    public override void _ExitTree()
    {
        LocaleEngine.OnLanguageChanged -= FrissitFeliratok;
    }
}
