using System;
using System.IO;
using ThimbleAcres.I18n;
using ThimbleAcres.Sim.I18n;
using UnityEngine;

namespace ThimbleAcres.Unity.Bootstrap
{
    public enum GraphicsQualityProfile
    {
        Low = 0,
        Medium = 1,
        High = 2
    }

    [Serializable]
    internal sealed class SettingsDto
    {
        public int graphics = (int)GraphicsQualityProfile.Medium;
        public bool vsync = true;
        public int fpsCap = 60;
        public float masterVolume = 0.7f;
        public string language = "hu";
    }

    /// <summary>Tartós grafikai, hang- és nyelvbeállítások kezelője Unity alatt (settings.json).</summary>
    public sealed class SettingsManager
    {
        private readonly string _settingsPath;

        public SettingsManager(string settingsPath = null)
        {
            _settingsPath = string.IsNullOrWhiteSpace(settingsPath)
                ? Path.Combine(Application.persistentDataPath, "settings.json")
                : settingsPath;
        }

        public GraphicsQualityProfile Grafika { get; set; } = GraphicsQualityProfile.Medium;
        public bool VSync { get; set; } = true;
        public int FpsKorlat { get; set; } = 60;
        public float FoHangero { get; set; } = 0.7f;
        public NyelvKod Nyelv { get; set; } = NyelvKod.Hu;

        public event Action<NyelvKod> OnNyelvValtozott;

        public void Betolt()
        {
            if (!File.Exists(_settingsPath))
            {
                return;
            }

            try
            {
                string json = File.ReadAllText(_settingsPath);
                SettingsDto dto = JsonUtility.FromJson<SettingsDto>(json);
                if (dto == null)
                {
                    return;
                }

                Grafika = (GraphicsQualityProfile)Mathf.Clamp(dto.graphics, 0, 2);
                VSync = dto.vsync;
                FpsKorlat = Mathf.Max(0, dto.fpsCap);
                FoHangero = Mathf.Clamp01(dto.masterVolume);
                Nyelv = string.Equals(dto.language, "en", StringComparison.OrdinalIgnoreCase)
                    ? NyelvKod.En
                    : NyelvKod.Hu;
            }
            catch (Exception ex)
            {
                Debug.LogWarning($"[SettingsManager] Beállítások betöltése sikertelen: {ex.Message}");
            }
        }

        public void Ment()
        {
            try
            {
                string dir = Path.GetDirectoryName(_settingsPath);
                if (!string.IsNullOrEmpty(dir))
                {
                    Directory.CreateDirectory(dir);
                }

                SettingsDto dto = new SettingsDto
                {
                    graphics = (int)Grafika,
                    vsync = VSync,
                    fpsCap = FpsKorlat,
                    masterVolume = FoHangero,
                    language = Nyelv == NyelvKod.En ? "en" : "hu"
                };

                File.WriteAllText(_settingsPath, JsonUtility.ToJson(dto, true));
            }
            catch (Exception ex)
            {
                Debug.LogWarning($"[SettingsManager] Beállítások mentése sikertelen: {ex.Message}");
            }
        }

        public void Alkalmaz()
        {
            int maxTier = Mathf.Max(0, QualitySettings.names.Length - 1);
            int targetTier = Grafika switch
            {
                GraphicsQualityProfile.Low => 0,
                GraphicsQualityProfile.High => maxTier,
                _ => maxTier / 2
            };

            if (QualitySettings.names.Length > 0)
            {
                QualitySettings.SetQualityLevel(targetTier, true);
            }

            QualitySettings.vSyncCount = VSync ? 1 : 0;
            Application.targetFrameRate = FpsKorlat > 0 ? FpsKorlat : -1;
            AudioListener.volume = Mathf.Clamp01(FoHangero);

            LocaleEngine.AktualisNyelv = Nyelv;
            Locale.Code = Nyelv == NyelvKod.En ? "en" : "hu";
            OnNyelvValtozott?.Invoke(Nyelv);
        }

        public void Alapertelmezett()
        {
            Grafika = GraphicsQualityProfile.Medium;
            VSync = true;
            FpsKorlat = 60;
            FoHangero = 0.7f;
            Nyelv = NyelvKod.Hu;
        }
    }
}
