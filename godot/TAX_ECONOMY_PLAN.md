# Adózási és Gazdasági Modul Terv (HU / EU / USA + Többkulcsos Adózás)

## Cél

Az alapjáték (Fázis 1–10) átemelése után, a **Tanya → Falu → Város** fejlődési ívhez illeszkedve egy tiszta, Godot-független C# **Adózási és Gazdasági modul** (`godot/src/City/Economy/`) kialakítása.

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
> - **Elkülönítés:** A teljes modul a `godot/src/City/Economy/` névtérben él, így a `ClassicFarm` mód és a `godot/src/Sim/` teljesen független marad tőle.
> - **Felület (UI) egységessége:** A játék alapfelülete egyelőre **az eredeti webes projekt felületének** (`reference/index.html`, `css/style.css`, `js/ui.js`) hű átemelése; a gazdasági és adópanel (`EconomyPanel`) is pontosan ennek az elrendezéséhez, színpalettájához és vizuális stílusához igazodik.

---

## Modul-architektúra

```mermaid
flowchart LR
    Preset["TaxPresets (HU / EU / USA / Custom)"] --> Policy["TaxPolicy (Sávok, ÁFA, TAO, Helyi adók)"]
    UI["Ui/EconomyPanel (Napi csúszkák, sáv-szerkesztő, grafikonok)"] -->|Napi módosítás| Policy
    Policy --> Engine["TaxEngine (Progresszív számítás, napi beszedés)"]
    Sim["FarmSim / CitySim (Lakosság, vállalkozások, piac)"] --> Engine
    Engine --> Budget["BudgetManager (Bevételek, kiadások, hitelek/kötvények)"]
    Engine --> Macro["EconomySim (Elégedettség, Laffer-hatás, bizalom, infláció)"]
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

## Részletes 15 Fázisú Fejlesztési Terv (15 × 5 × 5)

### 1. Fázis — Adómodell alapok, adattípusok és elkülönített `City/Economy` architektúra
#### 1.1 Névtér és modulhatárok
- **1.1.1** `godot/src/City/Economy/` könyvtár és `ThimbleAcres.City.Economy` névtér létrehozása.
- **1.1.2** Godot-függetlenség rögzítése (`using Godot;` tilos, tiszta .NET 8 C#).
- **1.1.3** Interfészek definiálása a `CityModule` és `FarmSim` közötti tiszta kommunikációhoz.
- **1.1.4** `GameMode.ClassicFarm` esetén a gazdasági modul teljes kikapcsolhatóságának biztosítása.
- **1.1.5** Összes numerikus számítás `decimal` vagy determinisztikus `double` pontosságának rögzítése.
#### 1.2 Alap adattípusok (`TaxModels.cs`)
- **1.2.1** `TaxSystemPreset` enum (`Hungary`, `EuProgressive`, `UsaFederalLocal`, `Custom`).
- **1.2.2** `CurrencyType` enum (`Huf`, `Eur`, `Usd`) és formázási metaadatok.
- **1.2.3** `TaxBracket` record (`MinIncome`, `MaxIncome`, `RatePercent`) a progresszív sávokhoz.
- **1.2.4** `TaxPolicy` osztály az összes adókulcs, sáv és kedvezmény tárolására.
- **1.2.5** `TaxLedgerEntry` és `MonthlyTaxReport` rekordok az elszámoláshoz.
#### 1.3 Validáció és korlátok (`TaxValidator.cs`)
- **1.3.1** Adókulcsok biztonságos tartományának (0%–85%) ellenőrzése.
- **1.3.2** Progresszív sávok folytonosságának és átfedés-mentességének validálása.
- **1.3.3** Automatikus sáv-rendezés növekvő jövedelemhatár szerint.
- **1.3.4** Negatív vagy `NaN` értékek kiszűrése minden bemeneten.
- **1.3.5** Alapértelmezett fallback politika sérült adat esetén.
#### 1.4 Események és naplózás (`EconomyEvents.cs`)
- **1.4.1** `PolicyChanged` esemény (melyik kulcs változott, mennyivel, melyik napon).
- **1.4.2** `DailyTaxCollected` esemény a napi kasszába érkező bontott bevételről.
- **1.4.3** `MonthlyReportClosed` esemény a havi részletes kimutatáshoz.
- **1.4.4** `MacroAlert` esemény (pl. inflációs ugrás, bizalomvesztés, feketegazdaság).
- **1.4.5** `BudgetWarning` esemény (hiány, kötvény lejárat, csődközeli állapot).
#### 1.5 Alap xUnit tesztcsomag előkészítése
- **1.5.1** `TaxModelsTests.cs` létrehozása a `godot/tests/` projektben.
- **1.5.2** `TaxValidator` szélsőérték-tesztek (átfedő sávok, 0%, 100%, negatív).
- **1.5.3** `TaxPolicy` mély másolás (deep clone) és összehasonlítás tesztje.
- **1.5.4** Esemény-elsütés sorrendjének ellenőrzése.
- **1.5.5** `ClassicFarm` függetlenségi teszt (nulla referencia `Sim/` irányból).

### 2. Fázis — Ország-sablonok (HU / EU / USA) és pénznem-kezelés
#### 2.1 Magyarország (`HU`) sablon (`TaxPresets.cs`)
- **2.1.1** Egykulcsos SZJA alapérték (15%) és opcionális 2. sáv előkészítése.
- **2.1.2** ÁFA 27% + kedvezményes élelmiszer 5% + közepes 18% kulcsok.
- **2.1.3** Alacsony TAO (9%) és helyi iparűzési adó (HIPA 2%).
- **2.1.4** Mérsékelt építményadó (0,5%) és őstermelői kedvezmény.
- **2.1.5** `Ft` pénznem és magyar kerekítési szabályok.
#### 2.2 EU Progresszív (`EU`) sablon
- **2.2.1** 4-kulcsos progresszív SZJA (0% / 20% / 35% / 45%) sávhatárokkal.
- **2.2.2** ÁFA 20% + kedvezményes élelmiszer 7% kulcs.
- **2.2.3** Közepes vállalati adó (TAO 22%) és helyi adó (1%).
- **2.2.4** Zöld adó (Green Tax) és megújuló energia támogatási alapérték.
- **2.2.5** `€` pénznem és tizedes formázás.
#### 2.3 USA Modell (`USA`) sablon
- **2.3.1** Progresszív szövetségi jövedelemadó (10% / 12% / 22% / 32%).
- **2.3.2** ÁFA nélküli helyi Sales Tax (alap 7%, 0–10% tartomány).
- **2.3.3** Vállalati adó (21%) és erős helyi ingatlanadó (Property Tax 2,2%).
- **2.3.4** Vállalkozásbarát alacsony helyi iparűzési teher.
- **2.3.5** `\$` pénznem és amerikai formázás.
#### 2.4 Egyedi (`Custom`) mód és sablonváltás
- **2.4.1** Bármely sablon egyetlen kattintással történő betöltése.
- **2.4.2** Kulcs módosításakor automatikus `Custom` jelölés (eredeti sablon megjegyzésével).
- **2.4.3** Pénznem-váltás kezelése sablonváltáskor (vizuális átváltási arány és konzisztens árak).
- **2.4.4** Sablon-előnézet számítása: várható havi bevétel és elégedettségi hatás.
- **2.4.5** Saját elmentett adósablonok tárolása (`user://tax_presets.json`).
#### 2.5 Sablon és pénznem tesztek
- **2.5.1** Mind a 3 gyári sablon validátor-ellenőrzése.
- **2.5.2** Pénznem-formázás tesztelése HU és EN nyelven (`Ft`, `€`, `\$`).
- **2.5.3** Sablonváltás utáni bevétel-arányosság ellenőrzése.
- **2.5.4** Custom módosítás és visszaállítás tesztje.
- **2.5.5** JSON export/import teszt egyedi sablonokra.

