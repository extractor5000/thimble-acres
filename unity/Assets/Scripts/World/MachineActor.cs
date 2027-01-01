using System.Collections.Generic;
using ThimbleAcres.Sim;
using UnityEngine;

namespace ThimbleAcres.Unity.World
{
    /// <summary>Mozgó gép szereplő (traktor/kombájn) A* útvonalkövetéssel és finom motor-rezgéssel.</summary>
    public sealed class MachineActor : MonoBehaviour
    {
        private readonly Queue<Vector3> _utvonal = new Queue<Vector3>();
        [SerializeField] private float sebesseg = 3.2f;

        public bool Mozog => _utvonal.Count > 0;

        public void SetUtvonal(CsempePoz[] pontok, FarmMap map)
        {
            _utvonal.Clear();
            if (pontok == null || map == null) return;
            for (int i = 0; i < pontok.Length; i++)
            {
                VilagPoz wp = pontok[i].VilagKozepe;
                float y = (float)map.Magassag(wp.X, wp.Z);
                _utvonal.Enqueue(new Vector3((float)wp.X, y, (float)wp.Z));
            }
        }

        private void Update()
        {
            if (_utvonal.Count == 0) return;
            Vector3 cel = _utvonal.Peek();
            Vector3 irany = cel - transform.position;
            irany.y = 0f;
            float tav = irany.magnitude;
            if (tav < 0.08f) { _utvonal.Dequeue(); return; }

            Vector3 lepes = irany.normalized * (sebesseg * Time.deltaTime);
            if (lepes.magnitude > tav) lepes = irany;
            Vector3 uj = transform.position + lepes;
            uj.y = Mathf.Lerp(transform.position.y, cel.y, 10f * Time.deltaTime) + Mathf.Sin(Time.time * 28f) * 0.008f;
            transform.position = uj;

            if (irany.sqrMagnitude > 0.001f)
            {
                transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(irany.normalized, Vector3.up), 8f * Time.deltaTime);
            }
        }
    }
}
