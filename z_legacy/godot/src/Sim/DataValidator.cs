namespace ThimbleAcres.Sim;

/// <summary>Adat-integritási ellenőrzés eredménye (PLAN 2.8.5).</summary>
public sealed record AdatValidacioJelentes(IReadOnlyList<string> Hibak)
{
    /// <summary>Igaz, ha nem található adatkonzisztencia-hiba.</summary>
    public bool Ervenyes => Hibak.Count == 0;
}

/// <summary>
/// A GameData táblák (receptek, épületek, növények, időjárás, célok) automatikus
/// konzisztencia- és integritás-ellenőrzője (PLAN 2.8).
/// </summary>
public static class DataValidator
{
    /// <summary>Lefuttatja az összes adat-integritási ellenőrzést a GameData-n.</summary>
    public static AdatValidacioJelentes EllenorizMindent()
    {
        var hibak = new List<string>();

        EllenorizNovenyek(hibak);
        EllenorizEpuletekEsReceptek(hibak);
        EllenorizIdojaras(hibak);
        EllenorizCelok(hibak);

        return new AdatValidacioJelentes(hibak);
    }

    private static void EllenorizNovenyek(List<string> hibak)
    {
        foreach (var (tipus, adat) in GameData.Novenyek)
        {
            if (adat.Napok <= 0) hibak.Add($"Noveny {tipus}: Napok <= 0.");
            if (adat.Hozam <= 0) hibak.Add($"Noveny {tipus}: Hozam <= 0.");
            if (adat.AlapAr <= Money.Nulla) hibak.Add($"Noveny {tipus}: AlapAr <= 0.");
            if (adat.Vetheto.Count == 0) hibak.Add($"Noveny {tipus}: nincs vetheto evszak.");
            if (adat.Novekedes.Count != 4) hibak.Add($"Noveny {tipus}: Novekedes tomb hossza nem 4.");
            if (adat.PiacMelyseg <= 0) hibak.Add($"Noveny {tipus}: PiacMelyseg <= 0.");
        }
    }

    private static void EllenorizEpuletekEsReceptek(List<string> hibak)
    {
        foreach (var (tipus, ep) in GameData.Epuletek)
        {
            if (ep.Szelesseg <= 0 || ep.Melyseg <= 0) hibak.Add($"Epulet {tipus}: ervenytelen meret.");
            if (ep.Ar < Money.Nulla) hibak.Add($"Epulet {tipus}: negativ ar.");
            if (ep.NapiFenntartas < Money.Nulla) hibak.Add($"Epulet {tipus}: negativ fenntartas.");
            if (ep.Fejezet < 1 || ep.Fejezet > GameData.FejezetekSzama) hibak.Add($"Epulet {tipus}: ervenytelen fejezet.");

            if (ep.Receptek is null)
            {
                continue;
            }

            foreach (ReceptAdat r in ep.Receptek)
            {
                if (r.KimenetMennyiseg <= 0) hibak.Add($"Recept {tipus}->{r.Kimenet}: kimenet <= 0.");
                if (GameData.AlapAr(r.Kimenet) <= Money.Nulla) hibak.Add($"Recept {tipus}->{r.Kimenet}: ismeretlen kimenet.");
                if (r.Bemenet.Count == 0) hibak.Add($"Recept {tipus}->{r.Kimenet}: ures bemenet.");
                foreach (var (bemenet, menny) in r.Bemenet)
                {
                    if (menny <= 0) hibak.Add($"Recept {tipus}->{r.Kimenet}: bemenet {bemenet} <= 0.");
                    if (GameData.AlapAr(bemenet) <= Money.Nulla) hibak.Add($"Recept {tipus}->{r.Kimenet}: ismeretlen bemenet {bemenet}.");
                }
            }
        }
    }

    private static void EllenorizIdojaras(List<string> hibak)
    {
        if (GameData.IdojarasEsely.Count != 4)
        {
            hibak.Add("IdojarasEsely nem 4 evszakot tartalmaz.");
            return;
        }

        for (int i = 0; i < 4; i++)
        {
            int osszeg = GameData.IdojarasEsely[i].Values.Sum();
            if (osszeg != 100)
            {
                hibak.Add($"IdojarasEsely[{i}] osszege {osszeg}, 100 helyett.");
            }
        }
    }

    private static void EllenorizCelok(List<string> hibak)
    {
        var latott = new HashSet<string>(StringComparer.Ordinal);
        foreach (CelAdat cel in GameData.Celok)
        {
            if (!latott.Add(cel.Azonosito)) hibak.Add($"Duplikalt cel azonosito: {cel.Azonosito}.");
            if (cel.Fejezet < 1 || cel.Fejezet > GameData.FejezetekSzama) hibak.Add($"Cel {cel.Azonosito}: ervenytelen fejezet.");
            if (cel.Jutalom <= Money.Nulla) hibak.Add($"Cel {cel.Azonosito}: jutalom <= 0.");
        }
    }
}
