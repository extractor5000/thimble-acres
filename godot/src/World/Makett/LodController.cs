using Godot;

namespace ThimbleAcres.World.Makett;

/// <summary>
/// 3-szintű, holtsávos (hiszterézises) LOD-vezérlő szétosztott (staggered) frissítéssel
/// i3-4170 CPU-kíméléshez (PLAN 6.8).
/// Határok: Közeli &lt; 14 m, Közepes 14–28 m, Távoli &gt; 28 m, ±2.0 m holtsáv.
/// </summary>
public partial class LodController : Node
{
    /// <summary>Közeli → Közepes alapküszöb (méter).</summary>
    public const float KozeliHatar = 14.0f;

    /// <summary>Közepes → Távoli alapküszöb (méter).</summary>
    public const float KozepesHatar = 28.0f;

    /// <summary>Hiszterézis holtsáv (méter) a villogás ellen (6.8.2).</summary>
    public const float Holtsav = 2.0f;

    private sealed class LodElem
    {
        public required Node3D Cel;
        public Node3D? Reszlet;
        public int Szint; // 0 = közeli, 1 = közepes, 2 = távoli
    }

    private readonly List<LodElem> _elemek = [];
    private int _kurzor;

    /// <summary>Regisztrál egy 3D makettet a LOD-kezelőbe.</summary>
    public void Regisztral(Node3D cel, Node3D? reszlet = null)
    {
        ArgumentNullException.ThrowIfNull(cel);
        _elemek.Add(new LodElem { Cel = cel, Reszlet = reszlet, Szint = 0 });
    }

    /// <summary>Kiüríti a nyilvántartást térképváltáskor.</summary>
    public void Torol()
    {
        _elemek.Clear();
        _kurzor = 0;
    }

    /// <summary>
    /// Képkockánként legfeljebb <paramref name="maxFrissites"/> elemet értékel ki (staggered LOD, 6.8.5).
    /// </summary>
    public void Frissit(Vector3 kameraPoz, int maxFrissites = 16)
    {
        int db = Math.Min(maxFrissites, _elemek.Count);
        for (int i = 0; i < db; i++)
        {
            if (_kurzor >= _elemek.Count)
            {
                _kurzor = 0;
            }

            LodElem e = _elemek[_kurzor++];
            if (!GodotObject.IsInstanceValid(e.Cel))
            {
                continue;
            }

            float tav = e.Cel.GlobalPosition.DistanceTo(kameraPoz);
            e.Szint = KovetkezoSzint(e.Szint, tav);

            if (e.Reszlet is not null && GodotObject.IsInstanceValid(e.Reszlet))
            {
                e.Reszlet.Visible = e.Szint == 0;
            }
        }
    }

    /// <summary>Hiszterézises LOD-szint számítás (0: közeli, 1: közepes, 2: távoli).</summary>
    public static int KovetkezoSzint(int jelenlegi, float tavolsag) => jelenlegi switch
    {
        0 => tavolsag > KozeliHatar + Holtsav ? (tavolsag > KozepesHatar + Holtsav ? 2 : 1) : 0,
        1 => tavolsag < KozeliHatar - Holtsav ? 0 : (tavolsag > KozepesHatar + Holtsav ? 2 : 1),
        _ => tavolsag < KozepesHatar - Holtsav ? (tavolsag < KozeliHatar - Holtsav ? 0 : 1) : 2
    };
}
