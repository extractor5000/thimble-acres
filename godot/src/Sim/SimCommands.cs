using ThimbleAcres.Sim.Diagnostics;

namespace ThimbleAcres.Sim;

/// <summary>Lokalizálható parancs-érvényesítési hibaokok (PLAN 2.7.2).</summary>
public enum ParancsHiba
{
    /// <summary>Nincs hiba, a művelet végrehajtható.</summary>
    Nincs = 0,
    /// <summary>Nincs elegendő pénz a kasszában.</summary>
    NincsElegPenz = 1,
    /// <summary>A kijelölt terület foglalt vagy nem beépíthető.</summary>
    TeruletFoglalt = 2,
    /// <summary>Érvénytelen méret vagy koordináta.</summary>
    ErvenytelenMeret = 3,
    /// <summary>A növény ebben az évszakban nem vethető.</summary>
    RosszEvszak = 4,
    /// <summary>A tábla nem üres.</summary>
    NemUresTabla = 5,
    /// <summary>A művelet nem vonható vissza.</summary>
    NemVisszavonhato = 6
}

/// <summary>Parancs-ellenőrzés eredménye.</summary>
public readonly record struct ErvenyesitesEredmeny(bool Ervenyes, ParancsHiba Hiba = ParancsHiba.Nincs)
{
    /// <summary>Sikeres ellenőrzés.</summary>
    public static readonly ErvenyesitesEredmeny Ok = new(true, ParancsHiba.Nincs);

    /// <summary>Sikertelen ellenőrzés megadott hibaokkal.</summary>
    public static ErvenyesitesEredmeny Sikertelen(ParancsHiba hiba) => new(false, hiba);
}

/// <summary>Kontextus a parancsok érvényesítéséhez és végrehajtásához.</summary>
public sealed class ParancsKontextus
{
    /// <summary>Létrehozza a parancs-kontextust.</summary>
    public ParancsKontextus(FarmMap map, SpatialGrid racs, PlotSystem parcellak, Money induloPenz, Evszak evszak = Evszak.Tavasz)
    {
        Map = map;
        Racs = racs;
        Parcellak = parcellak;
        Penz = induloPenz;
        Evszak = evszak;
    }

    /// <summary>Térkép.</summary>
    public FarmMap Map { get; }

    /// <summary>Térbeli index.</summary>
    public SpatialGrid Racs { get; }

    /// <summary>Parcella-rendszer.</summary>
    public PlotSystem Parcellak { get; }

    /// <summary>Aktuális kassza-egyenleg.</summary>
    public Money Penz { get; set; }

    /// <summary>Aktuális évszak.</summary>
    public Evszak Evszak { get; set; }
}

/// <summary>Egységes szimulációs parancs-interfész (PLAN 2.7.1).</summary>
public interface ISimCommand
{
    /// <summary>Parancs neve (replay naplóhoz).</summary>
    string Nev { get; }

    /// <summary>Paraméterek szöveges leírása (replay naplóhoz).</summary>
    string Payload { get; }

    /// <summary>Előfeltétel-ellenőrzés (2.7.2).</summary>
    ErvenyesitesEredmeny Ellenoriz(ParancsKontextus ctx);

    /// <summary>Költség- vagy visszatérítés-előnézet az UI-hoz (2.7.3).</summary>
    Money KoltsegElonezet(ParancsKontextus ctx);

    /// <summary>Végrehajtja a parancsot.</summary>
    void Vegrehajt(ParancsKontextus ctx);
}

/// <summary>Visszavonható szimulációs parancs (PLAN 2.7.5).</summary>
public interface IVisszavonhatoParancs : ISimCommand
{
    /// <summary>Visszavonja a parancs hatását és visszatéríti a költségét.</summary>
    void Visszavon(ParancsKontextus ctx);
}

/// <summary>Földút építése egy csempére (visszavonható).</summary>
public sealed class UtEpitesParancs : IVisszavonhatoParancs
{
    private CsempeTipus _regiTipus;

