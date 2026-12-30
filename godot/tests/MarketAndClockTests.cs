using ThimbleAcres.Sim;
using Xunit;

namespace ThimbleAcres.Tests;

public sealed class MarketAndClockTests
{
    [Fact]
    public void SimClockUses60HzFixedTimestepAndClampsSpiralOfDeath()
    {
        var clock = new SimClock();
        clock.BeallitSebesseg(2);

        // 0.05s * 2x = 0.10s -> 6 db 1/60s lépés
        int lepesek = clock.Frissit(0.05);
        Assert.Equal(6, lepesek);

        // Róka-lassítás 1x-re korlátozza
        clock.EsemenyLassitas = true;
        Assert.Equal(1, clock.EffektivSebesseg);

        // Spiral-of-death védelem (10s -> max 0.25s = 15 lépés)
        clock.Reset();
        Assert.Equal(15, clock.Frissit(10.0));
    }

    [Fact]
    public void MarketSaturationHalvesPriceAtDepthAndRecoversDaily()
    {
        var piac = new MarketSim(arSzorzo: 1.0, raktarKapacitas: 1000);
        Money alap = piac.AktualisAr(AruTipus.Buza);
        Assert.Equal(new Money(420), alap);

        // 480 egység (= depth) eladása után az ár feleződik
        Assert.Equal(480.0, piac.Betarol(AruTipus.Buza, 480.0));
        Money bevetel = piac.Elad(AruTipus.Buza, 480.0);
        Assert.Equal(new Money(420 * 480), bevetel);

        Money telitettAr = piac.AktualisAr(AruTipus.Buza);
        Assert.Equal(new Money(210), telitettAr);

        // Napi zárás után regenerálódik
        piac.NapiZaras();
        Assert.True(piac.AktualisAr(AruTipus.Buza) > telitettAr);
    }

    [Fact]
    public void MarketLoanAndLedgerTrackDailyCashflow()
    {
        var piac = new MarketSim();
        var konyv = new FarmLedger();

        Money felvett = piac.HitelFelvetel();
        Assert.Equal(GameData.Hitel.Lepes, felvett);

        Money kamat = piac.NapiZaras();
        Assert.Equal(new Money(125), kamat); // 50000 * 0.0025

        konyv.Bevetel(PenzugyiKategoria.Eladas, 1000);
        konyv.Kiadas(PenzugyiKategoria.Kamat, kamat);
        NapiKonyveles nap = konyv.NapZaras(1);
        Assert.Equal(new Money(875), nap.Netto);
    }
}
