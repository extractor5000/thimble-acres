using System.Runtime.InteropServices;
using Godot;
using ThimbleAcres.I18n;
using ThimbleAcres.Sim.Architecture;
using ThimbleAcres.Sim.Diagnostics;
using ThimbleAcres.Ui;

namespace ThimbleAcres;

/// <summary>
/// Main entry point for the Godot 4 C# port of Thimble Acres (Tenyérnyi Tanya).
/// Mirrors reference/js/main.js and coordinates simulation, 3D diorama, audio, and UI.
/// </summary>
public partial class Main : Node3D
{
    private CompositionRoot? _root;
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
            seed: options.Seed ?? 1337,
            logger: logger);
        _root.Initialize();

        ((IGameLogger)logger).LogInfo(
            "System",
            $"OS={OS.GetName()} | GPU={RenderingServer.GetVideoAdapterName()} | " +
            $"Driver={OS.GetVideoAdapterDriverInfo()} | .NET={RuntimeInformation.FrameworkDescription}");

        _statusLabel = GetNodeOrNull<Label>("Hud/StatusLabel");
        AddChild(new DebugOverlay { Name = "DebugOverlay" });

        BuildPlaceholderPlinth();
        UpdateHud();
    }

    /// <inheritdoc />
    public override void _Process(double delta)
    {
        _root?.Tick(delta);
    }

    /// <inheritdoc />
    public override void _ExitTree()
    {
        _root?.Dispose();
    }

    private void BuildPlaceholderPlinth()
    {
        var diorama = GetNode<Node3D>("Diorama");

        var plinth = new MeshInstance3D
        {
            Name = "WoodenPlinth",
            Mesh = new BoxMesh { Size = new Vector3(14f, 0.8f, 14f) },
            Position = new Vector3(0f, -0.4f, 0f),
            MaterialOverride = new StandardMaterial3D
            {
                AlbedoColor = new Color(0.42f, 0.28f, 0.16f),
                Roughness = 0.85f
            }
        };

        var meadow = new MeshInstance3D
        {
            Name = "MeadowSurface",
            Mesh = new BoxMesh { Size = new Vector3(13.4f, 0.12f, 13.4f) },
            Position = new Vector3(0f, 0.06f, 0f),
            MaterialOverride = new StandardMaterial3D
            {
                AlbedoColor = new Color(0.39f, 0.57f, 0.28f),
                Roughness = 0.92f
            }
        };

        diorama.AddChild(plinth);
        diorama.AddChild(meadow);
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
