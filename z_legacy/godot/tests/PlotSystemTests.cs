using ThimbleAcres.Sim;
using Xunit;

namespace ThimbleAcres.Tests;

public sealed class PlotSystemTests
{
    [Fact]
    public void TablaNyitasEnforcesSizeLimitsAndCollision()
    {
        var map = new FarmMap(0, TajTipus.Patak);
        var plots = new PlotSystem(map);

        // Túl kicsi (1x1) vagy túl nagy (10x2) elutasítva
        Assert.Null(plots.TablaNyitas(new CsempePoz(7, 18), 1, 1));
        Assert.Null(plots.TablaNyitas(new CsempePoz(7, 18), 10, 2));

        // Érvényes tábla sikeres
        Szantofold? tabla = plots.TablaNyitas(new CsempePoz(7, 18), 4, 4);
        Assert.NotNull(tabla);
        Assert.Equal(16, tabla.Terulet);

        // Átfedő tábla elutasítva
        Assert.Null(plots.TablaNyitas(new CsempePoz(8, 19), 3, 3));
    }

    [Fact]
    public void VetesGrowsAndHarvestsWithCropRotation()
    {
        var map = new FarmMap(0, TajTipus.Patak);
        var plots = new PlotSystem(map);
        Szantofold tabla = plots.TablaNyitas(new CsempePoz(7, 18), 3, 3)!;

        // Télen nem vethető búza
        Assert.False(PlotSystem.Vetes(tabla, AruTipus.Buza, Evszak.Tel));
        Assert.True(PlotSystem.Vetes(tabla, AruTipus.Buza, Evszak.Tavasz));

        for (int nap = 0; nap < 20; nap++)
        {
            plots.NapiFrissites(Evszak.Tavasz, IdojarasTipus.Eso, vanSzelkut: true);
        }

        Assert.True(tabla.Erett);
        int hozam = PlotSystem.Aratas(tabla);
        Assert.True(hozam > 0);
        Assert.Null(tabla.Noveny);
        Assert.Equal("gabona", tabla.ElozoCsalad);
    }

    [Fact]
    public void NonHardyCropFreezesInWinter()
    {
        var map = new FarmMap(0, TajTipus.Patak);
        var plots = new PlotSystem(map);
        Szantofold tabla = plots.TablaNyitas(new CsempePoz(7, 18), 3, 3)!;

        Assert.True(PlotSystem.Vetes(tabla, AruTipus.Paprika, Evszak.Tavasz));
        plots.NapiFrissites(Evszak.Tel, IdojarasTipus.Ho, vanSzelkut: false);

        Assert.Null(tabla.Noveny);
        Assert.Equal(0.0, tabla.Novekedes);
    }

    [Fact]
    public void PerennialCropRegrowsAfterFirstCut()
    {
        var map = new FarmMap(0, TajTipus.Patak);
        var plots = new PlotSystem(map);
        Szantofold tabla = plots.TablaNyitas(new CsempePoz(7, 18), 2, 2)!;
        tabla.Ontozott = true;

        Assert.True(PlotSystem.Vetes(tabla, AruTipus.Lucerna, Evszak.Tavasz));
        for (int nap = 0; nap < 15; nap++)
        {
            plots.NapiFrissites(Evszak.Tavasz, IdojarasTipus.Napos, vanSzelkut: true);
        }

        Assert.True(tabla.Erett);
        Assert.True(PlotSystem.Aratas(tabla) > 0);
        Assert.Equal(AruTipus.Lucerna, tabla.Noveny);
        Assert.True(tabla.Novekedes > 0.0);
    }
}
