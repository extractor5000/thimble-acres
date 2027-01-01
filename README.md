# Thimble Acres · Tenyérnyi Tanya (NextGen — Godot 4.8 C#)

Ez a **`Godot`** branch (korábban `Linux/Windows`) a **Thimble Acres (Tenyérnyi Tanya)** natív, multiplatform (**Windows / Linux / macOS + Android**) **Godot 4.8 (.NET / C#)** **NextGen** verziója.

*(A Unity 6 URP kiadás a külön **`Unity`** ágon, az eredeti webes ág pedig a `PR` / `makett-latvany` brancheken fut.)*

## Könyvtárstruktúra

```text
.
├── godot/                        # Natív Godot 4.8 (.NET / C#) projekt (ezt nyisd meg Godot-ban)
│   ├── project.godot             # Multiplatform (Mobile / Vulkan + OpenGL 3.3 fallback, Desktop + Android)
│   ├── ThimbleAcres.csproj       # .NET 10 host / Godot.NET.Sdk 4.8.0
│   ├── ThimbleAcres.sln          # Solution fájl (Visual Studio / VS Code / Rider)
│   ├── scenes/                   # Main.tscn, DevSandbox.tscn
│   ├── shaders/                  # water.gdshader, foliage.gdshader, dither_lod.gdshader
│   ├── src/
│   │   ├── Main.cs               # Belépési pont
│   │   ├── SettingsManager.cs    # Grafikai, hang- és nyelvbeállítások
│   │   ├── Sim/                  # Tiszta C# szimuláció (net8.0, Godot-független)
│   │   ├── City/                 # Városépítő és gazdasági modul (net8.0, Godot-független)
│   │   ├── World/                # 3D dioráma, makett-modellek, kamera, effektek
│   │   ├── Audio/                # Procedurális DSP szintetizátor és évszakos zene
│   │   ├── Ui/                   # HUD, panelek, minimap, DebugOverlay
│   │   └── I18n/                 # Magyar / angol lokalizáció
│   └── tests/                    # 16 xUnit tesztosztály (dotnet test)
├── docs/                         # PLAN.md, TAX_ECONOMY_PLAN.md, UNITY_MIGRATION_PLAN.md
├── reference/                    # Eredeti webes (Three.js) kód referenciának (tesztekkel együtt)
└── LICENSE                       # Eredeti MIT licenc (Copyright (c) 2026 hariel1985)
```

## Indítás és tesztelés

### Godot 4.8 (.NET)
1. Nyisd meg a `godot/project.godot` fájlt a **Godot 4.8 (.NET)** editorban (`.NET 10 SDK` szükséges).
2. Ha Linuxon régebbi AMD/OpenGL kártyán futtatod (pl. FirePro W5100 Vulkan nélkül):
   ```bash
   godot --rendering-driver opengl3 --path godot
   ```

### C# unit tesztek futtatása
```bash
dotnet test godot/tests/ThimbleAcres.Tests.csproj
```

### Webes referencia tesztelése
```bash
cd reference
npm test
npm start
```

## Licenc

[MIT](LICENSE) — az eredeti `Copyright (c) 2026 hariel1985` megőrzésével.
