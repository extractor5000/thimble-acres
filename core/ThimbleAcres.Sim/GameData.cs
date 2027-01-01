namespace ThimbleAcres.Sim;

/// <summary>Évszakok (0: Tavasz, 1: Nyár, 2: Ősz, 3: Tél).</summary>
public enum Evszak
{
    /// <summary>Tavasz (0).</summary>
    Tavasz = 0,

    /// <summary>Nyár (1).</summary>
    Nyar = 1,

    /// <summary>Ősz (2).</summary>
    Osz = 2,

    /// <summary>Tél (3).</summary>
    Tel = 3
}

/// <summary>Időjárás-típusok.</summary>
public enum IdojarasTipus
{
    /// <summary>Napos idő.</summary>
    Napos,

    /// <summary>Felhős idő.</summary>
    Felhos,

    /// <summary>Esős idő.</summary>
    Eso,

    /// <summary>Vihar.</summary>
    Vihar,

    /// <summary>Hőség.</summary>
    Hoseg,

    /// <summary>Hóesés.</summary>
    Ho,

    /// <summary>Jégeső.</summary>
    Jeg
}

/// <summary>Nehézségi szintek.</summary>
public enum NehezsegTipus
{
    /// <summary>Könnyű nehézség.</summary>
    Konnyu,

    /// <summary>Közepes nehézség.</summary>
    Kozepes,

    /// <summary>Nehéz nehézség.</summary>
    Nehez
}

/// <summary>Összes kereskedhető áru (növények, állati termékek, feldolgozott áruk).</summary>
public enum AruTipus
{
    /// <summary>Búza.</summary>
    Buza,
    /// <summary>Kukorica.</summary>
    Kukorica,
    /// <summary>Napraforgó.</summary>
    Napraforgo,
    /// <summary>Krumpli.</summary>
    Krumpli,
    /// <summary>Tök.</summary>
    Tok,
    /// <summary>Paprika.</summary>
    Paprika,
    /// <summary>Levendula.</summary>
    Levendula,
    /// <summary>Lucerna.</summary>
    Lucerna,
    /// <summary>Zab.</summary>
    Zab,
    /// <summary>Tojás.</summary>
    Tojas,
    /// <summary>Tej.</summary>
    Tej,
    /// <summary>Gyapjú.</summary>
    Gyapju,
    /// <summary>Méz.</summary>
    Mez,
    /// <summary>Liszt.</summary>
    Liszt,
    /// <summary>Kenyér.</summary>
    Kenyer,
    /// <summary>Őrölt paprika.</summary>
    Orolt,
    /// <summary>Sajt.</summary>
    Sajt,
    /// <summary>Szőlő.</summary>
    Szolo,
    /// <summary>Bor.</summary>
    Bor,
    /// <summary>Rönkfa.</summary>
    Ronk,
    /// <summary>Hal.</summary>
    Hal
}

/// <summary>Építhető épületek és dekorációk.</summary>
public enum EpuletTipus
{
    /// <summary>Tyúkól.</summary>
    Tyuk,
    /// <summary>Juhakol.</summary>
    Juh,
    /// <summary>Tehénistálló.</summary>
    Tehen,
    /// <summary>Méhes.</summary>
    Mehes,
    /// <summary>Siló.</summary>
    Silo,
    /// <summary>Szélkút.</summary>
    Szelkut,
    /// <summary>Őrlő / malomüzem.</summary>
    Orlo,
    /// <summary>Kemence / pékség.</summary>
    Kemence,
    /// <summary>Sajtüzem.</summary>
    Sajt,
    /// <summary>Díszfa.</summary>
    Fa,
    /// <summary>Gólyafészek.</summary>
    Golya,
    /// <summary>Szénabála.</summary>
    Bala,
    /// <summary>Virágoskert.</summary>
    Viragos
}

/// <summary>Előre elhelyezett, nem bontható alapépületek.</summary>
public enum FixEpuletTipus
{
    /// <summary>Tanyaház.</summary>
    Haz,
    /// <summary>Gépszín.</summary>
    Gepszin,
    /// <summary>Gémeskút.</summary>
    Gemes,
    /// <summary>Szélmalom.</summary>
    Malom
}

