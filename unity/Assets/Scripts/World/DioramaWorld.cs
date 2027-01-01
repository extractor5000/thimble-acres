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

            // 2. Faragott fa talapzat (szorosan illeszkedik a terep szoknyájához, nincs rés!)
            ProceduralMeshBuilder mb = new ProceduralMeshBuilder();
            mb.AddBox(Vector3.zero, new Vector3(FarmMap.Meret + 0.8f, 1.1f, FarmMap.Meret + 0.8f), ArtDirection.TalapzatSzin);
            GameObject plinthGo = new GameObject("WoodenPlinth");
            plinthGo.transform.SetParent(transform, false);
            plinthGo.transform.position = new Vector3(0f, -1.35f, 0f);
            plinthGo.AddComponent<MeshFilter>().sharedMesh = _pool.RegisztralMesh(mb.ToMesh("WoodenPlinth"));
            plinthGo.AddComponent<MeshRenderer>().sharedMaterial = litMat;

            // 3. Vízfelület + 3D víz-keresztmetszet oldalfalak a dioráma 4 szélén (teljes térfogatú víz!)
            mb.Clear();
            float fel = FarmMap.Fel - 0.02f;
            float vizY = (float)FarmMap.VizSzint;
            Color vizCol = ArtDirection.VizSzin(evszak);
            mb.AddQuad(
                new Vector3(-fel, vizY, -fel),
                new Vector3( fel, vizY, -fel),
                new Vector3( fel, vizY,  fel),
                new Vector3(-fel, vizY,  fel),
                vizCol);

            // Víz keresztmetszet-falak a 4 szélen ott, ahol a meder a vízszint alatt van
            int vizN = FarmMap.Meret * 3;
            float vLepes = (fel * 2f) / vizN;
            for (int i = 0; i < vizN; i++)
            {
                float a = -fel + i * vLepes;
                float b = a + vLepes;

                // -Z szél
                float yA = Mathf.Min((float)map.Magassag(a, -fel), vizY);
                float yB = Mathf.Min((float)map.Magassag(b, -fel), vizY);
                if (yA < vizY - 0.005f || yB < vizY - 0.005f)
                    mb.AddQuad(new Vector3(a, yA, -fel), new Vector3(b, yB, -fel), new Vector3(b, vizY, -fel), new Vector3(a, vizY, -fel), vizCol);

                // +Z szél
                yA = Mathf.Min((float)map.Magassag(a, fel), vizY);
                yB = Mathf.Min((float)map.Magassag(b, fel), vizY);
                if (yA < vizY - 0.005f || yB < vizY - 0.005f)
                    mb.AddQuad(new Vector3(b, yB, fel), new Vector3(a, yA, fel), new Vector3(a, vizY, fel), new Vector3(b, vizY, fel), vizCol);

                // -X szél
                yA = Mathf.Min((float)map.Magassag(-fel, a), vizY);
                yB = Mathf.Min((float)map.Magassag(-fel, b), vizY);
                if (yA < vizY - 0.005f || yB < vizY - 0.005f)
                    mb.AddQuad(new Vector3(-fel, yB, b), new Vector3(-fel, yA, a), new Vector3(-fel, vizY, a), new Vector3(-fel, vizY, b), vizCol);

                // +X szél
                yA = Mathf.Min((float)map.Magassag(fel, a), vizY);
                yB = Mathf.Min((float)map.Magassag(fel, b), vizY);
                if (yA < vizY - 0.005f || yB < vizY - 0.005f)
                    mb.AddQuad(new Vector3(fel, yA, a), new Vector3(fel, yB, b), new Vector3(fel, vizY, b), new Vector3(fel, vizY, a), vizCol);
            }

            GameObject waterGo = new GameObject("WaterPlane");
            waterGo.transform.SetParent(transform, false);
            waterGo.transform.position = Vector3.zero;
            waterGo.AddComponent<MeshFilter>().sharedMesh = _pool.RegisztralMesh(mb.ToMesh("WaterVolume"));
            waterGo.AddComponent<MeshRenderer>().sharedMaterial = vizMat;

            // 4. Részletes deszkás gyaloghíd korláttal és kő hídfőkkel
            mb.Clear();
            float hw = (float)map.Hid.Szelesseg;
            float hl = (float)map.Hid.Hossz;
            Color deszka1 = new Color(0.54f, 0.36f, 0.21f);
            Color deszka2 = new Color(0.46f, 0.30f, 0.17f);
            Color oszlop = new Color(0.36f, 0.22f, 0.12f);
            Color hidoKo = new Color(0.48f, 0.46f, 0.43f);

            int deszkak = Mathf.Max(6, Mathf.RoundToInt(hl * 4f));
            float lepesZ = hl / deszkak;
            for (int d = 0; d < deszkak; d++)
            {
                float z = -hl * 0.5f + (d + 0.5f) * lepesZ;
                mb.AddBox(new Vector3(0f, 0.04f, z), new Vector3(hw, 0.08f, lepesZ * 0.84f), (d % 2 == 0) ? deszka1 : deszka2);
            }

            // Oldalsó gerendák, korlátoszlopok és kétsoros korlát
            mb.AddBox(new Vector3(-hw * 0.44f, -0.02f, 0f), new Vector3(0.08f, 0.09f, hl + 0.12f), oszlop);
            mb.AddBox(new Vector3( hw * 0.44f, -0.02f, 0f), new Vector3(0.08f, 0.09f, hl + 0.12f), oszlop);
            for (int p = 0; p <= 3; p++)
            {
                float pz = Mathf.Lerp(-hl * 0.46f, hl * 0.46f, p / 3f);
                mb.AddBox(new Vector3(-hw * 0.46f, 0.26f, pz), new Vector3(0.07f, 0.44f, 0.07f), oszlop);
                mb.AddBox(new Vector3( hw * 0.46f, 0.26f, pz), new Vector3(0.07f, 0.44f, 0.07f), oszlop);
            }
            mb.AddBox(new Vector3(-hw * 0.46f, 0.44f, 0f), new Vector3(0.06f, 0.06f, hl), deszka1);
            mb.AddBox(new Vector3( hw * 0.46f, 0.44f, 0f), new Vector3(0.06f, 0.06f, hl), deszka1);
            mb.AddBox(new Vector3(-hw * 0.46f, 0.26f, 0f), new Vector3(0.05f, 0.05f, hl), deszka2);
            mb.AddBox(new Vector3( hw * 0.46f, 0.26f, 0f), new Vector3(0.05f, 0.05f, hl), deszka2);
            mb.AddBox(new Vector3(0f, -0.10f, -hl * 0.5f), new Vector3(hw + 0.22f, 0.26f, 0.28f), hidoKo);
            mb.AddBox(new Vector3(0f, -0.10f,  hl * 0.5f), new Vector3(hw + 0.22f, 0.26f, 0.28f), hidoKo);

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
