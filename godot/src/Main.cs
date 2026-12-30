using System.Runtime.InteropServices;
using Godot;
using ThimbleAcres.I18n;
using ThimbleAcres.Sim;
using ThimbleAcres.Sim.Architecture;
using ThimbleAcres.Sim.Diagnostics;
using ThimbleAcres.Ui;
using ThimbleAcres.World;

namespace ThimbleAcres;

/// <summary>
/// Main entry point for the Godot 4 C# port of Thimble Acres (Tenyérnyi Tanya).
/// Mirrors reference/js/main.js and coordinates simulation, 3D diorama, audio, and UI.
/// </summary>
public partial class Main : Node3D
{
    private CompositionRoot? _root;
    private FarmSim? _sim;
    private DioramaWorld? _diorama;
    private SkyLighting? _sky;
    private PlotRenderer? _plots;
    private NightLights? _nightLights;
    private Label? _statusLabel;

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

        RenderQualityManager.Alkalmaz(GetViewport(), GrafikaiProfil.Kozepes);

        ((IGameLogger)logger).LogInfo(
            "System",
            $"OS={OS.GetName()} | GPU={RenderingServer.GetVideoAdapterName()} | " +
            $"OpenGL3Fallback={RenderQualityManager.OpenGlFallbackE} | .NET={RuntimeInformation.FrameworkDescription}");

        _sim = new FarmSim(options.Seed ?? 0);

        Node3D dioramaRoot = GetNodeOrNull<Node3D>("Diorama") ?? this;
        _diorama = new DioramaWorld { Name = "DioramaWorld" };
        dioramaRoot.AddChild(_diorama);
        _diorama.Epits(_sim.Map, _sim.Evszak);

        _sky = new SkyLighting { Name = "SkyLighting" };
        AddChild(_sky);

        _plots = new PlotRenderer { Name = "PlotRenderer" };
        dioramaRoot.AddChild(_plots);
        _plots.FrissitTablak(_sim.Parcellak);

        _nightLights = new NightLights { Name = "NightLights" };
        dioramaRoot.AddChild(_nightLights);
        _nightLights.HozzaadFeny(new Vector3(0.5f, 1.2f, -1.5f), new Color(1.0f, 0.82f, 0.48f));

        _statusLabel = GetNodeOrNull<Label>("Hud/StatusLabel");
        AddChild(new DebugOverlay { Name = "DebugOverlay" });

        UpdateHud();
    }

    /// <inheritdoc />
    public override void _Process(double delta)
    {
        _root?.Tick(delta);
        if (_sky is not null && _nightLights is not null)
        {
            Camera3D? cam = GetViewport().GetCamera3D();
            _nightLights.Frissit(_sky.EjszakaE, cam?.GlobalPosition ?? Vector3.Zero);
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
