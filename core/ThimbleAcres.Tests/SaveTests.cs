using ThimbleAcres.Sim;
using ThimbleAcres.Sim.Save;
using Xunit;

namespace ThimbleAcres.Tests;

public sealed class SaveTests
{
    [Fact]
    public void SaveCodecRoundTripAndChecksumTamperDetection()
    {
        var sim = new FarmSim(seed: 77, taj: TajTipus.Domb, nehezseg: NehezsegTipus.Kozepes);
        MentesAdat adat = SaveCodec.Pillanatkep(sim, GameMode.CityStrategy);

        string json = SaveCodec.Szerializal(adat);
        MentesAdat betoltott = SaveCodec.Deszerializal(json);

        Assert.Equal(adat.Seed, betoltott.Seed);
        Assert.Equal(adat.Taj, betoltott.Taj);
        Assert.Equal(adat.Penz, betoltott.Penz);
        Assert.Equal(GameMode.CityStrategy, betoltott.Mod);

        // Manipulált pénz -> SHA-256 hiba
        string manipulalt = json.Replace("120000", "999999", StringComparison.Ordinal);
        Assert.Throws<InvalidDataException>(() => SaveCodec.Deszerializal(manipulalt));
    }

    [Fact]
    public void SaveManagerFallsBackToBackupWhenPrimaryCorrupted()
    {
        string tempDir = Path.Combine(Path.GetTempPath(), $"thimble_test_{Guid.NewGuid():N}");
        try
        {
            var mgr = new SaveManager(tempDir);
            var sim = new FarmSim(seed: 12);
            MentesAdat elso = SaveCodec.Pillanatkep(sim);

            mgr.Ment("slot_1", elso);
            mgr.Ment("slot_1", elso with { Penz = 250000m });

            // Fő mentés megrongálása
            File.WriteAllText(Path.Combine(tempDir, "slot_1.json"), "{ serult json");

            MentesAdat? helyreallitott = mgr.Betolt("slot_1");
            Assert.NotNull(helyreallitott);
            Assert.Equal(elso.Penz, helyreallitott.Penz);
        }
        finally
        {
            if (Directory.Exists(tempDir))
            {
                Directory.Delete(tempDir, recursive: true);
            }
        }
    }

    [Fact]
    public void ShareCodeRoundTripAndWhitespaceTolerance()
    {
        var sim = new FarmSim(seed: 55);
        MentesAdat adat = SaveCodec.Pillanatkep(sim);

        string kod = ShareCodeService.Kodol(adat);
        string tordelt = $"  {kod[..10]}\n{kod[10..]}  ";

        MentesAdat dekodolt = ShareCodeService.Dekodol(tordelt);
        Assert.Equal(adat.Seed, dekodolt.Seed);
        Assert.Equal(adat.Penz, dekodolt.Penz);

        Assert.Throws<InvalidDataException>(() => ShareCodeService.Dekodol("nem-ervenyes-kod!!!"));
    }
}
