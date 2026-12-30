using Godot;
using ThimbleAcres.Sim;

namespace ThimbleAcres.World.Makett;

/// <summary>
/// Évszakos fák és grafikai profilhoz skálázott MultiMesh fűcsomók (PLAN 6.3).
/// Alacsony: 25%, Közepes (W5100): 60%, Magas: 100%.
/// </summary>
public static class MakettFlora
{
    /// <summary>Létrehoz egy évszakos lombkoronás fát.</summary>
    public static MeshInstance3D EpitsFa(MakettCraft craft, Vector3 poz, Evszak evszak, float skála = 1.0f)
    {
        ArgumentNullException.ThrowIfNull(craft);
        Color lomb = evszak switch
        {
            Evszak.Tavasz => new Color(0.32f, 0.58f, 0.24f),
            Evszak.Nyar => new Color(0.24f, 0.48f, 0.20f),
            Evszak.Osz => new Color(0.76f, 0.46f, 0.18f),
            Evszak.Tel => new Color(0.78f, 0.84f, 0.88f),
            _ => new Color(0.32f, 0.58f, 0.24f)
        };

        ArrayMesh mesh = craft.KeresVagyEpits($"fa_{evszak}", () =>
        {
            var st = new SurfaceTool();
            st.Begin(Mesh.PrimitiveType.Triangles);
            MakettCraft.HozzaadDoboz(st, new Vector3(0, 0.45f, 0), new Vector3(0.20f, 0.90f, 0.20f), new Color(0.38f, 0.25f, 0.15f));
            MakettCraft.HozzaadDoboz(st, new Vector3(0, 1.25f, 0), new Vector3(0.95f, 0.85f, 0.95f), lomb);
            MakettCraft.HozzaadDoboz(st, new Vector3(0, 1.75f, 0), new Vector3(0.62f, 0.50f, 0.62f), lomb.Lightened(0.08f));
            st.GenerateNormals();
            return st.Commit();
        });

        return new MeshInstance3D
        {
            Mesh = mesh,
            Position = poz,
            Scale = Vector3.One * skála,
            MaterialOverride = craft.Anyag("vertex_pbr", Colors.White, roughness: 0.92f)
        };
    }

    /// <summary>
    /// Grafikai profilhoz skálázott MultiMesh fűcsomó-réteg (6.3.3).
    /// </summary>
    public static MultiMeshInstance3D EpitsFuCsomok(MakettCraft craft, FarmMap map, Evszak evszak, GrafikaiProfil profil)
    {
        ArgumentNullException.ThrowIfNull(craft);
        ArgumentNullException.ThrowIfNull(map);

        float suruseg = profil switch
        {
            GrafikaiProfil.Alacsony => 0.25f,
            GrafikaiProfil.Kozepes => 0.60f,
            _ => 1.0f
        };

        int maxDb = (int)(320 * suruseg);
        CsempeTipus[] racs = map.AlapRacs();
        var poziciok = new List<Transform3D>(maxDb);

        for (int idx = 0; idx < maxDb; idx++)
        {
            int ci = (int)(FarmMap.Mix(map.Seed + idx, 71) % (uint)FarmMap.Meret);
            int cj = (int)(FarmMap.Mix(map.Seed + idx, 73) % (uint)FarmMap.Meret);
            if (racs[cj * FarmMap.Meret + ci] != CsempeTipus.Szabad)
            {
                continue;
            }

            float x = ci - FarmMap.Fel + 0.15f + (FarmMap.Mix(idx, 79) % 70u) / 100f;
            float z = cj - FarmMap.Fel + 0.15f + (FarmMap.Mix(idx, 83) % 70u) / 100f;
            float y = (float)map.Magassag(x, z);
            float s = 0.7f + (FarmMap.Mix(idx, 89) % 60u) / 100f;

            var basis = Basis.Identity.Rotated(Vector3.Up, (idx % 12) * 0.52f).Scaled(new Vector3(s, s, s));
            poziciok.Add(new Transform3D(basis, new Vector3(x, y + 0.05f, z)));
        }

        var mm = new MultiMesh
        {
            TransformFormat = MultiMesh.TransformFormatEnum.Transform3D,
            InstanceCount = poziciok.Count,
            Mesh = new BoxMesh { Size = new Vector3(0.08f, 0.14f, 0.08f) }
        };

        for (int i = 0; i < poziciok.Count; i++)
        {
            mm.SetInstanceTransform(i, poziciok[i]);
        }

        return new MultiMeshInstance3D
        {
            Name = "TurfMultiMesh",
            Multimesh = mm,
            MaterialOverride = craft.Anyag($"fu_{evszak}", ArtDirection.FuSzin(evszak).Lightened(0.08f), roughness: 0.95f)
        };
    }
}
