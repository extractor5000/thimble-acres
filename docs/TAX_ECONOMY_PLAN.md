# Adózási és Gazdasági Modul Terv — Unity 6 (URP) Kiadás (HU / EU / USA + Többkulcsos Adózás)

> **Előfeltétel:** Ez a terv a [UNITY_MIGRATION_PLAN.md](UNITY_MIGRATION_PLAN.md) (Godot 4 → Unity 6 URP migrációs terv) **utánra** igazított, Unity 6-ra szabott gazdasági és adózási terv. A 0. fázis a Unity-specifikus integrációs alapokat, az 1. fázis pedig a `core/ThimbleAcres.City/Economy/` (`netstandard2.1;net8.0`) architektúrát rögzíti.

## Cél

A Unity 6 alapjáték átemelése után, a **Tanya → Falu → Város** fejlődési ívhez illeszkedve egy tiszta, motorfüggetlen C# (`netstandard2.1;net8.0`) **Adózási és Gazdasági modul** (`core/ThimbleAcres.City/Economy/`) és a hozzá tartozó, 100%-ban kódból épített Unity UI Toolkit felület (`unity/Assets/Scripts/Ui/EconomyPanel.cs`) kialakítása.

A játékos:
- Választhat **Magyarország (HU)**, **EU (Progresszív)** vagy **USA (Szövetségi + Helyi)** adórendszer-sablon közül (vagy teljesen egyedit építhet).
- **Akár napról napra** módosíthatja az adókulcsokat.
- Beállíthat **egykulcsos** vagy **többkulcsos (progresszív) adósávokat**, kedvezményes áfakulcsokat, helyi/ingatlanadókat és támogatásokat.
- Közvetlen **makrogazdasági visszacsatolást** lát (lakossági elégedettség, beköltözés/elvándorlás, befektetői bizalom, fogyasztás, infláció, költségvetési egyenleg).

---

## Rögzített döntések

> [!IMPORTANT]
> - **Elszámolási ritmus:** Az **adóinformációk és részletes kimutatások havonta** záródnak le, a **pénz viszont naponta érkezik be** a kasszába. Hónap közbeni (akár napi) adókulcs-módosításnál a napi bevétel **arányosan**, az adott napon érvényes kulcsok alapján számítódik.
> - **Fokozatos feloldás (Tanya → Falu):** A Tanya korszakban egyszerűsített őstermelői adómentesség van érvényben; a teljes önkormányzati adó- és költségvetési panel a **Falu** szint elérésével (első áram ÉS víz közmű) nyílik meg.
> - **Pénznem:** Az adósablonnal együtt vált a pénznem is (**HU → Ft**, **EU → €**, **USA → \$**).
> - **Adóváltoztatási sokk:** A túl gyakori napi adóugráltatás csökkenti a **Befektetői bizalom** indexet, ami fékezi az új vállalkozások és lakosok érkezését.
> - **Elkülönítés (`core/` vs `unity/`):** A teljes üzleti logika a `core/ThimbleAcres.City/Economy/` névtérben él (`using UnityEngine;` tilos), a `ClassicFarm` mód és a `core/ThimbleAcres.Sim/` teljesen független marad tőle.
> - **Felület (UI) egységessége:** A Unity **UI Toolkit** alapú `EconomyPanel` 100%-ban kódból készül (külső grafikai assetek nélkül), illeszkedve az alap HUD vizuális nyelvéhez.

---

## Modul-architektúra

```mermaid
flowchart LR
    Preset["TaxPresets (HU / EU / USA / Custom)"] --> Policy["TaxPolicy (Sávok, ÁFA, TAO, Helyi adók)"]
    UI["unity/Assets/Scripts/Ui/EconomyPanel (UI Toolkit)"] -->|Napi módosítás| Policy
    Policy --> Engine["core/City/Economy/TaxEngine (netstandard2.1)"]
    Sim["core/Sim/FarmSim + CitySim"] --> Engine
    Engine --> Budget["BudgetManager (Bevételek, kiadások, kötvények)"]
    Engine --> Macro["EconomySim (Elégedettség, Laffer, bizalom, infláció)"]
    Macro --> Sim
```

---

## Adórendszer-sablonok (Presets)

| Jellemző | Magyarország (`HU`) | EU Progresszív (`EU`) | USA Modell (`USA`) |
| --- | --- | --- | --- |
| **Jövedelemadó (SZJA)** | Egykulcsos (alap: **15%**) | Többkulcsos (pl. **0% / 20% / 35% / 45%**) | Progresszív szövetségi (pl. **10% / 12% / 22% / 32%**) |
| **Forgalmi adó / ÁFA** | ÁFA **27%** + kedvezményes **5% / 18%** | ÁFA **20%** + kedvezményes **7%** | Helyi Sales Tax **0–10%** (ÁFA nincs) |
| **Vállalati adó (TAO)** | Alacsony (**9%**) | Közepes (**22%**) | Szövetségi + állami (**21%**) |
| **Helyi / Ingatlanadó** | HIPA (**0–2%**) + építményadó | Mérsékelt helyi + zöld adó | **Erős ingatlanadó (Property Tax)** — fő városi bevétel |
| **Pénznem** | **Ft** | **€** | **\$** |

---

## Részletes 16 Fázisú Fejlesztési Terv (0–15. Fázis, 10 × 5 bontásban)

### 0. Fázis — Unity 6 (`6000.7.1f1`) Integrációs Alapok az Adó- és Gazdasági Modulhoz
#### 0.1 `core/ThimbleAcres.City` multi-target és IL2CPP/AOT felkészítés
- **0.1.1** `core/ThimbleAcres.City/ThimbleAcres.City.csproj` átállítása `<TargetFrameworks>netstandard2.1;net8.0</TargetFrameworks>` módra.
- **0.1.2** `decimal`, `readonly record struct` (`TaxBracket`, `Money`) IL2CPP / AOT kompatibilitásának ellenőrzése (nincs dinamikus `Reflection.Emit`).
- **0.1.3** JSON szerializáció (`TaxPolicy`, `MonthlyTaxReport`) egységesítése a `Sim` magban választott `netstandard2.1`-kompatibilis JSON réteggel.
- **0.1.4** `ThimbleAcres.City.dll` automatikus beemelése `unity/Assets/Plugins/ThimbleAcres/` alá.
- **0.1.5** `link.xml` előkészítése IL2CPP code-stripping ellen a szerializált adó-DTO osztályokra.
#### 0.2 Unity `GameBootstrap` és életciklus-bekötés
- **0.2.1** `EconomyController` (vékony Unity adapter) bekötése a `GameBootstrap` inicializálási láncába.
- **0.2.2** `GameMode.ClassicFarm` vs `GameMode.CityStrategy` futásidejű kapcsoló bekötése (`NullEconomyService` esetén 0 overhead).
- **0.2.3** Napi (`OnDayChanged`) és havi (`OnMonthClosed`) szimulációs tick események bekötése a Unity főszálára.
- **0.2.4** `Application.persistentDataPath` alapú mentés és auditnapló-tárolás összekötése a `SaveManager`-rel.
- **0.2.5** Jelenetváltás és `OnDestroy` tiszta esemény-leiratkozás (memóriaszivárgás kizárása).
#### 0.3 Kód-alapú Unity UI Toolkit (`EconomyPanel`) váz
- **0.3.1** `unity/Assets/Scripts/Ui/EconomyPanel.cs` létrehozása külső grafikai assetek nélkül, tiszta C# `VisualElement` fával.
- **0.3.2** Közös `UiThemeBuilder` paletta és tipográfia újrahasznosítása (1:1 illeszkedés a fő HUD-hoz).
- **0.3.3** Adócsúszkák (`Slider`), sáv-szerkesztő sorok és sablon-választó gombok (`HU` / `EU` / `USA` / `Custom`) alap komponensei.
- **0.3.4** Kódból rajzolt grafikon-konténer (`VisualElement.generateVisualContent` / `Painter2D` Vector API) havi trendekhez és Laffer-görbéhez.
- **0.3.5** Reszponzív elrendezés Desktop (16:9 / 16:10) és mobil/tablet képarányokra.
#### 0.4 Adatkötés (Binding) és főszál-biztonság
- **0.4.1** Read-only `EconomyViewModel` pillanatkép a `core/` és a Unity UI réteg közé.
- **0.4.2** Debounce / piszkozat-kezelés csúszka-húzás közben (csak jóváhagyáskor vagy elengedéskor fut `ApplyPolicy`).
- **0.4.3** Allokációmentes string-formázás és csak változáskor történő UI-frissítés (dirty flag).
- **0.4.4** `MacroAlert` és `BudgetWarning` események bekötése Unity toast/értesítési sávra.
- **0.4.5** UI-hiba izoláció: hibás UI callback nem állíthatja le a `FarmSim` / `EconomySim` ciklust.
#### 0.5 Pénznem, lokalizáció és `CultureInfo` platform-biztonság
- **0.5.1** `HU (Ft)`, `EU (€)`, `USA ($)` pénznem-formázás tesztelése Windows, Linux, macOS, Android és WebGL `CultureInfo` eltérésekre.
- **0.5.2** `InvariantCulture`-alapú determinisztikus mentés + külön megjelenítési formázó (`ToDisplayString`).
- **0.5.3** `Locale` (HU / EN) adózási szótárkulcsok előkészítése élő nyelvváltással.
- **0.5.4** Rövidített nagy számok (`1,2M Ft`, `450k €`) egységes megjelenítése UI Toolkit labeleken.
- **0.5.5** Jobbra igazított táblázatos számformátum (monospace / tabular numerals) a költségvetési sorokhoz.
#### 0.6 Unity Profiler és teljesítmény-keretek
- **0.6.1** `ProfilerMarker` bekötése a napi adóbeszedésre (`Economy.DailyTick`) és havi zárásra (`Economy.MonthlyClose`).
- **0.6.2** Teljesítménycél rögzítése: napi gazdasági tick < 0,2 ms, 0 B GC allokáció normál napokon.
- **0.6.3** `DebugOverlay` bővítése gazdasági diagnosztikai sorral (napi bevétel, infláció, bizalom, tick idő).
- **0.6.4** 10 éves (3 600 napos) gyorsított stressz-teszt futtatása `DevSandbox.unity` alatt.
- **0.6.5** Memória-profilozás gyűrűs pufferekkel (`PolicyAuditLog`, havi előzmények).
#### 0.7 Hang- és vizuális visszacsatolás Unityben
- **0.7.1** Adóbeszedés, havi zárás és riasztások (`MacroAlert`) bekötése a procedurális `AudioManager` / `SynthEngine` SFX-ekhez.
- **0.7.2** Vizuális visszacsatolás a 3D diorámán (pl. növekedési/elvándorlási jelzők, ünnepi vagy figyelmeztető FX).
- **0.7.3** Színkódolt egyenleg-jelzők (zöld többlet, sárga figyelmeztetés, piros hiány) a HUD felső sávján.
- **0.7.4** Billentyűparancs (New Input System) az `EconomyPanel` gyors megnyitásához/bezárásához.
- **0.7.5** Fotó mód (`PhotoMode`) esetén az `EconomyPanel` automatikus elrejtése.
#### 0.8 Mentés, megosztókód és visszafelé kompatibilitás
- **0.8.1** `TaxPolicy` és `BudgetState` opcionális szekcióként való beágyazása a közös `SaveCodec` JSON-ba.
- **0.8.2** Régi (adómodul nélküli) Godot/Web mentések hibamentes betöltése alapértelmezett őstermelői állapottal.
- **0.8.3** Adó-sablon export/import (megosztókód) támogatása a vágólapra (`GUIUtility.systemCopyBuffer`).
- **0.8.4** Sérült gazdasági mentési blokk esetén biztonságos visszaállás alapértelmezett `HU` sablonra.
- **0.8.5** Mentés-verziószám és migrációs teszt hozzáadása a `SaveTests.cs`-hez.
#### 0.9 Fejlesztői sandbox és gyors tesztelhetőség
- **0.9.1** `DevSandbox.unity` gazdasági teszt-előbeállítás (azonnali Falu/Város szint, 100× sebesség).
- **0.9.2** `unity command script eval` diagnosztikai parancsok az adókulcsok és makromutatók élő kiolvasásához.
- **0.9.3** Determinisztikus seed-alapú 100 napos szimulációs snapshot összehasonlítás.
- **0.9.4** Lokális `dotnet test` futtatása Unity Editor megnyitása nélkül (< 3 mp).
- **0.9.5** Unity PlayMode füstteszt az `EconomyPanel` megnyitására és csúszka-módosításra.
#### 0.10 Fázis 0 minőségkapu és dokumentáció
- **0.10.1** `core/ThimbleAcres.City` 0 warning + 0 error `netstandard2.1` és `net8.0` targeten is.
- **0.10.2** Unity konzol 0 hiba (`unity command console status`) az integrált DLL-lel.
- **0.10.3** `ClassicFarm` regressziós ellenőrzés (semmilyen adó-UI vagy adólevonás nem jelenik meg).
- **0.10.4** Architektúra-teszt: `core/ThimbleAcres.City` nulla referenciát tartalmaz `UnityEngine`-re.
- **0.10.5** Fázis 0 lezáró commit a `Unity` ágon.

---

