using Godot;

namespace ThimbleAcres.World;

/// <summary>
/// VRAM- és erőforrás-életciklus kezelő: nyilvántartja a procedurális mesh-eket és anyagokat,
/// és térképváltáskor / kilépéskor biztonságosan felszabadítja őket (PLAN 5.9).
/// </summary>
public sealed class WorldResourcePool : IDisposable
{
    private readonly List<Mesh> _meshek = [];
    private readonly Dictionary<string, StandardMaterial3D> _anyagok = new(StringComparer.Ordinal);

    /// <summary>Regisztrált procedurális mesh-ek száma.</summary>
    public int MeshSzam => _meshek.Count;

    /// <summary>Megosztott anyag-példányok száma.</summary>
    public int AnyagSzam => _anyagok.Count;

    /// <summary>Regisztrál egy generált mesh-t életciklus-követésre.</summary>
    public T RegisztralMesh<T>(T mesh) where T : Mesh
    {
        _meshek.Add(mesh);
        return mesh;
    }

    /// <summary>Lekér vagy létrehoz egy megosztott PBR anyagot kulcs alapján (5.9.2).</summary>
    public StandardMaterial3D KeresVagyLetrehozAnyag(string kulcs, Func<StandardMaterial3D> gyar)
    {
        if (_anyagok.TryGetValue(kulcs, out StandardMaterial3D? letezo))
        {
            return letezo;
        }

        StandardMaterial3D uj = gyar();
        _anyagok[kulcs] = uj;
        return uj;
    }

    /// <summary>Felszabadítja az összes nyilvántartott erőforrást térképváltáskor (5.9.1).</summary>
    public void FelszabaditMindent()
    {
        foreach (Mesh m in _meshek)
        {
            m.Dispose();
        }

        _meshek.Clear();

        foreach (StandardMaterial3D mat in _anyagok.Values)
        {
            mat.Dispose();
        }

        _anyagok.Clear();
    }

    /// <inheritdoc />
    public void Dispose() => FelszabaditMindent();
}
