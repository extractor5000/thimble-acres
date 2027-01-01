namespace ThimbleAcres.Sim.Diagnostics;

/// <summary>
/// Severity levels for structured game logging.
/// </summary>
public enum LogLevel
{
    /// <summary>Detailed diagnostic trace messages.</summary>
    Trace = 0,

    /// <summary>General informational lifecycle events.</summary>
    Info = 1,

    /// <summary>Recoverable warnings and anomalies.</summary>
    Warn = 2,

    /// <summary>Errors and unhandled failures.</summary>
    Error = 3
}

/// <summary>
/// Abstraction for structured, leveled logging.
/// </summary>
public interface IGameLogger : IDisposable
{
    /// <summary>Gets or sets the minimum level that will be recorded.</summary>
    LogLevel MinLevel { get; set; }

    /// <summary>Logs a message at the specified severity level.</summary>
    void Log(LogLevel level, string category, string message);

    /// <summary>Logs an informational message.</summary>
    void LogInfo(string category, string message) => Log(LogLevel.Info, category, message);

    /// <summary>Logs a warning message.</summary>
    void LogWarn(string category, string message) => Log(LogLevel.Warn, category, message);

    /// <summary>Logs an error message.</summary>
    void LogError(string category, string message) => Log(LogLevel.Error, category, message);
}

/// <summary>
/// Thread-safe leveled logger with optional rotating file sink.
/// </summary>
public sealed class GameLogger : IGameLogger
{
    private readonly object _sync = new();
    private readonly List<string> _entries = [];
    private readonly string? _logFilePath;
    private readonly long _maxFileBytes;

    /// <summary>
    /// Creates a new logger instance.
    /// </summary>
    /// <param name="minLevel">Minimum severity level to record.</param>
    /// <param name="logFilePath">Optional file path for persistent log output.</param>
    /// <param name="maxFileBytes">Maximum log file size in bytes before rotation.</param>
    public GameLogger(LogLevel minLevel = LogLevel.Info, string? logFilePath = null, long maxFileBytes = 1024 * 1024)
    {
        MinLevel = minLevel;
        _logFilePath = logFilePath;
        _maxFileBytes = maxFileBytes;
    }

    /// <inheritdoc />
    public LogLevel MinLevel { get; set; }

    /// <summary>Gets a snapshot of recent in-memory log entries.</summary>
    public IReadOnlyList<string> Entries
    {
        get
        {
            lock (_sync)
            {
                return _entries.ToArray();
            }
        }
    }

    /// <inheritdoc />
    public void Log(LogLevel level, string category, string message)
    {
        if (level < MinLevel)
        {
            return;
        }

        string line = $"[{DateTime.UtcNow:O}] [{level.ToString().ToUpperInvariant()}] [{category}] {message}";
        lock (_sync)
        {
            _entries.Add(line);
            if (_entries.Count > 500)
            {
                _entries.RemoveAt(0);
            }

            WriteToFileIfConfigured(line);
        }
    }

    private void WriteToFileIfConfigured(string line)
    {
        if (string.IsNullOrWhiteSpace(_logFilePath))
        {
            return;
        }

        try
        {
            string? dir = Path.GetDirectoryName(_logFilePath);
            if (!string.IsNullOrEmpty(dir))
            {
                Directory.CreateDirectory(dir);
            }

            if (File.Exists(_logFilePath) && new FileInfo(_logFilePath).Length >= _maxFileBytes)
            {
                string backupPath = _logFilePath + ".1";
                if (File.Exists(backupPath))
                {
                    File.Delete(backupPath);
                }

                File.Move(_logFilePath, backupPath);
            }

            File.AppendAllText(_logFilePath, line + Environment.NewLine);
        }
        catch
        {
            // Logging must never crash the simulation.
        }
    }

    /// <inheritdoc />
    public void Dispose()
    {
        // No unmanaged handles kept open between writes.
    }
}
