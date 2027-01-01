using ThimbleAcres.Sim;
using Xunit;

namespace ThimbleAcres.Tests;

public sealed class ModLoaderTests
{
    [Fact]
    public void ModLoaderLoadsValidModsAndIsolatesBrokenOnes()
    {
        string tempDir = Path.Combine(Path.GetTempPath(), $"thimble_mods_{Guid.NewGuid():N}");
        try
        {
            string joDir = Path.Combine(tempDir, "01_jo_mod");
            string rosszDir = Path.Combine(tempDir, "02_rossz_mod");
            Directory.CreateDirectory(joDir);
            Directory.CreateDirectory(rosszDir);

            File.WriteAllText(Path.Combine(joDir, "mod.json"), """{"nev":"Extra Paprika","verzio":"1.0.0","szerzo":"Teszt"}""");
            File.WriteAllText(Path.Combine(rosszDir, "mod.json"), "{ hibas json");

            var loader = new ModLoader();
            loader.BetoltMappabol(tempDir);

            Assert.Single(loader.BetoltottModok);
            Assert.Equal("Extra Paprika", loader.BetoltottModok[0].Nev);
            Assert.Single(loader.Hibak);
        }
        finally
        {
            if (Directory.Exists(tempDir))
            {
                Directory.Delete(tempDir, recursive: true);
            }
        }
    }
}
