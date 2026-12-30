using Godot;
using ThimbleAcres.Sim;

namespace ThimbleAcres.World;

/// <summary>
/// Raycast alapú csempe-kijelölés a 28×28-as terepsíkon (UI fölött automatikusan tiltva, PLAN 5.6).
/// </summary>
public static class TilePicker
{
    /// <summary>
    /// Megkeresi a képernyő-pozíció alatti csempét az Y=0 síkra vetítve.
    /// Null-t ad vissza, ha a sugár nem találja el a 28×28-as pályát.
    /// </summary>
    public static CsempePoz? ValasztCsempe(Camera3D kamera, Vector2 kepernyoPoz)
    {
        ArgumentNullException.ThrowIfNull(kamera);
        Vector3 forras = kamera.ProjectRayOrigin(kepernyoPoz);
        Vector3 irany = kamera.ProjectRayNormal(kepernyoPoz);

        if (Mathf.IsZeroApprox(irany.Y))
        {
            return null;
        }

        float t = -forras.Y / irany.Y;
        if (t < 0f)
        {
            return null;
        }

        Vector3 pont = forras + irany * t;
        CsempePoz csempe = new VilagPoz(pont.X, pont.Z).Csempere;
        return csempe.BelulVan ? csempe : null;
    }
}
