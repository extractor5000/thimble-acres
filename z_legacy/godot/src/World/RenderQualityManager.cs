using Godot;

namespace ThimbleAcres.World;

/// <summary>Gyári grafikai profilok (PLAN 5.4.1).</summary>
public enum GrafikaiProfil
{
    /// <summary>iGPU / Android mobil (1024px árnyék, MSAA ki, 85% skála).</summary>
    Alacsony = 0,
    /// <summary>Alapértelmezett FirePro W5100 profil (2048px árnyék, 2x MSAA, 100% skála).</summary>
    Kozepes = 1,
    /// <summary>Modern GPU profil (4096px árnyék, 4x MSAA, 100% skála).</summary>
    Magas = 2
}

/// <summary>
/// Futásidejű render-minőség kezelő és OpenGL 3.3 fallback detektor (PLAN 5.4).
/// </summary>
public static class RenderQualityManager
{
    /// <summary>Aktuális grafikai profil (alapértelmezett: Közepes / W5100).</summary>
    public static GrafikaiProfil Aktualis { get; private set; } = GrafikaiProfil.Kozepes;

    /// <summary>Igaz, ha a játék OpenGL 3.3 fallback módban fut (nincs aktív RenderingDevice, 5.4.4).</summary>
    public static bool OpenGlFallbackE => RenderingServer.GetRenderingDevice() is null;

    /// <summary>Alkalmazza a kiválasztott grafikai profilt az aktív Viewport-ra.</summary>
    public static void Alkalmaz(Viewport viewport, GrafikaiProfil profil)
    {
        ArgumentNullException.ThrowIfNull(viewport);
        Aktualis = profil;

        switch (profil)
        {
            case GrafikaiProfil.Alacsony:
                viewport.Msaa3D = Viewport.Msaa.Disabled;
                viewport.Scaling3DScale = 0.85f;
                break;
            case GrafikaiProfil.Kozepes:
                viewport.Msaa3D = Viewport.Msaa.Msaa2X;
                viewport.Scaling3DScale = 1.0f;
                break;
            case GrafikaiProfil.Magas:
                viewport.Msaa3D = Viewport.Msaa.Msaa4X;
                viewport.Scaling3DScale = 1.0f;
                break;
        }
    }
}