### 3. Fázis — Többkulcsos (progresszív) jövedelemadó (SZJA) motor
#### 3.1 Sávonkénti progresszív számítás (`IncomeTaxCalculator.cs`)
- **3.1.1** Marginális adózás: magasabb kulcs csak a sávhatár feletti részre vonatkozik.
- **3.1.2** Adómentes minimálbér-sáv (0%-os alsó sáv) támogatása.
- **3.1.3** Korlátlan felső sáv (`MaxIncome == null`) pontos kezelése.
- **3.1.4** Egykulcsos mód gyorsított ága (1 elemű sávlista).
- **3.1.5** Tényleges (effektív) adókulcs kiszámítása minden jövedelmi rétegre.
#### 3.2 Lakossági jövedelmi rétegek
- **3.2.1** 3–4 jövedelmi réteg modellezése (alacsony, közepes, magas, vállalkozó).
- **3.2.2** Rétegenkénti átlagbér összekapcsolása az oktatással és munkahelyekkel.
- **3.2.3** Családi és szociális adókedvezmények (opcionális kapcsoló).
- **3.2.4** Őstermelői mentesség a Tanya korszakban.
- **3.2.5** Napi SZJA-alap számítása a foglalkoztatottak száma alapján.
#### 3.3 Sáv-szerkesztő logika
- **3.3.1** Új adósáv hozzáadása (maximum 6 sáv az átláthatóságért).
- **3.3.2** Meglévő sáv törlése és szomszédos határok automatikus összezárása.
- **3.3.3** Sávhatár eltolása validációval.
- **3.3.4** Gyors gombok: „Egykulcsosítás”, „Progresszív sablon”.
- **3.3.5** Sávonkénti várható bevétel-megoszlás kiszámítása.
#### 3.4 Társadalmi hatások
- **3.4.1** Alsó sáv magas adója erősen rontja a szegényebb rétegek elégedettségét.
- **3.4.2** Felső sáv extrém adója fékezi a magas jövedelműek beköltözését.
- **3.4.3** Kiegyensúlyozott progresszív rendszer bónuszt ad a társadalmi stabilitásra.
- **3.4.4** Nettó jövedelem változásának átadása a fogyasztási modellnek.
- **3.4.5** Adóék-mutató megjelenítése a gazdasági panelen.
#### 3.5 SZJA unit tesztek
- **3.5.1** Kézzel kiszámolt 1-, 2-, 4-sávos példák pontos egyezése.
- **3.5.2** Pontosan sávhatárra eső jövedelem tesztje.
- **3.5.3** 0 jövedelem és extrém magas jövedelem tesztje.
- **3.5.4** Effektív adókulcs monotonitás-tesztje.
- **3.5.5** Sáv hozzáadás/törlés folytonossági tesztje.

