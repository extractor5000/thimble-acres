using Godot;

namespace ThimbleAcres.World;

/// <summary>
/// Fotó mód (PLAN 8.4, 8.9): P = belépés/kilépés, Space = PNG mentés user://photos/-ba, H = UI elrejtés.
/// </summary>
public partial class PhotoMode : Node
{
    /// <summary>Igaz, ha a Fotó mód aktív.</summary>
    public bool Aktiv { get; private set; }

    /// <summary>Esemény a Fotó mód be-/kikapcsolásakor (HUD elrejtés + szimuláció szünet).</summary>
    public event Action<bool>? OnPhotoModeChanged;

    /// <summary>Esemény sikeres PNG mentéskor (mentett fájl útvonala).</summary>
    public event Action<string>? OnPhotoSaved;

    /// <inheritdoc />
    public override void _UnhandledKeyInput(InputEvent @event)
    {
        if (@event is not InputEventKey { Pressed: true, Echo: false } key)
        {
            return;
        }

        if (key.Keycode == Key.P)
        {
            Aktiv = !Aktiv;
            OnPhotoModeChanged?.Invoke(Aktiv);
        }
        else if (Aktiv && key.Keycode == Key.Space)
        {
            MentKep();
        }
    }

    /// <summary>Képernyőképet ment a user://photos/ mappába PNG formátumban (8.4.4).</summary>
    public void MentKep()
    {
        string mappa = ProjectSettings.GlobalizePath("user://photos");
        Directory.CreateDirectory(mappa);

        string fajlNev = $"thimble_{DateTime.Now:yyyyMMdd_HHmmss}.png";
        string utvonal = Path.Combine(mappa, fajlNev);

        Image? img = GetViewport().GetTexture()?.GetImage();
        if (img is null)
        {
            return;
        }

        if (img.SavePng(utvonal) == Error.Ok)
        {
            OnPhotoSaved?.Invoke(utvonal);
        }
    }
}
