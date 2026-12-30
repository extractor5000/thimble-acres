namespace ThimbleAcres.Sim;

/// <summary>Erősen típusos csempe-koordináta a 28×28-as rácson (PLAN 2.5.1).</summary>
public readonly record struct CsempePoz(int I, int J)
{
    /// <summary>Igaz, ha a koordináta a 28×28-as pályán belül van.</summary>
    public bool BelulVan => I >= 0 && J >= 0 && I < FarmMap.Meret && J < FarmMap.Meret;

    /// <summary>Lineáris tömbindex a rácson.</summary>
    public int Index => J * FarmMap.Meret + I;

    /// <summary>A csempe közepének világkoordinátája.</summary>
    public VilagPoz VilagKozepe => new(I - FarmMap.Fel + 0.5, J - FarmMap.Fel + 0.5);
}

/// <summary>Erősen típusos 2D világkoordináta (X, Z) a maketten.</summary>
public readonly record struct VilagPoz(double X, double Z)
{
    /// <summary>A világkoordinátához tartozó csempe.</summary>
    public CsempePoz Csempere => new((int)Math.Floor(X + FarmMap.Fel), (int)Math.Floor(Z + FarmMap.Fel));
}

/// <summary>Az 5 választható tájtípus.</summary>
public enum TajTipus
{
    /// <summary>Patakpart (alapértelmezett).</summary>
    Patak = 0,
    /// <summary>Homokhátság.</summary>
    Homok = 1,
    /// <summary>Dombvidék.</summary>
    Domb = 2,
    /// <summary>Ártér.</summary>
    Arter = 3,
    /// <summary>Erdőszél.</summary>
    Erdo = 4
}

/// <summary>Alap terepcsempe-típusok.</summary>
public enum CsempeTipus
{
    /// <summary>Szabad és sík.</summary>
    Szabad = 0,
    /// <summary>Víz (patak vagy tó).</summary>
    Viz = 1,
    /// <summary>Dombos, nem beépíthető.</summary>
    Domb = 2,
    /// <summary>Földút.</summary>
    Ut = 3
}

/// <summary>Tájtípus gazdasági és domborzati szorzói.</summary>
public sealed record TajAdat(
    TajTipus Tipus,
    double Domb,
    double PatakSzelesseg,
    double ToMeret,
    double Fak,
    double Parolgas,
    int TalajMod,
    double TablaAr,
    double Roka,
    double Mez,
    int Kapas,
    double ViharKockazat);

/// <summary>Halastó / patak-kiszélesedés adatai.</summary>
public readonly record struct ToAdat(double X, double Z, double Sugar);

/// <summary>Gyaloghíd adatai a patak felett.</summary>
public readonly record struct HidAdat(double X, double Z, double Szog, double Hossz, double Szelesseg);

/// <summary>Hídfő adatai.</summary>
public readonly record struct HidfoAdat(double X, double Z, double Magassag, double VizTav);

/// <summary>Vízmező lekérdezés eredménye (W &lt; 0 esetén vízben vagyunk).</summary>
public readonly record struct VizMezoAdat(double W, double Tavolsag, int Oldal);

/// <summary>Induló elrendezés koordinátái.</summary>
public sealed record InduloElrendezes(
    int[] ErettTabla,
    int[] UresTabla,
    CsempePoz Tyuk,
    CsempePoz Silo,
    CsempePoz Bala,
    CsempePoz Viragos);

/// <summary>
/// Determinisztikus 28×28-as térképgenerátor 1:1 paritással a reference/js/map.js képleteivel (PLAN 2.2).
/// </summary>
public sealed class FarmMap
{
    /// <summary>Csempék száma egy oldalon (28).</summary>
    public const int Meret = 28;

    /// <summary>Pálya fele világkoordinátában (14).</summary>
    public const int Fel = Meret / 2;

    /// <summary>Vízszint Y koordinátája.</summary>
    public const double VizSzint = -0.2;

