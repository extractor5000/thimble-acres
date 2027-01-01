using ThimbleAcres.Sim.Architecture;

namespace ThimbleAcres.Sim;

/// <summary>
/// A teljes napi és évszakos farmszimuláció koordinátora (PLAN 3.2, 3.9).
/// Összeköti a térképet, parcellákat, piacot, főkönyvet, eseményeket és gépparkot.
/// </summary>
public sealed class FarmSim
{
    private readonly SeededRandom _rng;
    private readonly double _koltsegSzorzo;
    private int _osszesNap;

    /// <summary>Létrehozza a farmszimulációt a megadott seeddel, tájjal és nehézséggel.</summary>
    public FarmSim(int seed = 0, TajTipus? taj = null, NehezsegTipus nehezseg = NehezsegTipus.Kozepes)
    {
        _rng = new SeededRandom(seed == 0 ? 1337 : seed);
        Nehezseg = nehezseg;
        NehezsegAdat diff = GameData.Nehezsegek[nehezseg];
        _koltsegSzorzo = diff.KoltsegSzorzo;

        Map = new FarmMap(seed, taj);
        Racs = new SpatialGrid(Map);
        Parcellak = new PlotSystem(Map);
        Piac = new MarketSim(diff.ArSzorzo);
        Konyv = new FarmLedger();
        Esemenyek = new SimEvents();
        Tortenetek = new EventsSim();
        Utkereso = new Pathfinder(Racs);
        Flotta = new Fleet(Utkereso);

        Penz = diff.InduloPenz;
        Idojaras = SorsolIdojaras(Evszak.Tavasz);

        // Induló táblák létrehozása a térkép elrendezése alapján
        int[] e = Map.Indulo.ErettTabla;
        int[] u = Map.Indulo.UresTabla;
        Szantofold? elso = Parcellak.TablaNyitas(new CsempePoz(e[0], e[1]), e[2], e[3]);
        if (elso is not null)
        {
            PlotSystem.Vetes(elso, AruTipus.Buza, Evszak.Tavasz);
            Racs.BeallitTabla(elso.Poz, elso.Szelesseg, elso.Melyseg, elso.Id);
        }

        Szantofold? masodik = Parcellak.TablaNyitas(new CsempePoz(u[0], u[1]), u[2], u[3]);
        if (masodik is not null)
        {
            Racs.BeallitTabla(masodik.Poz, masodik.Szelesseg, masodik.Melyseg, masodik.Id);
        }
    }

    /// <summary>Választott nehézség.</summary>
    public NehezsegTipus Nehezseg { get; }

    /// <summary>Térkép.</summary>
    public FarmMap Map { get; }

    /// <summary>Térbeli index.</summary>
    public SpatialGrid Racs { get; }

    /// <summary>Parcellák és talajmodell.</summary>
    public PlotSystem Parcellak { get; }

    /// <summary>Piac, készlet és hitel.</summary>
    public MarketSim Piac { get; }

    /// <summary>Pénzügyi főkönyv.</summary>
    public FarmLedger Konyv { get; }

    /// <summary>Eseménybusz.</summary>
    public SimEvents Esemenyek { get; }

    /// <summary>Szomszédok, vásár, róka és célok.</summary>
    public EventsSim Tortenetek { get; }

    /// <summary>Útvonaltervező.</summary>
    public Pathfinder Utkereso { get; }

    /// <summary>Géppark.</summary>
    public Fleet Flotta { get; }

    /// <summary>Aktuális kassza-egyenleg.</summary>
    public Money Penz { get; private set; }

    /// <summary>Aktuális év (1-alapú).</summary>
    public int Ev { get; private set; } = 1;

    /// <summary>Aktuális évszak.</summary>
    public Evszak Evszak { get; private set; } = Evszak.Tavasz;

    /// <summary>Évszakon belüli nap (0..11).</summary>
    public int EvszakNap { get; private set; }

    /// <summary>Aktuális időjárás.</summary>
    public IdojarasTipus Idojaras { get; private set; }

    /// <summary>Igaz, ha a gazdaság csődbe ment.</summary>
    public bool Csod { get; private set; }

    /// <summary>Van-e szélkút a tanyán.</summary>
    public bool VanSzelkut { get; set; }