### 4. Fázis — Forgalmi adó (ÁFA / Sales Tax) és árazási visszacsatolás
#### 4.1 ÁFA és Sales Tax számítás (`SalesTaxCalculator.cs`)
- **4.1.1** Általános ÁFA kulcs (pl. 27% / 20%) alkalmazása ipari és kereskedelmi termékekre.
- **4.1.2** Kedvezményes élelmiszer-ÁFA (pl. 5% / 7%) a helyi farmtermékekre.
- **4.1.3** USA Sales Tax mód (nincs lánc-ÁFA, csak végfogyasztói eladáskor).
- **4.1.4** Külön luxuscikk / jövedéki kulcs (pl. bor, prémium kézműves termék).
- **4.1.5** Napi forgalmi adóbevétel számítása a kereskedelmi forgalomból.
#### 4.2 Fogyasztói árak és kereslet
- **4.2.1** ÁFA-emelés közvetlen megjelenése a bolti árakban.
- **4.2.2** Árrugalmasság: drágább árak → alacsonyabb lakossági fogyasztás.
- **4.2.3** Kedvezményes élelmiszer-ÁFA élénkíti a helyi tanya termékeinek eladását.
- **4.2.4** Határmenti / külső vásárlási szivárgás túl magas ÁFA esetén.
- **4.2.5** Napi fogyasztási kosár index számítása.
#### 4.3 Inflációs kapcsolat
- **4.3.1** Hirtelen ÁFA-emelés egyszeri inflációs lökést okoz.
- **4.3.2** Tartósan magas fogyasztói árak béremelési nyomást keltenek.
- **4.3.3** ÁFA-csökkentés mérsékli az inflációt és növeli az elégedettséget.
- **4.3.4** Infláció hatása az építési és karbantartási költségekre.
- **4.3.5** Havi inflációs mutató (%) kiszámítása és rögzítése.
#### 4.4 ÁFA-visszaigénylés és mezőgazdasági speciális szabályok
- **4.4.1** Új gépek és beruházások ÁFA-visszaigénylése (opcionális).
- **4.4.2** Exportált (külső piacra eladott) termények 0%-os ÁFA-kezelése.
- **4.4.3** Helyi vásár kedvezményes forgalmi adózása.
- **4.4.4** Kisvállalkozói alanyi adómentesség értékhatára.
- **4.4.5** ÁFA-egyenleg átlátható megjelenítése a havi jelentésben.
#### 4.5 Forgalmi adó tesztek
- **4.5.1** ÁFA vs. Sales Tax eltérő működésének unit tesztje.
- **4.5.2** Kedvezményes élelmiszer-kulcs keresletnövelő hatásának tesztje.
- **4.5.3** Inflációs lökés és lecsengés tesztje.
- **4.5.4** 0% ÁFA eset ellenőrzése (nulla bevétel, magas fogyasztás).
- **4.5.5** Kerekítési hibák mentességének ellenőrzése nagy forgalomnál.

### 5. Fázis — Vállalati adó (TAO), HIPA és helyi ingatlanadó (Property Tax)
#### 5.1 Vállalati nyereségadó (`CorporateTaxCalculator.cs`)
- **5.1.1** Üzemek, boltok és vállalkozások napi becsült nyereségének adóztatása.
- **5.1.2** Veszteséges vállalkozások 0 TAO fizetése (nem megy negatívba).
- **5.1.3** Kis- és középvállalkozási kedvezményes sáv.
- **5.1.4** Alacsony TAO (pl. 9%) vonzza az új befektetőket és üzemeket.
- **5.1.5** Túl magas TAO (>35%) vállalkozás-bezáráshoz és elvándorláshoz vezet.
#### 5.2 Helyi iparűzési adó (HIPA)
- **5.2.1** Árbevétel-alapú helyi adó (0%–2% tipikus tartomány, felülírható).
- **5.2.2** Stabilabb bevétel, mint a TAO, de a vékony árrésű üzleteket terheli.
- **5.2.3** Mentesség induló vállalkozásoknak az első évben (opcionális).
- **5.2.4** HIPA összekapcsolása az ipari és kereskedelmi zónák növekedésével.
- **5.2.5** Külön sor a napi és havi költségvetésben.
#### 5.3 Ingatlan- és építményadó (`PropertyTaxCalculator.cs`)
- **5.3.1** Telekérték és épületszint alapú ingatlanadó számítása.
- **5.3.2** Külön kulcs lakó-, kereskedelmi és ipari ingatlanokra (vagy egységes).
- **5.3.3** USA modellben a fő önkormányzati bevételi forrás.
- **5.3.4** Magas ingatlanadó csökkenti a telekérték-növekedést és a beköltözést.
- **5.3.5** Szántóföldek kedvezményes földadó-besorolása.
#### 5.4 Vállalkozói klíma index
- **5.4.1** TAO + HIPA + Property Tax kombinált vállalkozói teher kiszámítása.
- **5.4.2** Közművek és oktatás ellensúlyozzák a magasabb adókat.
- **5.4.3** Új üzletek/üzemek nyitási valószínűségének számítása.
- **5.4.4** Üresedési ráta (bezárt üzletek) követése túlterhelés esetén.
- **5.4.5** Vállalkozói klíma mutató (0–100) megjelenítése.
#### 5.5 Vállalati és ingatlanadó tesztek
- **5.5.1** Nyereséges vs. veszteséges vállalkozás TAO tesztje.
- **5.5.2** HIPA árbevétel-alapú számításának tesztje.
- **5.5.3** Property Tax skálázódása a telekértékkel.
- **5.5.4** USA vs. HU bevételi szerkezet összehasonlító tesztje.
- **5.5.5** Vállalkozói klíma index szélsőérték-tesztjei.

