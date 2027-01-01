namespace ThimbleAcres.Sim;

/// <summary>Egy szomszéd barátsági és kérés-állapota (PLAN 2.4.1).</summary>
public sealed class SzomszedAllapot
{
    /// <summary>Létrehoz egy szomszéd-állapotot.</summary>
    public SzomszedAllapot(SzomszedTipus tipus)
    {
        Tipus = tipus;
    }

    /// <summary>Szomszéd azonosítója.</summary>
    public SzomszedTipus Tipus { get; }

    /// <summary>Teljesített kérések / barátság-szívek száma.</summary>
    public int Szivek { get; internal set; }

    /// <summary>Igaz, ha a szomszéd már barát és segít a tanyán.</summary>
    public bool BaratE => Szivek >= GameData.BaratSzint;

    /// <summary>A következő nyitott kérés, vagy null ha mindet teljesítettük.</summary>
    public SzomszedKeres? KovetkezoKeres(int fejezet)
    {
        IReadOnlyList<SzomszedKeres> lista = GameData.Szomszedok[Tipus];
        if (Szivek >= lista.Count)
        {
            return null;
        }

        SzomszedKeres k = lista[Szivek];
        return k.Fejezet <= fejezet ? k : null;
    }
}

/// <summary>Őszi vásár nevezési eredménye (PLAN 2.4.2).</summary>
public readonly record struct VasarEredmeny(int Helyezes, int OsszPont, Money PenzDij);

/// <summary>
/// Szomszédok, őszi vásár, róka-támadás, vihar/jégeső kár és fejezet/cél állapotok kezelése (PLAN 2.4).
/// </summary>
public sealed class EventsSim
{
    private readonly Dictionary<SzomszedTipus, SzomszedAllapot> _szomszedok;
    private readonly HashSet<string> _teljesitettCelok = new(StringComparer.Ordinal);

    /// <summary>Létrehozza az eseményrendszert.</summary>
    public EventsSim()
    {
        _szomszedok = new Dictionary<SzomszedTipus, SzomszedAllapot>
        {
            [SzomszedTipus.Juli] = new(SzomszedTipus.Juli),
            [SzomszedTipus.Pista] = new(SzomszedTipus.Pista),
            [SzomszedTipus.Erzsi] = new(SzomszedTipus.Erzsi),
            [SzomszedTipus.Bence] = new(SzomszedTipus.Bence),
        };
    }

    /// <summary>Szomszédok állapota.</summary>
    public IReadOnlyDictionary<SzomszedTipus, SzomszedAllapot> Szomszedok => _szomszedok;

    /// <summary>Aktuálisan látogató szomszéd, vagy null.</summary>
    public SzomszedTipus? AktivLatogato { get; private set; }

    /// <summary>Igaz, ha éppen róka-támadás zajlik.</summary>
    public bool RokaAktiv { get; private set; }

    /// <summary>Igaz, ha a róka-támadás miatt 1x-es időlassítás szükséges (PLAN 2.4.3).</summary>
    public bool IdoLassitasKert { get; private set; }

    /// <summary>Igaz, ha az őszi vásár jelenleg nyitva tart.</summary>
    public bool VasarAktiv { get; private set; }

    /// <summary>Aktuális fejezet (1..7).</summary>
    public int AktualisFejezet { get; private set; } = 1;

    /// <summary>Teljesített cél-azonosítók halmaza.</summary>
    public IReadOnlySet<string> TeljesitettCelok => _teljesitettCelok;

    /// <summary>Esemény, amikor a róka-támadás időlassítást kér vagy old fel.</summary>
    public event Action<bool>? OnIdoLassitasValtozott;

    /// <summary>Teljesíti a megadott szomszéd aktuális kérését.</summary>
    public bool SzomszedSegites(SzomszedTipus tipus)
    {
        SzomszedAllapot sz = _szomszedok[tipus];
        if (sz.KovetkezoKeres(AktualisFejezet) is null)
        {
            return false;
        }

        sz.Szivek++;
        if (AktivLatogato == tipus)
        {
            AktivLatogato = null;
        }

        return true;
    }

