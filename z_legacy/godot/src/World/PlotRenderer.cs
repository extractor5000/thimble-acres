using Godot;
using ThimbleAcres.Sim;
using ThimbleAcres.World.Makett;

namespace ThimbleAcres.World;

/// <summary>
/// Szántóföldek 3D megjelenítése: élethű, dús növénycsomók (búzakalász, kukoricacső + széles levelek,
/// zab-buga, napraforgó, paprika), kijelölő keret és élő szellem-előnézet (PLAN 5.3, 6.3.2).
/// </summary>
public partial class PlotRenderer : Node3D
{
    private sealed class TablaNezet
    {
        public required MeshInstance3D Talaj;
        public required MultiMeshInstance3D NovenySorok;
        public AruTipus? UtolsoNoveny;
    }

    private readonly Dictionary<TablaId, TablaNezet> _tablak = [];
    private readonly Dictionary<AruTipus, ArrayMesh> _novenyMeshek = [];
    private StandardMaterial3D? _novenyAnyag;
    private MeshInstance3D? _szellem;
    private StandardMaterial3D? _szellemAnyag;
    private MeshInstance3D? _kijelolo;

    /// <inheritdoc />
    public override void _Ready()
    {
        _novenyAnyag = new StandardMaterial3D
        {
            VertexColorUseAsAlbedo = true,
            Roughness = 0.88f,
            CullMode = BaseMaterial3D.CullModeEnum.Disabled
        };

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

    /// <summary>Szinkronizálja a 3D táblákat és az élethű, fajta-specifikus 3D növénycsomókat.</summary>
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

                int csomoDb = f.Szelesseg * f.Melyseg * 9;
                var mm = new MultiMesh
                {
                    TransformFormat = MultiMesh.TransformFormatEnum.Transform3D,
                    InstanceCount = csomoDb
                };

                var novenyek = new MultiMeshInstance3D
                {
                    Name = $"Crops_{f.Id.Ertek}",
                    Multimesh = mm,
                    MaterialOverride = _novenyAnyag,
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

            if (f.Noveny is null)
            {
                nezet.NovenySorok.Visible = false;
                continue;
            }

            AruTipus fajta = f.Noveny.Value;
            if (nezet.UtolsoNoveny != fajta)
            {
                nezet.NovenySorok.Multimesh.Mesh = KeresVagyEpitsNovenyMesh(fajta);
                nezet.UtolsoNoveny = fajta;
            }

            nezet.NovenySorok.Visible = true;
            float h = Math.Clamp(0.22f + (float)f.Novekedes * 0.85f, 0.22f, 1.07f);
            MultiMesh mmRef = nezet.NovenySorok.Multimesh;
            int idx = 0;

            for (int dj = 0; dj < f.Melyseg; dj++)
            {
                for (int di = 0; di < f.Szelesseg; di++)
                {
                    float bx = f.Poz.I + di - FarmMap.Fel;
                    float bz = f.Poz.J + dj - FarmMap.Fel;
                    for (int sy = 0; sy < 3; sy++)
                    {
                        for (int sx = 0; sx < 3; sx++)
                        {
                            uint hsh = FarmMap.Mix((f.Poz.I + di) * 31 + sx, (f.Poz.J + dj) * 37 + sy);
                            float jx = ((hsh % 100u) / 100f - 0.5f) * 0.14f;
                            float jz = (((hsh >> 8) % 100u) / 100f - 0.5f) * 0.14f;
                            float yaw = ((hsh >> 16) % 360u) * (MathF.PI / 180f);
                            float ox = 0.18f + sx * 0.32f + jx;
                            float oz = 0.18f + sy * 0.32f + jz;

                            var basis = Basis.Identity.Rotated(Vector3.Up, yaw).Scaled(new Vector3(1f, h, 1f));
                            mmRef.SetInstanceTransform(idx++, new Transform3D(basis, new Vector3(bx + ox, 0.07f, bz + oz)));
                        }
                    }
                }
            }
        }
    }

