# Adózási és Gazdasági Modul Terv (HU / EU / USA + Többkulcsos Adózás)

## Cél

Az alapjáték (Fázis 1–6) átemelése után, a **Tanya → Falu → Város** fejlődési ívhez illeszkedve egy tiszta, Godot-független C# **Adózási és Gazdasági modul** (`godot/src/Sim/Economy/`) kialakítása.

A játékos:
- Választhat **Magyarország (HU)**, **EU (Progresszív)** vagy **USA (Szövetségi + Helyi)** adórendszer-sablon közül (vagy teljesen egyedit építhet).
- **Akár napról napra** módosíthatja az adókulcsokat.
- Beállíthat **egykulcsos** vagy **többkulcsos (progresszív) adósávokat**, kedvezményes áfakulcsokat, helyi/ingatlanadókat és támogatásokat.
- Közvetlen **makrogazdasági visszacsatolást** lát (lakossági elégedettség, beköltözés/elvándorlás, befektetői bizalom, fogyasztás, infláció, költségvetési egyenleg).

---

## Felhasználói visszajelzés szükséges

> [!IMPORTANT]
> **Rögzített elszámolási szabály:**
> - Az **adóinformációk és részletes kimutatások havonta** jelennek meg / záródnak le.
> - A **pénz naponta érkezik be** a kasszába.
> - Ha a játékos hónap közben (akár napról napra) módosítja az adókulcsokat, a napi adóbevétel **arányosan**, mindig az adott napon érvényes kulcsok alapján számítódik és folyik be.

## Nyitott kérdések

> [!NOTE]
> 1. **Kezdeti fázis (Tanya korszak):** A játék legelején (amikor még csak a saját tanyád van, áram és falu nélkül) legyen-e már egyszerűsített adózás (pl. őstermelői adómentesség / alap adó), és csak a **Falu** szint elérésével nyíljon meg a teljes önkormányzati adó- és költségvetési panel?
> 2. **Pénznem:** Maradjon az eredeti játék **Ft** (és angolban **$ / €**) kijelzése, vagy az adósablonnal (HU / EU / USA) együtt váltson pénznemet is (Ft / € / $)?
> 3. **Adóváltoztatási sokk:** Ha a játékos naponta össze-vissza ugráltatja az adókulcsokat, csökkenjen-e a *Befektetői bizalom* (realisztikusabb), vagy csak az aktuális adókulcs számítson?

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
| **Bármikor módosítható?** | Igen (napi szinten, sávok is) | Igen (napi szinten, sávok is) | Igen (napi szinten, sávok is) |

---

## Javasolt C# fájlstruktúra (`godot/src/Sim/Economy/`)

### Adómodell és sablonok
#### [NEW] `godot/src/Sim/Economy/TaxModels.cs`
Tiszta, szerializálható C# típusok a többkulcsos adózáshoz:
```csharp
namespace ThimbleAcres.Sim.Economy;

public enum TaxSystemPreset { Hungary, EuProgressive, UsaFederalLocal, Custom }

public sealed record TaxBracket(double MinIncome, double? MaxIncome, double RatePercent);

public sealed class TaxPolicy
{
    public TaxSystemPreset Preset { get; set; } = TaxSystemPreset.Hungary;
    public List<TaxBracket> IncomeBrackets { get; set; } = [];
    public double VatStandardPercent { get; set; } = 27.0;
    public double VatReducedFoodPercent { get; set; } = 5.0;
    public double CorporateTaxPercent { get; set; } = 9.0;
    public double LocalBusinessTaxPercent { get; set; } = 2.0; // HIPA
    public double PropertyTaxPercent { get; set; } = 0.5;
    public double GreenTaxPercent { get; set; } = 0.0;
}
```

#### [NEW] `godot/src/Sim/Economy/TaxPresets.cs`
- Gyári `Hungary()`, `EuProgressive()`, `UsaFederalLocal()` konfigurációk, amikre a játékos bármikor átválthat, majd tetszőlegesen testre szabhat.

---

### Számítási motor, költségvetés és makrogazdaság
#### [NEW] `godot/src/Sim/Economy/TaxEngine.cs`
- **Többkulcsos progresszív számítás:** Sávonkénti adószámítás (csak a sávhatár feletti részre alkalmazza a magasabb kulcsot).
- **Napi elszámolás:** Minden játéknap végén kiszámítja a befolyó jövedelem-, forgalmi/ÁFA-, vállalati és ingatlanadókat.
- **Adó-volatilitás követése:** Nyilvántartja a napi adókulcs-változtatásokat (befektetői bizalomhoz).

#### [NEW] `godot/src/Sim/Economy/BudgetManager.cs`
- Napi / évszakos / éves pénzügyi mérleg:
  - **Bevételek:** SZJA, ÁFA/Sales Tax, TAO, HIPA/Property Tax, közműdíjak, támogatások.
  - **Kiadások:** Áram/víz/út fenntartás, közszolgáltatások (iskola, rendelő, tűzoltóság), hitel- és kötvénykamatok.
- **Önkormányzati kötvény / fejlesztési hitel** a nagy beruházásokhoz (pl. első erőmű, vízmű).

#### [NEW] `godot/src/Sim/Economy/EconomySim.cs`
- **Laffer-görbe és adóelkerülés:** Ha a tényleges adóteher túl magas, nő a feketegazdaság és lassul a növekedés.
- **Lakossági és vállalkozói reakció:** Az adókulcsok + közszolgáltatások aránya határozza meg a beköltözési kedvet és az üzletek/üzemek nyitását.
- **Infláció és piaci árak:** Az ÁFA / Sales Tax változása közvetlenül megjelenik a fogyasztói árakban.

---

### Felület (`godot/src/Ui/Economy/`)
#### [NEW] `godot/src/Ui/Economy/TaxPanel.cs` és `godot/scenes/TaxPanel.tscn`
- Sablonválasztó (`Magyarország` / `EU` / `USA` / `Egyedi`).
- Napi szinten állítható csúszkák (SZJA, ÁFA, kedvezményes ÁFA, TAO, HIPA, Ingatlanadó).
- **Többkulcsos sáv-szerkesztő** (+ új sáv hozzáadása / törlése).
- Élő előrejelzés: várható napi bevétel, elégedettség-hatás, költségvetési grafikon.

---

## Ellenőrzési terv

### Automatizált tesztek (`godot/tests/EconomyTests.cs`)
```bash
dotnet test godot/ThimbleAcres.sln
```
- Progresszív többkulcsos adószámítás pontossága (sávhatárok, 0%, 100%, üres sávlista).
- HU / EU / USA sablonok helyes betöltése és napi kulcsmódosítás azonnali hatása.
- Költségvetési mérleg (bevétel − kiadás = nettó egyenleg) és Laffer-hatás / elégedettség tesztelése.

### Manuális ellenőrzés
- Godot 4 .NET-ben (`godot-mono --rendering-driver opengl3 --path godot`):
  - Sablonváltás (HU → EU → USA), napi adókulcs-módosítás, új adósáv felvétele és törlése.
  - Mentés és visszatöltés (`user://saves/`): az egyedi adósávok és költségvetési előzmények megmaradnak.
