namespace ThimbleAcres.Sim;

/// <summary>
/// Pure C# simulation root (no Godot Engine dependencies).
/// Port target for reference/js/sim.js, data.js, fleet.js, map.js, and share.js.
/// </summary>
public sealed class GameState
{
    /// <summary>Gets the current in-game year (1-based).</summary>
    public int Year { get; private set; } = 1;

    /// <summary>Gets the current in-game day (1-based).</summary>
    public int Day { get; private set; } = 1;

    /// <summary>Gets the total elapsed simulation time in seconds.</summary>
    public double ElapsedSeconds { get; private set; }

    /// <summary>Advances the simulation clock by <paramref name="deltaSeconds"/>.</summary>
    public void Step(double deltaSeconds)
    {
        if (deltaSeconds <= 0)
        {
            return;
        }

        ElapsedSeconds += deltaSeconds;
    }

    /// <summary>Resets the simulation state back to Year 1, Day 1.</summary>
    public void Reset()
    {
        Year = 1;
        Day = 1;
        ElapsedSeconds = 0;
    }
}
