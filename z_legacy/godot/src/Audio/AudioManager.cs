using Godot;
using ThimbleAcres.Sim;

namespace ThimbleAcres.Audio;

/// <summary>
/// Játékbeli procedurális hangeffektek és évszakos zenelejátszó (PLAN 9.2–9.3).
/// Háttérben is teljes hangerőn fut (nem halkít fókuszvesztéskor).
/// </summary>
public partial class AudioManager : Node
{
    private static readonly float[][] EvszakSkalak =
    [
        [261.63f, 293.66f, 329.63f, 392.00f, 440.00f, 523.25f], // Tavasz (C-dúr pentaton)
        [293.66f, 329.63f, 369.99f, 440.00f, 493.88f, 587.33f], // Nyár (D-dúr pentaton)
        [220.00f, 261.63f, 293.66f, 329.63f, 392.00f, 440.00f], // Ősz (A-moll pentaton)
        [246.94f, 293.66f, 329.63f, 369.99f, 440.00f, 493.88f], // Tél (H-moll pentaton)
    ];

    private SynthEngine? _synth;
    private double _zeneTimer = 1.5;
    private int _hangIndex;

    /// <summary>Zene engedélyezése.</summary>
    public bool ZeneBe { get; set; } = true;

    /// <summary>Aktuális évszak a zenei skálához.</summary>
    public Evszak AktualisEvszak { get; set; } = Evszak.Tavasz;

    /// <inheritdoc />
    public override void _Ready()
    {
        _synth = new SynthEngine { Name = "SynthEngine" };
        AddChild(_synth);
    }

    /// <summary>Lejátszik egy rövid procedurális hangeffektet név alapján (9.2).</summary>
    public void Effekt(string nev)
    {
        if (_synth is null) return;
        switch (nev)
        {
            case "click":
                _synth.Lejatszik(Hullamforma.Szinusz, 680f, 0.05f, 0.16f, 0.004f, 0.03f);
                break;
            case "coin":
                _synth.Lejatszik(Hullamforma.Haromszog, 880f, 0.12f, 0.22f, 0.005f, 0.08f);
                _synth.Lejatszik(Hullamforma.Szinusz, 1318.5f, 0.16f, 0.18f, 0.02f, 0.10f);
                break;
            case "build":
                _synth.Lejatszik(Hullamforma.Zaj, 200f, 0.14f, 0.18f, 0.005f, 0.10f);
                _synth.Lejatszik(Hullamforma.Haromszog, 196f, 0.15f, 0.20f, 0.005f, 0.10f);
                break;
            case "goal":
                _synth.Lejatszik(Hullamforma.Haromszog, 523.25f, 0.20f, 0.22f);
                _synth.Lejatszik(Hullamforma.Haromszog, 659.25f, 0.28f, 0.20f, 0.05f);
                break;
            default:
                _synth.Lejatszik(Hullamforma.Szinusz, 440f, 0.08f, 0.15f);
                break;
        }
    }

    /// <inheritdoc />
    public override void _Process(double delta)
    {
        if (!ZeneBe || _synth is null)
        {
            return;
        }

        _zeneTimer -= delta;
        if (_zeneTimer > 0)
        {
            return;
        }

        float[] skala = EvszakSkalak[(int)AktualisEvszak];
        float freq = skala[_hangIndex++ % skala.Length];
        _synth.Lejatszik(Hullamforma.Haromszog, freq, 0.85f, 0.08f, 0.08f, 0.45f);
        _zeneTimer = 1.45;
    }
}
