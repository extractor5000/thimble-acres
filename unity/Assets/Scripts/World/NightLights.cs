using System.Collections.Generic;
using UnityEngine;

namespace ThimbleAcres.Unity.World
{
    /// <summary>Esti ablak- és udvari lámpafények szürkületkor (PLAN 3.1.3).</summary>
    public sealed class NightLights : MonoBehaviour
    {
        private readonly List<Light> _lampak = new List<Light>();

        public void EpitsLampak()
        {
            for (int i = transform.childCount - 1; i >= 0; i--)
            {
                DestroyImmediate(transform.GetChild(i).gameObject);
            }

            _lampak.Clear();
            HozzaadLampa("TanyahazLampa", new Vector3(-2.0f, 1.3f, -2.8f));
            HozzaadLampa("GepszinLampa", new Vector3(3.5f, 1.3f, -1.6f));
        }

        public void Frissit(float napszak)
        {
            float ejszaka = Mathf.Clamp01(1f - Mathf.Sin(napszak * Mathf.PI) * 2.2f);
            for (int i = 0; i < _lampak.Count; i++)
            {
                if (_lampak[i] != null)
                {
                    _lampak[i].intensity = ejszaka * 2.2f;
                    _lampak[i].enabled = ejszaka > 0.05f;
                }
            }
        }

        private void HozzaadLampa(string nev, Vector3 poz)
        {
            GameObject go = new GameObject(nev);
            go.transform.SetParent(transform, false);
            go.transform.position = poz;
            Light l = go.AddComponent<Light>();
            l.type = LightType.Point;
            l.color = new Color(1.0f, 0.78f, 0.42f);
            l.range = 6.5f;
            l.intensity = 0f;
            l.enabled = false;
            _lampak.Add(l);
        }
    }
}
