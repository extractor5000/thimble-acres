using Godot;

namespace ThimbleAcres.World.Makett;

/// <summary>
/// Procedurális makett-geometria segédeszközök (SurfaceTool) és kulcs-alapú ArrayMesh gyorsítótár (PLAN 6.1, 6.6).
/// </summary>
public sealed class MakettCraft : IDisposable
{
    private readonly Dictionary<string, ArrayMesh> _meshCache = new(StringComparer.Ordinal);
    private readonly Dictionary<string, StandardMaterial3D> _anyagCache = new(StringComparer.Ordinal);

    /// <summary>Gyorsítótárazott mesh-ek száma.</summary>
    public int CacheMeret => _meshCache.Count;

    /// <summary>Lekér vagy legenerál egy kulcs-alapú ArrayMesh variánst (6.6.1).</summary>
    public ArrayMesh KeresVagyEpits(string kulcs, Func<ArrayMesh> epito)
    {
        if (_meshCache.TryGetValue(kulcs, out ArrayMesh? kesz))
        {
            return kesz;
        }

        ArrayMesh uj = epito();
        _meshCache[kulcs] = uj;
        return uj;
    }

    /// <summary>Közös PBR anyag-gyorsítótár draw-call csökkentéshez (6.1.2).</summary>
    public StandardMaterial3D Anyag(string kulcs, Color szin, float roughness = 0.88f, float metallic = 0.0f, Color? emisszio = null)
    {
        if (_anyagCache.TryGetValue(kulcs, out StandardMaterial3D? kesz))
        {
            return kesz;
        }

        var mat = new StandardMaterial3D
        {
            AlbedoColor = szin,
            VertexColorUseAsAlbedo = kulcs.StartsWith("vertex_", StringComparison.Ordinal),
            Roughness = roughness,
            Metallic = metallic
        };

        if (emisszio is not null)
        {
            mat.EmissionEnabled = true;
            mat.Emission = emisszio.Value;
            mat.EmissionEnergyMultiplier = 1.4f;
        }

        _anyagCache[kulcs] = mat;
        return mat;
    }

    /// <summary>Hozzáad egy tengelypárhuzamos dobozt a SurfaceTool-hoz megadott vertex-színnel.</summary>
    public static void HozzaadDoboz(SurfaceTool st, Vector3 kozep, Vector3 meret, Color szin)
    {
        Vector3 f = meret * 0.5f;
        Vector3 p000 = kozep + new Vector3(-f.X, -f.Y, -f.Z);
        Vector3 p100 = kozep + new Vector3(f.X, -f.Y, -f.Z);
        Vector3 p110 = kozep + new Vector3(f.X, f.Y, -f.Z);
        Vector3 p010 = kozep + new Vector3(-f.X, f.Y, -f.Z);
        Vector3 p001 = kozep + new Vector3(-f.X, -f.Y, f.Z);
        Vector3 p101 = kozep + new Vector3(f.X, -f.Y, f.Z);
        Vector3 p111 = kozep + new Vector3(f.X, f.Y, f.Z);
        Vector3 p011 = kozep + new Vector3(-f.X, f.Y, f.Z);

        Quad(st, p001, p101, p111, p011, szin); // +Z
        Quad(st, p100, p000, p010, p110, szin); // -Z
        Quad(st, p011, p111, p110, p010, szin); // +Y
        Quad(st, p000, p100, p101, p001, szin); // -Y
        Quad(st, p101, p100, p110, p111, szin); // +X
        Quad(st, p000, p001, p011, p010, szin); // -X
    }

    /// <summary>Hozzáad egy nyeregtetőt a SurfaceTool-hoz kifelé néző tetősíkokkal és oromfalakkal.</summary>
    public static void HozzaadNyeregTeto(SurfaceTool st, Vector3 alapKozep, float szelesseg, float melyseg, float magassag, Color tetoSzin, Color? falSzin = null)
    {
        float hx = szelesseg * 0.5f;
        float hz = melyseg * 0.5f;
        Color orom = falSzin ?? tetoSzin.Darkened(0.15f);

        Vector3 a = alapKozep + new Vector3(-hx, 0, -hz);
        Vector3 b = alapKozep + new Vector3(hx, 0, -hz);
        Vector3 c = alapKozep + new Vector3(hx, 0, hz);
        Vector3 d = alapKozep + new Vector3(-hx, 0, hz);
        Vector3 g1 = alapKozep + new Vector3(-hx, magassag, 0);
        Vector3 g2 = alapKozep + new Vector3(hx, magassag, 0);

        // Mindkét oldalról látható tetősíkok (kifelé néző normálok)
        Quad(st, b, a, g1, g2, tetoSzin); // Északi (-Z) tetősík
        Quad(st, d, c, g2, g1, tetoSzin.Darkened(0.06f)); // Déli (+Z) tetősík
        Tri(st, a, d, g1, orom); // Nyugati (-X) oromfal
        Tri(st, c, b, g2, orom); // Keleti (+X) oromfal
    }

    private static void Quad(SurfaceTool st, Vector3 a, Vector3 b, Vector3 c, Vector3 d, Color szin)
    {
        Tri(st, a, b, c, szin);
        Tri(st, a, c, d, szin);
    }

    private static void Tri(SurfaceTool st, Vector3 a, Vector3 b, Vector3 c, Color szin)
    {
        // Godot 4 SurfaceTool: óramutató járásával megegyező (CW) sorrend a kifelé néző felületekhez
        st.SetColor(szin); st.AddVertex(a);
        st.SetColor(szin); st.AddVertex(c);
        st.SetColor(szin); st.AddVertex(b);
    }

    /// <inheritdoc />
    public void Dispose()
    {
        foreach (ArrayMesh m in _meshCache.Values) m.Dispose();
        _meshCache.Clear();
        foreach (StandardMaterial3D mat in _anyagCache.Values) mat.Dispose();
        _anyagCache.Clear();
    }
}
