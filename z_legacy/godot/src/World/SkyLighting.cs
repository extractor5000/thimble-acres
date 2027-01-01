using Godot;
using ThimbleAcres.Sim;

namespace ThimbleAcres.World;

/// <summary>
/// Dinamikus égbolt (ProceduralSkyMaterial), napszak/évszak világítás, PSSM 2-Splits árnyékok,
/// ACES tonemapping, finom Glow és légköri köd (PLAN 5.2).
/// </summary>
public partial class SkyLighting : Node3D
{
    private DirectionalLight3D? _nap;
    private WorldEnvironment? _kornyezet;
    private ProceduralSkyMaterial? _egboltAnyag;

    /// <summary>Aktuális napszak [0.0, 1.0) (0.25 = reggel, 0.5 = dél, 0.75 = alkony, 0.0 = éjfél).</summary>
    public float Napszak { get; private set; } = 0.42f;

    /// <summary>Igaz, ha alkonyat vagy éjszaka van (NightLights-hoz).</summary>
    public bool EjszakaE => Napszak < 0.24f || Napszak > 0.76f;

    /// <inheritdoc />
    public override void _Ready()
    {
        _egboltAnyag = new ProceduralSkyMaterial
        {
            SkyTopColor = new Color(0.28f, 0.54f, 0.86f),
            SkyHorizonColor = new Color(0.75f, 0.84f, 0.92f),
            GroundBottomColor = new Color(0.22f, 0.20f, 0.16f),
            GroundHorizonColor = new Color(0.62f, 0.66f, 0.58f)
        };

        var env = new Godot.Environment
        {
            BackgroundMode = Godot.Environment.BGMode.Sky,
            Sky = new Sky { SkyMaterial = _egboltAnyag },
            AmbientLightSource = Godot.Environment.AmbientSource.Sky,
            AmbientLightSkyContribution = 0.42f,
            TonemapMode = Godot.Environment.ToneMapper.Aces,
            TonemapExposure = 0.82f,
            GlowEnabled = true,
            GlowIntensity = 0.20f,
            GlowBloom = 0.02f,
            FogEnabled = true,
            FogDensity = 0.003f,
            FogLightColor = new Color(0.76f, 0.82f, 0.88f)
        };

        _kornyezet = new WorldEnvironment { Name = "WorldEnvironment", Environment = env };
        AddChild(_kornyezet);

        _nap = new DirectionalLight3D
        {
            Name = "SunLight",
            ShadowEnabled = true,
            DirectionalShadowMode = DirectionalLight3D.ShadowMode.Parallel2Splits,
            DirectionalShadowMaxDistance = 60.0f,
            ShadowBias = 0.04f,
            ShadowNormalBias = 1.5f
        };
        AddChild(_nap);

        Frissit(Napszak, Evszak.Tavasz);
    }

    /// <summary>Frissíti a nap/hold ívet és az évszakos színvilágot.</summary>
    public void Frissit(float napszak, Evszak evszak)
    {
        Napszak = napszak - MathF.Floor(napszak);
        if (_nap is null || _egboltAnyag is null)
        {
            return;
        }

        float szog = (Napszak - 0.25f) * MathF.Tau;
        float magassag = MathF.Sin(szog);
        bool nappal = magassag >= -0.05f;

        float pitch = nappal
            ? -Mathf.Clamp(magassag * 1.15f + 0.15f, 0.12f, 1.35f)
            : -0.45f;
        _nap.Rotation = new Vector3(pitch, -0.65f + Napszak * 0.8f, 0f);

        Color evszakNap = evszak switch
        {
            Evszak.Tavasz => new Color(1.0f, 0.97f, 0.90f),
            Evszak.Nyar => new Color(1.0f, 0.95f, 0.82f),
            Evszak.Osz => new Color(1.0f, 0.86f, 0.68f),
            Evszak.Tel => new Color(0.88f, 0.93f, 1.0f),
            _ => Colors.White
        };

        if (nappal)
        {
            _nap.LightColor = evszakNap;
            _nap.LightEnergy = Mathf.Clamp(0.45f + magassag * 0.95f, 0.35f, 1.35f);
            _egboltAnyag.SkyTopColor = evszak == Evszak.Tel
                ? new Color(0.36f, 0.48f, 0.64f)
                : new Color(0.26f, 0.54f, 0.86f);
        }
        else
        {
            _nap.LightColor = new Color(0.55f, 0.68f, 0.95f);
            _nap.LightEnergy = 0.28f;
            _egboltAnyag.SkyTopColor = new Color(0.05f, 0.08f, 0.16f);
        }
    }
}
