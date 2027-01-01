using Godot;
using ThimbleAcres.Sim;

namespace ThimbleAcres.World.Makett;

/// <summary>
/// Darabonként épített procedurális épületek (tanyaház, siló, tyúkól, istálló, malom)
/// automatikus terep-illesztett kőlábazattal (PLAN 6.2, 6.9.1).
/// </summary>
public static class MakettHouses
{
    /// <summary>Létrehoz egy épület Node3D-t automatikus lejtő-kompenzáló kőlábazattal (6.9.1).</summary>
    public static Node3D EpitsEpulet(
        MakettCraft craft,
        FarmMap map,
        string nev,
        CsempePoz poz,
        int szelesseg,
        int melyseg,
        Color falSzin,
        Color tetoSzin,
        float falMagassag = 1.15f)
    {
        ArgumentNullException.ThrowIfNull(craft);
        ArgumentNullException.ThrowIfNull(map);

        float cx = poz.I - FarmMap.Fel + szelesseg * 0.5f;
        float cz = poz.J - FarmMap.Fel + melyseg * 0.5f;

        // 4 sarok terep-magasságának mintázása, hogy lejtőn se lebegjen (6.9.1)
        float hx = szelesseg * 0.45f;
        float hz = melyseg * 0.45f;
        double hMin = Math.Min(
            Math.Min(map.Magassag(cx - hx, cz - hz), map.Magassag(cx + hx, cz - hz)),
            Math.Min(map.Magassag(cx - hx, cz + hz), map.Magassag(cx + hx, cz + hz)));
        double hMax = Math.Max(
            Math.Max(map.Magassag(cx - hx, cz - hz), map.Magassag(cx + hx, cz - hz)),
            Math.Max(map.Magassag(cx - hx, cz + hz), map.Magassag(cx + hx, cz + hz)));

        float alapY = (float)hMax;
        float labazatMagassag = Math.Max(0.24f, (float)(hMax - hMin) + 0.24f);

        string kulcs = $"house_{szelesseg}x{melyseg}_{falSzin.ToHtml()}_{tetoSzin.ToHtml()}";
        ArrayMesh mesh = craft.KeresVagyEpits(kulcs, () =>
        {
            var st = new SurfaceTool();
            st.Begin(Mesh.PrimitiveType.Triangles);

            float w = szelesseg * 0.84f;
            float d = melyseg * 0.84f;

            // Kőlábazat (6.2.1, 6.9.1)
            MakettCraft.HozzaadDoboz(st, new Vector3(0, -labazatMagassag * 0.5f + 0.1f, 0), new Vector3(w + 0.08f, labazatMagassag, d + 0.08f), new Color(0.46f, 0.44f, 0.41f));

            // Falak
            MakettCraft.HozzaadDoboz(st, new Vector3(0, falMagassag * 0.5f + 0.1f, 0), new Vector3(w, falMagassag, d), falSzin);

            // Fa sarokgerendák
            Color gerenda = new(0.34f, 0.21f, 0.11f);
            float gx = w * 0.5f;
            float gz = d * 0.5f;
            MakettCraft.HozzaadDoboz(st, new Vector3(-gx, falMagassag * 0.5f + 0.1f, -gz), new Vector3(0.12f, falMagassag, 0.12f), gerenda);
            MakettCraft.HozzaadDoboz(st, new Vector3(gx, falMagassag * 0.5f + 0.1f, -gz), new Vector3(0.12f, falMagassag, 0.12f), gerenda);
            MakettCraft.HozzaadDoboz(st, new Vector3(-gx, falMagassag * 0.5f + 0.1f, gz), new Vector3(0.12f, falMagassag, 0.12f), gerenda);
            MakettCraft.HozzaadDoboz(st, new Vector3(gx, falMagassag * 0.5f + 0.1f, gz), new Vector3(0.12f, falMagassag, 0.12f), gerenda);

            // Ajtó és ablakok (+Z és -Z oldalakon, zsalugáterrel)
            Color ajtoSzin = new(0.38f, 0.22f, 0.11f);
            Color ablakSzin = new(0.22f, 0.34f, 0.44f);
            Color zsaluSzin = new(0.22f, 0.42f, 0.22f);
            MakettCraft.HozzaadDoboz(st, new Vector3(0, 0.44f, gz + 0.02f), new Vector3(0.38f, 0.68f, 0.06f), ajtoSzin);

            foreach (float oldal in new[] { gz + 0.02f, -gz - 0.02f })
            {
                if (w >= 1.6f)
                {
                    foreach (float wx in new[] { -w * 0.28f, w * 0.28f })
                    {
                        float wy = falMagassag * 0.56f + 0.1f;
                        MakettCraft.HozzaadDoboz(st, new Vector3(wx, wy, oldal), new Vector3(0.32f, 0.34f, 0.06f), ablakSzin);
                        MakettCraft.HozzaadDoboz(st, new Vector3(wx - 0.21f, wy, oldal), new Vector3(0.09f, 0.36f, 0.05f), zsaluSzin);
                        MakettCraft.HozzaadDoboz(st, new Vector3(wx + 0.21f, wy, oldal), new Vector3(0.09f, 0.36f, 0.05f), zsaluSzin);
                    }
                }
            }

            // Nyeregtető fehér/fal színű oromfallal
            MakettCraft.HozzaadNyeregTeto(st, new Vector3(0, falMagassag + 0.1f, 0), w + 0.26f, d + 0.26f, falMagassag * 0.68f, tetoSzin, falSzin.Darkened(0.05f));

            // Kémény (6.2.2)
            MakettCraft.HozzaadDoboz(st, new Vector3(w * 0.25f, falMagassag + 0.55f, -d * 0.15f), new Vector3(0.22f, 0.55f, 0.22f), new Color(0.58f, 0.30f, 0.22f));

            st.GenerateNormals();
            return st.Commit();
        });

        var node = new Node3D
        {
            Name = nev,
            Position = new Vector3(cx, alapY, cz)
        };

        var mi = new MeshInstance3D
        {
            Name = "Mesh",
            Mesh = mesh,
            MaterialOverride = craft.Anyag("vertex_pbr", Colors.White, roughness: 0.9f)
        };
        node.AddChild(mi);
        return node;
    }
}
