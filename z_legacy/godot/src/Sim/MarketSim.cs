namespace ThimbleAcres.Sim;

/// <summary>Határidős piaci megrendelés (PLAN 3.3.3).</summary>
public sealed record Megrendeles(int Id, AruTipus Aru, int Mennyiseg, Money Jutalom, int HatralevoNap);

/// <summary>
/// Piac, 1:1 telítődési árképzés, készlet/raktárkezelés, megrendelések és banki hitel (PLAN 3.3).
/// </summary>
public sealed class MarketSim
{
    private readonly Dictionary<AruTipus, double> _keszlet = [];
    private readonly Dictionary<AruTipus, double> _telitettseg = [];
    private readonly List<Megrendeles> _rendelesek = [];

    /// <summary>Létrehozza a piaci és raktár-alrendszert.</summary>
    public MarketSim(double arSzorzo = 1.0, int raktarKapacitas = GameData.AlapRaktar)
    {
        ArSzorzo = arSzorzo;
        RaktarKapacitas = raktarKapacitas;
    }

    /// <summary>Nehézségi ár-szorzó.</summary>
    public double ArSzorzo { get; }

    /// <summary>Aktuális raktárkapacitás.</summary>
    public int RaktarKapacitas { get; set; }

    /// <summary>Aktív banki hitel összege.</summary>
    public Money Hitel { get; private set; } = Money.Nulla;

    /// <summary>Aktuális készlet (csak olvasható).</summary>
    public IReadOnlyDictionary<AruTipus, double> Keszlet => _keszlet;

    /// <summary>Aktív megrendelések.</summary>
    public IReadOnlyList<Megrendeles> Rendelesek => _rendelesek;

    /// <summary>Jelenleg foglalt raktárhely.</summary>
    public double FoglaltRaktar => _keszlet.Sum(kv => kv.Value * GameData.AruTerfogat(kv.Key));

    /// <summary>Szabad raktárhely.</summary>
    public double SzabadRaktar => Math.Max(0.0, RaktarKapacitas - FoglaltRaktar);

    /// <summary>
    /// Aktuális egységár 1:1 a webes telítődési képlettel (depth mennyiségnél feleződik, 3.3.2).
    /// </summary>
    public Money AktualisAr(AruTipus aru, bool vasarAktiv = false)
    {
        Money alap = GameData.AlapAr(aru);
        int melyseg = PiacMelyseg(aru);
        double tel = _telitettseg.GetValueOrDefault(aru, 0.0);
        decimal telSzorzo = 1m / (1m + (decimal)(tel / melyseg));
        decimal vasarSzorzo = vasarAktiv ? GameData.Vasar.ArSzorzo : 1m;
        return (alap * (decimal)ArSzorzo * telSzorzo * vasarSzorzo).Kerekit(0);
    }

    /// <summary>Áru betárolása a raktárkapacitás erejéig; visszaadja a ténylegesen betárolt mennyiséget.</summary>
    public double Betarol(AruTipus aru, double mennyiseg)
    {
        if (mennyiseg <= 0)
        {
            return 0.0;
        }

        double terf = GameData.AruTerfogat(aru);
        double maxMenny = SzabadRaktar / terf;
        double tenyleges = Math.Min(mennyiseg, maxMenny);
        if (tenyleges <= 0)
        {
            return 0.0;
        }

        _keszlet[aru] = _keszlet.GetValueOrDefault(aru, 0.0) + tenyleges;
        return tenyleges;
    }

    /// <summary>Kivétel a raktárból (pl. feldolgozáshoz vagy rendeléshez).</summary>
    public bool Kivesz(AruTipus aru, double mennyiseg)
    {
        double van = _keszlet.GetValueOrDefault(aru, 0.0);
        if (mennyiseg <= 0 || van + 1e-9 < mennyiseg)
        {
            return false;
        }

        double maradek = Math.Max(0.0, van - mennyiseg);
        if (maradek <= 1e-9)
        {
            _keszlet.Remove(aru);
        }
        else
        {
            _keszlet[aru] = maradek;
        }

        return true;
    }

    /// <summary>Elad megadott mennyiséget a piacon, növeli a telítődést és visszaadja a bevételt.</summary>
    public Money Elad(AruTipus aru, double mennyiseg, bool vasarAktiv = false)
    {
        if (!Kivesz(aru, mennyiseg))
        {
            return Money.Nulla;
        }

        Money egysegAr = AktualisAr(aru, vasarAktiv);
        _telitettseg[aru] = _telitettseg.GetValueOrDefault(aru, 0.0) + mennyiseg;
        return (egysegAr * (decimal)mennyiseg).Kerekit(0);
    }

    /// <summary>Napi piaci telítődés-regeneráció (SAT = 0.1) és hitelkamat számítása.</summary>
    public Money NapiZaras()
    {
        foreach (AruTipus aru in _telitettseg.Keys.ToArray())
        {
            double uj = _telitettseg[aru] * (1.0 - GameData.TelitettsegCsokkenes);
            if (uj < 0.01)
            {
                _telitettseg.Remove(aru);
            }
            else
            {
                _telitettseg[aru] = uj;
            }
        }

        for (int i = _rendelesek.Count - 1; i >= 0; i--)
        {
            Megrendeles r = _rendelesek[i];
            if (r.HatralevoNap <= 1)
            {
                _rendelesek.RemoveAt(i);
            }
            else
            {
                _rendelesek[i] = r with { HatralevoNap = r.HatralevoNap - 1 };
            }
        }

        return Hitel > Money.Nulla ? (Hitel * GameData.Hitel.NapiKamat).Kerekit(0) : Money.Nulla;
    }

    /// <summary>Banki hitel felvétele (lépésköz: 50 000, max: 400 000).</summary>
    public Money HitelFelvetel()
    {
        if (Hitel + GameData.Hitel.Lepes > GameData.Hitel.Max)
        {
            return Money.Nulla;
        }

        Hitel += GameData.Hitel.Lepes;
        return GameData.Hitel.Lepes;
    }

    /// <summary>Hitel törlesztése a megadott összeg erejéig; visszaadja a ténylegesen törlesztett összeget.</summary>
    public Money HitelTorlesztes(Money osszeg)
    {
        if (osszeg <= Money.Nulla || Hitel <= Money.Nulla)
        {
            return Money.Nulla;
        }

        Money tenyleges = osszeg < Hitel ? osszeg : Hitel;
        Hitel -= tenyleges;
        return tenyleges;
    }

    private static int PiacMelyseg(AruTipus aru)
    {
        if (GameData.Novenyek.TryGetValue(aru, out NovenyAdat? n)) return n.PiacMelyseg;
        if (GameData.Termekek.TryGetValue(aru, out AruAdat? t)) return t.PiacMelyseg;
        return GameData.Feldolgozottak[aru].PiacMelyseg;
    }
}
