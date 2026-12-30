# Napindító és napzáró promptok (Thimble Acres · Tenyérnyi Tanya)

## Napindító prompt

Készítsd el a mai fejlesztési naplót a workspace-ben:

`/home/extr5000/Documents/Repos/thimble-acres`

Az elsődleges dokumentációs ág/munkakönyvtár:

`/home/extr5000/Documents/Repos/thimble-acres/Docs`

Olvasd el a `templates/FEJLESZTESI_NAPLO_MINTA.md` mintát, az előző ténylegesen
lezárt fejlesztési naplót, valamint a releváns `godot/PLAN.md`,
`godot/TAX_ECONOMY_PLAN.md`, `godot/PORTING.md` és `GIT_WORKFLOW.md`
dokumentumokat. A mai budapesti dátummal hozz létre új napi naplót a `Docs/naplok/`
könyvtárban (`FEJLESZTESI_NAPLO_ÉÉÉÉ-HH-NN.md`). A mai napló külön fájl: az előző
napló csak forrás, ne módosítsd. Ha a mai fájl már létezik, ne írd felül.

Töltsd ki a fejlécet, a mai végrehajtási keretet, a kezdő állapotot és a
tegnapi összegzést kizárólag bizonyított adatok alapján. Rögzítsd:

- a napló megnyitását (`Kezdés`) és a fejlesztés tényleges kezdetét
  (`Tényleges kezdés időpontja`) azonos `ÉÉÉÉ-HH-NN ÓÓ:PP:MM:SS CET/CEST`
  formátumban, budapesti idő szerint; ha a fejlesztés tényleges kezdése nem
  igazolt, írd: `nincs rögzítve`;
- az első végrehajtható fázist és alfázist;
- a kezdő commitot és az előző tényleges zárás időpontját;
- a fázisok és alfázisok kezdő készültségét, ha van ellenőrizhető nevező;
- külön az implementációs és validációs készültséget;
- a nyitott függőségeket, platformkorlátokat és kiadási kapukat;
- a tegnapi napzárás commit-, push-, hozzáadott sor- és törölt sor-adatait,
  áganként (`Linux-Windows`, `PR`, `Docs`, `makett-latvany`) és összesítve;
  ezek lesznek a mai összehasonlítás alapjai.

A napindítás nem fejlesztés, nem teszt, nem build és nem audit: csak a napi
napló dokumentumának létrehozása és kitöltése. A `Munkanapló` és `Napi
összefoglaló` tényleges munkára fenntartott részeit hagyd üresen. A fejlécben
a `Lezárás` maradjon `folyamatban`, a `Napzárás dátuma` és `Tényleges zárás
dátuma` mezők pedig mind a fejlécben, mind a dokumentum végén maradjanak
`nincs rögzítve` értéken, ha még nem ismertek. A `Docs` ágon commitold és
pushold a napló nyitását, majd add meg az új fájl elérési útját és a kezdő
commitot.

## Napzáró prompt

Zárd le a mai fejlesztési naplót a workspace-ben:

`/home/extr5000/Documents/Repos/thimble-acres`

Az elsődleges dokumentációs ág/munkakönyvtár:

`/home/extr5000/Documents/Repos/thimble-acres/Docs`

Olvasd el a `templates/FEJLESZTESI_NAPLO_MINTA.md` mintát, a mai naplót, a
napindításkor rögzített kezdőállapotot és az előző lezárt naplót. Vizsgáld meg
a mai munkanapló minden bejegyzését, módosított fájlját, commitját,
ellenőrzését és dokumentált platformkorlátját. Ne tulajdoníts mai munkának
korábbi eredményt, és ne tekints sikernek olyan ellenőrzést, amely ténylegesen
nem futott le.

Egészítsd ki a naplót a `Napi összefoglaló` blokkban a bővített minta minden
alszekciója szerint:

1. **Mai eredmények területenként és áganként:** foglald össze külön a
   `Linux-Windows` (Godot 4 C# NextGen: `Sim`, `City`, `World`, `Audio`, `Ui`,
   `I18n`, `Tests`) és a `Docs` mai fejlesztéseit, commit-tartományait és főbb
   eredményeit.
2. **Webes `PR` ág és Upstream tükör (`PR` / `makett-latvany`):** rögzítsd külön
   a `PR` ág mai hibajavításait, a `makett-latvany` szinkronállapotát, az
   `npm test` eredményeit és a nyitott akadályokat.
