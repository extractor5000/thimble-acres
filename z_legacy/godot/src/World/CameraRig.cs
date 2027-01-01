using Godot;
using ThimbleAcres.Sim;

namespace ThimbleAcres.World;

/// <summary>A 4 választható kameramód (PLAN 8.3).</summary>
public enum KameraMod
{
    /// <summary>Szabad orbit kamera (1).</summary>
    Szabad = 0,
    /// <summary>Gépkövető kamera (2).</summary>
    GepKoveto = 1,
    /// <summary>Filmes automatikus pásztázó kamera (3).</summary>
    Filmes = 2,
    /// <summary>Séta mód a terepen (4).</summary>
    Seta = 3
}

/// <summary>
/// 4 kameramód sima interpolációval, terep-ütközésvédelemmel és kamera-rázkódással (PLAN 8.3, 8.5).
/// Jobb egérgomb: forgatás/döntés, görgő: zoom, WASD/középső gomb: pásztázás, 1–4: módváltás.
/// </summary>
public partial class CameraRig : Node3D
{
    private Camera3D? _kamera;
    private Vector3 _celPont = new(0f, 0.2f, 2.0f);
    private float _yaw = 0.45f;
    private float _pitch = 0.65f;
    private float _tav = 22.0f;
    private bool _forgat;
    private bool _pasztaz;
    private float _razkodas;

    /// <summary>Aktuális kameramód.</summary>
    public KameraMod Mod { get; private set; } = KameraMod.Szabad;

    /// <summary>Csökkentett mozgás mód (rázkódás kikapcsolása — 8.3.5).</summary>
    public bool CsokkentettMozgas { get; set; }

    /// <summary>Követett gép vagy célpont (GepKoveto módhoz).</summary>
    public Node3D? KovetesCel { get; set; }

    /// <summary>Térkép referencia a terep-követéshez és clipping védelemhez.</summary>
    public FarmMap? Map { get; set; }

    /// <inheritdoc />
    public override void _Ready()
    {
        _kamera = new Camera3D
        {
            Name = "MainCamera",
            Fov = 32f,
            Near = 0.3f,
            Far = 220f,
            Current = true
        };
        AddChild(_kamera);
        FrissitTranszform(1.0f);
    }

    /// <summary>Kameramód váltása.</summary>
    public void BeallitMod(KameraMod ujMod) => Mod = ujMod;

    /// <summary>Rövid kamera-rázkódás kiváltása (pl. vihar).</summary>
    public void Razkodas(float ero)
    {
        if (!CsokkentettMozgas)
        {
            _razkodas = Math.Max(_razkodas, ero);
        }
    }

    /// <inheritdoc />
    public override void _UnhandledInput(InputEvent @event)
    {
        if (@event is InputEventKey { Pressed: true, Echo: false } key)
        {
            switch (key.Keycode)
            {
                case Key.Key1: BeallitMod(KameraMod.Szabad); break;
                case Key.Key2: BeallitMod(KameraMod.GepKoveto); break;
                case Key.Key3: BeallitMod(KameraMod.Filmes); break;
                case Key.Key4: BeallitMod(KameraMod.Seta); break;
            }
        }
        else if (@event is InputEventMouseButton mb)
        {
            if (mb.ButtonIndex == MouseButton.Right) _forgat = mb.Pressed;
            else if (mb.ButtonIndex == MouseButton.Middle) _pasztaz = mb.Pressed;
            else if (mb.ButtonIndex == MouseButton.WheelUp && mb.Pressed) _tav = Math.Clamp(_tav - 1.8f, 6f, 44f);
            else if (mb.ButtonIndex == MouseButton.WheelDown && mb.Pressed) _tav = Math.Clamp(_tav + 1.8f, 6f, 44f);
        }
        else if (@event is InputEventMouseMotion mm)
        {
            if (_forgat)
            {
                _yaw -= mm.Relative.X * 0.006f;
                _pitch = Math.Clamp(_pitch + mm.Relative.Y * 0.005f, 0.20f, 1.25f);
            }
            else if (_pasztaz && Mod == KameraMod.Szabad)
            {
                Vector3 jobb = new(MathF.Cos(_yaw), 0f, -MathF.Sin(_yaw));
                Vector3 elore = new(MathF.Sin(_yaw), 0f, MathF.Cos(_yaw));
                float seb = _tav * 0.0018f;
                _celPont += (-jobb * mm.Relative.X - elore * mm.Relative.Y) * seb;
                KorlatozCelPont();
            }
        }
    }

