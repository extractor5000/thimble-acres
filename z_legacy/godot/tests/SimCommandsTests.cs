using ThimbleAcres.Sim;
using ThimbleAcres.Sim.Diagnostics;
using Xunit;

namespace ThimbleAcres.Tests;

public sealed class SimCommandsTests
{
    [Fact]
    public void RoadCommandValidatesExecutesLogsAndUndoes()
    {
        var map = new FarmMap(0, TajTipus.Patak);
        var racs = new SpatialGrid(map);
        var parcellak = new PlotSystem(map);
        var ctx = new ParancsKontextus(map, racs, parcellak, new Money(1000));
        var replay = new ReplayLog(0);
        var futtato = new ParancsVegrehajto(replay);

        var poz = new CsempePoz(7, 18);
        var cmd = new UtEpitesParancs(poz);

        Assert.Equal(GameData.Koltsegek.UtCsempe, cmd.KoltsegElonezet(ctx));
        Assert.Equal(ErvenyesitesEredmeny.Ok, futtato.Futtat(cmd, ctx, tick: 5));
        Assert.Equal(new Money(400), ctx.Penz);
        Assert.Equal(CsempeTipus.Ut, racs[poz].Alap);
        Assert.Single(replay.Entries);
        Assert.Equal(1, futtato.UndoSzam);

        // Második útépítésre már nincs elég pénz (400 < 600)
        ErvenyesitesEredmeny hiba = futtato.Futtat(new UtEpitesParancs(new CsempePoz(8, 18)), ctx);
        Assert.False(hiba.Ervenyes);
        Assert.Equal(ParancsHiba.NincsElegPenz, hiba.Hiba);

        // Undo visszaállítja a csempét és a pénzt
        Assert.True(futtato.VisszavonUtolso(ctx));
        Assert.Equal(new Money(1000), ctx.Penz);
        Assert.Equal(CsempeTipus.Szabad, racs[poz].Alap);
    }
}