    /// <summary>Létrehozza az útépítési parancsot.</summary>
    public UtEpitesParancs(CsempePoz poz) => Poz = poz;

    /// <summary>Cél csempe.</summary>
    public CsempePoz Poz { get; }

    /// <inheritdoc />
    public string Nev => "ut_epites";

    /// <inheritdoc />
    public string Payload => $"{Poz.I},{Poz.J}";

    /// <inheritdoc />
    public Money KoltsegElonezet(ParancsKontextus ctx) => GameData.Koltsegek.UtCsempe;

    /// <inheritdoc />
    public ErvenyesitesEredmeny Ellenoriz(ParancsKontextus ctx)
    {
        ArgumentNullException.ThrowIfNull(ctx);
        if (!Poz.BelulVan)
        {
            return ErvenyesitesEredmeny.Sikertelen(ParancsHiba.ErvenytelenMeret);
        }

        if (!ctx.Racs[Poz].SzabadE)
        {
            return ErvenyesitesEredmeny.Sikertelen(ParancsHiba.TeruletFoglalt);
        }

        if (ctx.Penz < KoltsegElonezet(ctx))
        {
            return ErvenyesitesEredmeny.Sikertelen(ParancsHiba.NincsElegPenz);
        }

        return ErvenyesitesEredmeny.Ok;
    }

    /// <inheritdoc />
    public void Vegrehajt(ParancsKontextus ctx)
    {
        ArgumentNullException.ThrowIfNull(ctx);
        _regiTipus = ctx.Racs[Poz].Alap;
        ctx.Penz -= KoltsegElonezet(ctx);
        ctx.Racs.BeallitAlap(Poz, CsempeTipus.Ut);
    }

    /// <inheritdoc />
    public void Visszavon(ParancsKontextus ctx)
    {
        ArgumentNullException.ThrowIfNull(ctx);
        ctx.Racs.BeallitAlap(Poz, _regiTipus);
        ctx.Penz += KoltsegElonezet(ctx);
    }
}

/// <summary>
/// Parancs-végrehajtó: érvényesít, végrehajt, replay naplóba rögzít és Undo vermet kezel (PLAN 2.7.4–2.7.5).
/// </summary>
public sealed class ParancsVegrehajto
{
    private readonly Stack<IVisszavonhatoParancs> _undoVerem = new();
    private readonly ReplayLog? _replay;

    /// <summary>Létrehozza a parancs-végrehajtót opcionális replay naplóval.</summary>
    public ParancsVegrehajto(ReplayLog? replay = null)
    {
        _replay = replay;
    }

    /// <summary>Visszavonható parancsok száma a veremben.</summary>
    public int UndoSzam => _undoVerem.Count;

    /// <summary>Ellenőrzi és végrehajtja a parancsot.</summary>
    public ErvenyesitesEredmeny Futtat(ISimCommand parancs, ParancsKontextus ctx, int tick = 0)
    {
        ArgumentNullException.ThrowIfNull(parancs);
        ArgumentNullException.ThrowIfNull(ctx);

        ErvenyesitesEredmeny eredmeny = parancs.Ellenoriz(ctx);
        if (!eredmeny.Ervenyes)
        {
            return eredmeny;
        }

        parancs.Vegrehajt(ctx);
        _replay?.Record(tick, parancs.Nev, parancs.Payload);

        if (parancs is IVisszavonhatoParancs visszavonhato)
        {
            _undoVerem.Push(visszavonhato);
        }

        return ErvenyesitesEredmeny.Ok;
    }

    /// <summary>Visszavonja az utolsó visszavonható parancsot.</summary>
    public bool VisszavonUtolso(ParancsKontextus ctx)
    {
        ArgumentNullException.ThrowIfNull(ctx);
        if (_undoVerem.Count == 0)
        {
            return false;
        }

        IVisszavonhatoParancs utolso = _undoVerem.Pop();
        utolso.Visszavon(ctx);
        return true;
    }
}