### 6. Fázis — Zöld adók, támogatások, kedvezmények és adómentességek
#### 6.1 Zöld adó és környezetterhelési díj (`GreenTaxCalculator.cs`)
- **6.1.1** Szennyező ipari üzemek és dízel erőművek plusz adóztatása.
- **6.1.2** Zöld adó csökkenti a város szennyezettségét (tisztább technológiára ösztönöz).
- **6.1.3** Magas zöld adó drágítja a nehézipart, de növeli a lakossági elégedettséget.
- **6.1.4** Megújuló erőművek (szél, nap) 0% zöld adója.
- **6.1.5** Környezeti index visszacsatolása a telekértékre és turizmusra.
#### 6.2 Agrár- és vállalkozási támogatások (`SubsidyManager.cs`)
- **6.2.1** Mezőgazdasági támogatás (területalapú vagy terményalapú).
- **6.2.2** Megújuló energia beruházási támogatás.
- **6.2.3** Induló kisvállalkozások 1 éves adómentessége.
- **6.2.4** Fiatal családok lakhatási támogatása (gyorsabb népességnövekedés).
- **6.2.5** Támogatások havi költségének levonása a költségvetésből.
#### 6.3 Célzott adókedvezmények
- **6.3.1** Helyi alapanyagot feldolgozó üzemek TAO-kedvezménye.
- **6.3.2** Bio/fenntartható gazdálkodás adókedvezménye.
- **6.3.3** Oktatási és egészségügyi dolgozók SZJA-kedvezménye.
- **6.3.4** Vészhelyzeti adócsökkentés vihar/aszály után.
- **6.3.5** Kedvezmények összköltségének (adóelengedés) nyilvántartása.
#### 6.4 Visszaélés- és egyensúly-szabályok
- **6.4.1** Támogatások felső korlátja (ne lehessen végtelen pénz-hurkot építeni).
- **6.4.2** Költségvetési hatás azonnali előnézete bekapcsolás előtt.
- **6.4.3** Támogatás megszüntetésének enyhe elégedettségi csökkenése.
- **6.4.4** Kereszt-ellenőrzés a piaci árakkal.
- **6.4.5** Részletes sor a havi költségvetési mérlegben.
#### 6.5 Zöld adó és támogatás tesztek
- **6.5.1** Szennyező vs. tiszta erőmű zöld adó tesztje.
- **6.5.2** Támogatás-kiadás pontos levonása a napi/havi kasszából.
- **6.5.3** Végtelen pénz-hurok (exploit) elleni teszt.
- **6.5.4** Adómentességi időszak lejáratának tesztje.
- **6.5.5** Környezeti index változásának ellenőrzése.

### 7. Fázis — Napi arányos beszedés és havi részletes zárás/elszámolás
#### 7.1 Napi arányos beszedési motor (`TaxEngine.cs`)
- **7.1.1** Minden játéknap végén lefutó `CollectDailyTaxes(day, policy, citySnapshot)`.
- **7.1.2** Az adott napon érvényes kulcsok alkalmazása (hónap közbeni váltás azonnal hat).
- **7.1.3** Napi bevétel azonnali jóváírása a játékos/település kasszájában.
- **7.1.4** Napi részadatok hozzáadása az aktuális havi gyűjtőhöz (`MonthlyAccumulator`).
- **7.1.5** Adónemenkénti bontás (SZJA, ÁFA, TAO, HIPA, Property, Zöld).
#### 7.2 Havi zárás és kimutatás (`MonthlyClosing.cs`)
- **7.2.1** Hónap végén (pl. minden 30. nap / évszak-harmad) `MonthlyTaxReport` generálása.
- **7.2.2** Összesített bevétel, kiadás, nettó egyenleg és adóelkerülés-becslés.
- **7.2.3** Összehasonlítás az előző hónappal (`+12%` / `-5%` trend).
- **7.2.4** Havi előzmények tárolása (utolsó 24 hónap) grafikonokhoz.
- **7.2.5** Értesítés (toast/ikon) a havi mérleg elkészültéről.
#### 7.3 Hónap közbeni kulcsváltás kezelése
- **7.3.1** Napi pillanatfelvétel az alkalmazott kulcsokról a havi átlagkulcshoz.
- **7.3.2** Arányos kiszámítás ellenőrzése (pl. 15 nap 15% + 15 nap 25% = pontos átlag).
- **7.3.3** Dupla beszedés és kihagyott nap kizárása (idempotens napi kulcs).
- **7.3.4** Visszamenőleges módosítás tiltása (csak az aktuális és jövőbeli napokra hat).
- **7.3.5** Napi változtatás-számláló továbbítása a volatilitás-modulnak.
#### 7.4 Teljesítmény és pontosság
- **7.4.1** Nulla heap-allokáció a napi ciklusban (`readonly struct` eredmények).
- **7.4.2** Kerekítési maradékok konzisztens kezelése (ne tűnjön el pénz).
- **7.4.3** Gyorsított sebességnél (`4x`) is pontos napi elszámolás.
- **7.4.4** Determinisztikus futás (azonos bemenet → azonos forint/euró/dollár).
- **7.4.5** Napló-méret korlátozása, hogy a mentésfájl kicsi maradjon.
#### 7.5 Elszámolási tesztek
- **7.5.1** 30 napos állandó kulcs vs. havi összesítő egyezőségi teszt.
- **7.5.2** Hónap közbeni napi kulcsváltás arányossági tesztje.
- **7.5.3** 24 hónapos görgetett előzmény-tárolás tesztje.
- **7.5.4** Kerekítési konzisztencia-teszt `Ft`, `€`, `\$` pénznemekkel.
- **7.5.5** Idempotencia-teszt (ugyanazon nap kétszeri hívása nem dupláz).

