using ThimbleAcres.Sim.Diagnostics;

namespace ThimbleAcres.Sim.Architecture;

/// <summary>
/// Central composition root that wires core simulation services and manages subsystem lifecycles
/// without relying on global singletons.
/// </summary>
public sealed class CompositionRoot : ISubsystem
{
    private readonly List<ISubsystem> _subsystems = [];

    /// <summary>
    /// Creates a new composition root with explicit dependencies.
    /// </summary>
    public CompositionRoot(
        GameMode mode = GameMode.ClassicFarm,
        int seed = 1337,
        IClock? clock = null,
        IStorage? storage = null,
        IRng? rng = null,
        IGameLogger? logger = null)
    {
        Mode = mode;
        Clock = clock ?? new SystemClock();
        Storage = storage ?? new InMemoryStorage();
        Rng = rng ?? new SeededRandom(seed);
        Logger = logger ?? new GameLogger();
        Replay = new ReplayLog(Rng.Seed);
        State = new GameState();
    }

    /// <summary>Gets the active game mode (ClassicFarm or CityStrategy).</summary>
    public GameMode Mode { get; }

    /// <summary>Gets whether city/tax strategy features are enabled.</summary>
    public bool IsCityStrategyEnabled => Mode == GameMode.CityStrategy;

    /// <summary>Gets the clock service.</summary>
    public IClock Clock { get; }

    /// <summary>Gets the storage service.</summary>
    public IStorage Storage { get; }

    /// <summary>Gets the deterministic RNG service.</summary>
    public IRng Rng { get; }

    /// <summary>Gets the structured logger.</summary>
    public IGameLogger Logger { get; }

    /// <summary>Gets the deterministic replay log.</summary>
    public ReplayLog Replay { get; }

    /// <summary>Gets the root simulation state.</summary>
    public GameState State { get; }

    /// <summary>Gets whether <see cref="Initialize"/> has been called.</summary>
    public bool IsInitialized { get; private set; }

    /// <summary>Registers an additional managed subsystem.</summary>
    public void RegisterSubsystem(ISubsystem subsystem)
    {
        ArgumentNullException.ThrowIfNull(subsystem);
        _subsystems.Add(subsystem);
    }

    /// <inheritdoc />
    public void Initialize()
    {
        if (IsInitialized)
        {
            return;
        }

        foreach (ISubsystem subsystem in _subsystems)
        {
            subsystem.Initialize();
        }

        IsInitialized = true;
        Logger.LogInfo("Bootstrap", $"Initialized CompositionRoot (Mode={Mode}, Seed={Rng.Seed}).");
    }

    /// <inheritdoc />
    public void Tick(double deltaSeconds)
    {
        if (!IsInitialized || deltaSeconds <= 0)
        {
            return;
        }

        State.Step(deltaSeconds);
        foreach (ISubsystem subsystem in _subsystems)
        {
            subsystem.Tick(deltaSeconds);
        }
    }

    /// <inheritdoc />
    public void Reset()
    {
        State.Reset();
        Replay.Clear();
        foreach (ISubsystem subsystem in _subsystems)
        {
            subsystem.Reset();
        }
    }

    /// <inheritdoc />
    public void Dispose()
    {
        foreach (ISubsystem subsystem in _subsystems)
        {
            subsystem.Dispose();
        }

        Logger.Dispose();
    }
}
