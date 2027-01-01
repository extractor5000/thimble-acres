namespace ThimbleAcres.Sim.Architecture;

/// <summary>
/// Time source abstraction for deterministic testing.
/// </summary>
public interface IClock
{
    /// <summary>Gets the current UTC timestamp.</summary>
    DateTime UtcNow { get; }
}

/// <summary>
/// Default system clock implementation.
/// </summary>
public sealed class SystemClock : IClock
{
    /// <inheritdoc />
    public DateTime UtcNow => DateTime.UtcNow;
}

/// <summary>
/// Storage abstraction for saves, settings, and logs.
/// </summary>
public interface IStorage
{
    /// <summary>Returns true if the given relative key exists.</summary>
    bool Exists(string key);

    /// <summary>Reads UTF-8 text from the given key, or null if missing.</summary>
    string? ReadAllText(string key);

    /// <summary>Writes UTF-8 text to the given key.</summary>
    void WriteAllText(string key, string content);

    /// <summary>Deletes the given key if it exists.</summary>
    void Delete(string key);
}

/// <summary>
/// In-memory storage implementation for unit tests.
/// </summary>
public sealed class InMemoryStorage : IStorage
{
    private readonly Dictionary<string, string> _store = new(StringComparer.Ordinal);

    /// <inheritdoc />
    public bool Exists(string key) => _store.ContainsKey(key);

    /// <inheritdoc />
    public string? ReadAllText(string key) => _store.TryGetValue(key, out string? value) ? value : null;

    /// <inheritdoc />
    public void WriteAllText(string key, string content) => _store[key] = content;

    /// <inheritdoc />
    public void Delete(string key) => _store.Remove(key);
}

/// <summary>
/// Deterministic random number generator abstraction.
/// </summary>
public interface IRng
{
    /// <summary>Gets the initial seed of this generator.</summary>
    int Seed { get; }

    /// <summary>Returns a non-negative random integer less than <paramref name="maxExclusive"/>.</summary>
    int NextInt(int maxExclusive);

    /// <summary>Returns a random integer in [<paramref name="minInclusive"/>, <paramref name="maxExclusive"/>).</summary>
    int NextInt(int minInclusive, int maxExclusive);

    /// <summary>Returns a random double in [0.0, 1.0).</summary>
    double NextDouble();
}

/// <summary>
/// Seeded deterministic PRNG (Mulberry32-based) for reproducible simulations and tests.
/// </summary>
public sealed class SeededRandom : IRng
{
    private uint _state;

    /// <summary>Creates a new deterministic PRNG with the specified seed.</summary>
    public SeededRandom(int seed)
    {
        Seed = seed;
        _state = unchecked((uint)seed);
    }

    /// <inheritdoc />
    public int Seed { get; }

    /// <inheritdoc />
    public int NextInt(int maxExclusive)
    {
#if NET8_0_OR_GREATER
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(maxExclusive);
#else
        if (maxExclusive <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(maxExclusive));
        }
#endif

        return (int)(NextUInt32() % (uint)maxExclusive);
    }

    /// <inheritdoc />
    public int NextInt(int minInclusive, int maxExclusive)
    {
#if NET8_0_OR_GREATER
        ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(maxExclusive, minInclusive);
#else
        if (maxExclusive <= minInclusive)
        {
            throw new ArgumentOutOfRangeException(nameof(maxExclusive));
        }
#endif

        uint range = unchecked((uint)(maxExclusive - minInclusive));
        return unchecked(minInclusive + (int)(NextUInt32() % range));
    }

    /// <inheritdoc />
    public double NextDouble() => NextUInt32() / (double)uint.MaxValue;

    private uint NextUInt32()
    {
        uint t = _state += 0x6D2B79F5u;
        t = (t ^ (t >> 15)) * (t | 1u);
        t ^= t + ((t ^ (t >> 7)) * (t | 61u));
        return t ^ (t >> 14);
    }
}

/// <summary>
/// Unified lifecycle contract for all simulation subsystems.
/// </summary>
public interface ISubsystem : IDisposable
{
    /// <summary>Initializes the subsystem.</summary>
    void Initialize();

    /// <summary>Advances the subsystem by <paramref name="deltaSeconds"/>.</summary>
    void Tick(double deltaSeconds);

    /// <summary>Resets the subsystem to its initial state.</summary>
    void Reset();
}