/// <summary>Mezőgazdasági géptípusok.</summary>
public enum GepTipus
{
    /// <summary>Traktor (vetés / szántás).</summary>
    Traktor,
    /// <summary>Kombájn (aratás).</summary>
    Kombajn
}

/// <summary>Különálló megvásárolható makettdarabok.</summary>
public enum DarabTipus
{
    /// <summary>Szőlőhegy.</summary>
    Szolo,
    /// <summary>Erdő.</summary>
    Erdo,
    /// <summary>Halastó.</summary>
    To
}

/// <summary>Szomszéd karakterek.</summary>
public enum SzomszedTipus
{
    /// <summary>Juli néni.</summary>
    Juli,
    /// <summary>Pista bácsi.</summary>
    Pista,
    /// <summary>Erzsi.</summary>
    Erzsi,
    /// <summary>Bence.</summary>
    Bence
}

/// <summary>Növény definíció (1:1 a reference/js/data.js CROPS táblával).</summary>
public sealed record NovenyAdat(
    AruTipus Tipus,
    Money VetomagAr,
    int Napok,
    int Hozam,
    Money AlapAr,
    double Vizigeny,
    IReadOnlyList<Evszak> Vetheto,
    IReadOnlyList<double> Novekedes,
    string Csalad,
    int TalajKimerites,
    int PiacMelyseg,
    string Szin,
    bool Fagyturo = false,
    bool MehBeporzas = false,
    double Ujrasarjas = 0.0,
    int VagasokSzama = 1);

/// <summary>Állati vagy feldolgozott áru definíció.</summary>
public sealed record AruAdat(AruTipus Tipus, Money AlapAr, string Szin, int PiacMelyseg);

/// <summary>Feldolgozó üzem receptje.</summary>
public sealed record ReceptAdat(AruTipus Kimenet, IReadOnlyDictionary<AruTipus, double> Bemenet, double KimenetMennyiseg);

/// <summary>Épület definíció (1:1 a BUILDINGS táblával).</summary>
public sealed record EpuletAdat(
    EpuletTipus Tipus,
    int Szelesseg,
    int Melyseg,
    Money Ar,
    int EpitesNapok,
    Money NapiFenntartas,
    string? AllatTipus = null,
    int AllatSzam = 0,
    IReadOnlyDictionary<AruTipus, double>? NapiTermeles = null,
    double NapiTakarmany = 0.0,
    int Hatotav = 0,
    bool Meh = false,
    int RaktarKapacitas = 0,
    bool Szivattyu = false,
    int Fejezet = 1,
    IReadOnlyList<ReceptAdat>? Receptek = null,
    bool Dekoracio = false);

/// <summary>Előre elhelyezett épület mérete.</summary>
public readonly record struct FixEpuletAdat(FixEpuletTipus Tipus, int Szelesseg, int Melyseg);

/// <summary>Mezőgazdasági gép definíció (1:1 a MACHINES táblával).</summary>
public sealed record GepAdat(
    GepTipus Tipus,
    Money Ar,
    int MaxDarab,
    Money NapiFenntartas,
    double Sebesseg,
    string Feladat,
    double FogyasztasSzorzo,
    Money SzervizAr);

/// <summary>Nehézségi szint definíció (1:1 a DIFF táblával).</summary>
public sealed record NehezsegAdat(
    NehezsegTipus Tipus,
    Money InduloPenz,
    double KoltsegSzorzo,
    double ArSzorzo,
    double ViharKockazat,
    double LerobbanasSzorzo,
    IReadOnlyList<EpuletTipus> InduloEpuletek);

/// <summary>Időjárás párolgási és csapadék adatai.</summary>
public readonly record struct IdojarasAdat(IdojarasTipus Tipus, double Parolgas, double Csapadek);

/// <summary>Szomszéd egy kérése.</summary>
public sealed record SzomszedKeres(int Fejezet, AruTipus? Aru, string? Tevekenyseg, int Mennyiseg);

/// <summary>Fejezet-cél metaadatai.</summary>
public sealed record CelAdat(string Azonosito, int Fejezet, Money Jutalom, bool UjKeres = false);

