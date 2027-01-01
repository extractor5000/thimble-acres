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

## 4. Fázisokra bontott Migrációs Ütemterv

### Fázis 0 — Közös C# mag előkészítése (1–2 nap)
- [ ] `ThimbleAcres.Sim` és `ThimbleAcres.City` átállítása `netstandard2.1;net8.0` multi-targetre.
- [ ] C# 9 / `netstandard2.1` kompatibilitási javítások elvégzése (fordítási figyelmeztetések nélkül).
- [ ] Ellenőrzés: `dotnet test` továbbra is 100% zöld, a Godot projekt továbbra is hibátlanul fordul és fut.
- [ ] Döntés: a mag DLL-ként (`dotnet build -f netstandard2.1`) vagy lokális UPM csomagként kerüljön be a `unity/` projektbe (a lokális UPM csomag + `.asmdef` jobb hibakeresést ad).

### Fázis 1 — Unity 6 URP projekt váz és Bootstrap (1–2 nap)
- [ ] Unity 6 LTS projekt létrehozása **3D (URP)** sablonnal a `unity/` mappában.
- [ ] `.gitignore` bővítése Unity mappákkal (`Library/`, `Temp/`, `Obj/`, `Logs/`, `UserSettings/`).
- [ ] Alap csomagok beállítása: `Universal RP`, `Input System`, `UI Toolkit` (beépített).
- [ ] `GameBootstrap.cs` megírása (`Main.cs` megfelelője): `CompositionRoot`, `FarmSim`, `SimClock`, `SaveManager`, `GameLogger`, `SettingsManager` bekötése.
- [ ] Headless / Console smoke ellenőrzés: a szimuláció tickel, napváltás és mentés/betöltés működik Unityben.

### Fázis 2 — 3D Dioráma, Makett-generátorok és Shaderek (4–6 nap)
- [ ] Közös `MeshBuilder` segédosztály készítése Unity `Mesh`-hez (vertex pozíció, normál, vertex color, UV, helyes winding order).
- [ ] `TerrainMeshBuilder` és `DioramaWorld` átírása (domborzat, vízfelület, utak, évszakos színezés).
- [ ] `Makett/*` modulok (`MakettHouses`, `MakettFlora`, `MakettEntities`, `MakettCraft`) átültetése.
- [ ] `PlotRenderer` (9 növényfajta növekedési fázisai, GPU instancing `Graphics.RenderMeshInstanced`-del vagy `MeshCombine`-nal).
- [ ] `LodController` és `WorldResourcePool` (anyag/mesh cache + `LODGroup`).
- [ ] A 3 egyedi shader átírása URP-re (a meglévő `.gdshader`-ek pontos paramétereivel):
  - `water.gdshader` (29 sor) → URP Transparent (`blend_mix`, `depth_draw_opaque`), világkoordinátás sin/cos vertex hullámzás (`wave_speed=1.4`, `wave_scale=2.6`, `u_ice` csillapítással), Fresnel + ripple + `water_color`/`ice_color` keverés, `Smoothness` (`1 - Roughness`: 0.88→0.70), `Metallic = 0.06`.
  - `foliage.gdshader` (19 sor) → URP Lit `Cull Off`, vertex X-irányú szél-lengés (`u_wind_strength=0.4`, `max(0, y)` súlyozással), vertex color (`COLOR.rgb`) + hó-maszk felfelé néző normálokon (`u_snow`, `snow_color`, `NORMAL.y * 0.85`), `Roughness = 0.9`.
  - `dither_lod.gdshader` (19 sor) → URP Lit + 4×4 Bayer screen-space dither `clip()` (`u_fade`), vertex color albedo, `Roughness = 0.88`.

### Fázis 3 — Fények, Post-processing, Kamera és Interakció (2–4 nap)
- [ ] `SkyLighting` + `NightLights` (napszak- és évszakfüggő `Directional Light`, égbolt/ambient színátmenetek, esti lámpák).
- [ ] **URP `Volume` profil (a "makett-szépség" kulcsa):**
  - ACES Filmic Tonemapping, finom meleg Color Grading
  - SSAO (Screen Space Ambient Occlusion — a kis házak és növények érintkezéséhez)
  - Lágy kaszkádolt árnyékok (2048px, lágy bias)
  - Finom Bloom (esti lámpákhoz) és opcionális Depth of Field (tilt-shift dioráma hatás)
- [ ] `RenderQualityManager` (High / Medium / Low URP Asset váltás; Desktop vs. Android / gyengébb GPU profil).
- [ ] `CameraRig` (orbit, zoom, pan, smooth damping) + `TilePicker` (sík/rács raycast, kijelölés-keret) + `PhotoMode`.

### Fázis 4 — Gépek, Környezeti Élet, FX és DSP Audió (2–3 nap)
- [ ] `MachineActor` (traktor/kombájn mozgás, aratási animáció) + `AmbientLife`.
- [ ] `WeatherFx` (eső, hó, szél) és `FxSystem` (vetés, pelyva/aratás, pénz/ikon effektek) Unity `ParticleSystem`-mel.
- [ ] `SynthEngine` átkötése Unity `AudioSource` + `OnAudioFilterRead(float[] data, int channels)`-re (figyelve a mintavételi frekvenciára: `AudioSettings.outputSampleRate`).
- [ ] `AudioManager` (évszakos zene és SFX triggerelés).

### Fázis 5 — UI / HUD és Lokalizáció (3–5 nap)
- [ ] `TitleScreen` (új játék, folytatás, mentés/megosztókód, nyelv, beállítások).
- [ ] `HudController` (felső sáv: pénz, dátum, évszak, időjárás, sebesség; eszközválasztó; 9 növényes magválasztó pontos költségekkel; raktár és eladás tételes bontás; piac).
- [ ] `MinimapControl` (dinamikus `Texture2D` vagy másodlagos ortografikus kamera `RenderTexture`-re).
- [ ] `DebugOverlay` (FPS, memória, draw calls, szimulációs tick idő).
- [ ] `Locale` bekötése (magyar / angol élő nyelvváltás).

### Fázis 6 — Multiplatform Build, Paritás és Tesztelés (2–3 nap)
- [ ] **Windows** (x64, IL2CPP/Mono) build & smoke teszt.
- [ ] **Linux** (x64, Vulkan + `-force-glcore` teszt régebbi AMD/OpenGL kártyán).
- [ ] **macOS** (Universal / Apple Silicon, Metal) build.
- [ ] **Android** (ARM64, IL2CPP, Vulkan + OpenGLES3 fallback, érintéses kamera-kezelés).
- [ ] **WebGL (opcionális):** külön audio fallback vizsgálata (`OnAudioFilterRead` nem fut WebGL-en → előgenerált `AudioClip` PCM pufferek vagy WebAudio bridge szükséges!).
- [ ] **Paritás-ellenőrzés:** Godot-ban elmentett játékállás és megosztókód betöltése Unityben.

### Fázis 7 — Kivezetés és CI/CD (1 nap)
- [ ] GitHub Actions workflow (`game-ci/unity-builder` vagy lokális build scriptek) + `dotnet test` a `core/` magra.
- [ ] Döntés a `godot/` ág sorsáról (archiválás külön branchre vagy kivezetés).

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
