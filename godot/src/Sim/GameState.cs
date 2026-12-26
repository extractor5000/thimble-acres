namespace ThimbleAcres.Sim;

/// <summary>
/// Pure C# simulation root (no Godot Engine dependencies).
/// Port target for reference/js/sim.js, data.js, fleet.js, map.js, and share.js.
/// </summary>
public sealed class GameState
{
    public int Year { get; private set; } = 1;
    public int Day { get; private set; } = 1;
    public double ElapsedSeconds { get; private set; }

    public void Step(double deltaSeconds)
    {
        if (deltaSeconds <= 0) return;
        ElapsedSeconds += deltaSeconds;
    }
}
