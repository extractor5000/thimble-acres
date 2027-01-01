using UnityEngine;

namespace ThimbleAcres.Unity.World.Fx
{
    /// <summary>Procedurális eső- és hó-partikulák Unity ParticleSystem-mel (PLAN 4.2.1).</summary>
    public sealed class WeatherFx : MonoBehaviour
    {
        private ParticleSystem _eso;
        private ParticleSystem _ho;

        public void EpitsIdojaras()
        {
            for (int i = transform.childCount - 1; i >= 0; i--)
            {
                DestroyImmediate(transform.GetChild(i).gameObject);
            }

            _eso = LetrehozRendszer("RainFx", new Color(0.68f, 0.82f, 0.96f, 0.65f), 0.05f, 11f, 220f);
            _ho = LetrehozRendszer("SnowFx", new Color(0.96f, 0.98f, 1.0f, 0.90f), 0.11f, 1.6f, 160f);
            Beallit(false, false);
        }

        public void Beallit(bool esoAktiv, bool hoAktiv)
        {
            if (_eso != null)
            {
                if (esoAktiv && !_eso.isPlaying) _eso.Play();
                else if (!esoAktiv && _eso.isPlaying) _eso.Stop();
            }

            if (_ho != null)
            {
                if (hoAktiv && !_ho.isPlaying) _ho.Play();
                else if (!hoAktiv && _ho.isPlaying) _ho.Stop();
            }
        }

        private ParticleSystem LetrehozRendszer(string nev, Color szin, float meret, float sebesseg, float arany)
        {
            GameObject go = new GameObject(nev);
            go.transform.SetParent(transform, false);
            go.transform.position = new Vector3(0f, 14f, 0f);
            go.transform.rotation = Quaternion.Euler(90f, 0f, 0f);

            ParticleSystem ps = go.AddComponent<ParticleSystem>();
            var main = ps.main;
            main.startColor = szin;
            main.startSize = meret;
            main.startSpeed = sebesseg;
            main.startLifetime = 2.6f;
            main.maxParticles = 600;
            main.playOnAwake = false;

            var emission = ps.emission;
            emission.rateOverTime = arany;

            var shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Box;
            shape.scale = new Vector3(28f, 28f, 1f);

            ParticleSystemRenderer r = go.GetComponent<ParticleSystemRenderer>();
            Shader sh = Shader.Find("Universal Render Pipeline/Particles/Unlit") ?? Shader.Find("Particles/Standard Unlit");
            if (sh != null) r.sharedMaterial = new Material(sh);

            return ps;
        }
    }

    /// <summary>Vetés, aratás/pelyva és pénz partikula-effektek (PLAN 4.2.2).</summary>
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
            main.playOnAwake = false;
            main.startLifetime = 0.65f;
            main.startSpeed = 2.4f;
            main.startSize = 0.14f;
            main.gravityModifier = 0.9f;
            var emission = _burst.emission;
            emission.enabled = false;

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
