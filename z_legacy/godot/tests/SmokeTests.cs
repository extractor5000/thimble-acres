using ThimbleAcres.City;
using ThimbleAcres.Sim;
using ThimbleAcres.Sim.Architecture;
using ThimbleAcres.Sim.Diagnostics;
using Xunit;

namespace ThimbleAcres.Tests;

public sealed class SmokeTests
{
    [Fact]
    public void GameState_StepsAndResetsCleanly()
    {
        var state = new GameState();
        Assert.Equal(1, state.Year);
        Assert.Equal(1, state.Day);
        Assert.Equal(0.0, state.ElapsedSeconds);

        state.Step(1.5);
        state.Step(-2.0);
        Assert.Equal(1.5, state.ElapsedSeconds, 5);

        state.Reset();
        Assert.Equal(0.0, state.ElapsedSeconds);
    }

    [Fact]
    public void CompositionRoot_ManagesLifecycleAndMode()
    {
        using var root = new CompositionRoot(mode: GameMode.CityStrategy, seed: 42);
        Assert.False(root.IsInitialized);
        Assert.True(root.IsCityStrategyEnabled);

        root.Initialize();
        Assert.True(root.IsInitialized);

        root.Tick(0.5);
        Assert.Equal(0.5, root.State.ElapsedSeconds, 5);

        root.Replay.Record(1, "plow", "10,12");
        Assert.Single(root.Replay.Entries);

        root.Reset();
        Assert.Equal(0.0, root.State.ElapsedSeconds);
        Assert.Empty(root.Replay.Entries);
    }

    [Fact]
    public void SeededRandom_IsDeterministic()
    {
        var a = new SeededRandom(2026);
        var b = new SeededRandom(2026);

        for (int i = 0; i < 50; i++)
        {
            Assert.Equal(a.NextInt(1000), b.NextInt(1000));
            Assert.Equal(a.NextDouble(), b.NextDouble());
        }
    }

    [Fact]
    public void LaunchOptions_ParsesCliArguments()
    {
        LaunchOptions opts = LaunchOptions.Parse(["--seed", "99", "--mode", "CityStrategy", "--benchmark", "--log-level", "Warn"]);
        Assert.Equal(99, opts.Seed);
        Assert.Equal(GameMode.CityStrategy, opts.Mode);
        Assert.True(opts.Benchmark);
        Assert.Equal(LogLevel.Warn, opts.LogLevel);
    }

    [Fact]
    public void CityModule_UnlocksVillageOnlyWithPowerAndWater()
    {
        var city = new CityModule();
        Assert.False(city.IsVillageUnlocked);

        city.UnlockPower();
        Assert.False(city.IsVillageUnlocked);

        city.UnlockWater();
        Assert.True(city.IsVillageUnlocked);
    }

    [Fact]
    public void SimAssembly_HasNoForbiddenGodotOrCityDependencies()
    {
        var referenced = typeof(GameState).Assembly.GetReferencedAssemblies()
            .Select(a => a.Name ?? string.Empty)
            .ToArray();

        Assert.DoesNotContain(referenced, name => name.StartsWith("Godot", StringComparison.OrdinalIgnoreCase));
        Assert.DoesNotContain(referenced, name => name.Equals("ThimbleAcres.City", StringComparison.OrdinalIgnoreCase));
    }
}
