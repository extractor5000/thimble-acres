using ThimbleAcres.Sim;
using Xunit;

namespace ThimbleAcres.Tests;

public sealed class MapEdgeCasesTests
{
    [Fact]
    public void ThousandRandomSeedsGenerateValidMapsWithoutCrash()
    {
        var map = new FarmMap(0);
        for (int seed = 1; seed <= 1000; seed++)
        {
            map.General(seed);
            Assert.True(map.Patak.Count > 10);
            Assert.NotNull(map.HidMagassag(map.Hid.X, map.Hid.Z));
            Assert.False(double.IsNaN(map.Magassag(0, 0)));
            Assert.False(double.IsNaN(map.Magassag(map.Hid.X, map.Hid.Z)));
        }
    }
}
