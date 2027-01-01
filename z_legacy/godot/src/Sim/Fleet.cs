namespace ThimbleAcres.Sim;

/// <summary>Mezőgazdasági gép aktuális állapota (PLAN 3.1.1, 3.8.5).</summary>
public enum GepAllapot
{
    /// <summary>Parkol, szabad.</summary>
    All,
    /// <summary>Úton a célponthoz.</summary>
    Uton,
    /// <summary>Munkát végez a táblán.</summary>
    Dolgozik,
    /// <summary>Üzemanyag-utántöltésre vár / tankol.</summary>
    Tankol,
    /// <summary>Lerobbant, javításra vár.</summary>
    Lerobbant
}

/// <summary>Munkafeladat típusa prioritás-sorrenddel (PLAN 3.8.1).</summary>
public enum FeladatTipus
{
    /// <summary>Érett termény aratása (legmagasabb prioritás).</summary>
    Aratas = 1,
    /// <summary>Vetés / szántás.</summary>
    Vetes = 2
}

/// <summary>Kiosztható mezőgazdasági feladat.</summary>
public sealed record MunkaFeladat(FeladatTipus Tipus, TablaId TablaId, CsempePoz Cel, bool KeziPrioritas = false);

/// <summary>Egy mezőgazdasági gép (traktor / kombájn) állapota (PLAN 3.1).</summary>
public sealed class Gep
{
    /// <summary>Létrehoz egy új gépet a megadott pozíción.</summary>
    public Gep(GepId id, GepTipus tipus, CsempePoz poz)
    {
        Id = id;
        Tipus = tipus;
        Poz = poz;
        Uzemanyag = 100.0;
        Szint = 1;
    }

    /// <summary>Egyedi azonosító.</summary>
    public GepId Id { get; }

    /// <summary>Gép típusa (Traktor / Kombájn).</summary>
    public GepTipus Tipus { get; }

    /// <summary>Aktuális csempe-pozíció.</summary>
    public CsempePoz Poz { get; internal set; }

    /// <summary>Aktuális állapot.</summary>
    public GepAllapot Allapot { get; internal set; } = GepAllapot.All;

    /// <summary>Üzemanyagszint [0, 100].</summary>
    public double Uzemanyag { get; internal set; }

    /// <summary>Kopás [0, 100] (100-nál lerobban).</summary>
    public double Kopas { get; internal set; }

    /// <summary>Fejlesztési szint (1..3).</summary>
    public int Szint { get; internal set; }

    /// <summary>Aktuális útvonal hátralévő pontjai.</summary>
    public Queue<CsempePoz> Utvonal { get; } = new();

    /// <summary>Aktuális hozzárendelt feladat.</summary>
    public MunkaFeladat? AktivFeladat { get; internal set; }

    /// <summary>Effektív sebesség fejlesztési szinttel (3.1.5).</summary>
    public double EffektiveSebesseg =>
        GameData.Gepek[Tipus].Sebesseg * Math.Pow(GameData.GepFejlesztes.Sebesseg, Szint - 1);

    /// <summary>Effektív üzemanyag-szorzó fejlesztési szinttel.</summary>
    public double EffektiveFogyasztas =>
        GameData.Gepek[Tipus].FogyasztasSzorzo * Math.Pow(GameData.GepFejlesztes.Uzemanyag, Szint - 1);

    /// <summary>Effektív kopás-szorzó fejlesztési szinttel.</summary>
    public double EffektiveKopas =>
        Math.Pow(GameData.GepFejlesztes.Kopas, Szint - 1);
}

/// <summary>
/// Géppark-kezelő és prioritásos munkakiosztó (PLAN 3.1, 3.8).
/// </summary>
public sealed class Fleet
{
    private readonly Pathfinder _utkereso;
    private readonly List<Gep> _gepek = [];
    private int _kovetkezoId = 1;

    /// <summary>Létrehozza a géppark-kezelőt.</summary>
    public Fleet(Pathfinder utkereso)
    {
        ArgumentNullException.ThrowIfNull(utkereso);
        _utkereso = utkereso;
    }

    /// <summary>Az összes gép listája.</summary>
    public IReadOnlyList<Gep> Gepek => _gepek;

    /// <summary>Új gép hozzáadása a parkolóba (tiszteletben tartja a MaxDarab korlátot).</summary>
    public Gep? GepVasarlas(GepTipus tipus, CsempePoz poz)
    {
        int jelenlegi = _gepek.Count(g => g.Tipus == tipus);
        if (jelenlegi >= GameData.Gepek[tipus].MaxDarab)
        {
            return null;
        }

        var gep = new Gep(new GepId(_kovetkezoId++), tipus, poz);
        _gepek.Add(gep);
        return gep;
    }