### 8. Fázis — Költségvetés-kezelő (`BudgetManager`), bevételek és közkiadások
#### 8.1 Bevételi oldal összesítése
- **8.1.1** Összes adónem (SZJA, ÁFA, TAO, HIPA, Property, Zöld) összegzése.
- **8.1.2** Közműdíjak (áram- és vízszolgáltatás díja).
- **8.1.3** Önkormányzati bérleti díjak, vásár-helypénzek.
- **8.1.4** Állami/regionális egyszeri fejlesztési pályázatok (mérföldköveknél).
- **8.1.5** Bevételi struktúra százalékos bontása.
#### 8.2 Kiadási oldal összesítése
- **8.2.1** Közművek napi fenntartási és üzemanyag-költsége.
- **8.2.2** Úthálózat és hidak karbantartása.
- **8.2.3** Közszolgáltatások (iskola, rendelő, tűzoltóság, parkok) finanszírozása.
- **8.2.4** Agrár- és vállalkozási támogatások kifizetése.
- **8.2.5** Hitel- és kötvénykamatok + tőketörlesztés.
#### 8.3 Finanszírozási csúszkák (Kiadás-szabályozás)
- **8.3.1** Szolgáltatásonkénti finanszírozási szint (50%–150%) állíthatósága.
- **8.3.2** Alulfinanszírozás (<100%) csökkenti a hatékonyságot és elégedettséget.
- **8.3.3** Túlfianszírozás (>100%) csökkenő hozadékkal növeli a minőséget.
- **8.3.4** Költségvetési előrejelzés: várható napi és havi nettó egyenleg.
- **8.3.5** Automatikus figyelmeztetés tartós havi hiány esetén.
#### 8.4 Farm és Város kassza kapcsolata
- **8.4.1** Egységes települési kassza vagy választható elkülönített farm/város egyenleg.
- **8.4.2** Átlátható kimutatás: mennyi jön a farmból és mennyi az adókból.
- **8.4.3** Beruházási tartalék kezelése.
- **8.4.4** Negatív egyenleg (folyószámla-hitel) automatikus kamatozása.
- **8.4.5** Havi cash-flow összefoglaló.
#### 8.5 Költségvetési tesztek
- **8.5.1** Bevétel – kiadás = nettó egyenleg szigorú invariáns teszt.
- **8.5.2** Finanszírozási csúszkák (50% / 100% / 150%) költség-tesztje.
- **8.5.3** Tartós hiány figyelmeztetés tesztje.
- **8.5.4** Pályázati egyszeri bevétel könyvelési tesztje.
- **8.5.5** Havi cash-flow előrejelzés pontossági tesztje.

### 9. Fázis — Önkormányzati kötvények, fejlesztési hitelek és csődvédelem
#### 9.1 Önkormányzati kötvénykibocsátás (`BondManager.cs`)
- **9.1.1** 3 kötvény-csomag (kis fejlesztési, közepes közmű, nagy városi beruházás).
- **9.1.2** Futamidő, fix kamatláb és napi/havi törlesztési ütemterv.
- **9.1.3** Előtörlesztés lehetősége büntetőkamat nélkül vagy kis díjjal.
- **9.1.4** Adósságplafon a város havi bevételéhez kötve.
- **9.1.5** Egyszerre aktív kötvények listája és lejárati naptára.
#### 9.2 Hitelminősítés és kamatlábak
- **9.2.1** Települési hitelminősítés (`AAA` → `C`) az adósságráta és bizalom alapján.
- **9.2.2** Jobb hitelminősítés → alacsonyabb kamat új kötvényeknél.
- **9.2.3** Késedelmes fizetés rontja a minősítést.
- **9.2.4** Befektetői bizalom közvetlen hatása a kötvény-kamatra.
- **9.2.5** Hitelminősítés megjelenítése a pénzügyi panelen.
#### 9.3 Csődvédelem és vészhelyzeti mentőcsomag
- **9.3.1** Csődközeli figyelmeztetés 3 hónapnyi negatív egyenleg után.
- **9.3.2** Vészhelyzeti mentőcsomag (egyszeri tőkeinjekció szigorú feltételekkel).
- **9.3.3** Kényszer-takarékosság (szolgáltatások ideiglenes visszafogása) opció.
- **9.3.4** Végső települési csőd feltétele és újrakezdési/visszatöltési lehetőség.
- **9.3.5** Csődből való kilábalás statisztika és jutalom.
#### 9.4 Hitel- és kötvény UI logika
- **9.4.1** Kölcsön-kalkulátor (összeg, kamat, havi törlesztő előnézet).
- **9.4.2** Aktív tartozások visszafizetési folyamatjelzője.
- **9.4.3** Kamatteher aránya a havi bevételhez képest (%).
- **9.4.4** Egygombos előtörlesztés, ha van elég fedezet.
- **9.4.5** Havi jelentésben külön adósságszolgálati sor.
#### 9.5 Kötvény és csődvédelem tesztek
- **9.5.1** Teljes futamidejű törlesztési ütemterv pontossági tesztje.
- **9.5.2** Előtörlesztés és kamatmegtakarítás tesztje.
- **9.5.3** Adósságplafon túllépésének megakadályozása.
- **9.5.4** Hitelminősítés-változás és kamathatás tesztje.
- **9.5.5** Csődvédelem és mentőcsomag folyamat-tesztje.

