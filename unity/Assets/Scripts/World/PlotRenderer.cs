using System.Collections.Generic;
using ThimbleAcres.Sim;
using UnityEngine;

namespace ThimbleAcres.Unity.World
{
    /// <summary>
    /// Parcellák és növények valós idejű megjelenítője (szántás, vetés, növekedés, aratás).
    /// Közös Mesh + Material alapú, garantáltan látható és árnyékvető minden kameraszögből.
    /// </summary>
    public sealed class PlotRenderer : MonoBehaviour
    {
        private sealed class TilePlotState
        {
            public GameObject TalajGo;
            public GameObject NovenyGo;
            public bool Vetett;
            public float Novekedes;
        }

        private readonly Dictionary<CsempePoz, TilePlotState> _aktivParcellak = new Dictionary<CsempePoz, TilePlotState>();

        private Mesh _talajMesh;
        private Mesh _novenyMesh;
        private Material _talajMat;
        private Material _novenyMat;

        private void Awake()
        {
            BiztositInicializalva();
        }

        public void Inicializal(WorldResourcePool pool, Material litMat, Material foliageMat)
        {
            ProceduralMeshBuilder mb = new ProceduralMeshBuilder();
            // Barázdált, sötét szántóföld csempe (kissé vastagabb, hogy dombon se tűnjön el a fű alatt)
            Color sotetFold = new Color(0.32f, 0.20f, 0.11f);
            Color barazda = new Color(0.22f, 0.13f, 0.07f);
            mb.AddBox(new Vector3(0f, 0.06f, 0f), new Vector3(0.96f, 0.12f, 0.96f), sotetFold);
            for (int r = -1; r <= 1; r++)
            {
                mb.AddBox(new Vector3(0f, 0.13f, r * 0.27f), new Vector3(0.90f, 0.045f, 0.14f), barazda);
            }
            _talajMesh = pool.RegisztralMesh(mb.ToMesh("PlotSoilTile"));

            mb.Clear();
            Color szar = new Color(0.34f, 0.58f, 0.20f);
            Color kalasz = new Color(0.88f, 0.74f, 0.22f);
            for (int dx = -1; dx <= 1; dx++)
            {
                for (int dz = -1; dz <= 1; dz++)
                {
                    Vector3 baseP = new Vector3(dx * 0.26f, 0f, dz * 0.26f);
                    mb.AddCylinder(baseP, 0.038f, 0.38f, 5, szar);
                    mb.AddCone(baseP + Vector3.up * 0.34f, 0.08f, 0.22f, 5, kalasz);
                }
            }
            _novenyMesh = pool.RegisztralMesh(mb.ToMesh("PlotCropCluster"));

            _talajMat = litMat;
            _novenyMat = foliageMat;
        }

        private void BiztositInicializalva()
        {
            if (_talajMesh != null && _talajMat != null) return;
            Shader litSh = Shader.Find("ThimbleAcres/URP/VertexColorLit") ?? Shader.Find("Universal Render Pipeline/Lit");
            Shader folSh = Shader.Find("ThimbleAcres/URP/Foliage") ?? litSh;
            Material lm = new Material(litSh) { enableInstancing = true };
            Material fm = new Material(folSh) { enableInstancing = true };
            Inicializal(new WorldResourcePool(), lm, fm);
        }

        public bool Szant(CsempePoz poz, FarmMap map)
        {
            BiztositInicializalva();
            if (!poz.BelulVan || _aktivParcellak.ContainsKey(poz)) return false;

            VilagPoz wp = poz.VilagKozepe;
            float y = map != null ? (float)map.Magassag(wp.X, wp.Z) : 0f;

            GameObject talaj = new GameObject($"Plot_{poz.I}_{poz.J}");
            talaj.transform.SetParent(transform, false);
            talaj.transform.position = new Vector3((float)wp.X, y + 0.02f, (float)wp.Z);
            talaj.AddComponent<MeshFilter>().sharedMesh = _talajMesh;
            talaj.AddComponent<MeshRenderer>().sharedMaterial = _talajMat;

            _aktivParcellak[poz] = new TilePlotState { TalajGo = talaj };
            return true;
        }

        public bool Vet(CsempePoz poz, FarmMap map)
        {
            BiztositInicializalva();
            if (!poz.BelulVan) return false;
            if (!_aktivParcellak.TryGetValue(poz, out TilePlotState st))
            {
                Szant(poz, map);
                st = _aktivParcellak[poz];
            }

            if (st.Vetett) return false;

            GameObject noveny = new GameObject($"Crop_{poz.I}_{poz.J}");
            noveny.transform.SetParent(st.TalajGo.transform, false);
            noveny.transform.localPosition = new Vector3(0f, 0.14f, 0f);
            noveny.transform.localScale = new Vector3(1f, 0.25f, 1f);
            noveny.AddComponent<MeshFilter>().sharedMesh = _novenyMesh;
            noveny.AddComponent<MeshRenderer>().sharedMaterial = _novenyMat;

            st.NovenyGo = noveny;
            st.Vetett = true;
            st.Novekedes = 0.25f;
            return true;
        }

        public bool Arat(CsempePoz poz)
        {
            if (!_aktivParcellak.TryGetValue(poz, out TilePlotState st) || !st.Vetett)
            {
                return false;
            }

            if (st.NovenyGo != null)
            {
                Destroy(st.NovenyGo);
                st.NovenyGo = null;
            }

            st.Vetett = false;
            st.Novekedes = 0f;
            return true;
        }

        private void Update()
        {
            float dt = Time.deltaTime;
            if (dt <= 0f || _aktivParcellak.Count == 0) return;

            foreach (TilePlotState st in _aktivParcellak.Values)
            {
                if (st.Vetett && st.Novekedes < 1.0f && st.NovenyGo != null)
                {
                    st.Novekedes = Mathf.Min(1.0f, st.Novekedes + dt * 0.08f);
                    st.NovenyGo.transform.localScale = new Vector3(1f, st.Novekedes, 1f);
                }
            }
        }
    }
}