/// <summary>Erdő-gazdálkodási mód.</summary>
public readonly record struct ErdoModAdat(double RonkNapi, double NovekedesNapi);

/// <summary>
/// A játék összes hangolható konstansa és adattáblája 1:1 paritással a reference/js/data.js fájllal.
/// </summary>
public static class GameData
{
    /// <summary>Egy játéknap másodpercben, 1x sebességnél.</summary>
    public const double NapMasodperc = 8.0;

    /// <summary>Egy évszak hossza napokban.</summary>
    public const int EvszakNapok = 12;

    /// <summary>Naponta a piaci telítettség ekkora része múlik el.</summary>
    public const double TelitettsegCsokkenes = 0.1;

    /// <summary>Naponta ennyi csempe földút készül el.</summary>
    public const int UtEpitesNaponta = 12;

    /// <summary>Szántóföld minimális oldalhossza.</summary>
    public const int TablaMin = 2;

    /// <summary>Szántóföld maximális oldalhossza.</summary>
    public const int TablaMax = 9;

    /// <summary>Alap raktárkapacitás siló nélkül.</summary>
    public const int AlapRaktar = 300;

    /// <summary>Fejezetek száma.</summary>
    public const int FejezetekSzama = 7;

    /// <summary>Szomszéd barátság-szintje, ahonnan segít.</summary>
    public const int BaratSzint = 3;

    /// <summary>Növények adattáblája — 2026-os magyar AKI PÁIR és nagybani piaci árarányokra hangolva (2.1.1).</summary>
    public static readonly IReadOnlyDictionary<AruTipus, NovenyAdat> Novenyek = new Dictionary<AruTipus, NovenyAdat>
    {
        [AruTipus.Buza] = new(AruTipus.Buza, 260, 12, 4, 370, 0.75, [Evszak.Tavasz, Evszak.Osz], [1, 1, 0.8, 0.2], "gabona", 9, 480, "#e0b13c", Fagyturo: true),
        [AruTipus.Kukorica] = new(AruTipus.Kukorica, 320, 13, 5, 400, 1.05, [Evszak.Tavasz, Evszak.Nyar], [1, 1.05, 0.7, 0], "gabona", 14, 560, "#f2c22e"),
        [AruTipus.Napraforgo] = new(AruTipus.Napraforgo, 520, 12, 3, 1020, 0.85, [Evszak.Tavasz, Evszak.Nyar], [1, 1.1, 0.6, 0], "olaj", 13, 300, "#f6a81c", MehBeporzas: true),
        [AruTipus.Krumpli] = new(AruTipus.Krumpli, 480, 9, 6, 460, 1.0, [Evszak.Tavasz, Evszak.Nyar, Evszak.Osz], [1, 0.9, 0.95, 0], "gumo", 10, 560, "#b98a55"),
        [AruTipus.Tok] = new(AruTipus.Tok, 380, 13, 4, 550, 1.0, [Evszak.Tavasz, Evszak.Nyar], [0.9, 1, 1, 0], "kabak", 11, 380, "#ee7a22", MehBeporzas: true),
        [AruTipus.Paprika] = new(AruTipus.Paprika, 850, 12, 5, 750, 1.5, [Evszak.Tavasz, Evszak.Nyar], [0.85, 1.15, 0.5, 0], "zoldseg", 14, 260, "#d8281e", MehBeporzas: true),
        [AruTipus.Levendula] = new(AruTipus.Levendula, 1500, 13, 2, 1450, 0.5, [Evszak.Tavasz, Evszak.Osz], [1, 1, 0.5, 0], "evelo", 7, 170, "#8a63c9", Fagyturo: true, MehBeporzas: true, Ujrasarjas: 0.12, VagasokSzama: 5),
        [AruTipus.Lucerna] = new(AruTipus.Lucerna, 290, 9, 3, 280, 0.7, [Evszak.Tavasz, Evszak.Nyar, Evszak.Osz], [1, 1, 0.8, 0.1], "here", -16, 420, "#5aa05a", Fagyturo: true, MehBeporzas: true, Ujrasarjas: 0.2, VagasokSzama: 4),
        [AruTipus.Zab] = new(AruTipus.Zab, 240, 10, 4, 350, 0.7, [Evszak.Tavasz, Evszak.Nyar, Evszak.Osz], [1, 1, 0.85, 0.1], "gabona", 8, 450, "#d8c47a", Fagyturo: true),
    };