    /// <summary>Főút sora.</summary>
    public const int UtSor = 15;

    /// <summary>Főút vége.</summary>
    public const int UtVeg = 13;

    /// <summary>Gépek parkolója (J).</summary>
    public const int ParkJ = 14;

    /// <summary>Gépek parkolója (I).</summary>
    public const int ParkI = 16;

    /// <summary>Az 5 tájtípus adatai.</summary>
    public static readonly IReadOnlyDictionary<TajTipus, TajAdat> Tajak = new Dictionary<TajTipus, TajAdat>
    {
        [TajTipus.Patak] = new(TajTipus.Patak, 1.0, 1.0, 1.0, 1.0, 1.0, 0, 1.0, 1.0, 1.0, 0, 1.0),
        [TajTipus.Homok] = new(TajTipus.Homok, 0.35, 0.72, 0.72, 0.6, 1.25, -8, 0.65, 1.0, 1.0, 0, 0.85),
        [TajTipus.Domb] = new(TajTipus.Domb, 1.5, 0.9, 0.85, 1.2, 1.0, 10, 1.25, 1.0, 1.1, 0, 1.0),
        [TajTipus.Arter] = new(TajTipus.Arter, 0.45, 1.35, 1.4, 0.8, 0.75, 5, 1.0, 1.0, 1.0, 2, 1.3),
        [TajTipus.Erdo] = new(TajTipus.Erdo, 0.9, 0.85, 0.8, 2.6, 0.9, 0, 0.85, 1.6, 1.35, 0, 0.9),
    };

    private static readonly (double[][] Ctrl, double[] Pond)[] Medrek =
    [
        ([ [-1.4, -17], [-2.5, -14.4], [-4.2, -10.6], [-7.4, -7.8], [-10.0, -4.4], [-10.3, -0.6], [-14.4, 2.4], [-17, 3.6] ], [-9.6, -1.5, 2.15]),
        ([ [-6, -17], [-6.4, -14.4], [-7.6, -11.4], [-9.4, -8.6], [-10.8, -5.6], [-10.9, -2.2], [-14.4, 0.4], [-17, 1] ], [-10.4, -3.4, 2.2]),
        ([ [1.5, -17], [0.8, -14.4], [-0.6, -11.6], [-3.6, -9.6], [-7.2, -8.8], [-10.8, -7.2], [-14.4, -6.2], [-17, -6] ], [-3.6, -9.4, 2.0]),
        ([ [17, -6.6], [14.4, -6.8], [11.6, -7.6], [9.2, -8.8], [6.4, -9.6], [4.2, -11.6], [3.4, -14.4], [3, -17] ], [8.4, -8.8, 2.1]),
    ];

    private static readonly InduloElrendezes[] Elrendezesek =
    [
        new([14, 18, 6, 4], [7, 18, 5, 5], new(7, 12), new(22, 12), new(21, 13), new(14, 11)),
        new([7, 18, 5, 4], [14, 18, 5, 6], new(17, 8), new(22, 12), new(21, 13), new(10, 12)),
        new([14, 19, 7, 3], [5, 19, 7, 4], new(7, 12), new(16, 9), new(18, 10), new(14, 12)),
        new([8, 18, 4, 5], [15, 17, 6, 4], new(22, 9), new(8, 13), new(10, 14), new(10, 11)),
    ];

    private static readonly int[][] TartottTeruletek =
    [
        [11, 11, 14, 14],
        [16, 12, 21, 14],
        [11, 14, 13, 16],
        [13, 14, 28, 17],
    ];

    private readonly List<VilagPoz> _patak = [];
    private double _patakFelSzelesseg = 0.78;
    private double _nw = 1.0, _ne = 1.0, _se = 1.0, _sw;

    /// <summary>Létrehoz és legenerál egy determinisztikus térképet.</summary>
    public FarmMap(int seed = 0, TajTipus? taj = null)
    {
        General(seed, taj);
    }

