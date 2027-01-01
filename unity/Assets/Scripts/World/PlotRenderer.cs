using System.Collections.Generic;
using ThimbleAcres.Sim;
using UnityEngine;

namespace ThimbleAcres.Unity.World
{
    /// <summary>
    /// Parcellák és 9 növényfajta GPU Instancing renderelője (Graphics.RenderMeshInstanced)
    /// allokációmentes Matrix4x4[] pufferekkel (PLAN 2.4).
    /// </summary>
    public sealed class PlotRenderer : MonoBehaviour
    {
        private readonly List<Matrix4x4> _talajMatrixok = new List<Matrix4x4>(256);
        private readonly List<Matrix4x4> _novenyMatrixok = new List<Matrix4x4>(512);
        private Matrix4x4[] _talajBuffer = new Matrix4x4[0];
        private Matrix4x4[] _novenyBuffer = new Matrix4x4[0];

        private Mesh _talajMesh;
        private Mesh _novenyMesh;
        private Material _talajMat;
        private Material _novenyMat;
        private bool _dirty = true;

        public void Inicializal(WorldResourcePool pool, Material litMat, Material foliageMat)
        {
            ProceduralMeshBuilder mb = new ProceduralMeshBuilder();
            mb.AddBox(new Vector3(0f, 0.03f, 0f), new Vector3(0.92f, 0.06f, 0.92f), new Color(0.36f, 0.24f, 0.14f));
            _talajMesh = pool.RegisztralMesh(mb.ToMesh("PlotSoilTile"));

            mb.Clear();
            mb.AddCone(Vector3.zero, 0.12f, 0.42f, 5, new Color(0.76f, 0.68f, 0.22f));
            _novenyMesh = pool.RegisztralMesh(mb.ToMesh("PlotCropStalk"));

            _talajMat = litMat;
            _novenyMat = foliageMat;
            if (_talajMat != null) _talajMat.enableInstancing = true;
            if (_novenyMat != null) _novenyMat.enableInstancing = true;
        }

        public void JelolPiszkos() => _dirty = true;

        public void FrissitPufferek(FarmMap map, PlotSystem plots)
        {
            if (!_dirty || map == null || plots == null)
            {
                return;
            }

            _dirty = false;
            _talajMatrixok.Clear();
            _novenyMatrixok.Clear();

            foreach (Szantofold tabla in plots.Tablak)
            {
                for (int dj = 0; dj < tabla.Melyseg; dj++)
                {
                    for (int di = 0; di < tabla.Szelesseg; di++)
                    {
                        CsempePoz poz = new CsempePoz(tabla.Poz.I + di, tabla.Poz.J + dj);
                        VilagPoz wp = poz.VilagKozepe;
                        float y = (float)map.Magassag(wp.X, wp.Z);
                        _talajMatrixok.Add(Matrix4x4.TRS(new Vector3((float)wp.X, y, (float)wp.Z), Quaternion.identity, Vector3.one));

                        if (tabla.Noveny.HasValue && tabla.Novekedes > 0.02)
                        {
                            float h = Mathf.Clamp((float)tabla.Novekedes, 0.2f, 1.25f);
                            _novenyMatrixok.Add(Matrix4x4.TRS(new Vector3((float)wp.X, y + 0.05f, (float)wp.Z), Quaternion.identity, new Vector3(1f, h, 1f)));
                        }
                    }
                }
            }

            _talajBuffer = _talajMatrixok.ToArray();
            _novenyBuffer = _novenyMatrixok.ToArray();
        }

        private void Update()
        {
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
    }
}
