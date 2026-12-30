namespace ThimbleAcres.Sim;

/// <summary>Erősen típusos szántóföld-azonosító (PLAN 2.5.1).</summary>
public readonly record struct TablaId(int Ertek);

/// <summary>Öntözési forrás típusa egy táblánál.</summary>
public enum OntozesForras
{
    /// <summary>Nincs extra öntözés.</summary>
    Nincs = 0,
    /// <summary>Természetes patak-/tóközelség.</summary>
    PatakKozel = 1,
    /// <summary>Kiépített öntözőrendszer.</summary>
    Ontozorendszer = 2,
    /// <summary>Szélkút szivattyúval támogatott öntözés.</summary>
    Szelkut = 3
}

/// <summary>Egy szántóföld állapota (PLAN 2.3).</summary>
public sealed class Szantofold
{
    /// <summary>Létrehoz egy új üres szántóföldet.</summary>
    public Szantofold(TablaId id, CsempePoz poz, int szelesseg, int melyseg, double induloTalaj = GameData.Talaj.Indulo)
    {
        Id = id;
        Poz = poz;
        Szelesseg = szelesseg;
        Melyseg = melyseg;
        Talajero = Math.Clamp(induloTalaj, 0, 100);
        Nedvesseg = 65.0;
    }

    /// <summary>Egyedi azonosító.</summary>
    public TablaId Id { get; }

    /// <summary>Bal felső csempe-koordináta.</summary>
    public CsempePoz Poz { get; }

    /// <summary>Szélesség csempében (2..9).</summary>
    public int Szelesseg { get; }

    /// <summary>Mélység csempében (2..9).</summary>
    public int Melyseg { get; }

    /// <summary>Csempék száma.</summary>
    public int Terulet => Szelesseg * Melyseg;

    /// <summary>Aktuálisan vetett növény, vagy null ha üres.</summary>
    public AruTipus? Noveny { get; internal set; }

    /// <summary>Növekedési előrehaladás [0.0, 1.0].</summary>
    public double Novekedes { get; internal set; }

    /// <summary>Igaz, ha a termény megérett és aratható.</summary>
    public bool Erett => Noveny is not null && Novekedes >= 1.0;

    /// <summary>Talajnedvesség [0, 100].</summary>
    public double Nedvesseg { get; internal set; }

    /// <summary>Talajerő / tápanyag [0, 100].</summary>
    public double Talajero { get; internal set; }

    /// <summary>Gyomosodás mértéke [0, 100].</summary>
    public double Gyom { get; internal set; }

    /// <summary>Kiépített öntözőrendszer van-e a táblán.</summary>
    public bool Ontozott { get; set; }

    /// <summary>Aktív öntözési forrás (UI visszajelzéshez).</summary>
    public OntozesForras OntozesForrasa { get; internal set; }

    /// <summary>Előzőleg aratott növénycsalád (vetésváltáshoz).</summary>
    public string? ElozoCsalad { get; internal set; }

    /// <summary>Egymást követő azonos családú vetések száma.</summary>
    public int Ismetles { get; internal set; }

    /// <summary>Évelő növénynél hátralévő vágások száma.</summary>
    public int HatralevoVagas { get; internal set; }

    /// <summary>Igaz, ha a megadott csempe ezen a táblán belül van.</summary>
    public bool Tartalmazza(CsempePoz c) =>
        c.I >= Poz.I && c.I < Poz.I + Szelesseg &&
        c.J >= Poz.J && c.J < Poz.J + Melyseg;
}

/// <summary>Különálló makettdarab állapota (szőlőhegy, erdő, halastó — PLAN 2.3.5).</summary>
public sealed class MakettDarab
{
    /// <summary>Létrehoz egy makettdarabot.</summary>
    public MakettDarab(DarabTipus tipus)
    {
        Tipus = tipus;
        Egeszseg = 100.0;
        ErdoMod = 1;
    }

    /// <summary>Darab típusa.</summary>
    public DarabTipus Tipus { get; }

    /// <summary>Megvásárolt és elkészült állapot.</summary>
    public bool Megvan { get; set; }

    /// <summary>Egészség / állapot [0, 100] (szőlő, erdő).</summary>
    public double Egeszseg { get; set; }

    /// <summary>Erdő gazdálkodási mód indexe (0: kímélő, 1: fenntartható, 2: intenzív).</summary>
    public int ErdoMod { get; set; }

    /// <summary>Halállomány a halastóban.</summary>
    public double HalAllomany { get; set; }

    /// <summary>Szőlőgondozás elvégezve az adott évben.</summary>
    public bool Gondozva { get; set; }
}

