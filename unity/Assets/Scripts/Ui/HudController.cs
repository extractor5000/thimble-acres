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
    /// Teljes kód-alapú UI Toolkit HUD, TitleScreen, Minimap és F3 DebugOverlay (PLAN 5.1–5.3).
    /// </summary>
    [RequireComponent(typeof(UIDocument))]
    public sealed class HudController : MonoBehaviour
    {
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
        private Label _lblTitle;
        private Label _lblMoney;
        private Label _lblDate;
        private Label _lblTool;
        private Label _lblDebug;
        private Texture2D _minimapTex;

        private int _aktivEszkoz; // 0: Kamera, 1: Szántás, 2: Vetés, 3: Aratás
        private int _speed = 1;
        private int _penz = 1200;
        private FarmMap _map;
        private float _fpsSmooth = 60f;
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
            _lblMoney = UiThemeBuilder.CreateLabel("1 200 Ft", 15, UiThemeBuilder.AccentGold, true);
            _lblDate = UiThemeBuilder.CreateLabel("1. év · Tavasz · 1. nap", 14);
            topLeft.Add(_lblTitle);
            topLeft.Add(_lblMoney);
            topLeft.Add(_lblDate);
            topBar.Add(topLeft);

            VisualElement topRight = new VisualElement { style = { flexDirection = FlexDirection.Row, alignItems = Align.Center } };
            topRight.Add(UiThemeBuilder.CreateButton("⏸", () => SetSpeed(0)));
            topRight.Add(UiThemeBuilder.CreateButton("1×", () => SetSpeed(1), true));
            topRight.Add(UiThemeBuilder.CreateButton("2×", () => SetSpeed(2)));
            topRight.Add(UiThemeBuilder.CreateButton("4×", () => SetSpeed(4)));
            topRight.Add(UiThemeBuilder.CreateButton("HU/EN", ToggleLang));
            topRight.Add(UiThemeBuilder.CreateButton("📷", () => _photo?.Kapcsol(_volume)));
            topRight.Add(UiThemeBuilder.CreateButton("F3", ToggleDebug));
            topBar.Add(topRight);

            // Debug Overlay (F3)
            _debugPanel = UiThemeBuilder.CreatePanel(false);
            _debugPanel.style.position = Position.Absolute;
            _debugPanel.style.top = 58;
            _debugPanel.style.left = 12;
            _debugPanel.style.display = DisplayStyle.None;
            _lblDebug = UiThemeBuilder.CreateLabel("FPS: 60", 12, Color.green);
            _debugPanel.Add(_lblDebug);
            root.Add(_debugPanel);

            // Alsó sáv: Eszközválasztó + Minimap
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
            _lblTool = UiThemeBuilder.CreateLabel("Eszköz: Kamera", 13, UiThemeBuilder.AccentGold, true);
            toolBar.Add(_lblTool);
            toolBar.Add(UiThemeBuilder.CreateButton("Kamera", () => SetTool(0, "Kamera")));
            toolBar.Add(UiThemeBuilder.CreateButton("Szántás", () => SetTool(1, "Szántás")));
            toolBar.Add(UiThemeBuilder.CreateButton("Vetés (Búza)", () => SetTool(2, "Vetés")));
            toolBar.Add(UiThemeBuilder.CreateButton("Aratás", () => SetTool(3, "Aratás")));
            bottomRow.Add(toolBar);

            // Minimap (dinamikus Texture2D)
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
            if (Keyboard.current != null && Keyboard.current.f3Key.wasPressedThisFrame)
            {
                ToggleDebug();
            }

            if (_debugVisible && _lblDebug != null)
            {
                float fps = 1f / Mathf.Max(0.0001f, Time.unscaledDeltaTime);
                _fpsSmooth = Mathf.Lerp(_fpsSmooth, fps, 0.1f);
                long memMb = GC.GetTotalMemory(false) / (1024 * 1024);
                _lblDebug.text = $"FPS: {_fpsSmooth:0} | Frame: {Time.unscaledDeltaTime * 1000f:0.0} ms | Managed: {memMb} MB | Speed: {_speed}x";
            }
        }

        private void HandleTileClick(CsempePoz poz)
        {
            if (_aktivEszkoz == 0) return;
            PlotRenderer plots = (_world != null && _world.Plots != null) ? _world.Plots : FindAnyObjectByType<PlotRenderer>();
            if (plots == null)
            {
                plots = new GameObject("PlotRenderer").AddComponent<PlotRenderer>();
            }
            VilagPoz wp = poz.VilagKozepe;
            float y = _map != null ? (float)_map.Magassag(wp.X, wp.Z) : 0.2f;
            Vector3 worldPos = new Vector3((float)wp.X, y, (float)wp.Z);

            if (_aktivEszkoz == 1)
            {
                if (plots != null && plots.Szant(poz, _map))
                {
                    _audio?.JatszikKattintas();
                    _fx?.Villant(worldPos, new Color(0.45f, 0.30f, 0.16f));
                }
            }
            else if (_aktivEszkoz == 2)
            {
                if (plots != null && plots.Vet(poz, _map))
                {
                    _penz = Mathf.Max(0, _penz - 40);
                    FrissitPenz();
                    _audio?.JatszikVetes();
                    _fx?.Villant(worldPos, new Color(0.40f, 0.72f, 0.24f));
                }
            }
            else if (_aktivEszkoz == 3)
            {
                if (plots != null && plots.Arat(poz))
                {
                    _penz += 150;
                    FrissitPenz();
                    _audio?.JatszikAratas();
                    _audio?.JatszikPenz();
                    _fx?.Villant(worldPos, UiThemeBuilder.AccentGold, 20);
                }
            }
        }

        private void FrissitPenz()
        {
            if (_lblMoney != null) _lblMoney.text = $"{_penz:N0} Ft";
        }

        private void SetTool(int id, string nev)
        {
            _aktivEszkoz = id;
            _audio?.JatszikKattintas();
            if (_lblTool != null) _lblTool.text = $"Eszköz: {nev}";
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
            FarmMap map = new FarmMap(1337);
            CsempeTipus[] racs = map.AlapRacs();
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
