namespace ThimbleAcres.Sim;

/// <summary>Erősen típusos épület-azonosító (PLAN 2.5.1).</summary>
public readonly record struct EpuletId(int Ertek);

/// <summary>Erősen típusos gép-azonosító (PLAN 2.5.1).</summary>
public readonly record struct GepId(int Ertek);

/// <summary>Egy csempe foglaltsági pillanatképe.</summary>
public readonly record struct CsempeAllapot(
    CsempeTipus Alap,
    TablaId? Tabla,
    EpuletId? Epulet)
{
    /// <summary>Igaz, ha a csempe teljesen szabad és beépíthető.</summary>
    public bool SzabadE => Alap == CsempeTipus.Szabad && Tabla is null && Epulet is null;
}

/// <summary>
/// O(1) térbeli index a 28×28-as rácshoz, 8-irányú szomszédsággal,
/// allokációmentes Span-segédekkel és csempénkénti dirty-flag követéssel (PLAN 2.6).
/// </summary>
public sealed class SpatialGrid
{
    private static readonly (int Di, int Dj)[] Iranyok8 =
    [
        (-1, -1), (0, -1), (1, -1),
        (-1,  0),          (1,  0),
        (-1,  1), (0,  1), (1,  1)
    ];

    private readonly CsempeAllapot[] _cellak;
    private readonly bool[] _dirtyJelzo;
    private readonly List<CsempePoz> _dirtyLista = [];

    /// <summary>Inicializálja a térbeli rácsot a térkép alapcsempéiből.</summary>
    public SpatialGrid(FarmMap map)
    {
        ArgumentNullException.ThrowIfNull(map);
        CsempeTipus[] alap = map.AlapRacs();
        _cellak = new CsempeAllapot[alap.Length];
        _dirtyJelzo = new bool[alap.Length];

        for (int i = 0; i < alap.Length; i++)
        {
            _cellak[i] = new CsempeAllapot(alap[i], null, null);
        }
    }

    /// <summary>Aktuálisan módosult, még nem kiürített csempék száma.</summary>
    public int DirtySzam => _dirtyLista.Count;

    /// <summary>O(1) csempe-állapot lekérdezés (2.6.1).</summary>
    public CsempeAllapot this[CsempePoz poz]
    {
        get
        {
            EllenorizBelul(poz);
            return _cellak[poz.Index];
        }
    }

    /// <summary>Beállítja egy csempe alaptípusát (pl. földút építése/bontása) és dirty-nek jelöli.</summary>
    public void BeallitAlap(CsempePoz poz, CsempeTipus ujTipus)
    {
        EllenorizBelul(poz);
        CsempeAllapot regi = _cellak[poz.Index];
        if (regi.Alap == ujTipus)
        {
            return;
        }

        _cellak[poz.Index] = regi with { Alap = ujTipus };
        JelolDirty(poz);
    }

    /// <summary>Hozzárendel vagy töröl egy szántóföldet a megadott téglalapon.</summary>
    public void BeallitTabla(CsempePoz poz, int szelesseg, int melyseg, TablaId? tablaId)
    {
        for (int j = poz.J; j < poz.J + melyseg; j++)
        {
            for (int i = poz.I; i < poz.I + szelesseg; i++)
            {
                var c = new CsempePoz(i, j);
                EllenorizBelul(c);
                _cellak[c.Index] = _cellak[c.Index] with { Tabla = tablaId };
                JelolDirty(c);
            }
        }
    }

    /// <summary>Hozzárendel vagy töröl egy épületet a megadott téglalapon.</summary>
    public void BeallitEpulet(CsempePoz poz, int szelesseg, int melyseg, EpuletId? epuletId)
    {
        for (int j = poz.J; j < poz.J + melyseg; j++)
        {
            for (int i = poz.I; i < poz.I + szelesseg; i++)
            {
                var c = new CsempePoz(i, j);
                EllenorizBelul(c);
                _cellak[c.Index] = _cellak[c.Index] with { Epulet = epuletId };
                JelolDirty(c);
            }
        }
    }

