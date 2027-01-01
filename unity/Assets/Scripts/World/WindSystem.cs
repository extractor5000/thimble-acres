using System.Collections.Generic;
using UnityEngine;

namespace ThimbleAcres.Unity.World
{
    /// <summary>
    /// Dinamikus szélrendszer: Perlin-zaj alapú széllökésekkel folyamatosan vezérli
    /// a Foliage.shader _WindStrength paraméterét és a környezeti szélirányt.
    /// </summary>
    public sealed class WindSystem : MonoBehaviour
    {
        [Range(0f, 2f)] public float alapSzel = 0.45f;
        [Range(0f, 1.5f)] public float lokesEro = 0.75f;
        public float lokesSebesseg = 0.35f;

        public float AktualisEro { get; private set; }

        private static readonly int WindStrengthId = Shader.PropertyToID("_WindStrength");
        private readonly List<Material> _foliageMaterials = new List<Material>();
        private float _rescanTimer;

        private void Start() => FrissitAnyagLista();

        private void Update()
        {
            float t = Time.time * lokesSebesseg;
            float zaj = Mathf.PerlinNoise(t, 1.37f);
            float hullam = 0.5f + 0.5f * Mathf.Sin(t * 2.1f);
            AktualisEro = Mathf.Clamp(alapSzel + zaj * lokesEro * (0.6f + 0.4f * hullam), 0.05f, 2.0f);

            _rescanTimer -= Time.deltaTime;
            if (_rescanTimer <= 0f)
            {
                FrissitAnyagLista();
                _rescanTimer = 3.0f;
            }

            for (int i = 0; i < _foliageMaterials.Count; i++)
            {
                if (_foliageMaterials[i] != null)
                {
                    _foliageMaterials[i].SetFloat(WindStrengthId, AktualisEro);
                }
            }
        }

        private void FrissitAnyagLista()
        {
            _foliageMaterials.Clear();
            MeshRenderer[] renderers = FindObjectsByType<MeshRenderer>();
            for (int i = 0; i < renderers.Length; i++)
            {
                Material mat = renderers[i].sharedMaterial;
                if (mat != null && mat.shader != null && mat.shader.name == "ThimbleAcres/URP/Foliage")
                {
                    if (!_foliageMaterials.Contains(mat))
                    {
                        _foliageMaterials.Add(mat);
                    }
                }
            }
        }
    }
}