    /// <summary>Állati termékek adattáblája (2.1.2).</summary>
    public static readonly IReadOnlyDictionary<AruTipus, AruAdat> Termekek = new Dictionary<AruTipus, AruAdat>
    {
        [AruTipus.Tojas] = new(AruTipus.Tojas, 95, "#f3dfc4", 1500),
        [AruTipus.Tej] = new(AruTipus.Tej, 200, "#f7f7f2", 800),
        [AruTipus.Gyapju] = new(AruTipus.Gyapju, 780, "#e9e2d2", 110),
        [AruTipus.Mez] = new(AruTipus.Mez, 1450, "#eaa21a", 90),
    };

    /// <summary>Feldolgozott áruk és makettdarab-termékek adattáblája (2.1.2).</summary>
    public static readonly IReadOnlyDictionary<AruTipus, AruAdat> Feldolgozottak = new Dictionary<AruTipus, AruAdat>
    {
        [AruTipus.Liszt] = new(AruTipus.Liszt, 660, "#f4ecd8", 210),
        [AruTipus.Kenyer] = new(AruTipus.Kenyer, 92, "#c98a45", 900),
        [AruTipus.Orolt] = new(AruTipus.Orolt, 290, "#c8321c", 210),
        [AruTipus.Sajt] = new(AruTipus.Sajt, 2400, "#f2c84b", 60),
        [AruTipus.Szolo] = new(AruTipus.Szolo, 900, "#6a3b86", 130),
        [AruTipus.Bor] = new(AruTipus.Bor, 800, "#7a1f3d", 160),
        [AruTipus.Ronk] = new(AruTipus.Ronk, 720, "#a9784a", 70),
        [AruTipus.Hal] = new(AruTipus.Hal, 980, "#8a94a0", 90),
    };

    /// <summary>Egy egység raktárhely-igénye (alapértelmezett: 1.0).</summary>
    public static readonly IReadOnlyDictionary<AruTipus, double> Terfogat = new Dictionary<AruTipus, double>
    {
        [AruTipus.Tojas] = 0.05,
        [AruTipus.Tej] = 0.1,
        [AruTipus.Gyapju] = 0.3,
        [AruTipus.Mez] = 0.3,
        [AruTipus.Kenyer] = 0.03,
        [AruTipus.Orolt] = 0.1,
        [AruTipus.Sajt] = 0.3,
        [AruTipus.Bor] = 0.05,
        [AruTipus.Ronk] = 1.2,
        [AruTipus.Hal] = 0.2,
    };

    /// <summary>Napi trágyatermelés állattartó udvaronként.</summary>
    public static readonly IReadOnlyDictionary<EpuletTipus, double> Tragya = new Dictionary<EpuletTipus, double>
    {
        [EpuletTipus.Tyuk] = 0.4,
        [EpuletTipus.Juh] = 0.8,
        [EpuletTipus.Tehen] = 2.0,
    };

