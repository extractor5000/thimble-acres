using Godot;
using ThimbleAcres.Sim;

namespace ThimbleAcres.World;

/// <summary>
/// Procedurális 28×28-as terep-mesh generátor (1 csempe = 1.0 Godot egység, -14..+14),
/// vertex-színekkel és völgy/vízpart AO közelítéssel (PLAN 5.1, 5.5).
/// </summary>
public static class TerrainMeshBuilder
{
    /// <summary>Felbontás: 2 alosztás csempénként (56×56 rács) a sima dombokhoz és éles partfalhoz.</summary>
    private const int Alosztas = 2;

    /// <summary>Legenerálja a terep <see cref="ArrayMesh"/> geometriáját.</summary>
    public static ArrayMesh EpitsTerep(FarmMap map, Evszak evszak)
    {
        ArgumentNullException.ThrowIfNull(map);
        int n = FarmMap.Meret * Alosztas;
        float lepes = 1.0f / Alosztas;
        float fel = FarmMap.Fel;

        var st = new SurfaceTool();
        st.Begin(Mesh.PrimitiveType.Triangles);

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

                // 1. háromszög
                st.SetColor(c00); st.AddVertex(p00);
                st.SetColor(c10); st.AddVertex(p10);
                st.SetColor(c11); st.AddVertex(p11);

                // 2. háromszög
                st.SetColor(c00); st.AddVertex(p00);
                st.SetColor(c11); st.AddVertex(p11);
                st.SetColor(c01); st.AddVertex(p01);
            }
        }

        st.GenerateNormals();
        return st.Commit();
    }

    private static Vector3 MintazPont(FarmMap map, float x, float z) =>
        new(x, (float)map.Magassag(x, z), z);

    private static Color Szin(FarmMap map, Vector3 p, bool utCsempe, Color fu, Color ut, Color meder)
    {
        double w = map.VizMezo(p.X, p.Z).W;
        Color alap = utCsempe ? ut : fu;
        if (w < 0.25)
        {
            float t = (float)Math.Clamp((0.25 - w) / 0.65, 0.0, 1.0);
            alap = alap.Lerp(meder, t);
        }

        // Finom AO közelítés mélyebb részeknél és vízpartnál (5.5.2)
        float ao = (float)Math.Clamp(0.88 + p.Y * 0.08, 0.72, 1.05);
        return new Color(
            Math.Clamp(alap.R * ao, 0f, 1f),
            Math.Clamp(alap.G * ao, 0f, 1f),
            Math.Clamp(alap.B * ao, 0f, 1f),
            1f);
    }
}
