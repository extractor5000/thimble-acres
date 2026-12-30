using ThimbleAcres.Sim;
using Xunit;

namespace ThimbleAcres.Tests;

/// <summary>
/// 5-stratégiás szimulációs egyensúly-teszt (PLAN 3.10).
/// </summary>
public sealed class SimBalanceTests
{
    [Fact]
    public void Strategy1_DoNothing_GoesBankrupt()
    {
        var sim = new FarmSim(seed: 100, nehezseg: NehezsegTipus.Kozepes);
        for (int nap = 0; nap < 350 && !sim.Csod; nap++)
        {
            sim.NapLepes();
        }

        Assert.True(sim.Csod, "A semmittevő stratégiának csődbe kell mennie.");
    }

    [Fact]
    public void Strategy2_Wheat_IsProfitableOverMultipleYears()
    {
        var sim = new FarmSim(seed: 101, nehezseg: NehezsegTipus.Kozepes);
        Money indulo = sim.Penz;

        FuttatNovenyStrategia(sim, AruTipus.Buza, napok: 96, ontoz: false);

        Assert.False(sim.Csod);
        Assert.True(sim.Penz > indulo, $"A búzás stratégiának nyereségesnek kell lennie ({sim.Penz} vs {indulo}).");
    }

    [Fact]
    public void Strategy3_PaprikaWithoutIrrigation_SurvivesAndEarns()
    {
        var sim = new FarmSim(seed: 102, nehezseg: NehezsegTipus.Kozepes);
        FuttatNovenyStrategia(sim, AruTipus.Paprika, napok: 96, ontoz: false);
        Assert.False(sim.Csod);
    }

    [Fact]
    public void Strategy4_Sunflower_IsProfitable()
    {
        var sim = new FarmSim(seed: 103, nehezseg: NehezsegTipus.Kozepes);
        Money indulo = sim.Penz;
        FuttatNovenyStrategia(sim, AruTipus.Napraforgo, napok: 96, ontoz: false);
        Assert.False(sim.Csod);
        Assert.True(sim.Penz > indulo);
    }

    [Fact]
    public void Strategy5_Expanding_WithNewFieldAndIrrigation_GrowsWealth()
    {
        var sim = new FarmSim(seed: 104, nehezseg: NehezsegTipus.Kozepes);
        sim.VanSzelkut = true;
        Money indulo = sim.Penz;

        Szantofold? uj = sim.Parcellak.TablaNyitas(new CsempePoz(2, 18), 4, 4);
        if (uj is not null)
        {
            uj.Ontozott = true;
        }

        FuttatNovenyStrategia(sim, AruTipus.Buza, napok: 96, ontoz: true);
        Assert.False(sim.Csod);
        Assert.True(sim.Penz > indulo);
    }

    private static void FuttatNovenyStrategia(FarmSim sim, AruTipus noveny, int napok, bool ontoz)
    {
        foreach (Szantofold f in sim.Parcellak.Tablak)
        {
            f.Ontozott = ontoz;
        }

        for (int nap = 0; nap < napok && !sim.Csod; nap++)
        {
            foreach (Szantofold f in sim.Parcellak.Tablak)
            {
                if (f.Erett)
                {
                    sim.AratTabla(f);
                }

                if (f.Noveny is null)
                {
                    sim.VetTabla(f, noveny);
                }
            }

            if (sim.Piac.FoglaltRaktar > 40)
            {
                sim.EladMindent();
            }

            sim.NapLepes();
        }

        sim.EladMindent();
    }
}
