using Godot;

namespace ThimbleAcres.Ui;

/// <summary>
/// Lightweight FPS, frame time, and memory debug overlay (toggled with F3).
/// </summary>
public partial class DebugOverlay : CanvasLayer
{
    private Label? _label;
    private double _elapsed;

    /// <inheritdoc />
    public override void _Ready()
    {
        Layer = 100;
        Visible = false;

        _label = new Label
        {
            Position = new Vector2(12f, 44f),
            Text = string.Empty
        };
        _label.AddThemeColorOverride("font_color", new Color(0.95f, 0.98f, 0.85f));
        _label.AddThemeColorOverride("font_shadow_color", new Color(0f, 0f, 0f, 0.8f));
        AddChild(_label);
    }

    /// <inheritdoc />
    public override void _UnhandledKeyInput(InputEvent @event)
    {
        if (@event is InputEventKey { Pressed: true, Echo: false, Keycode: Key.F3 })
        {
            Visible = !Visible;
        }
    }

    /// <inheritdoc />
    public override void _Process(double delta)
    {
        if (!Visible || _label is null)
        {
            return;
        }

        _elapsed += delta;
        if (_elapsed < 0.25)
        {
            return;
        }

        _elapsed = 0;
        double fps = Engine.GetFramesPerSecond();
        double frameMs = fps > 0 ? 1000.0 / fps : 0.0;
        double staticMemMb = OS.GetStaticMemoryUsage() / (1024.0 * 1024.0);
        string adapter = RenderingServer.GetVideoAdapterName();

        _label.Text = $"FPS: {fps:F0} ({frameMs:F1} ms) | Mem: {staticMemMb:F1} MB | GPU: {adapter}";
    }
}
