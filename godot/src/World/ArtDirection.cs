using Godot;
using ThimbleAcres.Sim;

namespace ThimbleAcres.World;

/// <summary>
/// Központi szín- és tónuspaletta a webes makett-látvány hű visszaadásához (PLAN 5.8).
/// </summary>
public static class ArtDirection
{
    /// <summary>Színvak-barát kijelölő kontraszt mód (5.8.4).</summary>
    public static bool SzinvakMod { get; set; }

    /// <summary>Évszakos fű alapszín (mély, természetes makett-tónus).</summary>
    public static Color FuSzin(Evszak evszak) => evszak switch
    {
        Evszak.Tavasz => new Color(0.26f, 0.44f, 0.18f),
        Evszak.Nyar => new Color(0.30f, 0.43f, 0.17f),
        Evszak.Osz => new Color(0.44f, 0.37f, 0.17f),
        Evszak.Tel => new Color(0.76f, 0.81f, 0.86f),
        _ => new Color(0.26f, 0.44f, 0.18f)
    };

    /// <summary>Földút színe évszak szerint.</summary>
    public static Color UtSzin(Evszak evszak) => evszak == Evszak.Tel
        ? new Color(0.58f, 0.56f, 0.54f)
        : new Color(0.48f, 0.38f, 0.25f);

    /// <summary>Vízpart / meder színe.</summary>
    public static Color MederSzin => new(0.32f, 0.26f, 0.19f);

    /// <summary>Faragott fa talapzat színe.</summary>
    public static Color TalapzatSzin => new(0.42f, 0.28f, 0.16f);

    /// <summary>Vízfelület színe (télen jeges).</summary>
    public static Color VizSzin(Evszak evszak) => evszak == Evszak.Tel
        ? new Color(0.76f, 0.86f, 0.93f, 0.92f)
        : new Color(0.22f, 0.54f, 0.68f, 0.82f);

    /// <summary>Szellem-előnézet színe: érvényes / ütközés / nincs elég pénz (5.6.3).</summary>
    public static Color SzellemSzin(bool ervenyes, bool nincsPenz)
    {
        if (ervenyes)
        {
            return SzinvakMod ? new Color(0.15f, 0.65f, 0.95f, 0.48f) : new Color(0.22f, 0.82f, 0.34f, 0.48f);
        }

        if (nincsPenz)
        {
            return new Color(0.95f, 0.78f, 0.16f, 0.52f);
        }

        return SzinvakMod ? new Color(0.88f, 0.35f, 0.08f, 0.52f) : new Color(0.90f, 0.22f, 0.20f, 0.52f);
    }
}
