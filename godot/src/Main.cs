using Godot;
using ThimbleAcres.I18n;
using ThimbleAcres.Sim;

namespace ThimbleAcres;

/// <summary>
/// Main entry point for the Godot 4 C# port of Thimble Acres (Tenyérnyi Tanya).
/// Mirrors reference/js/main.js and coordinates simulation, 3D diorama, audio, and UI.
/// </summary>
public partial class Main : Node3D
{
    private readonly GameState _state = new();
    private Label? _statusLabel;

    public override void _Ready()
    {
        _statusLabel = GetNodeOrNull<Label>("Hud/StatusLabel");
        BuildPlaceholderPlinth();
        UpdateHud();
    }

    public override void _Process(double delta)
    {
        _state.Step(delta);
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
        if (_statusLabel is null) return;
        _statusLabel.Text = $"{Locale.Title} · {OS.GetName()} ({RenderingServer.GetVideoAdapterName()})";
    }
}
