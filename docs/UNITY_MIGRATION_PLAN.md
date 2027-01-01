# Thimble Acres — Godot 4 (C#) → Unity 6 (URP) Migrációs Terv

> **Állapot:** Aktív átállási terv (`Unity` ág — a `Godot` ágból leágaztatva)  
> **Forrás projekt:** `godot/` (Godot 4.8 .NET / C#, `net8.0` mag + `net10.0` host)  
> **Cél motor:** Unity 6 (**`6000.7.1f1`**, telepítve) + Universal Render Pipeline (URP)  
> **Célplatformok:** Windows, Linux, macOS, Android (+ opcionálisan iOS / WebGL)  
> **Asset-helyzet:** `godot/assets/` üres (100%-ban procedurális 3D geometria és DSP audió — nincs külső FBX/textúra migrációs teher)

---

## 1. Cél és Go / No-Go Döntési Keret

Ez a dokumentum azt rögzíti, hogyan lehet a **Thimble Acres (Tenyérnyi Tanya)** natív C# verzióját a legkisebb kockázattal és a legnagyobb kód-újrahasznosítással átültetni Godot 4-ről Unityre, amennyiben a projekt később Unity-re váltana.

### Mikor érdemes meglépni az átállást?
- Ha egységes C# kódbázisból **WebGL + Desktop + Mobil + Konzol** export is kellene.
- Ha a látványhoz kész Unity Asset Store csomagokra (URP shaderek, post-processing, tereprendszer, VFX) szeretnél támaszkodni.
- Ha a 3D batching / SRP Batcher / profiling ökoszisztéma miatt Unityre van szükség.

### Mikor *nem* érdemes váltani?
- Ha a cél marad **Windows / Linux / macOS + Android** (a webes verzió pedig külön ágon fut).
- Ha fontos a gyors, könnyűsúlyú editor és a régebbi Linuxos GPU-kon (pl. OpenGL fallback) történő kényelmes fejlesztés.
- Ha a teljes MIT-licencű, fiók- és licencküszöb-mentes ökoszisztéma prioritás.

---

## 2. Kódbázis-leltár (pontosított, `Unity` ág elemzése alapján)

A kódbázis összesen **74 `.cs` fájlból** áll (~8 750 sor; tesztek nélkül 58 fájl, ~7 810 sor). Ebből **29 fájl (~4 357 sor, a nem-teszt kód ~56%-a) 100%-ban Godot-mentes**, a motorhoz kötött prezentációs réteg pedig mindössze **29 fájl (~3 453 sor)**.

| Réteg / Mappa | Jelenlegi hely | Fájl / Sor | Újrahasznosíthatóság | Megjegyzés Unityhez |
| :--- | :--- | :---: | :--- | :--- |
| **Szimulációs mag** (`FarmSim`, `FarmMap`, `PlotSystem`, `MarketSim`, `Fleet`, `Pathfinder`, `SpatialGrid`, `EventsSim`, `SimClock`, `SimCommands`, `FarmLedger`, `Money`, `GameData`, `GameState`, `DataValidator`, `ModLoader`, `Save/*`, `I18n/LocaleEngine`, `Diagnostics/*`, `Architecture/*`) | `godot/src/Sim/` | 27 fájl / ~4 321 sor | **~98–100%** | 0 `using Godot;`. Pontos `netstandard2.1` eltérések lentebb! |
| **Város modul** (`CityModule`) | `godot/src/City/` | 1 fájl / 24 sor | **100%** | 0 `using Godot;`. |
| **I18n wrapper** (`Locale`) | `godot/src/I18n/Locale.cs` | 1 fájl / 12 sor | **100%** | 0 `using Godot;` — közvetlenül átvihető. |
| **Unit tesztek** (**16** tesztosztály, xUnit 2.9.2) | `godot/tests/` | 16 fájl / ~938 sor | **100%** | 0 `using Godot;`, `dotnet test`-tel Unity Editor nélkül fut. |
| **DSP Audió mag** (`SynthEngine` 177, `AudioManager` 83) | `godot/src/Audio/` | 2 fájl / 260 sor | **~75%** | A DSP logika marad; `AudioStreamGeneratorPlayback` → Unity `OnAudioFilterRead` (WebGL-nél külön figyelem!). |
| **Beállítások** (`SettingsManager`) | `godot/src/SettingsManager.cs` | 1 fájl / 76 sor | **~60%** | JSON/mentés marad; `Viewport`/`DisplayServer` → `Screen`/`QualitySettings`/URP. |
| **Shaderek** (`water` 29, `foliage` 19, `dither_lod` 19) | `godot/shaders/` | 3 fájl / 67 sor | **Logika 1:1** | 3 rövid `.gdshader` → URP HLSL / Shader Graph (pontos uniformok lentebb). |
| **Belépési pont** (`Main.cs`) | `godot/src/Main.cs` | 1 fájl / 459 sor | **Újraírandó** | Unity `GameBootstrap : MonoBehaviour` (`Awake`/`Start`/`Update`). |
| **3D Dioráma, Makett, Fények, Kamera, FX** (`PlotRenderer` 306, `CameraRig` 188, `DioramaWorld` 181, `Makett/*` 504, `SkyLighting` 108, `TerrainMeshBuilder` 91, `Fx/*` 171, stb.) | `godot/src/World/` | 20 fájl / ~2 163 sor | **Újraírandó (algoritmusok maradnak)** | `SurfaceTool`/`ArrayMesh`/`MultiMeshInstance3D` → Unity `Mesh` API, `LODGroup`, `Graphics.RenderMeshInstanced`, URP `Volume`, `ParticleSystem`, New Input System. |
| **UI / HUD** (`HudController` 218, `TitleScreen` 94, `UiThemeBuilder` 77, `DebugOverlay` 60, `MinimapControl` 54) | `godot/src/Ui/` | 5 fájl / 503 sor | **Újraírandó** | **UI Toolkit (UXML + USS)** ajánlott (legközelebb áll a Godot Control + kódos theme szemlélethez), alternatíva: uGUI + TextMeshPro. |
| **Jelenetek** (`Main.tscn`, `DevSandbox.tscn`) | `godot/scenes/` | 2 fájl | **Újraírandó** | Unity `.unity` scene-ek. |

---

## 3. Ajánlott Unity Architektúra és Mappaszerkezet

Párhuzamos átállásnál (hogy a Godot verzió addig is működőképes maradjon) érdemes a közös magot kiemelni, vagy legalább a `.csproj` fájlokat megosztani:

```text
thimble-acres/
├── core/                         # (Fázis 0) Kiemelt motorfüggetlen C# mag
│   ├── ThimbleAcres.Sim/         # Multi-target: netstandard2.1;net8.0
│   ├── ThimbleAcres.City/        # Multi-target: netstandard2.1;net8.0
│   └── ThimbleAcres.Tests/       # dotnet test (net8.0)
├── godot/                        # Meglévő Godot 4 projekt (core/-ra hivatkozik)
├── unity/                        # Új Unity 6 LTS (URP) projekt
│   ├── Assets/
│   │   ├── Plugins/ThimbleAcres/ # Beemelt core DLL-ek (vagy UPM lokális csomag)
│   │   ├── Scenes/               # Main.unity, DevSandbox.unity
│   │   ├── Scripts/
│   │   │   ├── Bootstrap/        # GameBootstrap, SettingsManager, Locale
│   │   │   ├── World/            # DioramaWorld, TerrainMeshBuilder, Makett/, Fx/
│   │   │   ├── Audio/            # SynthEngine (OnAudioFilterRead), AudioManager
│   │   │   └── Ui/               # HUD, TitleScreen, Minimap, DebugOverlay
│   │   ├── Shaders/              # Water.shader, Foliage.shader, DitherLod.shader
│   │   ├── Settings/             # URP-DesktopHigh, URP-Mobile, VolumeProfiles
│   │   └── UI/                   # UXML + USS stíluslapok
│   └── Packages/                 # URP, Input System, TextMeshPro / UI Toolkit
├── reference/                    # Eredeti webes Three.js referencia
└── docs/                         # Tervek és dokumentáció
```

### Kritikus technikai eltérések (Godot vs. Unity — pontosított lista)
1. **`.NET` és C# verzió (konkrét találatok `Sim` + `City`-ben):**  
   A `ThimbleAcres.Sim.csproj` és `ThimbleAcres.City.csproj` jelenleg `net8.0` + `<LangVersion>latest</LangVersion>` + `<ImplicitUsings>enable</ImplicitUsings>`. Unity 6-ban a Mono/IL2CPP **`netstandard2.1`** BCL API-t támogat.
   - **Előfordordított `netstandard2.1` DLL stratégia (ajánlott):** A `.NET 10 SDK`-val (`dotnet build -f netstandard2.1`) fordított DLL-ekben a **file-scoped namespace-ek (28 fájl)** és a **`record struct`-ok (19 db)** módosítás nélkül maradhatnak! (Csak akkor kell őket átírni C# 9-re, ha nyers `.cs` forrásként, `.asmdef`-fel emeljük be a Unitybe.)
   - **Tényleges `netstandard2.1` API-hiányok, amiket Fázis 0-ban javítani kell:**
     - `PriorityQueue<TElement, TPriority>` (`Pathfinder.cs:12`, 1 hely) → nincs `netstandard2.1`-ben; egy ~30 soros belső bináris min-heap (`SimplePriorityQueue`) megoldja.
     - `ArgumentNullException.ThrowIfNull(...)` (26 hely) → egy belső `Guard.NotNull` vagy `#if !NET6_0_OR_GREATER` shim megoldja.
     - `System.Text.Json` (4 fájl, pl. `ModLoader.cs`, `SaveCodec.cs`) → `netstandard2.1`-hez NuGet csomagként beemelendő, vagy átállás `Newtonsoft.Json`-ra (`com.unity.nuget.newtonsoft-json`).
     - *(Megjegyzés: a 13 db `Math.Clamp` hívás része a `netstandard2.1`-nek, nem igényel módosítást.)*
2. **Koordináta-rendszer (Jobbkezes vs. Balkezes):**  
   - Godot: jobbkezes (`+X` jobbra, `+Y` fel, `-Z` előre).
   - Unity: balkezes (`+X` jobbra, `+Y` fel, `+Z` előre).
   - **Hatása:** A `TerrainMeshBuilder` és `Makett/*` procedurális mesh-építőknél a háromszögek index-sorrendjét (winding order) és a Z-irányú tükrözéseket / forgásirányokat ellenőrizni kell, különben kifordulnak a normálok (inside-out mesh).
3. **Mentési és naplózási útvonalak:**  
   - Godot `ProjectSettings.GlobalizePath("user://...")` → Unity `Path.Combine(Application.persistentDataPath, ...)`.
   - A `SaveCodec` és `ShareCodeService` formátuma 100%-ban azonos maradhat, így a Godot-os és Unity-s mentések átjárhatók lesznek.

---

## 4. Részletes, Fázisokra Bontott Migrációs Ütemterv (Fázis 0–7, alfázisokra és alpontokra bontva)

> **Jelölés:** `- [x]` elkészült, `- [ ]` függőben. A migráció lezárása után a [PLAN.md](PLAN.md) és [TAX_ECONOMY_PLAN.md](TAX_ECONOMY_PLAN.md) pontjait is tételesen kipipáljuk.

---

### 0. Fázis — Környezet, Branch-előkészítés és Közös C# Mag (`core/`) (1–2 nap)
#### 0.1 Fejlesztői környezet és eszközlánc
- [x] **0.1.1** Unity CLI (`1.4.0`) telepítése, bejelentkezés és **Unity Personal** licenc aktiválása.
- [x] **0.1.2** Unity 6 Editor (**`6000.7.1f1`**, `x86_64`) és **Unity Hub (`4.0.4`)** telepítése, szoftverfeltételek elfogadása (`unity terms accept`).
- [x] **0.1.3** `.NET 10 SDK` (`10.0.405`) és **Godot 4.8 (.NET)** telepítése, `ThimbleAcres.csproj` 0-hibás baseline build ellenőrzése.
- [x] **0.1.4** Asztali parancsikonok létrehozása (**Godot 4.8 (.NET)**, **Unity 6000.7.1f1**, **Unity Hub**).
- [ ] **0.1.5** Visual Studio telepítésének lezárása és beállítása külső szerkesztőnek Unityben (*Edit → Preferences → External Tools*).
#### 0.2 `Unity` ág és mappastruktúra előkészítése
- [x] **0.2.1** `Unity` branch létrehozása a `Godot` ágból és `origin/Unity` tracking beállítása.
- [x] **0.2.2** `godot/`, `reference/` és `scripts/` áthelyezése `z_legacy/` alá (`git mv`, history megőrzéssel).
- [x] **0.2.3** `core/` és `unity/Assets/...` vázmappák létrehozása.
- [x] **0.2.4** `.gitignore` frissítése Unity 6 szabályokkal (`unity/`-ra szűkítve, hogy `core/` `.csproj`/`.sln` fájlok verziókezeltek maradjanak).
- [x] **0.2.5** `PLAN.md` és `TAX_ECONOMY_PLAN.md` átemelése `Docs`-ból és Unity 6 (0. és 1. fázis) hozzáadása.
#### 0.3 `core/` projektek kiemelése (`Sim`, `City`, `Tests`)
- [x] **0.3.1** `ThimbleAcres.Sim` (27 fájl) átemelése `z_legacy/godot/src/Sim/` alól `core/ThimbleAcres.Sim/` alá.
- [x] **0.3.2** `ThimbleAcres.City` (1 fájl) és `Locale.cs` (1 fájl) átemelése `core/ThimbleAcres.City/` és `core/ThimbleAcres.Sim/I18n/` alá.
- [x] **0.3.3** `ThimbleAcres.Tests` (16 xUnit tesztosztály) átemelése `core/ThimbleAcres.Tests/` alá.
- [x] **0.3.4** Közös `core/ThimbleAcres.Core.sln` létrehozása.
- [x] **0.3.5** `dotnet test core/ThimbleAcres.Core.sln` 100%-os zöld állapotának visszaigazolása (`53/53 passed`).
#### 0.4 `netstandard2.1;net8.0` multi-target és API-kompatibilitás
- [x] **0.4.1** `<TargetFrameworks>netstandard2.1;net8.0</TargetFrameworks>` beállítása `ThimbleAcres.Sim.csproj` és `ThimbleAcres.City.csproj` fájlokban.
- [x] **0.4.2** `Pathfinder.cs:12` (`PriorityQueue`) kiváltása belső ~30 soros `SimplePriorityQueue` bináris min-heap osztállyal.
- [x] **0.4.3** `ArgumentNullException.ThrowIfNull` (26 hely) egységesítése belső `Guard.NotNull` / `#if !NET6_0_OR_GREATER` shim-mel.
- [x] **0.4.4** `System.Text.Json` (4 fájl: `ModLoader`, `SaveCodec`, stb.) `netstandard2.1` kompatibilitás megoldása (`System.Text.Json` `8.0.5` NuGet csomag).
- [x] **0.4.5** `dotnet build core/ThimbleAcres.Core.sln` (`netstandard2.1` + `net8.0`) és `dotnet test` 0 warning + 0 error igazolása.
#### 0.5 DLL / UPM beemelési csővezeték
- [x] **0.5.1** Build-script (`core/sync-to-unity.ps1`) írása, amely a `netstandard2.1` DLL-eket `unity/Assets/Plugins/ThimbleAcres/` alá másolja.
- [x] **0.5.2** `link.xml` létrehozása IL2CPP code-stripping ellen a szerializált DTO és mentési típusokra.
- [x] **0.5.3** `using UnityEngine;` és `using Godot;` mentességének automatizált ellenőrzése `core/` alatt (`0 találat`).
- [x] **0.5.4** Fázis 0 ellenőrzés: 16 tesztosztály (53 teszt) zöld, `netstandard2.1` DLL-ek előállnak.
- [x] **0.5.5** Fázis 0 lezáró commit és push a `Unity` ágra.

---

### 1. Fázis — Unity 6 URP Projekt Váz és Bootstrap (1–2 nap)
#### 1.1 Unity 6 (`6000.7.1f1`) URP projekt inicializálása
- [x] **1.1.1** Unity 6 URP 3D projekt inicializálása a `unity/` mappában (`ProjectSettings/`, `Packages/manifest.json`).
- [x] **1.1.2** Alap UPM csomagok telepítése (`com.unity.render-pipelines.universal`, `com.unity.inputsystem`, `com.unity.pipeline 1.2.0`, `com.unity.cinemachine 3.1.8`).
- [x] **1.1.3** `Linear` color space, New Input System és alap URP sablon-beállítások (`Assets/Settings/`).
- [x] **1.1.4** `Main.unity` és `DevSandbox.unity` jelenetek létrehozása és felvétele `EditorBuildSettings`-be.
- [x] **1.1.5** `unity command console status` 0-hibás ellenőrzés és tiszta restore-point commit.
#### 1.2 Assembly Definition (`.asmdef`) határok
- [x] **1.2.1** `ThimbleAcres.Bootstrap.asmdef` létrehozása (`Assets/Scripts/Bootstrap/`).
- [x] **1.2.2** `ThimbleAcres.World.asmdef` létrehozása (`Assets/Scripts/World/`).
- [x] **1.2.3** `ThimbleAcres.Audio.asmdef` létrehozása (`Assets/Scripts/Audio/`).
- [x] **1.2.4** `ThimbleAcres.Ui.asmdef` létrehozása (`Assets/Scripts/Ui/`).
- [x] **1.2.5** `ThimbleAcres.PlayModeTests.asmdef` létrehozása (`Assets/Tests/`).
#### 1.3 `GameBootstrap` és életciklus (`Main.cs` → Unity)
- [x] **1.3.1** `GameBootstrap : MonoBehaviour` (`Awake`/`Start`/`Update`/`OnDestroy`) megírása.
- [x] **1.3.2** `CompositionRoot`, `FarmSim`, `SimClock`, `SaveManager`, `GameLogger` bekötése.
- [x] **1.3.3** `UnityStorage : IStorage` implementálása `Application.persistentDataPath` alapon.
- [x] **1.3.4** `UnityClock : IClock` és parancssori argumentumok (`--seed`, `--mode`, `--log-level`) bekötése.
- [x] **1.3.5** Headless / PlayMode smoke teszt: szimuláció tickel, napváltás és mentés/betöltés hibátlanul fut (`SMOKE_OK`).
#### 1.4 `SettingsManager` és `Locale` adapterek
- [x] **1.4.1** `SettingsManager` átírása Unity `Screen`, `QualitySettings` és URP minőségi szintre.
- [x] **1.4.2** Beállítások JSON mentése/betöltése `Application.persistentDataPath/settings.json` útvonalra.
- [x] **1.4.3** `Locale` bekötése élő HU/EN nyelvváltási eseménnyel (`OnNyelvValtozott`).
- [x] **1.4.4** `Application.logMessageReceived` és crash-log forgatás bekötése.
- [x] **1.4.5** Fázis 1 lezáró ellenőrzés (0 konzolhiba, 0 figyelmeztetés) és commit.

---

### 2. Fázis — 3D Dioráma, Makett-generátorok és Shaderek (4–6 nap)
#### 2.1 Központi `ProceduralMeshBuilder` és koordináta-adapter
- [x] **2.1.1** `ProceduralMeshBuilder` megírása (vertex pozíció, normál, `Color32` vertex color, UV, submesh/index puffer).
- [x] **2.1.2** Balkezes winding-order és Z-tengely konverzió egységesítése (kifordult normálok kizárása).
- [x] **2.1.3** Alap primitív-építők (doboz, henger, kúp, tető, ferde sík) a makettekhez.
- [x] **2.1.4** `WorldResourcePool` átírása Unity `Mesh` és `Material` cache-re (`OnDestroy` felszabadítással).
- [x] **2.1.5** `DevSandbox.unity` vizuális ellenőrzés: helyes normálok, vertex színek és árnyékvetés.
#### 2.2 Terep és dioráma alap (`TerrainMeshBuilder`, `DioramaWorld`)
- [x] **2.2.1** `TerrainMeshBuilder` domborzat- és talajrács generálás átírása.
- [x] **2.2.2** Vízfelület, patak/tó meder és partvonal generálása.
- [x] **2.2.3** Utak, kerítések és telekhatárok procedurális kirajzolása.
- [x] **2.2.4** Évszakos vertex-szín átmenetek (tavasz, nyár, ősz, tél) bekötése.
- [x] **2.2.5** `LodController` átültetése Unity holtsávos távolság-alapú LOD-vezérlőre.
#### 2.3 Makett-generátorok (`Makett/*`)
- [x] **2.3.1** `MakettHouses` (tanyaház, pajta, siló, lakóépületek) átültetése.
- [x] **2.3.2** `MakettFlora` (fák, bokrok, sövények, téli hó-maszk normálok) átültetése.
- [x] **2.3.3** `MakettEntities` (állatok, gépek) átültetése.
- [x] **2.3.4** `MakettCraft` (műhelyek, kézműves épületek) átültetése.
- [x] **2.3.5** Makett-készlet `0 hiba / 0 figyelmeztetés` ellenőrzése Unity Editorban.
#### 2.4 Parcellák és növény-renderelés (`PlotRenderer`)
- [x] **2.4.1** Parcellák és növényfajta növekedési fázisainak procedurális mesh-generálása.
- [x] **2.4.2** GPU Instancing (`Graphics.RenderMeshInstanced`) allokációmentes `Matrix4x4[]` pufferekkel.
- [x] **2.4.3** Talajállapot és növekedési magasság vizuális megjelenítése (`PlotSystem.Tablak`).
- [x] **2.4.4** Részleges (`dirty`) frissítés, hogy ne épüljön újra minden tickben.
- [x] **2.4.5** Teljesítmény- és fordítási ellenőrzés 0 hibával.
#### 2.5 A 3 egyedi URP HLSL shader (+ `VertexColorLit`) átírása
- [x] **2.5.1** `Water.shader` (URP Transparent, `wave_speed=1.4`, `wave_scale=2.6`, `u_ice`, Fresnel, ripple).
- [x] **2.5.2** `Foliage.shader` (URP Lit `Cull Off`, vertex X-sway `u_wind_strength=0.4`, vertex color + hó-maszk `u_snow`).
- [x] **2.5.3** `DitherLod.shader` (URP Lit + 4×4 Bayer screen-space dither `clip()`, `u_fade`, vertex color albedo).
- [x] **2.5.4** SRP Batcher (`CBUFFER_START(UnityPerMaterial)`) és `#pragma multi_compile_instancing` mindegyik shaderben.
- [x] **2.5.5** Shader-fordítási ellenőrzés (`SHADERS_OK`, 0 konzolhiba); Fázis 2 commit.

---

### 3. Fázis — Fények, Post-processing, Kamera és Interakció (2–4 nap)
#### 3.1 Napszakos és évszakos fények (`SkyLighting`, `NightLights`)
- [x] **3.1.1** `SkyLighting`: napszak- és évszakfüggő `Directional Light` irány, szín és intenzitás.
- [x] **3.1.2** Égbolt és ambient színátmenetek (`RenderSettings.ambientMode = AmbientMode.Trilight`).
- [x] **3.1.3** `NightLights`: esti ablakfények és lámpások automatikus felkapcsolása szürkületkor.
- [x] **3.1.4** `ArtDirection` színpaletta-konstansok átemelése.
- [x] **3.1.5** Napszakos fényciklus bekötése a `Main.unity` jelenetbe.
#### 3.2 URP `Volume` Post-processing (a „makett-szépség” kulcsa)
- [x] **3.2.1** Kódból épített globális `Volume` + `VolumeProfile` (`ThimbleAcres_MakettProfile.asset`, `renderPostProcessing = true`).
- [x] **3.2.2** ACES Filmic Tonemapping és finom meleg Color Grading beállítása.
- [x] **3.2.3** Lágy árnyékok és makett kontraszt/szaturáció hangolása.
- [x] **3.2.4** Finom Bloom (esti lámpákhoz), Vignette és opcionális Depth of Field (tilt-shift dioráma hatás).
- [x] **3.2.5** `SettingsManager` összekötése High / Medium / Low minőségi szintekkel.
#### 3.3 Kamera, kijelölés és fotó mód (`CameraRig`, `TilePicker`, `PhotoMode`)
- [x] **3.3.1** `CameraRig` (orbit, zoom, pan, pálya-határok) New Input System-mel, bekötve a `Main Camera`-ra.
- [x] **3.3.2** Smooth WASD/nyilak + egérgörgő + jobb-klikk orbit vezérlés.
- [x] **3.3.3** `TilePicker` (matematikai sík/rács raycast + procedurális kijelölő-keret).
- [x] **3.3.4** `PhotoMode` (tilt-shift DoF kapcsolása, `ScreenCapture` mentés).
- [x] **3.3.5** Fázis 3 ellenőrzés (`PHASE3_WIRED`, 0 konzolhiba) és commit.

---

### 4. Fázis — Gépek, Környezeti Élet, FX és DSP Audió (2–3 nap)
#### 4.1 Gépek és élővilág (`MachineActor`, `AmbientLife`)
- [x] **4.1.1** `MachineActor` (traktor/kombájn útvonalkövetés, motor-rezgés animáció) bekötve a `Gep_Traktor`-ra.
- [x] **4.1.2** `AmbientLife` (5 procedurális köröző madár a dioráma felett) bekötve a `Main.unity`-be.
- [x] **4.1.3** Flotta-állapot (`Fleet` / `CsempePoz[]`) szinkronizálási API (`SetUtvonal`).
- [x] **4.1.4** Folyamatos mozgás- és iránykövetés (`Quaternion.Slerp`).
- [x] **4.1.5** Teljesítmény- és 0-hiba ellenőrzés.
#### 4.2 Időjárás és partikula effektek (`WeatherFx`, `FxSystem`)
- [x] **4.2.1** `WeatherFx`: eső és hó kódból konfigurált Unity `ParticleSystem`-mel.
- [x] **4.2.2** `FxSystem`: vetés, aratás/pelyva és pénz partikula-effektek (`Villant`).
- [x] **4.2.3** `ParticleSystem` újrafelhasználás (nincs per-frame `Instantiate`/`Destroy`).
- [x] **4.2.4** URP `Particles/Unlit` anyag bekötve mindkét rendszerhez.
- [x] **4.2.5** Vizuális és 0-hiba ellenőrzés.
#### 4.3 DSP Audió (`SynthEngine`, `AudioManager`)
- [x] **4.3.1** `SynthEngine` 16-csatornás allokációmentes DSP mag Unity `AudioSource` + `OnAudioFilterRead`-re.
- [x] **4.3.2** Dinamikus mintavételi frekvencia kezelése (`AudioSettings.outputSampleRate`).
- [x] **4.3.3** `AudioManager` évszakos pentaton zene és SFX triggerek (`Kattintas`, `Vetes`, `Aratas`, `Penz`).
- [x] **4.3.4** Master hangerő bekötve (`SettingsManager` → `AudioListener.volume`).
- [x] **4.3.5** Fázis 4 ellenőrzés (`PHASE4_WIRED`, 0 konzolhiba) és commit.

---

### 5. Fázis — Kód-alapú UI Toolkit HUD, Panelek és Lokalizáció (3–5 nap)
#### 5.1 UI alapok és stílusrendszer (`UiThemeBuilder`)
- [x] **5.1.1** `UIDocument` + `PanelSettings` létrehozása (`ThimbleAcres_PanelSettings.asset`, `ScaleWithScreenSize` 1920×1080).
- [x] **5.1.2** `UiThemeBuilder` átírása UI Toolkit stílus-segédosztályra (makett fa/pergamen színpaletta és tipográfia).
- [x] **5.1.3** Közös komponensek (panel, gomb, címke) 100%-ban C#-ból.
- [x] **5.1.4** UI `PickingMode.Ignore` a háttérkonténereken a 3D `TilePicker` raycast átengedéséhez.
- [x] **5.1.5** 0 `OnGUI` és 0 külső képfájl ellenőrzése.
#### 5.2 Kezdőképernyő és Fő HUD (`TitleScreen`, `HudController`)
- [x] **5.2.1** Kezdőképernyő overlay (`Játék indítása` + DSP kattintás hang).
- [x] **5.2.2** Felső HUD sáv (cím, pénz, dátum/évszak, sebességvezérlő: `⏸` / `1×` / `2×` / `4×`).
- [x] **5.2.3** Eszközválasztó (Kamera, Szántás, Vetés, Aratás) bekötve `TilePicker` + `FxSystem` + `AudioManager`-hez.
- [x] **5.2.4** Fotó mód (`📷`) és F3 DebugOverlay gomb a felső sávban.
- [x] **5.2.5** Élő HU/EN nyelvváltás (`HU/EN` gomb → `SettingsManager` + `Locale`).
#### 5.3 Minimap és Debug Overlay (`MinimapControl`, `DebugOverlay`)
- [x] **5.3.1** Dinamikus `Texture2D` minimap a `FarmMap.AlapRacs()` alapján a jobb alsó sarokban.
- [x] **5.3.2** `DebugOverlay`: FPS, frame idő (ms), managed memória (MB), sebesség (`F3` kapcsoló).
- [x] **5.3.3** `PhotoMode` UI elrejtés/visszahozás bekötése.
- [x] **5.3.4** Billentyűparancsok (New Input System: `F3`, `WASD`, `Q/E`).
- [x] **5.3.5** Fázis 5 ellenőrzés (`PHASE5_WIRED`, 0 konzolhiba) és commit.

---

### 6. Fázis — Multiplatform Build, Paritás és Tesztelés (2–3 nap)
#### 6.1 Asztali és mobil buildek
- [x] **6.1.1** **Windows** (x64) build (`unity/Builds/Windows/ThimbleAcres.exe`) elindítva és konfigurálva (`Main.unity`).
- [ ] **6.1.2** **Linux** (x64, Vulkan + `-force-glcore`) build (Linux build support modul hozzáadása után).
- [ ] **6.1.3** **macOS** (Universal / Apple Silicon, Metal) build profil.
- [ ] **6.1.4** **Android** (ARM64, IL2CPP, Vulkan + OpenGLES3) build (Android modul hozzáadása után).
- [ ] **6.1.5** **WebGL** (opcionális): `AudioClip.Create` fallback.
#### 6.2 Paritás-ellenőrzés és terv-szinkron
- [x] **6.2.1** Közös `SaveCodec` (`ThimbleAcres.Sim.dll`) bekötve Unityben — bitpontos mentési formátum Godot-tal.
- [x] **6.2.2** Közös `ShareCodeService` (`ThimbleAcres.Sim.dll`) — 100% kétirányú (Godot ↔ Unity) megosztókód-paritás.
- [x] **6.2.3** `dotnet test core/ThimbleAcres.Core.sln` (53/53 xUnit teszt) és Unity Editor 0-hiba ellenőrzés.
- [x] **6.2.4** **Terv-audit:** a [PLAN.md](PLAN.md) és [TAX_ECONOMY_PLAN.md](TAX_ECONOMY_PLAN.md) állapotának tételes felmérése.
- [x] **6.2.5** Fázis 6 lezáró commit és push a `Unity` ágra.

---

### 7. Fázis — Kivezetés és CI/CD (1 nap)
#### 7.1 Automatizálás és ág-karbantartás
- [ ] **7.1.1** GitHub Actions workflow frissítése `core/` (`dotnet build` + `dotnet test`, `netstandard2.1` + `net8.0`) futtatására.
- [ ] **7.1.2** Opcionális Unity build / teszt CI lépés (`game-ci/unity-builder` vagy lokális `unity-cli`).
- [ ] **7.1.3** `README.md` frissítése a Unity 6 + `core/` build és indítási leírással.
- [ ] **7.1.4** `z_legacy/` állapotának véglegesítése (referenciaként megőrzés vagy archiválás).
- [ ] **7.1.5** Migráció lezárása, release tag létrehozása, átállás a [PLAN.md](PLAN.md) 2+ fázisaira.

---

## 5. Kockázatok és Megoldásaik

| Kockázat | Valószínűség | Hatás | Megoldás / Mérséklés |
| :--- | :--- | :--- | :--- |
| **`netstandard2.1` / C# 9 inkompatibilitás** a `Sim` magban | Magas | Közepes | Fázis 0-ban elvégezve, még a Unity kód megírása előtt. |
| **Kifordult mesh-ek / normálok** a balkezes koordináta-rendszer miatt | Magas | Közepes | Egyetlen központi `MeshBuilder` adapterben kezeljük a háromszög-sorrendet. |
| **WebGL + `OnAudioFilterRead` korlát** | Biztos (ha WebGL cél) | Magas | WebGL buildnél procedurális `AudioClip.Create` + `SetData` (előgenerált hangminták) használata a valós idejű DSP helyett. |
| **Régebbi Linux GPU / Editor lassúság** | Közepes | Közepes | URP Low profil OpenGLCore-ral; a szimulációs fejlesztés és tesztelés továbbra is gyors IDE + `dotnet test` alatt történik. |
| **Unity licenc / fiók kötöttség** | Alacsony (indie bevételig) | Alacsony–Közepes | Unity 6 Personal feltételek (éves bevételi küszöb) szem előtt tartása; a tiszta C# mag miatt a vendor lock-in minimális. |

---

## 6. Becsült Munkaráfordítás

Mivel a teljes játéklogika, gazdaság, mentés, i18n és tesztkészlet **már kész van tiszta C#-ban**, nem nulláról indul az újraírás, csak a prezentációs és motor-illesztési réteg készül el újra:

- **MVP (játszható 3D dioráma + alap HUD + mentés):** ~8–12 munkanap
- **Teljes feature-paritás (összes FX, DSP audió, fotó mód, teljes HUD, Android/Linux/Windows buildek):** ~15–22 munkanap
