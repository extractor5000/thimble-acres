namespace ThimbleAcres.Sim;

/// <summary>Toast értesítés típusa.</summary>
public enum ToastTipus
{
    /// <summary>Általános hír.</summary>
    Hir,
    /// <summary>Pozitív eredmény.</summary>
    Jo,
    /// <summary>Figyelmeztetés / hiba.</summary>
    Baj
}

/// <summary>Lebegő 3D szöveg esemény-adaptere (PLAN 3.4.4).</summary>
public readonly record struct LebegoSzovegAdat(string Szoveg, VilagPoz Poz);

/// <summary>
/// Erősen típusos C# eseménybusz a szimuláció és a UI/World/Audio rétegek között (PLAN 3.4).
/// </summary>
public sealed class SimEvents
{
    /// <summary>Áru eladása történt (áru, mennyiség, bevétel).</summary>
    public event Action<AruTipus, double, Money>? OnEladas;

    /// <summary>Egy tábla beérett.</summary>
    public event Action<TablaId>? OnErett;

    /// <summary>Betakarítás történt (tábla, növény, mennyiség).</summary>
    public event Action<TablaId, AruTipus, int>? OnAratas;

    /// <summary>Állati vagy feldolgozott termék készült.</summary>
    public event Action<AruTipus, double>? OnTermek;

    /// <summary>Épület elkészült.</summary>
    public event Action<EpuletId, EpuletTipus>? OnEpuletKesz;

    /// <summary>Gép lerobbant.</summary>
    public event Action<GepId>? OnLerobbanas;

    /// <summary>Időjárás megváltozott.</summary>
    public event Action<IdojarasTipus>? OnIdojaras;

    /// <summary>Évszak megváltozott.</summary>
    public event Action<Evszak>? OnEvszak;

    /// <summary>Toast üzenet.</summary>
    public event Action<string, ToastTipus>? OnToast;

    /// <summary>Lebegő szöveg.</summary>
    public event Action<LebegoSzovegAdat>? OnLebegoSzoveg;

    /// <summary>Napi zárás (automatikus mentéshez — 3.4.5).</summary>
    public event Action<int, Evszak, int>? OnNapVege;

    /// <summary>Eladás esemény kiváltása.</summary>
    public void JelezEladas(AruTipus aru, double menny, Money bevetel) => OnEladas?.Invoke(aru, menny, bevetel);

    /// <summary>Érett tábla esemény kiváltása.</summary>
    public void JelezErett(TablaId tabla) => OnErett?.Invoke(tabla);

    /// <summary>Aratás esemény kiváltása.</summary>
    public void JelezAratas(TablaId tabla, AruTipus noveny, int menny) => OnAratas?.Invoke(tabla, noveny, menny);

    /// <summary>Termék esemény kiváltása.</summary>
    public void JelezTermek(AruTipus aru, double menny) => OnTermek?.Invoke(aru, menny);

    /// <summary>Épület kész esemény kiváltása.</summary>
    public void JelezEpuletKesz(EpuletId id, EpuletTipus tipus) => OnEpuletKesz?.Invoke(id, tipus);

    /// <summary>Gép lerobbanás esemény kiváltása.</summary>
    public void JelezLerobbanas(GepId id) => OnLerobbanas?.Invoke(id);

    /// <summary>Időjárás esemény kiváltása.</summary>
    public void JelezIdojaras(IdojarasTipus ido) => OnIdojaras?.Invoke(ido);

    /// <summary>Évszak esemény kiváltása.</summary>
    public void JelezEvszak(Evszak evszak) => OnEvszak?.Invoke(evszak);

    /// <summary>Toast esemény kiváltása.</summary>
    public void JelezToast(string szoveg, ToastTipus tipus = ToastTipus.Hir) => OnToast?.Invoke(szoveg, tipus);

    /// <summary>Lebegő szöveg esemény kiváltása.</summary>
    public void JelezLebego(string szoveg, VilagPoz poz) => OnLebegoSzoveg?.Invoke(new LebegoSzovegAdat(szoveg, poz));

    /// <summary>Nap vége esemény kiváltása.</summary>
    public void JelezNapVege(int ev, Evszak evszak, int nap) => OnNapVege?.Invoke(ev, evszak, nap);
}
