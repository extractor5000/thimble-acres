using ThimbleAcres.Sim;
using ThimbleAcres.Sim.Save;
using Xunit;

namespace ThimbleAcres.Tests;

/// <summary>
/// 10 játékéves headless stabilitási teszt a ClassicFarm v1.0 lezárásához (PLAN 11.9.1, 11.10.3).
/// </summary>
public sealed class ClassicStabilityTests
{
    [Fact]
    public void TenYearHeadlessClassicFarmSimulationIsStable()
    {
        var sim = new FarmSim(seed: 2026, taj: TajTipus.Patak, nehezseg: NehezsegTipus.Kozepes);
        sim.VanSzelkut = true;
        foreach (Szantofold f in sim.Parcellak.Tablak)
        {
            f.Ontozott = true;
        }

        // 10 év = 10 * 4 évszak * 12 nap = 480 nap
        for (int nap = 0; nap < 480; nap++)
        {
            foreach (Szantofold f in sim.Parcellak.Tablak)
            {
                if (f.Erett) sim.AratTabla(f);
                if (f.Noveny is null)
                {
                    if (!sim.VetTabla(f, AruTipus.Buza))
                    {
                        sim.VetTabla(f, AruTipus.Napraforgo);
                    }
                }
            }

            if (sim.Piac.FoglaltRaktar > 50)
            {
                sim.EladMindent();
            }

            sim.NapLepes();
            Assert.False(sim.Csod, $"A 10 éves teszt csődbe ment a(z) {nap}. napon.");
        }

        Assert.True(sim.Ev >= 10);
        Assert.True(sim.Penz > Money.Nulla);

        // Mentés + visszatöltés ellenőrzése 10 év után
        string json = SaveCodec.Szerializal(SaveCodec.Pillanatkep(sim, GameMode.ClassicFarm));
        MentesAdat betoltott = SaveCodec.Deszerializal(json);
        Assert.Equal(sim.Ev, betoltott.Ev);
        Assert.Equal(sim.Penz.Ertek, betoltott.Penz);
    }
}
