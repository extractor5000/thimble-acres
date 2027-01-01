using System;
using System.IO;
using UnityEngine;

namespace ThimbleAcres.Unity.World
{
    /// <summary>Fotó mód: tilt-shift DoF kapcsolása és képernyőkép mentése.</summary>
    public sealed class PhotoMode : MonoBehaviour
    {
        public bool Aktiv { get; private set; }
        public event Action<bool> OnPhotoModeValtozott;

        public void Kapcsol(MakettVolumeSetup volumeSetup)
        {
            Aktiv = !Aktiv;
            if (volumeSetup?.TiltShiftDof != null) volumeSetup.TiltShiftDof.active = Aktiv;
            OnPhotoModeValtozott?.Invoke(Aktiv);
        }

        public string KeszitKepet()
        {
            string dir = Path.Combine(Application.persistentDataPath, "screenshots");
            Directory.CreateDirectory(dir);
            string path = Path.Combine(dir, $"thimble_{DateTime.Now:yyyyMMdd_HHmmss}.png");
            ScreenCapture.CaptureScreenshot(path);
            return path;
        }
    }
}
