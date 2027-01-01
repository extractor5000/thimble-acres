using System;
using System.Collections.Generic;
using UnityEngine;

namespace ThimbleAcres.Unity.World
{
    /// <summary>Unity Mesh és Material erőforrás-cache tiszta felszabadítással (PLAN 2.1.4).</summary>
    public sealed class WorldResourcePool : IDisposable
    {
        private readonly List<Mesh> _meshes = new List<Mesh>();
        private readonly Dictionary<string, Material> _materials = new Dictionary<string, Material>();

        public Mesh RegisztralMesh(Mesh mesh)
        {
            if (mesh != null)
            {
                _meshes.Add(mesh);
            }

            return mesh;
        }

        public Material KeresVagyLetrehozAnyag(string kulcs, Func<Material> gyarto)
        {
            if (_materials.TryGetValue(kulcs, out Material meglevo) && meglevo != null)
            {
                return meglevo;
            }

            Material uj = gyarto();
            _materials[kulcs] = uj;
            return uj;
        }

        public void FelszabaditMindent()
        {
            foreach (Mesh m in _meshes)
            {
                if (m != null)
                {
                    UnityEngine.Object.Destroy(m);
                }
            }

            _meshes.Clear();

            foreach (Material mat in _materials.Values)
            {
                if (mat != null)
                {
                    UnityEngine.Object.Destroy(mat);
                }
            }

            _materials.Clear();
        }

        public void Dispose() => FelszabaditMindent();
    }
}