    private ArrayMesh KeresVagyEpitsNovenyMesh(AruTipus fajta)
    {
        if (_novenyMeshek.TryGetValue(fajta, out ArrayMesh? kesz))
        {
            return kesz;
        }

        var st = new SurfaceTool();
        st.Begin(Mesh.PrimitiveType.Triangles);

        if (fajta == AruTipus.Kukorica)
        {
            // Kukorica: magas zöld szár, széles kihajló levelek, sárga kukoricacső, világos címer
            Color szar = new(0.22f, 0.48f, 0.15f);
            Color level = new(0.28f, 0.56f, 0.18f);
            Color cso = new(0.95f, 0.80f, 0.18f);
            Color cimer = new(0.86f, 0.78f, 0.44f);

            MakettCraft.HozzaadDoboz(st, new Vector3(0, 0.45f, 0), new Vector3(0.055f, 0.90f, 0.055f), szar);
            MakettCraft.HozzaadDoboz(st, new Vector3(0.11f, 0.36f, 0), new Vector3(0.22f, 0.03f, 0.07f), level);
            MakettCraft.HozzaadDoboz(st, new Vector3(-0.11f, 0.52f, 0.02f), new Vector3(0.22f, 0.03f, 0.07f), level);
            MakettCraft.HozzaadDoboz(st, new Vector3(0, 0.62f, 0.10f), new Vector3(0.07f, 0.03f, 0.20f), level);
            MakettCraft.HozzaadDoboz(st, new Vector3(0.055f, 0.48f, 0.03f), new Vector3(0.065f, 0.16f, 0.065f), cso);
            MakettCraft.HozzaadDoboz(st, new Vector3(0, 0.96f, 0), new Vector3(0.04f, 0.14f, 0.04f), cimer);
        }
        else if (fajta == AruTipus.Zab)
        {
            // Zab: vékony zöldessárga szálak elágazó, bókoló halvány arany bugákkal
            Color szar = new(0.48f, 0.56f, 0.24f);
            Color buga = new(0.84f, 0.76f, 0.46f);

            ReadOnlySpan<(float X, float Z, float H)> szalak = [(-0.07f, -0.05f, 0.58f), (0.06f, -0.06f, 0.62f), (0f, 0.06f, 0.60f), (-0.05f, 0.05f, 0.55f)];
            foreach ((float x, float z, float sh) in szalak)
            {
                MakettCraft.HozzaadDoboz(st, new Vector3(x, sh * 0.5f, z), new Vector3(0.022f, sh, 0.022f), szar);
                MakettCraft.HozzaadDoboz(st, new Vector3(x + 0.03f, sh + 0.04f, z), new Vector3(0.05f, 0.09f, 0.035f), buga);
                MakettCraft.HozzaadDoboz(st, new Vector3(x - 0.03f, sh + 0.02f, z + 0.02f), new Vector3(0.045f, 0.08f, 0.035f), buga);
            }
        }
        else if (fajta == AruTipus.Napraforgo)
        {
            // Napraforgó: magas zöld szár, széles levelek, nagy sárga szirom + sötétbarna közép
            Color szar = new(0.24f, 0.50f, 0.16f);
            MakettCraft.HozzaadDoboz(st, new Vector3(0, 0.40f, 0), new Vector3(0.045f, 0.80f, 0.045f), szar);
            MakettCraft.HozzaadDoboz(st, new Vector3(0.08f, 0.35f, 0), new Vector3(0.14f, 0.03f, 0.09f), szar.Lightened(0.08f));
            MakettCraft.HozzaadDoboz(st, new Vector3(0, 0.82f, 0), new Vector3(0.22f, 0.22f, 0.05f), new Color(0.96f, 0.76f, 0.10f));
            MakettCraft.HozzaadDoboz(st, new Vector3(0, 0.82f, 0.03f), new Vector3(0.11f, 0.11f, 0.03f), new Color(0.24f, 0.15f, 0.08f));
        }
        else if (fajta == AruTipus.Paprika)
        {
            // Paprika: zöld bokor élénkpiros bogyókkal
            Color bokor = new(0.20f, 0.46f, 0.15f);
            Color piros = new(0.86f, 0.14f, 0.10f);
            MakettCraft.HozzaadDoboz(st, new Vector3(0, 0.20f, 0), new Vector3(0.22f, 0.36f, 0.22f), bokor);
            MakettCraft.HozzaadDoboz(st, new Vector3(0.09f, 0.24f, 0.08f), new Vector3(0.055f, 0.10f, 0.055f), piros);
            MakettCraft.HozzaadDoboz(st, new Vector3(-0.08f, 0.20f, -0.07f), new Vector3(0.055f, 0.10f, 0.055f), piros);
        }
        else if (fajta == AruTipus.Krumpli)
        {
            // Krumpli: bakhátas földhalom + dús sötétzöld lombozat + apró fehér virágok
            MakettCraft.HozzaadDoboz(st, new Vector3(0, 0.05f, 0), new Vector3(0.26f, 0.10f, 0.22f), new Color(0.30f, 0.20f, 0.11f));
            MakettCraft.HozzaadDoboz(st, new Vector3(0, 0.20f, 0), new Vector3(0.24f, 0.22f, 0.24f), new Color(0.18f, 0.44f, 0.14f));
            MakettCraft.HozzaadDoboz(st, new Vector3(0.06f, 0.32f, 0.05f), new Vector3(0.04f, 0.04f, 0.04f), new Color(0.96f, 0.96f, 0.92f));
            MakettCraft.HozzaadDoboz(st, new Vector3(-0.06f, 0.31f, -0.04f), new Vector3(0.04f, 0.04f, 0.04f), new Color(0.96f, 0.96f, 0.92f));
        }
        else if (fajta == AruTipus.Tok)
        {
            // Tök: kúszó zöld indák + kerek narancssárga tök + kis szár
            MakettCraft.HozzaadDoboz(st, new Vector3(0, 0.04f, 0), new Vector3(0.28f, 0.06f, 0.28f), new Color(0.20f, 0.46f, 0.14f));
            MakettCraft.HozzaadDoboz(st, new Vector3(0.02f, 0.14f, 0.02f), new Vector3(0.18f, 0.16f, 0.18f), new Color(0.92f, 0.46f, 0.10f));
            MakettCraft.HozzaadDoboz(st, new Vector3(0.02f, 0.24f, 0.02f), new Vector3(0.035f, 0.06f, 0.035f), new Color(0.24f, 0.38f, 0.12f));
        }
        else if (fajta == AruTipus.Levendula)
        {
            // Levendula: ezüstös-zöld bokor + magas lila virágfüzérek
            MakettCraft.HozzaadDoboz(st, new Vector3(0, 0.14f, 0), new Vector3(0.22f, 0.22f, 0.22f), new Color(0.32f, 0.48f, 0.36f));
            Color lila = new(0.54f, 0.34f, 0.80f);
            ReadOnlySpan<(float X, float Z)> fuzer = [(-0.06f, -0.05f), (0.06f, -0.04f), (0f, 0.01f), (-0.05f, 0.06f), (0.06f, 0.05f)];
            foreach ((float x, float z) in fuzer)
            {
                MakettCraft.HozzaadDoboz(st, new Vector3(x, 0.34f, z), new Vector3(0.035f, 0.22f, 0.035f), lila);
            }
        }
        else if (fajta == AruTipus.Lucerna)
        {
            // Lucerna: dús haragoszöld here-csomó apró liláskék virágokkal
            Color zold = new(0.22f, 0.56f, 0.20f);
            MakettCraft.HozzaadDoboz(st, new Vector3(0, 0.16f, 0), new Vector3(0.26f, 0.28f, 0.26f), zold);
            MakettCraft.HozzaadDoboz(st, new Vector3(0.07f, 0.32f, 0.04f), new Vector3(0.045f, 0.05f, 0.045f), new Color(0.62f, 0.48f, 0.86f));
            MakettCraft.HozzaadDoboz(st, new Vector3(-0.07f, 0.31f, -0.05f), new Vector3(0.045f, 0.05f, 0.045f), new Color(0.62f, 0.48f, 0.86f));
        }
        else
        {
            // Búza (alapértelmezett): dús, 5 szálas csomó zöldes-aranyszínű szárral és telt arany kalásszal
            Color szar = new(0.68f, 0.62f, 0.24f);
            Color kalasz = new(0.90f, 0.72f, 0.20f);
            ReadOnlySpan<(float X, float Z, float H)> szalak =
            [
                (-0.08f, -0.06f, 0.50f),
                (0.08f, -0.05f, 0.54f),
                (0.0f, 0.0f, 0.58f),
                (-0.06f, 0.07f, 0.52f),
                (0.07f, 0.06f, 0.49f)
            ];

            foreach ((float x, float z, float sh) in szalak)
            {
                MakettCraft.HozzaadDoboz(st, new Vector3(x, sh * 0.46f, z), new Vector3(0.022f, sh * 0.92f, 0.022f), szar);
                MakettCraft.HozzaadDoboz(st, new Vector3(x + 0.015f, sh, z), new Vector3(0.048f, 0.16f, 0.048f), kalasz);
            }
        }

        st.GenerateNormals();
        ArrayMesh mesh = st.Commit();
        _novenyMeshek[fajta] = mesh;
        return mesh;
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
