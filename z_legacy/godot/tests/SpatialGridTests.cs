using ThimbleAcres.Sim;
using Xunit;

namespace ThimbleAcres.Tests;

public sealed class SpatialGridTests
{
    [Fact]
    public void DirtyFlagsTrackAndFlushUniqueModifiedTiles()
    {
        var map = new FarmMap(0, TajTipus.Patak);
        var grid = new SpatialGrid(map);

        Assert.Equal(0, grid.DirtySzam);

        grid.BeallitTabla(new CsempePoz(7, 18), 2, 2, new TablaId(1));
        Assert.Equal(4, grid.DirtySzam);
        Assert.Equal(new TablaId(1), grid[new CsempePoz(7, 18)].Tabla);
        Assert.False(grid[new CsempePoz(7, 18)].SzabadE);

        CsempePoz[] flushed = grid.FlushDirty();
        Assert.Equal(4, flushed.Length);
        Assert.Equal(0, grid.DirtySzam);
    }

    [Fact]
    public void EightWayNeighborsAndDiagonalConnectivityWork()
    {
        var map = new FarmMap(0, TajTipus.Patak);
        var grid = new SpatialGrid(map);

        Span<CsempePoz> buf = stackalloc CsempePoz[8];
        Assert.Equal(8, SpatialGrid.Szomszedok8(new CsempePoz(10, 10), buf));
        Assert.Equal(3, SpatialGrid.Szomszedok8(new CsempePoz(0, 0), buf));

        // Átlós út-kapcsolat (8-irányú szomszédsággal összefüggő)
        var a = new CsempePoz(5, 20);
        var b = new CsempePoz(6, 21);
        grid.BeallitAlap(a, CsempeTipus.Ut);
        grid.BeallitAlap(b, CsempeTipus.Ut);

        Assert.True(grid.OsszefuggoE(a, b, c => c.Alap == CsempeTipus.Ut));
    }

    [Fact]
    public void RadiusQueryReturnsExpectedCount()
    {
        Span<CsempePoz> buf = stackalloc CsempePoz[32];
        int db = SpatialGrid.Sugarban(new CsempePoz(14, 14), 2, buf);
        Assert.Equal(13, db); // r^2 <= 4: 13 rácspont
    }
}
