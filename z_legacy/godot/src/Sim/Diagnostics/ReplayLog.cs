namespace ThimbleAcres.Sim.Diagnostics;

/// <summary>
/// Records a single deterministic simulation command for bug reproduction.
/// </summary>
public readonly record struct ReplayEntry(int Tick, string Command, string Payload);

/// <summary>
/// Deterministic reproduction log storing the initial seed and command sequence.
/// </summary>
public sealed class ReplayLog
{
    private readonly List<ReplayEntry> _entries = [];

    /// <summary>Creates a replay log bound to a specific initial RNG seed.</summary>
    public ReplayLog(int seed)
    {
        Seed = seed;
    }

    /// <summary>Gets the initial RNG seed.</summary>
    public int Seed { get; }

    /// <summary>Gets all recorded command entries.</summary>
    public IReadOnlyList<ReplayEntry> Entries => _entries;

    /// <summary>Appends a command entry to the replay log.</summary>
    public void Record(int tick, string command, string payload = "")
    {
        _entries.Add(new ReplayEntry(tick, command, payload));
    }

    /// <summary>Clears all recorded entries.</summary>
    public void Clear() => _entries.Clear();
}
