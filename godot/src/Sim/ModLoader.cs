using System.Text.Json;

namespace ThimbleAcres.Sim;

/// <summary>Mod metaadat-leíró (mod.json — PLAN 11.6.1).</summary>
public sealed record ModLeiro(string Nev, string Verzio, string Szerzo, string? Leiras = null);

/// <summary>
/// Adatvezérelt, biztonságos JSON mod-betöltő (user://mods/ — PLAN 11.4, 11.6).
/// Kizárólag adat-JSON és fordítások betöltését engedi, tetszőleges kód-végrehajtás nélkül.
/// </summary>
public sealed class ModLoader
{
    private static readonly JsonSerializerOptions JsonOpciok = new() { PropertyNameCaseInsensitive = true };
    private readonly List<ModLeiro> _betoltott = [];
    private readonly List<string> _hibak = [];

    /// <summary>Sikeresen betöltött modok listája.</summary>
    public IReadOnlyList<ModLeiro> BetoltottModok => _betoltott;

    /// <summary>Hibás modok diagnosztikai naplója (11.6.5).</summary>
    public IReadOnlyList<string> Hibak => _hibak;

    /// <summary>Determinisztikus sorrendben beolvassa a mod.json fájlokat a megadott mappából.</summary>
    public void BetoltMappabol(string modsMappa)
    {
        _betoltott.Clear();
        _hibak.Clear();

        if (string.IsNullOrWhiteSpace(modsMappa) || !Directory.Exists(modsMappa))
        {
            return;
        }

        foreach (string dir in Directory.GetDirectories(modsMappa).OrderBy(d => d, StringComparer.Ordinal))
        {
            string metaFajl = Path.Combine(dir, "mod.json");
            if (!File.Exists(metaFajl))
            {
                continue;
            }

            try
            {
                string json = File.ReadAllText(metaFajl);
                ModLeiro? mod = JsonSerializer.Deserialize<ModLeiro>(json, JsonOpciok);
                if (mod is null || string.IsNullOrWhiteSpace(mod.Nev) || string.IsNullOrWhiteSpace(mod.Verzio))
                {
                    _hibak.Add($"{Path.GetFileName(dir)}: hiányzó kötelező mezők (Nev, Verzio).");
                    continue;
                }

                _betoltott.Add(mod);
            }
            catch (Exception ex) when (ex is JsonException or IOException)
            {
                _hibak.Add($"{Path.GetFileName(dir)}: {ex.Message}");
            }
        }
    }
}
