namespace ThimbleAcres.Sim;

/// <summary>Pénzügyi főkönyvi kategória (PLAN 3.7.1).</summary>
public enum PenzugyiKategoria
{
    /// <summary>Termény- és termékeladás.</summary>
    Eladas,
    /// <summary>Célok, vásár, szomszéd jutalmak.</summary>
    Jutalom,
    /// <summary>Vetőmag és alapanyag.</summary>
    Vetomag,
    /// <summary>Fenntartás és földadó.</summary>
    Fenntartas,
    /// <summary>Üzemanyag és gépjavítás.</summary>
    Geppark,
    /// <summary>Hitelkamat.</summary>
    Kamat,
    /// <summary>Építés és beruházás.</summary>
    Beruhazas
}

/// <summary>Egy nap összesített főkönyvi bejegyzése.</summary>
public readonly record struct NapiKonyveles(int NapIndex, Money Bevetel, Money Kiadas)
{
    /// <summary>Napi nettó egyenleg.</summary>
    public Money Netto => Bevetel - Kiadas;
}

/// <summary>
/// Statisztikai és pénzügyi főkönyv gördülő előzménnyel és csőd-előrejelzéssel (PLAN 3.7).
/// </summary>
public sealed class FarmLedger
{
    private readonly Dictionary<PenzugyiKategoria, Money> _napiOsszegek = [];
    private readonly List<NapiKonyveles> _elozmenyek = [];
    private Money _napiBevetel = Money.Nulla;
    private Money _napiKiadas = Money.Nulla;

    /// <summary>Gördülő napi előzmények (utolsó 120 nap).</summary>
    public IReadOnlyList<NapiKonyveles> Elozmenyek => _elozmenyek;

    /// <summary>Rögzít egy bevételt.</summary>
    public void Bevetel(PenzugyiKategoria kat, Money osszeg)
    {
        if (osszeg <= Money.Nulla) return;
        _napiBevetel += osszeg;
        _napiOsszegek[kat] = _napiOsszegek.GetValueOrDefault(kat, Money.Nulla) + osszeg;
    }

    /// <summary>Rögzít egy kiadást.</summary>
    public void Kiadas(PenzugyiKategoria kat, Money osszeg)
    {
        if (osszeg <= Money.Nulla) return;
        _napiKiadas += osszeg;
        _napiOsszegek[kat] = _napiOsszegek.GetValueOrDefault(kat, Money.Nulla) - osszeg;
    }

    /// <summary>Lezárja a napot és elmenti az előzményekbe.</summary>
    public NapiKonyveles NapZaras(int napIndex)
    {
        var bejegyzes = new NapiKonyveles(napIndex, _napiBevetel, _napiKiadas);
        _elozmenyek.Add(bejegyzes);
        if (_elozmenyek.Count > 120)
        {
            _elozmenyek.RemoveAt(0);
        }

        _napiBevetel = Money.Nulla;
        _napiKiadas = Money.Nulla;
        _napiOsszegek.Clear();
        return bejegyzes;
    }

    /// <summary>Igaz, ha az aktuális kassza nem fedezi a következő 3 nap átlagos kiadását (3.7.4).</summary>
    public bool AlacsonyLikviditasE(Money aktualisPenz)
    {
        if (_elozmenyek.Count == 0)
        {
            return aktualisPenz < new Money(5000);
        }

        int db = Math.Min(7, _elozmenyek.Count);
        decimal atlagKiadas = _elozmenyek.TakeLast(db).Average(e => e.Kiadas.Ertek);
        return aktualisPenz.Ertek < atlagKiadas * 3m;
    }
}
