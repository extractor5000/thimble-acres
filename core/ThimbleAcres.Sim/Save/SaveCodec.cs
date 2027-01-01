using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace ThimbleAcres.Sim.Save;

/// <summary>Mentési fájl fejléc és metaadat (PLAN 4.1.2, 4.5.4).</summary>
public sealed record MentesBoritek(
    int SchemaVersion,
    string Sha256,
    MentesAdat Adat);

/// <summary>Szerializálható farmszimulációs pillanatkép (DTO — PLAN 4.1.1).</summary>
public sealed record MentesAdat(
    int Seed,
    TajTipus Taj,
    NehezsegTipus Nehezseg,
    GameMode Mod,
    int Ev,
    Evszak Evszak,
    int EvszakNap,
    decimal Penz,
    decimal Hitel,
    bool VanSzelkut,
    IReadOnlyDictionary<string, double> Keszlet);

/// <summary>
/// JSON mentés-szerializáció, séma-verziózás, SHA-256 integritás-ellenőrzés és adat-szanálás (PLAN 4.1, 4.5).
/// </summary>
public static class SaveCodec
{
    /// <summary>Aktuális mentési séma-verzió.</summary>
    public const int AktualisVerzio = 2;

    private static readonly JsonSerializerOptions JsonOpciok = new()
    {
        WriteIndented = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    /// <summary>Pillanatképet készít egy <see cref="FarmSim"/> állapotáról.</summary>
    public static MentesAdat Pillanatkep(FarmSim sim, GameMode mod = GameMode.ClassicFarm)
    {
        Guard.NotNull(sim);
        var keszlet = new Dictionary<string, double>(StringComparer.Ordinal);
        foreach (var (aru, menny) in sim.Piac.Keszlet)
        {
            keszlet[aru.ToString()] = menny;
        }

        return new MentesAdat(
            sim.Map.Seed,
            sim.Map.Taj,
            sim.Nehezseg,
            mod,
            sim.Ev,
            sim.Evszak,
            sim.EvszakNap,
            sim.Penz.Ertek,
            sim.Piac.Hitel.Ertek,
            sim.VanSzelkut,
            keszlet);
    }

    /// <summary>Szerializál egy mentési adatot SHA-256 borítékkal.</summary>
    public static string Szerializal(MentesAdat adat)
    {
        Guard.NotNull(adat);
        MentesAdat tiszta = Szanal(adat);
        string belso = JsonSerializer.Serialize(tiszta, JsonOpciok);
        string hash = SzamolSha256(belso);
        var boritek = new MentesBoritek(AktualisVerzio, hash, tiszta);
        return JsonSerializer.Serialize(boritek, JsonOpciok);
    }

    /// <summary>
    /// Deszerializálja és ellenőrzi a mentés JSON-t (verzió, SHA-256 checksum, adat-szanálás).
    /// Sérült vagy ismeretlen jövőbeli verzió esetén <see cref="InvalidDataException"/> kivételt dob.
    /// </summary>
    public static MentesAdat Deszerializal(string json)
    {
        if (string.IsNullOrWhiteSpace(json))
        {
            throw new InvalidDataException("Üres mentési adat.");
        }

        MentesBoritek? boritek = JsonSerializer.Deserialize<MentesBoritek>(json, JsonOpciok)
            ?? throw new InvalidDataException("Érvénytelen mentés-formátum.");

        if (boritek.SchemaVersion > AktualisVerzio)
        {
            throw new InvalidDataException($"Ismeretlen jövőbeli mentési verzió: v{boritek.SchemaVersion}.");
        }

        if (boritek.Adat is null)
        {
            throw new InvalidDataException("Hiányzó mentési adatok.");
        }

        string belso = JsonSerializer.Serialize(boritek.Adat, JsonOpciok);
        string vartHash = SzamolSha256(belso);
        if (!string.Equals(boritek.Sha256, vartHash, StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidDataException("Sérült mentés: SHA-256 ellenőrző összeg eltérés.");
        }

        return Szanal(boritek.Adat);
    }

    /// <summary>Szanálja a hiányos vagy tartományon kívüli mentésmezőket (4.1.3).</summary>
    public static MentesAdat Szanal(MentesAdat adat)
    {
        Guard.NotNull(adat);
        int ev = Math.Max(1, adat.Ev);
        int nap = Math.Clamp(adat.EvszakNap, 0, GameData.EvszakNapok - 1);
        decimal hitel = Math.Clamp(adat.Hitel, 0m, GameData.Hitel.Max.Ertek);
        IReadOnlyDictionary<string, double> keszlet = adat.Keszlet ?? new Dictionary<string, double>();
        return adat with { Ev = ev, EvszakNap = nap, Hitel = hitel, Keszlet = keszlet };
    }

    private static string SzamolSha256(string szoveg)
    {
#if NET8_0_OR_GREATER
        byte[] bytes = SHA256.HashData(Encoding.UTF8.GetBytes(szoveg));
        return Convert.ToHexString(bytes);
#else
        using SHA256 sha = SHA256.Create();
        byte[] bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(szoveg));
        return BitConverter.ToString(bytes).Replace("-", string.Empty, StringComparison.Ordinal);
#endif
    }
}