3. **Validációs, teszt- és kódminőségi összesítő:** készíts táblázatot minden
   ágról és összesítve (`scripts/check.sh`, `dotnet build` / Roslyn,
   sikeres/összes `xUnit` és `npm test`, `git diff --check`, megjegyzés/korlát).
4. **Napi teljesítmény és készültségi változás:** készíts táblázatot minden
   érintett fázisról és alfázisról. Minden sorban szerepeljen az előző tényleges
   zárás százaléka, a mai zárás százaléka, a változás százalékpontban (`mai -
   előző`, előjellel, pl. `+10 pp`), az implementációs és validációs rész,
   valamint az igazoló bizonyíték. Ne használd a módosított fájlok vagy a
   sikeres tesztek arányát készültségi százalékként; súlyozás nélkül ne átlagold
   vagy add össze a fázisokat.
5. **Munkafolyamatok és végleges lezárások:** külön táblázatban sorold fel a
   munkafolyamatokat, és minden sorról mondd ki: véglegesen kész-e, mi maradt
   hátra, és mi az igazolás. Fő fázist csak akkor jelölj véglegesen késznek, ha
   a teljes kód-, perzisztencia-, UI-, export- és szükséges validációs folyamat
   igazoltan teljes.
6. **Commit-, push- és sorszintű statisztika:** készíts táblázatot áganként és
   összesítve a nyitáskori és záráskori SHA-val, mai commitok és pushok számával,
   `git diff --shortstat` `insertions` és `deletions` értékeivel, nettó
   sorváltozással, valamint a commit- és sorváltozás százalékával. Az
   összehasonlítás alapja a napnyitáskor rögzített tegnapi statisztika
   (`commitváltozás % = (mai - tegnapi) / tegnapi × 100`,
   `sorváltozás % = (mai nettó - tegnapi nettó) / |tegnapi nettó| × 100`). Nulla
   vagy hiányzó nevezőnél `n/a — nincs értelmezhető nevező` szerepeljen. Bináris
   és átnevezett fájlokat külön jelölj.
7. **Fagyásvédelmi, erőforrás- és munkamenet-megjegyzések:** igazold a soros
   végrehajtást, dokumentáld az esetleges megszakított/elakadt folyamatokat, a
   tiltott műveletek (export-build, APK, release, publish, tag) elmaradását,
   valamint az esetleges modellváltást.
8. **Nyitott pontok, platformkapuk és következő végrehajtható lépés:** sorold
   fel külön a nyitott implementációs/tesztpontokat, a külső platform- és
   kiadási kapukat (Godot Vulkan/OpenGL 3.3, Windows, Android, Node `npm test`),
   valamint a következő munkanap első, közvetlenül indítható fázisát és
   részfeladatát.

A fejléc `Lezárás` mezőjét állítsd `lezárva` értékre, és töltsd ki a fejlécben,
valamint a dokumentum legvégén közvetlenül egymás alatt is:

`Napzárás dátuma: [ÉÉÉÉ-HH-NN ÓÓ:PP:MM:SS CET/CEST]`

`Tényleges zárás dátuma: [ÉÉÉÉ-HH-NN ÓÓ:PP:MM:SS CET/CEST; ha még nem ismert: nincs rögzítve]`

A két mező után ne maradjon tartalom. Frissítsd a kapcsolódó PLAN
dokumentumokat is, ha a mai bizonyíték ezt indokolja. Commitold és pushold a
dokumentációt, majd a záró jelentésben röviden add meg a kész feladatokat, a
változásokat, a százalékokat, a hiányzó validációt, a commitokat és a pushok
állapotát.

## Fagyás elleni végrehajtási korlátozás

A napindítás és napzárás során ne indíts párhuzamos vagy időkorlát nélküli nehéz
folyamatot. Egyszerre csak egy ág/projekt ellenőrzése fusson. A tartósan magas
CPU-/memória-terhelést, nem reagáló folyamatot vagy fagyásveszélyt biztonságosan
meg kell szakítani; a pontos parancsot, okot és részleges eredményt dokumentálni
kell, és a megszakított folyamatot nem szabad sikeres validációként feltüntetni.

Végrehajtási feltétel: minden nehéz parancs előtt és után CPU-/memória-állapotot
kell mérni; egyszerre csak egy nehéz folyamat futhat; legfeljebb 60 másodperces
ellenőrzési ciklus után újra kell értékelni a futást. A mérés hibája esetén
fallback rendszerinformációs mérés szükséges. Túlterhelés vagy nem reagáló
folyamat esetén a futást biztonságosan meg kell szakítani, és a naplóban fel kell
tüntetni a parancsot, időpontot, okot és részleges eredményt.
