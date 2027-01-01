namespace ThimbleAcres.Sim;

/// <summary>
/// 8-irányú súlyozott A* útvonaltervező útvonal-gyorsítótárral és újrafelhasznált prioritási sorral (PLAN 3.5).
/// Földút: 1.0, szabad/szántó: 3.5, átlós lépés: √2 szorzó, víz/domb/épület: tiltott.
/// </summary>
public sealed class Pathfinder
{
    private const double AtlosSzorzo = 1.4142135623730951;
    private readonly SpatialGrid _racs;
    private readonly Dictionary<(CsempePoz, CsempePoz), CsempePoz[]> _cache = [];
    private readonly SimplePriorityQueue<CsempePoz, double> _nyitott = new();
    private readonly double[] _gKoltseg = new double[FarmMap.Meret * FarmMap.Meret];
    private readonly int[] _szulo = new int[FarmMap.Meret * FarmMap.Meret];
    private readonly bool[] _zart = new bool[FarmMap.Meret * FarmMap.Meret];

    /// <summary>Létrehozza az A* útvonaltervezőt a megadott térbeli rácsra.</summary>
    public Pathfinder(SpatialGrid racs)
    {
        Guard.NotNull(racs);
        _racs = racs;
    }

    /// <summary>Érvényteleníti az útvonal-gyorsítótárat (pl. építés/bontás után — 3.5.2).</summary>
    public void CacheTorles() => _cache.Clear();

    /// <summary>
    /// Megkeresi a legkisebb költségű 8-irányú útvonalat <paramref name="forras"/> és <paramref name="cel"/> között.
    /// Üres tömböt ad vissza, ha a célpont elérhetetlen (3.5.4).
    /// </summary>
    public CsempePoz[] KeresUt(CsempePoz forras, CsempePoz cel)
    {
        if (!forras.BelulVan || !cel.BelulVan)
        {
            return [];
        }

        if (forras == cel)
        {
            return [forras];
        }

        if (_cache.TryGetValue((forras, cel), out CsempePoz[]? tarolt))
        {
            return tarolt;
        }

        if (!JarhatoE(_racs[cel]))
        {
            return [];
        }

        Array.Fill(_gKoltseg, double.PositiveInfinity);
        Array.Fill(_szulo, -1);
        Array.Clear(_zart, 0, _zart.Length);
        _nyitott.Clear();

        _gKoltseg[forras.Index] = 0.0;
        _nyitott.Enqueue(forras, Heurisztika(forras, cel));

        Span<CsempePoz> szomszedok = stackalloc CsempePoz[8];

        while (_nyitott.Count > 0)
        {
            CsempePoz akt = _nyitott.Dequeue();
            if (_zart[akt.Index])
            {
                continue;
            }

            if (akt == cel)
            {
                CsempePoz[] ut = Visszafejt(forras, cel);
                _cache[(forras, cel)] = ut;
                return ut;
            }

            _zart[akt.Index] = true;
            int db = SpatialGrid.Szomszedok8(akt, szomszedok);

            for (int i = 0; i < db; i++)
            {
                CsempePoz sz = szomszedok[i];
                if (_zart[sz.Index] || !JarhatoE(_racs[sz]))
                {
                    continue;
                }

                bool atlos = akt.I != sz.I && akt.J != sz.J;
                double lepesKoltseg = CsempeKoltseg(_racs[sz]) * (atlos ? AtlosSzorzo : 1.0);
                double ujG = _gKoltseg[akt.Index] + lepesKoltseg;

                if (ujG < _gKoltseg[sz.Index])
                {
                    _gKoltseg[sz.Index] = ujG;
                    _szulo[sz.Index] = akt.Index;
                    _nyitott.Enqueue(sz, ujG + Heurisztika(sz, cel));
                }
            }
        }

        return [];
    }

    private CsempePoz[] Visszafejt(CsempePoz forras, CsempePoz cel)
    {
        var lista = new List<CsempePoz>();
        int aktIdx = cel.Index;
        while (aktIdx != -1)
        {
            int i = aktIdx % FarmMap.Meret;
            int j = aktIdx / FarmMap.Meret;
            lista.Add(new CsempePoz(i, j));
            if (aktIdx == forras.Index)
            {
                break;
            }

            aktIdx = _szulo[aktIdx];
        }

        lista.Reverse();
        return lista.ToArray();
    }

    private static bool JarhatoE(CsempeAllapot c) =>
        c.Alap is not CsempeTipus.Viz and not CsempeTipus.Domb && c.Epulet is null;

    private static double CsempeKoltseg(CsempeAllapot c) =>
        c.Alap == CsempeTipus.Ut ? 1.0 : 3.5;

    private static double Heurisztika(CsempePoz a, CsempePoz b)
    {
        int dx = Math.Abs(a.I - b.I);
        int dy = Math.Abs(a.J - b.J);
        return Math.Max(dx, dy) + (AtlosSzorzo - 1.0) * Math.Min(dx, dy);
    }
}
