using System.Collections.Generic;
using UnityEngine;

namespace ThimbleAcres.Unity.World.Makett
{
    /// <summary>Holtsávos távolság-alapú LOD-vezérlő makett objektumokhoz (PLAN 2.2.5).</summary>
    public sealed class LodController
    {
        private readonly List<GameObject> _objektumok = new List<GameObject>();
        private const float RejtTav = 46f;
        private const float MutatTav = 42f;

        public void Regisztral(GameObject go)
        {
            if (go != null)
            {
                _objektumok.Add(go);
            }
        }

        public void Frissit(Vector3 kameraPoz)
        {
            for (int i = 0; i < _objektumok.Count; i++)
            {
                GameObject go = _objektumok[i];
                if (go == null)
                {
                    continue;
                }

                float tav = Vector3.Distance(kameraPoz, go.transform.position);
                if (go.activeSelf && tav > RejtTav)
                {
                    go.SetActive(false);
                }
                else if (!go.activeSelf && tav < MutatTav)
                {
                    go.SetActive(true);
                }
            }
        }

        public void Torol() => _objektumok.Clear();
    }
}