/// <summary>
/// Parcellák, talajállapot, öntözés, vetés/növekedés és különálló makettdarabok kezelése (PLAN 2.3).
/// </summary>
public sealed class PlotSystem
{
    private readonly FarmMap _map;
    private readonly CsempeTipus[] _alapRacs;
    private readonly List<Szantofold> _tablak = [];
    private readonly Dictionary<DarabTipus, MakettDarab> _darabok;
    private int _kovetkezoId = 1;

    /// <summary>Létrehozza a parcella-rendszert a megadott térképre.</summary>
    public PlotSystem(FarmMap map)
    {
        ArgumentNullException.ThrowIfNull(map);
        _map = map;
        _alapRacs = map.AlapRacs();
        _darabok = new Dictionary<DarabTipus, MakettDarab>
        {
            [DarabTipus.Szolo] = new(DarabTipus.Szolo),
            [DarabTipus.Erdo] = new(DarabTipus.Erdo),
            [DarabTipus.To] = new(DarabTipus.To),
        };
    }

    /// <summary>Az összes aktív szántóföld.</summary>
    public IReadOnlyList<Szantofold> Tablak => _tablak;

    /// <summary>A különálló makettdarabok.</summary>
    public IReadOnlyDictionary<DarabTipus, MakettDarab> Darabok => _darabok;

    /// <summary>Ellenőrzi, hogy a megadott helyre és méretben létrehozható-e szántóföld (2.3.1).</summary>
    public bool NyithatoE(CsempePoz poz, int szelesseg, int melyseg)
    {
        if (szelesseg < GameData.TablaMin || szelesseg > GameData.TablaMax ||
            melyseg < GameData.TablaMin || melyseg > GameData.TablaMax)
        {
            return false;
        }

        for (int j = poz.J; j < poz.J + melyseg; j++)
        {
            for (int i = poz.I; i < poz.I + szelesseg; i++)
            {
                var c = new CsempePoz(i, j);
                if (!c.BelulVan || _alapRacs[c.Index] != CsempeTipus.Szabad)
                {
                    return false;
                }

                foreach (Szantofold f in _tablak)
                {
                    if (f.Tartalmazza(c))
                    {
                        return false;
                    }
                }
            }
        }

        return true;
    }

    /// <summary>Létrehoz egy új szántóföldet, vagy null-t ad vissza, ha nem érvényes.</summary>
    public Szantofold? TablaNyitas(CsempePoz poz, int szelesseg, int melyseg)
    {
        if (!NyithatoE(poz, szelesseg, melyseg))
        {
            return null;
        }

        double induloTalaj = GameData.Talaj.Indulo + FarmMap.Tajak[_map.Taj].TalajMod;
        var tabla = new Szantofold(new TablaId(_kovetkezoId++), poz, szelesseg, melyseg, induloTalaj);
        _tablak.Add(tabla);
        return tabla;
    }

    /// <summary>Beültet egy üres táblát, ha a növény az adott évszakban vethető (2.3.4).</summary>
    public static bool Vetes(Szantofold tabla, AruTipus noveny, Evszak evszak)
    {
        ArgumentNullException.ThrowIfNull(tabla);
        if (tabla.Noveny is not null || !GameData.Novenyek.TryGetValue(noveny, out NovenyAdat? adat))
        {
            return false;
        }

        if (!adat.Vetheto.Contains(evszak))
        {
            return false;
        }

        if (tabla.ElozoCsalad == adat.Csalad)
        {
            tabla.Ismetles++;
        }
        else
        {
            tabla.Ismetles = 0;
        }

        tabla.Noveny = noveny;
        tabla.Novekedes = 0.0;
        tabla.HatralevoVagas = adat.VagasokSzama;
        return true;
    }

