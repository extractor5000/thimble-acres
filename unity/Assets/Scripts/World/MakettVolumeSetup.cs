using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace ThimbleAcres.Unity.World
{
    /// <summary>
    /// Kódból épített URP Volume profil a makett-szépséghez:
    /// ACES Filmic Tonemapping, meleg Color Grading, finom Bloom, opcionális tilt-shift DoF (PLAN 3.2).
    /// </summary>
    public sealed class MakettVolumeSetup : MonoBehaviour
    {
        public Volume GlobalVolume { get; private set; }
        public DepthOfField TiltShiftDof { get; private set; }

        public void BiztositVolume()
        {
            GlobalVolume = GetComponent<Volume>() ?? gameObject.AddComponent<Volume>();
            GlobalVolume.isGlobal = true;
            GlobalVolume.priority = 1f;

            VolumeProfile profile = ScriptableObject.CreateInstance<VolumeProfile>();
            profile.name = "ThimbleAcres_MakettProfile";

            Tonemapping tm = profile.Add<Tonemapping>(true);
            tm.mode.Override(TonemappingMode.ACES);

            ColorAdjustments ca = profile.Add<ColorAdjustments>(true);
            ca.postExposure.Override(0.12f);
            ca.contrast.Override(8f);
            ca.saturation.Override(10f);

            Bloom bloom = profile.Add<Bloom>(true);
            bloom.threshold.Override(0.92f);
            bloom.intensity.Override(0.35f);
            bloom.scatter.Override(0.65f);

            Vignette vig = profile.Add<Vignette>(true);
            vig.intensity.Override(0.18f);
            vig.smoothness.Override(0.45f);

            TiltShiftDof = profile.Add<DepthOfField>(true);
            TiltShiftDof.mode.Override(DepthOfFieldMode.Bokeh);
            TiltShiftDof.focusDistance.Override(24f);
            TiltShiftDof.aperture.Override(4.0f);
            TiltShiftDof.focalLength.Override(50f);
            TiltShiftDof.active = false;

            GlobalVolume.sharedProfile = profile;

            Camera cam = Camera.main;
            if (cam != null)
            {
                UniversalAdditionalCameraData uac = cam.GetUniversalAdditionalCameraData();
                uac.renderPostProcessing = true;
            }
        }

        private void Awake()
        {
            if (GlobalVolume == null || GlobalVolume.sharedProfile == null)
            {
                BiztositVolume();
            }
        }
    }
}
