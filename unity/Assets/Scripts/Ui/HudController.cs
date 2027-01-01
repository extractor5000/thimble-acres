using System;
using ThimbleAcres.I18n;
using ThimbleAcres.Sim;
using ThimbleAcres.Sim.I18n;
using ThimbleAcres.Unity.Audio;
using ThimbleAcres.Unity.Bootstrap;
using ThimbleAcres.Unity.World;
using ThimbleAcres.Unity.World.Fx;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

namespace ThimbleAcres.Unity.Ui
{
    /// <summary>
    /// Teljes 1:1 Godot-paritású, kód-alapú UI Toolkit HUD:
    /// Kezdőképernyő, felső sáv, 7 eszköz (Szántás, Vetés, Locsolás, Aratás, Építés, Piac, Bank),
    /// 9-fajta vetőmag-választó, Piac/Bank/F1 oldalsó panel, Toast értesítés, Minimap és F3 DebugOverlay.
    /// </summary>
    [RequireComponent(typeof(UIDocument))]
    public sealed class HudController : MonoBehaviour
    {
        private static readonly AruTipus[] Magok =
        {
            AruTipus.Buza, AruTipus.Kukorica, AruTipus.Zab, AruTipus.Napraforgo,
            AruTipus.Krumpli, AruTipus.Tok, AruTipus.Paprika, AruTipus.Levendula, AruTipus.Lucerna
        };

        private UIDocument _doc;
        private GameBootstrap _boot;
        private DioramaWorld _world;
        private TilePicker _picker;
        private PhotoMode _photo;
        private MakettVolumeSetup _volume;
        private AudioManager _audio;
        private FxSystem _fx;

        private VisualElement _hudRoot;
        private VisualElement _titleOverlay;
        private VisualElement _debugPanel;
        private VisualElement _toastPanel;
        private VisualElement _oldalPanel;
        private Label _lblTitle;
        private Label _lblMoney;
        private Label _lblDate;
        private Label _lblTool;
        private Label _lblDebug;
        private Label _lblToast;
        private Label _lblOldalCim;
        private Label _lblOldalSzoveg;
        private Button _magGomb;
        private Texture2D _minimapTex;

        private string _aktivEszkoz = "Kamera";
        private int _magIdx;
        private int _speed = 1;
        private int _penz = 120000;
        private int _raktarDb;
        private FarmMap _map;
        private float _fpsSmooth = 60f;
        private float _toastIdo;
        private bool _debugVisible;

        private void Start()
        {
            _doc = GetComponent<UIDocument>();
            _boot = FindAnyObjectByType<GameBootstrap>();
            _world = FindAnyObjectByType<DioramaWorld>();
            _picker = FindAnyObjectByType<TilePicker>();
            _photo = FindAnyObjectByType<PhotoMode>();
            _volume = FindAnyObjectByType<MakettVolumeSetup>();
            _audio = FindAnyObjectByType<AudioManager>();
            _fx = FindAnyObjectByType<FxSystem>();
            _map = new FarmMap(1337);

            if (_picker != null)
            {
                _picker.OnCsempeKattintas += HandleTileClick;
            }

            if (_photo != null)
            {
                _photo.OnPhotoModeValtozott += active =>
                {
                    if (_hudRoot != null) _hudRoot.style.display = active ? DisplayStyle.None : DisplayStyle.Flex;
                };
            }

            EpitsUi();
        }