    /// <summary>Napi talaj-, öntözés-, növekedés- és fagykár-frissítés minden táblán (2.3.2–2.3.4).</summary>
    public void NapiFrissites(Evszak evszak, IdojarasTipus idojaras, bool vanSzelkut)
    {
        IdojarasAdat ido = GameData.Idojaras[idojaras];
        double tajParolgas = FarmMap.Tajak[_map.Taj].Parolgas;
        double evszakParolgas = GameData.Parolgas[(int)evszak];

        foreach (Szantofold f in _tablak)
        {
            // Öntözési forrás meghatározása
            VilagPoz kozep = new CsempePoz(f.Poz.I + f.Szelesseg / 2, f.Poz.J + f.Melyseg / 2).VilagKozepe;
            bool patakKozel = _map.VizMezo(kozep.X, kozep.Z).W < 3.5;

            if (f.Ontozott && vanSzelkut)
            {
                f.OntozesForrasa = OntozesForras.Szelkut;
            }
            else if (f.Ontozott)
            {
                f.OntozesForrasa = OntozesForras.Ontozorendszer;
            }
            else if (patakKozel)
            {
                f.OntozesForrasa = OntozesForras.PatakKozel;
            }
            else
            {
                f.OntozesForrasa = OntozesForras.Nincs;
            }

            // Talajnedvesség frissítése
            double vizIgeny = f.Noveny is not null ? GameData.Novenyek[f.Noveny.Value].Vizigeny : 0.6;
            double parolgas = evszakParolgas * ido.Parolgas * tajParolgas * vizIgeny;
            double utanpotlas = ido.Csapadek + f.OntozesForrasa switch
            {
                OntozesForras.Szelkut => 28.0,
                OntozesForras.Ontozorendszer => 20.0,
                OntozesForras.PatakKozel => 8.0,
                _ => 0.0
            };

            f.Nedvesseg = Math.Clamp(f.Nedvesseg - parolgas + utanpotlas, 0.0, 100.0);

            // Pihenő tábla regenerálódik, enyhén gyomosodik
            if (f.Noveny is null)
            {
                f.Talajero = Math.Clamp(f.Talajero + GameData.Talaj.Pihenes, 0.0, 100.0);
                f.Gyom = Math.Clamp(f.Gyom + (evszak == Evszak.Tel ? 0.0 : 1.5), 0.0, 100.0);
                continue;
            }

            NovenyAdat adat = GameData.Novenyek[f.Noveny.Value];

            // Téli fagykár nem fagytűrő növényeknél
            if (evszak == Evszak.Tel && !adat.Fagyturo)
            {
                f.Noveny = null;
                f.Novekedes = 0.0;
                continue;
            }

            // Növekedés (gyorsított: ~2 nap alatt 50%, ~4 nap alatt 100% érés)
            double evszakSzorzo = adat.Novekedes[(int)evszak];
            double nedvessegSzorzo = 0.75 + 0.25 * (f.Nedvesseg / 100.0);
            double talajSzorzo = 0.85 + 0.15 * (f.Talajero / 100.0);
            double gyomBuntetes = 1.0 - (f.Gyom / 400.0);
            double lepes = 0.27 * evszakSzorzo * nedvessegSzorzo * talajSzorzo * gyomBuntetes;

            f.Novekedes = Math.Min(1.0, f.Novekedes + Math.Max(0.0, lepes));
            f.Gyom = Math.Clamp(f.Gyom + (evszak == Evszak.Tel ? 0.0 : 0.8), 0.0, 100.0);
        }

        FrissitMakettDarabok();
    }

    /// <summary>Betakarít egy érett táblát, visszaadja a hozamot (0, ha nem érett).</summary>
    public static int Aratas(Szantofold tabla)
    {
        ArgumentNullException.ThrowIfNull(tabla);
        if (!tabla.Erett || tabla.Noveny is null)
        {
            return 0;
        }

        NovenyAdat adat = GameData.Novenyek[tabla.Noveny.Value];
        double ismetlesSzorzo = tabla.Ismetles switch
        {
            0 => 1.0,
            1 => GameData.Talaj.IsmetlesSzorzo[0],
            _ => GameData.Talaj.IsmetlesSzorzo[1]
        };

        int hozam = Math.Max(1, (int)Math.Round(tabla.Terulet * adat.Hozam * ismetlesSzorzo));
        tabla.Talajero = Math.Clamp(tabla.Talajero - adat.TalajKimerites, 0.0, 100.0);
        tabla.ElozoCsalad = adat.Csalad;
        tabla.Gyom = Math.Max(0.0, tabla.Gyom - 25.0);

        if (adat.Ujrasarjas > 0 && tabla.HatralevoVagas > 1)
        {
            tabla.HatralevoVagas--;
            tabla.Novekedes = adat.Ujrasarjas;
        }
        else
        {
            tabla.Noveny = null;
            tabla.Novekedes = 0.0;
        }

        return hozam;
    }

    private void FrissitMakettDarabok()
    {
        MakettDarab erdo = _darabok[DarabTipus.Erdo];
        if (erdo.Megvan)
        {
            ErdoModAdat mod = GameData.ErdoModok[Math.Clamp(erdo.ErdoMod, 0, GameData.ErdoModok.Count - 1)];
            erdo.Egeszseg = Math.Clamp(erdo.Egeszseg + mod.NovekedesNapi, 0.0, 100.0);
        }

        MakettDarab to = _darabok[DarabTipus.To];
        if (to.Megvan && to.HalAllomany > 0)
        {
            to.HalAllomany = Math.Min(95.0, to.HalAllomany + 2.3);
        }
    }
}
