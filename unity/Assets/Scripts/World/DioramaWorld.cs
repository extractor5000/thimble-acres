using System;
using ThimbleAcres.Sim;
using ThimbleAcres.Unity.World.Makett;
using UnityEngine;

namespace ThimbleAcres.Unity.World
{
    /// <summary>
    /// A 28×28-as 3D dioráma világ gyökere Unity 6 (URP) alatt:
    /// terep, faragott fa talapzat, Water.shader vízfelület, gyaloghíd,
    /// induló makett-épületek, traktor, 35 évszakos fa és PlotRenderer (PLAN 2.2–2.5).
    /// </summary>
    public sealed class DioramaWorld : MonoBehaviour
    {
        private readonly WorldResourcePool _pool = new WorldResourcePool();
        private readonly LodController _lod = new LodController();
        private PlotRenderer _plotRenderer;

        public GameObject Traktor { get; private set; }
        public PlotRenderer Plots => _plotRenderer;

        private void Start()
        {
            if (transform.childCount == 0)
            {
                FarmMap map = new FarmMap(1337);
                Epits(map, Evszak.Tavasz);
            }
        }

        public void Epits(FarmMap map, Evszak evszak)
        {
            if (map == null)
            {
                throw new ArgumentNullException(nameof(map));
            }

            Tisztit();

            Material litMat = _pool.KeresVagyLetrehozAnyag("vertexLit", () =>
            {
                Shader sh = Shader.Find("ThimbleAcres/URP/VertexColorLit")
                            ?? Shader.Find("Universal Render Pipeline/Lit");
                Material m = new Material(sh);
                m.enableInstancing = true;
                return m;
            });

            Material foliageMat = _pool.KeresVagyLetrehozAnyag($"foliage_{evszak}", () =>
            {
                Shader sh = Shader.Find("ThimbleAcres/URP/Foliage")
                            ?? Shader.Find("ThimbleAcres/URP/VertexColorLit");
                Material m = new Material(sh);
                m.enableInstancing = true;
                m.SetFloat("_Snow", evszak == Evszak.Tel ? 1.0f : 0.0f);
                return m;
            });

            Material vizMat = _pool.KeresVagyLetrehozAnyag($"water_{evszak}", () =>
            {
                Shader sh = Shader.Find("ThimbleAcres/URP/Water")
                            ?? Shader.Find("Universal Render Pipeline/Lit");
                Material m = new Material(sh);
                m.SetFloat("_Ice", evszak == Evszak.Tel ? 1.0f : 0.0f);
                return m;
            });

            // 1. Terep
            GameObject terepGo = new GameObject("Terrain");
            terepGo.transform.SetParent(transform, false);
            terepGo.AddComponent<MeshFilter>().sharedMesh = _pool.RegisztralMesh(TerrainMeshBuilder.EpitsTerep(map, evszak));
            terepGo.AddComponent<MeshRenderer>().sharedMaterial = litMat;

            // 2. Faragott fa talapzat
            ProceduralMeshBuilder mb = new ProceduralMeshBuilder();
            mb.AddBox(Vector3.zero, new Vector3(FarmMap.Meret + 1.2f, 1.4f, FarmMap.Meret + 1.2f), ArtDirection.TalapzatSzin);
            GameObject plinthGo = new GameObject("WoodenPlinth");
            plinthGo.transform.SetParent(transform, false);
            plinthGo.transform.position = new Vector3(0f, -1.42f, 0f);
            plinthGo.AddComponent<MeshFilter>().sharedMesh = _pool.RegisztralMesh(mb.ToMesh("WoodenPlinth"));
            plinthGo.AddComponent<MeshRenderer>().sharedMaterial = litMat;

            // 3. Vízfelület
            mb.Clear();
            float fel = FarmMap.Fel;
            mb.AddQuad(
                new Vector3(-fel, 0f, -fel),
                new Vector3( fel, 0f, -fel),
                new Vector3( fel, 0f,  fel),
                new Vector3(-fel, 0f,  fel),
                ArtDirection.VizSzin(evszak));
            GameObject waterGo = new GameObject("WaterPlane");
            waterGo.transform.SetParent(transform, false);
            waterGo.transform.position = new Vector3(0f, (float)FarmMap.VizSzint, 0f);
            waterGo.AddComponent<MeshFilter>().sharedMesh = _pool.RegisztralMesh(mb.ToMesh("WaterPlane"));
            waterGo.AddComponent<MeshRenderer>().sharedMaterial = vizMat;

            // 4. Gyaloghíd
            mb.Clear();
            mb.AddBox(Vector3.zero, new Vector3((float)map.Hid.Szelesseg, 0.14f, (float)map.Hid.Hossz), ArtDirection.TalapzatSzin);
            GameObject hidGo = new GameObject("FootBridge");
            hidGo.transform.SetParent(transform, false);
            hidGo.transform.position = new Vector3((float)map.Hid.X, 0.22f, (float)map.Hid.Z);
            hidGo.transform.rotation = Quaternion.Euler(0f, (float)(-map.Hid.Szog * Mathf.Rad2Deg), 0f);
            hidGo.AddComponent<MeshFilter>().sharedMesh = _pool.RegisztralMesh(mb.ToMesh("FootBridge"));
            hidGo.AddComponent<MeshRenderer>().sharedMaterial = litMat;

            // 5. Induló makett-épületek
            HozzaadMakett(MakettHouses.EpitsEpulet(_pool, litMat, map, "Tanyahaz", new CsempePoz(11, 11), 3, 2, new Color(0.93f, 0.90f, 0.82f), new Color(0.72f, 0.28f, 0.18f), 1.35f));
            HozzaadMakett(MakettHouses.EpitsEpulet(_pool, litMat, map, "Gepszin", new CsempePoz(16, 12), 5, 2, new Color(0.56f, 0.42f, 0.28f), new Color(0.45f, 0.24f, 0.16f), 1.15f));
            HozzaadMakett(MakettHouses.EpitsEpulet(_pool, litMat, map, "Tyukol", map.Indulo.Tyuk, 3, 3, new Color(0.82f, 0.72f, 0.54f), new Color(0.62f, 0.30f, 0.18f), 0.90f));

            // 6. Induló traktor
            VilagPoz park = new CsempePoz(FarmMap.ParkI, FarmMap.ParkJ).VilagKozepe;
            Traktor = MakettEntities.EpitsGep(_pool, litMat, GepTipus.Traktor, new Vector3((float)park.X, (float)map.Magassag(park.X, park.Z), (float)park.Z));
            Traktor.transform.SetParent(transform, true);

            // 7. 35 procedurális évszakos fa
            CsempeTipus[] racs = map.AlapRacs();
            int fak = 0;
            for (int idx = 0; idx < 220 && fak < 35; idx++)
            {
                int ci = (int)(FarmMap.Mix(map.Seed + idx, 101) % (uint)FarmMap.Meret);
                int cj = (int)(FarmMap.Mix(map.Seed + idx, 103) % (uint)FarmMap.Meret);
                CsempeTipus c = racs[cj * FarmMap.Meret + ci];
                if (c != CsempeTipus.Domb && !(c == CsempeTipus.Szabad && (ci < 4 || ci > 23 || cj < 4 || cj > 23)))
                {
                    continue;
                }

                float fx = ci - FarmMap.Fel + 0.5f;
                float fz = cj - FarmMap.Fel + 0.5f;
                float fy = (float)map.Magassag(fx, fz);
                float sk = 0.85f + (FarmMap.Mix(idx, 107) % 45u) / 100f;
                HozzaadMakett(MakettFlora.EpitsFa(_pool, foliageMat, new Vector3(fx, fy, fz), evszak, sk));
                fak++;
            }

            // 8. PlotRenderer
            GameObject plotsGo = new GameObject("PlotRenderer");
            plotsGo.transform.SetParent(transform, false);
            _plotRenderer = plotsGo.AddComponent<PlotRenderer>();
            _plotRenderer.Inicializal(_pool, litMat, foliageMat);
        }

        public void FrissitLod(Vector3 kameraPoz) => _lod.Frissit(kameraPoz);

        private void HozzaadMakett(GameObject go)
        {
            go.transform.SetParent(transform, true);
            _lod.Regisztral(go);
        }

        private void Tisztit()
        {
            _lod.Torol();
            for (int i = transform.childCount - 1; i >= 0; i--)
            {
                Destroy(transform.GetChild(i).gameObject);
            }

            _pool.FelszabaditMindent();
        }

        private void OnDestroy() => _pool.Dispose();
    }
}