        private void EpitsUi()
        {
            if (_doc == null || _doc.rootVisualElement == null) return;
            VisualElement root = _doc.rootVisualElement;
            root.Clear();
            root.style.flexGrow = 1;
            root.pickingMode = PickingMode.Ignore;

            _hudRoot = new VisualElement();
            _hudRoot.style.flexGrow = 1;
            _hudRoot.style.justifyContent = Justify.SpaceBetween;
            _hudRoot.style.paddingLeft = 12;
            _hudRoot.style.paddingRight = 12;
            _hudRoot.style.paddingTop = 10;
            _hudRoot.style.paddingBottom = 10;
            _hudRoot.pickingMode = PickingMode.Ignore;
            root.Add(_hudRoot);

            // Felső HUD sáv
            VisualElement topBar = UiThemeBuilder.CreatePanel(true);
            topBar.style.alignItems = Align.Center;
            topBar.style.justifyContent = Justify.SpaceBetween;
            _hudRoot.Add(topBar);

            VisualElement topLeft = new VisualElement { style = { flexDirection = FlexDirection.Row, alignItems = Align.Center } };
            _lblTitle = UiThemeBuilder.CreateLabel(Locale.Title, 16, UiThemeBuilder.AccentGold, true);
            _lblMoney = UiThemeBuilder.CreateLabel($"{_penz:N0} Ft", 15, UiThemeBuilder.AccentGold, true);
            _lblDate = UiThemeBuilder.CreateLabel("1. év · Tavasz · 1. nap", 14);
            topLeft.Add(_lblTitle);
            topLeft.Add(_lblMoney);
            topLeft.Add(_lblDate);
            topBar.Add(topLeft);

            VisualElement topRight = new VisualElement { style = { flexDirection = FlexDirection.Row, alignItems = Align.Center } };
            topRight.Add(UiThemeBuilder.CreateButton("||", () => SetSpeed(0)));
            topRight.Add(UiThemeBuilder.CreateButton("1x", () => SetSpeed(1), true));
            topRight.Add(UiThemeBuilder.CreateButton("2x", () => SetSpeed(2)));
            topRight.Add(UiThemeBuilder.CreateButton("4x", () => SetSpeed(4)));
            topRight.Add(UiThemeBuilder.CreateButton("HU/EN", ToggleLang));
            topRight.Add(UiThemeBuilder.CreateButton("Fotó", () => _photo?.Kapcsol(_volume)));
            topRight.Add(UiThemeBuilder.CreateButton("F1", MutatSugo));
            topRight.Add(UiThemeBuilder.CreateButton("F3", ToggleDebug));
            topBar.Add(topRight);

            // Toast értesítés
            _toastPanel = UiThemeBuilder.CreatePanel(true);
            _toastPanel.style.position = Position.Absolute;
            _toastPanel.style.top = 60;
            _toastPanel.style.left = 12;
            _toastPanel.style.display = DisplayStyle.None;
            _lblToast = UiThemeBuilder.CreateLabel("", 13, UiThemeBuilder.AccentGold, true);
            _toastPanel.Add(_lblToast);
            root.Add(_toastPanel);

            // Debug Overlay (F3)
            _debugPanel = UiThemeBuilder.CreatePanel(false);
            _debugPanel.style.position = Position.Absolute;
            _debugPanel.style.top = 104;
            _debugPanel.style.left = 12;
            _debugPanel.style.display = DisplayStyle.None;
            _lblDebug = UiThemeBuilder.CreateLabel("FPS: 60", 12, Color.green);
            _debugPanel.Add(_lblDebug);
            root.Add(_debugPanel);

            // Oldalsó panel (Piac / Bank / F1 súgó)
            _oldalPanel = UiThemeBuilder.CreatePanel(false);
            _oldalPanel.style.position = Position.Absolute;
            _oldalPanel.style.top = 60;
            _oldalPanel.style.right = 12;
            _oldalPanel.style.width = 300;
            _oldalPanel.style.display = DisplayStyle.None;
            _lblOldalCim = UiThemeBuilder.CreateLabel("Piac", 16, UiThemeBuilder.AccentGold, true);
            _lblOldalSzoveg = UiThemeBuilder.CreateLabel("", 13);
            _lblOldalSzoveg.style.whiteSpace = WhiteSpace.Normal;
            _lblOldalSzoveg.style.marginTop = 6;
            _lblOldalSzoveg.style.marginBottom = 8;
            _oldalPanel.Add(_lblOldalCim);
            _oldalPanel.Add(_lblOldalSzoveg);
            _oldalPanel.Add(UiThemeBuilder.CreateButton("Mindent elad (Piac)", EladMindent));
            _oldalPanel.Add(UiThemeBuilder.CreateButton("Hitel felvétele (+50 000 Ft)", HitelFelvetel));
            _oldalPanel.Add(UiThemeBuilder.CreateButton("Bezárás (Esc)", () => _oldalPanel.style.display = DisplayStyle.None));
            root.Add(_oldalPanel);

            // Alsó sáv: Összes Godot eszköz + 9-fajta magválasztó + Minimap
            VisualElement bottomRow = new VisualElement
            {
                style =
                {
                    flexDirection = FlexDirection.Row,
                    justifyContent = Justify.SpaceBetween,
                    alignItems = Align.FlexEnd
                },
                pickingMode = PickingMode.Ignore
            };
            _hudRoot.Add(bottomRow);

            VisualElement toolBar = UiThemeBuilder.CreatePanel(true);
            toolBar.style.alignItems = Align.Center;
            toolBar.style.flexWrap = Wrap.Wrap;
            _lblTool = UiThemeBuilder.CreateLabel("Eszköz: Kamera", 13, UiThemeBuilder.AccentGold, true);
            toolBar.Add(_lblTool);

            foreach (string eszkoz in new[] { "Kamera", "Szántás", "Vetés", "Locsolás", "Aratás", "Építés", "Piac", "Bank" })
            {
                string e = eszkoz;
                toolBar.Add(UiThemeBuilder.CreateButton(e, () => ValasztEszkoz(e)));
            }

            _magGomb = UiThemeBuilder.CreateButton(MagGombSzoveg(), ValtsMagot);
            toolBar.Add(_magGomb);
            bottomRow.Add(toolBar);

            // Minimap
            VisualElement minimapBox = UiThemeBuilder.CreatePanel(false);
            Image mmImg = new Image { image = EpitsMinimapTexture() };
            mmImg.style.width = 112;
            mmImg.style.height = 112;
            minimapBox.Add(mmImg);
            bottomRow.Add(minimapBox);

            // Kezdőképernyő overlay
            _titleOverlay = UiThemeBuilder.CreatePanel(false);
            _titleOverlay.style.position = Position.Absolute;
            _titleOverlay.style.left = Length.Percent(35);
            _titleOverlay.style.top = Length.Percent(32);
            _titleOverlay.style.width = 340;
            _titleOverlay.style.alignItems = Align.Center;
            _titleOverlay.style.paddingTop = 20;
            _titleOverlay.style.paddingBottom = 20;
            _titleOverlay.Add(UiThemeBuilder.CreateLabel("Tenyérnyi Tanya · Thimble Acres", 18, UiThemeBuilder.AccentGold, true));
            _titleOverlay.Add(UiThemeBuilder.CreateLabel("Unity 6 URP · 100% Procedurális Makett", 12));
            Button startBtn = UiThemeBuilder.CreateButton("Játék indítása", () =>
            {
                _audio?.JatszikKattintas();
                _titleOverlay.style.display = DisplayStyle.None;
            }, true);
            startBtn.style.marginTop = 14;
            _titleOverlay.Add(startBtn);
            root.Add(_titleOverlay);
        }

