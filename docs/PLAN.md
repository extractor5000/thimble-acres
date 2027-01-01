# Thimble Acres · Tenyérnyi Tanya — Unity 6 (URP) C# Fejlesztési és Bővítési Terv (NextGen)

> **Előfeltétel:** Ez a terv a [UNITY_MIGRATION_PLAN.md](UNITY_MIGRATION_PLAN.md) (Godot 4 → Unity 6 URP migrációs terv) **utáni** egységes Unity 6 fejlesztési útiterv. A 0. és 1. fázis tartalmazza a Unity-specifikus átállási és környezeti alapokat; a 2–15. fázisok a közös, motorfüggetlen `core/` magra és a `unity/` prezentációs rétegre épülnek.

## Cél

A `z_legacy/reference/` (webes Three.js) és `z_legacy/godot/` (Godot 4.8 C#) előzményekre építve a teljes **Thimble Acres (Tenyérnyi Tanya)** játék és a **Tanya → Falu → Város** fejlődési ív kiépítése **Unity 6 (`6000.7.1f1`) + URP** alatt — **100%-ban külső bináris assetek nélkül, kizárólag C# és HLSL kódból** (procedurális 3D mesh, URP shaderek, UI Toolkit, DSP audió), multiplatform célzással (**Windows / Linux / macOS / Android**, opcionálisan **iOS / WebGL**).

---

## Rögzített döntések

> [!IMPORTANT]
> - **Branch- és mappastruktúra (`Unity` ág):**
>   - `core/` — Motorfüggetlen C# mag (`ThimbleAcres.Sim`, `ThimbleAcres.City`, `ThimbleAcres.Tests`), multi-target: `netstandard2.1;net8.0`.
>   - `unity/` — Unity 6 (`6000.7.1f1`) URP projekt (`Assets/Scripts/`, `Assets/Shaders/`, `Assets/Scenes/`, `Assets/Plugins/ThimbleAcres/`).
>   - `z_legacy/` — Archivált `godot/`, `reference/` és `scripts/` mappák (referenciaként megőrizve).
>   - `Godot` branch — Külön, érintetlen Godot 4.8 ág.
> - **100% kód-alapú, asset-mentes Unity megközelítés:**
>   - Nincs külső `.fbx`, `.png` vagy `.wav`: a 3D világ `UnityEngine.Mesh` + `Graphics.RenderMeshInstanced` alapon, a 3 shader URP HLSL-ben, a UI kódból épített **UI Toolkit**-tel, a hang pedig `AudioSource` + `OnAudioFilterRead` DSP-vel készül.
> - **Renderelő és hardver-kompatibilitás:**
>   - **Unity 6 Universal Render Pipeline (URP)** több minőségi profillal (`URP-DesktopHigh`, `URP-Balanced`, `URP-MobileLow`), ACES Filmic Tonemapping, SSAO, lágy kaszkádolt árnyékok (2048px), finom Bloom.
>   - Széles GPU-támogatás: Windows (DX11/DX12/Vulkan), Linux (Vulkan + OpenGLCore fallback), macOS (Metal), Android (Vulkan + OpenGLES3).
> - **Könnyű elválaszthatóság:** A városépítő és adózási kód külön `core/ThimbleAcres.City/` névtérben él (`ThimbleAcres.Sim` nem függhet tőle). A `GameMode` (`ClassicFarm` vs `CityStrategy`) kapcsolóval az alap farmjáték önállóan is játszható marad.
> - **Licenc, Copyright és védjegy:** Saját kód MIT licenc alatt (`Copyright (c) 2026 hariel1985` megőrzése); Unity 6 Personal feltételek figyelembevételével. Más védjegye (pl. *„SimCity”*) nem használható.

---

## Rendszerarchitektúra

```mermaid
flowchart TD
    Legacy["z_legacy/ (Godot 4.8 + Webes Three.js referencia)"] -.->|Migráció & paritás| Core
    subgraph Core["core/ (Tiszta C#, netstandard2.1;net8.0)"]
        Sim["ThimbleAcres.Sim (FarmSim, FarmMap, PlotSystem, Save, I18n)"]
        City["ThimbleAcres.City (Városépítő + Economy/Adózás)"]
        Tests["ThimbleAcres.Tests (16+ xUnit tesztosztály — dotnet test)"]
    end
    subgraph UnityProj["unity/ (Unity 6000.7.1f1 + URP)"]
        Plugins["Assets/Plugins/ThimbleAcres/ (Core DLL / UPM)"]
        Bootstrap["Scripts/Bootstrap/ (GameBootstrap, SettingsManager, Locale)"]
        World["Scripts/World/ + Shaders/ (MeshBuilder, Diorama, Makett, URP HLSL)"]
        Audio["Scripts/Audio/ (SynthEngine OnAudioFilterRead, AudioManager)"]
        Ui["Scripts/Ui/ (UI Toolkit HUD, TitleScreen, Minimap, DebugOverlay)"]
        Scenes["Scenes/ (Main.unity, DevSandbox.unity)"]
    end
    Tests --> Sim
    Tests --> City
    Sim --> Plugins
    City --> Plugins
    Bootstrap --> Plugins
    Bootstrap --> World
    Bootstrap --> Audio
    Bootstrap --> Ui
```

---

## Részletes 16 Fázisú Fejlesztési Terv (0–15. Fázis, 10 × 5 bontásban)

### 0. Fázis — Unity 6 URP Migrációs Alapozás és Motor-illesztés (a `UNITY_MIGRATION_PLAN.md` alapján)
#### 0.1 Közös `core/` C# mag kiemelése és `netstandard2.1` kompatibilitás
- **0.1.1** `ThimbleAcres.Sim`, `ThimbleAcres.City` és `ThimbleAcres.Tests` átemelése `z_legacy/godot/` alól a `core/` mappába.
- **0.1.2** `<TargetFrameworks>netstandard2.1;net8.0</TargetFrameworks>` beállítása a `Sim` és `City` `.csproj` fájlokban.
- **0.1.3** `Pathfinder.cs` (`PriorityQueue`) kiváltása saját ~30 soros `netstandard2.1`-kompatibilis bináris min-heap (`SimplePriorityQueue`) osztállyal.
- **0.1.4** `ArgumentNullException.ThrowIfNull` (26 hely) egységesítése belső `Guard.NotNull` / `#if !NET6_0_OR_GREATER` shim-mel.
- **0.1.5** `System.Text.Json` (4 fájl: `ModLoader`, `SaveCodec`, stb.) `netstandard2.1` kompatibilis NuGet vagy `Newtonsoft.Json` bekötése és `dotnet test` 100% zöld igazolása.
#### 0.2 Unity 6 (`6000.7.1f1`) URP projekt inicializálása és csomagok
- **0.2.1** Unity 6 URP 3D projekt inicializálása a `unity/` mappában (`unity-cli` / Unity Hub `6000.7.1f1`).
- **0.2.2** Alap UPM csomagok bekötése: `com.unity.render-pipelines.universal`, `com.unity.inputsystem`, `com.unity.pipeline`.
- **0.2.3** `core/` DLL-ek (`dotnet build -f netstandard2.1`) automatikus másolása `unity/Assets/Plugins/ThimbleAcres/` alá (vagy lokális UPM csomag + `.asmdef`).
- **0.2.4** `Main.unity` és `DevSandbox.unity` alap jelenetek létrehozása és `EditorBuildSettings` beállítása.
- **0.2.5** `unity command console status` 0-hibás ellenőrzés és alap restore-point commit.
#### 0.3 Belépési pont (`GameBootstrap`) és mentési/beállítási adapterek
- **0.3.1** `GameBootstrap : MonoBehaviour` (`Awake`/`Start`/`Update`/`OnDestroy`) megírása a `Main.cs` helyett.
- **0.3.2** `CompositionRoot`, `FarmSim`, `SimClock`, `SaveManager`, `GameLogger` bekötése a Unity életciklusba.
- **0.3.3** `Application.persistentDataPath` alapú `IStorage` implementáció (100% mentés- és megosztókód-paritás a Godot verzióval).
- **0.3.4** `SettingsManager` átírása Unity `Screen`, `QualitySettings` és URP Asset váltásra.
- **0.3.5** `Locale` (12 sor, 0 motorfüggőség) bekötése élő HU/EN nyelvváltással.
#### 0.4 Procedurális `MeshBuilder` és balkezes koordináta-adapter
- **0.4.1** Központi `ProceduralMeshBuilder` megírása (`UnityEngine.Mesh`, `Vector3`, `Color32`, `Vector2`, `int[]`).
- **0.4.2** Godot jobbkezes → Unity balkezes koordináta- és háromszög winding-order konverzió központosítása (kifordult normálok megelőzése).
- **0.4.3** `WorldResourcePool` átírása Unity `Mesh` és `Material` cache-re (`Destroy` takarítással).
- **0.4.4** `TerrainMeshBuilder` és `DioramaWorld` alap domborzat + vízfelület + utak generálása.
- **0.4.5** `LodController` átültetése Unity `LODGroup` + távolság-alapú dither átmenetre.
#### 0.5 Makett-generátorok és növény-renderelés (`Makett/*`, `PlotRenderer`)
- **0.5.1** `MakettHouses` (tanyaház, pajta, siló, kerítés) átültetése `ProceduralMeshBuilder`-re.
- **0.5.2** `MakettFlora` (fák, bokrok, sövények, téli hó-maszk vertex normálok) átültetése.
- **0.5.3** `MakettEntities` és `MakettCraft` (állatok, gépek, műhelyek) átültetése.
- **0.5.4** `PlotRenderer` (9 növényfajta növekedési fázisai) GPU instancinggel (`Graphics.RenderMeshInstanced`).
- **0.5.5** Dinamikus évszakos színezés és növekedési frissítés allokációmentes `Matrix4x4[]` pufferekkel.
#### 0.6 A 3 egyedi URP HLSL shader átírása
- **0.6.1** `Water.shader` (URP Transparent, `wave_speed=1.4`, `wave_scale=2.6`, `u_ice`, Fresnel, ripple, `Metallic=0.06`).
- **0.6.2** `Foliage.shader` (URP Lit `Cull Off`, vertex X-lengés `u_wind_strength`, vertex color + hó-maszk `u_snow`, `NORMAL.y * 0.85`).
- **0.6.3** `DitherLod.shader` (URP Lit + 4×4 Bayer screen-space dither `clip()`, `u_fade`, vertex color albedo).
- **0.6.4** SRP Batcher kompatibilitás (`CBUFFER_START(UnityPerMaterial)`) és GPU Instancing (`#pragma multi_compile_instancing`) mindhárom shaderben.
- **0.6.5** Vizuális és shader-fordítási ellenőrzés 0 rózsaszín anyaggal és 0 konzolhibával.
#### 0.7 Fények, URP Volume Post-Processing és Kamera
- **0.7.1** `SkyLighting` + `NightLights` átírása napszak- és évszakfüggő `Directional Light` + `RenderSettings.ambientLight` vezérlésre.
- **0.7.2** Kódból épített URP `VolumeProfile`: ACES Filmic Tonemapping, meleg Color Grading, SSAO, finom Bloom.
- **0.7.3** `RenderQualityManager` (High / Medium / Low URP Asset váltás; 2048px lágy kaszkádolt árnyékok).
- **0.7.4** `CameraRig` (orbit, zoom, pan, smooth damping) + `TilePicker` (`Physics.Raycast` / matematikai sík-metszés) + New Input System.
- **0.7.5** `PhotoMode` átírása (`ScreenCapture` + opcionális Depth of Field tilt-shift hatás).
#### 0.8 Gépek, Környezeti Élet, Particle FX és DSP Audió
- **0.8.1** `MachineActor` (traktor/kombájn mozgás és aratási animáció) átírása.
- **0.8.2** `AmbientLife` (madarak, pillangók, környezeti mozgás) átírása.
- **0.8.3** `WeatherFx` (eső, hó, szél) és `FxSystem` (vetés, pelyva, pénz effektek) kódból konfigurált `ParticleSystem`-mel.
- **0.8.4** `SynthEngine` átkötése `AudioSource` + `OnAudioFilterRead(float[] data, int channels)`-re (`AudioSettings.outputSampleRate`).
- **0.8.5** `AudioManager` évszakos zene és SFX triggerelés + WebGL `AudioClip.Create` fallback terv.
#### 0.9 Kód-alapú UI Toolkit HUD és panelek
- **0.9.1** `UiThemeBuilder` átírása UI Toolkit (`VisualElement`, inline stílus / kódból generált USS) alapra.
- **0.9.2** `TitleScreen` (új játék, folytatás, mentés/megosztókód, nyelv, beállítások) megvalósítása.
- **0.9.3** `HudController` (felső sáv, eszközválasztó, 9 magválasztó, raktár, piac) 1:1 paritással.
- **0.9.4** `MinimapControl` (`Texture2D` vagy ortografikus `RenderTexture`) + `DebugOverlay` (FPS, memória, tick idő).
- **0.9.5** Esemény-alapú UI frissítés (0 `OnGUI`, 0 felesleges per-frame allokáció).
#### 0.10 Multiplatform Build, Mentés-paritás és Fázis 0 Zárás
- **0.10.1** Windows x64 build és indítási smoke teszt.
- **0.10.2** Linux x64 (Vulkan + `-force-glcore`) és macOS / Android build profilok előkészítése.
- **0.10.3** Godot-ban mentett játékállás és megosztókód betöltésének paritás-tesztje Unityben.
- **0.10.4** Teljes `dotnet test` + Unity konzol 0-hiba ellenőrzés.
- **0.10.5** Fázis 0 mérföldkő commit és tag a `Unity` ágon.

---

### 1. Fázis — Unity 6 Fejlesztői Környezet, Git Munkafolyamat és CI/Teszt Alapok
#### 1.1 Branch-stratégia és `Unity` / `Godot` szétválasztás
- **1.1.1** `Unity` branch (elsődleges Unity 6 URP ág) és `Godot` branch (megőrzött Godot 4.8 ág) szabályainak rögzítése.
- **1.1.2** `z_legacy/` (`godot/`, `reference/`, `scripts/`) csak olvasható referenciaként való kezelése.
- **1.1.3** `.gitignore` karbantartása (`unity/`-ra szűkített Unity ignore-ok, hogy `core/` `.csproj`/`.sln` fájlok verziókezeltek maradjanak).
- **1.1.4** `makett-latvany` és `Docs` ágakkal való szinkronizálási szabályok dokumentálása.
- **1.1.5** Commit-üzenet és szemantikus verziózási konvenciók rögzítése.
#### 1.2 Visual Studio, .NET 10 SDK és Unity CLI munkakörnyezet
- **1.2.1** Visual Studio + Unity Game Development workload összekötése a Unity `6000.7.1f1` External Tools beállításaival.
- **1.2.2** `.NET 10 SDK` (`10.0.405`) és `core/ThimbleAcres.sln` gyors build/test munkafolyamatának rögzítése.
- **1.2.3** `unity-cli` (`1.4.0`) + `com.unity.pipeline` parancssori vezérlés (`unity status`, `unity command console status`, `script eval`).
- **1.2.4** `.editorconfig` és egységes C# kódformázási szabályok alkalmazása `core/` és `unity/Assets/Scripts/` alatt.
- **1.2.5** Inkrementális domain-reload és Enter Play Mode Options beállítása a gyors Unity iterációhoz.
#### 1.3 Statikus kódelemzés és architektúra-szigor
- **1.3.1** `<Nullable>enable</Nullable>` és `<TreatWarningsAsErrors>` a `core/ThimbleAcres.Sim` és `core/ThimbleAcres.City` projektekben.
- **1.3.2** Roslyn analizátorok (`AnalysisLevel=latest-recommended`) és `netstandard2.1` API-kompatibilitás fordítási ellenőrzése.
- **1.3.3** Tiltott függőségek ellenőrzése: `Sim` nem hivatkozhat `City`-re és `UnityEngine`-re; `City` nem hivatkozhat `UnityEngine`-re.
- **1.3.4** Unity `.asmdef` (Assembly Definition) határok kialakítása (`ThimbleAcres.Bootstrap`, `ThimbleAcres.World`, `ThimbleAcres.Audio`, `ThimbleAcres.Ui`).
- **1.3.5** XML dokumentációs megjegyzések a publikus `core/` API-kon.
#### 1.4 URP Grafikai Profilok és GPU Kompatibilitás
- **1.4.1** Három URP Asset létrehozása kódból/beállítással: `URP-DesktopHigh`, `URP-Balanced`, `URP-MobileLow`.
- **1.4.2** Linear Color Space, HDR, 2x MSAA és 2048px kaszkádolt árnyékok konfigurálása.
- **1.4.3** SRP Batcher és GPU Instancing profilozása Unity Profilerrel.
- **1.4.4** Platform-specifikus grafikai API sorrend (Windows DX11/Vulkan, Linux Vulkan/OpenGLCore, Android Vulkan/GLES3).
- **1.4.5** Alap FPS, draw call és memória `DebugOverlay` bekötése.
#### 1.5 Referencia és paritás karbantartás
- **1.5.1** `z_legacy/reference/` és `z_legacy/godot/` mentési formátumok regressziós teszt-készletének rögzítése.
- **1.5.2** `SaveCodec` és `ShareCodeService` bitpontos kompatibilitásának biztosítása Unity és Godot között.
- **1.5.3** `GameData` (növények, állatok, kézműves termékek) 1:1 paritás-ellenőrzése.
- **1.5.4** Webes referencia (`npm test`) futtatásának dokumentálása összehasonlító mérésekhez.
- **1.5.5** Paritás-checklist karbantartása minden lezárt alrendszernél.
#### 1.6 Naplózás, diagnosztika és összeomlás-kezelés (`Diagnostics`)
- **1.6.1** `GameLogger` bekötése Unity `Application.persistentDataPath/logs/` forgatott fájlokba és `Debug.Log*` csatornára.
- **1.6.2** `Application.logMessageReceived` és `AppDomain.UnhandledException` crash-dump kezelő.
- **1.6.3** Rendszerinformációk (`SystemInfo.operatingSystem`, `graphicsDeviceName`, `graphicsDeviceType`, Unity verzió) naplózása indításkor.
- **1.6.4** Parancssori argumentumok (`Environment.GetCommandLineArgs()`: `--seed`, `--mode`, `--benchmark`, `--log-level`) feldolgozása.
- **1.6.5** Determinisztikus `ReplayLog` (seed + parancs-sorozat) hibajelentésekhez.
#### 1.7 Függőség-injektálás és modul-határok (`Architecture`)
- **1.7.1** `CompositionRoot` és `GameBootstrap` tiszta DI bekötése globális singletonok nélkül.
- **1.7.2** `IClock`, `IStorage`, `IRng` Unity-specifikus adaptereinek tesztelhető elkülönítése.
- **1.7.3** `GameMode` (`ClassicFarm` vs `CityStrategy`) feature-flag réteg működtetése.
- **1.7.4** Modul-határok betartása (`.asmdef` + `core/` DLL).
- **1.7.5** Egységes `Initialize`, `Tick`, `Reset`, `Dispose` életciklus minden Unity és `core/` alrendszerben.
#### 1.8 CI folyamatok és automatizált minőségkapuk
- **1.8.1** GitHub Actions workflow frissítése `core/` (`dotnet build` + `dotnet test`) futtatására.
- **1.8.2** `netstandard2.1` target fordítási ellenőrzése minden push és PR esetén.
- **1.8.3** Kódlefedettségi (code coverage) riport generálása a `Sim` és `City` névterekre.
- **1.8.4** Automatikus licenc- és védjegy-ellenőrző ellenőrzés.
- **1.8.5** Opcionális Unity headless build / EditMode teszt lépés előkészítése (`game-ci/unity-builder` vagy lokális `unity test`).
#### 1.9 Gyors iteráció és fejlesztői sandbox (`DevSandbox.unity`)
- **1.9.1** `DevSandbox.unity` jelenet egyedi makettek, shaderek és FX-ek izolált teszteléséhez.
- **1.9.2** `core/` DLL újrafordító és másoló parancs (`dotnet build -f netstandard2.1`) 5 másodperc alatti iterációval.
- **1.9.3** Unity Profiler markerek (`ProfilerMarker`) elhelyezése a szimulációs tick és mesh-építés köré.
- **1.9.4** Memória- és GC-allokáció ellenőrzés (`0 B/frame` cél az `Update` és `OnAudioFilterRead` ciklusban).
- **1.9.5** `unity-cli` gyors ellenőrző parancsok dokumentálása.
#### 1.10 Automatizált teszt-infrastruktúra (`xUnit` + Unity Test Framework)
- **1.10.1** `core/ThimbleAcres.Tests/ThimbleAcres.Tests.csproj` (16+ xUnit tesztosztály) zöld futtatása.
- **1.10.2** Unity Test Framework (EditMode + PlayMode) alap teszt-assembly beállítása `unity/Assets/Tests/` alatt.
- **1.10.3** `SeededRandom` determinisztikus teszt-segédosztály használata Unity PlayMode smoke tesztekhez is.
- **1.10.4** Egységes lokális teszt-futtató parancs (`dotnet test core/ThimbleAcres.Tests` + `unity test`).
- **1.10.5** Alap smoke-tesztek a `GameBootstrap`, `ProceduralMeshBuilder`, `GameState` és `CompositionRoot` osztályokra.

### 2. Fázis — Tiszta C# szimulációs adatmodell és térképgenerátor (`Sim`)
#### 2.1 Játékadatok és konstansok (`GameData.cs`)
- **2.1.1** Növények (`Crops`) paramétereinek átemelése `reference/js/data.js`-ből.
- **2.1.2** Állati és feldolgozott termékek (`Products`, `Crafts`) táblázatának átemelése.
- **2.1.3** Épületek (`Buildings`) és bővítmények (`Pieces`) költség/méret adatai.
- **2.1.4** Gépek (`Machines`), üzemanyag, kopás és fejlesztési szintek definíciója.
- **2.1.5** Nehézségi szintek (`Diff`), időjárás (`Weather`), célok (`Goals`) és vásár (`Fair`) adatai.
#### 2.2 Determinisztikus térképgenerátor (`FarmMap.cs`)
- **2.2.1** 28×28-as rács, koordináta-transzformációk (`toTile`, `tileX`, `idx`) átültetése.
- **2.2.2** 5 tájtípus magasságmezőjének és domborzatának generálása.
- **2.2.3** Folyómeder, halastó (`POND`) és vízszint-számítás átültetése.
- **2.2.4** Híd-elhelyezés (`bridgeHeight`) és hídfők magasságának pontosítása.
- **2.2.5** Földutak és induló épület-zónák kijelölése nehézségi szint szerint.
#### 2.3 Parcellák és talajmodell (`PlotSystem.cs`)
- **2.3.1** Szántóföldek létrehozása, méretkorlátok (`FIELD_MAX`) és ütközésvizsgálat.
- **2.3.2** Talajnedvesség, tápanyag és gyomosodás napi állapotfrissítése.
- **2.3.3** Öntözési lefedettség (folyó közelség, szélkút, öntözőrendszer).
- **2.3.4** Vetés, növekedési fázisok, érés és évszakos fagykár logika.
- **2.3.5** Szőlőhegy, erdő és halastó speciális parcellák szabályai.
#### 2.4 Szomszédok, vásár és eseményrendszer (`EventsSim.cs`)
- **2.4.1** Szomszédok (`Folk`) barátság-szintjei és látogatási kérései.
- **2.4.2** Évszakos vásár (`Fair`) kiírása, nevezés és díjazás.
- **2.4.3** Róka-támadás esemény, kutya-riasztás és időlassítási jelzés.
- **2.4.4** Jégeső és vihar kár-számítása, védőháló/épület hatása.
- **2.4.5** Fejezetek (`Chapters`) és küldetések (`Goals`) állapotkövetése.
#### 2.5 Értéktípusok, azonosítók és típusbiztos modell (`SimTypes.cs`)
- **2.5.1** Erősen típusos `readonly record struct` koordináták (`TilePos`, `WorldPos`) és azonosítók (`PlotId`, `BuildingId`).
- **2.5.2** Enum-alapú típusok string-mágia helyett (`CropType`, `Season`, `WeatherType`, `LandscapeType`).
- **2.5.3** `Money` / fixpontos vagy `decimal` pénzkezelés kerekítési hibák elkerülésére.
- **2.5.4** Írásvédett nézetek (`IReadOnlyList`, `IReadOnlyDictionary`) a UI és World réteg felé.
- **2.5.5** Érvénytelen állapotokat kizáró gyári metódusok és tartomány-ellenőrzések (`ArgumentOutOfRangeException`).
#### 2.6 Térbeli indexelés és gyors lekérdezések (`SpatialGrid.cs`)
- **2.6.1** O(1) csempe-lekérdezés (foglaltság, tulajdonos parcella, épület, út, víz).
- **2.6.2** Szomszédsági és sugár-alapú lekérdezések (öntözés, szélkút, védőháló hatótáv).
- **2.6.3** Összefüggő komponens-vizsgálat (út- és folyó-összeköttetés ellenőrzése).
- **2.6.4** Dirty-flag nyilvántartás, hogy csak a megváltozott csempék frissüljenek a 3D nézetben.
- **2.6.5** Allokációmentes (`Span<TilePos>`) segédmetódusok a gyakori rács-bejárásokhoz.
#### 2.7 Parancs-minta és érvényesítési réteg (`SimCommands.cs`)
- **2.7.1** Minden játékosi művelet (szántás, vetés, építés, bontás) egységes `ISimCommand` objektumként.
- **2.7.2** Előfeltétel-ellenőrző (`Validate`) pontos, lokalizálható hibaokokkal (`ValidationResult`).
- **2.7.3** Költség- és visszatérítés-előnézet (`PreviewCost`) az UI szellem-előnézetéhez.
- **2.7.4** Parancs-naplózás determinisztikus visszajátszáshoz (replay) és hibakereséshez.
- **2.7.5** Visszavonható műveletek (`Undo` előkészítés) bontás/elhelyezés tervezéséhez.
#### 2.8 Adat-integritás és konfiguráció-ellenőrző (`DataValidator.cs`)
- **2.8.1** Minden `Craft` recept bemeneti és kimeneti termékeinek létezés-ellenőrzése.
- **2.8.2** Épület-méretek, árak, fenntartási költségek és feloldási feltételek konzisztencia-vizsgálata.
- **2.8.3** Évszakos vetési/érési ablakok és növekedési idők matematikai ellenőrzése.
- **2.8.4** Webes `reference/js/data.js` és C# `GameData.cs` automatikus érték-összevetése.
- **2.8.5** Hibás konfiguráció esetén részletes, fejlesztőbarát diagnosztikai jelentés.
#### 2.9 Szélsőeset-kezelés a térképgenerálásban (`MapEdgeCases`)
- **2.9.1** Garantáltan járható induló út és építhető szabad terület minden seednél és tájtípusnál.
- **2.9.2** Híd-elhelyezés biztonsági fallbackje szokatlan folyókanyarulat esetén.
- **2.9.3** Extrém seed értékek (`0`, `int.MinValue`, `int.MaxValue`, negatív seed) determinisztikus kezelése.
- **2.9.4** Halastó és szőlőhegy elhelyezésének ütközésmentessége folyóval és utakkal.
- **2.9.5** 1000 véletlen seed stressztesztje összeomlás és hibás geometria nélkül.
#### 2.10 Fázis 2 unit tesztek és paritás-ellenőrzés
- **2.10.1** `GameData` integritás-tesztek (árak, receptek, hivatkozások).
- **2.10.2** `FarmMap` seed-determinizmus teszt (azonos seed → azonos térkép).
- **2.10.3** Híd- és vízszint-ellenőrzés mind az 5 tájtípusra.
- **2.10.4** Parcella-ütközés, talaj-állapot és `SimCommands` érvényesítési tesztek.
- **2.10.5** Összevetés a `reference/test/megosztas.test.mjs` térkép-kimeneteivel.

### 3. Fázis — Géppark, útvonaltervezés és napi/évszakos farmszimuláció
#### 3.1 Géppark és útvonaltervezés (`Fleet.cs`)
- **3.1.1** Traktor, kombájn, permetező és szállító járművek állapotmodellje.
- **3.1.2** Rács-alapú útvonaltervezés (utak preferálása, épületek/víz kikerülése).
- **3.1.3** Automatikus munkakiosztás (szántás, vetés, aratás, szállítás).
- **3.1.4** Üzemanyag-fogyasztás, tankolás és kopás/lerobbanás (`BREAK`) logika.
- **3.1.5** Gépfejlesztések (`machineUp`) sebesség- és hatékonyság-bónuszai.
#### 3.2 Napi és évszakos ciklus (`FarmSim.cs`)
- **3.2.1** Napszak-óra, évszakváltás (tavasz, nyár, ősz, tél) és évszámláló.
- **3.2.2** Időjárás-átmeneti mátrix évszakonként (napos, hőség, felhős, eső, vihar, hó).
- **3.2.3** Napi fix költségek (`FIXED`), hitelkamatok (`LOAN`) és csőd-ellenőrzés.
- **3.2.4** Állattartás: takarmányozás, tej/tojás/gyapjú termelés és szaporulat.
- **3.2.5** Feldolgozó épületek (malom, pékség, sajtüzem, borászat) gyártási ciklusa.
#### 3.3 Piac, megrendelések és dinamikus árak (`MarketSim.cs`)
- **3.3.1** Alap piaci árak és évszakos kereslet-ingadozás.
- **3.3.2** Piaci telítődés (túlkínálat csökkenti az árat, idővel regenerálódik).
- **3.3.3** Határidős megrendelések (`Orders`) generálása és teljesítése.
- **3.3.4** Készletkezelés (raktárkapacitás, romlás, eladás).
- **3.3.5** Banki hitelfelvétel, törlesztés és kamat-ütemezés.
#### 3.4 Eseménybusz és C# delegate-ek (`SimEvents.cs`)
- **3.4.1** Erősen típusos C# események (`Sale`, `Ripe`, `Reaped`, `Product`, `BuildingDone`).
- **3.4.2** Külön események gépekhez (`Broken`, `MachineUp`) és időjáráshoz (`Weather`, `Season`).
- **3.4.3** Róka, látogató, vásár és cél-teljesítés értesítések.
- **3.4.4** Toast-üzenet és lebegő szöveg (`FloatText`) esemény-adapter.
- **3.4.5** Napi zárás (`DayEnded`) esemény automatikus mentéshez.
#### 3.5 A* útvonaltervező optimalizálás és forgalmi konfliktusok (`Pathfinder.cs`)
- **3.5.1** Súlyozott A* (földút olcsóbb, szántóföld drágább, víz/épület tiltott) heurisztikával.
- **3.5.2** Útvonal-gyorsítótár (path cache) és érvénytelenítés építés/bontás esetén.
- **3.5.3** Több gép egyidejű mozgásakor elakadás- és holtpont-feloldás (deadlock recovery).
- **3.5.4** Elérhetetlen célpont detektálása és felhasználói figyelmeztetés („Nincs út a táblához”).
- **3.5.5** Allokációmentes prioritási sor (`PriorityQueue`) újrafelhasználása a GC kímélésére.
#### 3.6 Fix időlépéses szimulációs óra (`SimClock.cs`)
- **3.6.1** Fix időlépés (fixed timestep accumulator) a frame-rate-független szimulációért.
- **3.6.2** Sebesség-szorzók (`0x`, `1x`, `2x`, `4x`) és esemény-alapú időlassítás (róka-támadás).
- **3.6.3** Maximális delta-korlát (spiral-of-death védelem ablak-befagyás vagy alt-tab után).
- **3.6.4** Interpolációs faktor (`Alpha`) átadása a 3D gépek sima mozgatásához.
- **3.6.5** Szüneteltetett állapotban is működő kamera és UI, miközben a `Sim` áll.
#### 3.7 Statisztikai és pénzügyi főkönyv (`FarmLedger.cs`)
- **3.7.1** Napi és évszakos bevétel/kiadás bontás kategóriánként (termény, feldolgozás, üzemanyag, hitel).
- **3.7.2** Gördülő előzmény-tároló grafikonokhoz és évvégi összefoglalóhoz.
- **3.7.3** Gép-kihasználtság és tábla-hozam metrikák számítása.
- **3.7.4** Csőd-előrejelzés és korai figyelmeztetés alacsony likviditásnál.
- **3.7.5** Exportálható CSV/JSON statisztikai pillanatkép balanszoláshoz.
#### 3.8 Munkakiosztó prioritás-rendszer (`JobScheduler.cs`)
- **3.8.1** Feladat-prioritások: érett, romlásveszélyes termény aratása előrébb, mint az új szántás.
- **3.8.2** Távolság- és üzemanyagszint-alapú legközelebbi szabad gép kiválasztása.
- **3.8.3** Játékos által kézzel kijelölt célpontok elsőbbsége az automatikus sorral szemben.
- **3.8.4** Részlegesen elvégzett munka folytatása tankolás vagy javítás után.
- **3.8.5** Feladat-állapot diagnosztika az UI részletező panelhez („Úton”, „Arat”, „Tankol”).
#### 3.9 Állat- és feldolgozás-ellátási lánc szélsőesetek (`SupplyChainEdgeCases`)
- **3.9.1** Takarmányhiány fokozatos hatása (termelés csökkenése azonnali elhullás helyett).
- **3.9.2** Raktár-telítettség kezelése feldolgozó üzemeknél (gyártás szünetelése, nem vész el nyersanyag).
- **3.9.3** Évszakváltáskor fagyérzékeny vs. áttelelő növények pontos állapotátmenete.
- **3.9.4** Egyszerre lejáró megrendelések és piaci ár-frissítés determinisztikus sorrendje.
- **3.9.5** Hitel-törlesztés pontos levonása negatív egyenleg határán.
#### 3.10 5-stratégiás szimulációs egyensúly-teszt (`SimTests.cs`)
- **3.10.1** „Semmittevő” stratégia teszt (biztos csőd ellenőrzése).
- **3.10.2** „Búzás” alap-stratégia többéves nyereségesség-tesztje.
- **3.10.3** „Paprikás öntözés nélkül” és „Napraforgós” stratégiák tesztje.
- **3.10.4** „Bővítő” stratégia (új tábla, rendelések, gépek) tesztje.
- **3.10.5** Gazdasági invariánsok (`gazdasag.test.mjs` C# megfelelője) és útvonaltervező tesztek ellenőrzése.

### 4. Fázis — Mentésrendszer, kompatibilitás és kétnyelvű lokalizáció (`I18n`)
#### 4.1 Mentés-szerializáció (`SaveCodec.cs`)
- **4.1.1** Teljes `FarmSim` állapot JSON szerializáció (`System.Text.Json`).
- **4.1.2** Verziószám és séma-migráció régi mentésekhez (`regi-mentes.json` kompatibilitás).
- **4.1.3** Adat-validátor (`Clean`) sérült vagy hiányos mentésmezők javításához.
- **4.1.4** Webes megosztási kód (GZip + Base64) import és export támogatása.
- **4.1.5** Napi kihívás (`DailyOpt`) seed-generálás és toplista-tárolás.
#### 4.2 Több mentési hely és automatikus mentés (`SaveManager.cs`)
- **4.2.1** `user://saves/slot_1.json` .. `slot_N.json` kezelése metaadatokkal (dátum, pénz, év).
- **4.2.2** Automatikus mentés napi váltáskor és kilépéskor (`NotificationWMCloseRequest`).
- **4.2.3** Atomi fájlírás (`.tmp` → átnevezés) áramszünet/fagyás elleni védelemmel.
- **4.2.4** Biztonsági másolat (`backup`) az utolsó sikeres mentésről.
- **4.2.5** Napi kihívás elkülönített mentési csatornája (`user://saves/daily.json`).
#### 4.3 Lokalizációs motor (`Locale.cs`)
- **4.3.1** Dinamikus nyelvváltás (`hu` / `en`) futásidőben újraindítás nélkül.
- **4.3.2** Paraméterezett szövegsablonok (pl. pénzformázás, mennyiségek, dátumok).
- **4.3.3** Pénznem-formázó (`Ft`, `€`, `\$`) a kiválasztott módhoz/nyelvhez igazítva.
- **4.3.4** Rendszernyelv automatikus felismerése első indításkor (`OS.GetLocaleLanguage()`).
- **4.3.5** Nyelvváltás esemény (`OnLanguageChanged`) minden UI és 3D tábla frissítéséhez.
#### 4.4 Magyar és angol szövegkészlet (`StringsHu.cs`, `StringsEn.cs`)
- **4.4.1** Összes növény, termék, épület és gép neve + leírása HU/EN nyelven.
- **4.4.2** HUD, panelek, gombok, tooltip-ek és hibaüzenetek HU/EN nyelven.
- **4.4.3** Szomszédok párbeszédei, vásár és fejezet-szövegek HU/EN nyelven.
- **4.4.4** Első lépések útmutató (`Guide`) desktop + érintőképernyős szövegei.
- **4.4.5** Natív beállítások, mentési helyek és városépítő feliratok előkészítése.
#### 4.5 Séma-verziózás és migrációs lánc (`SaveMigrator.cs`)
- **4.5.1** Lépcsőzetes migrációs pipeline (`v1 → v2 → v3`) tiszta, tesztelhető transzformátorokkal.
- **4.5.2** `ClassicFarm` mentés biztonságos konvertálása `CityStrategy` módra (és fordított védelem).
- **4.5.3** Ismeretlen jövőbeli verziószám felismerése és érthető felhasználói figyelmeztetés.
- **4.5.4** Checksum (`SHA256`) integritás-ellenőrzés a mentés fejlécében.
- **4.5.5** Automatikus visszatérés `.bak` fájlra sérült fő mentés észlelésekor.
#### 4.6 Aszinkron és HDD-barát I/O kezelés (`AsyncSaveIO.cs`)
- **4.6.1** Állapot-pillanatkép (DTO snapshot) készítése a fő szálon, fájlírás háttérszálon (`Task.Run`).
- **4.6.2** Automatikus mentés közbeni akadásmentesség (zero frame drop) HDD-n.
- **4.6.3** Fájlzárolás és párhuzamos mentés-kérések sorba állítása (race condition védelem).
- **4.6.4** Lemezterület-ellenőrzés és írási hiba esetén barátságos értesítés a HUD-on.
- **4.6.5** Mentési előnézeti metaadatok (`meta.json`) gyors olvasása teljes állapot betöltése nélkül.
#### 4.7 Nyelvtani többes szám, ragozás és formázás (`TextFormatter.cs`)
- **4.7.1** Magyar és angol többes szám / mennyiség-formázás (`1 nap` / `2 nap`, `1 day` / `2 days`).
- **4.7.2** Ezres tagolás, rövidített nagy számok (`1,2 M Ft`, `\$1.2M`) és százalékformázás.
- **4.7.3** Dátum, évszak és napszak lokalizált formátumai (`1. év · Tavasz · 3. nap`).
- **4.7.4** Biztonságos sablon-helyettesítés hiányzó paraméter esetén (ne dobjon kivételt futásidőben).
- **4.7.5** RTL / speciális ékezetes karakterek (`ő`, `ű`) betűtípus-ellenőrzése.
#### 4.8 Webes mentéskód és vágólap-interoperabilitás (`ShareCodeService.cs`)
- **4.8.1** 100%-os bináris kompatibilitás a webes `reference/js/mentes.js` GZip+Base64 kódolásával.
- **4.8.2** URL-biztos Base64 és whitespace/sortörés-toleráns beillesztés vágólapról.
- **4.8.3** Méretkorlát és zip-bomb védelem (maximális kicsomagolt méret ellenőrzése).
- **4.8.4** Egykattintásos másolás (`DisplayServer.ClipboardSet`) és beillesztés visszajelzéssel.
- **4.8.5** Hibás vagy csonkolt kód pontos okának jelzése a felhasználónak.
#### 4.9 Fordítási eszközök és hiányzó kulcs detektálás (`I18nTooling`)
- **4.9.1** Fejlesztői módban látható jelölés (`[MISSING:key]`) hiányzó fordítás esetén.
- **4.9.2** Külső JSON nyelvcsomag (`user://lang/*.json`) betöltésének előkészítése közösségi fordításokhoz.
- **4.9.3** Helykitöltő (`{0}`, `{name}`) egyezőség ellenőrzése HU és EN szövegek között.
- **4.9.4** Maximális szöveghossz-ellenőrzés a szűk HUD gombokhoz (túlcsordulás megelőzése).
- **4.9.5** Automatikus kulcs-leltár generálása a forráskódból.
#### 4.10 Mentés és i18n automatizált tesztek
- **4.10.1** HU/EN kulcs-paritás és helykitöltő-egyezőség teszt.
- **4.10.2** Round-trip mentés/betöltés teszt (állapot 100%-ban azonos marad).
- **4.10.3** Webes `regi-mentes.json` betöltési és migrációs teszt.
- **4.10.4** Sérült JSON, csonkolt Base64, zip-bomb és `.bak` helyreállítási teszt.
- **4.10.5** Napi kihívás determinisztikus seed és aszinkron mentés teszt.

### 5. Fázis — 3D dioráma alapok, renderelő (`Mobile` Vulkan + OpenGL 3.3) és világítás
#### 5.1 Dioráma terep és fa talapzat (`DioramaWorld.cs`)
- **5.1.1** Magasságmezőből procedurális terep-mesh (`SurfaceTool`) vertex-színekkel.
- **5.1.2** Faragott fa talapzat (plinth) a 28×28-as pálya körül, névtáblával.
- **5.1.3** Folyómeder, halastó és partvonal kialakítása.
- **5.1.4** Földutak és híd 3D elhelyezése a `FarmMap` adatai alapján.
- **5.1.5** Különálló bővítő-parcellák (szőlőhegy, erdő, halastó) vizuális megjelenítése.
#### 5.2 Égbolt és évszakos világítás (`SkyLighting.cs`)
- **5.2.1** `ProceduralSkyMaterial` dinamikus színei napszak (reggel, dél, alkony, éjszaka) szerint.
- **5.2.2** `DirectionalLight3D` nap/hold ív, meleg napfény és hűvös holdfény.
- **5.2.3** PSSM 2-Splits lágy árnyékok (2048px, 60m hatótáv) W5100/iGPU/Android-ra hangolva.
- **5.2.4** Évszakos környezeti paletta (tavaszi friss, nyári meleg, őszi arany, téli hűvös).
- **5.2.5** ACES tonemapping, finom Glow/Bloom és távolsági köd összehangolása.
#### 5.3 Parcellák és szántóföldek 3D megjelenítése (`PlotRenderer.cs`)
- **5.3.1** Szántott barázdák, vetett magágy és növekvő növények vizuális rétegei.
- **5.3.2** Talajnedvesség megjelenítése sötétebb/nedvesebb árnyalattal.
- **5.3.3** Érett termény arany csillogása és aratott tarló állapot.
- **5.3.4** Kijelölő keret és építési szellem-előnézet (`GhostMesh` zöld/piros).
- **5.3.5** Raycast alapú egér/érintés parcella-választás.
#### 5.4 Render-minőség profilok (Desktop + iGPU + Android)
- **5.4.1** 3 gyári grafikai profil: Alacsony (iGPU/mobil), Közepes (W5100), Magas (modern GPU).
- **5.4.2** Dinamikus `scaling_3d/scale` és MSAA (Ki / 2x / 4x) futásidejű váltás.
- **5.4.3** Árnyék-felbontás (1024 / 2048 / 4096) és frissítési gyakoriság szabályozása.
- **5.4.4** Automatikus OpenGL 3.3 fallback detektálása és biztonságos shader-útvonal.
- **5.4.5** Beépített FPS / frametime / draw-call számláló.
#### 5.5 Terep-geometria minőség és normál-számítás (`TerrainMeshBuilder.cs`)
- **5.5.1** Sima és éles normálok kombinálása (lankás dombok simák, partfal/talapzat éles).
- **5.5.2** Ambient occlusion közelítés vertex-színekben völgyeknél és vízpartnál.
- **5.5.3** Részleges terep-újraépítés (csak a módosított csempe-blokkok frissítése).
- **5.5.4** Z-fighting elkerülése utak, parcellák és vízfelület rétegezésénél.
- **5.5.5** Ütközési forma (`ConcavePolygonShape3D` / magasságmező) pontos szinkronja a 3D mesh-sel.
#### 5.6 3D kijelölés, rács-overlay és interakciós visszajelzés (`TilePicker.cs`)
- **5.6.1** Sub-pixel pontos raycast a terep-magasságmezőre (UI fölött automatikusan tiltva).
- **5.6.2** Húzásos terület-kijelölés (drag-select) szántóföldek és utak rajzolásához.
- **5.6.3** Színkódolt szellem-előnézet: zöld (építhető), piros (ütközés), sárga (nincs elég pénz).
- **5.6.4** Hatótáv-gyűrűk megjelenítése (szélkút öntözési sugara, védőháló zónája).
- **5.6.5** Halvány, csak építés közben megjelenő csemperács a pontos igazításhoz.
#### 5.7 Éjszakai világítás és fényforrás-költségvetés (`NightLights.cs`)
- **5.7.1** Házablakok, utcai lámpák és traktor-fényszórók automatikus kapcsolása alkonyatkor.
- **5.7.2** Maximum aktív `OmniLight3D`/`SpotLight3D` korlát (8–16 fény) W5100/mobile teljesítményért.
- **5.7.3** Távolság-alapú fény-prioritizálás és sima elhalványítás (fade-out).
- **5.7.4** Emissziós anyagok használata valós fények helyett távoli épületeknél.
- **5.7.5** Holdfény-árnyék finom átmenete napnyugtakor, ugrás és villogás nélkül.
#### 5.8 Színkezelés, tónus-paletta és vizuális egység (`ArtDirection.cs`)
- **5.8.1** Központi szín-paletta erőforrás a webes makett-látvány hű visszaadásához.
- **5.8.2** Évszakos LUT / színgörbe-átmenetek sima interpolációval (nincs hirtelen színváltás).
- **5.8.3** Sötét és világos felületek PBR roughness/metallic tartományainak egységesítése.
- **5.8.4** Színvak-barát opcionális kontraszt-mód kijelölő keretekhez és overlay-ekhez.
- **5.8.5** Kalibrációs teszt-jelenet (szürkeskála, évszakok, napszakok egymás mellett).
#### 5.9 VRAM- és erőforrás-életciklus kezelés (`WorldResourcePool.cs`)
- **5.9.1** Új játék / térképváltás esetén minden generált `ArrayMesh` és `ImageTexture` azonnali felszabadítása.
- **5.9.2** Megosztott anyag-példányok számlálása és szivárgás-ellenőrzés debug módban.
- **5.9.3** `RenderingServer` memória-statisztikák kiolvasása a debug overlay-be.
- **5.9.4** Ablak-átméretezés és minimalizálás alatti biztonságos viewport-kezelés.
- **5.9.5** `OpenGL 3.3` és `Vulkan` render-utak egységes anyag-kompatibilitási ellenőrzése.
#### 5.10 Fázis 5 vizuális és teljesítmény-ellenőrzés
- **5.10.1** 60 FPS mérés Arch Linuxon (FirePro W5100, `Mobile` Vulkan módban).
- **5.10.2** OpenGL 3.3 fallback vizuális és FPS ellenőrzés (`--rendering-driver opengl3`).
- **5.10.3** Napszak- és évszak-átmenetek simaságának ellenőrzése.
- **5.10.4** Árnyék-akne és bias finomhangolása közelről és távolról.
- **5.10.5** VRAM-használat ellenőrzése (cél: < 512 MB az alap diorámánál).

### 6. Fázis — Procedurális makett-modellek és holtsávos LOD-rendszer
#### 6.1 Geometriai alap-eszköztár (`MakettCraft.cs`)
- **6.1.1** `reference/js/makett/craft.js` és `sculpt.js` átírása C# `SurfaceTool` segédekre.
- **6.1.2** Közös PBR anyag-gyorsítótár (`StandardMaterial3D` paletta, draw-call csökkentés).
- **6.1.3** Mesh-egyesítés (batching) statikus makett-részekhez.
- **6.1.4** `MultiMeshInstance3D` pool (`MakettPool.cs`) ismétlődő elemekhez.
- **6.1.5** Memória- és mesh-takarítás (`Dispose` / `QueueFree`) térképváltáskor.
#### 6.2 Épületek és lakóházak (`MakettHouses.cs`)
- **6.2.1** Darabonként épített házak: kőlábazat, falak, cserép- és nádtető.
- **6.2.2** Eresz, zsalugáter, kémény, ablakok (éjszakai meleg fénnyel).
- **6.2.3** Gazdasági épületek: pajta, siló, istálló, tyúkól, méhes, szélkút.
- **6.2.4** Feldolgozó üzemek: malom (forgó lapát), pékség, sajtüzem, présház.
- **6.2.5** Építés alatti állványzat és fokozatos felépülés animáció.
#### 6.3 Növényzet, termények és terep-részletek (`MakettFlora.cs`, `MakettCrops.cs`)
- **6.3.1** Levelenkénti lombkoronás fák (évszakos színeződéssel és téli csupasz ágakkal).
- **6.3.2** Tövenkénti termények: búza, kukorica, paprika, napraforgó, szőlő.
- **6.3.3** Fűcsomók (`MakettTurf.cs`), réti virágok és kavicsok `MultiMesh`-sel.
- **6.3.4** Szénabálák, kerítések, kutak és udvari kellékek.
- **6.3.5** Szélben finoman hajladozó növényzet vertex-shaderrel.
#### 6.4 Gépek, állatok és figurák (`MakettMachines.cs`, `MakettBeasts.cs`, `MakettFigures.cs`)
- **6.4.1** Traktor, kombájn, pótkocsi forgó kerekekkel és fényszóróval.
- **6.4.2** Háziállatok: tehén, birka, tyúk, kutya (puli), gólya fészekkel.
- **6.4.3** Emberi figurák (gazda, szomszédok) egyszerű végtag-animációval.
- **6.4.4** Gép-fejlesztések látható vizuális változásai.
- **6.4.5** Lerobbanásnál füstölő motor és javítási ikon.
#### 6.5 Procedurális textúra- és felület-generátor (`MakettTextures.cs`)
- **6.5.1** Finom fa-, kő-, vakolat- és cserép-mintázatok kódból generált kis textúrákkal (64–256px).
- **6.5.2** Textúra-atlasz összefűzés a draw-callok és állapotváltások minimalizálásához.
- **6.5.3** Mipmap-generálás és anizotróp szűrés távoli recésedés (aliasing) ellen.
- **6.5.4** Évszakos variáns-színek (tavaszi rügy, őszi lomb, téli zúzmara) uniform-paraméterekkel.
- **6.5.5** Gyorsítótárazás memóriában, hogy új játék indításakor ne kelljen újragenerálni.
#### 6.6 Mesh-gyorsítótár és aszinkron építés (`MakettCache.cs`)
- **6.6.1** Épület- és fa-variánsok kulcs-alapú gyorsítótárazása (azonos típus → közös `ArrayMesh`).
- **6.6.2** Nehéz procedurális mesh-ek háttérszálon történő csúcspont-számítása (`SurfaceTool` fő szálon).
- **6.6.3** Képkocka-költségvetés (max. 2–3 ms/frame) új épületek/táblák fokozatos beépítésére.
- **6.6.4** Referencia-számlált felszabadítás, hogy nem használt variánsok ne foglaljanak VRAM-ot.
- **6.6.5** Determinisztikus variáns-választás csempe-koordináta hash alapján.
#### 6.7 Dinamikus animációk és makett-élet (`MakettAnim.cs`)
- **6.7.1** Malomlapát, szélkút és vízikerekek szélsebességtől/áramlástól függő forgása.
- **6.7.2** Aratáskor fokozatosan ritkuló gabonatábla és megjelenő szénabálák.
- **6.7.3** Gépek rugózása, kerékfordulása és csatolt munkaeszközök (eke, vágóasztal) animációja.
- **6.7.4** Ajtók, kapuk, zászlók és vásári sátrak finom mozgása.
- **6.7.5** Animációk távolság-alapú lassítása/leállítása (animation LOD) CPU-kíméléshez.
#### 6.8 Holtsávos LOD-rendszer (`LodController.cs`)
- **6.8.1** 3 részletességi szint (közeli / közepes / távoli) a kameratávolság alapján.
- **6.8.2** Holtsáv (hiszterézis) a villogó LOD-ugrálás elkerülésére.
- **6.8.3** Távoli épületek egyszerűsített, azonos sziluettű generálása.
- **6.8.4** Pontmintás (dither) áttűnés LOD-váltáskor.
- **6.8.5** CPU-kímélő, szétosztott (staggered) LOD-frissítés i3-4170-re.
#### 6.9 Híd-, kerítés- és út-illesztés domborzathoz (`TerrainSnap.cs`)
- **6.9.1** Épületek alatti automatikus kőlábazat-nyújtás lejtős terepen (ne lebegjenek a sarkok).
- **6.9.2** Kerítések és szőlősorok pontos terep-követése csempehatárokon is.
- **6.9.3** Földutak és hidak zökkenőmentes csatlakozása magasságkülönbségnél.
- **6.9.4** Növénytövek enyhe véletlen dőlése és méret-variációja természetes makett-hatásért.
- **6.9.5** Ütközés- és kilógás-ellenőrzés a 28×28-as talapzat szélén.
#### 6.10 Makett-rendszer teljesítmény- és vizuális tesztje
- **6.10.1** Teljesen beépített 28×28-as tanya draw-call és háromszögszám mérése (cél: < 400 draw-call).
- **6.10.2** LOD-átmenetek vizuális ellenőrzése zoom közben (nincs ugrás vagy villogás).
- **6.10.3** Minden épület, gép, állat és növény áttekintő teszt-jelenete (`MakettShowcase.tscn`).
- **6.10.4** Memóriaszivárgás-teszt 10 egymás utáni térkép-újragenerálással.
- **6.10.5** 60 FPS igazolása FirePro W5100-on és i3-4170 CPU-n teljes makett-részletességgel.

### 7. Fázis — Egyedi Godot shaderek, időjárás és vizuális effektek (`FX`)
#### 7.1 Víz- és tó-shader (`water.gdshader`)
- **7.1.1** Hullámzó vízfelszín és partmenti habzás.
- **7.1.2** Folyóirány szerinti áramlás-animáció.
- **7.1.3** Égbolt-tükröződés és napszak szerinti csillogás.
- **7.1.4** Téli befagyott jégfelszín átmenet.
- **7.1.5** `Mobile` Vulkan és `OpenGL 3.3` kompatibilis shader-kód.
#### 7.2 Növényzet, hó és dither shaderek
- **7.2.1** `foliage.gdshader` szél-animációval és áttetsző levél-árnyalással.
- **7.2.2** Téli hótakaró-maszk a tetőkön, terepen és fákon.
- **7.2.3** `dither_lod.gdshader` sima LOD-átmenethez.
- **7.2.4** Éjszakai ablak- és lámpafény emissziós shader.
- **7.2.5** Shader pre-warm (előfordítás) induláskor, hogy játék közben ne akadjon.
#### 7.3 Időjárási effektek (`WeatherFx.cs`)
- **7.3.1** Esőcseppek `GPUParticles3D` / `MultiMesh` megoldással (állítható sűrűség).
- **7.3.2** Hóesés és lágy szélirány-eltolás.
- **7.3.3** Vihar villámlás és elsötétülő felhőzet.
- **7.3.4** Jégeső vizuális effekt és becsapódási részecskék.
- **7.3.5** Hőség délibábos, meleg színkorrekciója.
#### 7.4 Játékmeneti részecske-effektek (`FxSystem.cs`)
- **7.4.1** Aratási pelyva és szalma-szóródás.
- **7.4.2** Építkezési és bontási porfelhő (`por`).
- **7.4.3** Eladási aranyérme-effekt (`erme`) és barátság-szívecskék (`sziv`).
- **7.4.4** Gép-lerobbanás fekete koromfüstje (`korom`).
- **7.4.5** Kéményfüst télen és működő pékségnél.
#### 7.5 Makett utófeldolgozás (Post-Processing)
- **7.5.1** Tilt-shift (makett) Depth of Field opcionális bekapcsolása kamerán.
- **7.5.2** Finom vignetta és meleg/hűvös napszak-színkorrekció.
- **7.5.3** Fotó mód tónus-szűrői (természetes, meleg, retro, fekete-fehér).
- **7.5.4** Teljesítmény-kapcsoló: DOF/Glow kikapcsolható gyenge iGPU-n/mobilon.
- **7.5.5** Vizuális teszt minden évszakban és napszakban.
#### 7.6 Globális szél- és évszak-uniform rendszer (`ShaderGlobals.cs`)
- **7.6.1** Godot `RenderingServer.GlobalShaderParameterSet` alapú szélirány, szélerő, hó-faktor és idő.
- **7.6.2** Sima átmenet (lerp) viharos széllökések és szélcsend között.
- **7.6.3** Eső utáni nedves felület-csillogás (`wetness` globális paraméter) tetőkön és utakon.
- **7.6.4** Hőmérséklet-függő hóolvadás és jégképződés szinkronja a `FarmSim` időjárással.
- **7.6.5** Szüneteltetett szimulációnál opcionális idő-megállítás a shaderekben (Fotó módhoz).
#### 7.7 Részecske-pool és GPU/CPU költségvetés (`ParticleBudget.cs`)
- **7.7.1** Előre allokált `MultiMesh`/részecske pool (nincs futásidejű node-létrehozás aratáskor).
- **7.7.2** Grafikai profil szerinti maximális részecskeszám (Alacsony: 25%, Közepes: 60%, Magas: 100%).
- **7.7.3** Kamera-frustumon kívüli effektek automatikus szüneteltetése.
- **7.7.4** Eső/hó részecskék kamera-követő dobozban (kis területen sűrű, nagy térképen is olcsó).
- **7.7.5** Automatikus effekt-skálázás, ha a frametime tartósan 16,6 ms fölé emelkedik.
#### 7.8 Légköri jelenségek, felhők és égbolt-részletek (`AtmosphereFx.cs`)
- **7.8.1** Lassan úszó, stilizált makett-felhők és puha felhőárnyék-vetítés a terepre.
- **7.8.2** Reggeli völgyi pára és folyó menti ködfoltok.
- **7.8.3** Csillagos éjszakai égbolt és halvány holdudvar derült időben.
- **7.8.4** Szivárvány megjelenése tavaszi/nyári zápor után.
- **7.8.5** Naplemente és napkelte aranyóra (golden hour) fény-hangolása.
#### 7.9 Shader-kompatibilitás és fallback ellenőrzés (`ShaderCompatibility`)
- **7.9.1** Minden `.gdshader` fájl ellenőrzése `Mobile` (Vulkan) és `Compatibility` (OpenGL 3.3) módban.
- **7.9.2** `DEPTH_TEXTURE` / `SCREEN_TEXTURE` biztonságos használata vagy kiváltása OpenGL3-on.
- **7.9.3** Shader-fordítási hibák és figyelmeztetések automatikus gyűjtése indításkor.
- **7.9.4** Android mobil GPU (Adreno / Mali) `mediump` precíziós szempontok figyelembevétele.
- **7.9.5** Pre-warm képernyő (összes shader 1 képkockás előrenderelése) akadásmentes első találkozásért.
#### 7.10 Fázis 7 vizuális, shader- és teljesítmény-teszt
- **7.10.1** Vihar + eső + villámlás + aratás egyidejű stressztesztje 60 FPS célra W5100-on.
- **7.10.2** Téli hótakaró és befagyott folyó átmenet ellenőrzése mindkét renderelőn.
- **7.10.3** `prefers-reduced-motion` opció ellenőrzése (villámlás és erős rezgés tompítása).
- **7.10.4** Shader pre-warm idejének mérése hideg indításnál (HDD-n).
- **7.10.5** Képernyőképes vizuális összevetés a webes makett-látvánnyal.

### 8. Fázis — Élővilág, szomszédok, vásár és 4 kameramód + Fotó mód
#### 8.1 Állatok és vadon élővilág (`LifeSystem.cs`, `WildSystem.cs`)
- **8.1.1** Legelésző tehenek, birkák és kapirgáló tyúkok az udvarban.
- **8.1.2** Puli kutya járőrözése és róka-elkergetés animációja.
- **8.1.3** Égen köröző madarak és gólya a fészken.
- **8.1.4** Tavaszi/nyári pillangók és éjszakai szentjánosbogarak.
- **8.1.5** Halak ugrálása és csobbanása a halastóban.
#### 8.2 Szomszédok és kézi interakciók (`FolkSystem.cs`)
- **8.2.1** Látogató szomszédok besétálása az úton és integetése.
- **8.2.2** Beszélgetés, segítségnyújtás és ajándék-átadás.
- **8.2.3** Séta módban kézi munka (locsolás, etetés, simogatás, horgászat).
- **8.2.4** Séta módban beszállás a traktorba/kombájnba és kézi vezetés.
- **8.2.5** Közeli interakciók (`F` / `G` / `R`) dinamikus felajánlása.
#### 8.3 4 kameramód (`CameraRig.cs`)
- **8.3.1** **Szabad kamera:** forgatás, döntés, zoom, sima tehetetlenség, pálya-határok.
- **8.3.2** **Gépkövető kamera:** kiválasztott traktor/kombájn követése.
- **8.3.3** **Filmes kamera:** automatikus lassú pásztázás, vágások vihar/évszakváltáskor.
- **8.3.4** **Séta mód:** belső/külső nézetű séta (WASD + egér, talajkövetés, futás).
- **8.3.5** Kamera-rázkódás (`shake`) eseményeknél és `prefers-reduced-motion` tiszteletben tartása.
#### 8.4 Fotó mód (`PhotoMode.cs`)
- **8.4.1** HUD elrejtése, szimuláció megállítása, szabad fotós kamera.
- **8.4.2** Csúszkák: látószög (FOV), mélységélesség (blur), napszak, kameramagasság.
- **8.4.3** Színtónus-választó gombok és vaku-effekt.
- **8.4.4** PNG mentés közvetlenül `user://photos/thimble_YYYYMMDD_HHMMSS.png` mappába.
- **8.4.5** Galéria / mappa megnyitása gomb asztali rendszereken.
#### 8.5 Kamera-ütközésvédelem és sima átmenetek (`CameraTransitions.cs`)
- **8.5.1** Sima spline/damped interpoláció a 4 kameramód közötti váltáskor (nincs hirtelen vágás).
- **8.5.2** Terep- és épület-átlátás (clipping) megelőzése alacsony kameraállásnál.
- **8.5.3** Intelligens fókusz-ugrás értesítésre kattintva (pl. lerobbant gép, róka, látogató).
- **8.5.4** Egér-érzékenység, görgő-inverzió és perem-görgetés (edge scrolling) opciók.
- **8.5.5** Kamera-állapot mentése és visszaállítása mentés betöltésekor.
#### 8.6 Séta mód és kézi gépvezetés fizika (`WalkAndDrive.cs`)
- **8.6.1** Pontos terep-magasság követés, híd-átkelés és víz/épület ütközéshatárok séta módban.
- **8.6.2** Traktor/kombájn kézi vezetési modell (gyorsítás, fékezés, fordulókör, tolatás).
- **8.6.3** Kézi munkavégzés visszajelzése (haladási csík, aratási sáv, locsolási sugár).
- **8.6.4** Biztonságos kiszállás (ne ragadjon épületbe vagy folyóba a karakter).
- **8.6.5** Visszaadás automatikus AI-nak kiszállás után zökkenőmentesen.
#### 8.7 Vásári tér és évszakos esemény-rendezés (`FairShowcase.cs`)
- **8.7.1** Vásári sátrak, zászlófüzérek és látogató tömeg megjelenése vásár napján.
- **8.7.2** Nevezett termények/termékek kiállítása az asztalokon.
- **8.7.3** Eredményhirdetés ünnepi animációval, konfettivel és trófea-átadással.
- **8.7.4** Szezonális díszítések (tavaszi virágok, őszi töklámpás, téli fenyő/fények).
- **8.7.5** Vásár utáni tiszta lebontás és terület-felszabadítás.
#### 8.8 Élővilág AI állapotgép és tömeg-optimalizálás (`AmbientAI.cs`)
- **8.8.1** Egyszerű, könnyűsúlyú állapotgép (legel, sétál, pihen, menekül, alszik éjszaka).
- **8.8.2** Eső/vihar elől behúzódó állatok az istállóba/ólba.
- **8.8.3** Csoportos viselkedés (boids) madárrajokhoz és halrajokhoz minimális CPU-val.
- **8.8.4** Frissítési frekvencia csökkentése távoli állatoknál (AI LOD).
- **8.8.5** Determinisztikus ütemezés, hogy az élővilág ne okozzon frametime-tüskéket.
#### 8.9 Fotó mód extra kompozíciós eszközök (`PhotoTools.cs`)
- **8.9.1** Harmadolási rács (rule-of-thirds) és aranymetszés segédvonal kapcsoló.
- **8.9.2** Döntés (roll) és kamera-szintezés gomb makett-fotókhoz.
- **8.9.3** Opcionális kis „Thimble Acres” vízjel / évszak-bélyegző kapcsoló.
- **8.9.4** Nagy felbontású pillanatkép (viewport skálázás) opció tiszta mentéshez.
- **8.9.5** Fotó mód billentyűparancsok (`P` belépés, `Space` exponálás, `H` UI elrejtés).
#### 8.10 Fázis 8 integrációs teszt
- **8.10.1** Mind a 4 kameramód közötti hibamentes váltás és ütközésvédelem tesztelése.
- **8.10.2** Séta mód + gépvezetés + kiszállás teljes folyamat ellenőrzése.
- **8.10.3** Róka-esemény időlassítás, kutya-reakció és vásár-életciklus ellenőrzése.
- **8.10.4** Fotó mód PNG export ellenőrzése Linux/Windows útvonalakon.
- **8.10.5** CPU-terhelés mérése teljes élővilággal i3-4170-en.

### 9. Fázis — Procedurális C# DSP hang- és évszakos zeneszintézis (`Audio`)
#### 9.1 DSP szintetizátor mag (`SynthEngine.cs`)
- **9.1.1** `AudioStreamGenerator` + `AudioStreamGeneratorPlayback` valós idejű ring-buffer.
- **9.1.2** Alap oszcillátorok: szinusz, háromszög, fűrészfog, négyszög, fehér/rózsaszín zaj.
- **9.1.3** ADSR burkológörbe (envelope) és LFO moduláció.
- **9.1.4** Biquad szűrők (low-pass, high-pass, band-pass).
- **9.1.5** Sztereó delay/echo és lágy limiter (torzítás ellen).
#### 9.2 Játékbeli hangeffektek (`AudioManager.cs`)
- **9.2.1** UI hangok: kattintás, eladás (`coin`), cél teljesítés (`goal`), vásár (`vasar`).
- **9.2.2** Mezőgazdasági hangok: aratás (`aratas`), építés (`build`), érett termény (`ripe`).
- **9.2.3** Gép- és eseményhangok: lerobbanás (`broken`), csobbanás (`csobban`).
- **9.2.4** Élővilág hangok: puli ugatás (`puli`), tyúk (`tyuk`), róka (`roka`), beszéd (`beszel`).
- **9.2.5** Külön hangerő-csúszkák (Fő, Effektek, Zene) és némítás.
#### 9.3 Évszakos procedurális zene (`MusicPlayer.cs`)
- **9.3.1** `reference/js/music.js` skáláinak, akkordmeneteinek és dallamgenerátorának átemelése.
- **9.3.2** Tavaszi, nyári, őszi és téli zenei hangulatok és hangszínek.
- **9.3.3** Finom átúsztatás (crossfade) évszakváltáskor és napszakváltáskor.
- **9.3.4** Vihar/eső alatti halkabb, visszafogottabb hangszerelés.
- **9.3.5** Zene ki/be kapcsolása azonnali, pattanásmentes fade-del.
#### 9.4 Környezeti hangtér (Ambience)
- **9.4.1** Szélzúgás és eső/vihar procedurális zajszűrős hangja.
- **9.4.2** Madárcsicsergés nappal, tücsökciripelés nyári éjszakán.
- **9.4.3** Folyó csobogása kamera-távolságtól függő hangerővel.
- **9.4.4** Traktor/kombájn halk, nem zavaró motorhangja követő/séta módban.
- **9.4.5** Audio busz-struktúra (`Master`, `Music`, `SFX`, `Ambience`).
#### 9.5 Hangszál-biztonság és allokációmentes DSP (`DspRealtime.cs`)
- **9.5.1** Lock-free parancssor (ring-buffer) a fő szál és a hang-generáló ciklus között.
- **9.5.2** Nulla heap-allokáció a hangminta-számító belső ciklusban (előre foglalt `Voice[]` tömb).
- **9.5.3** Poli-fónia korlát (voice stealing) a legrégebbi/leghalkabb hangok elengedésével.
- **9.5.4** Denormalizált lebegőpontos számok és NaN/Inf védelem a szűrőkben.
- **9.5.5** DC-offset szűrő és sima gain-ramping kattanások (zipper noise) ellen.
#### 9.6 3D térbeli hangzás és távolság-csillapítás (`SpatialAudio.cs`)
- **9.6.1** Kamera-pozícióhoz és orientációhoz kötött sztereó panorámázás (panning).
- **9.6.2** Távolság-függő hangerő- és magasfrekvenciás szűrés (távoli hangok tompábbak).
- **9.6.3** Egyidejű azonos effektek (pl. 5 gép arat) összevonása/korlátozása (cooldown).
- **9.6.4** Enyhe véletlen hangmagasság-variáció (±5%) ismétlődő effekteknél a természetességért.
- **9.6.5** Vízpart, erdő és faluközpont eltérő akusztikai hangtere.
#### 9.7 Dinamikus játékmeneti zene-reakciók (`AdaptiveMusic.cs`)
- **9.7.1** Vásár és cél-teljesítés rövid ünnepi motívuma a fő dallamhoz igazított hangnemben.
- **9.7.2** Róka-támadás alatti finom feszültség-réteg, majd megnyugvás.
- **9.7.3** Éjszakai, lassabb tempójú, visszafogottabb hangszerelés.
- **9.7.4** Városépítő (`CityStrategy`) mód bővített zenei rétegei Falu/Város szinten.
- **9.7.5** Szüneteltetett játéknál opcionális finom aluláteresztő szűrő (muffled pause).
#### 9.8 Audio-beállítások és rendszer-események (`AudioLifecycle.cs`)
- **9.8.1** Ablak-fókusz elvesztésekor opcionális némítás/halkítás („Hang a háttérben” opció).
- **9.8.2** Hangkimenet-eszköz váltásának (fejhallgató csatlakoztatása) hibamentes kezelése.
- **9.8.3** Master / Music / SFX / Ambience hangerők dB-skálás (logaritmikus) görbéje.
- **9.8.4** Hang-előnézet lejátszása az SFX csúszka húzásakor.
- **9.8.5** Beállítások azonnali mentése `user://settings.cfg`-be.
#### 9.9 DSP hangtervező és diagnosztikai eszközök (`AudioDebug.cs`)
- **9.9.1** Fejlesztői hangteszt-panel minden effekt és évszakos skála egykattintásos meghallgatásához.
- **9.9.2** Valós idejű aktív hangszám (voices), buffer-telítettség és csúcsszint (peak meter) kijelző.
- **9.9.3** Offline WAV-export segédprogram hangminták és zenei frázisok gyors ellenőrzéséhez.
- **9.9.4** CPU-idő mérése a DSP ciklusra (cél: < 1 ms / frame).
- **9.9.5** Automatikus clipping-detektor tesztfutásokhoz.
#### 9.10 Hangrendszer tesztelése
- **9.10.1** `zene.test.mjs` C# megfelelője (hangjegyek, skálák, ütemek ellenőrzése).
- **9.10.2** Buffer-underrun (akadozás) mérés i3-4170-en 60 FPS mellett.
- **9.10.3** Némítás, fókusz-váltás és hangerő-mentés ellenőrzése újraindítás után.
- **9.10.4** Linux (PipeWire/PulseAudio) és Windows (WASAPI) hangkimenet teszt.
- **9.10.5** Több egyidejű effekt keverésének (clipping- és NaN-mentes) ellenőrzése.

### 10. Fázis — Felhasználói felület (UI), HUD, minimap és első lépések
#### 10.1 Főképernyő és új játék varázsló (`TitleScreen.tscn`)
- **10.1.1** Nyelvválasztó (Magyar / English), Folytatás, Új játék, Napi kihívás gombok.
- **10.1.2** Új játék ablak: tájtípus előnézet (`MinimapControl`), nehézségi szint, játékmód (`ClassicFarm` / `CityStrategy`).
- **10.1.3** Induló épületek és feltételek megjelenítése nehézség szerint.
- **10.1.4** Napi kihívás ablak: naptár, korábbi rekordok, eredmény-megosztás.
- **10.1.5** Betöltési folyamatjelző és sima átmenet a 3D diorámára.
#### 10.2 Állandó HUD (`Hud.tscn`, `HudController.cs`)
- **10.2.1** Bal felső tábla: pénz (animált változással), dátum/napszak sáv, időjárás ikon, aktuális cél.
- **10.2.2** Jobb felső sáv: 4 kameramód, fotó mód, hang ki/be, beállítások menü.
- **10.2.3** Alsó sáv: szimulációs sebesség (`||`, `1x`, `2x`, `4x`) és eszközök (szántás, építés, gép, piac, rendelés, bank, bontás).
- **10.2.4** Toast-értesítések és 3D-ből vetített lebegő szövegek (`+120 kg búza`) + jelzőikonok (vízhiány, raktár tele, lerobbanás, róka).
- **10.2.5** Vektoros/éles ikonok és skálázható téma (`Theme` erőforrás).
#### 10.3 Játékbeli oldalsó panelek (`Panels.tscn`)
- **10.3.1** Építés és gépvásárlás panel 3D/ikon előnézettel és költségekkel.
- **10.3.2** Piac és raktár panel: élő árak, trendnyilak, eladási gombok.
- **10.3.3** Megrendelések, bank/hitel és napló/fejezetek panel.
- **10.3.4** Kijelölt szántóföld / épület / gép részletező és fejlesztő panel.
- **10.3.5** Beállítások menü: nyelv, grafika, hang, mentéskód import/export.
#### 10.4 Minimap és Első lépések útmutató (`MinimapControl.cs`, `GuideOverlay.cs`)
- **10.4.1** Procedurális 2D térkép-előnézet (`ImageTexture`) domborzattal, folyóval, utakkal, épületekkel.
- **10.4.2** Kattintható minimap kamera-ugráshoz (opcionális bővítés).
- **10.4.3** Lépésről lépésre haladó kezdő útmutató (`GuideOverlay`) kihagyás gombbal.
- **10.4.4** Irányjelző nyíl (`mutato`) a releváns gombhoz/területhez.
- **10.4.5** Context-érzékeny súgó-buborékok.
#### 10.5 Webes UI stílus-paritás és Godot `Theme` rendszer (`UiTheme.tres`)
- **10.5.1** A `reference/css/style.css` színpalettájának, kereteinek és tipográfiájának 1:1 átültetése.
- **10.5.2** `StyleBoxFlat` panelek, lekerekítések, lágy árnyékok és hover/active/disabled állapotok.
- **10.5.3** Éles, magyar ékezeteket teljes mértékben támogató betűtípus-család (MSDF / dinamikus skálázás).
- **10.5.4** Egységes komponens-könyvtár (`PrimaryButton`, `StatBadge`, `CostTag`, `ProgressBar`).
- **10.5.5** Jövőbeli városépítő és adópanel elemek vizuális illesztése ugyanahhoz a stílushoz.
#### 10.6 Reaktív adatkötés és UI teljesítmény (`UiViewModel.cs`)
- **10.6.1** Esemény-vezérelt UI frissítés (csak változáskor rajzol újra, nem minden `_Process` hívásban).
- **10.6.2** Lebegő 3D szövegek (`FloatText`) és jelzőikonok objektum-poolozása.
- **10.6.3** Animált számlálók (pénz, készlet) sima interpolációval, zöld/piros kiemeléssel.
- **10.6.4** Hosszú listák (napló, piac, rendelések) hatékony újrahasznosítása.
- **10.6.5** UI bemenet-elnyelés (`MouseFilter`) pontos beállítása, hogy ne szivárogjon át a 3D pályára.
#### 10.7 Gazdag tooltip-rendszer és kontextuális visszajelzés (`TooltipManager.cs`)
- **10.7.1** Késleltetett, képernyőhatárt figyelő okos tooltip-ek minden gombhoz és ikonhoz.
- **10.7.2** Költség- és megtérülés-bontás épületekhez, növényekhez és gépekhez.
- **10.7.3** Letiltott gomboknál pontos ok-megjelenítés („Nincs elég pénz”, „Télen nem vethető”).
- **10.7.4** Gyorsbillentyűk megjelenítése a tooltip sarkában (`[1]`, `[Space]`, `[B]`).
- **10.7.5** Kattintható értesítési napló (toast-előzmények visszanézése).
#### 10.8 Modal ablakok, párbeszédek és megerősítések (`DialogManager.cs`)
- **10.8.1** Egységes modal-verem (stack): `Esc` mindig a legfelső ablakot zárja be.
- **10.8.2** Destruktív műveletek (bontás, mentés törlése, új játék) megerősítő ablakkal.
- **10.8.3** Szomszéd-párbeszéd és vásári nevezés átlátható kártyás elrendezése.
- **10.8.4** Csőd / játék vége és évvégi összefoglaló eredmény-képernyő.
- **10.8.5** Automatikus szimuláció-szüneteltetés fontos döntési ablakoknál (opcionálisan kikapcsolható).
#### 10.9 Akadálymentesítés és skálázhatóság (`AccessibilityUi.cs`)
- **10.9.1** Állítható UI-skála (80% – 150%) kis laptopokhoz és 4K monitorokhoz.
- **10.9.2** `prefers-reduced-motion` opció (panel-animációk és lebegő effektek egyszerűsítése).
- **10.9.3** Magas kontrasztú szöveg és ikon-színek ellenőrzése (WCAG AA irányelv).
- **10.9.4** Teljes billentyűzet-navigáció (`Tab`, nyilak, `Enter`, `Esc`) a menükben.
- **10.9.5** Színvak-barát ikon-jelölések (nem csak színnel különböztetjük meg a státuszokat).
#### 10.10 UI használhatósági és skálázási teszt
- **10.10.1** 1280×720, 1920×1080 és 4K felbontású UI skálázás ellenőrzése.
- **10.10.2** Dinamikus HU/EN nyelvváltás ellenőrzése nyitott panelekkel (ne csússzon szét szöveg).
- **10.10.3** Billentyűparancsok (`Space`, `1-4`, `Esc`, `WASD`, `F/G/R`) működése.
- **10.10.4** Modal ablakok (`Dialog`) fókusz-kezelése és egér-átszivárgás teszt.
- **10.10.5** Akadálymentesítés, kontraszt és `prefers-reduced-motion` teljes ellenőrzése.

### 11. Fázis — Natív asztali extrák, grafikai/rendszerbeállítások és mod-barát JSON
#### 11.1 Natív grafikai és ablakbeállítások (`SettingsManager.cs`)
- **11.1.1** `user://settings.cfg` (`ConfigFile`) tartós tárolása.
- **11.1.2** Ablakmód: Ablakos, Keret nélküli teljes képernyő, Exkluzív teljes képernyő.
- **11.1.3** Felbontás-választó, VSync és FPS-korlát (30 / 60 / 120 / Korlátlan).
- **11.1.4** Részletes grafika: MSAA, árnyékminőség, render-skála, DOF, Glow, köd.
- **11.1.5** „Alapértelmezett visszaállítása” és biztonságos visszaugrás hibás beállításnál.
#### 11.2 Több mentési hely UI (`SaveSlotsPanel.cs`)
- **11.2.1** Mentési helyek listája névvel, dátummal, pénzzel, évszakkal és játékmóddal.
- **11.2.2** Gyorsmentés (`F5`) és gyorsbetöltés (`F9`).
- **11.2.3** Mentés törlése, átnevezése és másolása megerősítő ablakkal.
- **11.2.4** Webes mentéskód beillesztése új slotba.
- **11.2.5** Automatikus mentések külön jelölése.
#### 11.3 Kontroller (Gamepad) és billentyűkiosztás (`InputConfig.cs`)
- **11.3.1** Godot `InputMap` akciók egységesítése minden kameramódhoz és eszközhöz.
- **11.3.2** Testreszabható billentyűkiosztás mentése `user://settings.cfg`-be.
- **11.3.3** Alap kontroller-támogatás (bal kar mozgás/pásztázás, jobb kar kamera, ravasz zoom).
- **11.3.4** Kontroller UI navigáció (fókusz-lánc a paneleken).
- **11.3.5** Automatikus ikon-váltás billentyűzet és gamepad között.
#### 11.4 Adatvezérelt bővíthetőség (Mod-barát alapok)
- **11.4.1** `GameData` opcionális felülírása `user://mods/` JSON fájlokból.
- **11.4.2** Séma-validátor a mod JSON-okhoz (hibás mod ne omlassza össze a játékot).
- **11.4.3** Új növények és feldolgozási receptek betöltése JSON-ból.
- **11.4.4** Mod-kezelő ki/be kapcsoló a beállításokban.
- **11.4.5** Dokumentált példa-mod sablon.
#### 11.5 Asztali operációs rendszer integráció (`DesktopIntegration.cs`)
- **11.5.1** Több monitoros támogatás: cél-monitor választás és ablak-pozíció megjegyzése.
- **11.5.2** `OS.ShellOpen` biztonságos használata fotók, mentések és naplók mappájának megnyitásához.
- **11.5.3** Ablak-bezárás (`WM_CLOSE_REQUEST`) kezelése nem mentett állapot figyelmeztetéssel.
- **11.5.4** Wayland / X11 (Linux) és HiDPI (Windows/macOS) skálázási eltérések kezelése.
- **11.5.5** Parancssori gyors-betöltés (`--load slot_1`) fejlesztéshez és teszteléshez.
#### 11.6 Mod-betöltési sorrend, izoláció és diagnosztika (`ModLoader.cs`)
- **11.6.1** `mod.json` metaadat-leíró (név, verzió, szerző, kompatibilis játékverzió, függőségek).
- **11.6.2** Determinisztikus betöltési sorrend és ütközés-jelzés két mod azonos kulcsa esetén.
- **11.6.3** Szigorú biztonsági korlát: csak adat-JSON és fordítás, tetszőleges kód-végrehajtás nélkül.
- **11.6.4** Mentés-metaadatban rögzített aktív mod-lista és figyelmeztetés hiányzó modnál.
- **11.6.5** Mod-hiba napló közvetlenül megtekinthető a Mod-kezelő panelen.
#### 11.7 Képernyőkép-előnézet és mentés-kezelési extrák (`SaveThumbnails.cs`)
- **11.7.1** Kis felbontású dioráma-előnézeti kép (thumbnail) mentése minden mentési helyhez.
- **11.7.2** Keresés, rendezés (dátum, pénz, év) és szűrés (`ClassicFarm` / `CityStrategy`) a mentések között.
- **11.7.3** Mentés exportálása/importálása külső `.json` fájlból fájlválasztóval.
- **11.7.4** Automatikus mentések körforgása (utolsó 3–5 autosave megőrzése).
- **11.7.5** Sérült mentés jelzése a listában és egykattintásos `.bak` helyreállítás.
#### 11.8 Bemeneti finomhangolás és hozzáférhetőség (`InputPolish.cs`)
- **11.8.1** Ütköző billentyűkiosztás detektálása és azonnali figyelmeztetés átkötéskor.
- **11.8.2** Kontroller holtzóna (deadzone) és kamera-érzékenység külön csúszkái.
- **11.8.3** Egykezes / csak egérrel játszható mód ellenőrzése a teljes `ClassicFarm` meneten.
- **11.8.4** Gyorsgomb-súgó áttekintő ablak (`F1`) a játék közben.
- **11.8.5** Kontroller-csatlakoztatás/leválasztás kezelése futásidőben.
#### 11.9 Teljesítmény- és stabilitási benchmark (`ClassicBenchmark.cs`)
- **11.9.1** Automatizált 10 játékéves „headless” szimulációs stabilitási futás.
- **11.9.2** 3D kamera-pályás FPS benchmark jelenet fix seeddel (előtte/utána összehasonlításhoz).
- **11.9.3** Memória- és GC-profil ellenőrzése hosszú futás alatt (nincs növekvő heap).
- **11.9.4** Beállítások visszaállításának tesztje (érvénytelen felbontás / driver-váltás esetén).
- **11.9.5** `ClassicFarm` teljes feature-ellenőrző lista lezárása.
#### 11.10 Klasszikus mód (`ClassicFarm`) véglegesítése
- **11.10.1** Teljes paritás-ellenőrzés a webes verzióval (`ClassicFarm` módban).
- **11.10.2** `ClassicFarm` önálló játszhatóságának ellenőrzése `City/` modul nélkül.
- **11.10.3** Hosszú (10+ játékéves) stabilitási és memóriaszivárgás-teszt.
- **11.10.4** Export-teszt Arch Linuxon és Windowson.
- **11.10.5** Kiadási mérföldkő: **v1.0 ClassicFarm NextGen**.

---

> [!IMPORTANT]
> ## ELVÁLASZTÓ MÉRFÖLDKŐ 1 — Natívan kipróbálható, 1:1 Web–Natív Paritás Kapu (`v1.0 ClassicFarm NextGen` — Tanya → Város előtt)
> **Pont:** a **11. Fázis** lezárása után, a **12. Fázis (Tanya → Falu → Város)** megkezdése előtt.
> - A játék itt **teljes egészében kipróbálható és végigjátszható natívan** Godot 4 (.NET / C#) alatt Linuxon (Vulkan / OpenGL 3.3) és Windowson (beállításokkal, több mentési hellyel, teljes HUD/UI-val és DSP hanggal).
> - Ezen a ponton a **natív verzió 1:1-ben megegyezik a webes játékkal** (`ClassicFarm` mód), teljesen függetlenül a városépítő és adózási modultól.
> - **Szigorú elválasztó kapu (KÖTELEZŐ MEGÁLLÁS):** amint ezt a mérföldkövet elérjük, **azonnal leállunk a fejlesztéssel**, és jelezzük a felhasználónak, hogy megérkeztünk — a **12–14. Fázis** (közművek, chunk-bővítés, városépítés, adózás és gazdasági modul a külön `src/City/` névtérben) csak kifejezett jóváhagyás után indulhat.

---

### 12. Fázis — Tanya → Falu átmenet, közművek (áram, víz), adózási alapok és chunk-bővítés (`City`)
> [!NOTE]
> A **12. Fázistól** (a **Falu** szint elérésével — első áram ÉS víz közmű) párhuzamosan élesedik a **[TAX_ECONOMY_PLAN.md](TAX_ECONOMY_PLAN.md)** (Adózási és Gazdasági Modul — `src/City/Economy/`), amelynek beolvasása és bekötése innentől kötelező. Innentől **2 párhuzamos alügynök** dolgozik együtt: az egyik alügynök a **`PLAN.md`** (12–15. Fázis), a másik alügynök a **`TAX_ECONOMY_PLAN.md`** (1–15. Fázis) feladatait hajtja végre. Mindkét alügynök tisztázó kérdéseit a **fő ablakban** (a koordinátoron keresztül) tesszük fel a felhasználónak, majd a válaszokat továbbítjuk az alügynököknek.

#### 12.1 Elkülönített `City` modul alapjai (`godot/src/City/`)
- **12.1.1** `CityModule.cs` és `CityState.cs` tiszta leválasztása a `Sim/` névtértől.
- **12.1.2** Települési szintek: `Tanya` → `Falu` → `Kisváros` → `Város`.
- **12.1.3** Falu-kiváltó feltétel: első **áram ÉS vezetékes víz** közmű kiépítése.
- **12.1.4** Kezdeti közműmentes korszak (kézi erő, kút, szélkút, földút).
- **12.1.5** `GameMode.CityStrategy` aktiválása és visszafelé kompatibilis mentés.
#### 12.2 Villamosenergia-hálózat (`PowerGrid.cs`)
- **12.2.1** Áramtermelők: dízel aggregátor, szélkerék, napelempark, erőmű.
- **12.2.2** Villanyoszlopok és vezeték-hálózat gráfalapú terjedése.
- **12.2.3** Fogyasztás vs. termelés egyenleg, túlterhelés és áramszünet.
- **12.2.4** Áram-lefedettség 3D overlay nézet.
- **12.2.5** Fenntartási költség és üzemanyag-igény.
#### 12.3 Vízhálózat és szennyvíz (`WaterGrid.cs`)
- **12.3.1** Vízmű / víztorony folyó vagy kút mellé telepítve.
- **12.3.2** Föld alatti csőhálózat és víznyomás/lefedettség számítás.
- **12.3.3** Szennyvíz-elvezetés és tisztító (környezetszennyezés megelőzése).
- **12.3.4** Víz-lefedettség 3D overlay nézet.
- **12.3.5** Szárazság/hőség hatása a vízfogyasztásra.
#### 12.4 Bővíthető chunk-térkép (`ChunkManager.cs`)
- **12.4.1** A 28×28-as tanyarácson túli, megvásárolható környező chunkok.
- **12.4.2** Dinamikus terep- és talapzat-bővítés új chunk megnyitásakor.
- **12.4.3** Chunk-alapú LOD és láthatósági vágás (frustum culling) a 60 FPS megőrzéséhez.
- **12.4.4** Új nyersanyagok és tájelemek a külső chunkokon.
- **12.4.5** Chunk-határok sima összedolgozása (magasságmező és folyó folytatása).
#### 12.5 Közmű-gráf optimalizálás és hiba-terjedés (`UtilityGraph.cs`)
- **12.5.1** Összefüggő komponensek (szigetek) gyors újraszámítása csak hálózat-változáskor.
- **12.5.2** Prioritásos terhelés-ledobás áramhiánynál (kórház/vízmű utoljára áll le).
- **12.5.3** Vihar és jégeső okozta vezetékszakadás + automatikus/kézi javítási költség.
- **12.5.4** Szennyvíz-túlcsordulás hatása a folyóvíz minőségére és a közeli farmokra.
- **12.5.5** Időjárás-függő megújuló termelés (napelem borús időben/éjjel, szélkerék szélcsendben).
#### 12.6 Közművek 3D makett-megjelenítése (`MakettUtilities.cs`)
- **12.6.1** Villanyoszlopok és belógó (catenary) vezetékek automatikus kifeszítése.
- **12.6.2** Forgó szélkerék, napot követő napelempark, víztorony és szennyvíztisztító makettek.
- **12.6.3** Föld alatti vízcsövek röntgen-szerű (áttetsző terep) megjelenítése víz-overlay módban.
- **12.6.4** Áram- és vízhiány figyelmeztető ikonok az érintett épületek felett.
- **12.6.5** Éjszakai közvilágítás automatikus felkapcsolása, ahol van áramellátás.
#### 12.7 Tanya → Falu átmenet élmény és mérföldkő-rendszer (`SettlementMilestones.cs`)
- **12.7.1** Mérföldkő-követő sáv: feltételek teljesülése (áram + víz → Falu; népesség → Kisváros).
- **12.7.2** Ünnepélyes Falu-alapítási esemény: település elnevezése, címer/tábla a talapzaton.
- **12.7.3** Új építési kategóriák és panelek fokozatos feloldása (ne zúdítson mindent egyszerre a játékosra).
- **12.7.4** Visszajelzés a farm-épületek bónuszáról (árammal gyorsabb feldolgozás, vízzel jobb öntözés).
- **12.7.5** Mérföldkő-előzmények rögzítése a település krónikájában.
#### 12.8 Chunk-vásárlás, kamera-határok és térkép-kezelés (`ChunkExpansionUi.cs`)
- **12.8.1** Megvásárolható szomszédos chunkok 3D előnézeti kerete és árcédulája.
- **12.8.2** Kamera-határok és minimap dinamikus kiterjesztése új chunk megnyitásakor.
- **12.8.3** Chunk-specifikus adottságok kijelzése (termékeny síkság, erdő, folyószakasz, dombvidék).
- **12.8.4** Aszinkron chunk-generálás, hogy a bővítés ne fagyassza meg a képet.
- **12.8.5** Maximális chunk-szám teljesítmény-korlátja hardver-profilhoz igazítva.
#### 12.9 `City` mentés-integráció és modul-határ ellenőrzés (`CitySaveCodec.cs`)
- **12.9.1** `CityState` külön JSON szekcióban a mentésfájlban (a `Sim` szekció változatlan marad).
- **12.9.2** `PowerGrid`, `WaterGrid` és `ChunkManager` állapotának tömör, gyors szerializációja.
- **12.9.3** `City` modul nélküli indítás tesztje (a `ClassicFarm` kód nem hivatkozhat `City`-re).
- **12.9.4** Visszafelé kompatibilis betöltés: régi `ClassicFarm` mentés megnyitható `CityStrategy`-ban is.
- **12.9.5** Automatikus közmű-gráf újraépítés betöltés után.
#### 12.10 Falu mérföldkő tesztelése
- **12.10.1** Tanya → Falu átmenet teljes szimulációs tesztje (`CityTests.cs`).
- **12.10.2** Áram- és vízhálózat gráf-tesztek (szakadás, túlterhelés, prioritásos ledobás).
- **12.10.3** Chunk-bővítés memória- és FPS-mérése W5100-on.
- **12.10.4** Overlay nézetek olvashatóságának és röntgen-módjának ellenőrzése.
- **12.10.5** `ClassicFarm` mód érintetlenségének visszaigazolása.

### 13. Fázis — Városépítés, zónázás, közszolgáltatások és forgalom (`City`)
#### 13.1 Zónázási rendszer (`ZoneSystem.cs`)
- **13.1.1** Lakó-, mezőgazdasági/ipari és kereskedelmi zónák kijelölése.
- **13.1.2** Organikus beépülés a kereslet, közművek és telekérték alapján.
- **13.1.3** Sűrűségi szintek (falusi ház → sorház → városi épület).
- **13.1.4** Telekérték-térkép (vízpart, park, zaj, szennyezés hatása).
- **13.1.5** Procedurális városi épületek (`MakettCity.cs`) a makett-stílus megőrzésével.
#### 13.2 Fejlett úthálózat és forgalom (`RoadTraffic.cs`)
- **13.2.1** Úttípusok: földút → aszfaltút → főút (fejleszthető helyben).
- **13.2.2** Kereszteződések, hidak és automatikus csatlakozás-generálás.
- **13.2.3** Egyszerűsített járműforgalom (lakosok, áruszállítás, mezőgazdasági gépek).
- **13.2.4** Forgalmi terhelés és dugó-jelzés overlay.
- **13.2.5** Út-karbantartási költség a települési költségvetésben.
#### 13.3 Közszolgáltatások (`ServiceSystem.cs`)
- **13.3.1** Oktatás (iskola) — képzettebb munkaerő, magasabb adóalap.
- **13.3.2** Egészségügy (rendelő/kórház) — lakossági elégedettség és élettartam.
- **13.3.3** Biztonság (tűzoltóság, rendőrség) — tűzkár és bűnözés csökkentése.
- **13.3.4** Parkok, terek és pihenőhelyek — telekérték és boldogság növelése.
- **13.3.5** Szolgáltatási hatósugár vizualizáció építéskor.
#### 13.4 Lakosság és demográfia (`PopulationSim.cs`)
- **13.4.1** Beköltözés / elvándorlás lakhatás, munkahelyek, adók és szolgáltatások alapján.
- **13.4.2** Munkaerőpiac: farmok, üzemek és boltok munkaerő-igénye.
- **13.4.3** Lakossági elégedettség részletes bontása (miért boldogok vagy elégedetlenek).
- **13.4.4** Fogyasztás: a városi lakosság felvásárolja a helyi farmtermékeket.
- **13.4.5** Városi statisztikai grafikonok (népesség, munkanélküliség, boldogság).
#### 13.5 Farm–Város gazdasági szimbiózis (`FarmCityBridge.cs`)
- **13.5.1** Helyi farmtermékek (kenyér, sajt, bor, zöldség) közvetlen szállítása a városi boltokba.
- **13.5.2** Friss helyi élelmiszer-ellátottság bónusza a lakossági boldogságra és egészségre.
- **13.5.3** Városi növekedés dinamikusan növeli a helyi keresletet és a megrendeléseket.
- **13.5.4** Városi munkaerő csökkenti a farm-üzemek működési költségét / növeli a hatékonyságot.
- **13.5.5** Terület-versengés: termőföld beépítése csökkenti a helyi élelmiszer-önellátást.
#### 13.6 Városi overlay nézetek és hőtérképek (`CityOverlays.cs`)
- **13.6.1** Telekérték, boldogság, zaj- és környezetszennyezés színkódolt hőtérképek.
- **13.6.2** Közszolgáltatás-lefedettség (iskola, egészségügy, tűzoltóság, rendőrség) nézetek.
- **13.6.3** Zóna-kereslet (RCI) sávok a HUD-on gyors visszajelzéssel.
- **13.6.4** Forgalmi terhelés és áruszállítási útvonalak vizualizációja.
- **13.6.5** Egykattintásos overlay-váltó sáv színvak-barát palettával.
#### 13.7 Városi események és katasztrófák (`CityEvents.cs`)
- **13.7.1** Kisebb épülettűz (tűzoltóság eloltja, hiányában kár keletkezik).
- **13.7.2** Járvány / egészségügyi hullám (rendelő/kórház lefedettség csökkenti a hatást).
- **13.7.3** Helyi fesztivál / aratóünnep: ideiglenes turizmus és kereskedelmi bevétel-bónusz.
- **13.7.4** Munkaerő-hiány vagy lakhatási válság figyelmeztetések konkrét megoldási javaslattal.
- **13.7.5** Katasztrófák opcionális ki/be kapcsolása „Nyugodt építés” (Sandbox) játékstílushoz.
#### 13.8 Környezetvédelem, hulladék és fenntarthatóság (`EcologySim.cs`)
- **13.8.1** Ipar és nagy forgalom okozta légszennyezés/zaj terjedése rács-diffúzióval.
- **13.8.2** Erdősávok, parkok és zöld területek szennyezés-elnyelő hatása.
- **13.8.3** Hulladékgyűjtés és újrahasznosító telep bevezetése Kisváros szinttől.
- **13.8.4** Talajszennyezés megelőzése a farmok és az ipari zóna között.
- **13.8.5** Ökológiai mutató megjelenítése a városi áttekintőben.
#### 13.9 Nagyvárosi teljesítmény- és tömeg-optimalizálás (`CityPerf.cs`)
- **13.9.1** Városi járművek és gyalogosok `MultiMeshInstance3D` alapú renderelése.
- **13.9.2** Zóna- és szolgáltatás-frissítések időben elosztva (nem minden csempe egyszerre).
- **13.9.3** Statikus városi blokkok chunk-szintű mesh-egyesítése (draw-call kordában tartása).
- **13.9.4** Forgalom-szimuláció egyszerűsített áramlási modellje CPU-tüskék nélkül.
- **13.9.5** Dinamikus járókelő/jármű sűrűség a grafikai profilhoz igazítva.
#### 13.10 Városépítő fázis tesztelése
- **13.10.1** Zónázás és organikus növekedés unit tesztjei.
- **13.10.2** Úthálózat és forgalom teljesítmény-tesztje nagy térképen.
- **13.10.3** Közszolgáltatás-lefedettség, ökológia és költség-egyensúly ellenőrzése.
- **13.10.4** Farm + Város ellátási lánc (termelés → városi fogyasztás) teszt.
- **13.10.5** 60 FPS tartása kisváros/város méretnél is W5100-on.

### 14. Fázis — Adózási és gazdasági modul integráció (`TAX_ECONOMY_PLAN.md`)
#### 14.1 Adórendszer-sablonok és politika bekötése
- **14.1.1** `HU` (Ft), `EU` (€) és `USA` (\$) sablonok aktiválása a Falu szinttől.
- **14.1.2** Napi adókulcs-módosítás és sáv-szerkesztő bekötése a `CityModule`-ba.
- **14.1.3** Arányos napi beszedés és havi részletes zárás összekapcsolása a `FarmSim` naptárral.
- **14.1.4** Pénznem-megjelenítés egységesítése a teljes UI-ban.
- **14.1.5** Őstermelői adómentesség a Tanya korszakban.
#### 14.2 Költségvetés és önkormányzati pénzügyek
- **14.2.1** Közmű-, út- és közszolgáltatás-kiadások bekötése a `BudgetManager`-be.
- **14.2.2** Önkormányzati kötvények és fejlesztési hitelek elérhetővé tétele.
- **14.2.3** Havi költségvetési jelentés és egyenleg-előrejelzés.
- **14.2.4** Csődvédelem és vészhelyzeti mentőcsomag mechanika.
- **14.2.5** Bevételek (SZJA, ÁFA, TAO, HIPA/Property Tax) valós idejű bontása.
#### 14.3 Makrogazdasági visszacsatolás
- **14.3.1** Laffer-görbe és feketegazdaság hatása az adóbevételekre.
- **14.3.2** Adóváltoztatási sokk és Befektetői bizalom index hatása a zónákra.
- **14.3.3** ÁFA / Sales Tax hatása a bolti árakra és inflációra.
- **14.3.4** Támogatások és zöld adók hatása a környezetre és farmokra.
- **14.3.5** Lakossági elégedettség visszacsatolása a `PopulationSim`-be.
#### 14.4 Gazdasági és adópanel UI
- **14.4.1** Adópanel megnyitása Falu szint elérésekor értesítéssel.
- **14.4.2** Napi csúszkák és többkulcsos SZJA sáv-szerkesztő UI.
- **14.4.3** Havi bevétel/kiadás és infláció/bizalom grafikonok.
- **14.4.4** Sablonváltó (HU / EU / USA / Egyedi) azonnali előnézettel.
- **14.4.5** Teljes HU/EN lokalizáció az összes adózási kifejezésre.
#### 14.5 Többkulcsos progresszív adó- és sáv-motor (`TaxBracketEngine.cs`)
- **14.5.1** Tetszőleges számú jövedelmi sáv (alsó határ, felső határ, kulcs %) tiszta matematikai számítása.
- **14.5.2** Marginális vs. effektív adókulcs élő kiszámítása és megjelenítése a játékosnak.
- **14.5.3** Sáv-validátor (átfedés, rés, negatív kulcs vagy 100% feletti érték megakadályozása).
- **14.5.4** Adókedvezmények (családi, mezőgazdasági, kisvállalkozói) moduláris kezelése.
- **14.5.5** Sablon-összehasonlító előnézet: „Mi történne, ha most EU-ról HU-ra váltanék?”.
#### 14.6 Havi elszámolási napló és audit-nyomkövetés (`FiscalLedger.cs`)
- **14.6.1** Napi arányos beszedések és havi elszámolás pontos, kerekítés-biztos egyeztetése.
- **14.6.2** Részletes havi mérleg-előzmények (legalább 24–60 hónap) visszanézhető formában.
- **14.6.3** Költségvetési riasztások (tartós deficit, adósságplafon közeledése, csökkenő bizalom).
- **14.6.4** Adósságszolgálati mutató és hitelminősítés (AAA–C) hatása a kötvénykamatokra.
- **14.6.5** Pénzügyi mutatók exportja CSV/JSON formátumba egyensúly-elemzéshez.
#### 14.7 Gazdasági tanácsadó és érthető magyarázó UI (`EconomyAdvisor.cs`)
- **14.7.1** Közérthető, rövid magyarázatok minden adónemhez (mi az a HIPA, TAO, ÁFA, SZJA).
- **14.7.2** Változtatás előtti becsült hatás-előnézet („+12% bevétel, −6% boldogság, −4 bizalom”).
- **14.7.3** Szöveges ok-okozati visszajelzés („A magas ÁFA miatt nőtt az infláció és csökkent a fogyasztás”).
- **14.7.4** Kezdőbarát „Ajánlott egyensúlyi” előbeállítás azoknak, akik nem akarnak mikromenedzselni.
- **14.7.5** Szimulációs sebesség-független, áttekinthető grafikon-skálázás.
#### 14.8 Gazdasági ciklusok és külső piaci hatások (`MacroCycles.cs`)
- **14.8.1** Konjunktúra és enyhe recessziós hullámok többéves távlatban.
- **14.8.2** Regionális export-kereslet változása a farmtermékekre és ipari cikkekre.
- **14.8.3** Infláció hosszú távú hatása a bér- és fenntartási költségekre (stabilizáló mechanizmussal).
- **14.8.4** Zöld támogatások és karbonadó hatása az erőmű-választásra (dízel vs. napelem/szél).
- **14.8.5** Önkormányzati tartalékalap kezelése recesszió átvészeléséhez.
#### 14.9 Mentés-kompatibilitás és adópolitika-migráció (`TaxSaveCodec.cs`)
- **14.9.1** Teljes `TaxPolicy`, sávok, havi mérleg-előzmények és aktív kötvények JSON mentése.
- **14.9.2** `Falu` előtti mentések tiszta inicializálása alapértelmezett sablonnal Falu elérésekor.
- **14.9.3** Sérült vagy kézzel módosított adókulcsok biztonságos korlátozása betöltéskor.
- **14.9.4** Egyedi adó-sablon mentése és megosztása külön JSON fájlként (`user://tax_presets/`).
- **14.9.5** `ClassicFarm` mód teljes függetlenségének ellenőrzése (nulla adó-terhelés).
#### 14.10 Integrált gazdasági tesztek
- **14.10.1** `TAX_ECONOMY_PLAN.md` összes xUnit tesztjének futtatása a fő solutionben.
- **14.10.2** Napi adóugráltatás → bizalomcsökkenés integrációs teszt.
- **14.10.3** Többéves város-költségvetés egyensúly-szimuláció (HU, EU, USA sablonnal).
- **14.10.4** Mentés/betöltés teljes adópolitikával, kötvényekkel és havi előzményekkel.
- **14.10.5** Kiadási mérföldkő: **v2.0 Tanya → Falu → Város**.

### 15. Fázis — Multiplatform optimalizálás, Android mobil támogatás és kiadás
#### 15.1 Teljesítmény-profilozás (i3-4170 + FirePro W5100 + iGPU)
- **15.1.1** CPU-profilozás: GC-allokációk minimalizálása a játékciklusban (`struct`, pooling).
- **15.1.2** GPU-profilozás: draw-call csökkentés, `MultiMesh` és LOD finomhangolás.
- **15.1.3** HDD-barát betöltési idő optimalizálás és aszinkron jelenet-előkészítés.
- **15.1.4** Régi Intel/AMD/NVIDIA iGPU tesztelés OpenGL 3.3 fallbackkel.
- **15.1.5** Memória- és VRAM-plafon ellenőrzése hosszú játékmenetben.
#### 15.2 Android mobil támogatás
- **15.2.1** Érintőképernyős kamera-gesztusok (1 ujjas pásztázás, 2 ujjas zoom/forgatás).
- **15.2.2** Mobil-barát UI elrendezés (nagyobb gombok, biztonságos margók / notch).
- **15.2.3** Android `Mobile` Vulkan + `ETC2/ASTC` textúra export-sablon konfigurálása.
- **15.2.4** Akkumulátor-kímélő 30/60 FPS mód és háttérbe rakás (`NotificationApplicationPaused`) kezelése.
- **15.2.5** APK / AAB teszt-build és ellenőrzés Android eszközön/emulátoron.
#### 15.3 Multiplatform export pipeline (Linux / Windows / macOS / Android)
- **15.3.1** `export_presets.cfg` beállítása: Linux x86_64, Windows x86_64, macOS universal, Android.
- **15.3.2** Self-contained .NET 8 csomagolás (játékosnak ne kelljen .NET-et telepíteni).
- **15.3.3** Automatizált build/export script Arch Linuxról.
- **15.3.4** Alkalmazás-ikon, verzióinformáció és asztali `.desktop` fájl.
- **15.3.5** Tiszta, tömörített kiadási csomagok (`.tar.gz`, `.zip`, `.apk`).
#### 15.4 Jogi, licenc- és dokumentációs ellenőrzés
- **15.4.1** `LICENSE` (MIT + eredeti `Copyright (c) 2026 hariel1985` + saját Copyright) ellenőrzése minden csomagban.
- **15.4.2** Godot Engine és .NET harmadik féltől származó licencek (`THIRD_PARTY_NOTICES.txt`) mellékelése.
- **15.4.3** Védjegy-ellenőrzés minden szövegben, kódban és képernyőképen.
- **15.4.4** Felhasználói kézikönyv és `README.md` véglegesítése HU/EN nyelven.
- **15.4.5** Változásnapló (`CHANGELOG.md`) összeállítása.
#### 15.5 Mobil érintés-UX, haptika és hőmérséklet-kezelés (`MobileUx.cs`)
- **15.5.1** Hosszú érintés (long-press) tooltip-megjelenítéshez egér-hover helyett.
- **15.5.2** Finom haptikus visszajelzés (`Input.VibrateHandheld`) építésnél, aratásnál és hibánál (kikapcsolható).
- **15.5.3** Android `Back` gomb kezelése (modal bezárás → menü → kilépés megerősítés).
- **15.5.4** Automatikus render-skála csökkentés túlmelegedés / tartós FPS-esés esetén mobilon.
- **15.5.5** Fekvő (landscape) orientáció rögzítése és biztonságos bevágás (DisplayCutout) margók.
#### 15.6 Csomagméret-csökkentés és indítási idő optimalizálás (`BuildSlimming`)
- **15.6.1** Nem használt Godot modulok, teszt-jelenetek és fejlesztői eszközök kizárása a kiadási exportból.
- **15.6.2** `.NET` trimmelés / ReadyToRun (R2R) vizsgálata gyorsabb indulásért és kisebb méretért.
- **15.6.3** Textúra-tömörítés ellenőrzése platformonként (`BPTC` desktopon, `ASTC` Androidon).
- **15.6.4** Hideg indítási idő mérése (cél: < 5 mp HDD-n, < 3 mp SSD-n és Androidon).
- **15.6.5** Kiadási binárisok méret-ellenőrzése és tömörítési arány optimalizálása.
#### 15.7 Frissítés-kompatibilitás és mentés-biztonság kiadások között (`ReleaseSafety`)
- **15.7.1** Verziószám-kezelés (SemVer: `MAJOR.MINOR.PATCH`) beégetése a binárisba és a főképernyőre.
- **15.7.2** Kiadás előtti mentés-migrációs teszt korábbi verziók mentésfájljaival.
- **15.7.3** Hordozható (portable) mód támogatása (`portable.flag` mellett a játék mappájába ment).
- **15.7.4** Offline működés 100%-os garantálása (nincs telemetria, nincs kötelező internetkapcsolat).
- **15.7.5** Hiba-jelentő csomag (napló + rendszerinfó + mentés) összegyűjtése egy gombra.
#### 15.8 Cross-platform kompatibilitási mátrix teszt (`PlatformMatrix`)
- **15.8.1** Arch Linux (X11 + Wayland, Vulkan + OpenGL 3.3, FirePro W5100) teljes teszt.
- **15.8.2** Windows 10/11 (Vulkan + OpenGL 3.3, NVIDIA/AMD/Intel GPU) teljes teszt.
- **15.8.3** macOS (Metal/MoltenVK vagy OpenGL) alap export és futtatási ellenőrzés.
- **15.8.4** Android (Vulkan + OpenGL ES 3.0 fallback) érintőképernyős teszt.
- **15.8.5** Mentésfájlok és megosztási kódok platformok közötti átjárhatóságának ellenőrzése.
#### 15.9 Kiadási csomagolás, integritás és közösségi anyagok (`ReleasePackaging`)
- **15.9.1** `SHA256SUMS.txt` ellenőrző összegek generálása minden kiadási archívumhoz.
- **15.9.2** Reprodukálható build-lépések dokumentálása (`Docs/godot/BUILD.md`).
- **15.9.3** Képernyőképek és rövid bemutató GIF/videó készítése a Fotó móddal (HU és EN).
- **15.9.4** GitHub Release jegyzetek (kiadási újdonságok, rendszerkövetelmények, ismert korlátok).
- **15.9.5** Nyílt forráskódú közreműködői útmutató (`CONTRIBUTING.md`) és hibajelentő sablonok.
#### 15.10 Végső QA és nyilvános kiadás
- **15.10.1** Összes automatizált teszt (`dotnet test` + `npm test`) 100%-os sikeres futása.
- **15.10.2** Teljes végigjátszás-teszt mindkét módban (`ClassicFarm` és `CityStrategy`).
- **15.10.3** Tiszta telepítés teszt Linuxon, Windowson és Androidon.
- **15.10.4** GitHub Release létrehozása a binárisokkal és ellenőrző összegekkel (SHA256).
- **15.10.5** Kiadás utáni hibajelentés-gyűjtés és következő frissítési ciklus előkészítése.
