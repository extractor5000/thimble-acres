using Godot;
using ThimbleAcres.Sim;

namespace ThimbleAcres.Ui;

/// <summary>
/// Procedurális 2D térkép-előnézet (ImageTexture) domborzattal, folyóval és utakkal (PLAN 10.4.1).
/// </summary>
public partial class MinimapControl : TextureRect
{
    private ImageTexture? _textura;

    /// <inheritdoc />
    public override void _Ready()
    {
        CustomMinimumSize = new Vector2(168, 168);
        ExpandMode = ExpandModeEnum.IgnoreSize;
        StretchMode = StretchModeEnum.KeepAspectCentered;
    }

    /// <summary>Újrarajzolja a minimapot a megadott <see cref="FarmMap"/> alapján.</summary>
    public void Frissit(FarmMap map)
    {
        ArgumentNullException.ThrowIfNull(map);
        CsempeTipus[] racs = map.AlapRacs();
        var img = Image.CreateEmpty(FarmMap.Meret, FarmMap.Meret, false, Image.Format.Rgba8);

        for (int j = 0; j < FarmMap.Meret; j++)
        {
            for (int i = 0; i < FarmMap.Meret; i++)
            {
                Color szin = racs[j * FarmMap.Meret + i] switch
                {
                    CsempeTipus.Viz => new Color(0.22f, 0.56f, 0.74f),
                    CsempeTipus.Domb => new Color(0.30f, 0.48f, 0.24f),
                    CsempeTipus.Ut => new Color(0.70f, 0.58f, 0.40f),
                    _ => new Color(0.48f, 0.68f, 0.34f)
                };
                img.SetPixel(i, j, szin);
            }
        }

        _textura = ImageTexture.CreateFromImage(img);
        Texture = _textura;
    }

    /// <inheritdoc />
    public override void _ExitTree()
    {
        Texture = null;
        _textura?.Dispose();
        _textura = null;
    }
}