        private void Update()
        {
            Keyboard kb = Keyboard.current;
            if (kb != null)
            {
                if (kb.f3Key.wasPressedThisFrame) ToggleDebug();
                if (kb.f1Key.wasPressedThisFrame) MutatSugo();
                if (kb.escapeKey.wasPressedThisFrame && _oldalPanel != null) _oldalPanel.style.display = DisplayStyle.None;
                if (kb.hKey.wasPressedThisFrame && _hudRoot != null)
                {
                    _hudRoot.style.display = _hudRoot.style.display == DisplayStyle.None ? DisplayStyle.Flex : DisplayStyle.None;
                }
            }

            if (_toastIdo > 0f)
            {
                _toastIdo -= Time.unscaledDeltaTime;
                if (_toastIdo <= 0f && _toastPanel != null) _toastPanel.style.display = DisplayStyle.None;
            }

            if (_debugVisible && _lblDebug != null)
            {
                float fps = 1f / Mathf.Max(0.0001f, Time.unscaledDeltaTime);
                _fpsSmooth = Mathf.Lerp(_fpsSmooth, fps, 0.1f);
                long memMb = GC.GetTotalMemory(false) / (1024 * 1024);
                _lblDebug.text = $"FPS: {_fpsSmooth:0} | Frame: {Time.unscaledDeltaTime * 1000f:0.0} ms | Managed: {memMb} MB | Speed: {_speed}x";
            }
        }

