using UnityEngine;

namespace ThimbleAcres.Unity.World.Fx
{
    /// <summary>Vetés, aratás/pelyva és pénz partikula-effektek.</summary>
    public sealed class FxSystem : MonoBehaviour
    {
        private ParticleSystem _burst;

        public void Biztosit()
        {
            if (_burst != null) return;
            GameObject go = new GameObject("BurstFx");
            go.transform.SetParent(transform, false);
            _burst = go.AddComponent<ParticleSystem>();
            var main = _burst.main;
            main.playOnAwake = false; main.startLifetime = 0.65f; main.startSpeed = 2.4f;
            main.startSize = 0.14f; main.gravityModifier = 0.9f;
            var emission = _burst.emission; emission.enabled = false;
            ParticleSystemRenderer r = go.GetComponent<ParticleSystemRenderer>();
            Shader sh = Shader.Find("Universal Render Pipeline/Particles/Unlit") ?? Shader.Find("Particles/Standard Unlit");
            if (sh != null) r.sharedMaterial = new Material(sh);
        }

        public void Villant(Vector3 poz, Color szin, int darab = 14)
        {
            Biztosit();
            _burst.transform.position = poz + Vector3.up * 0.25f;
            var main = _burst.main;
            main.startColor = szin;
            _burst.Emit(darab);
        }
    }
}