    /// <summary>
    /// Allokációmentesen feltölti a megadott pufferbe a csempe 8-irányú szomszédait (2.6.2, 2.6.5).
    /// </summary>
    public static int Szomszedok8(CsempePoz kozep, Span<CsempePoz> cel)
    {
        int db = 0;
        foreach ((int di, int dj) in Iranyok8)
        {
            var sz = new CsempePoz(kozep.I + di, kozep.J + dj);
            if (sz.BelulVan && db < cel.Length)
            {
                cel[db++] = sz;
            }
        }

        return db;
    }

    /// <summary>
    /// Allokációmentesen összegyűjti a megadott euklideszi sugáron belüli csempéket (2.6.2, 2.6.5).
    /// </summary>
    public static int Sugarban(CsempePoz kozep, int sugar, Span<CsempePoz> cel)
    {
        int r2 = sugar * sugar;
        int db = 0;
        for (int dj = -sugar; dj <= sugar; dj++)
        {
            for (int di = -sugar; di <= sugar; di++)
            {
                if (di * di + dj * dj > r2)
                {
                    continue;
                }

                var c = new CsempePoz(kozep.I + di, kozep.J + dj);
                if (c.BelulVan && db < cel.Length)
                {
                    cel[db++] = c;
                }
            }
        }

        return db;
    }

    /// <summary>
    /// 8-irányú BFS összefüggőség-vizsgálat két csempe között (pl. út-összeköttetés, 2.6.3).
    /// </summary>
    public bool OsszefuggoE(CsempePoz forras, CsempePoz cel, Func<CsempeAllapot, bool> jarhato)
    {
        ArgumentNullException.ThrowIfNull(jarhato);
        if (!forras.BelulVan || !cel.BelulVan)
        {
            return false;
        }

        if (!jarhato(_cellak[forras.Index]) || !jarhato(_cellak[cel.Index]))
        {
            return false;
        }

        if (forras == cel)
        {
            return true;
        }

        var latott = new bool[_cellak.Length];
        var sor = new Queue<CsempePoz>();
        Span<CsempePoz> szomszedok = stackalloc CsempePoz[8];

        latott[forras.Index] = true;
        sor.Enqueue(forras);

        while (sor.Count > 0)
        {
            CsempePoz akt = sor.Dequeue();
            int db = Szomszedok8(akt, szomszedok);
            for (int i = 0; i < db; i++)
            {
                CsempePoz sz = szomszedok[i];
                if (latott[sz.Index] || !jarhato(_cellak[sz.Index]))
                {
                    continue;
                }

                if (sz == cel)
                {
                    return true;
                }

                latott[sz.Index] = true;
                sor.Enqueue(sz);
            }
        }

        return false;
    }

    /// <summary>Visszaadja és kiüríti a legutóbbi frissítés óta módosult csempék listáját (2.6.4).</summary>
    public CsempePoz[] FlushDirty()
    {
        if (_dirtyLista.Count == 0)
        {
            return [];
        }

        CsempePoz[] eredmeny = _dirtyLista.ToArray();
        foreach (CsempePoz c in _dirtyLista)
        {
            _dirtyJelzo[c.Index] = false;
        }

        _dirtyLista.Clear();
        return eredmeny;
    }

    private void JelolDirty(CsempePoz poz)
    {
        if (!_dirtyJelzo[poz.Index])
        {
            _dirtyJelzo[poz.Index] = true;
            _dirtyLista.Add(poz);
        }
    }

    private static void EllenorizBelul(CsempePoz poz)
    {
        if (!poz.BelulVan)
        {
            throw new ArgumentOutOfRangeException(nameof(poz), $"A csempe ({poz.I}, {poz.J}) a 28×28-as pályán kívül van.");
        }
    }
}
