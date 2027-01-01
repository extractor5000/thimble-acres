using System.Collections.Generic;
using UnityEngine;

namespace ThimbleAcres.Unity.World
{
    /// <summary>Procedurális köröző madarak a dioráma felett.</summary>
    public sealed class AmbientLife : MonoBehaviour
    {
        private readonly List<Transform> _madarak = new List<Transform>();

        private void Start()
        {
            if (_madarak.Count == 0 && transform.childCount > 0)
            {
                for (int i = 0; i < transform.childCount; i++) _madarak.Add(transform.GetChild(i));
            }
        }

        public void EpitsMadarak(int darab = 5)
        {
            for (int i = transform.childCount - 1; i >= 0; i--) DestroyImmediate(transform.GetChild(i).gameObject);
            _madarak.Clear();

            ProceduralMeshBuilder mb = new ProceduralMeshBuilder();
            Color szin = new Color(0.95f, 0.94f, 0.90f);
            mb.AddBox(Vector3.zero, new Vector3(0.08f, 0.05f, 0.22f), szin);
            mb.AddBox(new Vector3(-0.14f, 0.02f, 0f), new Vector3(0.24f, 0.02f, 0.08f), szin);
            mb.AddBox(new Vector3( 0.14f, 0.02f, 0f), new Vector3(0.24f, 0.02f, 0.08f), szin);
            Mesh madarMesh = mb.ToMesh("AmbientBird");
            Shader sh = Shader.Find("ThimbleAcres/URP/VertexColorLit") ?? Shader.Find("Universal Render Pipeline/Lit");
            Material mat = new Material(sh);

            for (int i = 0; i < darab; i++)
            {
                GameObject go = new GameObject($"Madar_{i}");
                go.transform.SetParent(transform, false);
                float szog = i * (Mathf.PI * 2f / darab);
                float r = 6.5f + (i % 3) * 2.4f;
                go.transform.position = new Vector3(Mathf.Cos(szog) * r, 5.5f + (i % 2) * 1.4f, Mathf.Sin(szog) * r);
                go.AddComponent<MeshFilter>().sharedMesh = madarMesh;
                go.AddComponent<MeshRenderer>().sharedMaterial = mat;
                _madarak.Add(go.transform);
            }
        }

        private void Update()
        {
            float t = Time.time;
            for (int i = 0; i < _madarak.Count; i++)
            {
                Transform tr = _madarak[i];
                if (tr == null) continue;
                float r = 6.5f + (i % 3) * 2.4f;
                float szog = t * (0.28f + i * 0.04f) + i * 1.25f;
                Vector3 pos = new Vector3(Mathf.Cos(szog) * r, 5.5f + Mathf.Sin(t * 1.5f + i) * 0.45f, Mathf.Sin(szog) * r);
                Vector3 dir = new Vector3(-Mathf.Sin(szog), 0f, Mathf.Cos(szog));
                tr.position = pos;
                tr.rotation = Quaternion.LookRotation(dir, Vector3.up);
            }
        }
    }
}
