# Thimble Acres · Tenyérnyi Tanya — Godot 4 C# Átemelési és Bővítési Terv

## Cél

A [reference/](../reference) mappában lévő teljes webes Three.js + makett-látvány játék fokozatos, tesztelhető átemelése a natív, multiplatform (**Windows / Linux / macOS**) [godot/](../godot) C# (.NET 8) projektbe, valamint egy bővíthető alaprendszer kialakítása az **új, natív funkciók** számára.

---

## Felhasználói visszajelzés szükséges

> [!IMPORTANT]
> A kivitelezés megkezdése előtt kérlek nézd át a fázisokat és a lenti nyitott kérdéseket. A terv jóváhagyása után fázisonként, futtatható mérföldkövekkel haladunk.

## Rögzített döntések

> [!IMPORTANT]
> - **Folyamatosan frissülő referencia (`makett-latvany`):** A `makett-latvany` branch folyamatosan frissül. A `Linux/Windows` branch `reference/` mappáját rendszeresen szinkronizáljuk a `makett-latvany` branchről (`git merge origin/makett-latvany`), és az újításokat fokozatosan átemeljük a `godot/` C# projektbe.
> - **Branch-szerepkörök és Git munkafolyamat:**
>   - **`makett-latvany` branch:** Tiszta upstream tükör (`hariel1985/thimble-acres:makett-latvany`), GitHub *Sync fork*-kal folyamatosan, fast-forwarddal frissítve.
>   - **`pr/*` branchek (pl. `pr/...`):** Az eredeti webes farmjáték koncepciójába illő javítások és fejlesztések (vanilla JS + Three.js, magyar azonosítók). Frissítéskor **`git rebase origin/makett-latvany`**-nyal tartjuk naprakészen, hogy tiszta PR-ként visszaadhatók legyenek.
>   - **`Linux/Windows` branch:** Itt készül a natív **Godot 4 (.NET / C#)** verzió és a **Tanya → Falu → Város** stratégiai / városépítő játék (adózással, közművekkel, gazdasági modullal). A `reference/` mappát `git merge origin/makett-latvany`-nyal szinkronizáljuk.
> - **Hosszú távú irány (Tanya → Falu → Város):** Az alap farm-dioráma átemelése után a játékot fokozatosan városépítővé bővítjük. Amint kiépül az első **áram ÉS víz** közmű, egyből elindul a **Falu** kialakulása (és megnyílik a teljes adó- és költségvetési panel).
> - **Könnyű elválaszthatóság (Alap asztali verzió vs. Város stratégia):** A városépítő és adózási kód teljes egészében külön `godot/src/City/` névtérbe/mappába kerül (az alap `godot/src/Sim/` nem függhet tőle). A `GameMode` (`ClassicFarm` vs `CityStrategy`) kapcsolóval az alap farmjáték asztali verziója bármikor önállóan is játszható vagy külön exportálható marad.
> - **Fázis 7 új funkciók prioritása:** (1) Több mentési hely + automatikus mentés (`user://saves/`), (2) Natív grafikai/rendszerbeállítások (felbontás, VSync, MSAA, FPS-limit, teljes képernyő), (3) Kontroller + testreszabható billentyűkiosztás *(legalacsonyabb prioritás)*.
> - **Antigravity IDE integráció:** `.vscode/tasks.json` és `.vscode/launch.json` bekerült a repóba (`F5` build/run/debug).
> - **Licenc, Copyright és védjegy:** Az eredeti MIT licenc (`Copyright (c) 2026 hariel1985`) megőrzése kötelező az eredetiből származó részeknél; a saját új kódra és bővítésekre saját Copyright sor is felvehető mellette. A játék nevében/márkajelzésében nem szerepelhet más védjegye (pl. *„SimCity”*), csak saját név.
> - **Hang és zene:** 100%-ban **procedurális, valós idejű C# DSP szintézis** (`AudioStreamGenerator`), hűen az eredeti `reference/js/audio.js` és `music.js` működéséhez. Nincsenek előre renderelt hangfájlok és külső zenei licencelési igények.
> - **.NET és OS kompatibilitás:** `net8.0` (LTS) célkeretrendszer (újabb Arch Linux .NET SDK-kkal is fordul), self-contained Godot 4 .NET exporttal **Windows 10, Windows 11, Linux és macOS** támogatáshoz.

---

## Rendszerarchitektúra

```mermaid
flowchart TD
    Ref["reference/js/* (Webes referencia + Node tesztek)"] -.->|Fokozatos átemelés| Sim
    subgraph GodotProj["godot/ (Godot 4.3+ .NET / C#)"]
        Sim["src/Sim/ (Tiszta C#, Godot-független)"]
        I18n["src/I18n/ (HU / EN szövegek)"]
        World["src/World/ + shaders/ (3D dioráma, makett, LOD, FX)"]
        Audio["src/Audio/ (Hang + évszakos zene)"]
        Ui["src/Ui/ + scenes/ (HUD, panelek, minimap, fotó)"]
        Main["src/Main.cs (Játékciklus, állapot-összekötés)"]
    end
    Tests["godot/tests/ (xUnit — dotnet test)"] --> Sim
    Main --> Sim
    Main --> I18n
    Main --> World
    Main --> Audio
    Main --> Ui
```

---

## Javasolt változtatások (Fázisok)

### Fázis 0 — Fejlesztői környezet és teszt-infrastruktúra
Cél: Egygombos build/run Antigravity IDE-ből és automatizált C# unit teszt projekt.

#### [NEW] `.vscode/tasks.json` és `.vscode/launch.json`
- `dotnet build godot/ThimbleAcres.sln` és `godot-mono --rendering-driver opengl3 --path godot` feladatok (Linux + Windows profil).

#### [NEW] `godot/tests/ThimbleAcres.Tests.csproj`
- xUnit tesztprojekt, amely közvetlenül teszteli a `godot/src/Sim/` és `godot/src/I18n/` névtereket (tükrözve a `reference/test/*.mjs` teszteket).

---

### Fázis 1 — Tiszta C# szimulációs mag (`reference/js/{data,map,fleet,sim,share}.js`)
Cél: A teljes játéklogika 1:1-ben, Godot-függőségek nélkül, tesztekkel igazolva.

#### [NEW] `godot/src/Sim/GameData.cs`
- A [data.js](../reference/js/data.js) összes konstansa: `Crops`, `Products`, `Crafts`, `Buildings`, `Machines`, `Cost`, `Soil`, `Diff`, `Weather`, `Pieces`, `Folk`, `Fair`, `Goals`.

#### [NEW] `godot/src/Sim/FarmMap.cs`
- A [map.js](../reference/js/map.js) determinisztikus 28×28-as térképgenerátora (5 tájtípus, folyó, híd, dombok, utak).

#### [NEW] `godot/src/Sim/Fleet.cs`
- A [fleet.js](../reference/js/fleet.js) géppark, útvonaltervezés, üzemanyag, kopás, lerobbanás, fejlesztések.

#### [NEW] `godot/src/Sim/FarmSim.cs`
- A [sim.js](../reference/js/sim.js) teljes napi/évszakos szimulációja (gazdaság, piac telítődés, időjárás, állatok, feldolgozás, szomszédok, vásár, fejezetek, mentés/betöltés).

#### [NEW] `godot/src/Sim/SaveCodec.cs`
- A [share.js](../reference/js/share.js) mentés-validálása, napi kihívás (`DailyOpt`), megosztási kód (kompatibilis mentésformátum JSON + GZip/Base64).

---

### Fázis 2 — Lokalizáció (`reference/js/i18n.js`, `lang/{hu,en}.js`)
Cél: Teljes magyar és angol szövegkészlet, dinamikus nyelvváltás.

#### [MODIFY] [Locale.cs](../godot/src/I18n/Locale.cs)
#### [NEW] `godot/src/I18n/StringsHu.cs` és `godot/src/I18n/StringsEn.cs`
- Teljes szöveg-paritás teszttel ellenőrizve (`i18n.test.mjs` C# megfelelője).

---

### Fázis 3 — 3D dioráma, makett-modellek és kamera (`world.js`, `plots.js`, `models.js`, `kit.js`, `makett/*`, `camera.js`)
Cél: A látványos fa-talapzatos makett-világ procedurális felépítése Godot 4 `GL Compatibility` renderelőre optimalizálva.

#### [NEW] `godot/src/World/DioramaWorld.cs`
- A [world.js](../reference/js/world.js) terep, fa talapzat, víz/tó, égbolt, évszakos fények, hó/eső.

#### [NEW] `godot/src/World/MakettBuilder.cs` és `godot/src/World/LodController.cs`
- A `reference/js/makett/*` (12 modul: `craft`, `houses`, `crops`, `fields`, `figures`, `beasts`, `flora`, `machines`, `pool`, `turf`, `sculpt`, `lod`) átültetése `SurfaceTool` / `ArrayMesh` / `MultiMeshInstance3D` alapokra, holtsávos LOD-váltással.

#### [NEW] `godot/src/World/CameraRig.cs`
- A [camera.js](../reference/js/camera.js) 4 kameramódja: szabad, gépkövető, filmes, séta mód (WASD + egér).

#### [NEW] `godot/shaders/` (`water.gdshader`, `sky.gdshader`, `dither_lod.gdshader`, `foliage.gdshader`)
- A Three.js egyedi GLSL shaderek és `onBeforeCompile` effektek átírása Godot shading nyelvre (OpenGL 3.3 kompatibilis).

---

### Fázis 4 — Élővilág, effektek és fotó mód (`life.js`, `folk.js`, `wild.js`, `fx.js`, `post.js`, `photo.js`)
Cél: Mozgó állatok, szomszédok, madarak/pillangók/szentjánosbogarak, aratási/időjárási effektek, fotó mód.

#### [NEW] `godot/src/World/LifeSystem.cs`, `FolkSystem.cs`, `WildSystem.cs`, `FxSystem.cs`
#### [NEW] `godot/src/Ui/PhotoMode.cs`
- Képmentés közvetlenül `user://photos/` mappába (`GetViewport().GetTexture().GetImage().SavePng(...)`).

---

### Fázis 5 — Automata hang- és zeneszintézis (`audio.js`, `music.js`)
Cél: 100%-ban procedurális, az eredetihez hű hanghatás- és évszakos zenerendszer C# DSP szintetizátorral (`AudioStreamGenerator`: oszcillátorok, biquad szűrők, delay/echo, envelope-ok), előre renderelt hangfájlok nélkül.

#### [NEW] `godot/src/Audio/SynthEngine.cs`, `AudioManager.cs`, `MusicPlayer.cs`

---

### Fázis 6 — Felület (UI), HUD, minimap, első lépések (`ui.js`, `guide.js`, `minimap.js`, `thumbs.js`)
Cél: Letisztult, skálázható Godot `Control` alapú felhasználói felület, billentyűzet + egér + (opcionálisan) kontroller támogatással.

#### [NEW] `godot/scenes/Hud.tscn`, `godot/scenes/Panels.tscn`, `godot/src/Ui/HudController.cs`, `MinimapControl.cs`, `GuideOverlay.cs`
- A [Main.cs](../godot/src/Main.cs) összeköti a szimulációt, a 3D világot, a hangot és az UI-t.

---

### Fázis 7 — Új, natív funkciók (Multiplatform extrák)
Az alapjáték átemelése után (vagy azzal párhuzamosan) ezeket az új funkciókat érdemes beépíteni a natív verzióba:

1. **Több mentési hely (Save Slots) & Automatikus mentés:**
   - `user://saves/slot_1.json` .. `slot_N.json` + kilépéskori automatikus mentés (`NotificationWMCloseRequest`).
   - Kompatibilis import a webes mentéskódokkal (`SaveCodec`).
2. **Natív grafikai és rendszerbeállítások (`user://settings.cfg`):**
   - Ablakmód (Ablakos / Keret nélküli / Teljes képernyő), felbontás, VSync, FPS-korlát, MSAA, árnyékminőség, render-skála (gyengébb GPU-kra optimalizálva).
3. **Kontroller (Gamepad) és testreszabható billentyűkiosztás:**
   - Godot `InputMap` alapú vezérlés minden platformon.
4. **Adatvezérelt bővíthetőség (Mod-barát alapok):**
   - Növények, gépek, épületek paramétereinek opcionális külső JSON betöltése, hogy új tartalmak kód-újrafordítás nélkül is hozzáadhatók legyenek.
5. **Multiplatform export pipeline:**
   - Linux (`x86_64`), Windows (`x86_64`), macOS (`universal`) export sablonok és automatizálható build script.

---

### Fázis 8 — Játékkoncepció és hosszú távú bővítés: Tanya → Falu → Város (munkacím: *Farm SimVáros*)
A játék organikus fejlődési ívet követ: **először egy önellátó tanyát/farmot** kell felépíteni, majd ebből nő ki fokozatosan a **falu**, végül a **város**.

1. **Kezdeti korszak (Közművek és áram nélküli indulás):**
   - Eleinte **nincs áram, nincs vezetékes víz, nincs aszfaltút**: kézi munka, kút/szélkút, állati/alap gépi erő, egyszerű földutak.
   - A farm termelése és bevétele teremti meg az alapot az első infrastrukturális beruházásokhoz.
   - **Falu kiváltása:** Amint kiépülnek az első közművek, **egyből elindul a Falu kialakulása** (és megnyílik a teljes önkormányzati adó- és költségvetési panel).
2. **Átmenet faluból városba (Bővíthető térkép és zónázás):**
   - A 28×28-as tanyarácstól elszakadó, fokozatosan megnyitható/bővíthető térkép (chunk-rendszer).
   - Lakó-, mezőgazdasági/ipari és kereskedelmi zónák kijelölése és organikus beépülése.
3. **Közművek és infrastruktúra feloldása:**
   - Első áramtermelés (pl. szélkerék / aggregátor / erőmű), villanyvezeték-hálózat, vízmű és vízhálózat, szennyvíz/hulladékkezelés + lefedettségi térképek (overlay nézetek).
   - Fejlett úthálózat (földút → aszfaltút → főút), forgalomszimuláció.
4. **Lakosság, közszolgáltatások és költségvetés:**
   - Lakossági elégedettség, igények (iskola, rendelő, tűzoltóság, parkok), adókulcsok és települési költségvetés.

---

## Ellenőrzési terv

### Automatizált tesztek
- Webes referencia tesztek (változatlanság ellenőrzése):
  ```bash
  npm --prefix reference test
  ```
- Natív C# szimulációs és i18n tesztek (Fázis 1-től kezdve):
  ```bash
  dotnet test godot/ThimbleAcres.sln
  ```
  *(Ugyanazokat a gazdasági, térkép-, mentés-, és 5-stratégiás szimulációs ellenőrzéseket futtatja, mint a `reference/test/*.mjs`.)*

### Manuális ellenőrzés
- **Arch Linux (i3-4170 + AMD FirePro W5100):**
  ```bash
  godot-mono --rendering-driver opengl3 --path godot
  ```
  - 60 FPS célzás / stabil képfrissítés ellenőrzése `GL Compatibility` módban.
  - Minden fázis végén: ablakátméretezés, nyelvváltás (HU/EN), mentés/betöltés (`user://`), fotó mentés, hang és kameramódok kipróbálása.
- **Windows / macOS:** Exportált bináris indítása, `user://` mentési útvonalak és billentyűzet/egér működésének ellenőrzése.
