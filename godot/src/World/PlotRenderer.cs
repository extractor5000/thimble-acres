using Godot;
using ThimbleAcres.Sim;

namespace ThimbleAcres.World;

/// <summary>
/// Szántóföldek 3D megjelenítése (talajnedvesség, érett arany csillogás) és
/// színkódolt építési szellem-előnézet (PLAN 5.3, 5.6.3).
/// </summary>
public partial class PlotRenderer : Node3D
{
    private readonly Dictionary<TablaId, MeshInstance3D> _tablaMeshek = [];
    private MeshInstance3D? _szellem;
    private StandardMaterial3D? _szellemAnyag;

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
            Mesh = new BoxMesh { Size = new Vector3(1f, 0.08f, 1f) },
            MaterialOverride = _szellemAnyag,
            Visible = false
        };
        AddChild(_szellem);
    }

    /// <summary>Szinkronizálja a 3D táblákat a <see cref="PlotSystem"/> állapotával.</summary>
    public void FrissitTablak(PlotSystem parcellak)
    {
        ArgumentNullException.ThrowIfNull(parcellak);
        foreach (Szantofold f in parcellak.Tablak)
        {
            if (!_tablaMeshek.TryGetValue(f.Id, out MeshInstance3D? mi))
            {
                mi = new MeshInstance3D
                {
                    Name = $"Plot_{f.Id.Ertek}",
                    Mesh = new BoxMesh { Size = new Vector3(f.Szelesseg - 0.08f, 0.06f, f.Melyseg - 0.08f) },
                    MaterialOverride = new StandardMaterial3D { Roughness = 0.95f }
                };
                AddChild(mi);
                _tablaMeshek[f.Id] = mi;
            }

            float cx = f.Poz.I - FarmMap.Fel + f.Szelesseg * 0.5f;
            float cz = f.Poz.J - FarmMap.Fel + f.Melyseg * 0.5f;
            mi.Position = new Vector3(cx, 0.04f, cz);

            if (mi.MaterialOverride is StandardMaterial3D mat)
            {
                float nedv = (float)(f.Nedvesseg / 100.0);
                Color talaj = new Color(0.45f, 0.31f, 0.19f).Lerp(new Color(0.24f, 0.16f, 0.09f), nedv);
                mat.AlbedoColor = f.Erett
                    ? new Color(0.92f, 0.78f, 0.22f)
                    : f.Noveny is not null
                        ? talaj.Lerp(new Color(0.32f, 0.58f, 0.22f), (float)f.Novekedes)
                        : talaj;
            }
        }
    }

    /// <summary>Megjeleníti vagy elrejti a szellem-előnézetet.</summary>
    public void MutatSzellem(CsempePoz poz, int szelesseg, int melyseg, bool ervenyes, bool nincsPenz)
    {
        if (_szellem is null || _szellemAnyag is null)
        {
            return;
        }

        _szellem.Visible = true;
        _szellem.Scale = new Vector3(szelesseg, 1f, melyseg);
        _szellem.Position = new Vector3(poz.I - FarmMap.Fel + szelesseg * 0.5f, 0.09f, poz.J - FarmMap.Fel + melyseg * 0.5f);
        _szellemAnyag.AlbedoColor = ArtDirection.SzellemSzin(ervenyes, nincsPenz);
    }

    /// <summary>Elrejti a szellem-előnézetet.</summary>
    public void ElrejtSzellem()
    {
        if (_szellem is not null)
        {
            _szellem.Visible = false;
        }
    }
}
