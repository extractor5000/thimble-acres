# Fejlesztési napló

<!--
SABLON — ezt a fájlt ne módosítsd a nap megnyitásakor.
1. Az aktuális budapesti dátummal hozz létre egy új fájlt:
   Docs/naplok/FEJLESZTESI_NAPLO_ÉÉÉÉ-HH-NN.md
2. Töltsd ki a helyőrzőket a nyitáskori branchek (`Linux/Windows`, `PR`,
   `makett-latvany`, `Docs`), a PLAN (`godot/PLAN.md`, `godot/TAX_ECONOMY_PLAN.md`)
   és az előző ténylegesen lezárt fejlesztési napló alapján.
   Ha az aznapi fájl már létezik, ne írd felül.
3. A nyitáskor csak az új napi fájlt commitold és pushold. A nyitás nem
   indít fejlesztést, validációt, tesztet vagy buildet. A Munkanapló
   címsora már legyen meg, de történés híján maradjon üres.
4. A mintában lévő magyarázó megjegyzéseket ne másold át a napi fájlba.
-->

**Dátum:** [ÉÉÉÉ-HH-NN]  
**Kezdés:** [ÉÉÉÉ-HH-NN ÓÓ:PP:MM:SS CET/CEST]  
**Tényleges kezdés időpontja:** [ÉÉÉÉ-HH-NN ÓÓ:PP:MM:SS CET/CEST; ha még nem ismert: nincs rögzítve]  
**Napzárás dátuma:** [ÉÉÉÉ-HH-NN ÓÓ:PP:MM:SS CET/CEST; ha még nem ismert: nincs rögzítve]  
**Tényleges zárás dátuma:** [ÉÉÉÉ-HH-NN ÓÓ:PP:MM:SS CET/CEST; ha még nem ismert: nincs rögzítve]  
**Lezárás:** folyamatban  
**Projekt:** Thimble Acres · Tenyérnyi Tanya (NextGen Godot 4 C# `Linux/Windows` + Webes `PR` ág)

---

## Mai végrehajtási keret

- Elsődleges fázis: **[a következő végrehajtható fázis száma és neve]**.
- Kiemelt alfázis: **[az első végrehajtható alfázis száma és neve]**.
- A munkát a kiemelt alfázissal kezdjük. Az alfázis lezárása után
  elvégezzük az elsődleges fázis fennmaradó feladatait. Ha azt is lezártuk,
  és nincs nyitott előfeltétel vagy külön jóváhagyási kapu, a PLAN szerinti
  függőségi sorrendben a következő nyitott fázissal folytatjuk.
- A munkát az elérhető idő- és kvótakeretig folytatom; nem csak a kezdetben
  felsorolt részfeladatokra korlátozódik.
- Több munkakönyvtár/branch (`Docs`, `Linux-Windows`, `PR`, `makett-latvany`)
  kezelhető egy munkamenetben, de minden parancs, módosítás, validáció és
  teszt kötelezően sorosan fut.
- A napló hatóköre a **NextGen Godot 4 C# (`Linux-Windows`)** ág (`Sim`,
  `City`, `World`, `Audio`, `Ui`, `I18n`, `Tests`), valamint a **Webes `PR`**
  ág (`reference/` / `PR/`). A két vágány fejlesztéseit, ellenőrzéseit és
  nyitott platformpróbáit külön rögzítjük, ha érintettek.
- Build, release és tag: tiltott (kivéve, ha az adott fázis kifejezetten engedélyezi).
- A nap végén a **Napi összefoglaló** blokkba kerülnek az elvégzett
  feladatok, a statisztikák és a nyitott pontok. Napzáráskor a fejléc
  `Lezárás` mezője `lezárva` értékre vált. A dokumentum legvégén a
  `Napzárás dátuma` alatt közvetlenül a `Tényleges zárás dátuma` szerepel.
  A `Kezdés` a napló megnyitása, a `Tényleges kezdés` a fejlesztés igazolt
  indulása; mindkettőt ugyanabban a másodpercpontos budapesti formátumban
  add meg, ha ismert. A tényleges időpontokat ne becsüld meg.
- A napzárás minden százalékos adatánál jelöld az összehasonlítás alapját:
  előző tényleges zárás, mai zárás, változás százalékpontban és az igazoló
  bizonyíték. A napi előrehaladás nem azonos a tesztarány vagy a módosított
  fájlok arányával.

---

## Kezdő állapot