    /// <summary>A térkép magja (nemnegatív).</summary>
    public int Seed { get; private set; }

    /// <summary>A kiválasztott tájtípus.</summary>
    public TajTipus Taj { get; private set; }

    /// <summary>A patakmeder indexe (0..3).</summary>
    public int MederIndex { get; private set; }

    /// <summary>Induló elrendezés.</summary>
    public InduloElrendezes Indulo { get; private set; } = Elrendezesek[0];

    /// <summary>A patak pontsorozata.</summary>
    public IReadOnlyList<VilagPoz> Patak => _patak;

    /// <summary>A halastó adatai.</summary>
    public ToAdat To { get; private set; }

    /// <summary>A gyaloghíd adatai.</summary>
    public HidAdat Hid { get; private set; } = new(0, 0, 0, 2.5, 0.62);

    /// <summary>Determinisztikus 32-bites keverő (1:1 a JS mix függvénnyel).</summary>
    public static uint Mix(int a, int b)
    {
        unchecked
        {
            uint h = (uint)(a ^ (int)0x9e3779b9u) * 0x85ebca6bu ^ (uint)(b + 0x165667b1) * 0xc2b2ae35u;
            h = (h ^ (h >> 15)) * 0x2c1b3c6du;
            h = (h ^ (h >> 12)) * 0x297a2d39u;
            return h ^ (h >> 15);
        }
    }

    /// <summary>Seed alapján alapértelmezett tájtípus.</summary>
    public static TajTipus TajSeedbol(int seed)
    {
        int s = SafeAbs(seed);
        return s == 0 ? TajTipus.Patak : (TajTipus)(Mix(s, 3) % 5u);
    }

    /// <summary>2D determinisztikus hash [0, 1).</summary>
    public static double Hash(double x, double y)
    {
        double s = Math.Sin(x * 127.1 + y * 311.7) * 43758.5453;
        return s - Math.Floor(s);
    }

    /// <summary>2D simított érték-zaj [0, 1).</summary>
    public static double Noise(double x, double y)
    {
        double ix = Math.Floor(x), iy = Math.Floor(y);
        double fx = x - ix, fy = y - iy;
        double u = fx * fx * (3 - 2 * fx);
        double v = fy * fy * (3 - 2 * fy);
        return Lerp(
            Lerp(Hash(ix, iy), Hash(ix + 1, iy), u),
            Lerp(Hash(ix, iy + 1), Hash(ix + 1, iy + 1), u),
            v);
    }

    /// <summary>Újragenerálja a térképet a megadott seeddel és tájtípussal.</summary>
    public void General(int seed = 0, TajTipus? taj = null)
    {
        int s = SafeAbs(seed);
        TajTipus t = taj ?? TajSeedbol(s);

        for (int turn = 0; turn < 90; turn++)
        {
            if (Alakit(s, t, turn) && (s == 0 || JoTerkep()))
            {
                return;
            }
        }

        Alakit(0, t, 0);
    }

    /// <summary>Vízmező lekérdezés adott világkoordinátán (W &lt; 0: víz).</summary>
    public VizMezoAdat VizMezo(double x, double z)
    {
        (double d, int oldal) = PatakTavolsag(x, z);
        double wob = (Noise(x * 0.9 + 7, z * 0.9) - 0.5) * 0.5;
        double pond = Math.Sqrt((x - To.X) * 0.92 * ((x - To.X) * 0.92) + (z - To.Z) * (z - To.Z)) - To.Sugar + wob;
        double w = Math.Min(d - _patakFelSzelesseg + wob * 0.6, pond);
        return new VizMezoAdat(w, d, oldal);
    }

