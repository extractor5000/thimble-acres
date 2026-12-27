# Thimble Acres · Tenyérnyi Tanya — Godot 4 C# Átemelési és Bővítési Terv (NextGen)

## Cél

A [reference/](../reference) mappában lévő teljes webes Three.js + makett-látvány játék fokozatos, tesztelhető átemelése a natív, multiplatform (**Windows / Linux / macOS + később Android**) [godot/](../godot) C# (.NET 8) **NextGen** projektbe, valamint egy bővíthető alaprendszer kialakítása az **új, natív funkciók** és a **Tanya → Falu → Város** fejlődési ív számára — 100%-ban szabad, díj- és korlátmentes **MIT licenc** alatt.

---

## Rögzített döntések

> [!IMPORTANT]
> - **Kétvágányú fejlesztés (Web PR vs. NextGen):**
>   - **`makett-latvany` branch:** Tiszta upstream tükör (`hariel1985/thimble-acres:makett-latvany`), GitHub *Sync fork*-kal folyamatosan, fast-forwarddal frissítve.
>   - **1. vágány — Web (`pr/*` branchek):** **Kizárólag az eredeti alapkoncepció mentén** fejlesztjük és tesszük jobbá az eredeti webes farmjátékot (vanilla JS + Three.js, magyar azonosítók, városépítő/adórendszer nélkül). Frissítéskor **`git rebase origin/makett-latvany`**-nyal tartjuk naprakészen, hogy tiszta PR-ként visszaadhatók legyenek.
>   - **2. vágány — NextGen (`Linux/Windows` branch):** A natív **Godot 4 (.NET / C#)** NextGen kiadás (Windows / Linux / macOS, később **Android**) és a **Tanya → Falu → Város** stratégiai / városépítő játék (adózással, közművekkel, gazdasági modullal). A `reference/` mappát `git merge origin/makett-latvany`-nyal szinkronizáljuk.
> - **Renderelő és hardver-kompatibilitás (NextGen):**
>   - **Godot 4 `Mobile` (Vulkan) renderer + automatikus `OpenGL 3.3` fallback** (`rendering_device/fallback_to_opengl3=true`).
>   - **Fejlesztői gépre hangolva (Arch Linux, i3-4170, 12 GB DDR3, HDD, AMD FirePro W5100 4 GB + Antigravity IDE):** gyors shader-fordítás és stabil 60 FPS (`Mobile` Vulkan `amdgpu`+RADV driverrel, vagy OpenGL 3.3 fallbackkel).
>   - **Széles GPU-támogatás:** Régi és modern **NVIDIA / Intel / AMD** diszkrét GPU-k és **iGPU**-k, valamint **Android** mobilok (`S3TC/BPTC` + `ETC2/ASTC` textúra-tömörítés, 2x MSAA, 2048-as lágy PSSM 2-Splits árnyékok, ACES tonemapping, finom Glow és légköri köd).
> - **Könnyű elválaszthatóság:** A városépítő és adózási kód külön `godot/src/City/` névtérbe kerül (`godot/src/Sim/` nem függhet tőle). A `GameMode` (`ClassicFarm` vs `CityStrategy`) kapcsolóval az alap farmjáték önállóan is játszható marad.
> - **Felület (UI) átemelése:** Egyelőre **az eredeti webes projekt felülete** (`reference/index.html`, `css/style.css`, `js/ui.js`) kerül átemelésre 1:1 elrendezéssel, stílusvilággal és kezelési logikával; minden későbbi bővítés (pl. városépítő, adópanel) is ehhez a vizuális nyelvhez illeszkedik.
> - **Licenc, Copyright és védjegy:** 100% szabad **MIT licenc** (Godot 4 MIT + eredeti `Copyright (c) 2026 hariel1985` megőrzése; saját bővítésekre saját Copyright sor). Más védjegye (pl. *„SimCity”*) nem használható.
> - **Hang és zene:** 100%-ban **procedurális, valós idejű C# DSP szintézis** (`AudioStreamGenerator`).

---

## Rendszerarchitektúra

```mermaid
flowchart TD
    Ref["reference/js/* (Webes referencia + Node tesztek)"] -.->|Fokozatos átemelés| Sim
    subgraph GodotProj["godot/ (Godot 4.3+ .NET / C#)"]
        Sim["src/Sim/ (Tiszta C#, Godot-független)"]
        City["src/City/ (Városépítő + Adózás/Gazdaság)"]
        I18n["src/I18n/ (HU / EN szövegek)"]
        World["src/World/ + shaders/ (3D dioráma, makett, LOD, FX)"]
        Audio["src/Audio/ (DSP Hang + évszakos zene)"]
        Ui["src/Ui/ + scenes/ (HUD, panelek, minimap, fotó)"]
        Main["src/Main.cs (Játékciklus, állapot-összekötés)"]
    end
    Tests["godot/tests/ (xUnit — dotnet test)"] --> Sim
    Tests --> City
    Main --> Sim
    Main --> City
    Main --> I18n
    Main --> World
    Main --> Audio
    Main --> Ui
```

---

## Részletes 15 Fázisú Fejlesztési Terv (15 × 5 × 5)

### 1. Fázis — Fejlesztői környezet, kétvágányú Git és CI/Teszt alapok
#### 1.1 Kétvágányú Git és branch-munkafolyamat
- **1.1.1** `makett-latvany` upstream tükör karbantartása fast-forward szinkronnal.
- **1.1.2** `pr/*` webes branchek szabályainak rögzítése (csak alapkoncepció, rebase workflow).
- **1.1.3** `Linux/Windows` NextGen branch `reference/` szinkronizálási folyamatának rögzítése.
- **1.1.4** `.gitignore` finomhangolása (.NET `bin/`, `obj/`, `.godot/`, export mappák).
- **1.1.5** Commit-üzenet és verziózási konvenciók kialakítása.
#### 1.2 Antigravity IDE és .NET 8 munkakörnyezet
- **1.2.1** `ThimbleAcres.sln` és `ThimbleAcres.csproj` (`net8.0`, `Godot.NET.Sdk`) ellenőrzése.
- **1.2.2** `.vscode/tasks.json` frissítése (`dotnet build`, `dotnet test`, Godot indítás).
- **1.2.3** `.vscode/launch.json` konfigurálása Arch Linux + Windows debug profilokkal.
- **1.2.4** EditorConfig és C# kódformázási szabályok bevezetése.
- **1.2.5** Gyors build-ellenőrzés i3-4170 + HDD erőforrás-korlátok mellett.
#### 1.3 Automatizált C# teszt-infrastruktúra (`xUnit`)
- **1.3.1** `godot/tests/ThimbleAcres.Tests.csproj` létrehozása és solutionhöz adása.
- **1.3.2** Godot-független `Sim` projekt-hivatkozás beállítása.
- **1.3.3** Determinisztikus RNG (`SeededRandom`) teszt-segédosztály megírása.
- **1.3.4** Webes `reference/test/*.mjs` és C# `dotnet test` párhuzamos futtató script.
- **1.3.5** Alap smoke-tesztek írása a `GameState` és `GameMode` osztályokra.
#### 1.4 Arch Linux GPU és Vulkan / OpenGL3 tesztkörnyezet
- **1.4.1** `project.godot` `mobile` (Vulkan) + `fallback_to_opengl3=true` véglegesítése.
- **1.4.2** FirePro W5100 `amdgpu` + Mesa RADV Vulkan profil dokumentálása.
- **1.4.3** OpenGL 3.3 fallback parancssori indítási profil (`--rendering-driver opengl3`) tesztelése.
- **1.4.4** Desktop (`S3TC/BPTC`) és Android (`ETC2/ASTC`) textúra-beállítások ellenőrzése.
- **1.4.5** Alap FPS és memória-mérő debug overlay előkészítése.
#### 1.5 Webes PR vágány alap-javításai (referencia karbantartás)
- **1.5.1** `PR` branch `UI` globális `pointerup`/`pointercancel` listener szivárgásának javítása.
- **1.5.2** `PR` branch `webglcontextlost` / `webglcontextrestored` kezelő hozzáadása.
- **1.5.3** `PR` branch `build()` VRAM geometria/textúra `dispose()` takarításának javítása.
- **1.5.4** `PR` branch `loadCode()` modern `TextDecoder` alapú Base64 dekódolásra cserélése.
- **1.5.5** Webes `npm test` 100%-os zöld állapotának visszaigazolása minden PR előtt.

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
#### 2.5 Fázis 2 unit tesztek és paritás-ellenőrzés
- **2.5.1** `GameData` integritás-tesztek (árak, receptek, hivatkozások).
- **2.5.2** `FarmMap` seed-determinizmus teszt (azonos seed → azonos térkép).
- **2.5.3** Híd- és vízszint-ellenőrzés mind az 5 tájtípusra.
- **2.5.4** Parcella-ütközés és talaj-állapot tesztek.
- **2.5.5** Összevetés a `reference/test/megosztas.test.mjs` térkép-kimeneteivel.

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
#### 3.5 5-stratégiás szimulációs egyensúly-teszt (`SimTests.cs`)
- **3.5.1** „Semmittevő” stratégia teszt (biztos csőd ellenőrzése).
- **3.5.2** „Búzás” alap-stratégia többéves nyereségesség-tesztje.
- **3.5.3** „Paprikás öntözés nélkül” és „Napraforgós” stratégiák tesztje.
- **3.5.4** „Bővítő” stratégia (új tábla, rendelések, gépek) tesztje.
- **3.5.5** Gazdasági invariánsok (`gazdasag.test.mjs` C# megfelelője) ellenőrzése.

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
#### 4.5 Mentés és i18n automatizált tesztek
- **4.5.1** HU/EN kulcs-paritás teszt (minden kulcs létezik mindkét nyelven).
- **4.5.2** Round-trip mentés/betöltés teszt (állapot 100%-ban azonos marad).
- **4.5.3** Webes `regi-mentes.json` betöltési és migrációs teszt.
- **4.5.4** Sérült JSON / érvénytelen kód hibatűrési teszt.
- **4.5.5** Napi kihívás determinisztikus seed teszt.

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
#### 5.5 Fázis 5 vizuális és teljesítmény-ellenőrzés
- **5.5.1** 60 FPS mérés Arch Linuxon (FirePro W5100, `Mobile` Vulkan módban).
- **5.5.2** OpenGL 3.3 fallback vizuális és FPS ellenőrzés (`--rendering-driver opengl3`).
- **5.5.3** Napszak- és évszak-átmenetek simaságának ellenőrzése.
- **5.5.4** Árnyék-akne és bias finomhangolása közelről és távolról.
- **5.5.5** VRAM-használat ellenőrzése (cél: < 512 MB az alap diorámánál).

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
#### 6.5 Holtsávos LOD-rendszer (`LodController.cs`)
- **6.5.1** 3 részletességi szint (közeli / közepes / távoli) a kameratávolság alapján.
- **6.5.2** Holtsáv (hiszterézis) a villogó LOD-ugrálás elkerülésére.
- **6.5.3** Távoli épületek egyszerűsített, azonos sziluettű generálása.
- **6.5.4** Pontmintás (dither) áttűnés LOD-váltáskor.
- **6.5.5** CPU-kímélő, szétosztott (staggered) LOD-frissítés i3-4170-re.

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
#### 8.5 Fázis 8 integrációs teszt
- **8.5.1** Mind a 4 kameramód közötti hibamentes váltás tesztelése.
- **8.5.2** Séta mód + gépvezetés + kiszállás teljes folyamat ellenőrzése.
- **8.5.3** Róka-esemény időlassítás és kutya-reakció ellenőrzése.
- **8.5.4** Fotó mód PNG export ellenőrzése Linux/Windows útvonalakon.
- **8.5.5** CPU-terhelés mérése teljes élővilággal i3-4170-en.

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
#### 9.5 Hangrendszer tesztelése
- **9.5.1** `zene.test.mjs` C# megfelelője (hangjegyek, skálák, ütemek ellenőrzése).
- **9.5.2** Buffer-underrun (akadozás) mérés i3-4170-en 60 FPS mellett.
- **9.5.3** Némítás és hangerő-mentés ellenőrzése újraindítás után.
- **9.5.4** Linux (PipeWire/PulseAudio) és Windows (WASAPI) hangkimenet teszt.
- **9.5.5** Több egyidejű effekt keverésének (clipping-mentes) ellenőrzése.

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
#### 10.5 UI használhatósági és skálázási teszt
- **10.5.1** 1280×720, 1920×1080 és 4K felbontású UI skálázás ellenőrzése.
- **10.5.2** Dinamikus HU/EN nyelvváltás ellenőrzése nyitott panelekkel (ne csússzon szét szöveg).
- **10.5.3** Billentyűparancsok (`Space`, `1-4`, `Esc`, `WASD`, `F/G/R`) működése.
- **10.5.4** Modal ablakok (`Dialog`) fókusz-kezelése és `Esc` bezárás.
- **10.5.5** Akadálymentesítés: olvasható kontraszt és `prefers-reduced-motion` opció.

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
#### 11.5 Klasszikus mód (`ClassicFarm`) véglegesítése
- **11.5.1** Teljes paritás-ellenőrzés a webes verzióval (`ClassicFarm` módban).
- **11.5.2** `ClassicFarm` önálló játszhatóságának ellenőrzése `City/` modul nélkül.
- **11.5.3** Hosszú (10+ játékéves) stabilitási és memóriaszivárgás-teszt.
- **11.5.4** Export-teszt Arch Linuxon és Windowson.
- **11.5.5** Kiadási mérföldkő: **v1.0 ClassicFarm NextGen**.

### 12. Fázis — Tanya → Falu átmenet, közművek (áram, víz) és chunk-bővítés (`City`)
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
#### 12.5 Falu mérföldkő tesztelése
- **12.5.1** Tanya → Falu átmenet teljes szimulációs tesztje (`CityTests.cs`).
- **12.5.2** Áram- és vízhálózat gráf-tesztek (szakadás, túlterhelés).
- **12.5.3** Chunk-bővítés memória- és FPS-mérése W5100-on.
- **12.5.4** Overlay nézetek olvashatóságának ellenőrzése.
- **12.5.5** `ClassicFarm` mód érintetlenségének visszaigazolása.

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
#### 13.5 Városépítő fázis tesztelése
- **13.5.1** Zónázás és organikus növekedés unit tesztjei.
- **13.5.2** Úthálózat és forgalom teljesítmény-tesztje nagy térképen.
- **13.5.3** Közszolgáltatás-lefedettség és költség-egyensúly ellenőrzése.
- **13.5.4** Farm + Város ellátási lánc (termelés → városi fogyasztás) teszt.
- **13.5.5** 60 FPS tartása kisváros/város méretnél is W5100-on.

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
#### 14.5 Integrált gazdasági tesztek
- **14.5.1** `TAX_ECONOMY_PLAN.md` összes xUnit tesztjének futtatása a fő solutionben.
- **14.5.2** Napi adóugráltatás → bizalomcsökkenés integrációs teszt.
- **14.5.3** Többéves város-költségvetés egyensúly-szimuláció (HU, EU, USA sablonnal).
- **14.5.4** Mentés/betöltés teljes adópolitikával és havi előzményekkel.
- **14.5.5** Kiadási mérföldkő: **v2.0 Tanya → Falu → Város**.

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
#### 15.5 Végső QA és nyilvános kiadás
- **15.5.1** Összes automatizált teszt (`dotnet test` + `npm test`) 100%-os sikeres futása.
- **15.5.2** Teljes végigjátszás-teszt mindkét módban (`ClassicFarm` és `CityStrategy`).
- **15.5.3** Tiszta telepítés teszt Linuxon, Windowson és Androidon.
- **15.5.4** GitHub Release létrehozása a binárisokkal és ellenőrző összegekkel (SHA256).
- **15.5.5** Kiadás utáni hibajelentés-gyűjtés és következő frissítési ciklus előkészítése.