    /// <inheritdoc />
    public override void _Process(double delta)
    {
        float dt = (float)delta;

        if (Mod == KameraMod.Filmes)
        {
            _yaw += dt * 0.14f;
        }
        else if (Mod == KameraMod.GepKoveto && KovetesCel is not null && GodotObject.IsInstanceValid(KovetesCel))
        {
            _celPont = _celPont.Lerp(KovetesCel.GlobalPosition, Math.Min(1f, dt * 4f));
        }
        else
        {
            Vector2 irany = Vector2.Zero;
            if (Input.IsKeyPressed(Key.W) || Input.IsKeyPressed(Key.Up)) irany.Y -= 1f;
            if (Input.IsKeyPressed(Key.S) || Input.IsKeyPressed(Key.Down)) irany.Y += 1f;
            if (Input.IsKeyPressed(Key.A) || Input.IsKeyPressed(Key.Left)) irany.X -= 1f;
            if (Input.IsKeyPressed(Key.D) || Input.IsKeyPressed(Key.Right)) irany.X += 1f;

            if (irany.LengthSquared() > 0f)
            {
                irany = irany.Normalized();
                Vector3 jobb = new(MathF.Cos(_yaw), 0f, -MathF.Sin(_yaw));
                Vector3 elore = new(MathF.Sin(_yaw), 0f, MathF.Cos(_yaw));
                float seb = Mod == KameraMod.Seta ? 5.5f : Math.Max(8f, _tav * 0.55f);
                _celPont += (jobb * irany.X + elore * irany.Y) * seb * dt;
                KorlatozCelPont();
            }
        }

        if (_razkodas > 0f)
        {
            _razkodas = Math.Max(0f, _razkodas - dt * 1.8f);
        }

        FrissitTranszform(Math.Min(1f, dt * 10f));
    }

    private void KorlatozCelPont()
    {
        _celPont.X = Math.Clamp(_celPont.X, -FarmMap.Fel, FarmMap.Fel);
        _celPont.Z = Math.Clamp(_celPont.Z, -FarmMap.Fel, FarmMap.Fel);
        if (Map is not null)
        {
            _celPont.Y = (float)Math.Max(0.0, Map.Magassag(_celPont.X, _celPont.Z));
        }
    }

    private void FrissitTranszform(float t)
    {
        if (_kamera is null) return;

        float tav = Mod == KameraMod.Seta ? 3.2f : _tav;
        float pitch = Mod == KameraMod.Seta ? 0.25f : _pitch;

        Vector3 offset = new(
            MathF.Sin(_yaw) * MathF.Cos(pitch) * tav,
            MathF.Sin(pitch) * tav,
            MathF.Cos(_yaw) * MathF.Cos(pitch) * tav);

        Vector3 cel = _celPont + offset;
        if (Map is not null)
        {
            float minY = (float)Map.Magassag(cel.X, cel.Z) + 0.6f;
            if (cel.Y < minY) cel.Y = minY;
        }

        if (_razkodas > 0.01f)
        {
            cel.Y += MathF.Sin((float)Time.GetTicksMsec() * 0.06f) * _razkodas * 0.2f;
        }

        _kamera.GlobalPosition = _kamera.GlobalPosition.Lerp(cel, t);
        _kamera.LookAt(_celPont + new Vector3(0f, 0.35f, 0f), Vector3.Up);
    }
}