        private void ValasztEszkoz(string eszkoz)
        {
            _audio?.JatszikKattintas();
            if (eszkoz == "Piac")
            {
                MutatOldalPanel("Piac", $"Raktárkészlet: {_raktarDb} egység termény.\nEladás: 180 Ft / egység.");
                return;
            }

            if (eszkoz == "Bank")
            {
                MutatOldalPanel("Bank", $"Egyenleg: {_penz:N0} Ft.\nGyorshitel keret elérhető (+50 000 Ft).");
                return;
            }

            _aktivEszkoz = eszkoz;
            if (_lblTool != null) _lblTool.text = $"Eszköz: {eszkoz}";
        }

        private void ValtsMagot()
        {
            _magIdx = (_magIdx + 1) % Magok.Length;
            if (_magGomb != null) _magGomb.text = MagGombSzoveg();
            _audio?.JatszikKattintas();
        }

        private string MagGombSzoveg()
        {
            AruTipus mag = Magok[_magIdx];
            string nev = LocaleEngine.Szoveg($"crop.{mag.ToString().ToLowerInvariant()}");
            Money ar = GameData.Novenyek[mag].VetomagAr;
            return $"Mag: {nev} ({ar} Ft)";
        }

        private void HandleTileClick(CsempePoz poz)
        {
            if (_aktivEszkoz == "Kamera") return;
            PlotRenderer plots = (_world != null && _world.Plots != null) ? _world.Plots : FindAnyObjectByType<PlotRenderer>();
            if (plots == null)
            {
                plots = new GameObject("PlotRenderer").AddComponent<PlotRenderer>();
            }

            VilagPoz wp = poz.VilagKozepe;
            float y = _map != null ? (float)_map.Magassag(wp.X, wp.Z) : 0.2f;
            Vector3 worldPos = new Vector3((float)wp.X, y, (float)wp.Z);

            if (_aktivEszkoz == "Szántás")
            {
                if (plots.Szant(poz, _map))
                {
                    _audio?.JatszikKattintas();
                    _fx?.Villant(worldPos, new Color(0.45f, 0.30f, 0.16f));
                }
            }
            else if (_aktivEszkoz == "Vetés")
            {
                if (plots.Vet(poz, _map))
                {
                    AruTipus mag = Magok[_magIdx];
                    int ar = (int)GameData.Novenyek[mag].VetomagAr.Ertek;
                    _penz = Mathf.Max(0, _penz - ar);
                    FrissitPenz();
                    _audio?.JatszikVetes();
                    _fx?.Villant(worldPos, new Color(0.40f, 0.72f, 0.24f));
                }
            }
            else if (_aktivEszkoz == "Locsolás")
            {
                _audio?.JatszikKattintas();
                _fx?.Villant(worldPos, new Color(0.28f, 0.68f, 0.94f), 16);
                MutatToast("Parcella megöntözve!");
            }
            else if (_aktivEszkoz == "Aratás")
            {
                if (plots.Arat(poz))
                {
                    _raktarDb += 1;
                    _audio?.JatszikAratas();
                    _fx?.Villant(worldPos, UiThemeBuilder.AccentGold, 20);
                    MutatToast($"Learatva! Raktár: {_raktarDb} db");
                }
            }
            else if (_aktivEszkoz == "Építés")
            {
                _audio?.JatszikKattintas();
                MutatToast("Építés mód aktív (új épület hamarosan).");
            }
        }

