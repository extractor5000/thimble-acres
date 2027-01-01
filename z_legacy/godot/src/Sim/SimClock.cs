namespace ThimbleAcres.Sim;

/// <summary>
/// Fix 60 Hz-es (1/60 s) időlépéses szimulációs óra sebesség-szorzókkal,
/// spiral-of-death védelemmel és interpolációs Alpha értékkel (PLAN 3.6).
/// </summary>
public sealed class SimClock
{
    /// <summary>Fix szimulációs időlépés (1/60 s = 60 Hz).</summary>
    public const double FixLepes = 1.0 / 60.0;

    /// <summary>Maximális feldolgozható frame-delta (spiral-of-death védelem, 3.6.3).</summary>
    public const double MaxDelta = 0.25;

    private double _akkumulator;

    /// <summary>Aktuális sebesség-szorzó (0, 1, 2, 4).</summary>
    public int Sebesseg { get; private set; } = 1;

    /// <summary>Igaz, ha esemény (pl. róka-támadás) 1x-re korlátozza a sebességet.</summary>
    public bool EsemenyLassitas { get; set; }

    /// <summary>Effektív sebesség-szorzó.</summary>
    public int EffektivSebesseg => EsemenyLassitas && Sebesseg > 1 ? 1 : Sebesseg;

    /// <summary>Interpolációs tényező [0.0, 1.0) a 3D gépek sima megjelenítéséhez (3.6.4).</summary>
    public double Alpha => _akkumulator / FixLepes;

    /// <summary>Beállítja a sebesség-szorzót (0, 1, 2 vagy 4).</summary>
    public void BeallitSebesseg(int szorzo)
    {
        Sebesseg = szorzo switch
        {
            <= 0 => 0,
            1 => 1,
            2 => 2,
            _ => 4
        };
    }

    /// <summary>
    /// Hozzáadja az eltelt valós időt és visszaadja, hány fix szimulációs lépést kell futtatni.
    /// </summary>
    public int Frissit(double valosDelta)
    {
        if (valosDelta <= 0 || EffektivSebesseg == 0)
        {
            return 0;
        }

        double korlatozott = Math.Min(valosDelta, MaxDelta);
        _akkumulator += korlatozott * EffektivSebesseg;

        int lepesek = 0;
        while (_akkumulator >= FixLepes)
        {
            _akkumulator -= FixLepes;
            lepesek++;
        }

        return lepesek;
    }

    /// <summary>Nullázza az akkumulátort.</summary>
    public void Reset() => _akkumulator = 0.0;
}