    /// <summary>Beállítja az aktuális látogatót.</summary>
    public void LatogatoErkezik(SzomszedTipus tipus) => AktivLatogato = tipus;

    /// <summary>Frissíti a vásár aktív állapotát az évszak és nap alapján (0-alapú évszaknap).</summary>
    public void FrissitVasar(Evszak evszak, int evszakNap)
    {
        VasarAktiv = evszak == Evszak.Osz &&
                     evszakNap >= GameData.Vasar.KezdoNap &&
                     evszakNap < GameData.Vasar.KezdoNap + GameData.Vasar.Napok;
    }

    /// <summary>Kiértékeli a vásári nevezést (legfeljebb 3 különböző áru).</summary>
    public static VasarEredmeny VasarNevezes(IEnumerable<AruTipus> nevezettAruk)
    {
        ArgumentNullException.ThrowIfNull(nevezettAruk);
        int pont = 0;
        foreach (AruTipus aru in nevezettAruk.Distinct().Take(3))
        {
            pont += GameData.Vasar.Pontszam.GetValueOrDefault(aru, 14);
        }

        int helyezes = pont >= 72 ? 1 : pont >= 54 ? 2 : pont >= 38 ? 3 : 4;
        Money dij = helyezes <= 3 ? GameData.Vasar.Dijak[helyezes - 1] : Money.Nulla;
        return new VasarEredmeny(helyezes, pont, dij);
    }

    /// <summary>Elindít egy róka-támadást és időlassítást kér.</summary>
    public void RokaInditas()
    {
        if (RokaAktiv)
        {
            return;
        }

        RokaAktiv = true;
        IdoLassitasKert = true;
        OnIdoLassitasValtozott?.Invoke(true);
    }

    /// <summary>Lezárja a róka-támadást (kutya vagy játékos elűzte).</summary>
    public void RokaEluzes()
    {
        if (!RokaAktiv)
        {
            return;
        }

        RokaAktiv = false;
        IdoLassitasKert = false;
        OnIdoLassitasValtozott?.Invoke(false);
    }

    /// <summary>
    /// Kiszámolja a vihar vagy jégeső okozta növekedési kár arányát [0.0, 1.0].
    /// Biztosítással 75%-kal kisebb a kár (PLAN 2.4.4).
    /// </summary>
    public static double ViharKarArany(IdojarasTipus idojaras, bool biztositott, double kockazatSzorzo = 1.0)
    {
        double alapKar = idojaras switch
        {
            IdojarasTipus.Jeg => 0.32,
            IdojarasTipus.Vihar => 0.14,
            _ => 0.0
        };

        if (alapKar <= 0.0)
        {
            return 0.0;
        }

        double vedett = biztositott ? alapKar * 0.25 : alapKar;
        return Math.Clamp(vedett * kockazatSzorzo, 0.0, 0.85);
    }

    /// <summary>Teljesítettnek jelöl egy célt, visszaadja a jutalmát (és lépteti a fejezetet, ha kész).</summary>
    public Money CelTeljesit(string celAzonosito)
    {
        CelAdat? cel = GameData.Celok.FirstOrDefault(c => c.Azonosito.Equals(celAzonosito, StringComparison.Ordinal));
        if (cel is null || !_teljesitettCelok.Add(cel.Azonosito))
        {
            return Money.Nulla;
        }

        FrissitFejezet();
        return cel.Jutalom;
    }

    private void FrissitFejezet()
    {
        while (AktualisFejezet < GameData.FejezetekSzama)
        {
            bool mindenKesz = GameData.Celok
                .Where(c => c.Fejezet == AktualisFejezet)
                .All(c => _teljesitettCelok.Contains(c.Azonosito));

            if (!mindenKesz)
            {
                break;
            }

            AktualisFejezet++;
        }
    }
}