- A felmérés alapja a `Linux/Windows`, `PR` és `Docs` branchek nyitáskori
  állapota (`[commit]`):
  [PLAN](../godot/PLAN.md),
  [TAX_ECONOMY_PLAN](../godot/TAX_ECONOMY_PLAN.md),
  [PORTING](../godot/PORTING.md) és
  [előző napi összefoglaló](FEJLESZTESI_NAPLO_ÉÉÉÉ-HH-NN.md).
- **Kész és ellenőrzött:** [mi működik már; hogyan és mivel ellenőrizték].
- **Részleges és nyitott:** [mi hiányzik a fázisban, alfázisban vagy modulban;
  mi a konkrét akadály, függőség vagy kiadási kapu].
- **Készültség:** [fázis, alfázis, érintett modul vagy komponens:
  kész / összes jelölhető pont és százalék, ha igazolható]. Ha nincs
  megbízható nevező, jelezd. A tesztarányt ne add meg készültségként.
- **Webes `PR` ág külön:** [`PR/` és `makett-latvany` upstream tükör
  állapota; `npm test` eredmény; nyitott PR-javítások].
- **Forráseltérés, ha van:** [melyik állítás vagy szám tér el, és melyik
  dokumentum vagy számlálási alap szerint szerepel itt].

---

## Összegzés a tegnapi napról

- **Utolsó munkanap:** [dátum, ténylegesen dokumentált zárás és commit].
  Ha a nap nincs lezárva, ezt nevezd meg, és az utolsó dokumentált
  állapotból indulj; ne találj ki zárási időpontot.
- **Elkészült:** [a napzárásban igazolt mérföldkövek és érintett branchek].
- **Ellenőrzés és statisztika:** [dokumentált tesztek, commit/push,
  fájlváltozások; csak olyan szám, amelynek ismert az alapja].
- **Webes `PR` ág:** [az előző munkanap igazolt fejlesztései, tesztjei és
  nyitott pontjai]. Ha nem volt változás, ezt külön jelezd.
- **Áthozott tennivaló:** [a következő ténylegesen végrehajtható lépés].

<!--
A Munkanapló címsort a nyitáskor is hagyd meg, alá csak megtörtént munkát írj.
Napzáráskor kerüljenek az eredmények, statisztikák és nyitott pontok a
dokumentumba, a két zárási mező elé. Ha a tényleges befejezés ideje nem
ismert, maradjon „nincs rögzítve”. A két zárási mező után ne legyen tartalom.
-->

---

## Munkanapló

### NextGen Godot 4 C# (`Linux-Windows`)

### Webes `PR` ág (`PR` / `makett-latvany`)

---

## Napi összefoglaló

<!-- Napzáráskor: az alábbi alszekciók mindegyikét töltsd ki kizárólag
bizonyított, a mai munkanaplóban és Git-történetben igazolt adatokkal.
Nyitáskor hagyd üresen a tartalmi részeket. -->

### Mai eredmények területenként és áganként

- **NextGen Godot 4 C# (`Linux-Windows`):** [főbb fejlesztések: `Sim`, `City`, `World`, `Audio`, `Ui`, `I18n`, `Tests`, commit SHA]
- **Dokumentáció (`Docs`):** [frissített `PLAN.md`, `TAX_ECONOMY_PLAN.md`, `GIT_WORKFLOW.md`, `DEV_ENV.md`, sablonok]

### Webes `PR` ág és Upstream tükör (`PR` / `makett-latvany`)

<!-- Napzáráskor: a `PR` ág mai hibajavításai, `makett-latvany` szinkronállapota,
`npm test` eredményei és nyitott pontjai. Ha nem volt változás, jelezd. -->

### Validációs, teszt- és kódminőségi összesítő

| Ág / Projekt | Formázás / `check.sh` | Fordítás / Roslyn (`TreatWarningsAsErrors`) | Tesztek (sikeres / összes) | `git diff --check` | Megjegyzés / korlát |
|---|---|---|---|---|---|
| `Linux-Windows` (`Sim` / `City` / `Tests`) | [ok / nem futott] | [0 hiba, 0 warning] | [X/Y xUnit] | [ok / n/a] | [pl. soros futtatás, `scripts/check.sh`] |
| `PR` (Web JS) | [ok / n/a] | [ok / n/a] | [X/Y `npm test` / SKIP] | [ok / n/a] | [pl. Node/npm elérhetőség] |
| `Docs` | — | — | — | [ok / n/a] | [dokumentációs ág] |
| **Összesen** | — | **[X/Y projekt hibamentes]** | **[összes sikeres / összes]** | — | [build/release/tag tiltás igazolása] |

### Napi teljesítmény és készültségi változás

