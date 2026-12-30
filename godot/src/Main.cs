using System.Runtime.InteropServices;
using Godot;
using ThimbleAcres.Audio;
using ThimbleAcres.I18n;
using ThimbleAcres.Sim;
using ThimbleAcres.Sim.Architecture;
using ThimbleAcres.Sim.Diagnostics;
using ThimbleAcres.Sim.Save;
using ThimbleAcres.Ui;
using ThimbleAcres.World;
using ThimbleAcres.World.Fx;

namespace ThimbleAcres;

/// <summary>
/// Main entry point for the Godot 4 C# port of Thimble Acres (Tenyérnyi Tanya).
/// Mirrors reference/js/main.js and coordinates simulation, 3D diorama, audio, and UI.
/// </summary>
public partial class Main : Node3D
{
    private CompositionRoot? _root;
    private FarmSim? _sim;
    private readonly SettingsManager _settings = new();
    private SaveManager? _saveManager;
    private SimClock _clock = new();
    private DioramaWorld? _diorama;
    private SkyLighting? _sky;
    private PlotRenderer? _plots;
    private NightLights? _nightLights;
    private CameraRig? _cameraRig;
    private PhotoMode? _photoMode;
    private AmbientLife? _ambientLife;
    private WeatherFx? _weatherFx;
    private FxSystem? _fx;
    private AudioManager? _audio;
    private TitleScreen? _titleScreen;
    private HudController? _hud;
    private Label? _statusLabel;
    private bool _playing;
    private double _napAkkumulator = GameData.NapMasodperc * 0.42;

    /// <inheritdoc />
    public override void _Ready()
    {
        LaunchOptions options = LaunchOptions.Parse(OS.GetCmdlineUserArgs());
        string logPath = ProjectSettings.GlobalizePath("user://logs/thimble_acres.log");
        var logger = new GameLogger(options.LogLevel, logPath);

        AppDomain.CurrentDomain.UnhandledException += (_, e) =>
        {
            string msg = e.ExceptionObject?.ToString() ?? "Unknown unhandled exception";
            ((IGameLogger)logger).LogError("Crash", msg);
            try
            {
                string crashPath = ProjectSettings.GlobalizePath($"user://logs/crash_{DateTime.UtcNow:yyyyMMdd_HHmmss}.txt");
                File.WriteAllText(crashPath, msg);
            }
            catch
            {
                // Best-effort crash dump.
            }
        };

        _root = new CompositionRoot(
            mode: options.Mode,
            seed: options.Seed ?? 0,
            logger: logger);
        _root.Initialize();

        _settings.Betolt();
        _settings.Alkalmaz(GetViewport());
        _saveManager = new SaveManager(ProjectSettings.GlobalizePath("user://saves"));

        ((IGameLogger)logger).LogInfo(
            "System",
            $"OS={OS.GetName()} | GPU={RenderingServer.GetVideoAdapterName()} | " +
            $"OpenGL3Fallback={RenderQualityManager.OpenGlFallbackE} | .NET={RuntimeInformation.FrameworkDescription}");

        _sim = new FarmSim(options.Seed ?? 0);

        Node3D dioramaRoot = GetNodeOrNull<Node3D>("Diorama") ?? this;
        _diorama = new DioramaWorld { Name = "DioramaWorld" };
        dioramaRoot.AddChild(_diorama);
        _diorama.Epits(_sim.Map, _sim.Evszak);

        // A Main.tscn statikus Sun / WorldEnvironment / Camera3D eltávolítása, hogy ne duplázódjon a fény (túlexponálás javítása)
        GetNodeOrNull<Node>("Sun")?.QueueFree();
        GetNodeOrNull<Node>("WorldEnvironment")?.QueueFree();
        GetNodeOrNull<Node>("Camera3D")?.QueueFree();

        _sky = new SkyLighting { Name = "SkyLighting" };
        AddChild(_sky);

        _plots = new PlotRenderer { Name = "PlotRenderer" };
        dioramaRoot.AddChild(_plots);
        _plots.FrissitTablak(_sim.Parcellak);

        _nightLights = new NightLights { Name = "NightLights" };
        dioramaRoot.AddChild(_nightLights);
        _nightLights.HozzaadFeny(new Vector3(0.5f, 1.2f, -1.5f), new Color(1.0f, 0.82f, 0.48f));

        _cameraRig = new CameraRig { Name = "CameraRig", Map = _sim.Map };
        AddChild(_cameraRig);

        _ambientLife = new AmbientLife { Name = "AmbientLife" };
        dioramaRoot.AddChild(_ambientLife);

        _weatherFx = new WeatherFx { Name = "WeatherFx" };
        dioramaRoot.AddChild(_weatherFx);

        _fx = new FxSystem { Name = "FxSystem" };
        dioramaRoot.AddChild(_fx);

        _photoMode = new PhotoMode { Name = "PhotoMode" };
        _photoMode.OnPhotoModeChanged += aktiv =>
        {
            if (_hud is not null) _hud.Visible = !aktiv && _playing;
        };
        _photoMode.OnPhotoSaved += ut => _hud?.MutatToast($"Fotó elmentve: {Path.GetFileName(ut)}");
        AddChild(_photoMode);

        _statusLabel = GetNodeOrNull<Label>("Hud/StatusLabel");
        AddChild(new DebugOverlay { Name = "DebugOverlay" });

        _audio = new AudioManager { Name = "AudioManager" };
        AddChild(_audio);

        _hud = new HudController { Name = "HudController", Visible = false };
        _hud.OnSpeedSelected += s => { _clock.BeallitSebesseg(s); _audio?.Effekt("click"); };
        _hud.OnToolSelected += t =>
        {
            _audio?.Effekt("click");
            if (t is "Piac" or "Bank")
            {
                _hud.MutatOldalPanel(t, $"Kassza: {_sim.Penz} Ft | Hitel: {_sim.Piac.Hitel} Ft | Raktár: {_sim.Piac.FoglaltRaktar:0.#}/{_sim.Piac.RaktarKapacitas}");
            }
            else
            {
                _hud.MutatToast($"Eszköz: {t}");
            }
        };
        _hud.OnSellAllRequested += () =>
        {
            Money bev = _sim.EladMindent();
            _hud.Frissit(_sim);
            _hud.MutatToast($"Eladva: {bev} Ft");
            _audio?.Effekt("coin");
            _fx?.Indit(FxTipus.Erme, new Vector3(0f, 1.2f, 0f));
        };
        _hud.OnLoanRequested += () =>
        {
            Money hitel = _sim.Piac.HitelFelvetel();
            if (hitel > Money.Nulla)
            {
                _hud.MutatToast($"Hitel felvéve: +{hitel} Ft (összesen: {_sim.Piac.Hitel} Ft)");
                _audio?.Effekt("coin");
            }
        };
        AddChild(_hud);

        _titleScreen = new TitleScreen { Name = "TitleScreen" };
        _titleScreen.OnStartRequested += _ =>
        {
            _playing = true;
            _titleScreen.Visible = false;
            _hud.Visible = true;
            if (_sim is not null) _hud.Frissit(_sim);
        };
        AddChild(_titleScreen);
        _titleScreen.FrissitElonezet(_sim.Map);

        UpdateHud();
    }

