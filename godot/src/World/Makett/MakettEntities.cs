using Godot;
using ThimbleAcres.Sim;

namespace ThimbleAcres.World.Makett;

/// <summary>
/// Procedurális gépek (traktor, kombájn) és állatok (tehén, birka, tyúk, puli) makett-generátora (PLAN 6.4).
/// </summary>
public static class MakettEntities
{
    /// <summary>Létrehoz egy procedurális traktor vagy kombájn makettet.</summary>
    public static Node3D EpitsGep(MakettCraft craft, GepTipus tipus, Vector3 poz)
    {
        ArgumentNullException.ThrowIfNull(craft);
        bool kombajn = tipus == GepTipus.Kombajn;
        Color testSzin = kombajn ? new Color(0.84f, 0.22f, 0.16f) : new Color(0.18f, 0.56f, 0.24f);

        ArrayMesh mesh = craft.KeresVagyEpits($"gep_{tipus}", () =>
        {
            var st = new SurfaceTool();
            st.Begin(Mesh.PrimitiveType.Triangles);

            float hossz = kombajn ? 1.35f : 0.92f;
            float szel = kombajn ? 0.78f : 0.55f;

            // Alváz + géptest
            MakettCraft.HozzaadDoboz(st, new Vector3(0, 0.34f, 0), new Vector3(szel, 0.36f, hossz), testSzin);
            // Kabin
            MakettCraft.HozzaadDoboz(st, new Vector3(0, 0.66f, -hossz * 0.15f), new Vector3(szel * 0.82f, 0.34f, hossz * 0.42f), new Color(0.74f, 0.86f, 0.94f));
            // 4 kerék
            Color gumi = new(0.14f, 0.14f, 0.15f);
            MakettCraft.HozzaadDoboz(st, new Vector3(-szel * 0.52f, 0.18f, hossz * 0.3f), new Vector3(0.14f, 0.36f, 0.36f), gumi);
            MakettCraft.HozzaadDoboz(st, new Vector3(szel * 0.52f, 0.18f, hossz * 0.3f), new Vector3(0.14f, 0.36f, 0.36f), gumi);
            MakettCraft.HozzaadDoboz(st, new Vector3(-szel * 0.52f, 0.22f, -hossz * 0.3f), new Vector3(0.16f, 0.44f, 0.44f), gumi);
            MakettCraft.HozzaadDoboz(st, new Vector3(szel * 0.52f, 0.22f, -hossz * 0.3f), new Vector3(0.16f, 0.44f, 0.44f), gumi);

            st.GenerateNormals();
            return st.Commit();
        });

        var node = new Node3D { Name = $"{tipus}", Position = poz };
        node.AddChild(new MeshInstance3D
        {
            Mesh = mesh,
            MaterialOverride = craft.Anyag("vertex_pbr", Colors.White, roughness: 0.72f)
        });
        return node;
    }
}
