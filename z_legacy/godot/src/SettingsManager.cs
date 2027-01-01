using Godot;
using ThimbleAcres.Sim.I18n;
using ThimbleAcres.World;

namespace ThimbleAcres;

/// <summary>
/// Tartós natív grafikai, hang- és nyelvbeállítások kezelője (user://settings.cfg — PLAN 11.1).
/// </summary>
public sealed class SettingsManager
{
    private const string Utvonal = "user://settings.cfg";

    /// <summary>Grafikai profil (alapértelmezett: Közepes / W5100).</summary>
    public GrafikaiProfil Grafika { get; set; } = GrafikaiProfil.Kozepes;

    /// <summary>VSync engedélyezése.</summary>
    public bool VSync { get; set; } = true;

    /// <summary>FPS korlát (0 = korlátlan, alapértelmezett: 60).</summary>
    public int FpsKorlat { get; set; } = 60;

    /// <summary>Fő hangerő [0.0, 1.0].</summary>
    public float FoHangero { get; set; } = 0.7f;

    /// <summary>Választott nyelv.</summary>
    public NyelvKod Nyelv { get; set; } = NyelvKod.Hu;

    /// <summary>Betölti a beállításokat a user://settings.cfg fájlból (ha létezik).</summary>
    public void Betolt()
    {
        var cfg = new ConfigFile();
        if (cfg.Load(Utvonal) != Error.Ok)
        {
            return;
        }

        Grafika = (GrafikaiProfil)(int)cfg.GetValue("graphics", "profile", (int)GrafikaiProfil.Kozepes);
        VSync = (bool)cfg.GetValue("graphics", "vsync", true);
        FpsKorlat = (int)cfg.GetValue("graphics", "fps_cap", 60);
        FoHangero = (float)(double)cfg.GetValue("audio", "master", 0.7);
        string nyelvStr = (string)cfg.GetValue("ui", "lang", "hu");
        Nyelv = nyelvStr.Equals("en", StringComparison.OrdinalIgnoreCase) ? NyelvKod.En : NyelvKod.Hu;
    }

    /// <summary>Elmenti a beállításokat a user://settings.cfg fájlba.</summary>
    public void Ment()
    {
        var cfg = new ConfigFile();
        cfg.SetValue("graphics", "profile", (int)Grafika);
        cfg.SetValue("graphics", "vsync", VSync);
        cfg.SetValue("graphics", "fps_cap", FpsKorlat);
        cfg.SetValue("audio", "master", FoHangero);
        cfg.SetValue("ui", "lang", Nyelv == NyelvKod.En ? "en" : "hu");
        cfg.Save(Utvonal);
    }

    /// <summary>Alkalmazza a grafikai, VSync, FPS és nyelvbeállításokat futásidőben.</summary>
    public void Alkalmaz(Viewport viewport)
    {
        RenderQualityManager.Alkalmaz(viewport, Grafika);
        DisplayServer.WindowSetVsyncMode(VSync ? DisplayServer.VSyncMode.Enabled : DisplayServer.VSyncMode.Disabled);
        Engine.MaxFps = Math.Max(0, FpsKorlat);
        LocaleEngine.AktualisNyelv = Nyelv;
    }

    /// <summary>Visszaállítja az alapértelmezett beállításokat (11.1.5).</summary>
    public void Alapertelmezett()
    {
        Grafika = GrafikaiProfil.Kozepes;
        VSync = true;
        FpsKorlat = 60;
        FoHangero = 0.7f;
        Nyelv = NyelvKod.Hu;
    }
}