    /// <inheritdoc />
    public override void _Process(double delta)
    {
        _root?.Tick(delta);

        if (_playing && _sim is not null && !(_photoMode?.Aktiv ?? false))
        {
            _ambientLife?.Frissit((float)delta, _sim.Idojaras);
            int lepesek = _clock.Frissit(delta);
            if (lepesek > 0)
            {
                _napAkkumulator += lepesek * SimClock.FixLepes;
                if (_napAkkumulator >= GameData.NapMasodperc)
                {
                    _napAkkumulator -= GameData.NapMasodperc;
                    _sim.NapLepes();
                    _plots?.FrissitTablak(_sim.Parcellak);
                    _hud?.Frissit(_sim);
                    if (_audio is not null) _audio.AktualisEvszak = _sim.Evszak;
                }

                _sky?.Frissit((float)(_napAkkumulator / GameData.NapMasodperc), _sim.Evszak);
            }
        }

        Camera3D? cam = GetViewport().GetCamera3D();
        if (cam is not null)
        {
            _diorama?.FrissitLod(cam.GlobalPosition);
            if (_sim is not null) _weatherFx?.Frissit(_sim.Idojaras, cam.GlobalPosition);
            if (_sky is not null && _nightLights is not null)
            {
                _nightLights.Frissit(_sky.EjszakaE, cam.GlobalPosition);
            }
        }
    }

    /// <inheritdoc />
    public override void _UnhandledKeyInput(InputEvent @event)
    {
        if (!_playing || _sim is null || _saveManager is null) return;
        if (@event is not InputEventKey { Pressed: true, Echo: false } key) return;

        if (key.Keycode == Key.F5)
        {
            _saveManager.Ment("quicksave", SaveCodec.Pillanatkep(_sim, _root?.Mode ?? GameMode.ClassicFarm));
            _hud?.MutatToast("Gyorsmentés kész (F5)");
            _audio?.Effekt("goal");
        }
        else if (key.Keycode == Key.F9)
        {
            MentesAdat? adat = _saveManager.Betolt("quicksave");
            if (adat is not null)
            {
                _hud?.MutatToast($"Gyorsbetöltés: {adat.Ev}. év ({adat.Penz:0} Ft)");
                _audio?.Effekt("click");
            }
        }
    }

    /// <inheritdoc />
    public override void _ExitTree()
    {
        _root?.Dispose();
    }

    private void UpdateHud()
    {
        if (_statusLabel is null)
        {
            return;
        }

        _statusLabel.Text = $"{Locale.Title} · {OS.GetName()} ({RenderingServer.GetVideoAdapterName()})";
    }
}
