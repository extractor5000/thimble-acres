using System;
using System.IO;
using ThimbleAcres.Sim;
using ThimbleAcres.Sim.Architecture;
using ThimbleAcres.Sim.Diagnostics;
using ThimbleAcres.Sim.Save;
using UnityEngine;

namespace ThimbleAcres.Unity.Bootstrap
{
    /// <summary>
    /// A Thimble Acres Unity 6 belépési pontja: beköti a core/ szimulációs magot,
    /// a mentéskezelőt, a naplózót és a beállításokat (PLAN 0.3 / 1.3).
    /// </summary>
    public sealed class GameBootstrap : MonoBehaviour
    {
        [Header("Indítási beállítások")]
        [SerializeField] private int defaultSeed = 1337;
        [SerializeField] private bool cityStrategyMode;

        public CompositionRoot Root { get; private set; }
        public FarmSim Sim { get; private set; }
        public SimClock Clock { get; private set; }
        public SaveManager SaveManager { get; private set; }
        public SettingsManager Settings { get; private set; }

        private void Awake()
        {
            string logsDir = Path.Combine(Application.persistentDataPath, "logs");
            string savesDir = Path.Combine(Application.persistentDataPath, "saves");

            LaunchOptions options = LaunchOptions.Parse(Environment.GetCommandLineArgs());
            int seed = options.Seed ?? defaultSeed;
            GameMode mode = options.Mode ?? (cityStrategyMode ? GameMode.CityStrategy : GameMode.ClassicFarm);

            GameLogger logger = new GameLogger(Path.Combine(logsDir, "thimble-acres.log"), options.LogLevel);
            UnityClock unityClock = new UnityClock();
            UnityStorage unityStorage = new UnityStorage(Application.persistentDataPath);

            Root = new CompositionRoot(mode, seed, unityClock, unityStorage, new SeededRandom(seed), logger);
            Root.Initialize();

            SaveManager = new SaveManager(savesDir);
            Clock = new SimClock();
            Sim = new FarmSim(seed);

            Settings = new SettingsManager();
            Settings.Betolt();
            Settings.Alkalmaz();

            Application.logMessageReceived += HandleUnityLog;

            logger.LogInfo(
                "Bootstrap",
                $"Unity {Application.unityVersion} | OS={SystemInfo.operatingSystem} | GPU={SystemInfo.graphicsDeviceName} ({SystemInfo.graphicsDeviceType}) | Seed={seed} | Mode={mode}");
        }

        private void Update()
        {
            if (Root == null || !Root.IsInitialized)
            {
                return;
            }

            double dt = Time.deltaTime;
            Root.Tick(dt);
        }

        private void OnDestroy()
        {
            Application.logMessageReceived -= HandleUnityLog;
            Root?.Dispose();
        }

        private void HandleUnityLog(string condition, string stackTrace, LogType type)
        {
            if (Root?.Logger == null)
            {
                return;
            }

            if (type == LogType.Exception || type == LogType.Error)
            {
                Root.Logger.LogError("Unity", $"{condition}\n{stackTrace}");
            }
        }
    }
}