    /// <summary>Építhető épületek adattáblája (2.1.3).</summary>
    public static readonly IReadOnlyDictionary<EpuletTipus, EpuletAdat> Epuletek = new Dictionary<EpuletTipus, EpuletAdat>
    {
        [EpuletTipus.Tyuk] = new(EpuletTipus.Tyuk, 3, 3, 38000, 2, 60, AllatTipus: "tyuk", AllatSzam: 6, NapiTermeles: new Dictionary<AruTipus, double> { [AruTipus.Tojas] = 14 }, NapiTakarmany: 1.0),
        [EpuletTipus.Juh] = new(EpuletTipus.Juh, 4, 3, 60000, 3, 90, AllatTipus: "juh", AllatSzam: 5, NapiTermeles: new Dictionary<AruTipus, double> { [AruTipus.Gyapju] = 2.4 }, NapiTakarmany: 1.5),
        [EpuletTipus.Tehen] = new(EpuletTipus.Tehen, 4, 4, 130000, 4, 160, AllatTipus: "tehen", AllatSzam: 4, NapiTermeles: new Dictionary<AruTipus, double> { [AruTipus.Tej] = 17 }, NapiTakarmany: 3.0),
        [EpuletTipus.Mehes] = new(EpuletTipus.Mehes, 2, 1, 24000, 1, 20, Hatotav: 6, NapiTermeles: new Dictionary<AruTipus, double> { [AruTipus.Mez] = 0.9 }, Meh: true),
        [EpuletTipus.Silo] = new(EpuletTipus.Silo, 2, 2, 45000, 3, 40, RaktarKapacitas: 250),
        [EpuletTipus.Szelkut] = new(EpuletTipus.Szelkut, 1, 1, 36000, 2, 20, Szivattyu: true),
        [EpuletTipus.Orlo] = new(EpuletTipus.Orlo, 3, 2, 52000, 3, 90, Fejezet: 3, Receptek:
        [
            new(AruTipus.Liszt, new Dictionary<AruTipus, double> { [AruTipus.Buza] = 6 }, 5),
            new(AruTipus.Orolt, new Dictionary<AruTipus, double> { [AruTipus.Paprika] = 4 }, 14),
        ]),
        [EpuletTipus.Kemence] = new(EpuletTipus.Kemence, 3, 2, 85000, 3, 150, Fejezet: 3, Receptek:
        [
            new(AruTipus.Kenyer, new Dictionary<AruTipus, double> { [AruTipus.Liszt] = 4 }, 42),
        ]),
        [EpuletTipus.Sajt] = new(EpuletTipus.Sajt, 3, 2, 95000, 4, 160, Fejezet: 3, Receptek:
        [
            new(AruTipus.Sajt, new Dictionary<AruTipus, double> { [AruTipus.Tej] = 17 }, 2),
        ]),
        [EpuletTipus.Fa] = new(EpuletTipus.Fa, 1, 1, 1500, 0, 0, Dekoracio: true),
        [EpuletTipus.Golya] = new(EpuletTipus.Golya, 1, 1, 9000, 1, 0, Dekoracio: true),
        [EpuletTipus.Bala] = new(EpuletTipus.Bala, 1, 1, 800, 0, 0, Dekoracio: true),
        [EpuletTipus.Viragos] = new(EpuletTipus.Viragos, 1, 1, 1200, 0, 0, Dekoracio: true),
    };

    /// <summary>Előre elhelyezett, nem bontható épületek (2.1.3).</summary>
    public static readonly IReadOnlyDictionary<FixEpuletTipus, FixEpuletAdat> FixEpuletek = new Dictionary<FixEpuletTipus, FixEpuletAdat>
    {
        [FixEpuletTipus.Haz] = new(FixEpuletTipus.Haz, 3, 2),
        [FixEpuletTipus.Gepszin] = new(FixEpuletTipus.Gepszin, 5, 2),
        [FixEpuletTipus.Gemes] = new(FixEpuletTipus.Gemes, 1, 1),
        [FixEpuletTipus.Malom] = new(FixEpuletTipus.Malom, 2, 2),
    };

    /// <summary>Mezőgazdasági gépek adattáblája (2.1.4).</summary>
    public static readonly IReadOnlyDictionary<GepTipus, GepAdat> Gepek = new Dictionary<GepTipus, GepAdat>
    {
        [GepTipus.Traktor] = new(GepTipus.Traktor, 110000, 3, 110, 2.1, "sow", 1.0, 2600),
        [GepTipus.Kombajn] = new(GepTipus.Kombajn, 170000, 2, 170, 1.9, "harvest", 1.5, 3900),
    };

