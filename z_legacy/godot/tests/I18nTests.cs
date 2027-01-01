using System.Text.RegularExpressions;
using ThimbleAcres.Sim;
using ThimbleAcres.Sim.I18n;
using Xunit;

namespace ThimbleAcres.Tests;

public sealed partial class I18nTests
{
    [GeneratedRegex(@"\{\d+\}")]
    private static partial Regex PlaceholderRegex();

    [Fact]
    public void HuAndEnDictionariesHaveExactKeyAndPlaceholderParity()
    {
        Assert.Equal(LocaleEngine.Hu.Keys.OrderBy(k => k), LocaleEngine.En.Keys.OrderBy(k => k));

        foreach (string kulcs in LocaleEngine.Hu.Keys)
        {
            string hu = LocaleEngine.Hu[kulcs];
            string en = LocaleEngine.En[kulcs];
            Assert.False(string.IsNullOrWhiteSpace(hu));
            Assert.False(string.IsNullOrWhiteSpace(en));

            string[] huPh = PlaceholderRegex().Matches(hu).Select(m => m.Value).OrderBy(x => x).ToArray();
            string[] enPh = PlaceholderRegex().Matches(en).Select(m => m.Value).OrderBy(x => x).ToArray();
            Assert.Equal(huPh, enPh);
        }
    }

    [Fact]
    public void MissingKeyReturnsDevMarkerAndFormatterWorks()
    {
        Assert.Equal("[MISSING:nem.letezo]", LocaleEngine.Szoveg("nem.letezo", NyelvKod.Hu));
        Assert.Equal("125 000 Ft", TextFormatter.Penz(125000, PenznemTipus.Huf));
        Assert.Equal("$1,250.50", TextFormatter.Penz(1250.50m, PenznemTipus.Usd));
        Assert.Equal("1 day", TextFormatter.Napok(1, NyelvKod.En));
        Assert.Equal("3 days", TextFormatter.Napok(3, NyelvKod.En));
        Assert.Equal("1. év · Tavasz · 1. nap", TextFormatter.Datum(1, Evszak.Tavasz, 0, NyelvKod.Hu));
    }
}