### 10. Fázis — Makrogazdasági szimuláció (`EconomySim`), Laffer-görbe és feketegazdaság
#### 10.1 Laffer-görbe modell
- **10.1.1** Effektív összadóteher (SZJA + ÁFA + TAO + helyi) számítása.
- **10.1.2** Optimális sávon túl a magasabb kulcs már csökkenő reálbevételt hoz.
- **10.1.3** Sima, nem ugrásszerű görbe (játékos érezze a határt, ne falnak ütközzön).
- **10.1.4** Közszolgáltatások magas színvonala felfelé tolja a Laffer-csúcsot.
- **10.1.5** Laffer-pozíció jelzése (aluladóztatott / optimális / túlterhelt).
#### 10.2 Feketegazdaság és adóelkerülés
- **10.2.1** Magas adókulcsok növelik a rejtett (adózatlan) forgalom arányát (%).
- **10.2.2** Feketegazdaság csökkenti a ténylegesen befolyó ÁFA- és SZJA-bevételt.
- **10.2.3** Adóellenőrzés / digitalizáció (költséggel jár, de csökkenti a feketegazdaságot).
- **10.2.4** Mérsékelt adókulcsoknál a feketegazdaság lassan visszahúzódik.
- **10.2.5** Becsült feketegazdaság-arány megjelenítése a gazdasági panelen.
#### 10.3 Gazdasági növekedés és ciklusok
- **10.3.1** Helyi GDP (össztermelés: farm + ipar + kereskedelem) havi számítása.
- **10.3.2** Növekedési ráta (% / év) követése.
- **10.3.3** Enyhe külső konjunktúra-hullámok (fellendülés / lassulás) változatosságért.
- **10.3.4** Infrastruktúra (áram, víz, aszfaltút) szorzója a termelékenységre.
- **10.3.5** Egy főre jutó GDP mutató.
#### 10.4 Infláció és vásárlóerő
- **10.4.1** Alap inflációs ráta (ÁFA-hatás + keresleti nyomás + pénzkínálat).
- **10.4.2** Reálbér = nominálbér / árszínvonal.
- **10.4.3** Túl magas infláció rontja a lakossági elégedettséget és a megtakarításokat.
- **10.4.4** Stabil, alacsony infláció (1–3%) optimális növekedést ad.
- **10.4.5** Havi inflációs grafikon adatsorának előállítása.
#### 10.5 Makrogazdasági tesztek
- **10.5.1** Laffer-görbe csúcsának ellenőrzése (extrém 80%-os adó < optimális adó bevétel).
- **10.5.2** Feketegazdaság növekedési és visszahúzódási tesztje.
- **10.5.3** GDP számítás konzisztenciája a termelési adatokkal.
- **10.5.4** Infláció és reálbér összefüggésének tesztje.
- **10.5.5** 10 éves makrogazdasági stabilitási szimuláció (nincs elszabaduló szám).

### 11. Fázis — Adóváltoztatási sokk, befektetői bizalom és migráció
#### 11.1 Adó-volatilitás követése (`VolatilityTracker.cs`)
- **11.1.1** Utolsó 30 nap adókulcs-módosításainak nyilvántartása (gyakoriság és mérték).
- **11.1.2** Kis finomhangolás (<1–2%) minimális sokkot okoz.
- **11.1.3** Gyakori napi ugráltatás halmozódó bizalomvesztést vált ki.
- **11.1.4** Kiszámítható, stabil adópolitika naponta regenerálja a bizalmat.
- **11.1.5** Figyelmeztető ikon, ha a játékos túl gyakran módosít kulcsot.
#### 11.2 Befektetői bizalom index (0–100)
- **11.2.1** Összetevők: adóstabilitás, TAO/HIPA szint, hitelminősítés, közmű-ellátottság.
- **11.2.2** Magas bizalom (>75): gyorsabb ipari/kereskedelmi betelepülés, olcsóbb hitel.
- **11.2.3** Alacsony bizalom (<35): beruházási stop, drágább kötvények.
- **11.2.4** Sima exponenciális átmenet (nincs azonnali 100→0 ugrás).
- **11.2.5** Részletes tooltip: mi húzza fel és mi húzza le a bizalmat.
#### 11.3 Lakossági migráció (beköltözés / elvándorlás)
- **11.3.1** Vonzóerő-mutató: nettó bér, árak (ÁFA), ingatlanadó, közszolgáltatások, zöld környezet.
- **11.3.2** Pozitív vonzóerő + szabad lakóhely → folyamatos beköltözés.
- **11.3.3** Tartósan negatív vonzóerő → elvándorlás és üresedő házak.
- **11.3.4** Képzett munkaerő érzékenyebb az oktatásra és a felső SZJA-sávra.
- **11.3.5** Napi/havi migrációs egyenleg megjelenítése.
#### 11.4 Játékos-visszajelzés és tanácsadó
- **11.4.1** Rövid, érthető gazdasági tippek (pl. „A gyakori adóváltoztatás riasztja a befektetőket”).
- **11.4.2** Adópolitika-módosítás előtti becsült hatás (zöld/piros nyilak).
- **11.4.3** Havi „Polgármesteri összefoglaló” a 2–3 legfontosabb gazdasági eseményről.
- **11.4.4** „Adócsökkentési ünnep” / „Beruházási boom” pozitív események.
- **11.4.5** Opcionális „Tüntetés / elégedetlenség” figyelmeztetés extrém megszorításnál.
#### 11.5 Volatilitás és migráció tesztek
- **11.5.1** Napi adóugráltatás → bizalomcsökkenés unit teszt.
- **11.5.2** 30 napos stabilitás → bizalom-regeneráció teszt.
- **11.5.3** Magas vs. alacsony vonzóerő migrációs tesztje.
- **11.5.4** Finomhangolás (<1%) tolerancia-tesztje.
- **11.5.5** Tanácsadó üzenetek triggereinek ellenőrzése.

