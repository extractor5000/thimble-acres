using System.Collections.Generic;
using ThimbleAcres.Sim;
using UnityEngine;

namespace ThimbleAcres.Unity.World
{
    /// <summary>
    /// Parcellák és növények GPU Instancing renderelője (Graphics.RenderMeshInstanced)
    /// valós idejű szántás, vetés, növekedés és aratás támogatással (PLAN 2.4).
    /// </summary>
    public sealed class PlotRenderer : MonoBehaviour
    {
        private sealed class TilePlotState
        {
            public bool Vetett;
            public float Novekedes; // 0..1
        }

        private readonly Dictionary<CsempePoz, TilePlotState> _aktivParcellak = new Dictionary<CsempePoz, TilePlotState>();
        private readonly List<Matrix4x4> _talajMatrixok = new List<Matrix4x4>(256);
        private readonly List<Matrix4x4> _novenyMatrixok = new List<Matrix4x4>(512);
        private Matrix4x4[] _talajBuffer = new Matrix4x4[0];
        private Matrix4x4[] _novenyBuffer = new Matrix4x4[0];

        private Mesh _talajMesh;
        private Mesh _novenyMesh;
        private Material _talajMat;
        private Material _novenyMat;
        private FarmMap _map;
        private bool _dirty = true;

        private void Awake()
        {
            if (_talajMesh == null)
            {
                Shader litSh = Shader.Find("ThimbleAcres/URP/VertexColorLit") ?? Shader.Find("Universal Render Pipeline/Lit");
                Shader folSh = Shader.Find("ThimbleAcres/URP/Foliage") ?? litSh;
                Material lm = new Material(litSh) { enableInstancing = true };
                Material fm = new Material(folSh) { enableInstancing = true };
                Inicializal(new WorldResourcePool(), lm, fm);
            }
        }

        public void Inicializal(WorldResourcePool pool, Material litMat, Material foliageMat)
        {
            ProceduralMeshBuilder mb = new ProceduralMeshBuilder();
            // Barázdált szántóföld csempe
            Color sotetFold = new Color(0.32f, 0.20f, 0.11f);
            Color barazda = new Color(0.24f, 0.15f, 0.08f);
            mb.AddBox(new Vector3(0f, 0.03f, 0f), new Vector3(0.94f, 0.06f, 0.94f), sotetFold);
            for (int r = -1; r <= 1; r++)
            {
                mb.AddBox(new Vector3(0f, 0.065f, r * 0.26f), new Vector3(0.88f, 0.035f, 0.12f), barazda);
            }
            _talajMesh = pool.RegisztralMesh(mb.ToMesh("PlotSoilTile"));

            mb.Clear();
            Color szar = new Color(0.34f, 0.58f, 0.20f);
            Color kalasz = new Color(0.86f, 0.72f, 0.22f);
            for (int dx = -1; dx <= 1; dx++)
            {
                for (int dz = -1; dz <= 1; dz++)
                {
                    Vector3 baseP = new Vector3(dx * 0.26f, 0f, dz * 0.26f);
                    mb.AddCylinder(baseP, 0.035f, 0.36f, 5, szar);
                    mb.AddCone(baseP + Vector3.up * 0.32f, 0.075f, 0.20f, 5, kalasz);
                }
            }
            _novenyMesh = pool.RegisztralMesh(mb.ToMesh("PlotCropCluster"));

            _talajMat = litMat;
            _novenyMat = foliageMat;
            if (_talajMat != null) _talajMat.enableInstancing = true;
            if (_novenyMat != null) _novenyMat.enableInstancing = true;
        }

        public bool Szant(CsempePoz poz, FarmMap map)
        {
            _map = map;
            if (!poz.BelulVan) return false;
            if (_aktivParcellak.ContainsKey(poz)) return false;
            _aktivParcellak[poz] = new TilePlotState();
            _dirty = true;
            return true;
        }

        public bool Vet(CsempePoz poz, FarmMap map)
        {
            _map = map;
            if (!poz.BelulVan) return false;
            if (!_aktivParcellak.TryGetValue(poz, out TilePlotState st))
            {
                st = new TilePlotState();
                _aktivParcellak[poz] = st;
            }

            if (st.Vetett) return false;
            st.Vetett = true;
            st.Novekedes = 0.25f;
            _dirty = true;
            return true;
        }

        public bool Arat(CsempePoz poz)
        {
            if (!_aktivParcellak.TryGetValue(poz, out TilePlotState st) || !st.Vetett)
            {
                return false;
            }

            st.Vetett = false;
            st.Novekedes = 0f;
            _dirty = true;
            return true;
        }

        public void JelolPiszkos() => _dirty = true;

        private void Update()
        {
            // Folyamatos növénynövekedés Play módban
            float dt = Time.deltaTime;
            if (dt > 0f && _aktivParcellak.Count > 0)
            {
                foreach (TilePlotState st in _aktivParcellak.Values)
                {
                    if (st.Vetett && st.Novekedes < 1.0f)
                    {
                        st.Novekedes = Mathf.Min(1.0f, st.Novekedes + dt * 0.08f);
                        _dirty = true;
                    }
                }
            }

            if (_dirty && _map != null)
            {
                RebuildBuffers();
            }

            if (_talajMesh != null && _talajMat != null && _talajBuffer.Length > 0)
            {
                RenderParams rp = new RenderParams(_talajMat);
                Graphics.RenderMeshInstanced(rp, _talajMesh, 0, _talajBuffer);
            }

            if (_novenyMesh != null && _novenyMat != null && _novenyBuffer.Length > 0)
            {
                RenderParams rp = new RenderParams(_novenyMat);
                Graphics.RenderMeshInstanced(rp, _novenyMesh, 0, _novenyBuffer);
            }
        }

        private void RebuildBuffers()
        {
            _dirty = false;
            _talajMatrixok.Clear();
            _novenyMatrixok.Clear();

            foreach (KeyValuePair<CsempePoz, TilePlotState> kv in _aktivParcellak)
            {
                VilagPoz wp = kv.Key.VilagKozepe;
                float y = (float)_map.Magassag(wp.X, wp.Z);
                _talajMatrixok.Add(Matrix4x4.TRS(new Vector3((float)wp.X, y + 0.01f, (float)wp.Z), Quaternion.identity, Vector3.one));

                if (kv.Value.Vetett && kv.Value.Novekedes > 0.02f)
                {
                    float h = Mathf.Clamp(kv.Value.Novekedes, 0.25f, 1.15f);
                    _novenyMatrixok.Add(Matrix4x4.TRS(new Vector3((float)wp.X, y + 0.06f, (float)wp.Z), Quaternion.identity, new Vector3(1f, h, 1f)));
                }
            }

            _talajBuffer = _talajMatrixok.ToArray();
            _novenyBuffer = _novenyMatrixok.ToArray();
        }
    }
}
