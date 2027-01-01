using System.Collections.Generic;
using ThimbleAcres.Sim;
using UnityEngine;

namespace ThimbleAcres.Unity.World
{
    /// <summary>
    /// Mozgó gép szereplő (traktor/kombájn) A* útvonalkövetéssel és finom motor-rezgéssel (PLAN 4.1.1).
    /// </summary>
    public sealed class MachineActor : MonoBehaviour
    {
        private readonly Queue<Vector3> _utvonal = new Queue<Vector3>();
        [SerializeField] private float sebesseg = 3.2f;
        private float _alapY;

        public bool Mozog => _utvonal.Count > 0;

        private void Awake()
        {
            _alapY = transform.position.y;
        }

        public void SetUtvonal(CsempePoz[] pontok, FarmMap map)
        {
            _utvonal.Clear();
            if (pontok == null || map == null)
            {
                return;
            }

            for (int i = 0; i < pontok.Length; i++)
            {
                VilagPoz wp = pontok[i].VilagKozepe;
                float y = (float)map.Magassag(wp.X, wp.Z);
                _utvonal.Enqueue(new Vector3((float)wp.X, y, (float)wp.Z));
            }
        }

        private void Update()
        {
            if (_utvonal.Count == 0)
            {
                return;
            }

            Vector3 cel = _utvonal.Peek();
            Vector3 irany = cel - transform.position;
            irany.y = 0f;
            float tav = irany.magnitude;
            if (tav < 0.08f)
            {
                _utvonal.Dequeue();
                return;
            }

            Vector3 lepes = irany.normalized * (sebesseg * Time.deltaTime);
            if (lepes.magnitude > tav) lepes = irany;
            Vector3 uj = transform.position + lepes;
            uj.y = Mathf.Lerp(transform.position.y, cel.y, 10f * Time.deltaTime) + Mathf.Sin(Time.time * 28f) * 0.008f;
            transform.position = uj;

            if (irany.sqrMagnitude > 0.001f)
            {
                Quaternion targetRot = Quaternion.LookRotation(irany.normalized, Vector3.up);
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, 8f * Time.deltaTime);
            }
        }
    }

    /// <summary>Procedurális köröző madarak a dioráma felett (PLAN 4.1.2).</summary>
    public sealed class AmbientLife : MonoBehaviour
    {
        private readonly List<Transform> _madarak = new List<Transform>();

        public void EpitsMadarak(int darab = 5)
        {
            for (int i = transform.childCount - 1; i >= 0; i--)
            {
                DestroyImmediate(transform.GetChild(i).gameObject);
            }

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
