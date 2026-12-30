using Godot;
using ThimbleAcres.Sim;
using ThimbleAcres.Sim.I18n;

namespace ThimbleAcres.Ui;

/// <summary>
/// Állandó játékbeli HUD (1:1 webes elrendezés): bal felső pénz/dátum tábla,
/// jobb felső kamera/menü sáv, alsó sebesség- és eszköztár, valamint toast-értesítés (PLAN 10.2–10.3).
/// </summary>
public partial class HudController : CanvasLayer
{
    private Label? _penzLabel;
    private Label? _datumLabel;
    private Label? _toastLabel;
    private PanelContainer? _toastPanel;
    private double _toastIdo;

    /// <summary>Esemény, amikor a játékos sebességet vált (0, 1, 2, 4).</summary>
    public event Action<int>? OnSpeedSelected;

    /// <summary>Esemény, amikor a játékos eszközt választ.</summary>
    public event Action<string>? OnToolSelected;

    /// <inheritdoc />
    public override void _Ready()
    {
        Layer = 10;
        Theme tema = UiThemeBuilder.EpitsTema();

        var root = new Control { Theme = tema, MouseFilter = Control.MouseFilterEnum.Ignore };
        root.SetAnchorsPreset(Control.LayoutPreset.FullRect);
        AddChild(root);

        // Bal felső tábla: pénz + dátum (10.2.1)
        var balPanel = new PanelContainer { Position = new Vector2(12, 12) };
        root.AddChild(balPanel);
        var balBox = new VBoxContainer();
        balPanel.AddChild(balBox);

        _penzLabel = new Label { Text = "120 000 Ft" };
        _penzLabel.AddThemeFontSizeOverride("font_size", 18);
        _datumLabel = new Label { Text = "1. év · Tavasz · 1. nap" };
        balBox.AddChild(_penzLabel);
        balBox.AddChild(_datumLabel);

        // Alsó sáv: sebesség + eszközök (10.2.3)
        var alsoPanel = new PanelContainer();
        alsoPanel.SetAnchorsPreset(Control.LayoutPreset.BottomWide);
        alsoPanel.OffsetTop = -58;
        alsoPanel.OffsetLeft = 12;
        alsoPanel.OffsetRight = -12;
        alsoPanel.OffsetBottom = -10;
        root.AddChild(alsoPanel);

        var alsoBox = new HBoxContainer();
        alsoBox.AddThemeConstantOverride("separation", 6);
        alsoPanel.AddChild(alsoBox);

        foreach ((string cimke, int seb) in new[] { ("||", 0), ("1x", 1), ("2x", 2), ("4x", 4) })
        {
            var g = new Button { Text = cimke };
            int s = seb;
            g.Pressed += () => OnSpeedSelected?.Invoke(s);
            alsoBox.AddChild(g);
        }

        alsoBox.AddChild(new VSeparator());

        foreach (string eszkoz in new[] { "Szántás", "Építés", "Gép", "Piac", "Bank" })
        {
            var g = new Button { Text = eszkoz };
            string e = eszkoz;
            g.Pressed += () => OnToolSelected?.Invoke(e);
            alsoBox.AddChild(g);
        }

        // Toast értesítés (10.2.4)
        _toastPanel = new PanelContainer { Position = new Vector2(12, 86), Visible = false };
        _toastLabel = new Label();
        _toastPanel.AddChild(_toastLabel);
        root.AddChild(_toastPanel);
    }

    /// <summary>Frissíti a HUD pénz és dátum kijelzőjét.</summary>
    public void Frissit(FarmSim sim)
    {
        ArgumentNullException.ThrowIfNull(sim);
        if (_penzLabel is not null)
        {
            _penzLabel.Text = TextFormatter.Penz(sim.Penz, PenznemTipus.Huf);
        }

        if (_datumLabel is not null)
        {
            _datumLabel.Text = TextFormatter.Datum(sim.Ev, sim.Evszak, sim.EvszakNap, LocaleEngine.AktualisNyelv);
        }
    }

    /// <summary>Rövid toast üzenet megjelenítése.</summary>
    public void MutatToast(string szoveg, double idoMasodperc = 3.0)
    {
        if (_toastPanel is null || _toastLabel is null)
        {
            return;
        }

        _toastLabel.Text = szoveg;
        _toastPanel.Visible = true;
        _toastIdo = idoMasodperc;
    }

    /// <inheritdoc />
    public override void _Process(double delta)
    {
        if (_toastPanel is null || !_toastPanel.Visible)
        {
            return;
        }

        _toastIdo -= delta;
        if (_toastIdo <= 0)
        {
            _toastPanel.Visible = false;
        }
    }
}