    /// <summary>Alap költség-konstansok (COST).</summary>
    public static class Koltsegek
    {
        /// <summary>Szántóföld kialakítása csempénként.</summary>
        public static readonly Money TablaCsempe = 900;
        /// <summary>Öntözőrendszer kiépítése csempénként.</summary>
        public static readonly Money OntozesCsempe = 750;
        /// <summary>Öntözés napi költsége.</summary>
        public static readonly Money OntozesNap = 20;
        /// <summary>Fa kivágásának költsége.</summary>
        public static readonly Money FaKivagas = 700;
        /// <summary>Takarmány ár-szorzó.</summary>
        public const decimal TakarmanyArSzorzo = 1.25m;
        /// <summary>Földút építése csempénként.</summary>
        public static readonly Money UtCsempe = 600;
        /// <summary>Napi alap tanyafenntartás.</summary>
        public static readonly Money TanyaNap = 600;
        /// <summary>Földadó / területi költség csempénként.</summary>
        public static readonly Money FoldCsempe = 6;
        /// <summary>Üzemanyag literenkénti ára.</summary>
        public static readonly Money Uzemanyag = 24;
        /// <summary>Trágyázás költsége.</summary>
        public static readonly Money Tragya = 130;
        /// <summary>Biztosítás költsége.</summary>
        public static readonly Money Biztositas = 6;
    }

    /// <summary>Talaj-konstansok (SOIL).</summary>
    public static class Talaj
    {
        /// <summary>Induló talajerő (%).</summary>
        public const double Indulo = 78.0;
        /// <summary>Pihentetett tábla napi regenerációja.</summary>
        public const double Pihenes = 0.6;
        /// <summary>Növekedés közbeni alap változás.</summary>
        public const double Novekedes = 0.12;
        /// <summary>Trágyázás talajerő-bónusza.</summary>
        public const double TragyaBonusz = 22.0;
        /// <summary>Trágyaigény csempénként.</summary>
        public const double TragyaCsempe = 0.3;
        /// <summary>Monokultúra (ismételt azonos család) hozamszorzói.</summary>
        public static readonly double[] IsmetlesSzorzo = [0.78, 0.62];
    }

    /// <summary>Banki hitel konstansok (LOAN).</summary>
    public static class Hitel
    {
        /// <summary>Hitel lépésköz.</summary>
        public static readonly Money Lepes = 50000;
        /// <summary>Maximális hitelkeret.</summary>
        public static readonly Money Max = 400000;
        /// <summary>Napi kamatláb.</summary>
        public const decimal NapiKamat = 0.0025m;
    }

    /// <summary>Gépfejlesztési konstansok (UPGRADE).</summary>
    public static class GepFejlesztes
    {
        /// <summary>Fejlesztési költség-szorzók a gép árához képest (2. és 3. szint).</summary>
        public static readonly decimal[] KoltsegSzorzo = [0.38m, 0.58m];
        /// <summary>Sebesség szorzó szintenként.</summary>
        public const double Sebesseg = 1.22;
        /// <summary>Üzemanyag-fogyasztás szorzó szintenként.</summary>
        public const double Uzemanyag = 0.85;
        /// <summary>Kopás szorzó szintenként.</summary>
        public const double Kopas = 0.72;
        /// <summary>Terepen haladás szorzó szintenként.</summary>
        public const double Terep = 1.35;
        /// <summary>Maximális gépszint.</summary>
        public const int MaxSzint = 3;
    }

    /// <summary>Nehézségi szintek adattáblája (2.1.5).</summary>
    public static readonly IReadOnlyDictionary<NehezsegTipus, NehezsegAdat> Nehezsegek = new Dictionary<NehezsegTipus, NehezsegAdat>
    {
        [NehezsegTipus.Konnyu] = new(NehezsegTipus.Konnyu, 170000, 0.7, 1.08, 0.6, 0.5, [EpuletTipus.Silo, EpuletTipus.Tyuk, EpuletTipus.Viragos, EpuletTipus.Bala, EpuletTipus.Szelkut, EpuletTipus.Mehes]),
        [NehezsegTipus.Kozepes] = new(NehezsegTipus.Kozepes, 120000, 1.0, 1.0, 1.0, 1.0, [EpuletTipus.Silo, EpuletTipus.Tyuk, EpuletTipus.Viragos, EpuletTipus.Bala]),
        [NehezsegTipus.Nehez] = new(NehezsegTipus.Nehez, 115000, 1.25, 0.96, 1.4, 1.4, []),
    };

