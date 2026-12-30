using Godot;
using ThimbleAcres.Sim;

namespace ThimbleAcres.World;

/// <summary>
/// Szántóföldek 3D megjelenítése: barázdált talaj, növekvő 3D növénysorok
/// (búza, napraforgó, paprika, kukorica), kijelölő keret és élő szellem-előnézet (PLAN 5.3, 6.3.2).
/// </summary>
public partial class PlotRenderer : Node3D
{
    private sealed class TablaNezet
    {
        public required MeshInstance3D Talaj;
        public required MultiMeshInstance3D NovenySorok;
    }

    private readonly Dictionary<TablaId, TablaNezet> _tablak = [];
    private MeshInstance3D? _szellem;
    private StandardMaterial3D? _szellemAnyag;
    private MeshInstance3D? _kijelolo;

    /// <inheritdoc />
    public override void _Ready()
    {
        _szellemAnyag = new StandardMaterial3D
        {
            AlbedoColor = ArtDirection.SzellemSzin(ervenyes: true, nincsPenz: false),
            Transparency = BaseMaterial3D.TransparencyEnum.Alpha,
            ShadingMode = BaseMaterial3D.ShadingModeEnum.Unshaded
        };

        _szellem = new MeshInstance3D
        {
            Name = "GhostPreview",
            Mesh = new BoxMesh { Size = new Vector3(1f, 0.10f, 1f) },
            MaterialOverride = _szellemAnyag,
            Visible = false
        };
        AddChild(_szellem);

        _kijelolo = new MeshInstance3D
        {
            Name = "SelectionHighlight",
            Mesh = new BoxMesh { Size = new Vector3(1f, 0.05f, 1f) },
            MaterialOverride = new StandardMaterial3D
            {
                AlbedoColor = new Color(1.0f, 0.90f, 0.25f, 0.35f),
                Transparency = BaseMaterial3D.TransparencyEnum.Alpha,
                ShadingMode = BaseMaterial3D.ShadingModeEnum.Unshaded
            },
            Visible = false
        };
        AddChild(_kijelolo);
    }

    /// <summary>Kiemeli a kijelölt táblát.</summary>
    public void Kijelol(Szantofold? tabla)
    {
        if (_kijelolo is null) return;
        if (tabla is null)
        {
            _kijelolo.Visible = false;
            return;
        }

        _kijelolo.Visible = true;
        _kijelolo.Scale = new Vector3(tabla.Szelesseg + 0.12f, 1f, tabla.Melyseg + 0.12f);
        _kijelolo.Position = new Vector3(tabla.Poz.I - FarmMap.Fel + tabla.Szelesseg * 0.5f, 0.08f, tabla.Poz.J - FarmMap.Fel + tabla.Melyseg * 0.5f);
    }

