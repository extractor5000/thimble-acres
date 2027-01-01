using ThimbleAcres.Sim;
using Xunit;

namespace ThimbleAcres.Tests;

public sealed class EventsSimTests
{
    [Fact]
    public void FoxAttackTriggersAndClearsSlowdownSignal()
    {
        var ev = new EventsSim();
        var jelzesek = new List<bool>();
        ev.OnIdoLassitasValtozott += jelzesek.Add;

        ev.RokaInditas();
        Assert.True(ev.RokaAktiv);
        Assert.True(ev.IdoLassitasKert);

        ev.RokaEluzes();
        Assert.False(ev.RokaAktiv);
        Assert.False(ev.IdoLassitasKert);
        Assert.Equal([true, false], jelzesek);
    }

    [Fact]
    public void FairOpensInAutumnAndAwardsPrizes()
    {
        var ev = new EventsSim();
        ev.FrissitVasar(Evszak.Tavasz, 6);
        Assert.False(ev.VasarAktiv);

        ev.FrissitVasar(Evszak.Osz, 6);
        Assert.True(ev.VasarAktiv);

        VasarEredmeny elso = EventsSim.VasarNevezes([AruTipus.Bor, AruTipus.Sajt, AruTipus.Kenyer]);
        Assert.Equal(1, elso.Helyezes);
        Assert.Equal(GameData.Vasar.Dijak[0], elso.PenzDij);
    }

    [Fact]
    public void StormDamageReducedBy75PercentWhenInsured()
    {
        double alap = EventsSim.ViharKarArany(IdojarasTipus.Jeg, biztositott: false);
        double vedett = EventsSim.ViharKarArany(IdojarasTipus.Jeg, biztositott: true);

        Assert.Equal(0.32, alap, 5);
        Assert.Equal(0.08, vedett, 5);
        Assert.Equal(0.0, EventsSim.ViharKarArany(IdojarasTipus.Napos, biztositott: false));
    }

    [Fact]
    public void CompletingAllChapter1GoalsAdvancesToChapter2AndUnlocksFolk()
    {
        var ev = new EventsSim();
        Assert.Equal(1, ev.AktualisFejezet);
        Assert.Null(ev.Szomszedok[SzomszedTipus.Juli].KovetkezoKeres(ev.AktualisFejezet));

        Money jutalom = Money.Nulla;
        foreach (string id in new[] { "vetes", "aratas", "eladas", "ujtabla" })
        {
            jutalom += ev.CelTeljesit(id);
        }

        Assert.Equal(new Money(29000), jutalom);
        Assert.Equal(2, ev.AktualisFejezet);
        Assert.NotNull(ev.Szomszedok[SzomszedTipus.Juli].KovetkezoKeres(ev.AktualisFejezet));
        Assert.True(ev.SzomszedSegites(SzomszedTipus.Juli));
        Assert.Equal(1, ev.Szomszedok[SzomszedTipus.Juli].Szivek);
    }
}