    /// <summary>Terepmagasság adott világkoordinátán.</summary>
    public double Magassag(double x, double z)
    {
        VizMezoAdat f = VizMezo(x, z);
        double h = 0;
        if (f.Oldal > 0)
        {
            double n = Noise(x * 0.22 + 3, z * 0.22 + 9);
            h += Smooth(0.9, 8.5, f.Tavolsag) * (1.7 + n * 1.5) * _nw
                 + Smooth(0.9, 3, f.Tavolsag) * Noise(x * 0.8, z * 0.8) * 0.18;
        }

        double ne = Math.Sqrt((x - 15) * (x - 15) + (z + 15) * (z + 15));
        double se = Math.Sqrt((x - 15.5) * (x - 15.5) + (z - 15.5) * (z - 15.5));
        h += Smooth(8, 0.5, ne) * 2.1 * _ne + Smooth(5.2, 0.5, se) * 1.15 * _se;
        if (_sw > 0)
        {
            double sw = Math.Sqrt((x + 15.5) * (x + 15.5) + (z - 15.8) * (z - 15.8));
            h += Smooth(5, 0.5, sw) * _sw;
        }

        return Lerp(h, -0.72, Smooth(0.42, -0.75, f.W));
    }

    /// <summary>A gyaloghíd magassága adott ponton, vagy null ha nem a hídon vagyunk.</summary>
    public double? HidMagassag(double x, double z)
    {
        double dx = x - Hid.X, dz = z - Hid.Z;
        double c = Math.Cos(Hid.Szog), s = Math.Sin(Hid.Szog);
        double along = -dx * s + dz * c;
        double across = dx * c + dz * s;
        if (Math.Abs(along) > Hid.Hossz / 2 + 0.15 || Math.Abs(across) > Hid.Szelesseg / 2 + 0.05)
        {
            return null;
        }

        double t = along / (Hid.Hossz / 2);
        return 0.12 + 0.24 * (1 - t * t);
    }

    /// <summary>A két hídfő pozíciója, magassága és víztávolsága.</summary>
    public (HidfoAdat A, HidfoAdat B) Hidfok()
    {
        HidfoAdat Calc(int sign)
        {
            double d = sign * (Hid.Hossz / 2 + 0.1);
            double x = Hid.X - Math.Sin(Hid.Szog) * d;
            double z = Hid.Z + Math.Cos(Hid.Szog) * d;
            return new HidfoAdat(x, z, Magassag(x, z), VizMezo(x, z).W);
        }

        return (Calc(-1), Calc(1));
    }

    /// <summary>Kiszámolja a 28×28-as alap csemperácsot.</summary>
    public CsempeTipus[] AlapRacs()
    {
        var g = new CsempeTipus[Meret * Meret];
        for (int j = 0; j < Meret; j++)
        {
            for (int i = 0; i < Meret; i++)
            {
                double lo = 9, hi = -9;
                for (int a = 0; a <= 2; a++)
                {
                    for (int b = 0; b <= 2; b++)
                    {
                        double h = Magassag(i - Fel + a / 2.0, j - Fel + b / 2.0);
                        if (h < lo) lo = h;
                        if (h > hi) hi = h;
                    }
                }

                int idx = j * Meret + i;
                if (lo < -0.03) g[idx] = CsempeTipus.Viz;
                else if (hi > 0.06) g[idx] = CsempeTipus.Domb;
            }
        }

        for (int i = UtVeg; i < Meret; i++) g[UtSor * Meret + i] = CsempeTipus.Ut;
        for (int j = ParkJ; j <= UtSor + 1; j++)
        {
            for (int i = UtVeg; i < ParkI; i++) g[j * Meret + i] = CsempeTipus.Ut;
        }

        for (int i = ParkI; i < ParkI + 5; i++) g[ParkJ * Meret + i] = CsempeTipus.Ut;
        return g;
    }

