using Godot;
using ThimbleAcres.Sim;

namespace ThimbleAcres.World;

/// <summary>
/// Mozgó 3D traktor/kombájn szereplő, amely A* útvonalon halad a cél-táblához,
/// menetirányba fordul, és odaérve végrehajtja a munka-visszahívást (szántás/vetés/locsolás/aratás).
/// </summary>
public partial class MachineActor : Node3D
{
    private readonly Queue<Vector3> _celPontok = new();
    private Action? _munkaKesz;
    private float _sebesseg = 4.2f;

    /// <summary>Igaz, ha a gép éppen úton van.</summary>
    public bool Mozog => _celPontok.Count > 0;

    /// <summary>Elindítja a gépet az A* csempe-útvonalon, és érkezéskor lefuttatja a <paramref name="erkezeskor"/> akciót.</summary>
    public void InditUtvonal(FarmMap map, CsempePoz[] ut, Action? erkezeskor = null)
    {
        ArgumentNullException.ThrowIfNull(map);
        _celPontok.Clear();
        _munkaKesz = erkezeskor;

        foreach (CsempePoz c in ut)
        {
            VilagPoz vp = c.VilagKozepe;
            float y = (float)map.Magassag(vp.X, vp.Z);
            _celPontok.Enqueue(new Vector3((float)vp.X, y, (float)vp.Z));
        }

        if (_celPontok.Count == 0)
        {
            _munkaKesz?.Invoke();
            _munkaKesz = null;
        }
    }

    /// <inheritdoc />
    public override void _Process(double delta)
    {
        if (_celPontok.Count == 0)
        {
            return;
        }

        Vector3 cel = _celPontok.Peek();
        Vector3 diff = cel - Position;
        float tav = diff.Length();
        float lepes = _sebesseg * (float)delta;

        if (tav > 0.02f)
        {
            float celYaw = MathF.Atan2(diff.X, diff.Z);
            Rotation = new Vector3(0f, Mathf.LerpAngle(Rotation.Y, celYaw, Math.Min(1f, (float)delta * 10f)), 0f);
        }

        if (lepes >= tav)
        {
            Position = cel;
            _celPontok.Dequeue();
            if (_celPontok.Count == 0)
            {
                Action? cb = _munkaKesz;
                _munkaKesz = null;
                cb?.Invoke();
            }
        }
        else
        {
            Position += diff.Normalized() * lepes;
        }
    }
}