    /// <summary>Fejleszti a gépet a következő szintre (max. 3. szint, 3.1.5).</summary>
    public static bool Fejlesztes(Gep gep)
    {
        ArgumentNullException.ThrowIfNull(gep);
        if (gep.Szint >= GameData.GepFejlesztes.MaxSzint)
        {
            return false;
        }

        gep.Szint++;
        return true;
    }

    /// <summary>Feltankolja a gépet 100%-ra.</summary>
    public static void Tankolas(Gep gep)
    {
        ArgumentNullException.ThrowIfNull(gep);
        gep.Uzemanyag = 100.0;
        if (gep.Allapot == GepAllapot.Tankol)
        {
            gep.Allapot = gep.Utvonal.Count > 0 ? GepAllapot.Uton : GepAllapot.All;
        }
    }

    /// <summary>Megjavítja a lerobbant gépet.</summary>
    public static void Javitas(Gep gep)
    {
        ArgumentNullException.ThrowIfNull(gep);
        gep.Kopas = 0.0;
        if (gep.Allapot == GepAllapot.Lerobbant)
        {
            gep.Allapot = gep.Utvonal.Count > 0 ? GepAllapot.Uton : GepAllapot.All;
        }
    }

    /// <summary>
    /// Prioritásos munkakiosztás: kézi prioritás, majd aratás > vetés, végül a legközelebbi szabad gép (3.8.1–3.8.2).
    /// </summary>
    public bool FeladatKiosztas(IEnumerable<MunkaFeladat> feladatok)
    {
        ArgumentNullException.ThrowIfNull(feladatok);
        var rendezett = feladatok
            .OrderByDescending(f => f.KeziPrioritas)
            .ThenBy(f => (int)f.Tipus);

        bool kiosztva = false;
        foreach (MunkaFeladat feladat in rendezett)
        {
            GepTipus szukseges = feladat.Tipus == FeladatTipus.Aratas ? GepTipus.Kombajn : GepTipus.Traktor;
            Gep? legjobb = _gepek
                .Where(g => g.Tipus == szukseges && g.Allapot == GepAllapot.All && g.Uzemanyag >= 10.0)
                .OrderBy(g => Math.Abs(g.Poz.I - feladat.Cel.I) + Math.Abs(g.Poz.J - feladat.Cel.J))
                .FirstOrDefault();

            if (legjobb is null)
            {
                continue;
            }

            CsempePoz[] ut = _utkereso.KeresUt(legjobb.Poz, feladat.Cel);
            if (ut.Length == 0)
            {
                continue;
            }

            legjobb.Utvonal.Clear();
            for (int i = 1; i < ut.Length; i++)
            {
                legjobb.Utvonal.Enqueue(ut[i]);
            }

            legjobb.AktivFeladat = feladat;
            legjobb.Allapot = legjobb.Utvonal.Count > 0 ? GepAllapot.Uton : GepAllapot.Dolgozik;
            kiosztva = true;
        }

        return kiosztva;
    }

    /// <summary>Léptet egy gépet egy csempével az útvonalán, fogyasztva az üzemanyagot és növelve a kopást.</summary>
    public static void Lepes(Gep gep, bool utonVan)
    {
        ArgumentNullException.ThrowIfNull(gep);
        if (gep.Allapot != GepAllapot.Uton || gep.Utvonal.Count == 0)
        {
            return;
        }

        gep.Poz = gep.Utvonal.Dequeue();
        double uzemanyag = (utonVan ? 0.5 : 1.4) * gep.EffektiveFogyasztas;
        double kopas = (utonVan ? 0.15 : 0.55) * gep.EffektiveKopas;

        gep.Uzemanyag = Math.Max(0.0, gep.Uzemanyag - uzemanyag);
        gep.Kopas = Math.Min(100.0, gep.Kopas + kopas);

        if (gep.Kopas >= 100.0)
        {
            gep.Allapot = GepAllapot.Lerobbant;
        }
        else if (gep.Uzemanyag <= 0.0)
        {
            gep.Allapot = GepAllapot.Tankol;
        }
        else if (gep.Utvonal.Count == 0)
        {
            gep.Allapot = GepAllapot.Dolgozik;
        }
    }
}
