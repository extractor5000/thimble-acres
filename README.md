# Thimble Acres · Tenyérnyi Tanya (NextGen — Unity 6 URP C#)

Ez a **`Unity`** branch a **Thimble Acres (Tenyérnyi Tanya)** natív, multiplatform (**Windows / Linux / macOS / Android**, opcionálisan **iOS / WebGL**) **Unity 6 (`6000.7.1f1`) + Universal Render Pipeline (URP)** verziója.

A játék **100%-ban külső bináris assetek nélkül**, kizárólag C# és URP HLSL kódból épül fel (procedurális 3D terep, részletes makett-épületek, 3D víz-keresztmetszet, dinamikus szélmozgás, kód-alapú UI Toolkit HUD és valós idejű `OnAudioFilterRead` DSP szintetizátor).

## Könyvtárstruktúra

```text
.
├── core/                         # Motorfüggetlen C# mag (netstandard2.1;net8.0)
│   ├── ThimbleAcres.Core.sln     # Solution fájl (Visual Studio / Rider / dotnet CLI)
│   ├── ThimbleAcres.Sim/         # FarmSim, FarmMap, PlotSystem, MarketSim, Save, I18n
│   ├── ThimbleAcres.City/        # Városépítő és gazdasági/adózási modul
│   ├── ThimbleAcres.Tests/       # 16 xUnit tesztosztály (53 unit teszt — dotnet test)
│   └── sync-to-unity.ps1         # netstandard2.1 Release DLL-ek másolása a unity/ alá
├── unity/                        # Unity 6 (6000.7.1f1) URP projekt (ezt nyisd meg Unity Hub-ban)
│   ├── Assets/
│   │   ├── Plugins/ThimbleAcres/ # Lefordított core/ DLL-ek + System.Text.Json
│   │   ├── Scenes/               # Main.unity, DevSandbox.unity
│   │   ├── Scripts/
│   │   │   ├── Bootstrap/        # GameBootstrap, SettingsManager, UnityAdapters
│   │   │   ├── World/            # ProceduralMeshBuilder, DioramaWorld, Makett/, Fx/, SkyLighting, WindSystem, CameraRig, TilePicker
│   │   │   ├── Audio/            # SynthEngine (OnAudioFilterRead), AudioManager
│   │   │   └── Ui/               # HudController, UiThemeBuilder (100% kód-alapú UI Toolkit)
│   │   ├── Shaders/              # VertexColorLit, Water, Foliage, DitherLod (URP HLSL)
│   │   └── Settings/             # URP Assetek, ThimbleAcres_MakettProfile, PanelSettings
│   └── Packages/                 # URP, Input System, Cinemachine, com.unity.pipeline
├── docs/                         # UNITY_MIGRATION_PLAN.md, PLAN.md, TAX_ECONOMY_PLAN.md
├── z_legacy/                     # Archivált godot/, reference/ és scripts/ referenciák
└── LICENSE                       # Eredeti MIT licenc (Copyright (c) 2026 hariel1985)
```

## Indítás és fejlesztés

### 1. Unity 6 (`6000.7.1f1`)
1. Nyisd meg a `unity/` mappát a **Unity Hub**-ban (*Add → Add project from disk*).
2. Nyisd meg az `Assets/Scenes/Main.unity` jelenetet, majd nyomd meg a **Play** gombot.
3. Irányítás: **WASD / nyilak** (mozgás), **jobb egérgomb / Q–E** (forgatás), **egérgörgő** (zoom), **F1** (súgó), **F3** (FPS/memória), **H** (HUD kapcsoló).

### 2. Közös `core/` mag tesztelése és DLL szinkronizálása
```powershell
dotnet test core/ThimbleAcres.Core.sln
powershell -ExecutionPolicy Bypass -File core/sync-to-unity.ps1
```

## Tervek és dokumentáció
- [docs/UNITY_MIGRATION_PLAN.md](docs/UNITY_MIGRATION_PLAN.md) — Godot 4 → Unity 6 URP migrációs terv
- [docs/PLAN.md](docs/PLAN.md) — 0–15. fázisú Unity 6 fejlesztési terv
- [docs/TAX_ECONOMY_PLAN.md](docs/TAX_ECONOMY_PLAN.md) — Adózási és gazdasági modul terv

## Licenc

[MIT](LICENSE) — az eredeti `Copyright (c) 2026 hariel1985` megőrzésével.
