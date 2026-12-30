using Godot;
using ThimbleAcres.Sim;

namespace ThimbleAcres.World;

/// <summary>
/// A 28×28-as 3D dioráma világ gyökere: terep, faragott fa talapzat, vízfelület és gyaloghíd (PLAN 5.1).
/// </summary>
public partial class DioramaWorld : Node3D
{
    private readonly WorldResourcePool _pool = new();
    private MeshInstance3D? _terepMesh;
    private MeshInstance3D? _vizMesh;
    private MeshInstance3D? _talapzatMesh;
    private MeshInstance3D? _hidMesh;

    /// <summary>Felépíti vagy újraépíti a teljes 3D diorámát a megadott térképből és évszakból.</summary>
    public void Epits(FarmMap map, Evszak evszak)
    {
        ArgumentNullException.ThrowIfNull(map);
        Tisztit();

        ArrayMesh terepArray = _pool.RegisztralMesh(TerrainMeshBuilder.EpitsTerep(map, evszak));
        StandardMaterial3D terepMat = _pool.KeresVagyLetrehozAnyag("terep", () => new StandardMaterial3D
        {
            VertexColorUseAsAlbedo = true,
            Roughness = 0.92f,
            Metallic = 0.0f
        });

        _terepMesh = new MeshInstance3D
        {
            Name = "Terrain",
            Mesh = terepArray,
            MaterialOverride = terepMat
        };
        AddChild(_terepMesh);

        // Faragott fa talapzat (plinth) a 28×28-as pálya körül (5.1.2)
        StandardMaterial3D faMat = _pool.KeresVagyLetrehozAnyag("talapzat", () => new StandardMaterial3D
        {
            AlbedoColor = ArtDirection.TalapzatSzin,
            Roughness = 0.85f
        });

        _talapzatMesh = new MeshInstance3D
        {
            Name = "WoodenPlinth",
            Mesh = _pool.RegisztralMesh(new BoxMesh { Size = new Vector3(FarmMap.Meret + 1.2f, 1.4f, FarmMap.Meret + 1.2f) }),
            Position = new Vector3(0f, -1.42f, 0f),
            MaterialOverride = faMat
        };
        AddChild(_talapzatMesh);

        // Vízfelület (5.1.3)
        StandardMaterial3D vizMat = _pool.KeresVagyLetrehozAnyag($"viz_{evszak}", () => new StandardMaterial3D
        {
            AlbedoColor = ArtDirection.VizSzin(evszak),
            Transparency = BaseMaterial3D.TransparencyEnum.Alpha,
            Roughness = evszak == Evszak.Tel ? 0.25f : 0.12f,
            Metallic = 0.08f
        });

        _vizMesh = new MeshInstance3D
        {
            Name = "WaterPlane",
            Mesh = _pool.RegisztralMesh(new PlaneMesh { Size = new Vector2(FarmMap.Meret, FarmMap.Meret) }),
            Position = new Vector3(0f, (float)FarmMap.VizSzint, 0f),
            MaterialOverride = vizMat
        };
        AddChild(_vizMesh);

        // Gyaloghíd a patak felett (5.1.4)
        _hidMesh = new MeshInstance3D
        {
            Name = "FootBridge",
            Mesh = _pool.RegisztralMesh(new BoxMesh { Size = new Vector3((float)map.Hid.Szelesseg, 0.14f, (float)map.Hid.Hossz) }),
            Position = new Vector3((float)map.Hid.X, 0.22f, (float)map.Hid.Z),
            Rotation = new Vector3(0f, (float)-map.Hid.Szog, 0f),
            MaterialOverride = faMat
        };
        AddChild(_hidMesh);
    }

    private void Tisztit()
    {
        foreach (Node child in GetChildren())
        {
            RemoveChild(child);
            child.QueueFree();
        }

        _pool.FelszabaditMindent();
    }

    /// <inheritdoc />
    public override void _ExitTree()
    {
        _pool.Dispose();
    }
}
