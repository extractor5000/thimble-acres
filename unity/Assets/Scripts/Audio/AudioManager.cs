using UnityEngine;

namespace ThimbleAcres.Unity.Audio
{
    /// <summary>Évszakos procedurális zene és SFX vezérlő.</summary>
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
                _synth.InditHang(Pentaton[_lepes % Pentaton.Length], 0.14f, 0.95f, 0);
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
