using ThimbleAcres.Sim;
using Xunit;

namespace ThimbleAcres.Tests;

public sealed class FarmMapTests
{
    [Fact]
    public void SameSeedProducesIdenticalMap()
    {
        var a = new FarmMap(12345, TajTipus.Domb);
        var b = new FarmMap(12345, TajTipus.Domb);

        Assert.Equal(a.MederIndex, b.MederIndex);
        Assert.Equal(a.To, b.To);
        Assert.Equal(a.Hid, b.Hid);
        Assert.Equal(a.AlapRacs(), b.AlapRacs());
        Assert.Equal(a.Magassag(2.5, -3.5), b.Magassag(2.5, -3.5), 10);
    }

    [Theory]
    [InlineData(TajTipus.Patak)]
    [InlineData(TajTipus.Homok)]
    [InlineData(TajTipus.Domb)]
    [InlineData(TajTipus.Arter)]
    [InlineData(TajTipus.Erdo)]
    public void AllFiveLandscapesGenerateValidGridAndBridge(TajTipus taj)
    {
        var map = new FarmMap(42, taj);
        CsempeTipus[] racs = map.AlapRacs();

        Assert.Equal(FarmMap.Meret * FarmMap.Meret, racs.Length);
        Assert.True(racs.Count(c => c == CsempeTipus.Szabad) > 430);
        Assert.Contains(CsempeTipus.Viz, racs);
        Assert.Contains(CsempeTipus.Ut, racs);
        Assert.NotNull(map.HidMagassag(map.Hid.X, map.Hid.Z));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(int.MinValue)]
    [InlineData(int.MaxValue)]
    public void ExtremeSeedsDoNotCrash(int seed)
    {
        var map = new FarmMap(seed);
        Assert.Equal(FarmMap.Meret * FarmMap.Meret, map.AlapRacs().Length);
        Assert.True(map.Patak.Count > 10);
    }

    [Fact]
    public void CoordinateConversionsRoundTrip()
    {
        var csempe = new CsempePoz(14, 15);
        Assert.True(csempe.BelulVan);
        VilagPoz vilag = csempe.VilagKozepe;
        Assert.Equal(csempe, vilag.Csempere);
    }
}
