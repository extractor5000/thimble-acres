using ThimbleAcres.Sim;
using Xunit;

namespace ThimbleAcres.Tests;

public sealed class FleetTests
{
    [Fact]
    public void PathfinderFindsWeightedEightWayRouteAndCaches()
    {
        var map = new FarmMap(0, TajTipus.Patak);
        var racs = new SpatialGrid(map);
        var pf = new Pathfinder(racs);

        var start = new CsempePoz(16, 14);
        var cel = new CsempePoz(10, 18);

        CsempePoz[] ut = pf.KeresUt(start, cel);
        Assert.NotEmpty(ut);
        Assert.Equal(start, ut[0]);
        Assert.Equal(cel, ut[^1]);

        // Gyorsítótárból azonos referencia
        Assert.Same(ut, pf.KeresUt(start, cel));
    }

    [Fact]
    public void FleetAssignsJobsStepsUpgradesAndRepairs()
    {
        var map = new FarmMap(0, TajTipus.Patak);
        var racs = new SpatialGrid(map);
        var pf = new Pathfinder(racs);
        var fleet = new Fleet(pf);

        Gep? traktor = fleet.GepVasarlas(GepTipus.Traktor, new CsempePoz(16, 14));
        Assert.NotNull(traktor);

        double alapSeb = traktor.EffektiveSebesseg;
        Assert.True(Fleet.Fejlesztes(traktor));
        Assert.True(traktor.EffektiveSebesseg > alapSeb);

        var feladat = new MunkaFeladat(FeladatTipus.Vetes, new TablaId(1), new CsempePoz(14, 18));
        Assert.True(fleet.FeladatKiosztas([feladat]));
        Assert.Equal(GepAllapot.Uton, traktor.Allapot);

        while (traktor.Allapot == GepAllapot.Uton)
        {
            Fleet.Lepes(traktor, racs[traktor.Poz].Alap == CsempeTipus.Ut);
        }

        Assert.Equal(GepAllapot.Dolgozik, traktor.Allapot);
        Assert.Equal(feladat.Cel, traktor.Poz);
        Assert.True(traktor.Uzemanyag < 100.0);
    }
}
