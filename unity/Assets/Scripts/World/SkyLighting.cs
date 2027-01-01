using ThimbleAcres.Sim;
using UnityEngine;
using UnityEngine.Rendering;

namespace ThimbleAcres.Unity.World
{
    /// <summary>
    /// Napszak- és évszakfüggő Directional Light + Trilight ambient fények (PLAN 3.1).
    /// </summary>
    public sealed class SkyLighting : MonoBehaviour
    {
        [SerializeField] private Light sunLight;
        [Range(0f, 1f)] public float napszak = 0.38f;
        public Evszak aktualisEvszak = Evszak.Tavasz;

        public void Alkalmaz(float napIdo, Evszak evszak)
        {
            napszak = Mathf.Repeat(napIdo, 1f);
            aktualisEvszak = evszak;

            if (sunLight == null)
            {
                sunLight = FindAnyObjectByType<Light>();
            }

            float napSzog = Mathf.Lerp(-15f, 195f, napszak);
            float magassag = Mathf.Sin(napszak * Mathf.PI);
            bool nappal = magassag > 0.05f;

            if (sunLight != null)
            {
                sunLight.transform.rotation = Quaternion.Euler(Mathf.Clamp(napSzog, 12f, 168f), 38f, 0f);
                sunLight.shadows = LightShadows.Soft;
                sunLight.shadowStrength = 0.72f;
                sunLight.intensity = nappal ? Mathf.Lerp(0.45f, 1.35f, magassag) : 0.18f;
                sunLight.color = nappal
                    ? Color.Lerp(new Color(1.0f, 0.72f, 0.48f), new Color(1.0f, 0.96f, 0.88f), Mathf.Clamp01(magassag * 1.4f))
                    : new Color(0.35f, 0.45f, 0.70f);
            }

            RenderSettings.ambientMode = AmbientMode.Trilight;
            Color sky = nappal
                ? (evszak == Evszak.Tel ? new Color(0.74f, 0.82f, 0.92f) : new Color(0.62f, 0.78f, 0.94f))
                : new Color(0.10f, 0.14f, 0.24f);
            Color eq = nappal
                ? new Color(0.78f, 0.76f, 0.68f)
                : new Color(0.14f, 0.16f, 0.24f);
            Color grd = new Color(0.28f, 0.24f, 0.18f);

            RenderSettings.ambientSkyColor = sky;
            RenderSettings.ambientEquatorColor = eq;
            RenderSettings.ambientGroundColor = grd;
        }
    }
}
