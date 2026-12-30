using System.Globalization;

namespace ThimbleAcres.Sim.I18n;

/// <summary>Támogatott nyelvek.</summary>
public enum NyelvKod
{
    /// <summary>Magyar.</summary>
    Hu,
    /// <summary>Angol.</summary>
    En
}

/// <summary>Pénznem-formátumok (PLAN 4.3.3, 4.7.2).</summary>
public enum PenznemTipus
{
    /// <summary>Magyar forint (Ft).</summary>
    Huf,
    /// <summary>Euró (€).</summary>
    Eur,
    /// <summary>Amerikai dollár ($).</summary>
    Usd
}

/// <summary>
/// Lokalizált szám-, pénznem-, dátum- és többesszám-formázó (PLAN 4.7).
/// </summary>
public static class TextFormatter
{
    /// <summary>Formáz egy pénzösszeget a választott pénznem szerint.</summary>
    public static string Penz(Money osszeg, PenznemTipus penznem = PenznemTipus.Huf)
    {
        decimal v = osszeg.Ertek;
        return penznem switch
        {
            PenznemTipus.Huf => $"{Math.Round(v, 0, MidpointRounding.ToEven).ToString("#,0", CultureInfo.InvariantCulture).Replace(',', ' ')} Ft",
            PenznemTipus.Eur => $"{v.ToString("#,0.00", CultureInfo.InvariantCulture).Replace(',', ' ')} €",
            PenznemTipus.Usd => v < 0 ? $"-${Math.Abs(v).ToString("#,0.00", CultureInfo.InvariantCulture)}" : $"${v.ToString("#,0.00", CultureInfo.InvariantCulture)}",
            _ => osszeg.ToString()
        };
    }

    /// <summary>Lokalizált napszám-formázás (1 nap / 2 nap; 1 day / 2 days — 4.7.1).</summary>
    public static string Napok(int db, NyelvKod nyelv) =>
        nyelv == NyelvKod.Hu
            ? $"{db} nap"
            : db == 1 ? "1 day" : $"{db} days";

    /// <summary>Lokalizált dátum-formátum (4.7.3).</summary>
    public static string Datum(int ev, Evszak evszak, int nap, NyelvKod nyelv)
    {
        string evszakNev = LocaleEngine.Szoveg($"season.{evszak.ToString().ToLowerInvariant()}", nyelv);
        return nyelv == NyelvKod.Hu
            ? $"{ev}. év · {evszakNev} · {nap + 1}. nap"
            : $"Year {ev} · {evszakNev} · Day {nap + 1}";
    }
}

/// <summary>
/// Dinamikus HU/EN lokalizációs motor biztonságos sablon-helyettesítéssel és [MISSING:key] jelöléssel (PLAN 4.3–4.4, 4.9).
/// </summary>
public static class LocaleEngine
{
    private static NyelvKod _aktualis = NyelvKod.Hu;

    /// <summary>Aktuálisan kiválasztott nyelv.</summary>
    public static NyelvKod AktualisNyelv
    {
        get => _aktualis;
        set
        {
            if (_aktualis == value) return;
            _aktualis = value;
            OnLanguageChanged?.Invoke(value);
        }
    }

    /// <summary>Esemény, amely nyelvváltáskor minden UI és 3D táblát értesít (4.3.5).</summary>
    public static event Action<NyelvKod>? OnLanguageChanged;

    /// <summary>Magyar szövegkészlet (4.4).</summary>
    public static readonly IReadOnlyDictionary<string, string> Hu = new Dictionary<string, string>(StringComparer.Ordinal)
    {
        ["app.title"] = "Tenyérnyi Tanya",
        ["menu.continue"] = "Folytatás",
        ["menu.new_game"] = "Új játék",
        ["menu.daily"] = "Napi kihívás",
        ["menu.settings"] = "Beállítások",
        ["mode.classic"] = "Klasszikus Tanya",
        ["mode.city"] = "Tanya → Falu → Város",
        ["season.tavasz"] = "Tavasz",
        ["season.nyar"] = "Nyár",
        ["season.osz"] = "Ősz",
        ["season.tel"] = "Tél",
        ["crop.buza"] = "Búza",
        ["crop.kukorica"] = "Kukorica",
        ["crop.napraforgo"] = "Napraforgó",
        ["crop.krumpli"] = "Krumpli",
        ["crop.tok"] = "Tök",
        ["crop.paprika"] = "Paprika",
        ["crop.levendula"] = "Levendula",
        ["crop.lucerna"] = "Lucerna",
        ["crop.zab"] = "Zab",
        ["err.no_money"] = "Nincs elég pénz ({0}).",
        ["err.occupied"] = "A kijelölt terület foglalt.",
        ["err.wrong_season"] = "Ez a növény ebben az évszakban nem vethető."
    };

    /// <summary>Angol szövegkészlet (4.4).</summary>
    public static readonly IReadOnlyDictionary<string, string> En = new Dictionary<string, string>(StringComparer.Ordinal)
    {
        ["app.title"] = "Thimble Acres",
        ["menu.continue"] = "Continue",
        ["menu.new_game"] = "New Game",
        ["menu.daily"] = "Daily Challenge",
        ["menu.settings"] = "Settings",
        ["mode.classic"] = "Classic Farm",
        ["mode.city"] = "Farm → Village → City",
        ["season.tavasz"] = "Spring",
        ["season.nyar"] = "Summer",
        ["season.osz"] = "Autumn",
        ["season.tel"] = "Winter",
        ["crop.buza"] = "Wheat",
        ["crop.kukorica"] = "Corn",
        ["crop.napraforgo"] = "Sunflower",
        ["crop.krumpli"] = "Potato",
        ["crop.tok"] = "Pumpkin",
        ["crop.paprika"] = "Paprika",
        ["crop.levendula"] = "Lavender",
        ["crop.lucerna"] = "Alfalfa",
        ["crop.zab"] = "Oats",
        ["err.no_money"] = "Not enough money ({0}).",
        ["err.occupied"] = "The selected area is occupied.",
        ["err.wrong_season"] = "This crop cannot be sown in this season."
    };

    /// <summary>Lekérdez egy fordított szöveget a megadott (vagy aktuális) nyelven.</summary>
    public static string Szoveg(string kulcs, NyelvKod? nyelv = null, params object[] parameterek)
    {
        NyelvKod n = nyelv ?? _aktualis;
        IReadOnlyDictionary<string, string> szotar = n == NyelvKod.Hu ? Hu : En;
        if (!szotar.TryGetValue(kulcs, out string? minta))
        {
            return $"[MISSING:{kulcs}]";
        }

        if (parameterek.Length == 0)
        {
            return minta;
        }

        try
        {
            return string.Format(CultureInfo.InvariantCulture, minta, parameterek);
        }
        catch (FormatException)
        {
            return minta;
        }
    }
}
