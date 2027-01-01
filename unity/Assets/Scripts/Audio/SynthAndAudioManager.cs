using System;
using UnityEngine;

namespace ThimbleAcres.Unity.Audio
{
    /// <summary>
    /// 16-csatornás, allokációmentes procedurális DSP szintetizátor Unity OnAudioFilterRead alapon (PLAN 4.3.1).
    /// </summary>
    [RequireComponent(typeof(AudioSource))]
    public sealed class SynthEngine : MonoBehaviour
    {
        private struct Hang
        {
            public bool Aktiv;
            public float Frek;
            public float Fazis;
            public float Hanger;
            public float Idotartam;
            public float Eltelt;
            public int Hullam; // 0: szinusz, 1: háromszög, 2: zaj
        }

        private readonly Hang[] _hangok = new Hang[16];
        private int _sampleRate = 48000;
        private uint _rngState = 2463534242u;

        private void Awake()
        {
            _sampleRate = Math.Max(8000, AudioSettings.outputSampleRate);
            AudioSource src = GetComponent<AudioSource>();
            src.playOnAwake = true;
            src.loop = true;
            src.spatialBlend = 0f;
            if (!src.isPlaying)
            {
                src.Play();
            }
        }

        public void InditHang(float frekHz, float hanger, float idotartamSec, int hullam = 0)
        {
            for (int i = 0; i < _hangok.Length; i++)
            {
                if (!_hangok[i].Aktiv)
                {
                    _hangok[i] = new Hang
                    {
                        Aktiv = true,
                        Frek = frekHz,
                        Fazis = 0f,
                        Hanger = Mathf.Clamp01(hanger),
                        Idotartam = Mathf.Max(0.02f, idotartamSec),
                        Eltelt = 0f,
                        Hullam = hullam
                    };
                    return;
                }
            }
        }

        private void OnAudioFilterRead(float[] data, int channels)
        {
            float invSr = 1f / _sampleRate;
            for (int i = 0; i < data.Length; i += channels)
            {
                float mix = 0f;
                for (int v = 0; v < _hangok.Length; v++)
                {
                    if (!_hangok[v].Aktiv) continue;

                    ref Hang h = ref _hangok[v];
                    h.Eltelt += invSr;
                    if (h.Eltelt >= h.Idotartam)
                    {
                        h.Aktiv = false;
                        continue;
                    }

                    float env = 1f - (h.Eltelt / h.Idotartam);
                    env *= env;
                    h.Fazis += h.Frek * invSr;
                    if (h.Fazis >= 1f) h.Fazis -= 1f;

                    float sample = h.Hullam switch
                    {
                        1 => 1f - 4f * Math.Abs(h.Fazis - 0.5f),
                        2 => NextNoise(),
                        _ => (float)Math.Sin(h.Fazis * Math.PI * 2.0)
                    };

                    mix += sample * h.Hanger * env;
                }

                float clamped = Math.Clamp(mix * 0.35f, -0.95f, 0.95f);
                for (int c = 0; c < channels; c++)
                {
                    data[i + c] = clamped;
                }
            }
        }

        private float NextNoise()
        {
            uint x = _rngState;
            x ^= x << 13;
            x ^= x >> 17;
            x ^= x << 5;
            _rngState = x;
            return ((x & 0xFFFF) / 32768f) - 1f;
        }
    }

    /// <summary>Évszakos procedurális zene és SFX vezérlő (PLAN 4.3.3).</summary>
    public sealed class AudioManager : MonoBehaviour
    {
        private static readonly float[] Pentaton = { 261.63f, 293.66f, 329.63f, 392.00f, 440.00f, 523.25f };
        private SynthEngine _synth;
        private float _kovetkezoHangIdo;
        private int _lepes;

        private void Awake()
        {
            _synth = GetComponent<SynthEngine>() ?? gameObject.AddComponent<SynthEngine>();
            _kovetkezoHangIdo = 1.5f;
        }

        private void Update()
        {
            _kovetkezoHangIdo -= Time.deltaTime;
            if (_kovetkezoHangIdo <= 0f)
            {
                float frek = Pentaton[_lepes % Pentaton.Length];
                _synth.InditHang(frek, 0.14f, 0.95f, 0);
                _lepes++;
                _kovetkezoHangIdo = 2.4f;
            }
        }

        public void JatszikKattintas() => _synth?.InditHang(520f, 0.22f, 0.08f, 1);
        public void JatszikVetes() => _synth?.InditHang(340f, 0.26f, 0.14f, 2);
        public void JatszikAratas() => _synth?.InditHang(440f, 0.30f, 0.22f, 1);
        public void JatszikPenz() => _synth?.InditHang(660f, 0.28f, 0.18f, 0);
    }
}