    /// <summary>Időjárás-paraméterek (2.1.5).</summary>
    public static readonly IReadOnlyDictionary<IdojarasTipus, IdojarasAdat> Idojaras = new Dictionary<IdojarasTipus, IdojarasAdat>
    {
        [IdojarasTipus.Napos] = new(IdojarasTipus.Napos, 1.15, 0),
        [IdojarasTipus.Felhos] = new(IdojarasTipus.Felhos, 0.75, 0),
        [IdojarasTipus.Eso] = new(IdojarasTipus.Eso, 0.2, 30),
        [IdojarasTipus.Vihar] = new(IdojarasTipus.Vihar, 0.2, 42),
        [IdojarasTipus.Hoseg] = new(IdojarasTipus.Hoseg, 1.9, 0),
        [IdojarasTipus.Ho] = new(IdojarasTipus.Ho, 0.2, 5),
        [IdojarasTipus.Jeg] = new(IdojarasTipus.Jeg, 0.3, 24),
    };

    /// <summary>Évszakos időjárás-súlyok (Tavasz, Nyár, Ősz, Tél).</summary>
    public static readonly IReadOnlyList<IReadOnlyDictionary<IdojarasTipus, int>> IdojarasEsely =
    [
        new Dictionary<IdojarasTipus, int> { [IdojarasTipus.Napos] = 40, [IdojarasTipus.Felhos] = 25, [IdojarasTipus.Eso] = 29, [IdojarasTipus.Vihar] = 4, [IdojarasTipus.Jeg] = 2 },
        new Dictionary<IdojarasTipus, int> { [IdojarasTipus.Napos] = 42, [IdojarasTipus.Hoseg] = 20, [IdojarasTipus.Felhos] = 14, [IdojarasTipus.Eso] = 14, [IdojarasTipus.Vihar] = 7, [IdojarasTipus.Jeg] = 3 },
        new Dictionary<IdojarasTipus, int> { [IdojarasTipus.Napos] = 30, [IdojarasTipus.Felhos] = 32, [IdojarasTipus.Eso] = 33, [IdojarasTipus.Vihar] = 5 },
        new Dictionary<IdojarasTipus, int> { [IdojarasTipus.Napos] = 25, [IdojarasTipus.Felhos] = 33, [IdojarasTipus.Ho] = 42 },
    ];

    /// <summary>Alap napi párolgás évszakonként (Tavasz, Nyár, Ősz, Tél).</summary>
    public static readonly double[] Parolgas = [7, 12, 6, 2];

    /// <summary>Erdő gazdálkodási módok.</summary>
    public static readonly IReadOnlyList<ErdoModAdat> ErdoModok =
    [
        new(0.0, 1.2),
        new(1.6, 0.15),
        new(4.6, -1.5),
    ];

    /// <summary>Szomszédok kérései (2.1.5).</summary>
    public static readonly IReadOnlyDictionary<SzomszedTipus, IReadOnlyList<SzomszedKeres>> Szomszedok = new Dictionary<SzomszedTipus, IReadOnlyList<SzomszedKeres>>
    {
        [SzomszedTipus.Juli] = [new(2, AruTipus.Tojas, null, 30), new(2, null, "tojas", 8), new(3, AruTipus.Liszt, null, 10), new(4, AruTipus.Kenyer, null, 80), new(5, AruTipus.Mez, null, 5)],
        [SzomszedTipus.Pista] = [new(2, null, "hajt", 12), new(2, AruTipus.Krumpli, null, 30), new(3, null, "hajt", 40), new(4, AruTipus.Orolt, null, 14), new(5, AruTipus.Ronk, null, 10)],
        [SzomszedTipus.Erzsi] = [new(2, null, "simogat", 6), new(2, AruTipus.Gyapju, null, 6), new(3, AruTipus.Tej, null, 40), new(4, AruTipus.Sajt, null, 4), new(5, null, "roka", 1)],
        [SzomszedTipus.Bence] = [new(2, null, "locsol", 8), new(2, null, "horgasz", 3), new(3, AruTipus.Napraforgo, null, 20), new(4, AruTipus.Tok, null, 10), new(5, null, "horgasz", 8)],
    };