### 12. Fázis — Közszolgáltatások finanszírozása és lakossági elégedettség
#### 12.1 Adó vs. Szolgáltatás arány (Value for Money)
- **12.1.1** A lakosok nem önmagában az adót, hanem az „adózás / kapott szolgáltatás” arányt értékelik.
- **12.1.2** Skandináv/EU modell: magasabb adó + kiváló iskola/rendelő/park = magas elégedettség.
- **12.1.3** Alacsony adós modell: kevés adó + alap szolgáltatások = szintén működőképes egyensúly.
- **12.1.4** Magas adó + rossz szolgáltatások = gyors elégedetlenség és elvándorlás.
- **12.1.5** „Közpénz-hatékonyság” mutató megjelenítése.
#### 12.2 Oktatás és munkaerő-minőség
- **12.2.1** Iskola finanszírozása növeli a képzett lakosok arányát.
- **12.2.2** Képzettebb lakosok magasabb bért és több SZJA-t termelnek.
- **12.2.3** Magasabb hozzáadott értékű üzemek csak megfelelő oktatással nyílnak meg.
- **12.2.4** Oktatás alulfinanszírozásának késleltetett hatása.
- **12.2.5** Oktatási költség / fő számítása.
#### 12.3 Egészségügy és biztonság
- **12.3.1** Rendelő/kórház növeli a munkaképességet és elégedettséget.
- **12.3.2** Tűzoltóság csökkenti a tűzesetek és ipari balesetek kárát.
- **12.3.3** Rendőrség mérsékli a feketegazdaságot és növeli a befektetői bizalmat.
- **12.3.4** Parkok és zöldterületek kompenzálják az ipari szennyezést.
- **12.3.5** Szolgáltatások fenntartási költségének skálázódása a lakosságszámmal.
#### 12.4 Elégedettség-összetevők (`HappinessBreakdown.cs`)
- **12.4.1** Súlyozott összeg: adóteher (25%), szolgáltatások (30%), munka/bér (20%), környezet (15%), stabilitás (10%).
- **12.4.2** Részletes, átlátható lebontás a UI-ban (mi javít, mi ront).
- **12.4.3** Évszakos hatások (téli fűtés/áramellátás különösen fontos).
- **12.4.4** Helyi élelmiszer-ellátottság (a farm termelése) elégedettségi bónusza.
- **12.4.5** Történeti elégedettség-görbe tárolása.
#### 12.5 Szolgáltatás-gazdaság tesztek
- **12.5.1** Skandináv (magas adó + jó szolgáltatás) életképességi teszt.
- **12.5.2** Alacsony adós modell életképességi teszt.
- **12.5.3** Magas adó + 0 szolgáltatás elvándorlási teszt.
- **12.5.4** Oktatás → magasabb bér → több SZJA körforgás tesztje.
- **12.5.5** Elégedettség-összetevők súlyainak 100%-os összeg-ellenőrzése.

### 13. Fázis — Gazdasági és adópanel UI (csúszkák, sáv-szerkesztő, grafikonok)
#### 13.1 Fő gazdasági áttekintő fül (`EconomyPanel.tscn`)
- **13.1.1** Napi befolyó adó, havi becsült egyenleg, pénznem és hitelminősítés fejléc.
- **13.1.2** 4 fő mutatókártya: Elégedettség, Befektetői bizalom, Infláció, Feketegazdaság.
- **13.1.3** Sablonválasztó gombok: `Magyarország (Ft)`, `EU (€)`, `USA (\$)`, `Egyedi`.
- **13.1.4** Bevételek vs. kiadások átlátható sávdiagramja.
- **13.1.5** Gyors figyelmeztetések és polgármesteri tanácsadó doboz.
#### 13.2 Napi adókulcs-csúszkák és SZJA sáv-szerkesztő
- **13.2.1** Csúszkák és pontos számbeviteli mezők: ÁFA, Élelmiszer-ÁFA, TAO, HIPA, Ingatlanadó, Zöld adó.
- **13.2.2** Vizuális SZJA sáv-szerkesztő: sáv hozzáadása, törlése, határ és % állítása.
- **13.2.3** Azonnali előnézet: várható napi bevétel és elégedettség-változás a mentés előtt.
- **13.2.4** „Alkalmaz” és „Visszaállítás” gombok (ne legyen véletlen sokk csúszkahúzás közben).
- **13.2.5** Adó-volatilitás mérő („Stabil” / „Óvatosan” / „Túl gyakori váltás”).
#### 13.3 Költségvetés és kötvény fül
- **13.3.1** Szolgáltatások finanszírozási csúszkái (50%–150%) élő költség-kijelzéssel.
- **13.3.2** Támogatások és kedvezmények ki/be kapcsolói.
- **13.3.3** Kötvénykibocsátó és előtörlesztő szekció.
- **13.3.4** Havi zárt kimutatások lapozója (előző hónapok visszanézése).
- **13.3.5** Részletes adónemenkénti táblázat.
#### 13.4 Vektoros grafikonok (`ChartControl.cs`)
- **13.4.1** Saját, könnyű Godot `Control._Draw()` alapú vonal- és oszlopdiagram (külső plugin nélkül).
- **13.4.2** 24 hónapos bevétel / kiadás / egyenleg görbe.
- **13.4.3** Infláció, bizalom és lakossági elégedettség trendgrafikon.
- **13.4.4** Egér-rámutatásos (hover) érték-tooltip a grafikonpontokon.
- **13.4.5** Reszponzív elrendezés desktopra és későbbi Android kijelzőre.
#### 13.5 UI használhatósági teszt
- **13.5.1** Összes csúszka és sáv-szerkesztő működése egérrel és billentyűzettel.
- **13.5.2** Sablonváltás azonnali pénznem-frissítése minden számon.
- **13.5.3** Grafikon-rajzolás 0, 1 és 24 hónapnyi adattal (nincs osztás nullával).
- **13.5.4** Nyelvváltás (HU/EN) ellenőrzése az összes gazdasági fülön.
- **13.5.5** 60 FPS megtartása nyitott gazdasági panel mellett is.

