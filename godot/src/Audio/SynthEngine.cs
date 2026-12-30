using Godot;

namespace ThimbleAcres.Audio;

/// <summary>Alap DSP oszcillátor hullámformák (PLAN 9.1.2).</summary>
public enum Hullamforma
{
    /// <summary>Tiszta szinusz.</summary>
    Szinusz,
    /// <summary>Háromszög (lágy fafúvós/zongora jelleg).</summary>
    Haromszog,
    /// <summary>Négyszög.</summary>
    Negyszog,
    /// <summary>Fehér zaj (eső, szél, aratás).</summary>
    Zaj
}

/// <summary>
/// Valós idejű, allokációmentes 16-csatornás C# DSP szintetizátor
/// AudioStreamGenerator-ra (44 100 Hz, 0.1 s buffer, lágy tanh limiter — PLAN 9.1, 9.5).
/// </summary>
public partial class SynthEngine : Node
{
    /// <summary>Mintavételezési frekvencia (44 100 Hz).</summary>
    public const int Mintavetel = 44100;

    /// <summary>Előre allokált polifónia (16 hangcsatorna, 0 GC allokáció — 9.5.2).</summary>
    public const int MaxHang = 16;

    private struct Hang
    {
        public bool Aktiv;
        public Hullamforma Forma;
        public float Frekvencia;
        public float Fazis;
        public float Hangero;
        public float Pan;
        public float Eltelt;
        public float Attack;
        public float Release;
        public float Hossz;
    }

    private readonly Hang[] _hangok = new Hang[MaxHang];
    private AudioStreamPlayer? _lejatszo;
    private AudioStreamGeneratorPlayback? _playback;
    private uint _zajAllapot = 0x12345678u;
    private int _kovetkezoCsatorna;

    /// <summary>Fő hangerő [0.0, 1.0].</summary>
    public float FoHangero { get; set; } = 0.7f;

    /// <summary>Némítás kapcsoló.</summary>
    public bool Nemitva { get; set; }

    /// <inheritdoc />
    public override void _Ready()
    {
        var gen = new AudioStreamGenerator
        {
            MixRate = Mintavetel,
            BufferLength = 0.1f
        };

        _lejatszo = new AudioStreamPlayer { Name = "DspPlayer", Stream = gen };
        AddChild(_lejatszo);
        _lejatszo.Play();
        _playback = _lejatszo.GetStreamPlayback() as AudioStreamGeneratorPlayback;
    }

    /// <summary>Elindít egy procedurális hangot a következő szabad (vagy legrégebbi) csatornán.</summary>
    public void Lejatszik(Hullamforma forma, float frekvencia, float hossz, float hangero = 0.25f, float attack = 0.01f, float release = 0.08f, float pan = 0f)
    {
        if (Nemitva || FoHangero <= 0.001f)
        {
            return;
        }

        int idx = _kovetkezoCsatorna++ % MaxHang;
        _hangok[idx] = new Hang
        {
            Aktiv = true,
            Forma = forma,
            Frekvencia = Math.Clamp(frekvencia, 20f, 12000f),
            Fazis = 0f,
            Hangero = Math.Clamp(hangero, 0f, 1f),
            Pan = Math.Clamp(pan, -1f, 1f),
            Eltelt = 0f,
            Attack = Math.Max(0.002f, attack),
            Release = Math.Max(0.01f, release),
            Hossz = Math.Max(0.02f, hossz)
        };
    }

    /// <inheritdoc />
    public override void _Process(double delta)
    {
        if (_playback is null)
        {
            return;
        }

        int elerheto = _playback.GetFramesAvailable();
        if (elerheto <= 0)
        {
            return;
        }

        const float dt = 1.0f / Mintavetel;
        float gain = Nemitva ? 0f : FoHangero;

        for (int i = 0; i < elerheto; i++)
        {
            float bal = 0f;
            float jobb = 0f;

            for (int v = 0; v < MaxHang; v++)
            {
                if (!_hangok[v].Aktiv)
                {
                    continue;
                }

                ref Hang h = ref _hangok[v];
                h.Eltelt += dt;
                if (h.Eltelt >= h.Hossz)
                {
                    h.Aktiv = false;
                    continue;
                }

                float env = 1f;
                if (h.Eltelt < h.Attack)
                {
                    env = h.Eltelt / h.Attack;
                }
                else if (h.Eltelt > h.Hossz - h.Release)
                {
                    env = Math.Max(0f, (h.Hossz - h.Eltelt) / h.Release);
                }

                float minta = MintazOszcillator(ref h);
                float kimenet = minta * env * h.Hangero * gain;
                bal += kimenet * (1f - Math.Max(0f, h.Pan));
                jobb += kimenet * (1f + Math.Min(0f, h.Pan));
            }

            // Lágy tanh limiter + NaN védelem (9.1.5, 9.5.4)
            bal = float.IsFinite(bal) ? MathF.Tanh(bal) : 0f;
            jobb = float.IsFinite(jobb) ? MathF.Tanh(jobb) : 0f;
            _playback.PushFrame(new Vector2(bal, jobb));
        }
    }

    private float MintazOszcillator(ref Hang h)
    {
        h.Fazis += h.Frekvencia / Mintavetel;
        if (h.Fazis >= 1f) h.Fazis -= 1f;

        return h.Forma switch
        {
            Hullamforma.Szinusz => MathF.Sin(h.Fazis * MathF.Tau),
            Hullamforma.Haromszog => 1f - 4f * MathF.Abs(h.Fazis - 0.5f),
            Hullamforma.Negyszog => h.Fazis < 0.5f ? 0.6f : -0.6f,
            Hullamforma.Zaj => KovetkezoZaj(),
            _ => 0f
        };
    }

    private float KovetkezoZaj()
    {
        _zajAllapot ^= _zajAllapot << 13;
        _zajAllapot ^= _zajAllapot >> 17;
        _zajAllapot ^= _zajAllapot << 5;
        return (_zajAllapot / (float)uint.MaxValue) * 2f - 1f;
    }
}
