using Godot;
using ThimbleAcres.Sim;

namespace ThimbleAcres.World.Fx;

/// <summary>
/// Időjárási részecske-effektek (eső, hó, jégeső) kamera-követő dobozban,
/// grafikai profil szerinti részecske-költségvetéssel (PLAN 7.3, 7.7).
/// </summary>
public partial class WeatherFx : Node3D
{
    private GpuParticles3D? _eso;
    private GpuParticles3D? _ho;

    /// <summary>Csökkentett mozgás mód (villámlás tompítása — 7.10.3).</summary>
    public bool CsokkentettMozgas { get; set; }

    /// <inheritdoc />
    public override void _Ready()
    {
        float skála = RenderQualityManager.Aktualis switch
        {
            GrafikaiProfil.Alacsony => 0.25f,
            GrafikaiProfil.Kozepes => 0.60f,
            _ => 1.0f
        };

        _eso = KeszitReszecske("RainParticles", (int)(400 * skála), new Color(0.72f, 0.84f, 0.96f, 0.65f), new Vector3(0.02f, 0.35f, 0.02f), 14f);
        _ho = KeszitReszecske("SnowParticles", (int)(260 * skála), new Color(0.95f, 0.97f, 1.0f, 0.85f), new Vector3(0.08f, 0.08f, 0.08f), 2.5f);

        AddChild(_eso);
        AddChild(_ho);
    }

    /// <summary>Frissíti az aktív időjárási részecskéket és a kamera-követő pozíciót.</summary>
    public void Frissit(IdojarasTipus ido, Vector3 kameraPoz)
    {
        Position = new Vector3(kameraPoz.X, 10f, kameraPoz.Z);
        if (_eso is not null)
        {
            _eso.Emitting = ido is IdojarasTipus.Eso or IdojarasTipus.Vihar or IdojarasTipus.Jeg;
        }

        if (_ho is not null)
        {
            _ho.Emitting = ido == IdojarasTipus.Ho;
        }
    }

    private static GpuParticles3D KeszitReszecske(string nev, int db, Color szin, Vector3 meret, float sebesseg)
    {
        var procMat = new ParticleProcessMaterial
        {
            EmissionShape = ParticleProcessMaterial.EmissionShapeEnum.Box,
            EmissionBoxExtents = new Vector3(12f, 1f, 12f),
            Direction = new Vector3(0f, -1f, 0f),
            Spread = 5f,
            InitialVelocityMin = sebesseg,
            InitialVelocityMax = sebesseg * 1.2f,
            Gravity = new Vector3(0f, -2f, 0f)
        };

        var mesh = new BoxMesh
        {
            Size = meret,
            Material = new StandardMaterial3D
            {
                AlbedoColor = szin,
                Transparency = BaseMaterial3D.TransparencyEnum.Alpha,
                ShadingMode = BaseMaterial3D.ShadingModeEnum.Unshaded
            }
        };

        return new GpuParticles3D
        {
            Name = nev,
            Amount = Math.Max(16, db),
            Lifetime = 1.4,
            Emitting = false,
            ProcessMaterial = procMat,
            DrawPass1 = mesh
        };
    }
}