### 1. Fázis — Adómodell alapok, adattípusok és elkülönített `core/City/Economy` architektúra
#### 1.1 Névtér és modulhatárok
- **1.1.1** `core/ThimbleAcres.City/Economy/` könyvtár és `ThimbleAcres.City.Economy` névtér létrehozása.
- **1.1.2** Motorfüggetlenség rögzítése (`using UnityEngine;` és `using Godot;` tilos, tiszta `netstandard2.1;net8.0` C#).
- **1.1.3** Interfészek definiálása (`IEconomyDataProvider`, `ITaxSink`) a `CityModule` és `FarmSim` közötti tiszta kommunikációhoz.
- **1.1.4** `GameMode.ClassicFarm` esetén a gazdasági modul teljes kikapcsolhatóságának (Null Object pattern) biztosítása.
- **1.1.5** Összes pénzügyi számítás `decimal` (vagy determinisztikus fixpontos) pontosságának és kerekítési szabályának (`MidpointRounding.ToEven`) rögzítése.
#### 1.2 Alap adattípusok (`TaxModels.cs`)
- **1.2.1** `TaxSystemPreset` enum (`Hungary`, `EuProgressive`, `UsaFederalLocal`, `Custom`).
- **1.2.2** `CurrencyType` enum (`Huf`, `Eur`, `Usd`) és formázási metaadatok (szimbólum, tizedesjegyek, ezres elválasztó).
- **1.2.3** `TaxBracket` readonly record struct (`MinIncome`, `MaxIncome`, `RatePercent`) a progresszív sávokhoz.
- **1.2.4** `TaxPolicy` osztály az összes adókulcs, sáv, kedvezmény és metaadat tárolására.
- **1.2.5** `TaxLedgerEntry`, `DailyTaxBreakdown` és `MonthlyTaxReport` rekordok az elszámoláshoz.
#### 1.3 Validáció és korlátok (`TaxValidator.cs`)
- **1.3.1** Adókulcsok biztonságos tartományának (0%–85%) és adónemenkénti plafonjainak ellenőrzése.
- **1.3.2** Progresszív sávok folytonosságának, résmentességének és átfedés-mentességének validálása.
- **1.3.3** Automatikus sáv-rendezés növekvő jövedelemhatár szerint és üres sávlista elutasítása.
- **1.3.4** Negatív, `NaN`, `Infinity` és túlcsorduló értékek kiszűrése minden bemeneten.
- **1.3.5** Alapértelmezett fallback politika és részletes `ValidationResult` hibakód-lista sérült adat esetén.
#### 1.4 Események és naplózás (`EconomyEvents.cs`)
- **1.4.1** `PolicyChanged` esemény (melyik kulcs változott, előző/új érték, játéknap, indok).
- **1.4.2** `DailyTaxCollected` esemény a napi kasszába érkező bontott bevételről.
- **1.4.3** `MonthlyReportClosed` esemény a havi részletes kimutatáshoz.
- **1.4.4** `MacroAlert` esemény (pl. inflációs ugrás, bizalomvesztés, feketegazdaság, Laffer-túlterhelés).
- **1.4.5** `BudgetWarning` esemény (hiány, kötvény lejárat, csődközeli állapot, hitelminősítés-váltás).
#### 1.5 Pillanatkép-szerződések (`CityEconomySnapshot.cs`)
- **1.5.1** Olvasási (read-only) bemeneti struktúra definiálása a `CitySim` állapotáról (lakosság, foglalkoztatás, üzemek, forgalom).
- **1.5.2** Rétegenkénti bér-, ingatlanérték- és energia-szennyezés mezők beemelése a pillanatképbe.
- **1.5.3** Időbélyeg (`DayIndex`, `MonthIndex`, `Season`) csatolása minden pillanatképhez a determinizmusért.
- **1.5.4** Hiányzó vagy 0-ás települési adatok (Falu 1. napja) biztonságos alapértelmezése.
- **1.5.5** Pillanatkép-verziószám és gyors validációs segédfüggvény.
#### 1.6 Pénzösszeg és kerekítési típus (`Money.cs`)
- **1.6.1** `Money` readonly struct létrehozása `decimal` alapú belső tárolással és `CurrencyType` címkével.
- **1.6.2** Típusbiztos aritmetikai operátorok (`+`, `-`, `*`, `/`) eltérő pénznemek véletlen összeadásának tiltásával.
- **1.6.3** Kerekítési maradék-gyűjtő (`RoundingCarry`) a napi/havi elszámolás fillérpontos egyezéséhez.
- **1.6.4** Pénznem-függő formázó (`ToDisplayString(CultureInfo)`) rövidített (`1,2M Ft`) és teljes formátummal.
- **1.6.5** Null-safe összehasonlítás és `Money.Zero(currency)` gyári metódusok.
#### 1.7 Politika-előzmények és auditnapló (`PolicyAuditLog.cs`)
- **1.7.1** Gyűrűs puffer (ring buffer, max. 120 bejegyzés) minden adópolitikai változtatás tárolására.
- **1.7.2** Változás-diff generálása (pl. `ÁFA: 27% → 25%`, `SZJA 2. sáv: +3%`).
- **1.7.3** „Visszavonás az előző napira” (undo) támogatás a még nem alkalmazott piszkozatokra.
- **1.7.4** Audit-bejegyzések időrendi szűrése hónap és adónem szerint.
- **1.7.5** Diagnosztikai szöveges export hiba-reprodukcióhoz.
#### 1.8 Konfigurációs alapok és invariánsok (`EconomyConstants.cs`)
- **1.8.1** Összes numerikus korlát (max. sávszám = 6, max. adókulcs = 85%, hónap hossza = 30 nap) központosítása.
- **1.8.2** Determinisztikus véletlenszám-forrás (`IEconomyRng`) injektálása a külső konjunktúra-hullámokhoz.
- **1.8.3** Súlyösszeg-ellenőrző segédfüggvény (pl. elégedettségi súlyok összege pontosan 1.0).
- **1.8.4** `EconomyClock` absztrakció a játékidő és a gazdasági ciklusok szinkronizálásához.
- **1.8.5** Architektúra-ellenőrző szabály: a `core/City/Economy` nem hivatkozhat sem a `UnityEngine`, sem a `Ui` névtérre.
#### 1.9 Hibakezelés és védőkorlátok (`EconomyGuard.cs`)
- **1.9.1** Túlcsordulás elleni védelem (`checked` blokkok vagy `Clamp` korlátok) extrém hosszú futásoknál.
- **1.9.2** Hibás külső bemenet esetén automatikus szanálás és `MacroAlert` naplózás kivétel-összeomlás helyett.
- **1.9.3** Üres vagy sérült `TaxPolicy` helyreállítása az utolsó érvényes állapotból.
- **1.9.4** Eseménykezelők (subscribers) hibáinak elszigetelése, hogy UI-hiba ne állítsa meg a szimulációt.
- **1.9.5** Diagnosztikai önellenőrzés (`RunSelfCheck()`) debug buildekben.
#### 1.10 Alap xUnit tesztcsomag és architektúra-tesztek
- **1.10.1** `TaxModelsTests.cs` és `MoneyTests.cs` létrehozása a `core/ThimbleAcres.Tests/` projektben.
- **1.10.2** `TaxValidator` szélsőérték-tesztek (átfedő sávok, 0%, 100%, negatív, `NaN`, üres lista).
- **1.10.3** `TaxPolicy` mély másolás (deep clone), egyenlőség és audit-diff tesztje.
- **1.10.4** Esemény-elsütés sorrendjének és hibaelnyelésének ellenőrzése.
- **1.10.5** `ClassicFarm` függetlenségi és névtér-határ (reflection) teszt (nulla referencia `Sim/` és `UnityEngine` irányból).

### 2. Fázis — Ország-sablonok (HU / EU / USA) és pénznem-kezelés
#### 2.1 Magyarország (`HU`) sablon (`TaxPresets.cs`)
- **2.1.1** Egykulcsos SZJA alapérték (15%) és opcionális 2. sáv előkészítése.
- **2.1.2** ÁFA 27% + kedvezményes élelmiszer 5% + közepes 18% kulcsok.
- **2.1.3** Alacsony TAO (9%) és helyi iparűzési adó (HIPA 2%).
- **2.1.4** Mérsékelt építményadó (0,5%) és őstermelői kedvezmény.
- **2.1.5** `Ft` pénznem és magyar kerekítési szabályok (egész forintra kerekítés).
#### 2.2 EU Progresszív (`EU`) sablon
- **2.2.1** 4-kulcsos progresszív SZJA (0% / 20% / 35% / 45%) sávhatárokkal.
- **2.2.2** ÁFA 20% + kedvezményes élelmiszer 7% kulcs.
- **2.2.3** Közepes vállalati adó (TAO 22%) és helyi adó (1%).
- **2.2.4** Zöld adó (Green Tax) és megújuló energia támogatási alapérték.
- **2.2.5** `€` pénznem és két tizedesjegyes európai formázás.
#### 2.3 USA Modell (`USA`) sablon
- **2.3.1** Progresszív szövetségi jövedelemadó (10% / 12% / 22% / 32%).
- **2.3.2** ÁFA nélküli helyi Sales Tax (alap 7%, 0–10% tartomány).
- **2.3.3** Vállalati adó (21%) és erős helyi ingatlanadó (Property Tax 2,2%).
- **2.3.4** Vállalkozásbarát alacsony helyi iparűzési teher (0,2%).
- **2.3.5** `\$` pénznem és amerikai formázás (`$1,234.50`).
#### 2.4 Egyedi (`Custom`) mód és sablonváltás
- **2.4.1** Bármely sablon egyetlen kattintással történő betöltése.
- **2.4.2** Kulcs módosításakor automatikus `Custom` jelölés (eredeti alap-sablon megjegyzésével).
- **2.4.3** Pénznem-váltás kezelése sablonváltáskor (vizuális átváltási arány és konzisztens árak).
- **2.4.4** Sablon-előnézet számítása: várható havi bevétel és elégedettségi hatás.
- **2.4.5** Saját elmentett adósablonok tárolása (`user://tax_presets.json`).
#### 2.5 Pénznem-átváltás és nominális skálázás (`CurrencyConverter.cs`)
- **2.5.1** Rögzített játékbeli átváltási arányok definiálása (pl. `1 € = 400 Ft`, `1 $ = 360 Ft`) a reális számokhoz.
- **2.5.2** Sablonváltáskor a kassza, kötvények, sávhatárok és árak arányos átkonvertálása (nincs ingyen pénz-exploit).
- **2.5.3** Visszaváltási (round-trip) veszteség minimalizálása belső kanonikus alapegység (`BaseUnit`) használatával.
- **2.5.4** Kerekítési szabályok alkalmazása átváltás után (`Ft` egész, `€`/`\$` cent-pontos).
- **2.5.5** Játékos-értesítés az átváltott egyenlegről és sávhatárokról.
#### 2.6 Sablon-összehasonlító és tanácsadó mátrix (`PresetComparator.cs`)
- **2.6.1** A 3 gyári sablon szimulált összehasonlítása az aktuális települési pillanatképen.
- **2.6.2** Várható napi/havi bevétel, elégedettség, vállalkozói klíma és infláció előrejelzése sablononként.
- **2.6.3** Előnyök és hátrányok rövid kulcsszavas összefoglalása (lokalizálható kulcsokkal).
- **2.6.4** Ajánlott sablon kiemelése a település jelenlegi szerkezete (agrár vs. ipari) alapján.
- **2.6.5** Összehasonlító eredmény gyorsítótárazása, hogy a UI ne számolja újra minden képkockán.
#### 2.7 Sablonváltási sokk és átmeneti szabályok
- **2.7.1** Teljes sablonváltás (pl. HU → USA) mérsékelt, egyszeri átállási sokkja a volatilitási ablakban.
- **2.7.2** Első választás (Falu szint elérésekor) sokkmentes „kezdeti berendezkedés” státusza.
- **2.7.3** Hónap közbeni sablonváltáskor a havi jelentésben az átmeneti napok külön megjelölése.
- **2.7.4** Sablonváltási várakozási idő (cooldown) vagy figyelmeztetés, ha 30 napon belül többször vált a játékos.
- **2.7.5** Automatikus visszatérés az előző sablonhoz, ha a játékos a megerősítő ablakban „Mégse”-t nyom.
#### 2.8 Egyedi sablon-tár és megosztás (`CustomPresetStore.cs`)
- **2.8.1** Felhasználói sablonok elnevezése, leírása és létrehozási dátuma.
- **2.8.2** Maximum 20 egyedi sablon kezelése névütközés-ellenőrzéssel és felülírási megerősítéssel.
- **2.8.3** Sablon exportálása és importálása kompakt JSON-szövegként (vágólapra másolható).
- **2.8.4** Importált JSON szigorú validálása `TaxValidator`-ral (sérült vagy csaló értékek elutasítása).
- **2.8.5** Gyári sablonok védelme: felül nem írhatók, csak másolatként menthetők.
#### 2.9 Pénznem-lokalizáció és megjelenítési szabályok
- **2.9.1** Magyar (`125 000 Ft`), EU (`1 250,00 €`) és USA (`$1,250.00`) formázási sablonok.
- **2.9.2** Negatív egyenlegek egységes, jól olvasható jelölése (`-12 500 Ft`, `-$120.00`).
- **2.9.3** Kompakt formázás grafikon-tengelyekhez és HUD-hoz (`12,5k`, `1,4M`).
- **2.9.4** Nyelvváltás (HU/EN) függetlensége a választott pénznemtől (pl. angol UI + `Ft` is helyes).
- **2.9.5** Százalékok egységes 1 tizedesjegyes formázása (`15,0%` / `15.0%`).
#### 2.10 Sablon és pénznem tesztek
- **2.10.1** Mind a 3 gyári sablon validátor-ellenőrzése és elvárt kulcsértékek tesztje.
- **2.10.2** Pénznem-formázás tesztelése HU és EN nyelven (`Ft`, `€`, `\$`, kompakt és negatív értékek).
- **2.10.3** Sablonváltás és pénznem-átváltás round-trip (HU → EU → USA → HU) értékőrzési tesztje.
- **2.10.4** Custom módosítás, visszaállítás és egyedi sablon-tár (mentés/törlés/limit) tesztje.
- **2.10.5** Sérült JSON import elutasításának és `PresetComparator` pontosságának tesztje.

### 3. Fázis — Többkulcsos (progresszív) jövedelemadó (SZJA) motor
#### 3.1 Sávonkénti progresszív számítás (`IncomeTaxCalculator.cs`)
- **3.1.1** Marginális adózás: magasabb kulcs csak a sávhatár feletti részre vonatkozik.
- **3.1.2** Adómentes minimálbér-sáv (0%-os alsó sáv) támogatása.
- **3.1.3** Korlátlan felső sáv (`MaxIncome == null`) pontos kezelése.
- **3.1.4** Egykulcsos mód gyorsított ága (1 elemű sávlista).
- **3.1.5** Tényleges (effektív) adókulcs és marginális kulcs kiszámítása minden jövedelmi rétegre.
#### 3.2 Lakossági jövedelmi rétegek
- **3.2.1** 4 jövedelmi réteg modellezése (alacsony, közepes, magas, vállalkozó/vezető).
- **3.2.2** Rétegenkénti átlagbér összekapcsolása az oktatással, munkahelyekkel és inflációval.
- **3.2.3** Családi és szociális adókedvezmények (opcionális kapcsoló, sávonkénti levonás).
- **3.2.4** Őstermelői mentesség a Tanya korszakban és kisgazdasági értékhatár Falu szinten.
- **3.2.5** Napi SZJA-alap számítása a foglalkoztatottak száma és munkanap-arány alapján.
#### 3.3 Sáv-szerkesztő logika (`BracketEditorLogic.cs`)
- **3.3.1** Új adósáv hozzáadása (maximum 6 sáv az átláthatóságért) automatikus középpont-felezéssel.
- **3.3.2** Meglévő sáv törlése és szomszédos határok automatikus összezárása.
- **3.3.3** Sávhatár eltolása validációval (minimum sávszélesség betartása).
- **3.3.4** Gyors gombok: „Egykulcsosítás”, „Progresszív sablon”, „Sávok elosztása egyenletesen”.
- **3.3.5** Sávonkénti várható bevétel- és adófizető-megoszlás kiszámítása.
#### 3.4 Társadalmi hatások és egyenlőtlenség
- **3.4.1** Alsó sáv magas adója erősen rontja a szegényebb rétegek elégedettségét.
- **3.4.2** Felső sáv extrém adója fékezi a magas jövedelműek és szakemberek beköltözését.
- **3.4.3** Kiegyensúlyozott progresszív rendszer bónuszt ad a társadalmi stabilitásra.
- **3.4.4** Nettó jövedelem változásának átadása a fogyasztási modellnek.
- **3.4.5** Egyszerűsített nettó jövedelmi egyenlőtlenségi (Gini-közelítő) és adóék-mutató számítása.
#### 3.5 Jövedelemeloszlás és bérdinamika (`WageDistributionModel.cs`)
- **3.5.1** Rétegenkénti bérskálázás a település fejlettségi szintje (Falu → Kisváros → Város) szerint.
- **3.5.2** Munkanélküliek 0 SZJA-alapja és opcionális segély-igénye.
- **3.5.3** Szezonális agrár-bónusz (betakarítási időszakban magasabb tanyasi jövedelem).
- **3.5.4** Bérnyomás: alacsony munkanélküliség felfelé húzza a nominálbéreket.
- **3.5.5** Rétegenkénti nettó/bruttó bér összefoglaló a gazdasági panelhez.
#### 3.6 Adókedvezmények és adójóváírások (`IncomeDeductionEngine.cs`)
- **3.6.1** Különbségtétel adóalap-kedvezmény (levonás a jövedelemből) és adójóváírás (levonás az adóból) között.
- **3.6.2** Negatív adó kizárása (adókedvezmény legfeljebb 0-ig csökkenti az SZJA-t).
- **3.6.3** Fiatal munkavállalók és nagycsaládosok kedvezményének réteg-szintű szimulációja.
- **3.6.4** Kedvezmények miatti kieső adóbevétel (adókiadás) külön mérése.
- **3.6.5** Kedvezmények hatása a születési/beköltözési rátára.
#### 3.7 Sáv-infláció és indexálás (`BracketIndexing.cs`)
- **3.7.1** „Hideg progresszió” (bracket creep) modellezése: infláció esetén a bérek magasabb sávba csúszhatnak.
- **3.7.2** Opcionális „Automatikus sáv-indexálás” kapcsoló (évente inflációval igazítja a sávhatárokat).
- **3.7.3** Indexálás nélküli reál-adóemelkedés enyhe elégedettségi visszacsatolása.
- **3.7.4** Pénznemváltáskor a sávhatárok kerek, emberbarát számokra igazítása.
- **3.7.5** Éves sáv-igazítási esemény naplózása.
#### 3.8 SZJA-bevétel előrejelzés és érzékenység (`IncomeTaxForecaster.cs`)
- **3.8.1** „Mi lenne, ha?” (what-if) számítás a sáv-szerkesztő csúszkáinak húzása közben.
- **3.8.2** Sávonkénti bevétel-hozzájárulás (pl. 1. sáv: 30%, 2. sáv: 45%, 3. sáv: 25%) kiszámítása.
- **3.8.3** Adórugamasság becslése (túl magas kulcsnál a várható feketegazdasági szivárgás figyelembevétele).
- **3.8.4** Gyors, allokációmentes előnézet-számítás (< 0,05 ms).
- **3.8.5** Összehasonlítás az aktuálisan érvényes SZJA-politikával (`+1 200 Ft/nap`).
#### 3.9 SZJA-elszámolás és átláthatóság
- **3.9.1** Napi SZJA-bontás mentése rétegenként és sávonként a havi gyűjtőbe.
- **3.9.2** Átlagos effektív SZJA-kulcs kiszámítása a teljes lakosságra.
- **3.9.3** Legmagasabb és legalacsonyabb effektív kulcs közötti olló megjelenítése.
- **3.9.4** Havi SZJA-riport sorainak összeállítása.
- **3.9.5** Figyelmeztetés, ha az effektív adóék meghaladja a kritikus (45%) küszöböt.
#### 3.10 SZJA unit és tulajdonság-tesztek
- **3.10.1** Kézzel kiszámolt 1-, 2-, 4- és 6-sávos példák fillérpontos egyezése.
- **3.10.2** Pontosan sávhatárra eső, 0 és extrém magas jövedelem tesztje.
- **3.10.3** Effektív adókulcs monotonitás- és folytonosság-tesztje (nincs ugrás sávhatárnál).
- **3.10.4** Sáv hozzáadás/törlés/eltolás folytonossági és validációs tesztje.
- **3.10.5** Adókedvezmények (0 alá nem mehet) és hideg progresszió / indexálás tesztje.

### 4. Fázis — Forgalmi adó (ÁFA / Sales Tax) és árazási visszacsatolás
#### 4.1 ÁFA és Sales Tax számítás (`SalesTaxCalculator.cs`)
- **4.1.1** Általános ÁFA kulcs (pl. 27% / 20%) alkalmazása ipari és kereskedelmi termékekre.
- **4.1.2** Kedvezményes élelmiszer-ÁFA (pl. 5% / 7%) a helyi farmtermékekre.
- **4.1.3** USA Sales Tax mód (nincs lánc-ÁFA, csak végfogyasztói eladáskor).
- **4.1.4** Külön luxuscikk / jövedéki kulcs (pl. bor, prémium kézműves termék).
- **4.1.5** Napi forgalmi adóbevétel számítása a termékkategóriánkénti kereskedelmi forgalomból.
#### 4.2 Fogyasztói árak és kereslet
- **4.2.1** ÁFA-emelés közvetlen megjelenése a bolti árakban (áthárítási arány modellezése).
- **4.2.2** Kategória-függő árrugalmasság: alapélelmiszer rugalmatlanabb, luxuscikk erősen rugalmas.
- **4.2.3** Kedvezményes élelmiszer-ÁFA élénkíti a helyi tanya termékeinek eladását.
- **4.2.4** Határmenti / külső vásárlási szivárgás túl magas ÁFA (>28%) esetén.
- **4.2.5** Napi fogyasztási kosár index (CPI-közelítés) számítása.
#### 4.3 Inflációs kapcsolat
- **4.3.1** Hirtelen ÁFA-emelés egyszeri inflációs lökést okoz.
- **4.3.2** Tartósan magas fogyasztói árak béremelési nyomást keltenek.
- **4.3.3** ÁFA-csökkentés mérsékli az inflációt és növeli az elégedettséget (részleges árcsökkenés).
- **4.3.4** Infláció hatása az építési és karbantartási költségekre.
- **4.3.5** Havi inflációs mutató (%) kiszámítása és rögzítése.
#### 4.4 ÁFA-visszaigénylés és mezőgazdasági speciális szabályok
- **4.4.1** Új gépek és beruházások ÁFA-visszaigénylése (opcionális beruházás-ösztönző).
- **4.4.2** Exportált (külső piacra eladott) termények 0%-os ÁFA-kezelése.
- **4.4.3** Helyi vásár kedvezményes forgalmi adózása.
- **4.4.4** Kisvállalkozói alanyi adómentesség értékhatára.
- **4.4.5** Bruttó beszedett ÁFA, visszaigényelt ÁFA és nettó ÁFA-egyenleg külön sorai a havi jelentésben.
#### 4.5 Termékkategória-mátrix (`GoodsTaxCategory.cs`)
- **4.5.1** Termékkategóriák definiálása (`BasicFood`, `StandardGoods`, `LuxuryExcise`, `Export`, `Exempt`).
- **4.5.2** Farm terményeinek és kézműves termékeinek automatikus besorolása kategóriákba.
- **4.5.3** Rétegenkénti fogyasztási kosár súlyok (alacsony jövedelműeknél nagyobb az élelmiszer aránya).
- **4.5.4** Regresszivitás-hatás: magas alapélelmiszer-ÁFA aránytalanul sújtja a szegényebb rétegeket.
- **4.5.5** Kategóriánkénti forgalom és adóbevétel bontása.
#### 4.6 B2B értéklánc és ÁFA-semlegesség vs. halmozódás
- **4.6.1** ÁFA-rendszerben (HU/EU) a köztes B2B értékesítés (tanya → malom → pékség) nettó hozzáadott értékre adózik.
- **4.6.2** USA Sales Tax módban a B2B alapanyagok mentesek, csak a végfogyasztói kassza adózik.
- **4.6.3** Kettős adóztatás kizárása a feldolgozóipari láncokban.
- **4.6.4** Visszaigénylési késleltetés (likviditási hatás) egyszerűsített modellezése nagy beruházásoknál.
- **4.6.5** Vállalkozói adminisztrációs teher kis különbsége (Sales Tax egyszerűbb, ÁFA precízebb).
#### 4.7 Határmenti bevásárlóturizmus és árszint-verseny
- **4.7.1** „Szomszédos régió” referencia-ÁFA (pl. 20%) bevezetése összehasonlítási alapnak.
- **4.7.2** Ha a helyi ÁFA jelentősen alacsonyabb, külső vásárlók érkeznek (extra kereskedelmi forgalom).
- **4.7.3** Ha a helyi ÁFA jóval magasabb, a lakosság egy része külső piacon vásárol (szivárgás).
- **4.7.4** Szivárgási arány korlátozása (max. 25%), hogy ne váljon irreálissá.
- **4.7.5** Bevásárlóturizmus egyenlegének megjelenítése a havi jelentésben.
#### 4.8 Jövedéki és luxusadó finomhangolás
- **4.8.1** Külön csúszka a luxus/jövedéki termékekre (bor, prémium áruk, 0%–50%).
- **4.8.2** Magas luxusadó kevésbé rontja az átlagos elégedettséget, de fékezi a prémium üzleteket.
- **4.8.3** Csempészet/feketepiac kockázata túl magas (>35%) jövedéki adónál.
- **4.8.4** Turisztikai és fesztivál-napokon megugró luxusfogyasztás kezelése.
- **4.8.5** Jövedéki bevétel külön soron való kimutatása.
#### 4.9 ÁFA-előnézet és árszint-jelzők
- **4.9.1** Kosár-árváltozás előnézete (pl. „Kenyér/alapkosár: +1,8%”) csúszkaállítás előtt.
- **4.9.2** Várható napi ÁFA-bevétel számítása az árrugalmasság figyelembevételével.
- **4.9.3** Inflációs figyelmeztetés, ha a tervezett emelés >3 százalékpont egy lépésben.
- **4.9.4** Összefoglaló: mennyi az effektív átlagos forgalmi adókulcs a kosárra vetítve.
- **4.9.5** Kerekítési maradék kezelése a napi kereskedelmi elszámolásban.
#### 4.10 Forgalmi adó tesztek
- **4.10.1** ÁFA (HU/EU) vs. Sales Tax (USA) eltérő B2B/végfogyasztói működésének unit tesztje.
- **4.10.2** Kedvezményes élelmiszer-kulcs keresletnövelő és regresszivitás-csökkentő hatásának tesztje.
- **4.10.3** Inflációs lökés, lecsengés és határmenti szivárgás tesztje.
- **4.10.4** 0% ÁFA, 0% export és alanyi adómentesség szélsőérték-tesztje.
- **4.10.5** Kerekítési hibák mentességének és visszaigénylési egyenlegnek az ellenőrzése nagy forgalomnál.

### 5. Fázis — Vállalati adó (TAO), HIPA és helyi ingatlanadó (Property Tax)
#### 5.1 Vállalati nyereségadó (`CorporateTaxCalculator.cs`)
- **5.1.1** Üzemek, boltok és vállalkozások napi becsült nyereségének adóztatása.
- **5.1.2** Veszteséges vállalkozások 0 TAO fizetése (nem megy negatívba).
- **5.1.3** Kis- és középvállalkozási (KKV) kedvezményes kulcs/sáv.
- **5.1.4** Alacsony TAO (pl. 9%) vonzza az új befektetőket és üzemeket.
- **5.1.5** Túl magas TAO (>35%) vállalkozás-bezáráshoz és tőkekiáramláshoz vezet.
#### 5.2 Helyi iparűzési adó (HIPA)
- **5.2.1** Árbevétel-alapú helyi adó (0%–2% tipikus tartomány, felülírható max. 5%-ig).
- **5.2.2** Stabilabb bevétel, mint a TAO, de a vékony árrésű üzleteket erősebben terheli.
- **5.2.3** Mentesség induló vállalkozásoknak az első évben (opcionális).
- **5.2.4** HIPA összekapcsolása az ipari és kereskedelmi zónák növekedésével.
- **5.2.5** Külön sor a napi és havi költségvetésben.
#### 5.3 Ingatlan- és építményadó (`PropertyTaxCalculator.cs`)
- **5.3.1** Telekérték és épületszint alapú ingatlanadó számítása.
- **5.3.2** Külön kulcs lakó-, kereskedelmi és ipari ingatlanokra (vagy egységes kulcs kapcsolóval).
- **5.3.3** USA modellben a fő önkormányzati bevételi forrás.
- **5.3.4** Magas ingatlanadó csökkenti a telekérték-növekedést és a beköltözést.
- **5.3.5** Szántóföldek és mezőgazdasági épületek kedvezményes földadó-besorolása.
#### 5.4 Vállalkozói klíma index (`BusinessClimateIndex.cs`)
- **5.4.1** TAO + HIPA + Property Tax kombinált vállalkozói teher kiszámítása.
- **5.4.2** Közművek, úthálózat és oktatás ellensúlyozzák a magasabb adókat.
- **5.4.3** Új üzletek/üzemek nyitási valószínűségének számítása.
- **5.4.4** Üresedési ráta (bezárt üzletek) követése túlterhelés esetén.
- **5.4.5** Vállalkozói klíma mutató (0–100) és összetevőinek megjelenítése.
#### 5.5 Veszteségelhatárolás és vállalati likviditás (`LossCarryforward.cs`)
- **5.5.1** Szezonális vagy rossz évben elszenvedett vállalati veszteség elhatárolása (max. 12 hónapra).
- **5.5.2** Következő nyereséges hónapokban a TAO-alap csökkentése az elhatárolt veszteséggel.
- **5.5.3** Vállalati csődkockázat mérése, ha a HIPA + Property Tax tartósan meghaladja a nyereséget.
- **5.5.4** Tartósan veszteséges vállalkozások fokozatos leépülése (nem azonnali eltűnése).
- **5.5.5** Elhatárolt veszteség-állomány nyilvántartása a szimulációs állapotban.
#### 5.6 Zóna- és telekérték-értékelés (`LandValuationModel.cs`)
- **5.6.1** Ingatlanadó-alap (adóérték) havi frissítése a telekérték, közszolgáltatások és környezet alapján.
- **5.6.2** „Értékelési csillapítás” (smoothing), hogy a telekérték-ugrás ne okozzon hirtelen adósokkot.
- **5.6.3** Üres, beépítetlen telkek opcionális magasabb adóztatása (spekuláció elleni telekadó).
- **5.6.4** Történelmi / közösségi épületek (iskola, rendelő, park) automatikus ingatlanadó-mentessége.
- **5.6.5** Zónánkénti átlagos telekérték és adóbevétel bontása.
#### 5.7 Adóparadicsom-hatás és befektetői verseny
- **5.7.1** Nagyon alacsony TAO (<10%) + jó infrastruktúra → külső befektetői tőke beáramlása.
- **5.7.2** „Csak papíron lévő” cégek kizárása: új üzemhez fizikai zóna, áram és munkaerő is kell.
- **5.7.3** Regionális átlag-TAO (pl. 20%) viszonyítási pontként a versenyképességhez.
- **5.7.4** Befektetői várólista (pipeline): új üzemek fokozatosan, több hónap alatt nyílnak meg.
- **5.7.5** Befektetési boom esemény indítása tartósan kedvező klíma esetén.
#### 5.8 Vállalati szektor-bontás
- **5.8.1** Külön nyereség- és árrés-profil agrár-feldolgozó, kiskereskedelmi és könnyűipari üzemekre.
- **5.8.2** Szezonális árbevétel-ingadozás (pl. őszi feldolgozás csúcsa) kezelése a TAO és HIPA motorban.
- **5.8.3** Kisvállalkozások (1–5 fő) vs. nagyüzemek (20+ fő) eltérő adóérzékenysége.
- **5.8.4** Szektoronkénti adóbevétel-megoszlás a havi kimutatásban.
- **5.8.5** Figyelmeztetés, ha egy adott szektor (pl. kiskereskedelem) nyereségessége kritikus szint alá esik.
#### 5.9 Ingatlan- és vállalati adó előrejelzés
- **5.9.1** Várható napi TAO, HIPA és Property Tax bevétel előnézete csúszkaállításnál.
- **5.9.2** Vállalkozói klíma várható változásának (`+4` / `-7` pont) azonnali jelzése.
- **5.9.3** Üresedési kockázat figyelmeztetés, ha a kombinált vállalati teher túl magas.
- **5.9.4** Telekérték-hatás becslése ingatlanadó-emelés előtt.
- **5.9.5** Összehasonlítás a HU / EU / USA átlagos vállalati terhelésével.
#### 5.10 Vállalati és ingatlanadó tesztek
- **5.10.1** Nyereséges vs. veszteséges vállalkozás TAO és veszteségelhatárolás tesztje.
- **5.10.2** HIPA árbevétel-alapú számításának és induló mentességének tesztje.
- **5.10.3** Property Tax skálázódása a telekértékkel és középületek mentességének tesztje.
- **5.10.4** USA vs. HU bevételi szerkezet összehasonlító tesztje azonos városon.
- **5.10.5** Vállalkozói klíma index, üresedési ráta és befektetői pipeline szélsőérték-tesztjei.

### 6. Fázis — Zöld adók, támogatások, kedvezmények és adómentességek
#### 6.1 Zöld adó és környezetterhelési díj (`GreenTaxCalculator.cs`)
- **6.1.1** Szennyező ipari üzemek és dízel/szén erőművek kibocsátás-alapú plusz adóztatása.
- **6.1.2** Zöld adó csökkenti a város szennyezettségét (tisztább technológiára és szűrőkre ösztönöz).
- **6.1.3** Magas zöld adó drágítja a nehézipart, de növeli a lakossági elégedettséget.
- **6.1.4** Megújuló erőművek (szél, nap, víz) 0% zöld adója.
- **6.1.5** Környezeti index visszacsatolása a telekértékre, mezőgazdasági hozamra és turizmusra.
#### 6.2 Agrár- és vállalkozási támogatások (`SubsidyManager.cs`)
- **6.2.1** Mezőgazdasági támogatás (területalapú vagy terményalapú, állítható mértékben).
- **6.2.2** Megújuló energia beruházási támogatás (építési költség-visszatérítés).
- **6.2.3** Induló kisvállalkozások 1 éves adómentessége (startup ösztönző).
- **6.2.4** Fiatal családok lakhatási támogatása (gyorsabb népességnövekedés és beköltözés).
- **6.2.5** Támogatások napi/havi költségének pontos levonása a költségvetésből.
#### 6.3 Célzott adókedvezmények (`TaxIncentiveEngine.cs`)
- **6.3.1** Helyi alapanyagot feldolgozó üzemek TAO-kedvezménye (rövid ellátási lánc bónusz).
- **6.3.2** Bio/fenntartható gazdálkodás adókedvezménye.
- **6.3.3** Oktatási és egészségügyi dolgozók SZJA-kedvezménye (könnyebb szakember-bevonzás).
- **6.3.4** Vészhelyzeti adócsökkentés vihar, árvíz vagy aszály után (ideiglenes 30–90 napos moratórium).
- **6.3.5** Kedvezmények összköltségének (adóelengedés / tax expenditure) külön nyilvántartása.
#### 6.4 Visszaélés- és egyensúly-szabályok (`SubsidyGuard.cs`)
- **6.4.1** Támogatások felső korlátja (ne lehessen végtelen pénz-hurkot építeni építés–bontás ciklusokkal).
- **6.4.2** Költségvetési hatás azonnali előnézete bekapcsolás előtt.
- **6.4.3** Támogatás megszüntetésének enyhe, átmeneti elégedettségi csökkenése.
- **6.4.4** Kereszt-ellenőrzés a piaci árakkal (támogatás nem haladhatja meg a termelési érték 40%-át).
- **6.4.5** Részletes támogatási és adóelengedési sor a havi költségvetési mérlegben.
#### 6.5 Kibocsátási és ökológiai számlázás (`EmissionTracker.cs`)
- **6.5.1** Épületenkénti/üzemenkénti napi szennyezési egység (`EmissionUnit`) kiszámítása.
- **6.5.2** Zöldterületek, erdők és parkok szennyezés-elnyelő (carbon sink) hatásának levonása.
- **6.5.3** Nettó környezetterhelési index (0–100) számítása a településre.
- **6.5.4** Technológiai korszerűsítés (szűrő/zöldítés) szimulált elterjedése tartós zöld adó mellett.
- **6.5.5** Szennyezési adóalap havi alakulásának naplózása.
#### 6.6 Adómentességek életciklus-kezelése (`ExemptionLifecycle.cs`)
- **6.6.1** Lejárati dátummal (pl. 360 nap) rendelkező adómentességek nyilvántartása vállalkozásonként/szektoronként.
- **6.6.2** Automatikus kivezetés (vagy fokozatos 50% → 0% leépítés) a mentesség végén.
- **6.6.3** Értesítés a játékosnak 30 nappal egy nagy adómentességi program lejárta előtt.
- **6.6.4** Visszafizetési klauzula (clawback), ha a támogatott beruházást idő előtt lebontják.
- **6.6.5** Aktív mentességek összesített listája a gazdasági panelen.
#### 6.7 Vészhelyzeti és katasztrófa-segélyek
- **6.7.1** Aszály, fagykár vagy vihar esetén aktiválható 1 kattintásos „Agrár vészhelyzeti alap”.
- **6.7.2** Ideiglenes adóhalasztás (a kieső bevétel egy része később, részletekben folyik be).
- **6.7.3** Gyorsabb helyreállási sebesség a gazdaságban vészhelyzeti támogatás mellett.
- **6.7.4** Magas elégedettségi és bizalmi bónusz a felelős válságkezelésért.
- **6.7.5** Vészhelyzeti kiadások külön címkézése a havi mérlegben (ne torzítsa a normál trendet).
#### 6.8 Zöld beruházások megtérülési (ROI) mutatói
- **6.8.1** Költség-haszon becslés: 1 egység támogatás mennyi plusz GDP-t vagy elégedettséget termel.
- **6.8.2** Zöld adó bevételének célzott „Zöld Alapba” csatornázása (opcionális kapcsoló).
- **6.8.3** Zöld Alapból automatikusan finanszírozható parkok és megújuló támogatások.
- **6.8.4** Túlterhelt nehézipar figyelmeztetése, ha a zöld adó miatt bezárás fenyeget.
- **6.8.5** Ökológiai mérleg összefoglaló a havi jelentésben.
#### 6.9 Támogatás- és kedvezmény-konfiguráció
- **6.9.1** Minden támogatás és kedvezmény adatvezérelt leírása (`SubsidyDefinition` rekord).
- **6.9.2** Előfeltételek kezelése (pl. megújuló támogatás csak Falu/Város szinttől, ha van áramhálózat).
- **6.9.3** Egymást kizáró vagy halmozható kedvezmények szabályainak rögzítése.
- **6.9.4** Sablon-alapértékek (EU: erősebb zöld adó; HU: agrár/családi; USA: alacsony támogatás).
- **6.9.5** Könnyű bővíthetőség jövőbeli DLC/mod támogatásokhoz.
#### 6.10 Zöld adó és támogatás tesztek
- **6.10.1** Szennyező vs. tiszta erőmű zöld adó és kibocsátás-elnyelés tesztje.
- **6.10.2** Támogatás-kiadás és adóelengedés pontos könyvelésének tesztje.
- **6.10.3** Végtelen pénz-hurok (építés–bontás exploit) és clawback elleni teszt.
- **6.10.4** Adómentességi időszak lejáratának és fokozatos kivezetésének tesztje.
- **6.10.5** Vészhelyzeti moratórium és környezeti index visszacsatolásának ellenőrzése.

### 7. Fázis — Napi arányos beszedés és havi részletes zárás/elszámolás
#### 7.1 Napi arányos beszedési motor (`TaxEngine.cs`)
- **7.1.1** Minden játéknap végén lefutó `CollectDailyTaxes(day, policy, citySnapshot)`.
- **7.1.2** Az adott napon érvényes kulcsok alkalmazása (hónap közbeni váltás azonnal, aznap hat).
- **7.1.3** Napi bevétel azonnali jóváírása a játékos/település kasszájában.
- **7.1.4** Napi részadatok hozzáadása az aktuális havi gyűjtőhöz (`MonthlyAccumulator`).
- **7.1.5** Adónemenkénti bontás (SZJA, ÁFA, TAO, HIPA, Property, Zöld, Támogatások).
#### 7.2 Havi zárás és kimutatás (`MonthlyClosing.cs`)
- **7.2.1** Hónap végén (minden 30. nap / évszak-harmad) `MonthlyTaxReport` generálása.
- **7.2.2** Összesített bevétel, kiadás, nettó egyenleg, adóelengedés és adóelkerülés-becslés.
- **7.2.3** Összehasonlítás az előző hónappal (`+12%` / `-5%` trend) és éves (YoY) bázissal.
- **7.2.4** Havi előzmények tárolása (utolsó 24 hónap) grafikonokhoz és lapozáshoz.
- **7.2.5** Értesítés (toast/ikon) a havi mérleg elkészültéről.
#### 7.3 Hónap közbeni kulcsváltás kezelése
- **7.3.1** Napi pillanatfelvétel az alkalmazott kulcsokról a havi súlyozott átlagkulcshoz.
- **7.3.2** Arányos kiszámítás ellenőrzése (pl. 15 nap 15% + 15 nap 25% = pontos átlag és bevétel).
- **7.3.3** Dupla beszedés és kihagyott nap kizárása (`LastProcessedDayIndex` idempotencia-őr).
- **7.3.4** Visszamenőleges módosítás tiltása (csak az aktuális és jövőbeli napokra hat).
- **7.3.5** Napi változtatás-számláló továbbítása a volatilitás-modulnak.
#### 7.4 Teljesítmény és pontosság
- **7.4.1** Nulla heap-allokáció a napi ciklusban (`readonly struct` eredmények, előre allokált pufferek).
- **7.4.2** Kerekítési maradékok konzisztens kezelése (`RoundingCarry`), hogy ne tűnjön el pénz.
- **7.4.3** Gyorsított sebességnél (`4x`, `8x`) is pontos, nap-alapú elszámolás (nincs összevont közelítés).
- **7.4.4** Determinisztikus futás (azonos bemenet → bitre/fillérre azonos eredmény).
- **7.4.5** Napló-méret korlátozása, hogy a mentésfájl kicsi maradjon.
#### 7.5 Kettős könyvvitelű főkönyvi egyeztetés (`LedgerReconciler.cs`)
- **7.5.1** Napi bevételek összege = havi jelentés bruttó bevétele (szigorú egyezőségi invariáns).
- **7.5.2** Kassza nyitó egyenleg + havi nettó cash-flow = kassza záró egyenleg ellenőrzése.
- **7.5.3** Eltérés esetén részletes diagnosztikai napló (debug módban assert).
- **7.5.4** Adónemenkénti részösszegek kereszt-ellenőrzése a végösszeggel.
- **7.5.5** Pénznemváltás közbeni havi zárás speciális egyeztetési szabálya.
#### 7.6 Éves összefoglaló és pénzügyi év zárása (`AnnualReportGenerator.cs`)
- **7.6.1** Minden 12. hónap végén `AnnualEconomySummary` generálása az utolsó 12 havi jelentésből.
- **7.6.2** Éves GDP-növekedés, átlagos infláció, teljes beszedett adó és adósságváltozás.
- **7.6.3** Legjobb és leggyengébb hónap kiemelése évszakos mintázattal.
- **7.6.4** Utolsó 10 év éves összefoglalójának megőrzése hosszú távú statisztikához.
- **7.6.5** Éves mérföldkő-jutalmak (pl. „Kiegyensúlyozott költségvetés 3 éven át”) triggere.
#### 7.7 Hónap közbeni előrejelzés (Run-Rate Projection)
- **7.7.1** Hónap közepén (pl. 12. nap) a már befolyt összeg + hátralévő 18 nap becslése.
- **7.7.2** Élő „Várható havi zárás” mutató a fő gazdasági panelen.
- **7.7.3** Szezonális korrekció, hogy a betakarítási napok ne torzítsák túl a becslést.
- **7.7.4** Konfidencia-jelzés (hónap elején bizonytalanabb, hónap végén pontosabb).
- **7.7.5** Havi hiány korai előrejelzése, hogy a játékos még zárás előtt korrigálhasson.
#### 7.8 Párhuzamos / lépésközi (catch-up) nap-feldolgozás
- **7.8.1** Ha a játék több napot ugrik egyszerre (pl. alvás/gyorsítás), minden nap külön, sorban fut le.
- **7.8.2** Hónapforduló átlépésekor a zárás pontosan a 30. nap után, a 31. nap előtt történik meg.
- **7.8.3** Esemény-összevonás (throttling) a UI felé nagy sebességnél, hogy ne akadjon a felület.
- **7.8.4** Szüneteltetett (paused) játékállapotban 0 elszámolási ciklus fut le.
- **7.8.5** Mentés/betöltés a hónap bármely napján pontosan megőrzi a `MonthlyAccumulator` állapotát.
#### 7.9 Kimutatás-export és hibakeresési nézet
- **7.9.1** Havi és éves jelentések opcionális CSV/JSON exportja teszteléshez és egyensúlyozáshoz.
- **7.9.2** Ember által olvasható összefoglaló szöveg generálása a havi jelentésről.
- **7.9.3** Adónemenkénti effektív kulcs vs. névleges kulcs összehasonlító sor.
- **7.9.4** Feketegazdaság miatti becsült bevételkiesés külön feltüntetése.
- **7.9.5** Diagnosztikai profilozó számláló (utolsó napi tick futási ideje mikroszekundumban).
#### 7.10 Elszámolási tesztek
- **7.10.1** 30 napos állandó kulcs vs. havi összesítő és `LedgerReconciler` egyezőségi teszt.
- **7.10.2** Hónap közbeni napi kulcsváltás (több váltás egy hónapban) arányossági tesztje.
- **7.10.3** 24 hónapos görgetett előzmény és éves zárás (`AnnualReportGenerator`) tesztje.
- **7.10.4** Kerekítési konzisztencia-teszt `Ft`, `€`, `\$` pénznemekkel és `RoundingCarry`-vel.
- **7.10.5** Idempotencia-teszt (dupla hívás) és többnapos catch-up (hónapfordulóval) tesztje.

### 8. Fázis — Költségvetés-kezelő (`BudgetManager`), bevételek és közkiadások
#### 8.1 Bevételi oldal összesítése
- **8.1.1** Összes adónem (SZJA, ÁFA, TAO, HIPA, Property, Zöld) összegzése.
- **8.1.2** Közműdíjak (áram- és vízszolgáltatás használati díja).
- **8.1.3** Önkormányzati bérleti díjak, piac- és vásár-helypénzek.
- **8.1.4** Állami/regionális egyszeri fejlesztési pályázatok (mérföldköveknél).
- **8.1.5** Bevételi struktúra százalékos bontása (melyik forrás adja a bevétel fő részét).
#### 8.2 Kiadási oldal összesítése
- **8.2.1** Közművek napi fenntartási és üzemanyag-költsége.
- **8.2.2** Úthálózat, hidak és közvilágítás karbantartása.
- **8.2.3** Közszolgáltatások (iskola, rendelő, tűzoltóság, rendőrség, parkok) finanszírozása.
- **8.2.4** Agrár- és vállalkozási támogatások kifizetése.
- **8.2.5** Hitel- és kötvénykamatok + tőketörlesztés (adósságszolgálat).
#### 8.3 Finanszírozási csúszkák (Kiadás-szabályozás)
- **8.3.1** Szolgáltatásonkénti finanszírozási szint (50%–150%) állíthatósága.
- **8.3.2** Alulfinanszírozás (<100%) csökkenti a hatékonyságot, lefedettséget és elégedettséget.
- **8.3.3** Túlfinanszírozás (>100%) csökkenő hozadékkal (pl. gyökös görbe) növeli a minőséget.
- **8.3.4** Költségvetési előrejelzés: várható napi és havi nettó egyenleg.
- **8.3.5** Automatikus figyelmeztetés tartós havi hiány esetén.
#### 8.4 Farm és Város kassza kapcsolata
- **8.4.1** Egységes települési kassza vagy választható elkülönített farm/város egyenleg.
- **8.4.2** Átlátható kimutatás: mennyi jön a farm termeléséből és mennyi az önkormányzati adókból.
- **8.4.3** Elkülönített beruházási tartalék (sinking fund) kezelése nagy építkezésekhez.
- **8.4.4** Negatív egyenleg (folyószámla-hitel / overdraft) automatikus napi kamatozása.
- **8.4.5** Havi cash-flow összefoglaló (működési, beruházási, finanszírozási bontás).
#### 8.5 Közmű-árképzés és díjszabás (`UtilityTariffManager.cs`)
- **8.5.1** Áram- és vízszolgáltatási díj (Alacsony / Normál / Magas) választható szintje.
- **8.5.2** Olcsó közmű növeli a lakossági elégedettséget és vállalkozói klímát, de terheli a költségvetést.
- **8.5.3** Önköltségi fedezet-mutató: a közműdíjak hány %-át fedezik a fenntartásnak.
- **8.5.4** Szociális közmű-kedvezmény az alacsony jövedelmű rétegnek (opcionális).
- **8.5.5** Téli csúcsfogyasztás hatása a közmű-bevételekre és -kiadásokra.
#### 8.6 Fejlesztési pályázatok és mérföldkő-támogatások (`GrantManager.cs`)
- **8.6.1** Mérföldkőhöz kötött pályázatok (pl. „Első 100 lakos”, „100% megújuló áram”, „Aszfaltos főút”).
- **8.6.2** Célhoz kötött pályázati pénz (pl. csak közműre vagy oktatásra költhető, vagy szabadon).
- **8.6.3** Egyszeri pályázati bevétel elkülönítése a rendszeres működési bevételtől.
- **8.6.4** Pályázati önrész (pl. 20% saját forrás + 80% támogatás) opció nagyobb projekteknél.
- **8.6.5** Elérhető és már elnyert pályázatok listája.
#### 8.7 Költségvetési egyensúly-mutatók (`FiscalHealthCalculator.cs`)
- **8.7.1** Működési egyenleg (rendszeres bevétel – rendszeres kiadás) külön számítása.
- **8.7.2** Tartalék-lefedettség: hány hónapra elegendő a jelenlegi kassza hiány esetén (runway).
- **8.7.3** Kiadási rugalmasság: fix költségek (adósságszolgálat, alap közmű) aránya az összkiadásból.
- **8.7.4** Egy főre jutó közkiadás és egy főre jutó adóbevétel mutató.
- **8.7.5** Költségvetési stabilitási jelző (`Többlet` / `Kiegyensúlyozott` / `Hiányos` / `Kritikus`).
#### 8.8 Automatikus takarékossági szabályok (Opcionális segéd)
- **8.8.1** Játékos által bekapcsolható „Költségvetési vészfék” (ha a kassza küszöb alá esik, figyelmeztet vagy visszavesz).
- **8.8.2** Nem kritikus kiadások (pl. parkok, túlfinanszírozás >100%) ideiglenes 100%-ra csökkentése vészféknél.
- **8.8.3** Kritikus közművek (áram, víz) védelme: a vészfék ezeket nem állítja le.
- **8.8.4** Minden automatikus módosítás naplózása és visszajelzése a játékosnak.
- **8.8.5** Alapértelmezésben kikapcsolva (a játékos teljes kontrollja elsődleges).
#### 8.9 Napi cash-flow simítás és likviditás
- **8.9.1** Nagyobb időszakos kiadások (pl. útfelújítás, kamatfizetés) előrejelzése 30 napos naptárban.
- **8.9.2** Folyószámla-hitel felső korlátja (túllépéskor új építés tiltása fedezetig).
- **8.9.3** Likviditási figyelmeztetés, ha a következő 7 nap fix kiadásai meghaladják a kasszát.
- **8.9.4** Napi nettó cash-flow mozgóátlag (7 napos) a HUD-on való stabil kijelzéshez.
- **8.9.5** Építési egyszeri kiadások elkülönítése a havi működési mérlegtől.
#### 8.10 Költségvetési tesztek
- **8.10.1** Bevétel – kiadás = nettó egyenleg szigorú invariáns teszt minden kategóriával.
- **8.10.2** Finanszírozási csúszkák (50% / 100% / 150%) költség- és csökkenő hozadék tesztje.
- **8.10.3** Tartós hiány, folyószámla-kamat és költségvetési vészfék tesztje.
- **8.10.4** Pályázati egyszeri bevétel és közműdíj-fedezet könyvelési tesztje.
- **8.10.5** Havi cash-flow előrejelzés és runway-számítás pontossági tesztje.

### 9. Fázis — Önkormányzati kötvények, fejlesztési hitelek és csődvédelem
#### 9.1 Önkormányzati kötvénykibocsátás (`BondManager.cs`)
- **9.1.1** 3 kötvény-csomag (kis fejlesztési, közepes közmű, nagy városi beruházás).
- **9.1.2** Futamidő, fix kamatláb és pontos annuitásos napi/havi törlesztési ütemterv.
- **9.1.3** Előtörlesztés lehetősége büntetőkamat nélkül vagy kis (1–2%) adminisztrációs díjjal.
- **9.1.4** Adósságplafon a város havi bevételéhez és hitelminősítéséhez kötve.
- **9.1.5** Egyszerre aktív kötvények listája (max. 5 aktív) és lejárati naptára.
#### 9.2 Hitelminősítés és kamatlábak (`CreditRatingEngine.cs`)
- **9.2.1** Települési hitelminősítés (`AAA`, `AA`, `A`, `BBB`, `BB`, `B`, `C`) az adósságráta, egyenleg és bizalom alapján.
- **9.2.2** Jobb hitelminősítés → alacsonyabb kamatfelár új kötvényeknél.
- **9.2.3** Késedelmes fizetés vagy folyószámla-túllépés azonnal rontja a minősítést.
- **9.2.4** Befektetői bizalom és adó-volatilitás közvetlen hatása a kötvény-kamatra.
- **9.2.5** Hitelminősítés és annak fő mozgatórugói a pénzügyi panelen.
#### 9.3 Csődvédelem és vészhelyzeti mentőcsomag (`BailoutManager.cs`)
- **9.3.1** Csődközeli figyelmeztetés 3 egymást követő hónapnyi negatív egyenleg vagy adósságplafon-túllépés után.
- **9.3.2** Vészhelyzeti mentőcsomag (egyszeri tőkeinjekció szigorú feltételekkel és ideiglenes adó-minimummal).
- **9.3.3** Kényszer-takarékosság (szolgáltatások ideiglenes 75%-ra visszafogása) opció.
- **9.3.4** Végső települési csőd feltétele és újrakezdési/visszatöltési vagy szerkezetátalakítási lehetőség.
- **9.3.5** Csődből való kilábalás statisztika és „Pénzügyi fordulat” mérföldkő.
#### 9.4 Hitel- és kötvény UI logika (`BondCalculator.cs`)
- **9.4.1** Kölcsön-kalkulátor (tőkeösszeg, kamat, teljes visszafizetendő, havi törlesztő előnézet).
- **9.4.2** Aktív tartozások visszafizetési folyamatjelzője (tőke vs. kamat arány).
- **9.4.3** Kamatteher (adósságszolgálat) aránya a havi bevételhez képest (%).
- **9.4.4** Egygombos teljes vagy részleges előtörlesztés, ha van elég fedezet.
- **9.4.5** Havi jelentésben külön tőketörlesztés és kamatfizetés sor.
#### 9.5 Adósság-átütemezés és refinanszírozás
- **9.5.1** Régi, magas kamatú kötvény kiváltása új, alacsonyabb kamatú kötvénnyel, ha javult a hitelminősítés.
- **9.5.2** Refinanszírozási megtakarítás automatikus kiszámítása és megjelenítése.
- **9.5.3** Futamidő-hosszabbítás lehetősége átmeneti likviditási gondnál (magasabb összkamat árán).
- **9.5.4** Refinanszírozási korlát (kötvényenként max. 1 alkalommal), hogy ne legyen végtelen görgetés.
- **9.5.5** Átütemezés hatása a hitelminősítésre (refinanszírozás semleges, kényszer-hosszabbítás enyhén negatív).
#### 9.6 Pénznemváltás és infláció hatása az adósságra
- **9.6.1** Sablon-/pénznemváltáskor az aktív kötvények fennálló tőkéjének és törlesztőjének pontos átváltása.
- **9.6.2** Fix kamatú kötvény reálterhének enyhe csökkenése infláció esetén (reális gazdasági hatás).
- **9.6.3** Kerekítési maradék kezelése az utolsó törlesztőrészletben (ne maradjon `0,01 €` tartozás).
- **9.6.4** Teljesen kifizetett kötvény automatikus lezárása és archiválása.
- **9.6.5** Lezárt kötvények hiteltörténeti bónusza (javítja a hitelminősítést).
#### 9.7 Adósság-fenntarthatósági riasztások
- **9.7.1** Sárga figyelmeztetés, ha az adósságszolgálat meghaladja a havi bevétel 20%-át.
- **9.7.2** Piros figyelmeztetés, ha meghaladja a 35%-ot (új kötvény kibocsátása zárolva).
- **9.7.3** „Adósságspirál” detektálás: ha a havi kamat nagyobb, mint a havi működési többlet.
- **9.7.4** Konkrét javaslat a tanácsadótól (pl. „Előtörleszthető a 2. kötvény, havi 450 € megtakarítás”).
- **9.7.5** Hitelminősítés-változás előnézete új kötvény felvétele előtt.
#### 9.8 Zöld kötvény (speciális fejlesztési csomag)
- **9.8.1** Alacsonyabb kamatú „Zöld kötvény” opció megújuló erőművek és parkok finanszírozására.
- **9.8.2** Feltétel: a város környezeti indexe > 60 vagy zöld beruházási cél teljesítése.
- **9.8.3** Kedvezményes kamatfelár (-1,5% a normál kötvényhez képest).
- **9.8.4** Hitelminősítés-barát besorolás.
- **9.8.5** Külön jelvény a kötvénylistában.
#### 9.9 Kötvény-elszámolás determinizmusa
- **9.9.1** Összes kamat- és annuitás-számítás `decimal` pontossággal.
- **9.9.2** Napi törlesztés-levonás és havi zárás szinkronizálása.
- **9.9.3** Előtörlesztés közbeni kerekítési pontosság (tőke pontosan 0-ra fut).
- **9.9.4** Kötvény-események (`BondIssued`, `BondPaidOff`, `CreditRatingChanged`) naplózása.
- **9.9.5** Teljes szerializálhatóság minden aktív és lezárt kötvényre.
#### 9.10 Kötvény és csődvédelem tesztek
- **9.10.1** Teljes futamidejű annuitásos törlesztési ütemterv és 0-ra kifutás pontossági tesztje.
- **9.10.2** Részleges/teljes előtörlesztés, refinanszírozás és kamatmegtakarítás tesztje.
- **9.10.3** Adósságplafon és 35%-os kamatteher-korlát túllépésének megakadályozása.
- **9.10.4** Hitelminősítés-változás (`AAA` ↔ `C`) és kamatfelár-hatás tesztje.
- **9.10.5** Csődvédelem, mentőcsomag, pénznemváltás alatti kötvény-konverzió tesztje.

### 10. Fázis — Makrogazdasági szimuláció (`EconomySim`), Laffer-görbe és feketegazdaság
#### 10.1 Laffer-görbe modell (`LafferCurveModel.cs`)
- **10.1.1** Effektív összadóteher (SZJA + ÁFA + TAO + helyi adók súlyozott átlaga) számítása.
- **10.1.2** Optimális sávon túl a magasabb kulcs már csökkenő reálbevételt és gazdasági aktivitást hoz.
- **10.1.3** Sima, folytonos, nem ugrásszerű görbe (játékos érezze a határt, ne falnak ütközzön).
- **10.1.4** Közszolgáltatások magas színvonala és bizalom felfelé tolja a Laffer-csúcsot (pl. 38% → 46%).
- **10.1.5** Laffer-pozíció jelzése (`Aluladóztatott` / `Optimális` / `Feszített` / `Túlterhelt`).
#### 10.2 Feketegazdaság és adóelkerülés (`ShadowEconomyModel.cs`)
- **10.2.1** Magas adókulcsok (különösen ÁFA és SZJA) növelik a rejtett (adózatlan) forgalom arányát (%).
- **10.2.2** Feketegazdaság csökkenti a ténylegesen befolyó ÁFA-, SZJA- és TAO-bevételt.
- **10.2.3** Adóellenőrzés / digitalizáció (költséggel jár, de hatékonyan csökkenti a feketegazdaságot).
- **10.2.4** Mérsékelt adókulcsoknál és magas bizalomnál a feketegazdaság lassan visszahúzódik (hiszterézis).
- **10.2.5** Becsült feketegazdaság-arány (%) és kieső adóbevétel megjelenítése a gazdasági panelen.
#### 10.3 Gazdasági növekedés és ciklusok (`GdpCycleModel.cs`)
- **10.3.1** Helyi GDP (össztermelés: farm + ipar + kereskedelem + szolgáltatások) havi számítása.
- **10.3.2** Növekedési ráta (% / év) és negyedéves trend követése.
- **10.3.3** Enyhe, determinisztikus külső konjunktúra-hullámok (fellendülés / stabil / lassulás) változatosságért.
- **10.3.4** Infrastruktúra (áram, víz, aszfaltút, oktatás) szorzója a termelékenységre.
- **10.3.5** Egy főre jutó GDP és reál-GDP (inflációval korrigált) mutató.
#### 10.4 Infláció és vásárlóerő (`InflationModel.cs`)
- **10.4.1** Alap inflációs ráta (ÁFA-hatás + keresleti nyomás + bérnyomás + külső sokk).
- **10.4.2** Reálbér = nominálbér / árszínvonal; reál-adóbevétel számítása.
- **10.4.3** Túl magas infláció (>8%) rontja a lakossági elégedettséget és növeli a karbantartási költségeket.
- **10.4.4** Stabil, alacsony infláció (1–3%) optimális növekedést és kiszámíthatóságot ad.
- **10.4.5** Havi inflációs és árszínvonal-grafikon adatsorának előállítása.
#### 10.5 Munkaerőpiac és munkanélküliség (`LaborMarketModel.cs`)
- **10.5.1** Munkaképes lakosság vs. elérhető munkahelyek (farm + üzemek + boltok + közszféra) aránya.
- **10.5.2** Munkanélküliségi ráta (%) és betöltetlen álláshelyek száma.
- **10.5.3** Magas munkanélküliség csökkenti az elégedettséget, növeli a feketegazdaságot és elvándorlást.
- **10.5.4** Munkaerőhiány felfelé nyomja a béreket (több SZJA, de alacsonyabb vállalati nyereség).
- **10.5.5** Szezonális mezőgazdasági munkaerő-igény kezelése.
#### 10.6 Adóellenőrzés és digitalizáció (`TaxComplianceSystem.cs`)
- **10.6.1** 3 választható adóhatósági szint (`Alap`, `Digitális kassza`, `Teljes audit`) eltérő napi költséggel.
- **10.6.2** Magasabb szint csökkenti a feketegazdaságot, de túl szigorú audit enyhén rontja a vállalkozói klímát.
- **10.6.3** Megtérülési (ROI) kijelzés: mennyi plusz adót hoz be az ellenőrzés a költségéhez képest.
- **10.6.4** Rendőrségi finanszírozás szinergiája az adóellenőrzéssel.
- **10.6.5** „Fehéredési bónusz” esemény, ha a feketegazdaság tartósan 5% alá csökken.
#### 10.7 Szektorális visszacsatolás a `CitySim` / `FarmSim` felé
- **10.7.1** Makro-eredmények (`MacroOutput`) átadása a `CitySim`-nek: növekedési szorzó, keresleti szorzó, költségszorzó.
- **10.7.2** `FarmSim` piaci árainak enyhe igazítása az inflációhoz és helyi kereslethez (csak `CityStrategy` módban).
- **10.7.3** Csillapított visszacsatolás (damping), hogy ne alakuljanak ki oszcilláló, elszabaduló ciklusok.
- **10.7.4** Korlátok (`Clamp`) minden kimeneti szorzón (pl. kereslet 0,5x–1,6x között).
- **10.7.5** Tiszta, egyirányú adatfolyam a körkörös függőségek elkerülésére.
#### 10.8 Makro-diagnosztika és egyensúlyi mutatók
- **10.8.1** „Gazdasági egészség” összesített pontszám (0–100) a GDP, infláció, munkanélküliség és egyenleg alapján.
- **10.8.2** Ok-okozati tényezők listája (pl. „Infláció magas: ÁFA-emelés +2,1%, munkaerőhiány +1,4%”).
- **10.8.3** Adóbevételek / GDP arány (adócentralizáció %) megjelenítése.
- **10.8.4** Hosszú távú trend-detektor (recesszió = 2 egymást követő negyedév GDP-csökkenés).
- **10.8.5** Recesszió esetén automatikus polgármesteri tanács (pl. adócsökkentés vagy kötvényes beruházás).
#### 10.9 Külső piaci és konjunktúra-események
- **10.9.1** Enyhe regionális fellendülés (+5% exportkereslet) és lassulás (-5% exportkereslet) ciklusok.
- **10.9.2** Energiaár-ingadozás hatása a nem megújuló erőművek költségére (megújulókat nem érinti).
- **10.9.3** Agrár-világpiaci árhullámok hatása a helyi gazdaságra.
- **10.9.4** Események előrejelzése 1 hónappal korábban a gazdasági hírsávban.
- **10.9.5** Opcionális „Stabil piac” játékszabály-kapcsoló a nyugodtabb játékélményhez.
#### 10.10 Makrogazdasági tesztek
- **10.10.1** Laffer-görbe csúcsának és folytonosságának ellenőrzése (80%-os adó < optimális adó bevétel).
- **10.10.2** Feketegazdaság növekedési, hiszterézis-visszahúzódási és adóellenőrzési ROI tesztje.
- **10.10.3** GDP, munkanélküliség és reálbér konzisztencia-tesztje.
- **10.10.4** Infláció és csillapított visszacsatolás (nincs oszcilláció) tesztje.
- **10.10.5** 10 éves makrogazdasági stabilitási szimuláció (nincs elszabaduló szám, `NaN` vagy túlcsordulás).

### 11. Fázis — Adóváltoztatási sokk, befektetői bizalom és migráció
#### 11.1 Adó-volatilitás követése (`VolatilityTracker.cs`)
- **11.1.1** Utolsó 30 nap adókulcs-módosításainak nyilvántartása (gyakoriság, irány és mérték).
- **11.1.2** Kis finomhangolás (<1–2% havonta) minimális vagy nulla sokkot okoz.
- **11.1.3** Gyakori napi ugráltatás halmozódó bizalomvesztést és tervezési bizonytalanságot vált ki.
- **11.1.4** Kiszámítható, stabil adópolitika naponta regenerálja a bizalmat.
- **11.1.5** Figyelmeztető ikon és volatilitási skála (`Stabil` / `Élénk` / `Instabil` / `Kaotikus`).
#### 11.2 Befektetői bizalom index (`InvestorConfidenceModel.cs`)
- **11.2.1** Összetevők: adóstabilitás, TAO/HIPA szint, hitelminősítés, közmű-ellátottság, rendőrség.
- **11.2.2** Magas bizalom (>75): gyorsabb ipari/kereskedelmi betelepülés, olcsóbb hitel, magasabb beruházási ráta.
- **11.2.3** Alacsony bizalom (<35): beruházási stop, drágább kötvények, vállalkozások kivárása.
- **11.2.4** Sima exponenciális átmenet (nincs azonnali 100→0 ugrás egyetlen kattintástól).
- **11.2.5** Részletes tooltip: pontosan mely tényezők húzzák fel és le a bizalmat.
#### 11.3 Lakossági migráció (`MigrationModel.cs`)
- **11.3.1** Vonzóerő-mutató: nettó bér, árak (ÁFA), ingatlanadó, közszolgáltatások, zöld környezet, munkahelyek.
- **11.3.2** Pozitív vonzóerő + szabad lakóhely → folyamatos, természetes ütemű beköltözés.
- **11.3.3** Tartósan negatív vonzóerő → elvándorlás és fokozatosan üresedő házak.
- **11.3.4** Képzett munkaerő érzékenyebb az oktatásra, egészségügyre és a felső SZJA-sávra.
- **11.3.5** Napi/havi migrációs egyenleg (+beköltözők / -elvándorlók) megjelenítése.
#### 11.4 Játékos-visszajelzés és tanácsadó (`EconomyAdvisor.cs`)
- **11.4.1** Rövid, érthető gazdasági tippek (pl. „A gyakori adóváltoztatás riasztja a befektetőket”).
- **11.4.2** Adópolitika-módosítás előtti becsült hatás (zöld/piros nyilak, várható bizalom- és bevételhatás).
- **11.4.3** Havi „Polgármesteri összefoglaló” a 2–3 legfontosabb gazdasági eseményről.
- **11.4.4** „Adócsökkentési ünnep” / „Beruházási boom” pozitív események.
- **11.4.5** Opcionális „Tüntetés / elégedetlenség” figyelmeztetés extrém megszorításnál.
#### 11.5 Adóbejelentési előrejelzés (Grace Period / Előre bejelentett váltás)
- **11.5.1** Opcionális „Alkalmazás következő hónaptól” gomb az azonnali napi váltás mellett.
- **11.5.2** Előre bejelentett (hónapfordulóra időzített) adóváltoztatás 50%-kal kisebb bizalmi sokkot okoz.
- **11.5.3** Ütemezett politika-módosítások listája (módosítható vagy visszavonható a hónapfordulóig).
- **11.5.4** Játékos jutalmazása a kiszámítható, előre tervezett költségvetési politikáért.
- **11.5.5** Azonnali napi váltás továbbra is bármikor elérhető vészhelyzeti vagy gyors finomhangoláshoz.
#### 11.6 Rétegspecifikus migrációs csatornák
- **11.6.1** Külön vonzóerő-számítás alacsony, közepes és magas jövedelmű (képzett) háztartásokra.
- **11.6.2** „Agyelszívás” (brain drain) jelenség, ha a felső SZJA-sáv extrém magas (>50%) és az oktatás gyenge.
- **11.6.3** Alacsony lakhatási költség + olcsó élelmiszer vonzza a fiatal családokat és agrár-munkásokat.
- **11.6.4** Munkahely-korlát: üres munkahelyek nélkül a beköltözés természetesen lelassul.
- **11.6.5** Lakossági összetétel (képzett vs. alap munkaerő) havi alakulásának követése.
#### 11.7 Befektetői várakozások és tőkebeáramlás
- **11.7.1** Tartósan magas (>80) befektetői bizalomnál új, magasabb hozzáadott értékű üzemek jelentkeznek.
- **11.7.2** Vállalkozások „kivárási üzemmódja” magas volatilitás idején (nem zárnak be azonnal, de nem bővítenek).
- **11.7.3** Bizalom-helyreállási görbe: nagy sokk után 60–90 stabil nap kell a teljes regenerációhoz.
- **11.7.4** Szektoronkénti beruházási étvágy jelzése (mezőgazdaság, kereskedelem, ipar).
- **11.7.5** Befektetői bizalom történeti adatsorának mentése grafikonhoz.
#### 11.8 Társadalmi stabilitás és politikai feszültség
- **11.8.1** Elégedetlenségi küszöb (<30% tartósan 2 hónapig) → lakossági tiltakozás figyelmeztetés.
- **11.8.2** Tiltakozás ideiglenes hatása: -10% munkatermelékenység és -5 pont befektetői bizalom.
- **11.8.3** Gyors feloldási módok: adócsökkentés, szolgáltatás-emelés vagy egyszeri szociális támogatás.
- **11.8.4** „Aranykor” bónusz, ha az elégedettség >80% és a bizalom >80% legalább 3 hónapja.
- **11.8.5** Események naplózása a települési krónikába.
#### 11.9 Tanácsadó prioritási és anti-spam motor
- **11.9.1** Tanácsok súlyozása (`Kritikus`, `Figyelmeztetés`, `Javaslat`, `Pozitív`), egyszerre max. 3 aktív üzenet.
- **11.9.2** Ismétlődés-gátló (cooldown): ugyanaz a tipp nem ugrik fel naponta újra.
- **11.9.3** Kontextus-érzékenység: csak olyan adónemről ad tippet, amely az aktuális sablonban aktív.
- **11.9.4** Kattintható ugrópont: a tanácsra kattintva a megfelelő adócsúszkára vagy fülre ugrik a panel.
- **11.9.5** Tanácsadó elnémítása / szűrése a beállításokban.
#### 11.10 Volatilitás és migráció tesztek
- **11.10.1** Napi adóugráltatás → halmozódó bizalomcsökkenés unit teszt.
- **11.10.2** 30/90 napos stabilitás → bizalom-regeneráció és előre bejelentett váltás (50% sokk) tesztje.
- **11.10.3** Magas vs. alacsony vonzóerő és rétegspecifikus (brain drain) migrációs tesztje.
- **11.10.4** Finomhangolás (<1%) tolerancia- és társadalmi feszültség-küszöb tesztje.
- **11.10.5** Tanácsadó prioritási sorrendjének és anti-spam cooldownjának ellenőrzése.

### 12. Fázis — Közszolgáltatások finanszírozása és lakossági elégedettség
#### 12.1 Adó vs. Szolgáltatás arány (`ValueForMoneyModel.cs`)
- **12.1.1** A lakosok nem önmagában az adót, hanem az „adózás / kapott szolgáltatás” arányt értékelik.
- **12.1.2** Skandináv/EU modell: magasabb adó + kiváló iskola/rendelő/park = magas elégedettség.
- **12.1.3** Alacsony adós modell: kevés adó + alap szolgáltatások = szintén működőképes egyensúly.
- **12.1.4** Magas adó + rossz szolgáltatások = gyors elégedetlenség, feketegazdaság és elvándorlás.
- **12.1.5** „Közpénz-hatékonyság” (Value for Money) mutató megjelenítése.
#### 12.2 Oktatás és munkaerő-minőség (`EducationEconomyModel.cs`)
- **12.2.1** Iskola finanszírozása fokozatosan növeli a képzett lakosok arányát (%).
- **12.2.2** Képzettebb lakosok magasabb bért, nagyobb fogyasztást és több SZJA-t termelnek.
- **12.2.3** Magasabb hozzáadott értékű üzemek csak megfelelő oktatási szinttel nyílnak meg.
- **12.2.4** Oktatás alulfinanszírozásának késleltetett (több hónapos) hatása a munkaerőre.
- **12.2.5** Oktatási költség / fő és megtérülési mutató számítása.
#### 12.3 Egészségügy, biztonság és zöldterület
- **12.3.1** Rendelő/kórház növeli a munkaképességet, csökkenti a betegszabadságot és növeli az elégedettséget.
- **12.3.2** Tűzoltóság csökkenti a tűzesetek és ipari balesetek gazdasági kárát.
- **12.3.3** Rendőrség mérsékli a feketegazdaságot, növeli a biztonságérzetet és a befektetői bizalmat.
- **12.3.4** Parkok és zöldterületek kompenzálják az ipari szennyezést és növelik a telekértéket.
- **12.3.5** Szolgáltatások fenntartási költségének és kapacitásának skálázódása a lakosságszámmal.
#### 12.4 Elégedettség-összetevők (`HappinessBreakdown.cs`)
- **12.4.1** Súlyozott összeg: adóteher (25%), szolgáltatások (30%), munka/bér (20%), környezet (15%), stabilitás (10%).
- **12.4.2** Részletes, átlátható lebontás a UI-ban (pontosan mi javít és mi ront az elégedettségen).
- **12.4.3** Évszakos hatások (téli fűtés/áramellátás és vízellátás különösen nagy súllyal esik latba).
- **12.4.4** Helyi élelmiszer-ellátottság (a farm termelése) elégedettségi és árstabilitási bónusza.
- **12.4.5** Történeti elégedettség-görbe tárolása (24 hónap).
#### 12.5 Szolgáltatás-lefedettség és zsúfoltság (`ServiceCoverageModel.cs`)
- **12.5.1** Épületenkénti kapacitás (pl. 1 iskola = 150 lakos, 1 rendelő = 200 lakos) vs. aktuális lakosság.
- **12.5.2** Túlterheltség (>100% kihasználtság) fokozatosan csökkenti a szolgáltatás minőségét.
- **12.5.3** Finanszírozási csúszka (50%–150%) és fizikai kapacitás szorzata adja a tényleges lefedettséget.
- **12.5.4** Hiányzó közszolgáltatás-figyelmeztetés, ha a település kinőtte a jelenlegi intézményeket.
- **12.5.5** Lefedettségi százalékok (`Oktatás: 88%`, `Egészségügy: 100%`) megjelenítése.
#### 12.6 Közmű-ellátottság gazdasági hatása
- **12.6.1** Áram- vagy vízhiány azonnali, erős elégedettség- és termelékenység-esést okoz.
- **12.6.2** Megbízható (100%-os) közműhálózat alapfeltétele a befektetői bizalomnak.
- **12.6.3** Közmű-karbantartás alulfinanszírozása növeli az üzemzavarok valószínűségét.
- **12.6.4** Megújuló energia arányának pozitív hatása a környezeti elégedettségre.
- **12.6.5** Közmű-minőség mutató beépítése a `HappinessBreakdown`-ba.
#### 12.7 Szociális védőháló és jövedelmi rétegek elégedettsége
- **12.7.1** Külön elégedettségi érték számítása az alacsony, közepes és magas jövedelmű rétegre.
- **12.7.2** Munkanélküli segély / szociális támogatás csökkenti a szegényebb réteg elégedetlenségét.
- **12.7.3** Túl magas szociális kiadás költségvetési terhet okoz (egyensúlyi döntés a játékosnak).
- **12.7.4** Lakossági átlagos elégedettség a rétegek létszámmal súlyozott átlaga.
- **12.7.5** Rétegenkénti elégedettség megjelenítése tooltipben.
#### 12.8 Közpénz-hatékonyság és skálagazdaságosság
- **12.8.1** Nagyobb településnél (Város) enyhe skálagazdaságosság csökkenti az egy főre jutó alap-adminisztrációt.
- **12.8.2** Túl gyors növekedésnél (infrastruktúra lemaradása) átmeneti hatékonyság-csökkenés.
- **12.8.3** Adóbevételek elosztási diagramja (melyik közszolgáltatásra hány % megy el).
- **12.8.4** „Pazarlás” figyelmeztetés, ha egy szolgáltatás 150%-on fut kihasználatlan kapacitással.
- **12.8.5** Hatékonysági mutató beépítése az éves értékelésbe.
#### 12.9 Évszakos és farm-integrációs visszacsatolás
- **12.9.1** Télen az áram/fűtés és élelmiszer-készlet súlya átmenetileg megemelkedik.
- **12.9.2** Tavaszi/nyári park- és zöldterület-bónusz az elégedettségre.
- **12.9.3** Helyi farm által biztosított friss élelmiszer csökkenti a lakossági megélhetési költséget.
- **12.9.4** Élelmiszerhiány esetén import-felár jelenik meg, ami növeli a helyi árszínvonalat.
- **12.9.5** Szezonális elégedettség-összefoglaló a havi jelentésben.
#### 12.10 Szolgáltatás-gazdaság tesztek
- **12.10.1** Skandináv (magas adó + jó szolgáltatás) és alacsony adós modell életképességi tesztje.
- **12.10.2** Magas adó + 0 szolgáltatás elégedetlenségi és elvándorlási tesztje.
- **12.10.3** Oktatás → magasabb bér → több SZJA körforgás többéves tesztje.
- **12.10.4** Szolgáltatás-kapacitás túlterheltség és téli közműhiány tesztje.
- **12.10.5** Elégedettség-összetevők súlyainak pontos 100%-os (1.0) összeg-ellenőrzése.

### 13. Fázis — Gazdasági és adópanel UI (csúszkák, sáv-szerkesztő, grafikonok)
#### 13.1 Fő gazdasági áttekintő fül (`EconomyPanel.tscn`)
- **13.1.1** Napi befolyó adó, havi becsült egyenleg, pénznem és hitelminősítés fejléc (az eredeti webes UI stílusában).
- **13.1.2** 4 fő mutatókártya: Elégedettség, Befektetői bizalom, Infláció, Feketegazdaság.
- **13.1.3** Sablonválasztó gombok: `Magyarország (Ft)`, `EU (€)`, `USA (\$)`, `Egyedi`.
- **13.1.4** Bevételek vs. kiadások átlátható, arányos sávdiagramja.
- **13.1.5** Gyors figyelmeztetések és polgármesteri tanácsadó doboz.
#### 13.2 Napi adókulcs-csúszkák és SZJA sáv-szerkesztő (`TaxEditorTab.cs`)
- **13.2.1** Csúszkák és pontos számbeviteli mezők: ÁFA/Sales Tax, Élelmiszer-ÁFA, Luxusadó, TAO, HIPA, Ingatlanadó, Zöld adó.
- **13.2.2** Vizuális SZJA sáv-szerkesztő: sáv hozzáadása, törlése, jövedelemhatár és % állítása.
- **13.2.3** Azonnali előnézet: várható napi bevétel, elégedettség- és bizalomváltozás mentés előtt.
- **13.2.4** „Alkalmaz most”, „Alkalmaz hónapfordulón” és „Visszaállítás” gombok (véletlen sokk elkerülésére).
- **13.2.5** Adó-volatilitás mérő („Stabil” / „Óvatosan” / „Túl gyakori váltás”).
#### 13.3 Költségvetés és kötvény fül (`BudgetBondsTab.cs`)
- **13.3.1** Szolgáltatások finanszírozási csúszkái (50%–150%) élő költség- és lefedettség-kijelzéssel.
- **13.3.2** Támogatások, adókedvezmények és adóellenőrzési szint ki/be kapcsolói.
- **13.3.3** Kötvénykibocsátó kalkulátor, aktív kötvények listája és egygombos előtörlesztés.
- **13.3.4** Havi zárt kimutatások lapozója (előző 24 hónap és éves összefoglalók visszanézése).
- **13.3.5** Részletes adónemenkénti és szektoronkénti táblázat.
#### 13.4 Vektoros grafikonok (`ChartControl.cs`)
- **13.4.1** Saját, könnyű Godot `Control._Draw()` alapú vonal- és oszlopdiagram (külső plugin nélkül).
- **13.4.2** 24 hónapos bevétel / kiadás / nettó egyenleg görbe.
- **13.4.3** Infláció, befektetői bizalom, GDP és lakossági elégedettség trendgrafikon.
- **13.4.4** Egér-rámutatásos (hover) érték-tooltip a grafikonpontokon.
- **13.4.5** Reszponzív elrendezés desktopra és későbbi Android kijelzőre.
#### 13.5 Vizuális egységesség a webes alapfelülettel (`EconomyThemeBridge.cs`)
- **13.5.1** Színpaletta, betűtípus, panel-keretek és gombstílusok átvétele az eredeti `css/style.css`-ből.
- **13.5.2** Egységes zöld (többlet/javulás), sárga (figyelmeztetés) és piros (hiány/romlás) szemantikus színek.
- **13.5.3** Tiszta, nem túlzsúfolt kártya-elrendezés, összecsukható részletező szekciókkal.
- **13.5.4** Ikonok és jelvények egységes méretezése a fő HUD-dal.
- **13.5.5** Sötét/világos kontraszt ellenőrzése a jó olvashatóságért.
#### 13.6 ViewModel és reaktív adatkötés (`EconomyViewModel.cs`)
- **13.6.1** A UI nem számol gazdasági képleteket: minden adatot az `EconomyViewModel` készít elő.
- **13.6.2** Piszkozat (draft) `TaxPolicy` kezelése a csúszkák húzása közben, hogy a szimuláció csak „Alkalmaz” után változzon.
- **13.6.3** Esemény-alapú frissítés (csak `DailyTaxCollected`, `MonthlyReportClosed` vagy piszkozat-váltás esetén).
- **13.6.4** Debounce / throttle az előnézet-számításra gyors csúszkahúzás közben.
- **13.6.5** Tiszta életciklus-kezelés (`Dispose` / leiratkozás eseményekről panel bezárásakor).
#### 13.7 Interaktív tooltip-rendszer és képlet-magyarázat
- **13.7.1** Minden fő mutató fölé húzva az egeret megjelenik az összetevők pontos bontása.
- **13.7.2** Laffer-pozíció, hitelminősítés és vállalkozói klíma érthető, játékosbarát magyarázata.
- **13.7.3** SZJA-sávoknál példaszámítás megjelenítése (pl. „300 000 Ft bérnél effektív adó: 18,3%”).
- **13.7.4** Sablon-gomboknál összehasonlító előnézet tooltip a váltás előtt.
- **13.7.5** Érintőképernyőn (Android) hosszú nyomással vagy „i” ikonnal nyitható magyarázat.
#### 13.8 Billentyűzet-navigáció és hozzáférhetőség
- **13.8.1** Gyorsbillentyű (`F4` vagy `E`) a gazdasági panel megnyitásához/bezárásához, `Esc` a bezáráshoz.
- **13.8.2** `Tab` / nyílbillentyűk támogatása a csúszkákon és számbeviteli mezőkön.
- **13.8.3** Színvak-barát jelölések (nyilak `▲`/`▼` és ikonok a színek mellett).
- **13.8.4** Skálázható betűméret támogatása kisebb és nagyobb képernyőkhöz.
- **13.8.5** Megerősítő párbeszédablak nagy hatású műveletekhez (sablonváltás, kötvénykibocsátás, csődvédelem).
#### 13.9 Sablon-kezelő és havi jelentés felugró ablak
- **13.9.1** Falu szint elérésekor megjelenő letisztult „Válassz adórendszert” indító ablak (HU / EU / USA).
- **13.9.2** Egyedi sablonok mentése, betöltése, törlése és vágólapos JSON export/import párbeszédablak.
- **13.9.3** Hónap végén nem tolakodó toast értesítés; kattintásra megnyílik a friss `MonthlyTaxReport`.
- **13.9.4** Éves összefoglaló kártya az évfordulón (opcionálisan kikapcsolható).
- **13.9.5** Nyomtatás/export gomb debug módban a CSV egyensúly-adatokhoz.
#### 13.10 UI használhatósági és teljesítmény-teszt
- **13.10.1** Összes csúszka, számbeviteli mező és SZJA sáv-szerkesztő működése egérrel és billentyűzettel.
- **13.10.2** Sablonváltás azonnali pénznem-frissítése minden számon, táblázaton és grafikonon.
- **13.10.3** Grafikon-rajzolás 0, 1, 12 és 24 hónapnyi adattal (nincs osztás nullával vagy kilógó felirat).
- **13.10.4** Nyelvváltás (HU/EN) ellenőrzése az összes gazdasági fülön és tooltipben.
- **13.10.5** 60 FPS megtartása nyitott gazdasági panel és élő grafikonok mellett is.

### 14. Fázis — Mentés, szerializáció, egyensúly-tesztek és 5-stratégiás szimuláció
#### 14.1 Teljes gazdasági állapot mentése (`EconomySaveCodec.cs`)
- **14.1.1** `TaxPolicy` (sávokkal, sablonnal, pénznemmel, ütemezett váltásokkal) JSON szerializációja.
- **14.1.2** Aktív/lezárt kötvények, havi gyűjtő, 24 hónapos és 10 éves előzmény mentése.
- **14.1.3** Makro-mutatók (bizalom, infláció, volatilitási ablak, feketegazdaság, veszteségelhatárolás) mentése.
- **14.1.4** Verziókezelés (`SchemaVersion`) és biztonságos migráció régebbi `CityStrategy` mentésekből.
- **14.1.5** Round-trip teszt (mentés → betöltés → 100%-ban azonos következő napi eredmény).
#### 14.2 5-stratégiás gazdasági szimulációs teszt (`EconomyBalanceTests.cs`)
- **14.2.1** **HU alapstratégia** (15% SZJA, 27% ÁFA, 9% TAO) 5 éves szimuláció.
- **14.2.2** **EU progresszív stratégia** (többkulcsos SZJA + magas szolgáltatás) 5 éves szimuláció.
- **14.2.3** **USA ingatlanadós stratégia** (0% ÁFA, erős Property Tax) 5 éves szimuláció.
- **14.2.4** **Extrém túladóztató stratégia** (Laffer-visszaesés, feketegazdaság és elvándorlás ellenőrzése).
- **14.2.5** **Kaotikus napi adóugráltató stratégia** (bizalomvesztés és lassulás ellenőrzése).
#### 14.3 Finomhangolási paraméterek külső JSON-ban (`EconomyConfig.cs`)
- **14.3.1** Laffer-csúcs, inflációs súlyok, volatilitási és migrációs konstansok kiemelése `EconomyConfig`-ba.
- **14.3.2** Opcionális mod-felülírás támogatása (`user://mods/economy.json`) szigorú validációval.
- **14.3.3** Egyensúly-napló (CSV export) többéves tesztfutások elemzéséhez.
- **14.3.4** Automatikus teszt-assert, ha bármelyik alap-stratégia csődbe megy vagy irreálisan elszáll.
- **14.3.5** Nehézségi szintek (`Könnyű` / `Normál` / `Nehéz`) szorzóinak hangolása.
#### 14.4 Edge-case és hibatűrési tesztek
- **14.4.1** 0 lakos / 0 vállalkozás esete (Falu indulásának első napja).
- **14.4.2** Minden adó 0%-ra állítva (bevételek 0, kiadások futnak, hitel/csőd út ellenőrzése).
- **14.4.3** Hónap közbeni sablonváltás + pénznemváltás + aktív kötvények együttes tesztje.
- **14.4.4** Nagyon hosszú (20+ játékéves) futás túlcsordulás- és memóriaszivárgás-tesztje.
- **14.4.5** Párhuzamos `dotnet test` futási idő < 5 másodperc.
#### 14.5 Sérült mentésfájlok és migrációs tesztek
- **14.5.1** Hiányzó mezők (pl. régi mentés gazdasági blokk nélkül) automatikus alapértelmezett feltöltése.
- **14.5.2** Sérült vagy kézzel átírt JSON értékek (pl. `ÁFA = -50%` vagy `999%`) biztonságos szanálása.
- **14.5.3** Ismeretlen jövőbeli `SchemaVersion` esetén kulturált figyelmeztetés, összeomlás nélkül.
- **14.5.4** Mentésfájl méretének ellenőrzése (gazdasági blokk < 50 KB még 10 játékév után is).
- **14.5.5** `ClassicFarm` mentésfájlok 100%-os érintetlenségének ellenőrzése.
#### 14.6 Determinizmus és keresztplatformos egyezőség
- **14.6.1** Azonos seed + azonos játékos-döntések → bitre azonos 5 éves kimenet Linuxon és Windowson.
- **14.6.2** `CultureInfo.InvariantCulture` használata minden JSON-szerializációnál (nincs vessző/pont hiba).
- **14.6.3** `decimal` alapú számítások védelme a lebegőpontos eltérések ellen.
- **14.6.4** Replay-teszt: rögzített 365 napos parancssor visszajátszása és hash-ellenőrzése.
- **14.6.5** Időzóna- és rendszer-locale-függetlenség igazolása.
#### 14.7 Teljesítmény-benchmark és allokáció-mérés
- **14.7.1** Napi tick (`CollectDailyTaxes` + `EconomySim.StepDay`) benchmark 1000 napos ciklusban.
- **14.7.2** Célidő: < 0,2 ms/nap átlagosan gyengébb CPU-n (i3-4170) is.
- **14.7.3** Heap-allokáció mérése napi tick közben (közel 0 byte/nap GC-nyomás nélkül).
- **14.7.4** Havi zárás és 24 hónapos előzmény-frissítés < 1 ms.
- **14.7.5** `EconomySaveCodec` szerializáció/deszerializáció < 5 ms.
#### 14.8 Nehézségi szintek és játékmód-mátrix ellenőrzése
- **14.8.1** Könnyű mód: enyhébb volatilitási sokk, kedvezőbb kamatok, nagyobb pályázatok.
- **14.8.2** Normál mód: kiegyensúlyozott, valósághű gazdasági visszacsatolás.
- **14.8.3** Nehéz mód: szigorúbb Laffer-görbe, gyorsabb feketegazdaság, drágább hitel.
- **14.8.4** Mind a 3 nehézségi szint ellenőrzése az 5-stratégiás szimulátorban.
- **14.8.5** Sandbox / „Korlátlan pénz” mód biztonságos együttműködése a gazdasági panellel.
#### 14.9 Képlet-dokumentáció és egyensúly-riport
- **14.9.1** Minden fő képlet (SZJA, Laffer, infláció, bizalom, migráció, annuitás) tömör leírása mellékletben.
- **14.9.2** 5-stratégiás szimuláció fő mutatóinak összehasonlító táblázata.
- **14.9.3** XML doc kommentek minden publikus gazdasági osztályon, interfészen és metóduson.
- **14.9.4** Moddereknek szóló rövid leírás az `economy.json` paramétereiről.
- **14.9.5** Ismert korlátok és későbbi bővítési pontok (v1.1+) rögzítése.
#### 14.10 Kódminőség és kapu-ellenőrzés
- **14.10.1** Nulla fordítási figyelmeztetés (`TreatWarningsAsErrors` kompatibilis).
- **14.10.2** Tiszta, figyelmeztetésmentes `dotnet build` és `dotnet test` a teljes megoldásra.
- **14.10.3** Kódlefedettség (code coverage) ellenőrzése a `City/Economy` névtérben (cél > 85%).
- **14.10.4** Függőségi gráf ellenőrzése: nincs tiltott hivatkozás `Godot` vagy `Sim` irányba.
- **14.10.5** Code review ellenőrzőlista lezárása.

### 15. Fázis — Integráció, lokalizáció (HU/EN), optimalizálás és végső finomhangolás
#### 15.1 Teljes lokalizáció (HU / EN)
- **15.1.1** Összes adónem (SZJA/Income Tax, ÁFA/VAT, Sales Tax, TAO/Corporate Tax, HIPA, Property Tax, Green Tax) pontos fordítása.
- **15.1.2** Makro-mutatók, figyelmeztetések, események és polgármesteri tanácsok HU/EN szövegei.
- **15.1.3** Havi/éves kimutatás, kötvény-panel és tooltip magyarázatok HU/EN nyelven.
- **15.1.4** Pénznem-, százalék- és számformázás ellenőrzése mindkét nyelven.
- **15.1.5** 100%-os HU/EN kulcs-paritás automatizált teszt (nincs hiányzó vagy üres fordítás).
#### 15.2 Végleges integráció a fő játékba
- **15.2.1** Falu szint elérésekor (első áram ÉS víz közmű) felugró bevezető ablak az adórendszer-választáshoz.
- **15.2.2** Gyors-hozzáférés gomb és élő napi egyenleg-jelző a HUD-on (csak Falu szinttől látható).
- **15.2.3** Havi zárás, kötvénykibocsátás és riasztások összekapcsolása a hangrendszerrel (finom kassza/papír hang).
- **15.2.4** Teljes `ClassicFarm` ↔ `CityStrategy` elkülönítés végső ellenőrzése.
- **15.2.5** Játékos-visszajelzés alapján az alapértelmezett görbék és küszöbök finomhangolása.
#### 15.3 Optimalizálás (Desktop + Android)
- **15.3.1** Napi elszámolás CPU-idejének mérése éles játékban (< 0,2 ms i3-4170-en).
- **15.3.2** Grafikon-újrarajzolás csak adatváltozáskor (dirty flag, ne minden képkockán).
- **15.3.3** Mobil kijelzőn görgethető, érintésbarát (min. 44px célpontú) adópanel elrendezés.
- **15.3.4** Memóriaszivárgás-mentesség ellenőrzése 50x panelnyitás/zárás és jelenetváltás után.
- **15.3.5** Alacsony felbontású (1280×720) és szélesvásznú (2560×1440) tesztelés túlcsorduló szövegek nélkül.
#### 15.4 Játékmeneti végigjátszás-teszt
- **15.4.1** Teljes végigjátszás: Tanya → első áram+víz → Falu (HU sablon) → Város.
- **15.4.2** Teljes végigjátszás EU progresszív sablonnal, sáv-szerkesztéssel és napi finomhangolással.
- **15.4.3** Teljes végigjátszás USA ingatlanadós sablonnal és Sales Tax módosítással.
- **15.4.4** Szándékos kötvény-felvétel, túlterhelés, csődvédelem, majd kilábalás kipróbálása.
- **15.4.5** Mentés/betöltés minden korszakban és hónap közbeni sablonváltás után hiba nélkül.
#### 15.5 Játékos-bevezető (Onboarding) és segédletek
- **15.5.1** Rövid, 3 lépéses, átugorható bemutató a Falu szint elérésekor (Adók, Költségvetés, Bizalom).
- **15.5.2** Kontekstuális „Miért csökken a bizalom?” / „Mi az a Laffer-hatás?” súgókártyák.
- **15.5.3** Kezdőbarát alapértelmezések: az alap HU/EU/USA sablonok azonnali, stabil növekedést adnak.
- **15.5.4** „Visszaállítás gyári sablonra” vészmentő gomb, ha a játékos elállította az egyedi kulcsokat.
- **15.5.5** Súgó újranézhetősége a gazdasági panel `?` gombjával.
#### 15.6 Hang- és vizuális visszajelzések finomhangolása
- **15.6.1** Finom, nem zavaró hangok: adópolitika alkalmazása, havi jelentés zárása, kötvény kifizetése.
- **15.6.2** Vizuális kiemelés (rövid pulzálás) a HUD-on, ha új havi mérleg vagy figyelmeztetés érkezett.
- **15.6.3** Animált szám-átmenet vagy tiszta frissítés az egyenleg-kijelzőn (beállításokban kikapcsolható).
- **15.6.4** Hangerő-integráció a fő játék SFX beállításával.
- **15.6.5** Zavaró spam-hangok tiltása 4x/8x gyorsított sebességnél.
#### 15.7 Telemetria-mentes diagnosztika és hibajelentő támogatás
- **15.7.1** 100%-ban offline működés (nincs külső hálózati hívás vagy telemetria).
- **15.7.2** „Gazdasági pillanatkép másolása” debug gomb (anonim JSON kivonat hibajelentéshez).
- **15.7.3** Strukturált hibanapló (`user://logs/economy.log`) csak hiba/figyelmeztetés esetén.
- **15.7.4** Naplófájl-rotáció (max. 1 MB), hogy ne növekedjen végtelenül.
- **15.7.5** Reprodukciós seed kiírása a diagnosztikai nézetben.
#### 15.8 Keresztplatformos build- és füstteszt (Linux / Windows)
- **15.8.1** Linux x64 Godot export + `dotnet publish` ellenőrzése a gazdasági modullal.
- **15.8.2** Windows x64 build és pénznem-karakterek (`Ft`, `€`, `\$`) betűtípus-megjelenítésének ellenőrzése.
- **15.8.3** `user://tax_presets.json` és mentésfájlok útvonal-kezelése mindkét operációs rendszeren.
- **15.8.4** Friss telepítés (üres `user://` könyvtár) indítási füsttesztje.
- **15.8.5** Régi mentésről való frissítés füsttesztje.
#### 15.9 Dokumentáció és közösségi visszajelzés előkészítése
- **15.9.1** `CHANGELOG.md` és fő projekt `README.md` frissítése az Adózási és Gazdasági Modullal.
- **15.9.2** `TAX_ECONOMY_PLAN.md` státusz-frissítése a megvalósított fázisokkal.
- **15.9.3** Rövid játékos-útmutató a HU / EU / USA adórendszerek különbségeiről.
- **15.9.4** Egyensúly-visszajelző issue sablon létrehozása tesztelőknek.
- **15.9.5** Következő verzió (v1.1: kereskedelmi vámok, régiós exportkvóták) backlog rögzítése.
#### 15.10 Kiadási lezárás és végső ellenőrzés
- **15.10.1** Összes automatizált unit, integrációs és 5-stratégiás teszt 100%-os zöld futása.
- **15.10.2** Nulla nyitott kritikus vagy magas prioritású hiba a gazdasági modulban.
- **15.10.3** Végső teljesítmény-, memória- és UI-ellenőrzés lezárása.
- **15.10.4** Végső merge és verzió-tag (`v1.0-economy`) előkészítése a `Linux/Windows` NextGen ágon.
- **15.10.5** Adózási és Gazdasági Modul **v1.0 kész** állapotának hivatalos rögzítése.