### 14. Fázis — Mentés, szerializáció, egyensúly-tesztek és 5-stratégiás szimuláció
#### 14.1 Teljes gazdasági állapot mentése (`EconomySaveCodec.cs`)
- **14.1.1** `TaxPolicy` (sávokkal, sablonnal, pénznemmel) JSON szerializációja.
- **14.1.2** Aktív kötvények, havi gyűjtő és 24 hónapos előzmény mentése.
- **14.1.3** Makro-mutatók (bizalom, infláció, volatilitási ablak, feketegazdaság) mentése.
- **14.1.4** Verziókezelés és biztonságos betöltés régebbi `CityStrategy` mentésekből.
- **14.1.5** Round-trip teszt (mentés → betöltés → 100%-ban azonos következő napi eredmény).
#### 14.2 5-stratégiás gazdasági szimulációs teszt (`EconomyBalanceTests.cs`)
- **14.2.1** **HU alapstratégia** (15% SZJA, 27% ÁFA, 9% TAO) 5 éves szimuláció.
- **14.2.2** **EU progresszív stratégia** (többkulcsos SZJA + magas szolgáltatás) 5 éves szimuláció.
- **14.2.3** **USA ingatlanadós stratégia** (0% ÁFA, erős Property Tax) 5 éves szimuláció.
- **14.2.4** **Extrém túladóztató stratégia** (Laffer-visszaesés és elvándorlás ellenőrzése).
- **14.2.5** **Kaotikus napi adóugráltató stratégia** (bizalomvesztés és lassulás ellenőrzése).
#### 14.3 Finomhangolási paraméterek külső JSON-ban
- **14.3.1** Laffer-csúcs, inflációs súlyok és volatilitási konstansok kiemelése `EconomyConfig.cs`-be.
- **14.3.2** Opcionális mod-felülírás támogatása (`user://mods/economy.json`).
- **14.3.3** Egyensúly-napló (CSV export) tesztfutásokhoz.
- **14.3.4** Automatikus figyelmeztetés, ha bármelyik alap-stratégia csődbe megy vagy elszáll.
- **14.3.5** Nehézségi szintek (Könnyű / Normál / Nehéz) szorzóinak hangolása.
#### 14.4 Edge-case és hibatűrési tesztek
- **14.4.1** 0 lakos / 0 vállalkozás esete (Falu indulásának első napja).
- **14.4.2** Minden adó 0%-ra állítva (bevételek 0, kiadások futnak, hitel/csőd).
- **14.4.3** Hónap közbeni sablonváltás + pénznemváltás tesztje.
- **14.4.4** Nagyon hosszú (20+ játékéves) futás túlcsordulás-tesztje.
- **14.4.5** Párhuzamos `dotnet test` futási idő < 5 másodperc.
#### 14.5 Kódminőség és dokumentáció
- **14.5.1** XML doc kommentek minden publikus gazdasági osztályon és képleten.
- **14.5.2** Képletek rövid magyarázata a `TAX_ECONOMY_PLAN.md` mellékletében.
- **14.5.3** Nulla fordítási figyelmeztetés (`TreatWarningsAsErrors` kompatibilis).
- **14.5.4** Tiszta, figyelmeztetésmentes `dotnet build` és `dotnet test`.
- **14.5.5** Code review ellenőrzőlista lezárása.

### 15. Fázis — Integráció, lokalizáció (HU/EN), optimalizálás és végső finomhangolás
#### 15.1 Teljes lokalizáció (HU / EN)
- **15.1.1** Összes adónem (SZJA/Income Tax, ÁFA/VAT, Sales Tax, TAO/Corporate Tax, HIPA, Property Tax) pontos fordítása.
- **15.1.2** Makro-mutatók, figyelmeztetések és polgármesteri tanácsok HU/EN szövegei.
- **15.1.3** Havi kimutatás és kötvény-panel feliratai HU/EN nyelven.
- **15.1.4** Pénznem- és számformázás ellenőrzése mindkét nyelven.
- **15.1.5** 100%-os HU/EN kulcs-paritás teszt.
#### 15.2 Végleges integráció a fő játékba
- **15.2.1** Falu szint elérésekor felugró bevezető ablak az adórendszer-választáshoz.
- **15.2.2** Gyors-hozzáférés gomb a HUD-on (csak Falu szinttől látható).
- **15.2.3** Havi zárás összekapcsolása a hangrendszerrel (finom kassza/papír hang).
- **15.2.4** Teljes `ClassicFarm` ↔ `CityStrategy` elkülönítés végső ellenőrzése.
- **15.2.5** Játékos-visszajelzés alapján az alapértelmezett görbék finomhangolása.
#### 15.3 Optimalizálás (Desktop + Android)
- **15.3.1** Napi elszámolás CPU-idejének mérése (< 0,2 ms i3-4170-en).
- **15.3.2** Grafikon-újrarajzolás csak adatváltozáskor (ne minden képkockán).
- **15.3.3** Mobil kijelzőn görgethető, érintésbarát adópanel elrendezés.
- **15.3.4** Memóriaszivárgás-mentesség ellenőrzése sokszori panelnyitás/zárás után.
- **15.3.5** Alacsony felbontású (1280×720) tesztelés túlcsorduló szövegek nélkül.
#### 15.4 Játékmeneti végigjátszás-teszt
- **15.4.1** Teljes végigjátszás: Tanya → első áram+víz → Falu (HU sablon) → Város.
- **15.4.2** Teljes végigjátszás EU progresszív sablonnal és napi finomhangolással.
- **15.4.3** Teljes végigjátszás USA ingatlanadós sablonnal.
- **15.4.4** Szándékos kötvény-felvétel, túlterhelés, majd kilábalás kipróbálása.
- **15.4.5** Mentés/betöltés minden korszakban hiba nélkül.
#### 15.5 Kiadási lezárás
- **15.5.1** Összes automatizált teszt 100%-os zöld futása.
- **15.5.2** Dokumentáció és `CHANGELOG.md` frissítése a gazdasági modullal.
- **15.5.3** Közösségi/tesztelői visszajelzésekhez egyensúly-űrlap vagy issue sablon.
- **15.5.4** Végső merge és tag a `Linux/Windows` NextGen ágon.
- **15.5.5** Adózási és Gazdasági Modul **v1.0 kész** állapotának rögzítése.
