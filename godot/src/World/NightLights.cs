using Godot;

namespace ThimbleAcres.World;

/// <summary>
/// Éjszakai világítás és fényforrás-költségvetés kezelő (max. 12 aktív fényforrás,
/// távolság-alapú prioritizálás W5100/mobile teljesítményhez — PLAN 5.7).
/// </summary>
public partial class NightLights : Node3D
{
    /// <summary>Maximális egyidejűleg aktív valós fényforrások száma (5.7.2).</summary>
    public const int MaxAktivFeny = 12;

    private readonly List<OmniLight3D> _fenyek = [];

    /// <summary>Hozzáad egy éjszakai fényforrást a nyilvántartáshoz.</summary>
    public OmniLight3D HozzaadFeny(Vector3 poz, Color szin, float hatotav = 5.5f)
    {
        var feny = new OmniLight3D
        {
            Position = poz,
            LightColor = szin,
            OmniRange = hatotav,
            LightEnergy = 1.2f,
            ShadowEnabled = false,
            Visible = false
        };
        AddChild(feny);
        _fenyek.Add(feny);
        return feny;
    }

    /// <summary>
    /// Frissíti az aktív fényeket napszak és kameratávolság alapján (legfeljebb 12 aktív fény).
    /// </summary>
    public void Frissit(bool ejszaka, Vector3 kameraPoz)
    {
        if (!ejszaka)
        {
            foreach (OmniLight3D f in _fenyek)
            {
                f.Visible = false;
            }

            return;
        }

        int aktiv = 0;
        foreach (OmniLight3D f in _fenyek.OrderBy(l => l.GlobalPosition.DistanceSquaredTo(kameraPoz)))
        {
            f.Visible = aktiv < MaxAktivFeny;
            aktiv++;
        }
    }
}
