using ThimbleAcres.Sim;
using Xunit;

namespace ThimbleAcres.Tests;

public sealed class DataValidatorTests
{
    [Fact]
    public void GameDataPassesAllIntegrityChecks()
    {
        AdatValidacioJelentes jelentes = DataValidator.EllenorizMindent();
        Assert.True(jelentes.Ervenyes, string.Join(Environment.NewLine, jelentes.Hibak));
        Assert.Empty(jelentes.Hibak);
    }
}
