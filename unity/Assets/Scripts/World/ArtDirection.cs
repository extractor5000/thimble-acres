using ThimbleAcres.Sim;
using UnityEngine;

namespace ThimbleAcres.Unity.World
{
    /// <summary>Központi makett színpaletta az évszakos diorámához.</summary>
    public static class ArtDirection
    {
        public static readonly Color MederSzin = new Color(0.35f, 0.32f, 0.25f);
        public static readonly Color TalapzatSzin = new Color(0.34f, 0.22f, 0.14f);

        public static Color FuSzin(Evszak evszak) => evszak switch
        {
            Evszak.Tavasz => new Color(0.42f, 0.64f, 0.30f),
            Evszak.Nyar => new Color(0.36f, 0.56f, 0.24f),
            Evszak.Osz => new Color(0.62f, 0.50f, 0.24f),
            Evszak.Tel => new Color(0.86f, 0.90f, 0.94f),
            _ => new Color(0.42f, 0.64f, 0.30f)
        };

        public static Color UtSzin(Evszak evszak) => evszak == Evszak.Tel
            ? new Color(0.68f, 0.66f, 0.64f)
            : new Color(0.66f, 0.56f, 0.40f);

        public static Color VizSzin(Evszak evszak) => evszak == Evszak.Tel
            ? new Color(0.78f, 0.88f, 0.95f, 0.94f)
            : new Color(0.18f, 0.50f, 0.66f, 0.84f);

        public static Color LombSzin(Evszak evszak) => evszak switch
        {
            Evszak.Tavasz => new Color(0.34f, 0.62f, 0.26f),
            Evszak.Nyar => new Color(0.22f, 0.48f, 0.18f),
            Evszak.Osz => new Color(0.76f, 0.38f, 0.14f),
            Evszak.Tel => new Color(0.82f, 0.88f, 0.92f),
            _ => new Color(0.34f, 0.62f, 0.26f)
        };
    }
}
