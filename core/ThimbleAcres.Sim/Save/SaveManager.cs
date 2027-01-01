namespace ThimbleAcres.Sim.Save;

/// <summary>
/// Atomi fájlírás (.tmp → átnevezés) és automatikus .bak biztonsági mentés / helyreállítás (PLAN 4.2, 4.5.5, 4.6).
/// </summary>
public sealed class SaveManager
{
    private readonly string _mentesMappa;

    /// <summary>Létrehozza a mentéskezelőt a megadott könyvtárra.</summary>
    public SaveManager(string mentesMappa)
    {
        if (string.IsNullOrWhiteSpace(mentesMappa))
        {
            throw new ArgumentException("A mentési mappa nem lehet üres.", nameof(mentesMappa));
        }

        _mentesMappa = mentesMappa;
    }

    /// <summary>Atomi módon menti a megadott slotot, a korábbi érvényes mentést .bak fájlba mentve.</summary>
    public void Ment(string slotNev, MentesAdat adat)
    {
        Directory.CreateDirectory(_mentesMappa);
        string cel = Path.Combine(_mentesMappa, $"{slotNev}.json");
        string tmp = cel + ".tmp";
        string bak = cel + ".bak";

        string json = SaveCodec.Szerializal(adat);
        File.WriteAllText(tmp, json);

        if (File.Exists(cel))
        {
            File.Copy(cel, bak, overwrite: true);
            File.Delete(cel);
        }

        File.Move(tmp, cel);
    }

    /// <summary>
    /// Betölti a megadott slotot. Ha a fő fájl sérült, automatikusan megpróbálja a .bak biztonsági mentést (4.5.5).
    /// </summary>
    public MentesAdat? Betolt(string slotNev)
    {
        string cel = Path.Combine(_mentesMappa, $"{slotNev}.json");
        string bak = cel + ".bak";

        if (File.Exists(cel))
        {
            try
            {
                return SaveCodec.Deszerializal(File.ReadAllText(cel));
            }
            catch (Exception ex) when (ex is InvalidDataException or System.Text.Json.JsonException)
            {
                // Sérült fő mentés -> fallback .bak-ra
            }
        }

        if (File.Exists(bak))
        {
            try
            {
                return SaveCodec.Deszerializal(File.ReadAllText(bak));
            }
            catch (Exception ex) when (ex is InvalidDataException or System.Text.Json.JsonException)
            {
                return null;
            }
        }

        return null;
    }
}
