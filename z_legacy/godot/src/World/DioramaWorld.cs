using Godot;
using ThimbleAcres.Sim;
using ThimbleAcres.World.Makett;

namespace ThimbleAcres.World;

/// <summary>
/// A 28×28-as 3D dioráma világ gyökere: terep, faragott fa talapzat, vízfelület, gyaloghíd,
/// induló makett-épületek, fák, MultiMesh fűcsomók és holtsávos LOD-kezelő (PLAN 5.1, 6.1–6.9).
/// </summary>
public partial class DioramaWorld : Node3D
{
    private readonly WorldResourcePool _pool = new();
    private readonly MakettCraft _craft = new();
    private readonly LodController _lod = new();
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

        // Vízfelület egyedi water.gdshader-rel (5.1.3, 7.1)
        Material vizMat;
        Shader? vizShader = ResourceLoader.Load<Shader>("res://shaders/water.gdshader");
        if (vizShader is not null)
        {
            var sm = new ShaderMaterial { Shader = vizShader };
            sm.SetShaderParameter("u_ice", evszak == Evszak.Tel ? 1.0f : 0.0f);
            vizMat = sm;
        }
        else
        {
            vizMat = _pool.KeresVagyLetrehozAnyag($"viz_{evszak}", () => new StandardMaterial3D
            {
                AlbedoColor = ArtDirection.VizSzin(evszak),
                Transparency = BaseMaterial3D.TransparencyEnum.Alpha,
                Roughness = evszak == Evszak.Tel ? 0.25f : 0.12f,
                Metallic = 0.08f
            });
        }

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

        // Induló makett-épületek (6.2, 6.9)
        Node3D haz = MakettHouses.EpitsEpulet(_craft, map, "Tanyahaz", new CsempePoz(11, 11), 3, 2, new Color(0.93f, 0.90f, 0.82f), new Color(0.72f, 0.28f, 0.18f), 1.35f);
        AddChild(haz);
        _lod.Regisztral(haz);

        Node3D gepszin = MakettHouses.EpitsEpulet(_craft, map, "Gepszin", new CsempePoz(16, 12), 5, 2, new Color(0.56f, 0.42f, 0.28f), new Color(0.45f, 0.24f, 0.16f), 1.15f);
        AddChild(gepszin);
        _lod.Regisztral(gepszin);

        Node3D tyukol = MakettHouses.EpitsEpulet(_craft, map, "Tyukol", map.Indulo.Tyuk, 3, 3, new Color(0.82f, 0.72f, 0.54f), new Color(0.62f, 0.30f, 0.18f), 0.90f);
        AddChild(tyukol);
        _lod.Regisztral(tyukol);

        // Induló traktor a parkolóban (6.4) — MachineActor-ba csomagolva, hogy A* útvonalon mozogjon
        VilagPoz park = new CsempePoz(FarmMap.ParkI, FarmMap.ParkJ).VilagKozepe;
        Traktor = new MachineActor
        {
            Name = "TraktorActor",
            Position = new Vector3((float)park.X, (float)map.Magassag(park.X, park.Z), (float)park.Z)
        };
        Traktor.AddChild(MakettEntities.EpitsGep(_craft, GepTipus.Traktor, Vector3.Zero));
        AddChild(Traktor);

        // Grafikai profilhoz skálázott MultiMesh fűcsomók (6.3.3)
        AddChild(MakettFlora.EpitsFuCsomok(_craft, map, evszak, RenderQualityManager.Aktualis));

        // 35 procedurális évszakos fa a dombokon és a pálya szélén (6.3.1)
        CsempeTipus[] racs = map.AlapRacs();
        int fak = 0;
        for (int idx = 0; idx < 220 && fak < 35; idx++)
        {
            int ci = (int)(FarmMap.Mix(map.Seed + idx, 101) % (uint)FarmMap.Meret);
            int cj = (int)(FarmMap.Mix(map.Seed + idx, 103) % (uint)FarmMap.Meret);
            CsempeTipus c = racs[cj * FarmMap.Meret + ci];
            if (c != CsempeTipus.Domb && !(c == CsempeTipus.Szabad && (ci < 4 || ci > 23 || cj < 4 || cj > 23)))
            {
                continue;
            }

            float fx = ci - FarmMap.Fel + 0.5f;
            float fz = cj - FarmMap.Fel + 0.5f;
            float fy = (float)map.Magassag(fx, fz);
            float sk = 0.85f + (FarmMap.Mix(idx, 107) % 45u) / 100f;
            Node3D fa = MakettFlora.EpitsFa(_craft, new Vector3(fx, fy, fz), evszak, sk);
            AddChild(fa);
            _lod.Regisztral(fa);
            fak++;
        }
    }

    /// <summary>A fő mozgatható traktor szereplő.</summary>
    public MachineActor? Traktor { get; private set; }

    /// <summary>Új épület 3D makettjének lerakása a pályára.</summary>
    public void HozzaadEpulet(FarmMap map, string nev, CsempePoz poz, int szelesseg, int melyseg)
    {
        Node3D ep = MakettHouses.EpitsEpulet(_craft, map, nev, poz, szelesseg, melyseg, new Color(0.86f, 0.78f, 0.64f), new Color(0.68f, 0.28f, 0.18f), 1.15f);
        AddChild(ep);
        _lod.Regisztral(ep);
    }

    /// <summary>Frissíti a holtsávos LOD-vezérlőt a kamera pozíciója alapján (6.8).</summary>
    public void FrissitLod(Vector3 kameraPoz) => _lod.Frissit(kameraPoz);

    private void Tisztit()
    {
        _lod.Torol();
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
        _craft.Dispose();
        _pool.Dispose();
    }
}
