using System.Globalization;

namespace ThimbleAcres.Sim;

/// <summary>
/// Fillérpontos (decimal alapú) pénzösszeg-típus a szimulációhoz és a későbbi gazdasági modulhoz.
/// </summary>
public readonly record struct Money(decimal Ertek) : IComparable<Money>
{
    /// <summary>Nulla összeg.</summary>
    public static readonly Money Nulla = new(0m);

    /// <summary>Implicit konverzió egész számból.</summary>
    public static implicit operator Money(int ertek) => new(ertek);

    /// <summary>Implicit konverzió decimal értékből.</summary>
    public static implicit operator Money(decimal ertek) => new(ertek);

    /// <summary>Két pénzösszeg összege.</summary>
    public static Money operator +(Money a, Money b) => new(a.Ertek + b.Ertek);

    /// <summary>Két pénzösszeg különbsége.</summary>
    public static Money operator -(Money a, Money b) => new(a.Ertek - b.Ertek);

    /// <summary>Előjelváltás.</summary>
    public static Money operator -(Money a) => new(-a.Ertek);

    /// <summary>Pénzösszeg szorzása arányszámmal.</summary>
    public static Money operator *(Money a, decimal szorzo) => new(a.Ertek * szorzo);

    /// <summary>Pénzösszeg osztása számmal.</summary>
    public static Money operator /(Money a, decimal oszto) => new(a.Ertek / oszto);

    /// <summary>Kisebb összehasonlítás.</summary>
    public static bool operator <(Money a, Money b) => a.Ertek < b.Ertek;

    /// <summary>Nagyobb összehasonlítás.</summary>
    public static bool operator >(Money a, Money b) => a.Ertek > b.Ertek;

    /// <summary>Kisebb vagy egyenlő összehasonlítás.</summary>
    public static bool operator <=(Money a, Money b) => a.Ertek <= b.Ertek;

    /// <summary>Nagyobb vagy egyenlő összehasonlítás.</summary>
    public static bool operator >=(Money a, Money b) => a.Ertek >= b.Ertek;

    /// <summary>Kerekítés megadott tizedesjegyre (bankár-kerekítés).</summary>
    public Money Kerekit(int tizedesjegyek = 0) => new(Math.Round(Ertek, tizedesjegyek, MidpointRounding.ToEven));

    /// <inheritdoc />
    public int CompareTo(Money other) => Ertek.CompareTo(other.Ertek);

    /// <inheritdoc />
    public override string ToString() => Ertek.ToString("0.##", CultureInfo.InvariantCulture);
}