        private void EladMindent()
        {
            if (_raktarDb <= 0)
            {
                MutatToast("Üres a raktár — előbb arass terményt!");
                return;
            }

            int bevetel = _raktarDb * 180;
            _penz += bevetel;
            _raktarDb = 0;
            FrissitPenz();
            _audio?.JatszikPenz();
            MutatToast($"Eladva: +{bevetel:N0} Ft!");
        }

        private void HitelFelvetel()
        {
            _penz += 50000;
            FrissitPenz();
            _audio?.JatszikPenz();
            MutatToast("Hitel felvéve: +50 000 Ft!");
        }

        private void MutatOldalPanel(string cim, string szoveg)
        {
            if (_oldalPanel == null) return;
            _lblOldalCim.text = cim;
            _lblOldalSzoveg.text = szoveg;
            _oldalPanel.style.display = DisplayStyle.Flex;
        }

        private void MutatSugo()
        {
            MutatOldalPanel("Gyorsbillentyűk (F1)", "WASD: Mozgás | Jobb gomb / Q-E: Forgatás | Görgő: Zoom | F3: FPS | H: HUD | Esc: Bezárás");
        }

        private void MutatToast(string szoveg, float ido = 3f)
        {
            if (_toastPanel == null || _lblToast == null) return;
            _lblToast.text = szoveg;
            _toastPanel.style.display = DisplayStyle.Flex;
            _toastIdo = ido;
        }

        private void FrissitPenz()
        {
            if (_lblMoney != null) _lblMoney.text = $"{_penz:N0} Ft";
        }

        private void SetSpeed(int s)
        {
            _speed = s;
            Time.timeScale = s;
            _audio?.JatszikKattintas();
        }

        private void ToggleLang()
        {
            if (_boot?.Settings == null) return;
            _boot.Settings.Nyelv = _boot.Settings.Nyelv == NyelvKod.Hu ? NyelvKod.En : NyelvKod.Hu;
            _boot.Settings.Alkalmaz();
            if (_lblTitle != null) _lblTitle.text = Locale.Title;
            if (_magGomb != null) _magGomb.text = MagGombSzoveg();
            _audio?.JatszikKattintas();
        }

        private void ToggleDebug()
        {
            _debugVisible = !_debugVisible;
            if (_debugPanel != null) _debugPanel.style.display = _debugVisible ? DisplayStyle.Flex : DisplayStyle.None;
        }

        private Texture2D EpitsMinimapTexture()
        {
            int m = FarmMap.Meret;
            _minimapTex = new Texture2D(m, m, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point };
            CsempeTipus[] racs = _map.AlapRacs();
            for (int j = 0; j < m; j++)
            {
                for (int i = 0; i < m; i++)
                {
                    CsempeTipus t = racs[j * m + i];
                    Color c = t switch
                    {
                        CsempeTipus.Viz => new Color(0.18f, 0.50f, 0.66f),
                        CsempeTipus.Ut => new Color(0.66f, 0.56f, 0.40f),
                        CsempeTipus.Domb => new Color(0.32f, 0.52f, 0.24f),
                        _ => new Color(0.42f, 0.64f, 0.30f)
                    };
                    _minimapTex.SetPixel(i, m - 1 - j, c);
                }
            }

            _minimapTex.Apply();
            return _minimapTex;
        }

        private void OnDestroy()
        {
            if (_picker != null) _picker.OnCsempeKattintas -= HandleTileClick;
            if (_minimapTex != null) Destroy(_minimapTex);
        }
    }
}