    /// <summary>Őszi vásár konstansai (FAIR).</summary>
    public static class Vasar
    {
        /// <summary>Kezdő nap az őszben (0-alapú index: 6).</summary>
        public const int KezdoNap = 6;
        /// <summary>Vásár hossza napokban.</summary>
        public const int Napok = 3;
        /// <summary>Vásári felár-szorzó.</summary>
        public const decimal ArSzorzo = 1.15m;
        /// <summary>1., 2., 3. helyezés pénzdíjai.</summary>
        public static readonly Money[] Dijak = [45000, 22000, 10000];
        /// <summary>Nevezéshez szükséges mennyiség árunként (alapértelmezett: 5).</summary>
        public static readonly IReadOnlyDictionary<AruTipus, int> NevezesMennyiseg = new Dictionary<AruTipus, int>
        {
            [AruTipus.Tojas] = 20, [AruTipus.Tej] = 10, [AruTipus.Gyapju] = 2, [AruTipus.Mez] = 2,
            [AruTipus.Liszt] = 4, [AruTipus.Kenyer] = 20, [AruTipus.Orolt] = 6, [AruTipus.Sajt] = 1,
            [AruTipus.Szolo] = 4, [AruTipus.Bor] = 6, [AruTipus.Ronk] = 2, [AruTipus.Hal] = 3,
        };
        /// <summary>Pontszám árunként (alapértelmezett: 14).</summary>
        public static readonly IReadOnlyDictionary<AruTipus, int> Pontszam = new Dictionary<AruTipus, int>
        {
            [AruTipus.Tok] = 18, [AruTipus.Levendula] = 17, [AruTipus.Paprika] = 16,
            [AruTipus.Tojas] = 17, [AruTipus.Tej] = 17, [AruTipus.Gyapju] = 19, [AruTipus.Mez] = 22,
            [AruTipus.Liszt] = 18, [AruTipus.Orolt] = 22, [AruTipus.Kenyer] = 25, [AruTipus.Szolo] = 20,
            [AruTipus.Sajt] = 29, [AruTipus.Bor] = 31, [AruTipus.Ronk] = 14, [AruTipus.Hal] = 20,
        };
    }

    /// <summary>Fejezet-célok listája (GOALS, 30 cél, 7 fejezet).</summary>
    public static readonly IReadOnlyList<CelAdat> Celok =
    [
        new("vetes", 1, 5000), new("aratas", 1, 8000), new("eladas", 1, 8000), new("ujtabla", 1, 8000),
        new("rendel", 2, 12000), new("seta", 2, 6000), new("ontozes", 2, 12000), new("allat", 2, 25000), new("segit", 2, 10000, true),
        new("fajta", 3, 30000), new("vagyon", 3, 40000), new("ut", 3, 10000), new("valtas", 3, 15000), new("orlo", 3, 20000), new("kezi", 3, 15000, true),
        new("kenyer", 4, 35000), new("sajt", 4, 35000), new("gep2", 4, 25000), new("darab", 4, 40000),
        new("szuret", 5, 50000), new("ronk", 5, 40000), new("hal", 5, 40000), new("negyallat", 5, 40000),
        new("vasar", 6, 30000, true), new("baratok", 6, 60000, true), new("pecas", 6, 15000, true),
        new("hirnev", 7, 60000), new("gyoztes", 7, 60000, true), new("flotta", 7, 60000), new("tartalek", 7, 100000),
    ];

    /// <summary>Visszaadja bármely áru alapárát.</summary>
    public static Money AlapAr(AruTipus aru)
    {
        if (Novenyek.TryGetValue(aru, out NovenyAdat? noveny))
        {
            return noveny.AlapAr;
        }

        if (Termekek.TryGetValue(aru, out AruAdat? termek))
        {
            return termek.AlapAr;
        }

        return Feldolgozottak[aru].AlapAr;
    }

    /// <summary>Visszaadja bármely áru raktárhely-igényét (alapértelmezett: 1.0).</summary>
    public static double AruTerfogat(AruTipus aru) => Terfogat.GetValueOrDefault(aru, 1.0);
}