| Terület / fázis / alfázis | Előző zárás | Mai zárás | Mai változás (százalékpont) | Implementáció | Validáció | Állapot / bizonyíték |
|---|---:|---:|---:|---:|---:|---|
| [név] | [%] | [%] | [+/- százalékpont] | [%] | [%] | [commit, teszt, audit vagy platformkorlát] |

**Számítási szabály:** `mai változás = mai zárás - előző zárás`.
Az összesített százalék csak előre rögzített, ellenőrizhető nevezőből
számítható. Ha egy fázis vagy alfázis ténylegesen teljes, ezt külön mondd ki;
ha csak részleges, ne jelöld lezártnak. A készültségi százalékot nem szabad
összeadni a fázisok között súlyozás nélkül.

### Munkafolyamatok és végleges lezárások

| Munkafolyamat | Mai eredmény | Véglegesen kész? | Hátralék / függőség | Igazolás |
|---|---|---|---|---|
| [folyamat] | [konkrét eredmény] | [igen/nem] | [ha van] | [fájl, teszt, commit] |

### Commit-, push- és sorszintű statisztika

**Napi összehasonlítás alapja:** a napnyitáskor rögzített kezdőállapot és a
napzáráskori állapot. A tegnapi statisztikákat a napnyitáskor kell átvenni,
majd a napzáráskor a mai adattal összehasonlítani.

| Ág / Munkakönyvtár | Nyitáskori commit | Záráskori commit | Mai commitok | Pushok | Hozzáadott sorok | Törölt sorok | Nettó sorváltozás | Commitváltozás % | Sorváltozás % |
|---|---|---|---:|---:|---:|---:|---:|---:|---:|
| `Linux-Windows` | [SHA] | [SHA] | [db] | [db] | [db] | [db] | [plusz/mínusz db] | [%] | [%] |
| `PR` | [SHA] | [SHA] | [db] | [db] | [db] | [db] | [plusz/mínusz db] | [%] | [%] |
| `Docs` | [SHA] | [SHA] | [db] | [db] | [db] | [db] | [plusz/mínusz db] | [%] | [%] |
| `makett-latvany` | [SHA] | [SHA] | [db] | [db] | [db] | [db] | [plusz/mínusz db] | [%] | [%] |
| **Összesen** | — | — | [db] | [db] | [db] | [db] | [plusz/mínusz db] | [%] | [%] |

Az adatokat áganként és összesítve add meg. A soroknál a Git diff
`insertions` és `deletions` értékeit használd; a bináris fájlokat, átnevezéseket
és nem összehasonlítható változásokat külön jelöld. A százalékos összevetés
képletei:

- `commitváltozás % = (mai commitok - nyitáskori/tegnapi commitbázis) /
  nyitáskori/tegnapi commitbázis × 100`;
- `sorváltozás % = (mai nettó sorváltozás - nyitáskori/tegnapi nettó
  sorváltozás) / |nyitáskori/tegnapi nettó sorváltozás| × 100`.

Ha a nevező nulla vagy nincs hiteles tegnapi adat, írd ki: `n/a — nincs
értelmezhető nevező`, és ne találj ki százalékot. A commit- és push-darabszám
nem készültségi százalék.

### Fagyásvédelmi, erőforrás- és munkamenet-megjegyzések

- **Soros végrehajtás:** [igazolás, hogy minden teszt, `dotnet test`, `npm test` és Git-művelet sorosan futott]
- **Megszakított vagy elakadt folyamatok:** [ha volt: parancs, ok, részleges eredmény; ha nem volt: nincs]
- **Tiltott műveletek:** [igazolás, hogy export-build, APK, release, publish és tag nem történt]
- **Modellváltás / munkamenet-esemény:** [ha történt modellváltás vagy környezeti változás]

### Nyitott pontok, platformkapuk és következő végrehajtható lépés

- **Nyitott implementációs / tesztpontok:** [konkrét hátralévő feladatok fázis/alfázis szerint]
- **Külső platform- és kiadási kapuk:** [Godot 4 Vulkan / OpenGL 3.3 próba FirePro W5100-on, Windows / Android teszt, Node `npm test` futtatás, stb.]
- **Következő végrehajtható lépés:** [a következő munkanap első, közvetlenül indítható fázisa és részfeladata]

---

**Napzárás dátuma:** [ÉÉÉÉ-HH-NN ÓÓ:PP:MM:SS CET/CEST]
**Tényleges zárás dátuma:** [ÉÉÉÉ-HH-NN ÓÓ:PP:MM:SS CET/CEST; ha még nem ismert: nincs rögzítve]
