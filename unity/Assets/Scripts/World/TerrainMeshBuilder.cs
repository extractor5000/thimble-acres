using System;
using ThimbleAcres.Sim;
using UnityEngine;

namespace ThimbleAcres.Unity.World
{
    /// <summary>
    /// Procedurális 28×28-as terep-mesh generátor (56×56 rács, 1 csempe = 1.0 Unity egység, -14..+14),
    /// vertex-színekkel és völgy/vízpart AO közelítéssel (PLAN 2.2).
    /// </summary>
    public static class TerrainMeshBuilder
    {
        private const int Alosztas = 2;

        public static Mesh EpitsTerep(FarmMap map, Evszak evszak)
        {
            if (map == null)
            {
                throw new ArgumentNullException(nameof(map));
            }

            int n = FarmMap.Meret * Alosztas;
            float lepes = 1.0f / Alosztas;
            float fel = FarmMap.Fel;

            ProceduralMeshBuilder mb = new ProceduralMeshBuilder();
            Color fu = ArtDirection.FuSzin(evszak);
            Color ut = ArtDirection.UtSzin(evszak);
            Color meder = ArtDirection.MederSzin;
            CsempeTipus[] racs = map.AlapRacs();

            for (int gz = 0; gz < n; gz++)
            {
                for (int gx = 0; gx < n; gx++)
                {
                    float x0 = -fel + gx * lepes;
                    float z0 = -fel + gz * lepes;
                    float x1 = x0 + lepes;
                    float z1 = z0 + lepes;

                    Vector3 p00 = MintazPont(map, x0, z0);
                    Vector3 p10 = MintazPont(map, x1, z0);
                    Vector3 p01 = MintazPont(map, x0, z1);
                    Vector3 p11 = MintazPont(map, x1, z1);

                    int ci = Math.Clamp(gx / Alosztas, 0, FarmMap.Meret - 1);
                    int cj = Math.Clamp(gz / Alosztas, 0, FarmMap.Meret - 1);
                    bool utCsempe = racs[cj * FarmMap.Meret + ci] == CsempeTipus.Ut;

                    Color c00 = Szin(map, p00, utCsempe, fu, ut, meder);
                    Color c10 = Szin(map, p10, utCsempe, fu, ut, meder);
                    Color c01 = Szin(map, p01, utCsempe, fu, ut, meder);
                    Color c11 = Szin(map, p11, utCsempe, fu, ut, meder);

                    // Unity balkezes CW winding (+Y felfelé néző normál): (p00, p01, p11) és (p00, p11, p10)
                    mb.AddTriangle(p00, p01, p11, c00, c01, c11);
                    mb.AddTriangle(p00, p11, p10, c00, c11, c10);
                }
            }

            return mb.ToMesh($"Terrain_{evszak}");
        }

        private static Vector3 MintazPont(FarmMap map, float x, float z)
        {
            return new Vector3(x, (float)map.Magassag(x, z), z);
        }

        private static Color Szin(FarmMap map, Vector3 p, bool utCsempe, Color fu, Color ut, Color meder)
        {
            double w = map.VizMezo(p.x, p.z).W;
            Color alap = utCsempe ? ut : fu;
            if (w < 0.25)
            {
                float t = (float)Math.Clamp((0.25 - w) / 0.65, 0.0, 1.0);
                alap = Color.Lerp(alap, meder, t);
            }

            float ao = (float)Math.Clamp(0.88 + p.y * 0.08, 0.72, 1.05);
            return new Color(
                Mathf.Clamp01(alap.r * ao),
                Mathf.Clamp01(alap.g * ao),
                Mathf.Clamp01(alap.b * ao),
                1f);
        }
    }
}
