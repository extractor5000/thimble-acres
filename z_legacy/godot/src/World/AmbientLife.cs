using Godot;
using ThimbleAcres.Sim;

namespace ThimbleAcres.World;

/// <summary>
/// Könnyűsúlyú élővilág-animáció (köröző madarak az égen, eső/vihar alatti visszahúzódás — PLAN 8.1, 8.8).
/// </summary>
public partial class AmbientLife : Node3D
{
    private readonly List<MeshInstance3D> _madarak = [];
    private float _ido;

    /// <inheritdoc />
    public override void _Ready()
    {
        var madarMesh = new BoxMesh { Size = new Vector3(0.35f, 0.06f, 0.14f) };
        var mat = new StandardMaterial3D { AlbedoColor = new Color(0.22f, 0.22f, 0.24f), Roughness = 0.9f };

        for (int i = 0; i < 5; i++)
        {
            var m = new MeshInstance3D { Name = $"Bird_{i}", Mesh = madarMesh, MaterialOverride = mat };
            AddChild(m);
            _madarak.Add(m);
        }
    }

    /// <summary>Frissíti a madarak körözését (viharban/esőben elrejtőznek — 8.8.2).</summary>
    public void Frissit(float dt, IdojarasTipus ido)
    {
        bool lathato = ido is not IdojarasTipus.Vihar and not IdojarasTipus.Jeg and not IdojarasTipus.Eso;
        Visible = lathato;
        if (!lathato) return;

        _ido += dt * 0.45f;
        for (int i = 0; i < _madarak.Count; i++)
        {
            float szog = _ido + i * 1.25f;
            float r = 7.5f + i * 1.4f;
            _madarak[i].Position = new Vector3(MathF.Cos(szog) * r, 5.5f + (i % 3) * 0.8f, MathF.Sin(szog) * r);
            _madarak[i].Rotation = new Vector3(0f, -szog, 0f);
        }
    }
}
