using Godot;
using ThimbleAcres.Sim;

namespace ThimbleAcres.World.Makett;

/// <summary>
/// Részletes procedurális traktor és kombájn makettek valódi kerek kerekekkel,
/// felnikkel, motorháztetővel, kipufogóval, kabinnal és fényszórókkal (PLAN 6.4).
/// </summary>
public static class MakettEntities
{
    /// <summary>Létrehoz egy részletes procedurális traktor vagy kombájn makettet.</summary>
    public static Node3D EpitsGep(MakettCraft craft, GepTipus tipus, Vector3 poz)
    {
        ArgumentNullException.ThrowIfNull(craft);
        bool kombajn = tipus == GepTipus.Kombajn;
        Color festek = kombajn ? new Color(0.82f, 0.18f, 0.14f) : new Color(0.16f, 0.52f, 0.20f);
        Color felniSzin = new(0.92f, 0.78f, 0.22f);

        StandardMaterial3D testMat = craft.Anyag($"gep_test_{tipus}", festek, roughness: 0.45f, metallic: 0.15f);
        StandardMaterial3D alvazMat = craft.Anyag("gep_alvaz", new Color(0.18f, 0.19f, 0.20f), roughness: 0.7f, metallic: 0.3f);
        StandardMaterial3D gumiMat = craft.Anyag("gep_gumi", new Color(0.11f, 0.11f, 0.12f), roughness: 0.92f);
        StandardMaterial3D felniMat = craft.Anyag("gep_felni", felniSzin, roughness: 0.35f, metallic: 0.25f);
        StandardMaterial3D uvegMat = craft.Anyag("gep_uveg", new Color(0.55f, 0.76f, 0.88f), roughness: 0.15f, metallic: 0.1f);
        StandardMaterial3D lampaMat = craft.Anyag("gep_lampa", new Color(1.0f, 0.95f, 0.75f), roughness: 0.2f, emisszio: new Color(1.0f, 0.92f, 0.65f));

        var node = new Node3D { Name = $"{tipus}", Position = poz };

        // Alváz
        node.AddChild(Doboz(new Vector3(0, 0.26f, 0), new Vector3(0.46f, 0.16f, 1.05f), alvazMat));

        // Motorháztető (elöl +Z)
        node.AddChild(Doboz(new Vector3(0, 0.46f, 0.26f), new Vector3(0.40f, 0.32f, 0.58f), testMat));

        // Hűtőrács elöl
        node.AddChild(Doboz(new Vector3(0, 0.46f, 0.56f), new Vector3(0.32f, 0.24f, 0.04f), alvazMat));

        // 2 fényszóró
        node.AddChild(Doboz(new Vector3(-0.16f, 0.46f, 0.57f), new Vector3(0.08f, 0.08f, 0.05f), lampaMat));
        node.AddChild(Doboz(new Vector3(0.16f, 0.46f, 0.57f), new Vector3(0.08f, 0.08f, 0.05f), lampaMat));

        // Függőleges kipufogócső
        node.AddChild(new MeshInstance3D
        {
            Mesh = new CylinderMesh { TopRadius = 0.025f, BottomRadius = 0.03f, Height = 0.45f, RadialSegments = 8 },
            Position = new Vector3(0.18f, 0.74f, 0.32f),
            MaterialOverride = alvazMat
        });

        // Kabin (üveg + tető + oszlopok)
        node.AddChild(Doboz(new Vector3(0, 0.68f, -0.20f), new Vector3(0.48f, 0.44f, 0.46f), uvegMat));
        node.AddChild(Doboz(new Vector3(0, 0.92f, -0.20f), new Vector3(0.54f, 0.06f, 0.52f), testMat));

        // 4 kerek gumiabroncs felnivel: hátul nagy, elöl kisebb traktor-kerekek
        HozzaadKerek(node, new Vector3(-0.34f, 0.30f, -0.28f), 0.30f, 0.16f, gumiMat, felniMat);
        HozzaadKerek(node, new Vector3(0.34f, 0.30f, -0.28f), 0.30f, 0.16f, gumiMat, felniMat);
        HozzaadKerek(node, new Vector3(-0.30f, 0.20f, 0.34f), 0.20f, 0.12f, gumiMat, felniMat);
        HozzaadKerek(node, new Vector3(0.30f, 0.20f, 0.34f), 0.20f, 0.12f, gumiMat, felniMat);

        return node;
    }

    private static MeshInstance3D Doboz(Vector3 poz, Vector3 meret, Material mat) => new()
    {
        Mesh = new BoxMesh { Size = meret },
        Position = poz,
        MaterialOverride = mat
    };

    private static void HozzaadKerek(Node3D szulo, Vector3 poz, float sugar, float szelesseg, Material gumi, Material felni)
    {
        var gumiMesh = new MeshInstance3D
        {
            Mesh = new CylinderMesh { TopRadius = sugar, BottomRadius = sugar, Height = szelesseg, RadialSegments = 16 },
            Position = poz,
            Rotation = new Vector3(0f, 0f, MathF.PI * 0.5f),
            MaterialOverride = gumi
        };
        szulo.AddChild(gumiMesh);

        var felniMesh = new MeshInstance3D
        {
            Mesh = new CylinderMesh { TopRadius = sugar * 0.52f, BottomRadius = sugar * 0.52f, Height = szelesseg + 0.02f, RadialSegments = 12 },
            Position = poz,
            Rotation = new Vector3(0f, 0f, MathF.PI * 0.5f),
            MaterialOverride = felni
        };
        szulo.AddChild(felniMesh);
    }
}
