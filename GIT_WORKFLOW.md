# Kétvágányú Git és Branch Munkafolyamat

Ez a dokumentum rögzíti a **Thimble Acres · Tenyérnyi Tanya** kétvágányú fejlesztésének Git-szabályait.

## 1. Upstream tükör (`makett-latvany`) — PLAN 1.1.1

A `makett-latvany` branch az eredeti upstream (`hariel1985/thimble-acres:makett-latvany`) tiszta, módosításmentes tükre.

- **Szigorú szabály:** Soha ne commitolj közvetlenül a `makett-latvany` branchre.
- **Konfiguráció:** A `makett-latvany/` munkakönyvtárban `pull.ff = only` van beállítva.
- **Szinkronizálás (fast-forward):**
  ```bash
  cd makett-latvany
  git fetch upstream
  git merge --ff-only upstream/makett-latvany
  git push origin makett-latvany
  ```
  *(Alternatíva: GitHub felületen **Sync fork**, majd lokálisan `git pull --ff-only origin makett-latvany`.)*

---

## 2. Webes PR vágány (`PR` / `pr/*`) — PLAN 1.1.2

Az 1. vágány célja az eredeti webes farmjáték hibajavítása és finomítása úgy, hogy a módosítások tiszta Pull Requestként visszaadhatók legyenek az upstream repóba.

### Tartalmi szabályok
- **Kizárólag az eredeti alapkoncepció mentén** fejlesztünk (vanilla JS + Three.js + makett-látvány).
- **Magyar azonosítók és stílus** megőrzése az eredeti kódbázis konvenciói szerint.
- **Tilos bevinni:** városépítő, közmű-, adózási/gazdasági rendszert, Godot-specifikus fájlokat vagy külső build-függőségeket.
- **Minőségkapu:** Minden PR-commit előtt kötelező a `npm test` 100%-os zöld futása.

### Rebase munkafolyamat
- **Konfiguráció:** A `PR/` munkakönyvtárban `pull.rebase = true` van beállítva.
- **Naprakészen tartás `makett-latvany` frissítése után:**
  ```bash
  cd PR
  git fetch origin
  git rebase origin/makett-latvany
  npm test
  git push --force-with-lease origin PR
  ```
- **Új PR branch nyitása konkrét javításhoz:**
  ```bash
  git checkout -b pr/<rovid-leiras> origin/makett-latvany
  ```

---

## 3. NextGen vágány (`Linux/Windows`) és `reference/` szinkronizálás — PLAN 1.1.3

A `Linux/Windows` branch a natív **Godot 4 (.NET / C#)** NextGen kiadás és a **Tanya → Falu → Város** fejlesztés ága. A `reference/` mappa az eredeti webes kódot tartalmazza referenciának és paritás-tesztekhez.

- **Szinkronizálás `makett-latvany` frissítése után:**
  ```bash
  cd Linux-Windows
  git fetch origin
  git merge origin/makett-latvany
  ```
  *(Ütközés esetén a `reference/` mappában az upstream verzió a mérvadó, a `godot/` mappa érintetlen marad.)*

---

## 4. Commit-üzenet és verziózási konvenciók — PLAN 1.1.5

### Commit-üzenetek (Conventional Commits)
- `feat(sim): ...` — új funkció (`sim`, `city`, `world`, `ui`, `audio`, `i18n`, `pr`, `ci`, `docs`)
- `fix(pr): ...` — hibajavítás
- `refactor(world): ...` — belső átszervezés viselkedésváltozás nélkül
- `test(sim): ...` — tesztek hozzáadása/bővítése
- `chore(ci): ...` — build, IDE, Git, CI konfiguráció
- `docs: ...` — dokumentáció, tervek

### Verziózás (SemVer: `MAJOR.MINOR.PATCH`)
- **v0.x.y** — aktív fejlesztés (fázisok szerint)
- **v1.0.0** — ClassicFarm NextGen (1–11. fázis lezárva)
- **v2.0.0** — Tanya → Falu → Város + Adózási és Gazdasági Modul (12–15. fázis lezárva)
