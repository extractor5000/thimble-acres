using ThimbleAcres.Sim;
using Xunit;

namespace ThimbleAcres.Tests;

public sealed class GameDataTests
{
    [Fact]
    public void AllGoodsHaveValidBasePriceAndDepth()
    {
        foreach (AruTipus aru in Enum.GetValues<AruTipus>())
        {
            Money ar = GameData.AlapAr(aru);
            Assert.True(ar > Money.Nulla, $"{aru} alapára pozitív kell legyen.");
            Assert.True(GameData.AruTerfogat(aru) > 0.0, $"{aru} térfogata pozitív kell legyen.");
        }
    }

    [Fact]
    public void CropsMatchReferenceDataParity()
    {
        Assert.Equal(9, GameData.Novenyek.Count);

        NovenyAdat buza = GameData.Novenyek[AruTipus.Buza];
        Assert.Equal(new Money(350), buza.VetomagAr);
        Assert.Equal(12, buza.Napok);
        Assert.Equal(4, buza.Hozam);
        Assert.Equal(new Money(420), buza.AlapAr);
        Assert.True(buza.Fagyturo);

        NovenyAdat lucerna = GameData.Novenyek[AruTipus.Lucerna];
        Assert.Equal(-16, lucerna.TalajKimerites);
        Assert.Equal(4, lucerna.VagasokSzama);
    }

    [Fact]
    public void BuildingsRecipesReferenceValidGoods()
    {
        foreach (EpuletAdat ep in GameData.Epuletek.Values)
        {
            Assert.True(ep.Szelesseg > 0 && ep.Melyseg > 0);
            if (ep.Receptek is null)
            {
                continue;
            }

            foreach (ReceptAdat r in ep.Receptek)
            {
                Assert.True(GameData.AlapAr(r.Kimenet) > Money.Nulla);
                Assert.True(r.KimenetMennyiseg > 0);
                foreach (var (bemenet, menny) in r.Bemenet)
                {
                    Assert.True(GameData.AlapAr(bemenet) > Money.Nulla);
                    Assert.True(menny > 0);
                }
            }
        }
    }

    [Fact]
    public void WeatherOddsSumTo100PerSeason()
    {
        Assert.Equal(4, GameData.IdojarasEsely.Count);
        foreach (var evszakEsely in GameData.IdojarasEsely)
        {
            Assert.Equal(100, evszakEsely.Values.Sum());
        }
    }

    [Fact]
    public void GoalsAndDifficultiesMatchReferenceCounts()
    {
        Assert.Equal(30, GameData.Celok.Count);
        Assert.Equal(3, GameData.Nehezsegek.Count);
        Assert.Equal(new Money(120000), GameData.Nehezsegek[NehezsegTipus.Kozepes].InduloPenz);
        Assert.Equal(4, GameData.Szomszedok.Count);
    }
}
