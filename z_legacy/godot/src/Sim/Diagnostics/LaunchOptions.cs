using System.Globalization;

namespace ThimbleAcres.Sim.Diagnostics;

/// <summary>
/// Parsed developer command-line launch options (--seed, --mode, --benchmark, --log-level).
/// </summary>
public sealed record LaunchOptions(
    int? Seed = null,
    GameMode Mode = GameMode.ClassicFarm,
    bool Benchmark = false,
    LogLevel LogLevel = LogLevel.Info)
{
    /// <summary>
    /// Parses command-line arguments into strongly typed launch options.
    /// </summary>
    public static LaunchOptions Parse(IEnumerable<string> args)
    {
        int? seed = null;
        GameMode mode = GameMode.ClassicFarm;
        bool benchmark = false;
        LogLevel logLevel = LogLevel.Info;

        string[] list = args.ToArray();
        for (int i = 0; i < list.Length; i++)
        {
            string arg = list[i];
            if (arg.Equals("--seed", StringComparison.OrdinalIgnoreCase) && i + 1 < list.Length)
            {
                if (int.TryParse(list[++i], NumberStyles.Integer, CultureInfo.InvariantCulture, out int parsed))
                {
                    seed = parsed;
                }
            }
            else if (arg.Equals("--mode", StringComparison.OrdinalIgnoreCase) && i + 1 < list.Length)
            {
                if (Enum.TryParse<GameMode>(list[++i], ignoreCase: true, out GameMode parsedMode))
                {
                    mode = parsedMode;
                }
            }
            else if (arg.Equals("--benchmark", StringComparison.OrdinalIgnoreCase))
            {
                benchmark = true;
            }
            else if (arg.Equals("--log-level", StringComparison.OrdinalIgnoreCase) && i + 1 < list.Length)
            {
                if (Enum.TryParse<LogLevel>(list[++i], ignoreCase: true, out LogLevel parsedLevel))
                {
                    logLevel = parsedLevel;
                }
            }
        }

        return new LaunchOptions(seed, mode, benchmark, logLevel);
    }
}
