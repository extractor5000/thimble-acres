# Thimble Acres · Tenyérnyi Tanya (NextGen — Godot 4 C#)

Ez a `Linux/Windows` branch a **Thimble Acres (Tenyérnyi Tanya)** natív, multiplatform (**Windows / Linux / macOS + később Android**) **Godot 4 (.NET / C#)** **NextGen** verziója (a kétvágányú fejlesztés natív ága; a webes ág a `pr/*` brancheken fut).

## Könyvtárstruktúra

```text
.
├── godot/                  # Natív Godot 4 (.NET / C#) projekt (ezt nyisd meg Godot-ban)
│   ├── project.godot       # Multiplatform (Mobile / Vulkan + OpenGL 3.3 fallback, Desktop + Android) konfiguráció
│   ├── ThimbleAcres.csproj # .NET 8 / Godot.NET.Sdk projekt
│   ├── ThimbleAcres.sln    # Solution fájl (Antigravity IDE / VS Code / Rider)
│   ├── PORTING.md          # Fokozatos átemelési térkép (reference/ -> godot/)
│   ├── scenes/             # Godot jelenetek (Main.tscn)
│   ├── shaders/            # Egyedi .gdshader fájlok
│   ├── assets/             # Lokális betűtípusok, ikonok, hangok
│   └── src/
│       ├── Main.cs         # Belépési pont
│       ├── Sim/            # Tiszta C# szimuláció (Godot-független, tesztelhető)
│       ├── World/          # 3D dioráma, makett-modellek, kamera, effektek
│       ├── Audio/          # Hang és évszakos zene
│       ├── Ui/             # HUD, panelek, minimap, fotó mód
│       └── I18n/           # Magyar / angol lokalizáció
├── reference/              # Eredeti webes (Three.js) kód referenciának (tesztekkel együtt)
└── LICENSE                 # Eredeti MIT licenc (Copyright (c) 2026 hariel1985)
```

## Indítás

### Godot 4 (.NET)
1. Nyisd meg a `godot/project.godot` fájlt a **Godot 4.3+ (.NET)** editorban.
2. Ha Linuxon régebbi AMD/OpenGL kártyán futtatod (pl. FirePro W5100 Vulkan nélkül):
   ```bash
   godot --rendering-driver opengl3 --path godot
   ```

### Webes referencia tesztelése
```bash
cd reference
npm test
npm start
```

## Licenc

[MIT](LICENSE) — az eredeti `Copyright (c) 2026 hariel1985` megőrzésével.
