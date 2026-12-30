# Fázis- és alfázis-goal prompt minta (Thimble Acres · Tenyérnyi Tanya)

Folytasd a jelenlegi fejlesztési célt a workspace-ben:

`/home/extr5000/Documents/Repos/thimble-acres`

Az aktuális főfázis/alfázis: **[FÁZIS / ALFÁZIS]**.

Az elsődleges dokumentációs ág/munkakönyvtár:

`/home/extr5000/Documents/Repos/thimble-acres/Docs`

Minden új vagy módosított PLAN, fejlesztési napló, workflow-leírás és
goal-változás a `Docs` ágon legyen feljegyezve és pusholva. A kódágakon
(`Linux-Windows` a Godot 4 C# NextGen munkákhoz, `PR` a webes fejlesztéshez)
csak a működéshez szükséges kód és minimális hivatkozás maradjon.

Olvasd el a `Docs` ág teljes, releváns anyagát (`godot/PLAN.md`,
`godot/TAX_ECONOMY_PLAN.md`, `godot/PORTING.md`, `GIT_WORKFLOW.md`,
`godot/DEV_ENV.md`), valamint az aktuális fejlesztési naplót.

Követelmények:

1. Ellenőrizd a workspace, branch (`Docs`, `Linux-Windows`, `PR`,
   `makett-latvany`) és repository állapotot.
2. Minden érintett ágon először sorosan futtasd a szükséges dependency- és
   állapot-ellenőrzést (`dotnet restore` / `scripts/check.sh`).
3. Csak az aktuális fázis/alfázis feladatait hajtsd végre, új alfázist ne
   találj ki. Minden 2.1.1-től felfelé eső alfázis előtt tegyél fel tisztázó
   kérdéseket.
4. A ténylegesen hiányzó funkciót implementáld, a platformkorlátot pedig ne
   maszkold és ne tekintsd sikernek.
5. Export-build, release, APK, publish, tag és külső infrastruktúra csak akkor
   végezhető, ha az adott fázis ezt kifejezetten engedélyezi.
6. Ellenőrzéseket kizárólag sorosan futtass: `scripts/check.sh`, `dotnet build`,
   `dotnet test`, `dotnet format --verify-no-changes`, `npm test` (ha elérhető)
   és `git diff --check`.
7. Minden lezárt munkafolyamat után rögzítsd az adott alpont készültségét
   százalékban. A százalék csak konkrét kóddal és sikeres ellenőrzéssel
   igazolható, és bontsd implementációs és validációs részre.
8. A készültségi adatot frissítsd az aktuális fejlesztési naplóban (és ha
   indokolt, a PLAN dokumentumban).
9. A `Sim` réteg szigorúan Godot- és `City`-független maradjon; a `PR` ágra
   kizárólag az eredeti alapkoncepcióba illő webes javítás kerülhet.
10. Minden mérföldkő után commitolj és pusholj csak az érintett ágra.
11. A sablonok (`FEJLESZTESI_NAPLO_MINTA.md`, `NAPINDITO_NAPZARO_PROMPT_MINTA.md`,
    `GOAL_PROMPT_MINTA.md`) mindig a `Docs/templates/` könyvtárban legyenek.

A lezáró összefoglaló kötelezően tartalmazza a kész feladatokat, módosított
fájlokat, ellenőrzéseket, százalékos készültséget, hiányzó validációt,
commitokat és pushokat.