    /// <summary>Beültet egy táblát és levonja a vetőmag árát.</summary>
    public bool VetTabla(Szantofold tabla, AruTipus noveny)
    {
        ArgumentNullException.ThrowIfNull(tabla);
        if (!GameData.Novenyek.TryGetValue(noveny, out NovenyAdat? adat))
        {
            return false;
        }

        Money koltseg = (adat.VetomagAr * tabla.Terulet).Kerekit(0);
        if (Penz < koltseg || !PlotSystem.Vetes(tabla, noveny, Evszak))
        {
            return false;
        }

        Penz -= koltseg;
        Konyv.Kiadas(PenzugyiKategoria.Vetomag, koltseg);
        return true;
    }

    /// <summary>Betakarít egy érett táblát és betárolja a terményt a raktárba.</summary>
    public int AratTabla(Szantofold tabla)
    {
        ArgumentNullException.ThrowIfNull(tabla);
        if (!tabla.Erett || tabla.Noveny is null)
        {
            return 0;
        }

        AruTipus noveny = tabla.Noveny.Value;
        int hozam = PlotSystem.Aratas(tabla);
        if (hozam > 0)
        {
            Piac.Betarol(noveny, hozam);
            Esemenyek.JelezAratas(tabla.Id, noveny, hozam);
        }

        return hozam;
    }

    /// <summary>Eladja a teljes raktárkészletet a piacon.</summary>
    public Money EladMindent()
    {
        Money osszes = Money.Nulla;
        foreach (var (aru, menny) in Piac.Keszlet.ToArray())
        {
            Money bevetel = Piac.Elad(aru, menny, Tortenetek.VasarAktiv);
            if (bevetel > Money.Nulla)
            {
                Penz += bevetel;
                osszes += bevetel;
                Konyv.Bevetel(PenzugyiKategoria.Eladas, bevetel);
                Esemenyek.JelezEladas(aru, menny, bevetel);
            }
        }

        return osszes;
    }

    /// <summary>Lefuttat egy teljes játéknapot (időjárás, parcellák, fix költségek, kamat, évszakváltás — 3.2).</summary>
    public void NapLepes()
    {
        if (Csod)
        {
            return;
        }

        _osszesNap++;
        Idojaras = SorsolIdojaras(Evszak);
        Esemenyek.JelezIdojaras(Idojaras);

        Tortenetek.FrissitVasar(Evszak, EvszakNap);
        Parcellak.NapiFrissites(Evszak, Idojaras, VanSzelkut);

        // Napi fix költségek és földadó
        int osszTerulet = Parcellak.Tablak.Sum(t => t.Terulet);
        Money fixKoltseg = ((GameData.Koltsegek.TanyaNap + GameData.Koltsegek.FoldCsempe * osszTerulet) * (decimal)_koltsegSzorzo).Kerekit(0);
        Penz -= fixKoltseg;
        Konyv.Kiadas(PenzugyiKategoria.Fenntartas, fixKoltseg);

        // Piaci zárás és hitelkamat
        Money kamat = Piac.NapiZaras();
        if (kamat > Money.Nulla)
        {
            Penz -= kamat;
            Konyv.Kiadas(PenzugyiKategoria.Kamat, kamat);
        }

        Konyv.NapZaras(_osszesNap);
        Esemenyek.JelezNapVege(Ev, Evszak, EvszakNap);

        if (Penz < Money.Nulla && Piac.Hitel >= GameData.Hitel.Max)
        {
            Csod = true;
            return;
        }

        if (Penz < new Money(-50000))
        {
            Csod = true;
            return;
        }

        // Naptár léptetése
        EvszakNap++;
        if (EvszakNap >= GameData.EvszakNapok)
        {
            EvszakNap = 0;
            int kovetkezo = ((int)Evszak + 1) % 4;
            Evszak = (Evszak)kovetkezo;
            if (Evszak == Evszak.Tavasz)
            {
                Ev++;
            }

            Esemenyek.JelezEvszak(Evszak);
        }
    }

    private IdojarasTipus SorsolIdojaras(Evszak evszak)
    {
        IReadOnlyDictionary<IdojarasTipus, int> sulyok = GameData.IdojarasEsely[(int)evszak];
        int dobas = _rng.NextInt(100);
        int osszeg = 0;
        foreach (var (tipus, suly) in sulyok)
        {
            osszeg += suly;
            if (dobas < osszeg)
            {
                return tipus;
            }
        }

        return IdojarasTipus.Napos;
    }
}