    private bool Alakit(int seed, TajTipus taj, int turn)
    {
        double R(int n) => Mix(unchecked(seed + turn * 7919), n) / 4294967296.0;
        TajAdat t = Tajak[taj];
        bool orig = seed == 0;

        Seed = seed;
        Taj = taj;
        Indulo = Elrendezesek[orig ? 0 : (int)(Mix(seed, 4) % (uint)Elrendezesek.Length)];
        MederIndex = orig ? 0 : (int)(Mix(seed, 2) % (uint)Medrek.Length);

        var (ctrl, pond) = Medrek[MederIndex];
        var c = new VilagPoz[ctrl.Length];
        for (int i = 0; i < ctrl.Length; i++)
        {
            double x = ctrl[i][0], z = ctrl[i][1];
            if (!orig && i >= 2 && i <= 5)
            {
                x += (R(10 + i) - 0.5) * 1.3;
                z += (R(20 + i) - 0.5) * 1.1;
            }

            c[i] = new VilagPoz(x, z);
        }

        _patakFelSzelesseg = 0.78 * t.PatakSzelesseg;
        _patak.Clear();
        for (int k = 1; k < c.Length - 2; k++)
        {
            VilagPoz p0 = c[k - 1], p1 = c[k], p2 = c[k + 1], p3 = c[k + 2];
            for (int s = 0; s < 10; s++)
            {
                double u = s / 10.0, u2 = u * u, u3 = u2 * u;
                double px = 0.5 * ((2 * p1.X) + (-p0.X + p2.X) * u + (2 * p0.X - 5 * p1.X + 4 * p2.X - p3.X) * u2 + (-p0.X + 3 * p1.X - 3 * p2.X + p3.X) * u3);
                double pz = 0.5 * ((2 * p1.Z) + (-p0.Z + p2.Z) * u + (2 * p0.Z - 5 * p1.Z + 4 * p2.Z - p3.Z) * u2 + (-p0.Z + 3 * p1.Z - 3 * p2.Z + p3.Z) * u3);
                _patak.Add(new VilagPoz(px, pz));
            }
        }

        _patak.Add(c[^2]);

        double sugar = pond[2] * t.ToMeret;
        double inShift = orig ? 0 : Math.Max(0, sugar - pond[2]);
        double xMul = MederIndex == 2 ? 0 : MederIndex == 3 ? -0.6 : 0.9;
        To = new ToAdat(
            pond[0] + (orig ? 0 : (R(30) - 0.5) * 0.7) - inShift * xMul,
            pond[1] + (orig ? 0 : (R(31) - 0.5) * 0.7) - inShift * 0.7,
            sugar);

        if (orig)
        {
            _nw = 1; _ne = 1; _se = 1; _sw = 0;
            AllitHid(19);
            return true;
        }

        _nw = t.Domb * (0.75 + R(40) * 0.5);
        _ne = t.Domb * (MederIndex == 3 ? 0.35 : 0.35 + R(41) * 1.1);
        _se = t.Domb * (0.1 + R(42) * 1.2);
        _sw = R(43) < 0.5 ? 0 : t.Domb * (0.4 + R(44) * 0.9);

        int bestK = -1;
        double bestScore = double.MaxValue;
        for (int k = 6; k < 44; k++)
        {
            AllitHid(k);
            (HidfoAdat a, HidfoAdat b) = Hidfok();
            double distHome = Math.Sqrt((Hid.X + 10) * (Hid.X + 10) + (Hid.Z + 11) * (Hid.Z + 11));
            if (distHome < 2.6 ||
                a.VizTav < 0.28 || b.VizTav < 0.28 ||
                Math.Abs(a.X) > 12.4 || Math.Abs(a.Z) > 12.4 ||
                Math.Abs(b.X) > 12.4 || Math.Abs(b.Z) > 12.4 ||
                a.Magassag > 0.75 || b.Magassag > 0.75 ||
                VizMezo(Hid.X, Hid.Z).W < -1.1)
            {
                continue;
            }

            double score = Math.Abs(a.Magassag - b.Magassag) * 6 + Math.Sqrt(Hid.X * Hid.X + Hid.Z * Hid.Z) * 0.2;
            if (score < bestScore)
            {
                bestScore = score;
                bestK = k;
            }
        }

        if (bestK < 0)
        {
            return false;
        }

        AllitHid(bestK);
        return true;
    }