    /// <summary>Szinkronizálja a 3D táblákat és a növekvő 3D növénysorokat.</summary>
    public void FrissitTablak(PlotSystem parcellak)
    {
        ArgumentNullException.ThrowIfNull(parcellak);
        foreach (Szantofold f in parcellak.Tablak)
        {
            if (!_tablak.TryGetValue(f.Id, out TablaNezet? nezet))
            {
                var talaj = new MeshInstance3D
                {
                    Name = $"Plot_{f.Id.Ertek}",
                    Mesh = new BoxMesh { Size = new Vector3(f.Szelesseg - 0.08f, 0.07f, f.Melyseg - 0.08f) },
                    MaterialOverride = new StandardMaterial3D { Roughness = 0.96f }
                };
                AddChild(talaj);

                int sorDb = f.Szelesseg * f.Melyseg * 4;
                var mm = new MultiMesh
                {
                    TransformFormat = MultiMesh.TransformFormatEnum.Transform3D,
                    InstanceCount = sorDb,
                    Mesh = new CylinderMesh { TopRadius = 0.03f, BottomRadius = 0.06f, Height = 0.65f, RadialSegments = 5 }
                };

                var novenyek = new MultiMeshInstance3D
                {
                    Name = $"Crops_{f.Id.Ertek}",
                    Multimesh = mm,
                    MaterialOverride = new StandardMaterial3D { Roughness = 0.88f },
                    Visible = false
                };
                AddChild(novenyek);

                nezet = new TablaNezet { Talaj = talaj, NovenySorok = novenyek };
                _tablak[f.Id] = nezet;
            }

            float cx = f.Poz.I - FarmMap.Fel + f.Szelesseg * 0.5f;
            float cz = f.Poz.J - FarmMap.Fel + f.Melyseg * 0.5f;
            nezet.Talaj.Position = new Vector3(cx, 0.04f, cz);

            if (nezet.Talaj.MaterialOverride is StandardMaterial3D tMat)
            {
                float nedv = (float)(f.Nedvesseg / 100.0);
                tMat.AlbedoColor = new Color(0.36f, 0.25f, 0.15f).Lerp(new Color(0.18f, 0.12f, 0.07f), nedv);
            }

            // 3D növénysorok magassága és színe növekedés + fajta szerint
            if (f.Noveny is null)
            {
                nezet.NovenySorok.Visible = false;
                continue;
            }

            nezet.NovenySorok.Visible = true;
            float h = Math.Clamp(0.18f + (float)f.Novekedes * 0.95f, 0.18f, 1.15f);
            MultiMesh mmRef = nezet.NovenySorok.Multimesh;
            int idx = 0;
            for (int dj = 0; dj < f.Melyseg; dj++)
            {
                for (int di = 0; di < f.Szelesseg; di++)
                {
                    float bx = f.Poz.I + di - FarmMap.Fel;
                    float bz = f.Poz.J + dj - FarmMap.Fel;
                    for (int s = 0; s < 4; s++)
                    {
                        float ox = (s % 2 == 0) ? 0.28f : 0.72f;
                        float oz = (s < 2) ? 0.28f : 0.72f;
                        var basis = Basis.Identity.Scaled(new Vector3(1f, h, 1f));
                        mmRef.SetInstanceTransform(idx++, new Transform3D(basis, new Vector3(bx + ox, 0.07f + 0.32f * h, bz + oz)));
                    }
                }
            }

            if (nezet.NovenySorok.MaterialOverride is StandardMaterial3D nMat)
            {
                Color zold = new(0.24f, 0.56f, 0.18f);
                Color erettSzin = f.Noveny.Value switch
                {
                    AruTipus.Paprika => new Color(0.84f, 0.18f, 0.14f),
                    AruTipus.Napraforgo => new Color(0.95f, 0.72f, 0.12f),
                    AruTipus.Levendula => new Color(0.56f, 0.38f, 0.78f),
                    _ => new Color(0.90f, 0.74f, 0.22f) // búza / kukorica arany
                };
                nMat.AlbedoColor = zold.Lerp(erettSzin, (float)f.Novekedes);
            }
        }
    }

    /// <summary>Megjeleníti a színkódolt szellem-előnézetet (zöld / piros / sárga).</summary>
    public void MutatSzellem(CsempePoz poz, int szelesseg, int melyseg, bool ervenyes, bool nincsPenz)
    {
        if (_szellem is null || _szellemAnyag is null) return;
        _szellem.Visible = true;
        _szellem.Scale = new Vector3(szelesseg, 1f, melyseg);
        _szellem.Position = new Vector3(poz.I - FarmMap.Fel + szelesseg * 0.5f, 0.10f, poz.J - FarmMap.Fel + melyseg * 0.5f);
        _szellemAnyag.AlbedoColor = ArtDirection.SzellemSzin(ervenyes, nincsPenz);
    }

    /// <summary>Elrejti a szellem-előnézetet.</summary>
    public void ElrejtSzellem()
    {
        if (_szellem is not null) _szellem.Visible = false;
    }
}
