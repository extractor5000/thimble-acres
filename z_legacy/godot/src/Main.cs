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
    private string _aktivEszkoz = "Vetés";
    private AruTipus _kivalasztottMag = AruTipus.Buza;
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
        _hud.OnSeedSelected += mag =>
        {
            _kivalasztottMag = mag;
            _aktivEszkoz = "Vetés";
            _audio?.Effekt("click");
            _hud.MutatToast($"Vetőmag kiválasztva: {mag}");
        };
        _hud.OnToolSelected += t =>
        {
            _audio?.Effekt("click");
            if (t is "Piac" or "Bank")
            {
                string raktarLista = _sim.Piac.Keszlet.Count == 0
                    ? "üres"
                    : string.Join(", ", _sim.Piac.Keszlet.Select(kv => $"{kv.Value:0.#} {kv.Key}"));
                _hud.MutatOldalPanel(t, $"Kassza: {_sim.Penz} Ft | Hitel: {_sim.Piac.Hitel} Ft\nRaktár ({_sim.Piac.FoglaltRaktar:0.#}/{_sim.Piac.RaktarKapacitas}): {raktarLista}");
            }
            else
            {
                _aktivEszkoz = t;
                _hud.MutatToast($"Aktív eszköz: {t} (bal kattintás a pályán)");
            }
        };
        _hud.OnSellAllRequested += () =>
        {
            if (_sim.Piac.Keszlet.Count == 0)
            {
                _hud.MutatToast("Üres a raktár — nincs mit eladni.");
                return;
            }

            string tetelek = string.Join(", ", _sim.Piac.Keszlet.Select(kv => $"{kv.Value:0.#} {kv.Key}"));
            Money bev = _sim.EladMindent();
            _hud.Frissit(_sim);
            _hud.MutatToast($"Eladva: {tetelek} (+{bev} Ft)", 4.5);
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
    public override void _UnhandledInput(InputEvent @event)
    {
        if (!_playing || _sim is null || (_photoMode?.Aktiv ?? false)) return;

        Camera3D? cam = GetViewport().GetCamera3D();
        if (cam is null) return;

        // Élő szellem-előnézet egérmozgáskor (zöld / piros / sárga)
        if (@event is InputEventMouseMotion mm)
        {
            if (_aktivEszkoz is "Szántás" or "Építés")
            {
                CsempePoz? hover = TilePicker.ValasztCsempe(cam, mm.Position);
                if (hover is not null)
                {
                    int w = _aktivEszkoz == "Építés" ? 3 : 3;
                    int d = _aktivEszkoz == "Építés" ? 2 : 3;
                    bool szabad = _sim.Parcellak.NyithatoE(hover.Value, w, d);
                    Money ar = _aktivEszkoz == "Építés" ? new Money(38000) : GameData.Koltsegek.TablaCsempe * (w * d);
                    bool nincsPenz = _sim.Penz < ar;
                    _plots?.MutatSzellem(hover.Value, w, d, szabad && !nincsPenz, szabad && nincsPenz);
                }
                else
                {
                    _plots?.ElrejtSzellem();
                }
            }
            else
            {
                _plots?.ElrejtSzellem();
            }

            return;
        }

        if (@event is not InputEventMouseButton { ButtonIndex: MouseButton.Left, Pressed: true } mb) return;

        CsempePoz? talalat = TilePicker.ValasztCsempe(cam, mb.Position);
        if (talalat is null) return;

        CsempePoz c = talalat.Value;
        VilagPoz vp = c.VilagKozepe;
        Vector3 fxPoz = new((float)vp.X, 0.45f, (float)vp.Z);

        // Először megnézzük, létező táblára kattintott-e (kijelölés + művelet)
        Szantofold? tabla = _sim.Parcellak.Tablak.FirstOrDefault(t => t.Tartalmazza(c));
        _plots?.Kijelol(tabla);

        if (tabla is not null)
        {
            if (tabla.Erett)
            {
                // Aratási animáció: a traktor végigmegy a tábla sorain pelyva-effekttel
                CsempePoz[] sorkor =
                [
                    tabla.Poz,
                    new(tabla.Poz.I + tabla.Szelesseg - 1, tabla.Poz.J),
                    new(tabla.Poz.I + tabla.Szelesseg - 1, tabla.Poz.J + tabla.Melyseg - 1),
                    new(tabla.Poz.I, tabla.Poz.J + tabla.Melyseg - 1)
                ];

                KuldTraktor(tabla.Poz, () =>
                {
                    _hud?.MutatToast("Aratás folyamatban...");
                    _diorama?.Traktor?.InditUtvonal(
                        _sim.Map,
                        sorkor,
                        erkezeskor: () =>
                        {
                            int hozam = _sim.AratTabla(tabla);
                            _plots?.FrissitTablak(_sim.Parcellak);
                            _hud?.Frissit(_sim);
                            _hud?.MutatToast($"Aratás kész: +{hozam} egység a raktárba!");
                            _audio?.Effekt("coin");
                            _fx?.Indit(FxTipus.Erme, fxPoz + new Vector3(0, 0.3f, 0));
                        },
                        pontErintve: p =>
                        {
                            _fx?.Indit(FxTipus.Pelyva, p + new Vector3(0, 0.35f, 0));
                            _audio?.Effekt("build");
                        });
                });
                return;
            }

            if (_aktivEszkoz == "Aratás")
            {
                string allapot = tabla.Noveny is null
                    ? "Üres tábla — előbb vess bele!"
                    : $"Még nem érett ({tabla.Novekedes * 100:0}%) — várd meg, míg beérik!";
                _hud?.MutatToast(allapot);
                return;
            }

            if (_aktivEszkoz == "Locsolás")
            {
                KuldTraktor(c, () =>
                {
                    tabla.Ontozott = true;
                    _plots?.FrissitTablak(_sim.Parcellak);
                    _hud?.MutatToast("Locsolás kész — öntözés aktív a táblán!");
                    _audio?.Effekt("click");
                    _fx?.Indit(FxTipus.VizPermet, fxPoz);
                });
                return;
            }

            if (_aktivEszkoz == "Vetés" && tabla.Noveny is null)
            {
                AruTipus noveny = _kivalasztottMag;
                Money magKoltseg = (GameData.Novenyek[noveny].VetomagAr * tabla.Terulet).Kerekit(0);
                KuldTraktor(c, () =>
                {
                    if (_sim.VetTabla(tabla, noveny))
                    {
                        _plots?.FrissitTablak(_sim.Parcellak);
                        _hud?.Frissit(_sim);
                        _hud?.MutatToast($"Elvetve: {noveny} (-{magKoltseg} Ft vetőmag)", 4.0);
                        _audio?.Effekt("build");
                        _fx?.Indit(FxTipus.Por, fxPoz);
                    }
                    else
                    {
                        _hud?.MutatToast($"Nem vethető ({noveny}: {magKoltseg} Ft szükséges, vagy tél van).");
                    }
                });
                return;
            }
        }

        if (_aktivEszkoz == "Szántás")
        {
            KuldTraktor(c, () =>
            {
                Szantofold? uj = _sim.Parcellak.TablaNyitas(c, 3, 3);
                if (uj is not null)
                {
                    _sim.Racs.BeallitTabla(uj.Poz, uj.Szelesseg, uj.Melyseg, uj.Id);
                    _plots?.FrissitTablak(_sim.Parcellak);
                    _plots?.Kijelol(uj);
                    _hud?.MutatToast("Új 3×3 szántóföld felszántva!");
                    _audio?.Effekt("build");
                    _fx?.Indit(FxTipus.Por, fxPoz);
                }
                else
                {
                    _hud?.MutatToast("Ide nem nyitható 3×3 tábla (foglalt / víz / domb).");
                }
            });
        }
        else if (_aktivEszkoz == "Építés")
        {
            if (_sim.Parcellak.NyithatoE(c, 3, 2))
            {
                _sim.Racs.BeallitEpulet(c, 3, 2, new EpuletId(c.Index));
                _diorama?.HozzaadEpulet(_sim.Map, $"Epulet_{c.I}_{c.J}", c, 3, 2);
                _hud?.MutatToast("Új épület felépítve!");
                _audio?.Effekt("build");
                _fx?.Indit(FxTipus.Por, fxPoz);
            }
            else
            {
                _hud?.MutatToast("Ide nem építhető (foglalt / víz / domb).");
            }
        }
    }

    private void KuldTraktor(CsempePoz cel, Action munka)
    {
        if (_sim is null || _diorama?.Traktor is null)
        {
            munka();
            return;
        }

        CsempePoz start = new VilagPoz(_diorama.Traktor.Position.X, _diorama.Traktor.Position.Z).Csempere;
        CsempePoz[] ut = _sim.Utkereso.KeresUt(start, cel);
        if (ut.Length > 0)
        {
            _hud?.MutatToast("Traktor úton a táblához...");
            _diorama.Traktor.InditUtvonal(_sim.Map, ut, munka);
        }
        else
        {
            munka();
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
