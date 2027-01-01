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
    private PanelContainer? _oldalPanel;
    private Label? _oldalCim;
    private Label? _oldalSzoveg;
    private Button? _magGomb;
    private double _toastIdo;

    /// <summary>Esemény, amikor a játékos sebességet vált (0, 1, 2, 4).</summary>
    public event Action<int>? OnSpeedSelected;

    /// <summary>Esemény, amikor a játékos eszközt választ.</summary>
    public event Action<string>? OnToolSelected;

    /// <summary>Esemény, amikor a játékos vetőmagot vált (Búza / Kukorica / Zab / Napraforgó / Paprika).</summary>
    public event Action<AruTipus>? OnSeedSelected;

    /// <summary>Esemény, amikor a játékos a Piac panelről mindent elad.</summary>
    public event Action? OnSellAllRequested;

    /// <summary>Esemény, amikor a játékos hitelt vesz fel a Bank panelről.</summary>
    public event Action? OnLoanRequested;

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

        foreach (string eszkoz in new[] { "Szántás", "Vetés", "Locsolás", "Aratás", "Építés", "Piac", "Bank" })
        {
            var g = new Button { Text = eszkoz };
            string e = eszkoz;
            g.Pressed += () => OnToolSelected?.Invoke(e);
            alsoBox.AddChild(g);
        }

        alsoBox.AddChild(new VSeparator());

        AruTipus[] magok =
        [
            AruTipus.Buza, AruTipus.Kukorica, AruTipus.Zab, AruTipus.Napraforgo,
            AruTipus.Krumpli, AruTipus.Tok, AruTipus.Paprika, AruTipus.Levendula, AruTipus.Lucerna
        ];
        int magIdx = 0;
        _magGomb = new Button { Text = "Mag: Búza (260 Ft)" };
        _magGomb.Pressed += () =>
        {
            magIdx = (magIdx + 1) % magok.Length;
            AruTipus kovetkezo = magok[magIdx];
            string nev = LocaleEngine.Szoveg($"crop.{kovetkezo.ToString().ToLowerInvariant()}");
            Money ar = GameData.Novenyek[kovetkezo].VetomagAr;
            _magGomb.Text = $"Mag: {nev} ({ar} Ft)";
            OnSeedSelected?.Invoke(kovetkezo);
        };
        alsoBox.AddChild(_magGomb);

        // Toast értesítés (10.2.4)
        _toastPanel = new PanelContainer { Position = new Vector2(12, 86), Visible = false };
        _toastLabel = new Label();
        _toastPanel.AddChild(_toastLabel);
        root.AddChild(_toastPanel);

        // Interaktív oldalsó panel (Piac / Bank / F1 súgó — 10.3, 11.8.4)
        _oldalPanel = new PanelContainer { Visible = false };
        _oldalPanel.SetAnchorsPreset(Control.LayoutPreset.TopRight);
        _oldalPanel.OffsetLeft = -290;
        _oldalPanel.OffsetRight = -12;
        _oldalPanel.OffsetTop = 12;
        _oldalPanel.OffsetBottom = 260;
        root.AddChild(_oldalPanel);

        var oldalBox = new VBoxContainer();
        oldalBox.AddThemeConstantOverride("separation", 8);
        _oldalPanel.AddChild(oldalBox);

        _oldalCim = new Label();
        _oldalCim.AddThemeFontSizeOverride("font_size", 16);
        _oldalSzoveg = new Label { AutowrapMode = TextServer.AutowrapMode.WordSmart };
        oldalBox.AddChild(_oldalCim);
        oldalBox.AddChild(_oldalSzoveg);

        var eladGomb = new Button { Text = "Mindent elad (Piac)" };
        eladGomb.Pressed += () => OnSellAllRequested?.Invoke();
        oldalBox.AddChild(eladGomb);

        var hitelGomb = new Button { Text = "Hitel felvétele (+50 000 Ft)" };
        hitelGomb.Pressed += () => OnLoanRequested?.Invoke();
        oldalBox.AddChild(hitelGomb);

        var bezarGomb = new Button { Text = "Bezárás (Esc)" };
        bezarGomb.Pressed += () => _oldalPanel.Visible = false;
        oldalBox.AddChild(bezarGomb);
    }

    /// <summary>Megnyitja az oldalsó panelt adott címmel és szöveggel.</summary>
    public void MutatOldalPanel(string cim, string szoveg)
    {
        if (_oldalPanel is null || _oldalCim is null || _oldalSzoveg is null) return;
        _oldalCim.Text = cim;
        _oldalSzoveg.Text = szoveg;
        _oldalPanel.Visible = true;
    }

    /// <summary>Bezárja az oldalsó panelt (Esc).</summary>
    public void BezarOldalPanel()
    {
        if (_oldalPanel is not null) _oldalPanel.Visible = false;
    }

    /// <inheritdoc />
    public override void _UnhandledKeyInput(InputEvent @event)
    {
        if (@event is not InputEventKey { Pressed: true, Echo: false } key) return;
        if (key.Keycode == Key.Escape) BezarOldalPanel();
        else if (key.Keycode == Key.H) Visible = !Visible;
        else if (key.Keycode == Key.F1)
        {
            MutatOldalPanel("Gyorsbillentyűk (F1)", "1–4: Kameramód | WASD: Mozgás | Jobb gomb: Forgatás | Görgő: Zoom | P/Space: Fotó | F3: FPS | F5/F9: Mentés/Betöltés | H: HUD");
        }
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
