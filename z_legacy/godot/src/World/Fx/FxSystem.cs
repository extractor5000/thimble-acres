using Godot;

namespace ThimbleAcres.World.Fx;

/// <summary>Játékmeneti részecske-típusok (PLAN 7.4).</summary>
public enum FxTipus
{
    /// <summary>Építkezési / bontási porfelhő.</summary>
    Por,
    /// <summary>Eladási aranyérmék.</summary>
    Erme,
    /// <summary>Barátság-szívecskék.</summary>
    Sziv,
    /// <summary>Lerobbant gép koromfüstje.</summary>
    Korom,
    /// <summary>Aratási pelyva.</summary>
    Pelyva,
    /// <summary>Locsolási kék vízcsepp-permet.</summary>
    VizPermet
}

/// <summary>
/// Előre allokált játékmeneti részecske-rendszer (por, érme, szív, korom, pelyva — PLAN 7.4, 7.7).
/// </summary>
public partial class FxSystem : Node3D
{
    private readonly List<GpuParticles3D> _pool = [];
    private int _kurzor;

    /// <inheritdoc />
    public override void _Ready()
    {
        for (int i = 0; i < 8; i++)
        {
            var p = new GpuParticles3D
            {
                Name = $"FxBurst_{i}",
                Amount = 16,
                Lifetime = 0.9,
                OneShot = true,
                Explosiveness = 0.9f,
                Emitting = false,
                ProcessMaterial = new ParticleProcessMaterial
                {
                    Direction = new Vector3(0f, 1f, 0f),
                    Spread = 55f,
                    InitialVelocityMin = 1.2f,
                    InitialVelocityMax = 2.8f,
                    Gravity = new Vector3(0f, -4.5f, 0f)
                },
                DrawPass1 = new BoxMesh { Size = new Vector3(0.10f, 0.10f, 0.10f) }
            };
            AddChild(p);
            _pool.Add(p);
        }
    }

    /// <summary>Elindít egy rövid részecske-kitörést a megadott világpozíción.</summary>
    public void Indit(FxTipus tipus, Vector3 poz)
    {
        if (_pool.Count == 0)
        {
            return;
        }

        GpuParticles3D p = _pool[_kurzor++ % _pool.Count];
        p.GlobalPosition = poz;

        Color szin = tipus switch
        {
            FxTipus.Erme => new Color(0.96f, 0.80f, 0.18f),
            FxTipus.Sziv => new Color(0.92f, 0.28f, 0.36f),
            FxTipus.Korom => new Color(0.18f, 0.18f, 0.20f),
            FxTipus.Pelyva => new Color(0.88f, 0.76f, 0.34f),
            FxTipus.VizPermet => new Color(0.28f, 0.68f, 0.96f),
            _ => new Color(0.76f, 0.68f, 0.56f)
        };

        if (p.DrawPass1 is BoxMesh bm)
        {
            bm.Material = new StandardMaterial3D { AlbedoColor = szin, ShadingMode = BaseMaterial3D.ShadingModeEnum.Unshaded };
        }

        p.Restart();
        p.Emitting = true;
    }
}