    private void AllitHid(int k)
    {
        VilagPoz a = _patak[k], b = _patak[k + 1];
        Hid = new HidAdat(a.X, a.Z, Math.Atan2(b.Z - a.Z, b.X - a.X), 2.5, 0.62);
    }

    private bool JoTerkep()
    {
        CsempeTipus[] g = AlapRacs();
        int[][] boxes =
        [
            .. TartottTeruletek,
            [Indulo.ErettTabla[0], Indulo.ErettTabla[1], Indulo.ErettTabla[0] + Indulo.ErettTabla[2], Indulo.ErettTabla[1] + Indulo.ErettTabla[3]],
            [Indulo.UresTabla[0], Indulo.UresTabla[1], Indulo.UresTabla[0] + Indulo.UresTabla[2], Indulo.UresTabla[1] + Indulo.UresTabla[3]],
            [Indulo.Tyuk.I, Indulo.Tyuk.J, Indulo.Tyuk.I + 3, Indulo.Tyuk.J + 3],
            [Indulo.Silo.I, Indulo.Silo.J, Indulo.Silo.I + 2, Indulo.Silo.J + 2],
            [Indulo.Bala.I, Indulo.Bala.J, Indulo.Bala.I + 1, Indulo.Bala.J + 1],
            [Indulo.Viragos.I, Indulo.Viragos.J, Indulo.Viragos.I + 1, Indulo.Viragos.J + 1],
        ];

        foreach (int[] box in boxes)
        {
            for (int j = box[1]; j < box[3]; j++)
            {
                for (int i = box[0]; i < box[2]; i++)
                {
                    CsempeTipus c = g[j * Meret + i];
                    if (c is CsempeTipus.Viz or CsempeTipus.Domb)
                    {
                        return false;
                    }
                }
            }
        }

        ReadOnlySpan<(double X, double Z)> csatlakozasok = [(13.8, -3.2), (13.8, 6.5), (-13.8, 8.6)];
        foreach ((double x, double z) in csatlakozasok)
        {
            double h = Magassag(x, z);
            if (h < -0.05 || h > 0.5)
            {
                return false;
            }
        }

        int szabad = 0;
        foreach (CsempeTipus c in g)
        {
            if (c == CsempeTipus.Szabad) szabad++;
        }

        return szabad > 430;
    }

    private (double Tavolsag, int Oldal) PatakTavolsag(double x, double z)
    {
        double best = 1e9;
        int oldal = 1;
        for (int i = 0; i < _patak.Count - 1; i++)
        {
            VilagPoz a = _patak[i], b = _patak[i + 1];
            double dx = b.X - a.X, dz = b.Z - a.Z;
            double lenSq = dx * dx + dz * dz;
            double t = Math.Clamp(((x - a.X) * dx + (z - a.Z) * dz) / lenSq, 0, 1);
            double ex = x - a.X - dx * t;
            double ez = z - a.Z - dz * t;
            double d = Math.Sqrt(ex * ex + ez * ez);
            if (d < best)
            {
                best = d;
                oldal = dx * (z - a.Z) - dz * (x - a.X) > 0 ? 1 : -1;
            }
        }

        return (best, oldal);
    }

    private static int SafeAbs(int seed) => seed == int.MinValue ? int.MaxValue : Math.Abs(seed);
    private static double Lerp(double a, double b, double t) => a + (b - a) * t;
    private static double Smooth(double a, double b, double v)
    {
        double t = Math.Clamp((v - a) / (b - a), 0, 1);
        return t * t * (3 - 2 * t);
    }
}
