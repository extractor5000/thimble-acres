using System.IO.Compression;
using System.Text;

namespace ThimbleAcres.Sim.Save;

/// <summary>
/// GZip + URL-biztos Base64 megosztási kód kezelő zip-bomb (1 MB) védelemmel (PLAN 4.8).
/// </summary>
public static class ShareCodeService
{
    /// <summary>Maximális kicsomagolt méret bájtban (1 MB — zip-bomb védelem, 4.8.3).</summary>
    public const int MaxKicsomagoltMeret = 1024 * 1024;

    /// <summary>Tömöríti és URL-biztos Base64 kóddá alakítja a mentési adatot.</summary>
    public static string Kodol(MentesAdat adat)
    {
        string json = SaveCodec.Szerializal(adat);
        byte[] nyers = Encoding.UTF8.GetBytes(json);

        using var ms = new MemoryStream();
        using (var gz = new GZipStream(ms, CompressionLevel.Optimal, leaveOpen: true))
        {
            gz.Write(nyers, 0, nyers.Length);
        }

        return Convert.ToBase64String(ms.ToArray())
            .Replace('+', '-')
            .Replace('/', '_')
            .TrimEnd('=');
    }

    /// <summary>
    /// Dekódolja és ellenőrzi a megosztási kódot (whitespace-toleráns, zip-bomb védett).
    /// </summary>
    public static MentesAdat Dekodol(string kod)
    {
        if (string.IsNullOrWhiteSpace(kod))
        {
            throw new InvalidDataException("Üres megosztási kód.");
        }

        string tiszta = new string(kod.Where(c => !char.IsWhiteSpace(c)).ToArray())
            .Replace('-', '+')
            .Replace('_', '/');

        int pad = (4 - tiszta.Length % 4) % 4;
        if (pad > 0)
        {
            tiszta += new string('=', pad);
        }

        byte[] tomoritett;
        try
        {
            tomoritett = Convert.FromBase64String(tiszta);
        }
        catch (FormatException ex)
        {
            throw new InvalidDataException("Hibás Base64 megosztási kód.", ex);
        }

        using var input = new MemoryStream(tomoritett);
        using var gz = new GZipStream(input, CompressionMode.Decompress);
        using var output = new MemoryStream();

        byte[] buffer = new byte[8192];
        int osszes = 0;
        int olvasott;
        while ((olvasott = gz.Read(buffer, 0, buffer.Length)) > 0)
        {
            osszes += olvasott;
            if (osszes > MaxKicsomagoltMeret)
            {
                throw new InvalidDataException("A megosztási kód túllépi az 1 MB méretkorlátot.");
            }

            output.Write(buffer, 0, olvasott);
        }

        string json = Encoding.UTF8.GetString(output.ToArray());
        return SaveCodec.Deszerializal(json);
    }
}
